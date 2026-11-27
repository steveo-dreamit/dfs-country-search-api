using dfs_country_search.Application.Interfaces;
using System.Text.Json;
using System.Text.RegularExpressions;

namespace dfs_country_search.Application.Services
{
    public class CountrySearchService(IWebHostEnvironment environment) : ICountrySearchService
    {
        private readonly string _filePath = Path.Combine(environment.ContentRootPath, "Data", "countries.json");
        public async Task<IReadOnlyList<JsonElement>> SearchAsync(IReadOnlyList<string> terms, CancellationToken cancellationToken)
        {
            string[] normalizedTerms = terms
                .SelectMany(term => term.Split(
                    (char[]?)null,
                    StringSplitOptions.RemoveEmptyEntries |
                    StringSplitOptions.TrimEntries))
                .Select(term => term.Trim('"'))
                .Where(term => !string.IsNullOrWhiteSpace(term))
                .Distinct(StringComparer.OrdinalIgnoreCase)
                .ToArray();

            await using var stream = File.OpenRead(_filePath);

            using var document = await JsonDocument.ParseAsync(
                stream,
                cancellationToken: cancellationToken);

            if (document.RootElement.ValueKind != JsonValueKind.Array)
            {
                throw new JsonException(
                    "The countries.json file must contain a JSON array");
            }

            var results = new List<JsonElement>();

            foreach (JsonElement record in document.RootElement.EnumerateArray())
            {
                if (normalizedTerms.All(term => ContainsTerm(record, term)))
                {
                    results.Add(record.Clone());
                }
            }

            return results;
        }

        private static bool ContainsTerm(JsonElement element, string term)
        {
            string normalizedTerm = term.Trim().Trim('"');

            if (string.IsNullOrWhiteSpace(normalizedTerm))
            {
                return true;
            }

            switch (element.ValueKind)
            {
                case JsonValueKind.Object:
                    return element.EnumerateObject()
                        .Any(property => ContainsTerm(property.Value, normalizedTerm));

                case JsonValueKind.Array:
                    return element.EnumerateArray()
                        .Any(item => ContainsTerm(item, normalizedTerm));

                case JsonValueKind.String:
                case JsonValueKind.Number:
                case JsonValueKind.True:
                case JsonValueKind.False:
                    return Regex.IsMatch(
                        element.ToString(),
                        $@"\b{Regex.Escape(term)}\b",
                        RegexOptions.IgnoreCase | RegexOptions.CultureInvariant);

                default:
                    return false;
            }
        }
    }
}