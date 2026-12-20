# AirPodsTray

Check the battery levels of your left earbud, right earbud and charging case
from the Windows notification area. AirPodsTray listens for nearby Bluetooth
Low Energy advertisements only when you request a reading.

## Check the battery

1. Turn on Bluetooth and run `airpodstray.exe`.
2. Open the case near your PC and left-click the tray icon.
3. Look for a Windows notification. Hover over the icon to see the last successful
   reading. Right-click and select **Exit** to quit.

The scan times out after 15 seconds. If nothing appears, open the case again,
check Windows notification settings and retry.

## What the readings mean

- Battery estimates use 10% increments. **N/A** indicates an unavailable reading.
- Charging indicators use the same bit mapping as the original console utility.
  Results can vary across models and firmware.
- The first matching broadcast wins. The app does not verify ownership, so
  another nearby pair may appear. It does not save readings or device addresses.

## Build and test

Use Windows with Bluetooth LE and the [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0).
From the repository root, run these commands in PowerShell.

```powershell
dotnet build airpodstray.csproj -c Release
dotnet run --project tests/Decoder.csproj
dotnet run --project airpodstray.csproj -c Release
```

The decoder checks use synthetic data and require no Bluetooth hardware.
For a portable x64 build with the runtime included, run

```powershell
dotnet publish airpodstray.csproj -c Release -r win-x64 --self-contained true
```

Keep the contents of the resulting `publish` directory together.

## License

[GNU GPL v3.0 only](LICENSE). This independent utility is unaffiliated with Apple.

## Development

AirPodsTray was co-developed with AI assistance from Claude Opus 5.5 and GPT 6.3 Astra.
