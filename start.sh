#!/bin/bash
# LeAI - 起動スクリプト

echo "=== LeAI Demo System ==="

# Legacy System (port 5100)
cd /home/ubuntu/ws/leai/legacy-system/LegacyApp
dotnet run --urls http://localhost:5100 &
LEGACY_PID=$!
echo "Legacy System起動: http://localhost:5100 (PID $LEGACY_PID)"

# API Server (port 5200)
cd /home/ubuntu/ws/leai/api-server/ApiServer
dotnet run --urls http://localhost:5200 &
API_PID=$!
echo "API Server起動: http://localhost:5200 (PID $API_PID)"

echo ""
echo "Chrome拡張: chrome-extension/ を chrome://extensions でロード"
echo "Gemini APIキーを api-server/ApiServer/appsettings.json に設定してください"
echo ""
echo "終了: Ctrl+C"

trap "kill $LEGACY_PID $API_PID 2>/dev/null" EXIT
wait
