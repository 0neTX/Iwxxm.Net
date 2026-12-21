#if NETSTANDARD2_0 || NETSTANDARD2_1

// The compiler needs this type to emit init-only setters; netstandard does not ship it.
namespace System.Runtime.CompilerServices
{
    internal static class IsExternalInit
    {
    }
}

#endif
