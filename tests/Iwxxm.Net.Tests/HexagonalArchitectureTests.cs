using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text.RegularExpressions;
using Iwxxm.Net.Infrastructure.GeoJson.Serialization;
using Mono.Cecil;
using NetArchTest.Rules;
using Xunit;

namespace Iwxxm.Net.Tests
{
    /// <summary>
    /// IL-level (Mono.Cecil, via NetArchTest) verification of the hexagonal architecture of <c>Iwxxm.Net</c>.
    /// Dependencies are read from the compiled assembly (method bodies, signatures, attributes, generic arguments),
    /// so they cannot be bypassed with fully-qualified names or aliases the way a <c>using</c>-directive grep can.
    /// </summary>
    /// <remarks>
    /// The public API lives in role-based namespaces (<c>Iwxxm.Net</c>, <c>Iwxxm.Net.Reports</c>,
    /// <c>Iwxxm.Net.Extensibility</c>), so layers are identified by <see cref="ArchitectureLayers"/>: internal layer
    /// namespaces plus an explicit catalog of the root-namespace types. <see cref="EveryRootNamespaceType_IsAssignedToALayer"/>
    /// fails when a new root type is added without being classified.
    /// </remarks>
    public sealed class HexagonalArchitectureTests
    {
        private static readonly Assembly CoreAssembly = typeof(IwxxmParser).Assembly;

        [Fact]
        public void CoreAssembly_ReferencesOnlyMicrosoftRuntimeAssemblies()
        {
            // Policy: the core has no third-party runtime dependency. Microsoft runtime packages are allowed:
            // the System.* family and Microsoft.Bcl.AsyncInterfaces (System.Text.Json for netstandard2.0).
            AssemblyName[] referencedAssemblies = CoreAssembly.GetReferencedAssemblies();

            Assert.All(referencedAssemblies, asm =>
            {
                string name = asm.Name ?? string.Empty;
                bool isBcl = name.Equals("netstandard", StringComparison.OrdinalIgnoreCase) ||
                             name.Equals("mscorlib", StringComparison.OrdinalIgnoreCase) ||
                             name.StartsWith("System", StringComparison.OrdinalIgnoreCase) ||
                             name.Equals("Microsoft.Bcl.AsyncInterfaces", StringComparison.OrdinalIgnoreCase);

                Assert.True(isBcl, $"Unexpected non-Microsoft runtime dependency detected: '{name}'.");
            });
        }

        [Fact]
        public void EveryRootNamespaceType_IsAssignedToALayer()
        {
            var unclassified = CoreAssembly.GetTypes()
                .Where(t => !t.IsNested && t.Namespace == ArchitectureLayers.RootNamespace)
                .Where(t => ArchitectureLayers.Classify(t.Namespace, t.Name) == Layer.Unclassified)
                .Select(t => t.FullName)
                .ToList();

            Assert.True(unclassified.Count == 0,
                "Root-namespace types must be assigned to a layer in ArchitectureLayers: " + string.Join(", ", unclassified));
        }

        [Fact]
        public void LayerCatalog_CoversEveryLayer()
        {
            foreach (Layer layer in new[] { Layer.Domain, Layer.Application, Layer.Presentation, Layer.Composition, Layer.Infrastructure })
            {
                Assert.True(SelectLayer(layer).GetTypes().Any(), $"No type was classified into layer '{layer}'.");
            }
        }

        [Fact]
        public void DependencyMatcher_UsesNameSegmentBoundaries()
        {
            // Positive control: Application really depends on IwxxmParserOptions ...
            Assert.NotEmpty(SelectLayer(Layer.Application).And().HaveDependencyOn("Iwxxm.Net.IwxxmParserOptions").GetTypes());

            // ... and "Iwxxm.Net.IwxxmParser" must not match "Iwxxm.Net.IwxxmParserOptions" (segment-boundary matching).
            Assert.Empty(SelectLayer(Layer.Application).And().HaveDependencyOn("Iwxxm.Net.IwxxmParser").GetTypes());
        }

