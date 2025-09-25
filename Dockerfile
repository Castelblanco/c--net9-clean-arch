FROM mcr.microsoft.com/dotnet/sdk:9.0 AS base
WORKDIR /app

FROM base AS build
WORKDIR /build
COPY . ./
RUN dotnet restore
RUN dotnet publish -c Release -o ./publish /p:UseAppHost=false

FROM base AS deploy
COPY --from=build /build/publish ./publish
CMD [ "dotnet", "./publish/server-clean-arch.dll" ]
