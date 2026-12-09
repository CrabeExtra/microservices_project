#!/bin/sh
# Usage: sync.sh [base_url] [path] [env_file]

BASE_URL="${1:-http://localhost:5004}"
REQ_PATH="${2:-/api/personal/projects/sync}"
ENV_FILE="${3:-Personal/.env}"

# Resolve .env relative to the CURRENT working directory, not the script's folder
case "$ENV_FILE" in
    /*) ENV_PATH="$ENV_FILE" ;;
    *)  ENV_PATH="$(pwd)/$ENV_FILE" ;;
esac

if [ ! -f "$ENV_PATH" ]; then
    printf 'Env file %s not found.\n' "$ENV_PATH" >&2
    exit 1
fi

# --- Load .env ---
ADMIN_KEY=""
while IFS= read -r line || [ -n "$line" ]; do
    trimmed="$(printf '%s' "$line" | sed 's/^[[:space:]]*//;s/[[:space:]]*$//')"
    case "$trimmed" in
        ''|\#*) continue ;;
    esac

    case "$trimmed" in
        *=*) ;;
        *) continue ;;
    esac

    key="$(printf '%s' "${trimmed%%=*}" | sed 's/^[[:space:]]*//;s/[[:space:]]*$//')"
    val="$(printf '%s' "${trimmed#*=}" | sed 's/^[[:space:]]*//;s/[[:space:]]*$//;s/^"//;s/"$//;s/^'\''//;s/'\''$//')"

    if [ "$key" = "ADMIN_KEY" ]; then
        ADMIN_KEY="$val"
        break
    fi
done < "$ENV_PATH"

if [ -z "$ADMIN_KEY" ]; then
    printf "ADMIN_KEY not found in '%s'.\n" "$ENV_PATH" >&2
    exit 1
fi

# --- Build request body (escape JSON special chars in the key) ---
escaped_key="$(printf '%s' "$ADMIN_KEY" | sed 's/\\/\\\\/g; s/"/\\"/g')"
body="{\"key\":\"$escaped_key\"}"
uri="${BASE_URL}${REQ_PATH}"

# --- Send request ---
response="$(curl -sS -w '\n%{http_code}' -X POST "$uri" \
    -H 'Content-Type: application/json' \
    --data "$body" 2>&1)"
curl_status=$?

if [ $curl_status -ne 0 ]; then
    printf 'Sync failed: curl error (%s)\n%s\n' "$curl_status" "$response" >&2
    exit 1
fi

http_code="$(printf '%s' "$response" | tail -n1)"
resp_body="$(printf '%s' "$response" | sed '$d')"

if [ "$http_code" -ge 200 ] && [ "$http_code" -lt 300 ]; then
    echo "Sync succeeded."
    [ -n "$resp_body" ] && printf '%s\n' "$resp_body"
else
    printf 'Sync failed: HTTP %s\n' "$http_code" >&2
    [ -n "$resp_body" ] && printf '%s\n' "$resp_body" >&2
    exit 1
fi