        [Fact]
        public void Domain_DependsOnNothingOutsideTheDomain()
        {
            string[] forbidden = ArchitectureLayers.NamesOf(Layer.Application, Layer.Presentation, Layer.Composition, Layer.Infrastructure)
                .Concat(new[] { "System.Xml", "System.IO", "System.Net", "System.Reflection" })
                .ToArray();

            AssertNoDependency(Layer.Domain, forbidden);

            // System.Text.Json is forbidden everywhere in the Domain except in the GeoJSON contract types (see
            // Domain_SystemTextJson_OnlyInTheGeoJsonContract), identified by their exact full names, never by simple name.
            HashSet<string> contract = GeoJsonContractTypeNames();
            TestResult json = Types.InAssembly(CoreAssembly).That()
                .MeetCustomRule(new LayerMembershipRule(Layer.Domain))
                .And().MeetCustomRule(new OutsideNamesRule(contract))
                .ShouldNot().HaveDependencyOn("System.Text.Json")
                .GetResult();
            Assert.True(json.IsSuccessful, "Domain types outside the GeoJSON contract that depend on System.Text.Json: " + FailingNames(json));
        }

        [Fact]
        public void Domain_AttributesDoNotNameOtherLayers()
        {
            var offenders = new List<string>();
            foreach (Type type in CoreAssembly.GetTypes().Where(t => ArchitectureLayers.Classify(t.Namespace, t.Name) == Layer.Domain))
            {
                offenders.AddRange(DomainAttributesNamingOtherLayers(type));
            }

            Assert.True(offenders.Count == 0, "Domain types whose attributes name another layer: " + string.Join(", ", offenders));
        }

        [Fact]
        public void DomainAttributesNamingOtherLayers_ScannerFindsAnOutsideTypeOnAMember()
        {
            // Positive control: the scanner must see a reference to another layer on a field, or the test above proves nothing.
            Assert.Contains(
                DomainAttributesNamingOtherLayers(typeof(ProbeHolder)),
                offender => offender.EndsWith(typeof(GeoJsonPropertyBinder).FullName!, StringComparison.Ordinal));
        }

        /// <summary>Lists the types of the attributes on a type and on its members that belong to another layer.</summary>
        private static List<string> DomainAttributesNamingOtherLayers(Type type)
        {
            const BindingFlags all = BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly;
            var found = new List<string>();

            CheckAttributes(type.GetCustomAttributesData(), type.FullName!, found);
            foreach (PropertyInfo property in type.GetProperties(all))
            {
                CheckAttributes(property.GetCustomAttributesData(), type.FullName + "." + property.Name, found);
            }

            foreach (FieldInfo field in type.GetFields(all))
            {
                CheckAttributes(field.GetCustomAttributesData(), type.FullName + "." + field.Name, found);
            }

            foreach (MethodBase method in type.GetMethods(all).Cast<MethodBase>().Concat(type.GetConstructors(all)))
            {
                string owner = type.FullName + "." + method.Name;
                CheckAttributes(method.GetCustomAttributesData(), owner, found);
                foreach (ParameterInfo parameter in method.GetParameters())
                {
                    CheckAttributes(parameter.GetCustomAttributesData(), owner + "(" + parameter.Name + ")", found);
                }
            }

            return found;
        }

        private static void CheckAttributes(IEnumerable<CustomAttributeData> attributes, string owner, List<string> found)
        {
            foreach (CustomAttributeData attribute in attributes)
            {
                foreach (CustomAttributeTypedArgument argument in attribute.ConstructorArguments)
                {
                    CheckValue(argument.Value, owner, found);
                }

                foreach (System.Reflection.CustomAttributeNamedArgument argument in attribute.NamedArguments)
                {
                    CheckValue(argument.TypedValue.Value, owner, found);
                }
            }
        }

        private static void CheckValue(object? value, string owner, List<string> found)
        {
            if (value is Type named)
            {
                // Arrays and generic arguments can hide a type from another layer, for example typeof(Other[]).
                if (named.HasElementType)
                {
                    CheckValue(named.GetElementType(), owner, found);
                }

                if (named.IsGenericType)
                {
                    foreach (Type argument in named.GetGenericArguments())
                    {
                        CheckValue(argument, owner, found);
                    }
                }

                if (IsOutsideDomain(named))
                {
                    found.Add(owner + " -> " + named.FullName);
                }
            }
            else if (value is System.Collections.IEnumerable items && !(value is string))
            {
                foreach (object? item in items)
                {
                    if (item is CustomAttributeTypedArgument typed)
                    {
                        CheckValue(typed.Value, owner, found);
                    }
                }
            }
        }

        private static bool IsOutsideDomain(Type type)
        {
            Layer layer = ArchitectureLayers.Classify(type.Namespace, type.Name);
            return layer == Layer.Application || layer == Layer.Presentation || layer == Layer.Composition || layer == Layer.Infrastructure;
        }

