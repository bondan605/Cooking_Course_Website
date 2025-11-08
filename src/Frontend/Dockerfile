FROM mcr.microsoft.com/dotnet/aspnet:9.0 AS base
WORKDIR /app
EXPOSE 80

# Create wwwroot directory
RUN mkdir -p /app/wwwroot/images/payment

FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build
WORKDIR /src

# Karena konteks build sudah di ./src/Frontend, cukup copy langsung
COPY ["Frontend.csproj", "./"]
RUN dotnet restore "Frontend.csproj"

COPY . .
RUN dotnet build "Frontend.csproj" -c Release -o /app/build

FROM build AS publish
RUN dotnet publish "Frontend.csproj" -c Release -o /app/publish

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .

# Custom domain configuration
ENV ASPNETCORE_URLS=http://+:80
ENV ASPNETCORE_FORWARDEDHEADERS_ENABLED=true

# Ensure directory exists
RUN mkdir -p /app/wwwroot/images/payment

ENTRYPOINT ["dotnet", "Frontend.dll"]
