<div align="center">

<img src="CoreAffixLogo.png" alt="CoreAffix Logo" width="128"/>

# CoreAffix Process Manager

**High-Performance Windows Process Priority & CPU Core Affinity Manager**

</div>

## Overview
CoreAffix is a lightweight Windows process optimization utility built with .NET 8 WPF. It automatically manages CPU core affinities, process priorities.

## Features
- **Instant Auto-Apply**: Changes to CPU core selection or priority class are applied immediately to running processes.
- **Silent Background Engine Mode**: Monitors process launches every 5 seconds with negligible CPU (<0.1%) and RAM (~12MB) footprint.

## Building from Source
```bash
dotnet build CoreAffix/CoreAffix.csproj -c Release
dotnet publish CoreAffixSetup/CoreAffixSetup.csproj -c Release -r win-x64 --self-contained true -p:PublishSingleFile=true
```

## License
[MIT License](LICENSE)
