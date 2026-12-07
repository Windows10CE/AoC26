#:property TargetFramework=net11.0
#:property LangVersion=preview
#:property Features=$(Features);updated-memory-safety-rules;runtime-async=on
#:property AllowUnsafeBlocks=true
#:property NoWarn=$(NoWarn);CS8500
#:property PublishAot=false
#:property InvariantGlobalization=true
#:property CheckForOverflowUnderflow=true

#:package Microsoft.Extensions.Configuration@11.0.0
#:package Microsoft.Extensions.Configuration.UserSecrets@11.0.0
#:property UserSecretsId=0c5c609b-4279-4dcb-8170-f67bf362639e

global using Windows10CE.AoC26;
global using static Windows10CE.AoC26.Util;
using System.Net;
using System.Runtime.InteropServices;
using Microsoft.Extensions.Configuration;

namespace Windows10CE.AoC26;

public static class Util
{
    private static string AssertInput(int puzzle, int year)
    {
        var path = $"inputs/{year}/{puzzle}.txt";

        if (File.Exists(path))
        {
            return path;
        }
        
        Directory.CreateDirectory(Path.GetDirectoryName(path)!);

        var configuration = new ConfigurationBuilder().AddUserSecrets(typeof(Util).Assembly, optional: false, reloadOnChange: false).Build();
        
        var baseAddress = new Uri("https://adventofcode.com");
        var cookieContainer = new CookieContainer(1);
        cookieContainer.Add(baseAddress, new Cookie("session", configuration["AoCSession"]));

        using var client = new HttpClient(new HttpClientHandler { CookieContainer = cookieContainer, AutomaticDecompression = DecompressionMethods.All });
        client.BaseAddress = baseAddress;
        client.DefaultRequestHeaders.Add("User-Agent", ".NET/11.0 (https://github.com/Windows10CE)");

        using var response = client.Send(new HttpRequestMessage(HttpMethod.Get, $"{year}/day/{puzzle}/input"));
        var input = new StreamReader(response.Content.ReadAsStream()).ReadToEnd();
        File.WriteAllText(path, input);

        return path;
    }
    
    public static string InputText(int puzzle, int year = 2026, bool trim = true)
    {
        var path = AssertInput(puzzle, year);
        var text = File.ReadAllText(path);
        return trim ? text.Trim() : text;
    }

    public static string[] InputLines(int puzzle, int year = 2026)
    {
        var path = AssertInput(puzzle, year);
        return File.ReadAllLines(path);
    }
}

public static class Extensions
{
    extension<TKey, TValue>(Dictionary<TKey, TValue> dict) where TKey : notnull
    {
        public TValue GetOrAddValue(TKey key, Func<TKey, TValue> func)
        {
            ref var value = ref CollectionsMarshal.GetValueRefOrAddDefault(dict, key, out var exists);
            if (!exists)
            {
                value = func(key);
            }
            return value!;
        }
    }
    extension<TKey, TValue>(Dictionary<TKey, TValue> dict) where TKey : notnull where TValue : new()
    {
        public TValue GetValueOrAddDefault(TKey key)
        {
            ref var value = ref CollectionsMarshal.GetValueRefOrAddDefault(dict, key, out var exists);
            if (!exists)
            {
                value = new();
            }
            return value!;
        }
    }
}
