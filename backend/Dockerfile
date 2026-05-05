FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src
COPY src/SkipBo.Core/SkipBo.Core.csproj src/SkipBo.Core/
COPY src/SkipBo.Api/SkipBo.Api.csproj src/SkipBo.Api/
RUN dotnet restore src/SkipBo.Api/SkipBo.Api.csproj
COPY src/ src/
RUN dotnet publish src/SkipBo.Api/SkipBo.Api.csproj -c Release -o /app --no-restore

FROM mcr.microsoft.com/dotnet/aspnet:10.0
WORKDIR /app
COPY --from=build /app .
ENV ASPNETCORE_URLS=http://+:8080
EXPOSE 8080
USER app
ENTRYPOINT ["dotnet", "SkipBo.Api.dll"]
