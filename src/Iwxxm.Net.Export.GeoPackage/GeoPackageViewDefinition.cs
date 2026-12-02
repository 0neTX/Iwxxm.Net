using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;

namespace Iwxxm.Net.Export.GeoPackage
{
    /// <summary>One typed column of a view (after the fixed columns and before <c>properties</c>).</summary>
    internal sealed class GeoPackageViewColumn
    {
        public GeoPackageViewColumn(
            string name,
            string sqlType,
            string expression,
            IReadOnlyList<string> keys,
            string origin,
            string? normalisation,
            string alias,
            string description)
        {
            Name = name;
            SqlType = sqlType;
            Expression = expression;
            Keys = keys;
            Origin = origin;
            Normalisation = normalisation;
            Alias = alias;
            Description = description;
        }

        /// <summary>The column name: the snake_case form of the property key (a normalised column adds a unit suffix).</summary>
        public string Name { get; }

        /// <summary>The type of the <c>CAST</c> of the expression: <c>INTEGER</c>, <c>REAL</c> or <c>TEXT</c>.</summary>
        public string SqlType { get; }

        /// <summary>The SQL expression of the column, without the alias.</summary>
        public string Expression { get; }

        /// <summary>The keys of the <c>properties</c> JSON the expression reads.</summary>
        public IReadOnlyList<string> Keys { get; }

        /// <summary>The origin as the reference documents it: the property key, or the keys a normalised column is computed from.</summary>
        public string Origin { get; }

        /// <summary>The conversion applied, or <c>null</c> when the value is the one reported (the reference documents it).</summary>
        public string? Normalisation { get; }

        /// <summary>The short alias of the column (<c>gpkg_data_columns.name</c>).</summary>
        public string Alias { get; }

        /// <summary>The English description of the column (<c>gpkg_data_columns.description</c>).</summary>
        public string Description { get; }
    }

    /// <summary>The properties keys that one registry entry accounts for (a property, or a measure with its unit, reference and so on).</summary>
    internal sealed class GeoPackageViewKeyGroup
    {
        public GeoPackageViewKeyGroup(string stem, IReadOnlyList<string> keys)
        {
            Stem = stem;
            Keys = keys;
        }

        /// <summary>The key a builder writes the entry from; the keys of a measure share it as a prefix.</summary>
        public string Stem { get; }

        /// <summary>Every key the entry accounts for, promoted to a column or not.</summary>
        public IReadOnlyList<string> Keys { get; }
    }

    /// <summary>
    /// The definition of one typed view: the feature types and the geometry table it selects from, and its typed columns. The
    /// definitions are static data (the schema of a view never depends on the document) and are the only place the columns are
    /// written down.
    /// </summary>
    internal sealed class GeoPackageViewDefinition
    {
        /// <summary>The prefix of every view name.</summary>
        internal const string NamePrefix = "iwxxm_v_";

        /// <summary>The columns of the base table that every view repeats first, in table order (the geometry is the second).</summary>
        internal static readonly IReadOnlyList<string> FixedColumns = new[]
        {
            "fid", GeoPackageDataTables.GeometryColumn, "feature_id", "feature_type", "report_id", "report_type", "bulletin_identifier",
            "issue_time_utc", "valid_from_utc", "valid_until_utc",
        };

        /// <summary>The last column of every view: the complete JSON, as in the base table.</summary>
        internal const string PropertiesColumn = "properties";

        /// <summary>The property keys that the fixed columns carry, with the column each one is.</summary>
        internal static readonly IReadOnlyDictionary<string, string> FixedKeys = new Dictionary<string, string>(StringComparer.Ordinal)
        {
            ["featureType"] = "feature_type",
            ["reportId"] = "report_id",
            ["reportType"] = "report_type",
            ["bulletinIdentifier"] = "bulletin_identifier",
            ["issueTimeUtc"] = "issue_time_utc",
            ["validFromUtc"] = "valid_from_utc",
            ["validUntilUtc"] = "valid_until_utc",
        };

        public GeoPackageViewDefinition(
            string shortName,
            string description,
            string baseTable,
            string geometryType,
            IReadOnlyList<string> featureTypes,
            IReadOnlyList<GeoPackageViewColumn> columns,
            IReadOnlyList<GeoPackageViewKeyGroup> keyGroups,
            IReadOnlyDictionary<string, string> notPromoted)
        {
            Name = NamePrefix + shortName;
            Description = description;
            BaseTable = baseTable;
            GeometryType = geometryType;
            FeatureTypes = featureTypes;
            Columns = columns;
            KeyGroups = keyGroups;
            NotPromoted = notPromoted;
        }

