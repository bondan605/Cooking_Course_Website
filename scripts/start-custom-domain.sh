#!/bin/bash

set -e

echo "🚀 Starting services with custom domains..."
echo ""

# Stop existing containers
echo "🛑 Stopping existing containers..."
docker-compose -f docker-compose.custom-domain.yml down

# Build and start all services (let Docker Compose handle dependencies)
echo "🏗️  Building and starting all services..."
docker-compose -f docker-compose.custom-domain.yml up -d --build

# Monitor the migration process
echo ""
echo "⏳ Monitoring migration process..."
echo "📋 Waiting for db-migration container to complete..."
echo ""

# Wait and show logs
sleep 5
docker-compose -f docker-compose.custom-domain.yml logs -f db-migration &
LOG_PID=$!

# Wait for migration to complete (max 5 minutes)
timeout=300
elapsed=0
while [ $elapsed -lt $timeout ]; do
    # Check if migration container has exited
    if ! docker ps -a --filter "name=soup-db-migration" --filter "status=running" | grep -q soup-db-migration; then
        # Container has stopped, check exit code
        EXIT_CODE=$(docker inspect soup-db-migration --format='{{.State.ExitCode}}')
        kill $LOG_PID 2>/dev/null || true
        
        if [ "$EXIT_CODE" = "0" ]; then
            echo ""
            echo "✅ Migration completed successfully!"
            break
        else
            echo ""
            echo "❌ Migration failed with exit code: $EXIT_CODE"
            echo "📋 Full logs:"
            docker-compose -f docker-compose.custom-domain.yml logs db-migration
            exit 1
        fi
    fi
    sleep 5
    elapsed=$((elapsed + 5))
done

kill $LOG_PID 2>/dev/null || true

if [ $elapsed -ge $timeout ]; then
    echo "❌ Timeout waiting for migration"
    exit 1
fi

# Wait a bit for API to start
echo ""
echo "⏳ Waiting for API to start..."
sleep 10

# Check service status
echo ""
echo "📊 Service Status:"
docker-compose -f docker-compose.custom-domain.yml ps

echo ""
echo "✅ All services started successfully!"
echo ""
echo "🌐 Access your applications:"
echo "   Frontend: http://soup.com"
echo "   API:      http://api.soup.com:5000"
echo "   Swagger:  http://api.soup.com:5000/swagger"
echo ""
echo "📋 View logs:"
echo "   All services:  docker-compose -f docker-compose.custom-domain.yml logs -f"
echo "   API only:      docker-compose -f docker-compose.custom-domain.yml logs -f api"
echo "   Database:      docker-compose -f docker-compose.custom-domain.yml logs -f db"
echo ""
echo "🔧 Useful commands:"
echo "   Restart migration: docker-compose -f docker-compose.custom-domain.yml up db-migration"
echo "   Check DB tables:   docker exec soup-db /opt/mssql-tools18/bin/sqlcmd -S localhost -U sa -P 'YourStrong!Passw0rd123' -C -Q 'USE SoupDbApi; SELECT * FROM sys.tables'"