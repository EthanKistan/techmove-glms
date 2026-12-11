FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

COPY ["ProgAssignment.API/ProgAssignment.API.csproj", "ProgAssignment.API/"]
COPY ["ProgAssignment/ProgAssignment.csproj", "ProgAssignment/"]
RUN dotnet restore "ProgAssignment.API/ProgAssignment.API.csproj"

COPY . .
WORKDIR "/src/ProgAssignment.API"
RUN dotnet publish "ProgAssignment.API.csproj" \
    --configuration Release \
    --output /app/publish \
    /p:UseAppHost=false \
    /p:ErrorOnDuplicatePublishOutputFiles=false

FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS final
WORKDIR /app
EXPOSE 8080
COPY --from=build /app/publish .
ENTRYPOINT ["dotnet", "ProgAssignment.API.dll"]
