#!/usr/bin/env bash
set -euo pipefail
cd "$(dirname "$0")/.."
UNITY="${UNITY:-/workspace/unity/2022.3.62f3/Editor/Unity}"
ulimit -n 65536 || true
"$UNITY" -batchmode -nographics -quit -projectPath "$(pwd)" \
  -executeMethod ShooterBatch.BuildSceneAndLinux \
  -logFile /tmp/shooter3d_linux.log
echo "Linux build: Build/Linux/Shooter3D.x86_64"
