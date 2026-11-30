FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

COPY ["CrewlyAPI.csproj", "./"]
RUN dotnet restore "CrewlyAPI.csproj"

COPY . .
RUN dotnet publish "CrewlyAPI.csproj" -c Release -o /app/publish /p:UseAppHost=false

FROM mcr.microsoft.com/dotnet/aspnet:10.0
WORKDIR /app
RUN if ! dpkg -s libfontconfig1 libfreetype6 libpng16-16 >/dev/null 2>&1; then \
    apt-get update && apt-get install -y \
    libfontconfig1 \
    libfreetype6 \
    libpng16-16 \
    && rm -rf /var/lib/apt/lists/*; \
    fi
COPY --from=build /app/publish .
COPY --from=build /src/.env .env

EXPOSE 8080

ENTRYPOINT ["dotnet", "CrewlyAPI.dll"]
