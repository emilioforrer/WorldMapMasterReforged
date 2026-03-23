# Commands

## Build

Requires the `VINTAGE_STORY` environment variable to point to the Vintage Story installation directory.

```powershell
$env:VINTAGE_STORY='C:\Users\devem\AppData\Roaming\Vintagestory'; dotnet run --project CakeBuild/CakeBuild.csproj
```

Output zip will be placed in the `Releases/` directory.
