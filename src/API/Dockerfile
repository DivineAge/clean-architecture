FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS base
USER app
WORKDIR /app
EXPOSE 8080

FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
ARG BUILD_CONFIGURATION=Release
WORKDIR /src

COPY ["src/API/API.csproj", "src/API/"]
COPY ["src/Common/Test.Common.Application/Test.Common.Application.csproj", "src/Common/Test.Common.Application/"]
COPY ["src/Common/Test.Common.Domain/Test.Common.Domain.csproj", "src/Common/Test.Common.Domain/"]
COPY ["src/Common/Test.Common.Infrastructure/Test.Common.Infrastructure.csproj", "src/Common/Test.Common.Infrastructure/"]
COPY ["src/Common/Test.Common.Presentation/Test.Common.Presentation.csproj", "src/Common/Test.Common.Presentation/"]

RUN dotnet restore "src/API/API.csproj"

COPY . .
WORKDIR /src/src/API
RUN dotnet build "API.csproj" -c $BUILD_CONFIGURATION -o /app/build

FROM build AS publish
ARG BUILD_CONFIGURATION=Release
RUN dotnet publish "API.csproj" -c $BUILD_CONFIGURATION -o /app/publish /p:UseAppHost=false

FROM base AS final
USER root
WORKDIR /app
RUN apt-get update \
    && apt-get install -y --no-install-recommends libgssapi-krb5-2 \
    && rm -rf /var/lib/apt/lists/*
COPY --from=publish /app/publish .
USER app
ENTRYPOINT ["dotnet", "API.dll"]