        /// <summary>The view name, <c>iwxxm_v_</c> and a short name.</summary>
        public string Name { get; }

        /// <summary>The description in <c>gpkg_contents</c>.</summary>
        public string Description { get; }

        /// <summary>The geometry table the view selects from.</summary>
        public string BaseTable { get; }

        /// <summary>The <c>geometry_type_name</c> of the base table, repeated in <c>gpkg_geometry_columns</c>.</summary>
        public string GeometryType { get; }

        /// <summary>The <c>feature_type</c> values the view selects.</summary>
        public IReadOnlyList<string> FeatureTypes { get; }

        /// <summary>The typed columns, between the fixed columns and <c>properties</c>.</summary>
        public IReadOnlyList<GeoPackageViewColumn> Columns { get; }

        /// <summary>The properties keys the typed columns, and the keys not promoted, are written from.</summary>
        public IReadOnlyList<GeoPackageViewKeyGroup> KeyGroups { get; }

        /// <summary>The keys that the builders emit for the feature types of the view and that have no column of their own, each with the reason.</summary>
        public IReadOnlyDictionary<string, string> NotPromoted { get; }

        /// <summary>The keys that have a typed column, whatever the column (a normalised column reads the same keys).</summary>
        public HashSet<string> PromotedKeys => new HashSet<string>(Columns.SelectMany(c => c.Keys), StringComparer.Ordinal);

        /// <summary>Every key the view accounts for: the fixed ones, the promoted ones and the ones not promoted.</summary>
        public HashSet<string> ClassifiedKeys
        {
            get
            {
                var keys = new HashSet<string>(FixedKeys.Keys, StringComparer.Ordinal);
                keys.UnionWith(PromotedKeys);
                keys.UnionWith(NotPromoted.Keys);
                return keys;
            }
        }

        /// <summary>The column names in view order: the fixed columns, the typed columns and <c>properties</c>.</summary>
        public IReadOnlyList<string> ColumnNames =>
            FixedColumns.Concat(Columns.Select(c => c.Name)).Concat(new[] { PropertiesColumn }).ToList();

        /// <summary>The <c>CREATE VIEW</c> statement. Nothing but constants of this library is put into it (no input of the document).</summary>
        public string CreateSql
        {
            get
            {
                var sql = new StringBuilder("CREATE VIEW \"").Append(Name).Append("\" AS SELECT ");
                sql.Append(string.Join(", ", FixedColumns));
                foreach (GeoPackageViewColumn column in Columns)
                    sql.Append(", ").Append(column.Expression).Append(" AS \"").Append(column.Name).Append('"');
                sql.Append(", ").Append(PropertiesColumn).Append(" FROM \"").Append(BaseTable).Append("\" WHERE feature_type ");
                sql.Append(FeatureTypes.Count == 1
                    ? "= '" + FeatureTypes[0] + "'"
                    : "IN (" + string.Join(", ", FeatureTypes.Select(t => "'" + t + "'")) + ")");
                return sql.ToString();
            }
        }
    }

    /// <summary>Builds the columns of one view, keeping the keys each one accounts for.</summary>
    internal sealed class GeoPackageViewBuilder
    {
        private const string FlightLevelReason =
            "derived by the library from the value, the unit and the reference (a STD reference with FL or FT); the _fl column carries the flight level of a value reported in FL only, by decision";

        private const string SurfaceNoteReason =
            "describes how the polygon was built, not what the feature is; it stays in properties";

        private readonly string _shortName;
        private readonly string _description;
        private readonly string _baseTable;
        private readonly string _geometryType;
        private readonly string[] _featureTypes;
        private readonly List<GeoPackageViewColumn> _columns = new List<GeoPackageViewColumn>();
        private readonly List<GeoPackageViewKeyGroup> _groups = new List<GeoPackageViewKeyGroup>();
        private readonly Dictionary<string, string> _notPromoted = new Dictionary<string, string>(StringComparer.Ordinal);

        public GeoPackageViewBuilder(string shortName, string description, string baseTable, string geometryType, params string[] featureTypes)
        {
            _shortName = shortName;
            _description = description;
            _baseTable = baseTable;
            _geometryType = geometryType;
            _featureTypes = featureTypes;
        }

        /// <summary>A text property: <c>CAST(json_extract(...) AS TEXT)</c>.</summary>
        public GeoPackageViewBuilder Text(string key, string alias, string description) =>
            Scalar(key, "TEXT", alias, description, null);

        /// <summary>A real number reported as it is.</summary>
        public GeoPackageViewBuilder Real(string key, string alias, string description) =>
            Scalar(key, "REAL", alias, description, null);

