using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Text.Json;

namespace Iwxxm.Net.Reports
{
    /// <summary>
    /// Copies the lists of the GeoJSON DTOs into read-only collections, so the contract cannot be changed through the public
    /// surface: a caller that keeps the array or list it assigned cannot modify the DTO afterwards, and a caller that reads
    /// a DTO cannot cast the list back to an array to write into it.
    /// </summary>
    internal static class GeoJsonLists
    {
        /// <summary>Copies a list; the copy is wrapped so it cannot be cast back to an array.</summary>
        /// <exception cref="JsonException"><paramref name="source"/> or one of its elements is <c>null</c>.</exception>
        public static IReadOnlyList<T> Freeze<T>(IReadOnlyList<T>? source, string member)
        {
            if (source == null)
            {
                throw new JsonException("The member '" + member + "' must not be null.");
            }

            var copy = new T[source.Count];
            for (int i = 0; i < copy.Length; i++)
            {
                T item = source[i];
                if (!typeof(T).IsValueType && item == null)
                {
                    throw new JsonException("The member '" + member + "' must not contain null.");
                }

                copy[i] = item;
            }

            return new ReadOnlyCollection<T>(copy);
        }

        /// <summary>Copies a list, or keeps <c>null</c>.</summary>
        public static IReadOnlyList<T>? FreezeOrNull<T>(IReadOnlyList<T>? source, string member) =>
            source == null ? null : Freeze(source, member);

        /// <summary>Copies a list of lists, each level.</summary>
        public static IReadOnlyList<IReadOnlyList<T>> Freeze2<T>(IReadOnlyList<IReadOnlyList<T>>? source, string member)
        {
            IReadOnlyList<IReadOnlyList<T>> outer = Freeze(source, member);
            var copy = new IReadOnlyList<T>[outer.Count];
            for (int i = 0; i < copy.Length; i++)
            {
                copy[i] = Freeze(outer[i], member);
            }

            return new ReadOnlyCollection<IReadOnlyList<T>>(copy);
        }

        /// <summary>Copies a list of lists of lists, each level.</summary>
        public static IReadOnlyList<IReadOnlyList<IReadOnlyList<T>>> Freeze3<T>(IReadOnlyList<IReadOnlyList<IReadOnlyList<T>>>? source, string member)
        {
            IReadOnlyList<IReadOnlyList<IReadOnlyList<T>>> outer = Freeze(source, member);
            var copy = new IReadOnlyList<IReadOnlyList<T>>[outer.Count];
            for (int i = 0; i < copy.Length; i++)
            {
                copy[i] = Freeze2(outer[i], member);
            }

            return new ReadOnlyCollection<IReadOnlyList<IReadOnlyList<T>>>(copy);
        }

        /// <summary>The shared empty read-only list.</summary>
        public static IReadOnlyList<T> Empty<T>() => EmptyList<T>.Value;

        private static class EmptyList<T>
        {
            public static readonly IReadOnlyList<T> Value = new ReadOnlyCollection<T>(Array.Empty<T>());
        }
    }
}