        /// <summary>A Domain-like probe: it lives in this test assembly, so the scanner is run on it directly.</summary>
        private sealed class ProbeAttribute : Attribute
        {
            public ProbeAttribute(Type named) => Named = named;

            public Type Named { get; }
        }

        private sealed class ProbeHolder
        {
            [Probe(typeof(GeoJsonPropertyBinder))]
            public int Field = 0;
        }

        [Fact]
        public void Domain_SystemTextJson_OnlyInTheGeoJsonContract()
        {
            // Exception (CONTRIBUTING, layer rules): the GeoJSON output DTOs of Reports/GeoJson carry System.Text.Json
            // attributes and converters. Every other Domain type must not depend on System.Text.Json.
            HashSet<string> allowed = GeoJsonContractTypeNames();
            Assert.NotEmpty(allowed);

            var offenders = new List<string>();
            foreach (Type type in CoreAssembly.GetTypes().Where(t => ArchitectureLayers.Classify(t.Namespace, t.Name) == Layer.Domain && !allowed.Contains(OutermostFullName(t))))
            {
                offenders.AddRange(SystemTextJsonUsesIn(type));
            }

            Assert.True(offenders.Count == 0, "Domain types outside Reports/GeoJson that use System.Text.Json: " + string.Join(", ", offenders));
        }

        [Fact]
        public void SystemTextJsonUsesIn_PositiveControl_FindsAnAttributeOnAType()
        {
            // Positive control: the scanner must see an attribute of System.Text.Json, or the test above proves nothing.
            Assert.NotEmpty(SystemTextJsonUsesIn(typeof(StjProbe)));
        }

        [System.Text.Json.Serialization.JsonConverter(typeof(System.Text.Json.Serialization.JsonStringEnumConverter))]
        private sealed class StjProbe
        {
        }

        private static string OutermostFullName(Type type)
        {
            while (type.DeclaringType != null)
            {
                type = type.DeclaringType;
            }

            return type.Namespace + "." + type.Name;
        }

        /// <summary>Excludes the types whose outermost declaring type has one of the given full names.</summary>
        private sealed class OutsideNamesRule : ICustomRule
        {
            private readonly HashSet<string> _names;

            public OutsideNamesRule(HashSet<string> names)
            {
                _names = names;
            }

            public bool MeetsRule(TypeDefinition type)
            {
                TypeDefinition outermost = type;
                while (outermost.DeclaringType != null)
                {
                    outermost = outermost.DeclaringType;
                }

                return !_names.Contains(outermost.Namespace + "." + outermost.Name);
            }
        }

        /// <summary>
        /// The full names (namespace and name) of the types declared in src/Iwxxm.Net/Reports/GeoJson, the only place of the
        /// exception. The folder shares the namespace Iwxxm.Net.Reports with the aggregates, so the exemption is by exact full name.
        /// </summary>
        private static HashSet<string> GeoJsonContractTypeNames()
        {
            var names = new HashSet<string>(StringComparer.Ordinal);
            var namespaceDeclaration = new Regex(@"^namespace\s+([\w.]+)", RegexOptions.Multiline);
            var declaration = new Regex(@"^\s*(?:public|internal)\s+(?:sealed\s+|abstract\s+|static\s+|readonly\s+)*(?:partial\s+)?(?:class|struct|interface|enum)\s+(\w+)", RegexOptions.Multiline);
            string folder = Path.Combine(RepositoryRoot(), "src", "Iwxxm.Net", "Reports", "GeoJson");
            foreach (string file in Directory.GetFiles(folder, "*.cs"))
            {
                string text = File.ReadAllText(file);
                string ns = namespaceDeclaration.Match(text).Groups[1].Value;
                foreach (Match match in declaration.Matches(text))
                {
                    names.Add(ns + "." + match.Groups[1].Value);
                }
            }

            return names;
        }

