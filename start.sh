#!/bin/bash

echo "🚀 Starting SOUP Application..."
echo ""

# Start semua services
docker-compose -f docker-compose.custom-domain.yml up -d db api frontend nginx

echo ""
echo "⏳ Waiting for services to be ready..."
sleep 10

# Check status
echo ""
echo "📊 Service Status:"
docker-compose -f docker-compose.custom-domain.yml ps

echo ""
echo "✅ Application is ready!"
echo ""
echo "🌐 Access URLs:"
echo "   Frontend:  http://soup.com"
echo "   API:       http://api.soup.com:5000"
echo "   Swagger:   http://api.soup.com:5000/swagger"
echo ""
echo "📋 Useful commands:"
echo "   View logs:     docker-compose -f docker-compose.custom-domain.yml logs -f"
echo "   Stop all:      docker-compose -f docker-compose.custom-domain.yml stop"
echo "   Restart API:   docker-compose -f docker-compose.custom-domain.yml restart api"