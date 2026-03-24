using System.Text.RegularExpressions;

namespace StringLibrary;

public class StringClass
{
    public string ProcessHex(string value)
    {
        if (string.IsNullOrWhiteSpace(value)) return value;
        
   
        string pattern = @"\b[0-9A-Fa-f]+\b";
        
        return Regex.Replace(value, pattern, m => $"\"{m.Value}\"");
    }
}