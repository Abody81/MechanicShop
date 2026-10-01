using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MechanicShop.Domain.Extensions;

public static class StringExtensions
{
    public static string ToSnakeCase(this string input)
    {
        if (string.IsNullOrEmpty(input))
            return input;

        var result = new StringBuilder();
        var chars = input.ToCharArray();

        for (int i = 0; i < chars.Length; i++)
        {
            char c = chars[i];

            if (i == 0)
            {
                result.Append(char.ToLowerInvariant(c));
                continue;
            }

            if (char.IsUpper(c))
            {
                if (i > 0 && !char.IsUpper(chars[i - 1]) && chars[i - 1] != '_')
                {
                    result.Append('_');
                }
            
                else if (i > 0 && char.IsUpper(chars[i - 1]) && i + 1 < chars.Length && char.IsLower(chars[i + 1]))
                {
                    result.Append('_');
                }
            }

            result.Append(char.ToLowerInvariant(c));
        }

        return result.ToString();
    }
}
