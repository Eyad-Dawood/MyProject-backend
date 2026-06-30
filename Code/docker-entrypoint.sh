#!/bin/sh
set -e

echo "Starting container..."

exec dotnet MyProject.Api.dll