        /// <summary>The System.Text.Json attributes, base types and interfaces of a type and of its members.</summary>
        private static List<string> SystemTextJsonUsesIn(Type type)
        {
            const BindingFlags all = BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly;
            var found = new List<string>();
            bool IsStj(Type t) => t.Namespace != null && t.Namespace.StartsWith("System.Text.Json", StringComparison.Ordinal);

            foreach (CustomAttributeData attribute in type.GetCustomAttributesData())
            {
                if (IsStj(attribute.AttributeType)) found.Add(type.FullName + " [" + attribute.AttributeType.Name + "]");
            }

            if (type.BaseType != null && IsStj(type.BaseType)) found.Add(type.FullName + " : " + type.BaseType.Name);
            foreach (Type iface in type.GetInterfaces())
            {
                if (IsStj(iface)) found.Add(type.FullName + " : " + iface.Name);
            }

            foreach (MemberInfo member in type.GetMembers(all))
            {
                foreach (CustomAttributeData attribute in member.GetCustomAttributesData())
                {
                    if (IsStj(attribute.AttributeType)) found.Add(type.FullName + "." + member.Name + " [" + attribute.AttributeType.Name + "]");
                }
            }

            return found;
        }

        private static string RepositoryRoot()
        {
            string? directory = AppContext.BaseDirectory;
            while (directory != null && !File.Exists(Path.Combine(directory, "Iwxxm.Net.slnx")))
            {
                directory = Path.GetDirectoryName(directory);
            }

            return directory ?? throw new InvalidOperationException("The repository root (Iwxxm.Net.slnx) was not found.");
        }

        [Fact]
        public void Application_DependsOnlyOnDomain()
        {
            string[] forbidden = ArchitectureLayers.NamesOf(Layer.Presentation, Layer.Composition, Layer.Infrastructure)
                .Concat(new[] { "System.Xml", "System.Net", "System.Reflection" })
                .ToArray();

            AssertNoDependency(Layer.Application, forbidden);
        }

        [Fact]
        public void Presentation_NeverDependsOnInfrastructureOrXmlParsing()
        {
            string[] forbidden = ArchitectureLayers.NamesOf(Layer.Infrastructure)
                .Concat(new[] { "System.Xml" })
                .ToArray();

            AssertNoDependency(Layer.Presentation, forbidden);
        }

        [Fact]
        public void Infrastructure_IsReachedOnlyThroughTheCompositionRoot()
        {
            string[] forbidden = ArchitectureLayers.NamesOf(Layer.Infrastructure);

            foreach (Layer layer in new[] { Layer.Domain, Layer.Application, Layer.Presentation })
            {
                AssertNoDependency(layer, forbidden);
            }
        }

        [Fact]
        public void Infrastructure_DoesNotDependOnFacadesOrCompositionRoot()
        {
            AssertNoDependency(Layer.Infrastructure, ArchitectureLayers.NamesOf(Layer.Presentation, Layer.Composition));
        }

        [Fact]
        public void GeneratedTransportModel_IsNotPublic()
        {
            TestResult result = Types.InAssembly(CoreAssembly)
                .That().ResideInNamespaceStartingWith(ArchitectureLayers.GeneratedNamespace)
                .ShouldNot().BePublic()
                .GetResult();

            Assert.True(Types.InAssembly(CoreAssembly).That().ResideInNamespaceStartingWith(ArchitectureLayers.GeneratedNamespace).GetTypes().Any());
            Assert.True(result.IsSuccessful, "Public generated types: " + FailingNames(result));
        }

        [Fact]
        public void InfrastructureTypes_AreNotPublic()
        {
            TestResult result = SelectLayer(Layer.Infrastructure)
                .Should().NotBePublic()
                .GetResult();

            Assert.True(result.IsSuccessful, "Public Infrastructure types: " + FailingNames(result));
        }

        [Fact]
        public void PublicTypes_LiveOnlyInRoleBasedNamespaces()
        {
            var allowed = new HashSet<string>(StringComparer.Ordinal)
            {
                ArchitectureLayers.RootNamespace,
                ArchitectureLayers.ReportsNamespace,
                ArchitectureLayers.ExtensibilityNamespace
            };

            var offenders = CoreAssembly.GetExportedTypes()
                .Where(t => !allowed.Contains(t.Namespace ?? string.Empty))
                .Select(t => t.FullName)
                .ToList();

            Assert.True(offenders.Count == 0, "Public types outside the documented namespaces: " + string.Join(", ", offenders));
        }

        private const string OutboundPortsNamespace = "Iwxxm.Net.Application.Ports.Out";

