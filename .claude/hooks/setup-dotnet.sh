#!/bin/bash
# Phone/cloud sessions only: install the .NET 10 SDK if it's missing.
# On the PC this exits straight away.
[ "$CLAUDE_CODE_REMOTE" != "true" ] && exit 0

export PATH="$HOME/.dotnet:$PATH"
if ! dotnet --list-sdks 2>/dev/null | grep -q '^10\.'; then
  curl -sSL https://dot.net/v1/dotnet-install.sh -o /tmp/dotnet-install.sh \
    && bash /tmp/dotnet-install.sh --channel 10.0 --install-dir "$HOME/.dotnet" >/dev/null \
    || echo "Could not install .NET 10 (network blocked?). Code can't be run this session."
fi

# Make dotnet available to every command Claude runs this session.
if [ -n "$CLAUDE_ENV_FILE" ]; then
  echo "export PATH=\"$HOME/.dotnet:\$PATH\"" >> "$CLAUDE_ENV_FILE"
  echo "export DOTNET_CLI_TELEMETRY_OPTOUT=1" >> "$CLAUDE_ENV_FILE"
fi
exit 0
