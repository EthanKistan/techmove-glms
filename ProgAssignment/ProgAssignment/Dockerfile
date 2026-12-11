FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

COPY ["ProgAssignment/ProgAssignment.csproj", "ProgAssignment/"]
RUN dotnet restore "ProgAssignment/ProgAssignment.csproj"

COPY . .
WORKDIR "/src/ProgAssignment"
RUN dotnet publish "ProgAssignment.csproj" \
    --configuration Release \
    --output /app/publish \
    /p:UseAppHost=false

FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS final
WORKDIR /app
EXPOSE 8080
RUN mkdir -p /app/wwwroot/uploads
COPY --from=build /app/publish .
ENTRYPOINT ["dotnet", "ProgAssignment.dll"]