        [Fact]
        public void OutboundPorts_OnlySchematronIsPublic_TheOthersAreInternal()
        {
            // Only the Schematron validator has more than one adapter (built-in XSLT subset, Saxon package), so it is the
            // only extension point; the single-implementation ports stay internal (re-opening later is compatible, closing is not).
            Type schematron = CoreAssembly.GetType(ArchitectureLayers.ExtensibilityNamespace + ".ISchematronValidator", throwOnError: true)!;
            Assert.True(schematron.IsInterface && schematron.IsPublic, "ISchematronValidator must be a public interface.");

            foreach (string portName in new[] { "ISchemaValidator", "IIwxxmDocumentMapper", "ISigwxDocumentMapper", "IGeoJsonExporter", "ICsvExporter" })
            {
                Type port = CoreAssembly.GetType(OutboundPortsNamespace + "." + portName, throwOnError: true)!;
                Assert.True(port.IsInterface && !port.IsVisible, $"'{port.FullName}' must be an internal interface.");
                Assert.Null(CoreAssembly.GetType(ArchitectureLayers.ExtensibilityNamespace + "." + portName));
            }
        }

        [Fact]
        public void ExtensibilityNamespace_ExportsExactlyTheSchematronPortAndTheDocumentContext()
        {
            var exported = CoreAssembly.GetExportedTypes()
                .Where(t => t.Namespace == ArchitectureLayers.ExtensibilityNamespace)
                .Select(t => t.Name)
                .OrderBy(n => n, StringComparer.Ordinal)
                .ToList();

            Assert.Equal(new[] { "ISchematronValidator", "IwxxmDocumentContext" }, exported);

            Type context = CoreAssembly.GetType(ArchitectureLayers.ExtensibilityNamespace + ".IwxxmDocumentContext", throwOnError: true)!;
            Assert.True(context.IsPublic && context.IsSealed && context.IsClass);
        }

        [Fact]
        public void OutboundPorts_ReceiveTheDocumentContext_NotAStream()
        {
            // HEX-01: the facade owns reading the input; the ports receive the sanitized, already parsed context.
            foreach (string portName in new[] { "Extensibility.ISchematronValidator", "Application.Ports.Out.ISchemaValidator", "Application.Ports.Out.IIwxxmDocumentMapper", "Application.Ports.Out.ISigwxDocumentMapper" })
            {
                Type port = CoreAssembly.GetType("Iwxxm.Net." + portName, throwOnError: true)!;
                foreach (MethodInfo method in port.GetMethods())
                {
                    Assert.All(method.GetParameters(), p => Assert.NotEqual(typeof(System.IO.Stream), p.ParameterType));
                    Assert.Contains(method.GetParameters(), p => p.ParameterType.Name == "IwxxmDocumentContext");
                }
            }
        }

        [Fact]
        public void InputXmlReaderSettings_AreCreatedOnlyBySecureXml()
        {
            // HEX-01: a single place builds the reader settings for input documents (embedded resources excluded).
            string[] allowed =
            {
                "Iwxxm.Net.Infrastructure.Xml.SecureXml",
                "Iwxxm.Net.Infrastructure.Validation.XsdValidator",
                "Iwxxm.Net.Infrastructure.Validation.XsltSchematronValidator",
                "Iwxxm.Net.Infrastructure.Validation.CachedRuleDocumentResolver",
                "Iwxxm.Net.Infrastructure.Mapping.CodeLists.OfficialCodeListReader"
            };

            var offenders = Types.InAssembly(CoreAssembly)
                .That().HaveDependencyOn("System.Xml.XmlReaderSettings")
                .GetTypes()
                .Select(t => t.FullName!)
                .Where(name => !allowed.Any(a => name == a || name.StartsWith(a + "+", StringComparison.Ordinal)))
                .ToList();

            Assert.True(offenders.Count == 0, "Input XmlReaderSettings outside SecureXml: " + string.Join(", ", offenders));
        }

        private static void AssertNoDependency(Layer layer, string[] forbidden)
        {
            TestResult result = SelectLayer(layer)
                .ShouldNot().HaveDependencyOnAny(forbidden)
                .GetResult();

            Assert.True(result.IsSuccessful,
                $"{layer} types with forbidden dependencies ({string.Join(", ", forbidden)}): {FailingNames(result)}");
        }

        private static PredicateList SelectLayer(Layer layer) =>
            Types.InAssembly(CoreAssembly).That().MeetCustomRule(new LayerMembershipRule(layer));

        private static string FailingNames(TestResult result) =>
            result.FailingTypeNames == null ? string.Empty : string.Join(", ", result.FailingTypeNames);

