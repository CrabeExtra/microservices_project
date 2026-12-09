#!/bin/sh
# Provision script — run from project root as the user who owns the project.
set -e

export PATH="$HOME/.dotnet:$PATH"
export DOTNET_ROOT="$HOME/.dotnet"

dir="$(pwd)"
logdir="$dir/logs"
mkdir -p "$logdir"

# --- .NET services ---
services="$(grep -v '^\s*#' "$dir/scripts/dotnet-services-list.txt" | grep -v '^\s*$' | tr -d '\r')"

for service in $services; do
    echo "==> dotnet restore: $service"
    ( cd "$dir/$service" && dotnet restore "$service.csproj" )

    echo "==> dotnet build: $service"
    ( cd "$dir/$service" && dotnet build "$service.csproj" --no-restore )
done

# --- Frontend ---
echo "==> npm install: Frontend"
( cd "$dir/Frontend" && npm install )

# --- Database migrations ---
# Adjust the command below to match your migration tooling.
# This example assumes `dotnet ef` and a DbContext in each service that needs it.
# If only ONE service owns the migrations, replace the loop with a single call.

for service in $services; do
    # Skip services that don't have EF migrations. Detect by presence of a Migrations folder.
    if [ -d "$dir/$service/Migrations" ]; then
        echo "==> dotnet-ef database update: $service"
        ( cd "$dir/$service" && dotnet ef database update )
    fi
done

# If you use a different migration approach, uncomment and adapt:
# ( cd "$dir/Data" && dotnet run --project Migrator.csproj )   # standalone migrator
# ( cd "$dir/Frontend" && npm run db:migrate )                 # node-based

echo "Dev setup complete."