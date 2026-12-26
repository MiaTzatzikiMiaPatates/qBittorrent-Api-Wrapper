using System.Text;

namespace qBittorrent_Api_Wrapper.Client.Helpers
{
    /// <summary>
    /// 
    /// NEED TO ADD TO DELETE LOCAL TORRENT FILES BASED ON BOOLEAN VALUE
    /// NEED TO MODIFY WHEN THE HASH EQUALS "" = ALL 
    /// </summary>
    public static class ClientHelper
    {
        private const string contentType = "application/x-www-form-urlencoded";
        private static Encoding encoding = Encoding.UTF8;

        public static string CreateUrlParameters<T>(string paramTitle, T paramValue)
        {
            return paramValue switch
            {
                string hashesString when hashesString.Length > 0 => $"?{paramTitle}={hashesString}",
                IEnumerable<string> hashesEnumerable => "?" + string.Join("|", hashesEnumerable),
                string hashesString when hashesString.Equals("") => $"?{paramTitle}=all",
                _ => throw new ArgumentException($"Unsupported type for {paramValue}")
            };
        }

        // 3 PARAMETERS | UNIQUE
        // ---------------------------------------------------------------------------
        public static StringContent? CreatePriorityContent<T1, T2>(string hash, T1 ids, T2 priority)
        {
            IReadOnlyDictionary<string, string> priorities = new Dictionary<string, string>()
            {
                {"stop",    "0" },
                {"normal",  "1" },
                {"high",    "6" },
                {"maximum", "7" }
            };

            string? priorityContent = priority switch
            {
                string priorityString => priorities[priorityString],
                int priorityInt => priority.ToString(),
                _ => throw new ArgumentException($"Unsupported type for {priority}")
            };

            string? idContent = ids switch
            {
                IEnumerable<int> idsEnumerable => string.Join("|", idsEnumerable),
                int idsInt => ids.ToString(),
                _ => throw new ArgumentException($"Unsupported type for {priority}")
            };

            return new StringContent($"hash={hash}&id={idContent}&priority={priorityContent}", encoding, contentType);
        }

        private static string FormatParameter(string name, object value, string seperator) // Need to remove "|" from this param after I'm done
        {
            return value switch
            {
                string valueString => $"{name}={valueString}",
                IEnumerable<string> valueEnumerable => $"{name}={string.Join(seperator, valueEnumerable.Select(x => x))}",
                object valueObject => string.Join("&", value.GetType().GetProperties().Select(x => x.Name + "=" + x.GetValue(value))), // if value is object the arg2Title must be an empty string
                _ => throw new ArgumentException($"Unsupported type for {name}")
            };
        }

        // POST content with 2 parameters or MODEL for more
        public static StringContent CreateStringContent<T1, T2>(T1 arg1, string arg1Title, T2 arg2, string arg2Title, string seperator = "|")
        {
            string arg1String = FormatParameter(arg1Title, arg1, seperator);
            string arg2String = FormatParameter(arg2Title, arg2, seperator);

            return new StringContent($"{arg1String}&{arg2String}", encoding, contentType);
        }

        // POST content with 1 parameter
        public static StringContent CreateStringContent<T>(T arg, string argTitle = "hashes", string seperator = "|")
        {
            string argString = FormatParameter(argTitle, arg, seperator);

            return new StringContent($"{argString}", encoding, contentType);
        }
    }
}
