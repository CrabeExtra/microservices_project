#!/bin/sh
# Must be run in a graphical session (X11), as the user who owns the session

dir="$(pwd)"
export PATH="$HOME/.dotnet:$PATH"
export DOTNET_ROOT="$HOME/.dotnet"

set -- xfce4-terminal

for service in $(grep -v '^\s*#' "$dir/scripts/dotnet-services-list.txt" | grep -v '^\s*$' | tr -d '\r'); do
    set -- "$@" --tab -T "$service" -e "sh -c 'cd \"$dir/$service\" && dotnet run --project \"$service.csproj\"; exec sh'"
done

set -- "$@" --tab -T "Frontend" -e "sh -c 'cd \"$dir/Frontend\" && npm run start; exec sh'"

exec "$@"