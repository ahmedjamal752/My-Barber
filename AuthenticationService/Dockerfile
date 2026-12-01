FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build

WORKDIR /src
COPY AuthenticationService/ AuthenticationService/
WORKDIR /src/AuthenticationService

RUN dotnet restore MyBarber.sln
RUN dotnet tool restore
RUN dotnet publish src/MyBarber.Api/MyBarber.Api.csproj \
    --configuration Release \
    --output /app/publish \
    /p:UseAppHost=false

ENV ConnectionStrings__DefaultConnection="Server=localhost;Port=3306;Database=mybarber;User=mybarber;Password=build-only-placeholder;"
RUN dotnet tool run dotnet-ef migrations bundle \
    --project src/MyBarber.Infrastructure/MyBarber.Infrastructure.csproj \
    --startup-project src/MyBarber.Api/MyBarber.Api.csproj \
    --output /app/efbundle \
    --force

FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS runtime

WORKDIR /app
COPY --from=build /app/publish .
COPY --from=build /app/efbundle ./efbundle
RUN chmod +x /app/efbundle && mkdir -p /var/dpkeys

ENV ASPNETCORE_HTTP_PORTS=8080
EXPOSE 8080

ENTRYPOINT ["dotnet", "MyBarber.Api.dll"]
