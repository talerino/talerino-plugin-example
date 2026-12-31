#!/usr/bin/env bash
# The container, locked in as Talerino's stack file does it: it starts and answers. Needs docker and ghcr.io/talerino/talerino-plugin-example:ci.
set -euo pipefail
work=$(mktemp -d); cp -r "$(dirname "$0")/../core/deploy" "$work/stack"; cd "$work/stack"
trap 'docker compose --profile plugins down -v > /dev/null 2>&1 || true; rm -rf "$work"' EXIT
sed -e 's/^\([A-Z_]*PASSWORD\|CTRACK_WORKER_CREDENTIAL_KEY\)=$/\1=ci-only-secret/' -e 's/^CTRACK_VERSION=.*/CTRACK_VERSION=ci/' .env.example > .env
sed -i 's|talerino-plugin-example:[0-9]*|talerino-plugin-example:ci|' docker-compose.yml; grep -q 'talerino-plugin-example:ci' docker-compose.yml
docker compose --profile plugins up -d --pull missing plugin-example
from() { docker run --rm --network ctrack_plug-example busybox wget -T 30 -qO- "$@"; }
for _ in $(seq 1 30); do from http://plugin-example:8080/health > /dev/null 2>&1 && break; sleep 1; done
answer=$(from --header 'Content-Type: application/json' --post-data '{"page":"main","language":"en","today":"2027-01-01","mayEdit":true,"records":[]}' http://plugin-example:8080/v1/ask) || { docker compose --profile plugins logs plugin-example; exit 1; }
[[ "$answer" == *'"title"'* ]] || { echo "Not a page: $answer"; exit 1; }
echo "ok"
