# Stage 1: Build and publish Aml.Worker
FROM mcr.microsoft.com/dotnet/sdk:11.0 AS build
WORKDIR /src

COPY ["Aml.Worker.csproj", "./"]
RUN dotnet restore "Aml.Worker.csproj"

COPY . .
RUN dotnet publish "Aml.Worker.csproj" -c Release -o /app/publish /p:UseAppHost=false

# Stage 2: Runtime image (Worker uses base .NET runtime, not ASP.NET)
FROM mcr.microsoft.com/dotnet/runtime:11.0 AS final
WORKDIR /app

COPY --from=build /app/publish .
ENTRYPOINT ["dotnet", "Aml.Worker.dll"]