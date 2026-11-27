# dfs-country-search-api

An ASP.NET Core Web API targeting .NET 8 that searches a list of countries and their metadata stored in `Data/countries.json`. 
The API returns matching country records as JSON. Searches are case-insensitive, and can match values anywhere in the country record
Multiple space-separated terms are supported; all terms must match the same record.

## Run locally

### Prerequisites

- .NET 8 SDK

### Start the API

From the repository root, run:

    dotnet run --project dfs-country-search/dfs-country-search.csproj

The configured local URLs are:

- HTTP: `http://localhost:5298`
- HTTPS: `https://localhost:7003`

When running in the Development environment, Swagger UI is available at `/swagger`, for example `https://localhost:7003/swagger`.

To run the project from Visual Studio, open the solution, select the `https` launch profile, and press `F5` or use __Debug > Start Without Debugging__.

## API

### Search countries

To search for countries, use the following endpoint:

    GET /api/countries/search?term={term}

The `term` query parameter is required for a meaningful search. Matching is case-insensitive and searches the values in each country record. Multiple terms separated by spaces are treated as an AND search.

#### Example request:

    GET https://localhost:7003/api/countries/search?term=united
    Accept: application/json

#### Example response:

    [
      {
        "name": {
          "common": "United States",
          "official": "United States of America"
        },
        "cca2": "US",
        "cca3": "USA"
      }
    ]

The response contains the matching records from `Data/countries.json`; the exact fields depend on that data file. If `term` is empty or omitted, the endpoint returns an empty JSON array.

## Project structure

- `Api/Controllers/CountrySearchController.cs` — HTTP API endpoints.
- `Application/Managers` — search request processing.
- `Application/Services` — country data loading and matching.
- `Data/countries.json` — country metadata source.

## Contributing

We welcome contributions to the `dfs-country-search-api` project! If you would like to contribute, please follow these steps:

1. Fork the repository.
2. Create a new branch for your feature or bug fix.
3. Make your changes and commit them with clear messages.
4. Push your branch to your forked repository.
5. Open a pull request to the main repository.

## License

This project is licensed under the MIT License. See the [LICENSE](LICENSE) file for details.
