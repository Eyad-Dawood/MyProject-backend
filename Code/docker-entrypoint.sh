#!/bin/sh
set -e

echo "Starting container..."

exec dotnet WorkShop.Api.dll