        /// <summary>An integer or a count.</summary>
        public GeoPackageViewBuilder Integer(string key, string alias, string description) =>
            Scalar(key, "INTEGER", alias, description, null);

        /// <summary>A boolean as 1 (true) or 0 (false); NULL when the key is absent.</summary>
        public GeoPackageViewBuilder Flag(string key, string alias, string description) =>
            Scalar(key, "INTEGER", alias, description + "; 1 is true, 0 is false", "boolean as 1 or 0");

        /// <summary>A list or an object: the JSON fragment as text.</summary>
        public GeoPackageViewBuilder Json(string key, string alias, string description) =>
            Scalar(key, "TEXT", alias, description + " (a JSON array as text)", "JSON fragment kept as text");

        /// <summary>An instant: the ISO 8601 text of the property rewritten as the <c>DATETIME</c> text of the base tables, as TEXT.</summary>
        public GeoPackageViewBuilder Instant(string key, string alias, string description) =>
            AddScalar(
                key,
                "TEXT",
                "CAST(strftime('%Y-%m-%dT%H:%M:%fZ', " + Extract(key) + ") AS TEXT)",
                alias,
                description + " (UTC, yyyy-MM-ddTHH:mm:ss.fffZ, the format of issue_time_utc)",
                "UTC text as in issue_time_utc");

        /// <summary>
        /// A speed as reported (<c>{key}</c> and <c>{key}Uom</c>) and in knots (<c>_kt</c>) for the units the library emits, with an exact factor.
        /// </summary>
        public GeoPackageViewBuilder Speed(string key, string label)
        {
            string name = Snake(key);
            string value = Extract(key);
            string unit = Extract(key + "Uom");
            string kt = (name.EndsWith("_speed", StringComparison.Ordinal) ? name.Substring(0, name.Length - "_speed".Length) : name) + "_kt";
            AddColumn(name, "REAL", Cast(value, "REAL"), new[] { key }, "`" + key + "`", null, label, label + ", value as reported (read it with the unit column)");
            AddColumn(name + "_uom", "TEXT", Cast(unit, "TEXT"), new[] { key + "Uom" }, "`" + key + "Uom`", null, label + " unit", "Unit of " + Lower(label) + " as reported: [kn_i], m/s or km/h");
            AddColumn(
                kt,
                "REAL",
                "CAST(CASE " + unit + " WHEN '[kn_i]' THEN " + value + " WHEN 'm/s' THEN " + value + " * 3600.0 / 1852.0 WHEN 'km/h' THEN " + value + " * 1000.0 / 1852.0 END AS REAL)",
                new[] { key, key + "Uom" },
                "`" + key + "`, `" + key + "Uom`",
                "[kn_i] as is; m/s x 3600/1852; km/h x 1000/1852; any other unit NULL",
                label + " (kt)",
                label + " in knots, converted exactly from [kn_i], m/s or km/h; NULL for another unit");
            _groups.Add(new GeoPackageViewKeyGroup(key, new[] { key, key + "Uom" }));
            return this;
        }

