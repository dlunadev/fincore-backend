# Build stage
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /source

COPY FinCore.sln .
COPY src/FinCore.Domain/FinCore.Domain.csproj             src/FinCore.Domain/
COPY src/FinCore.Application/FinCore.Application.csproj   src/FinCore.Application/
COPY src/FinCore.Infrastructure/FinCore.Infrastructure.csproj src/FinCore.Infrastructure/
COPY src/FinCore.WebAPI/FinCore.WebAPI.csproj             src/FinCore.WebAPI/

RUN dotnet restore

COPY src/ src/
RUN dotnet publish src/FinCore.WebAPI/FinCore.WebAPI.csproj \
    -c Release \
    -o /app/publish \
    --no-restore

# Runtime stage
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS runtime
WORKDIR /app

RUN addgroup --system --gid 1001 appgroup && \
    adduser --system --uid 1001 --ingroup appgroup appuser

COPY --from=build /app/publish .
RUN chown -R appuser:appgroup /app

USER appuser

ENV ASPNETCORE_URLS=http://+:8080
EXPOSE 8080

ENTRYPOINT ["dotnet", "FinCore.WebAPI.dll"]
