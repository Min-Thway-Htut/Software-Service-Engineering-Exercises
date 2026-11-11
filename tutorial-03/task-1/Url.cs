
using System;
using System.Text;
using System.Text.RegularExpressions;

public class Url
{
    // URL components
    public string Scheme;
    public string Host;
    public string Port;
    public string Path;
    public string Query;
    public string Fragment;

    // Characters that do not need encoding
    private const string VALID_CHARACTERS =
        "ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz0123456789-_.~";

    // Constructor: Parse the URL using Regex
    public Url(string urlStr)
    {
        string pattern =
            @"^(?<scheme>[a-zA-Z][a-zA-Z0-9+.-]*)://(?<host>\[[^\]]+\]|[^:/?#]+)(?::(?<port>[0-9]+))?(?<path>/[^?#]*)?(?:\?(?<query>[^#]*))?(?:#(?<fragment>.*))?$";

        Match match = Regex.Match(urlStr, pattern);

        if (!match.Success)
        {
            throw new ArgumentException("Invalid URL");
        }

        Scheme = match.Groups["scheme"].Value;
        Host = match.Groups["host"].Value;
        Port = match.Groups["port"].Value;
        Path = match.Groups["path"].Value;
        Query = match.Groups["query"].Value;
        Fragment = match.Groups["fragment"].Value;
    }

    // Convert URL components back into a string
    public override string ToString()
    {
        string result = Scheme + "://" + Host;

        if (!string.IsNullOrEmpty(Port))
        {
            result += ":" + Port;
        }

        result += Path;

        if (!string.IsNullOrEmpty(Query))
        {
            result += "?" + Query;
        }

        if (!string.IsNullOrEmpty(Fragment))
        {
            result += "#" + Fragment;
        }

        return result;
    }

    // Encode special characters using percent encoding
    public static string Encode(string s)
    {
        StringBuilder result = new StringBuilder();

        byte[] bytes = Encoding.UTF8.GetBytes(s);

        foreach (byte b in bytes)
        {
            char c = (char)b;

            if (b < 128 && VALID_CHARACTERS.Contains(c))
            {
                result.Append(c);
            }
            else
            {
                result.Append('%');
                result.Append(b.ToString("X2"));
            }
        }

        return result.ToString();
    }

    // Decode percent-encoded characters
    public static string Decode(string s)
    {
        return Uri.UnescapeDataString(s);
    }
}
