#!/bin/bash

echo "🛑 Stopping SOUP Application..."
echo ""

# Stop semua services (tapi JANGAN hapus data)
docker-compose -f docker-compose.custom-domain.yml stop

echo ""
echo "✅ All services stopped"
echo ""
echo "💡 Tips:"
echo "   Start again:        ./start.sh"
echo "   Remove containers:  docker-compose -f docker-compose.custom-domain.yml down"
echo "   Remove all data:    docker-compose -f docker-compose.custom-domain.yml down -v"