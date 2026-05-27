# syntax=docker/dockerfile:1

FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build
WORKDIR /src

COPY KB.SPMS.sln ./
COPY KB.SPMS.API/KB.SPMS.API.csproj KB.SPMS.API/
COPY KB.SPMS.Service/KB.SPMS.Service.csproj KB.SPMS.Service/
RUN dotnet restore KB.SPMS.sln

COPY . .
RUN dotnet publish KB.SPMS.API/KB.SPMS.API.csproj \
    -c Release \
    -o /app/publish \
    /p:UseAppHost=false

FROM mcr.microsoft.com/dotnet/aspnet:9.0 AS final
WORKDIR /app

ENV ASPNETCORE_URLS=http://+:8080
EXPOSE 8080

COPY --from=build /app/publish ./
ENTRYPOINT ["dotnet", "KB.SPMS.API.dll"]
