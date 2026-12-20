#!/bin/sh
set -eu
cd "$(dirname "$0")"
dotnet publish SotNRandomizerLauncher/SotNRandomizerLauncher.csproj -c Release -r linux-x64 --self-contained -o artifacts/linux-x64
chmod +x artifacts/linux-x64/SotNRandomizerLauncher