        /// <summary>
        /// A vertical limit as reported (value, unit, reference, special value and nil reason), a flight level (<c>_fl</c>, only when
        /// the unit is FL) and metres (<c>_m</c>, when the unit is M, FT or km). <paramref name="alsoLengthUnits"/> adds the units of
        /// a plain length (m, [ft_i], [nmi_i], [mi_i]) to the metres, for the elevation that some reports give as a length.
        /// </summary>
        public GeoPackageViewBuilder Vertical(string key, string label, bool alsoLengthUnits = false)
        {
            string name = Snake(key);
            string value = Extract(key);
            string unit = Extract(key + "Uom");
            string metres = "WHEN 'M' THEN " + value + " WHEN 'FT' THEN " + value + " * 0.3048 WHEN 'km' THEN " + value + " * 1000.0";
            string metresRule = "M as is; FT x 0.3048; km x 1000";
            if (alsoLengthUnits)
            {
                metres += " WHEN 'm' THEN " + value + " WHEN '[ft_i]' THEN " + value + " * 0.3048 WHEN '[nmi_i]' THEN " + value + " * 1852.0 WHEN '[mi_i]' THEN " + value + " * 1609.344";
                metresRule += "; m as is; [ft_i] x 0.3048; [nmi_i] x 1852; [mi_i] x 1609.344";
            }

            // GDAL drops an alias that only repeats the column name (ignoring case): "Level" for the column level becomes "Level value".
            string valueAlias = string.Equals(label, name, StringComparison.OrdinalIgnoreCase) ? label + " value" : label;
            AddColumn(name, "REAL", Cast(value, "REAL"), new[] { key }, "`" + key + "`", null, valueAlias, label + ", value as reported (read it with the unit and reference columns); NULL for a special value or a nil limit");
            AddColumn(name + "_uom", "TEXT", Cast(unit, "TEXT"), new[] { key + "Uom" }, "`" + key + "Uom`", null, label + " unit", "Unit of " + Lower(label) + " as reported (FL, FT, M, km or SM" + (alsoLengthUnits ? ", or a length unit: m, [ft_i], [nmi_i], [mi_i]" : string.Empty) + ")");
            AddColumn(name + "_reference", "TEXT", Cast(Extract(key + "Reference"), "TEXT"), new[] { key + "Reference" }, "`" + key + "Reference`", null, label + " reference", "Vertical reference of " + Lower(label) + " as reported (SFC, MSL, W84, STD or OTHER)");
            AddColumn(name + "_special_value", "TEXT", Cast(Extract(key + "SpecialValue"), "TEXT"), new[] { key + "SpecialValue" }, "`" + key + "SpecialValue`", null, label + " special", "Special value of " + Lower(label) + " when it is not a number (GND, UNL, FLOOR or CEILING); NULL otherwise");
            AddColumn(name + "_nil_reason", "TEXT", Cast(Extract(key + "NilReason"), "TEXT"), new[] { key + "NilReason" }, "`" + key + "NilReason`", null, label + " nil reason", "Nil reason of " + Lower(label) + " when the report states it as nil; NULL otherwise");
            AddColumn(
                name + "_fl",
                "REAL",
                "CAST(CASE " + unit + " WHEN 'FL' THEN " + value + " END AS REAL)",
                new[] { key, key + "Uom" },
                "`" + key + "`, `" + key + "Uom`",
                "FL as is; any other unit NULL (a height in metres or feet is never turned into a flight level)",
                label + " (FL)",
                label + " as a flight level, only when the reported unit is FL (the reference is not looked at); NULL otherwise");
            AddColumn(
                name + "_m",
                "REAL",
                "CAST(CASE " + unit + " " + metres + " END AS REAL)",
                new[] { key, key + "Uom" },
                "`" + key + "`, `" + key + "Uom`",
                metresRule + "; any other unit (FL, SM) NULL",
                label + " (m)",
                label + " in metres, converted exactly from a length unit; NULL for FL and SM. With a STD reference it is a pressure altitude");
            _groups.Add(new GeoPackageViewKeyGroup(
                key,
                new[] { key, key + "Uom", key + "Reference", key + "SpecialValue", key + "NilReason", key + "FlightLevel" }));
            _notPromoted[key + "FlightLevel"] = FlightLevelReason;
            return this;
        }

        /// <summary>A length as reported (<c>{key}</c> and <c>{key}Uom</c>) and in metres (<c>_m</c>).</summary>
        public GeoPackageViewBuilder Length(string key, string label)
        {
            string name = Snake(key);
            string value = Extract(key);
            string unit = Extract(key + "Uom");
            AddColumn(name, "REAL", Cast(value, "REAL"), new[] { key }, "`" + key + "`", null, label, label + ", value as reported (read it with the unit column)");
            AddColumn(name + "_uom", "TEXT", Cast(unit, "TEXT"), new[] { key + "Uom" }, "`" + key + "Uom`", null, label + " unit", "Unit of " + Lower(label) + " as reported (m, [ft_i], km, [nmi_i] or [mi_i])");
            AddColumn(
                name + "_m",
                "REAL",
                "CAST(CASE " + unit + " WHEN 'm' THEN " + value + " WHEN '[ft_i]' THEN " + value + " * 0.3048 WHEN 'km' THEN " + value + " * 1000.0 WHEN '[nmi_i]' THEN " + value + " * 1852.0 WHEN '[mi_i]' THEN " + value + " * 1609.344 END AS REAL)",
                new[] { key, key + "Uom" },
                "`" + key + "`, `" + key + "Uom`",
                "m as is; [ft_i] x 0.3048; km x 1000; [nmi_i] x 1852; [mi_i] x 1609.344",
                label + " (m)",
                label + " in metres, converted exactly from the reported unit");
            _groups.Add(new GeoPackageViewKeyGroup(key, new[] { key, key + "Uom" }));
            return this;
        }

