#:property TargetFramework=net11.0
#:property LangVersion=preview
#:property Features=$(Features);updated-memory-safety-rules;runtime-async=on
#:property AllowUnsafeBlocks=true
#:property NoWarn=$(NoWarn);CS8500
#:property PublishAot=false
#:property InvariantGlobalization=true

#:package Microsoft.Extensions.Configuration@11.0.0
#:package Microsoft.Extensions.Configuration.UserSecrets@11.0.0
#:property UserSecretsId=0c5c609b-4279-4dcb-8170-f67bf362639e

global using Windows10CE.AoC26;
global using static Windows10CE.AoC26.Util;
using System.Net;
using Microsoft.Extensions.Configuration;

namespace Windows10CE.AoC26;

public static class Util
{
    public static string InputText(int puzzle, int year = 2026)
    {
        var path = $"inputs/{year}/{puzzle}.txt";
        
        if (File.Exists(path))
        {
            return File.ReadAllText(path);
        }

        Directory.CreateDirectory($"inputs/{year}");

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
        return input;
    }

    public static string[] InputLines(int puzzle, int year = 2026) => InputText(puzzle, year).Split(["\n", "\r\n"], StringSplitOptions.RemoveEmptyEntries);
}
