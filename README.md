# TenForce – Test and Taste

Console application that reads Solar System OpenData (`https://api.le-systeme-solaire.net`) and writes:

1. Planets that have at least one moon, with the **planet temperature** and the **average temperature of those moons** (Kelvin). The public API currently returns `avgTemp=0` for every moon, so the moon average is shown as `-` until real moon temperatures exist.
2. All moons and their mass
3. All planets and the moons that belong to them

Output goes to the **console** and to **CSV files** under `FileOutput/`.

## Requirements

- .NET 8 SDK
- A free Solar System OpenData API key (required since API v2.0.0)

## API key

Do not put the key in source control. Create one at [generatekey.html](https://api.le-systeme-solaire.net/generatekey.html) (use **En** for English, then **Get my key**).

Pick **one** of these options, then run the app from `Test-Taste-Console-Application/`:

### Environment variable (recommended for reviewers)

Windows (PowerShell):

```powershell
$env:SOLAR_SYSTEM_API_KEY = "your-guid-key"
dotnet run --project Test-Taste-Console-Application
```

### Visual Studio (F5)

Open the solution `Test-Taste-Console-Application.sln` (repo root) in **Visual Studio 2022**. Set the console project as the startup project and press F5. The API key is read from .NET user secrets (not from source). After a run, the console stays open while the debugger is attached.

### User secrets

```powershell
cd Test-Taste-Console-Application
dotnet user-secrets set "SolarSystemApi:ApiKey" "your-guid-key"
dotnet run
```

### Local appsettings.json (gitignored)

```powershell
copy Test-Taste-Console-Application\appsettings.example.json Test-Taste-Console-Application\appsettings.json
```

Replace `PUT_YOUR_API_KEY_HERE` with your key.

The HTTP client sends `Authorization: Bearer <key>` on every request.

## Why the domain and API changed

**Domain**

- Temperature is a property of a **moon** (`avgTemp` on the API body). The planet does not have a moon-average field, so `Planet.AverageMoonTemperature` is calculated in the domain from its moons.
- Moons with a missing or zero temperature are skipped. Zero Kelvin is not a realistic published value here; treating it as “no data” avoids a fake average of 0.
- The old `AverageMoonGravity` stub was replaced by this calculation. The output list that already existed for planets with moons now prints the average moon temperature instead of `0.0`.

**API / data access**

- The client must send a Bearer token. The key is read from configuration (`SOLAR_SYSTEM_API_KEY`, user secrets, or `SolarSystemApi:ApiKey`), never hard-coded.
- Moon queries request `avgTemp` in the `data` filter so temperature is available without downloading unused body fields.
- All moons are loaded in **one** request and matched to planets by id. The original code called the API once per moon; that is slow and easier to hit rate or auth errors.

**Output contract**

- `IOutputService` is destination-agnostic (`Write…` instead of `…ToConsole`). `ScreenOutputService` and `FileOutputService` both implement it, so console and disk stay in sync.

## Run

```powershell
dotnet run --project Test-Taste-Console-Application
```

You should see progress lines such as `Loading planets and their moons...` and `Writing data...`.

CSV files:

- `FileOutput/AllPlanetsAndTheirAverageMoonTemperature.csv`
- `FileOutput/AllMoonsAndTheirMass.csv`
- `FileOutput/AllPlanetsAndTheirMoons.csv`

## Git

- `main` – starter snapshot, then the merged result
- `TenForce-bm` – work branch (initials from git user name)
