using Microsoft.AspNetCore.WebUtilities;
using System;
using System.Collections.Generic;
using System.Text;

namespace Utilities.Extensions
{
    public static class StringExtensions
    {
        public static string Base64UrlEncode(this string text)
        {
            var encodedBytes = Encoding.UTF8.GetBytes(text);
            var validString = WebEncoders.Base64UrlEncode(encodedBytes);
            return validString;
        }

        public static string Base64UrlDecode(this string text)
        {
            var decodedBytes = WebEncoders.Base64UrlDecode(text);
            var validString = Encoding.UTF8.GetString(decodedBytes);
            return validString;
        }
    }
}
