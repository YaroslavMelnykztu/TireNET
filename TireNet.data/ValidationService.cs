using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TireNet.data
{
    public static class ValidationService
    {
        public static bool IsNotEmpty(string input)
        {
            return !string.IsNullOrWhiteSpace(input);
        }

        public static bool TryParseInt(string input, int min, int max, out int result)
        {
            bool ok = int.TryParse(input, out result);
            return ok && result >= min && result <= max;
        }

        public static bool TryParseDouble(string input, double min, double max, out double result)
        {
            bool ok = double.TryParse(input, out result);
            return ok && result >= min && result <= max;
        }
    }
}