        /// <summary>One number of an array property (<c>$.key[index]</c>) as a <c>REAL</c> column, without any conversion; the array stays as it is in its own column.</summary>
        private GeoPackageViewBuilder Element(string key, int index, string name, string alias, string description)
        {
            string expression = Extract(key).Replace("')", "[" + index.ToString(CultureInfo.InvariantCulture) + "]')");
            AddColumn(name, "REAL", Cast(expression, "REAL"), new[] { key }, "`" + key + "` (element " + index.ToString(CultureInfo.InvariantCulture) + ")", "element " + index.ToString(CultureInfo.InvariantCulture) + " of the array as is", alias, description);
            return this;
        }

        /// <summary>
        /// The keys of a feature built from a surface (the GeoJSON features built from a surface): the centre and radius of a circle,
        /// as columns, and the notes about how the polygon was built, which are not promoted.
        /// </summary>
        /// <param name="severalPatches"><c>true</c> when the feature can hold several surfaces (then it can have a <c>patchCount</c>).</param>
        public GeoPackageViewBuilder Surface(bool severalPatches = false)
        {
            Json("center", "Circle centre", "Centre [longitude, latitude] of the circle the polygon approximates; NULL when the area was not a circle");
            Element("center", 0, "center_lon", "Circle centre longitude", "Longitude of the centre of the circle the polygon approximates, in decimal degrees (WGS 84); NULL when the area was not a circle");
            Element("center", 1, "center_lat", "Circle centre latitude", "Latitude of the centre of the circle the polygon approximates, in decimal degrees (WGS 84); NULL when the area was not a circle");
            Length("radius", "Circle radius");
            _groups.Add(new GeoPackageViewKeyGroup("circleSegments", new[] { "circleSegments" }));
            _notPromoted["circleSegments"] = "the fixed number of segments of the polygon that approximates a circle: " + SurfaceNoteReason;
            if (severalPatches)
            {
                _groups.Add(new GeoPackageViewKeyGroup("patchCount", new[] { "patchCount" }));
                _notPromoted["patchCount"] = "the number of patches that became the polygons of one multipolygon: " + SurfaceNoteReason;
            }

            return DroppedInteriorRings();
        }

        /// <summary>The note that interior rings were dropped from a polygon (not promoted).</summary>
        public GeoPackageViewBuilder DroppedInteriorRings()
        {
            _groups.Add(new GeoPackageViewKeyGroup("droppedInteriorRings", new[] { "droppedInteriorRings" }));
            _notPromoted["droppedInteriorRings"] = "the number of interior rings that could not be written: " + SurfaceNoteReason;
            return this;
        }

        public GeoPackageViewDefinition Build() =>
            new GeoPackageViewDefinition(_shortName, _description, _baseTable, _geometryType, _featureTypes, _columns, _groups, _notPromoted);

        private GeoPackageViewBuilder Scalar(string key, string sqlType, string alias, string description, string? normalisation) =>
            AddScalar(key, sqlType, Cast(Extract(key), sqlType), alias, description, normalisation);

        private GeoPackageViewBuilder AddScalar(string key, string sqlType, string expression, string alias, string description, string? normalisation)
        {
            AddColumn(Snake(key), sqlType, expression, new[] { key }, "`" + key + "`", normalisation, alias, description);
            _groups.Add(new GeoPackageViewKeyGroup(key, new[] { key }));
            return this;
        }

        private void AddColumn(string name, string sqlType, string expression, string[] keys, string origin, string? normalisation, string alias, string description) =>
            _columns.Add(new GeoPackageViewColumn(name, sqlType, expression, keys, origin, normalisation, alias, description));

        private static string Cast(string expression, string type) => "CAST(" + expression + " AS " + type + ")";

        private static string Extract(string key)
        {
            // The keys are constants of the registry; a character that could change the SQL is a defect of it.
            foreach (char c in key)
            {
                if (!char.IsLetterOrDigit(c))
                    throw new ArgumentException("A properties key may hold only letters and digits: " + key, nameof(key));
            }

            return "json_extract(properties,'$." + key + "')";
        }

        private static string Lower(string label) => label.Length > 1 && char.IsUpper(label[0]) && !char.IsUpper(label[1]) ? char.ToLowerInvariant(label[0]) + label.Substring(1) : label;

        /// <summary>The snake_case form of a camelCase key: an underscore before every upper-case letter that follows a lower-case letter or a digit.</summary>
        internal static string Snake(string key)
        {
            var text = new StringBuilder(key.Length + 4);
            for (int i = 0; i < key.Length; i++)
            {
                char c = key[i];
                if (char.IsUpper(c) && i > 0)
                    text.Append('_');
                text.Append(char.ToLowerInvariant(c));
            }

            return text.ToString();
        }
    }
}
