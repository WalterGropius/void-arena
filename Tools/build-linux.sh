#!/usr/bin/env sh
# Headless Linux build. Needs a licensed Unity editor of the version in ProjectSettings/ProjectVersion.txt
# with Linux build support. Set UNITY to the editor binary if it isn't in the Unity Hub default location.
set -eu
cd "$(dirname "$0")/.."
version=$(sed -n 's/^m_EditorVersion: //p' ProjectSettings/ProjectVersion.txt | tr -d '\r')
if [ -z "${UNITY:-}" ]; then
    case "$(uname)" in
        Darwin) UNITY="/Applications/Unity/Hub/Editor/$version/Unity.app/Contents/MacOS/Unity" ;;
        *) UNITY="$HOME/Unity/Hub/Editor/$version/Editor/Unity" ;;
    esac
fi
[ -x "$UNITY" ] || { echo "Unity $version not found at $UNITY. Set UNITY=/path/to/Unity." >&2; exit 1; }
exec "$UNITY" -batchmode -nographics -buildTarget StandaloneLinux64 -projectPath "$PWD" \
    -executeMethod LinuxBuild.BuildFromCommandLine -logFile -
