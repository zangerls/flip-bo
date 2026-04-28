using System.Collections.Concurrent;

namespace SkipBo.Api;

public static class JoinCodeGenerator
{
    private const string Alphabet = "ABCDEFGHJKLMNPQRSTUVWXYZ";
    private const int CodeLength = 4;

    public static string Generate(ConcurrentDictionary<string, Guid> codeIndex)
    {
        Span<char> buf = stackalloc char[CodeLength];
        for (int attempt = 0; attempt < 50; attempt++)
        {
            for (int i = 0; i < CodeLength; i++)
                buf[i] = Alphabet[Random.Shared.Next(Alphabet.Length)];
            var code = new string(buf);
            if (!codeIndex.ContainsKey(code))
                return code;
        }
        throw new InvalidOperationException("Could not generate a unique join code");
    }

    public static string Normalize(string raw) => raw.Trim().ToUpperInvariant();
}