        private sealed class LayerMembershipRule : ICustomRule
        {
            private readonly Layer _layer;

            public LayerMembershipRule(Layer layer)
            {
                _layer = layer;
            }

            public bool MeetsRule(TypeDefinition type)
            {
                TypeDefinition outermost = type;
                while (outermost.DeclaringType != null)
                {
                    outermost = outermost.DeclaringType;
                }

                return ArchitectureLayers.Classify(outermost.Namespace, outermost.Name) == _layer;
            }
        }
    }

    /// <summary>Hexagonal layers of <c>Iwxxm.Net</c>.</summary>
    public enum Layer
    {
        Unclassified,
        Domain,
        Application,
        Presentation,
        Composition,
        Infrastructure,
        CompilerGenerated
    }

    /// <summary>
    /// Layer catalog: maps the role-based public namespaces and the internal layer namespaces onto hexagonal layers.
    /// Keep in sync with the namespace map documented in README.md and CONTRIBUTING.md.
    /// </summary>
    internal static class ArchitectureLayers
    {
        public const string RootNamespace = "Iwxxm.Net";
        public const string ReportsNamespace = "Iwxxm.Net.Reports";
        public const string ExtensibilityNamespace = "Iwxxm.Net.Extensibility";
        public const string ApplicationNamespace = "Iwxxm.Net.Application";
        public const string InfrastructureNamespace = "Iwxxm.Net.Infrastructure";
        public const string GeneratedNamespace = "Iwxxm20252.Generated";

        private static readonly Dictionary<string, Layer> RootTypes = new Dictionary<string, Layer>(StringComparer.Ordinal)
        {
            // Domain (Domain/Common)
            ["Result`1"] = Layer.Domain,
            ["ValidationError"] = Layer.Domain,
            ["ErrorCategory"] = Layer.Domain,
            ["IwxxmErrorCodes"] = Layer.Domain,
            ["ValidationSeverity"] = Layer.Domain,

            // Application (Application/Options)
            ["IwxxmParserOptions"] = Layer.Application,
            ["GeoJsonExportOptions"] = Layer.Application,
            ["CsvExportOptions"] = Layer.Application,

            // Presentation (Presentation)
            ["IwxxmParser"] = Layer.Presentation,
            ["IwxxmSigwxParser"] = Layer.Presentation,
            ["IwxxmGeoJsonExporter"] = Layer.Presentation,
            ["GeoJsonSchemas"] = Layer.Presentation,
            ["IwxxmCsvExporter"] = Layer.Presentation,

            // Composition root (Composition)
            ["IwxxmParserBuilder"] = Layer.Composition
        };

        public static Layer Classify(string? ns, string name)
        {
            ns ??= string.Empty;

            if (ns.Length == 0 || IsUnder(ns, "System") || IsUnder(ns, "Microsoft") || name.StartsWith("<", StringComparison.Ordinal))
                return Layer.CompilerGenerated;
            if (ns == RootNamespace)
                return RootTypes.TryGetValue(name, out Layer layer) ? layer : Layer.Unclassified;
            if (IsUnder(ns, ReportsNamespace))
                return Layer.Domain;
            if (IsUnder(ns, ApplicationNamespace) || IsUnder(ns, ExtensibilityNamespace))
                return Layer.Application;
            if (IsUnder(ns, InfrastructureNamespace) || IsUnder(ns, GeneratedNamespace))
                return Layer.Infrastructure;

            return Layer.Unclassified;
        }

        /// <summary>Dependency names (namespaces or fully-qualified type names) that identify the given layers.</summary>
        public static string[] NamesOf(params Layer[] layers)
        {
            var names = new List<string>();
            foreach (Layer layer in layers)
            {
                names.AddRange(RootTypes.Where(kv => kv.Value == layer).Select(kv => RootNamespace + "." + kv.Key));
                switch (layer)
                {
                    case Layer.Domain:
                        names.Add(ReportsNamespace);
                        break;
                    case Layer.Application:
                        names.Add(ApplicationNamespace);
                        names.Add(ExtensibilityNamespace);
                        break;
                    case Layer.Infrastructure:
                        names.Add(InfrastructureNamespace);
                        names.Add(GeneratedNamespace);
                        break;
                }
            }

            return names.ToArray();
        }

        private static bool IsUnder(string ns, string prefix) =>
            ns == prefix || ns.StartsWith(prefix + ".", StringComparison.Ordinal);
    }
}
