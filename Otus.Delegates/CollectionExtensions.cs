using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Otus.Delegates
{
    public static class CollectionExtensions
    {
        public static T? GetMax<T>(this IEnumerable<T> collection, Func<T, float> convertToNumber) where T : class
        {
            ArgumentNullException.ThrowIfNull(collection);
            ArgumentNullException.ThrowIfNull(convertToNumber);

            T? maxElement = null;
            var maxValue = float.MinValue;
            var foundAny = false;

            foreach (var item in collection)
            {
                var value = convertToNumber(item);
                if (!foundAny || value > maxValue)
                {
                    maxValue = value;
                    maxElement = item;
                    foundAny = true;
                }
            }

            return maxElement;
        }
    }
}
