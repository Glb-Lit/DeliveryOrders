FROM mcr.microsoft.com/dotnet/aspnet:9.0 AS base
WORKDIR /app
EXPOSE 8080
EXPOSE 8081


# Этот этап используется для сборки проекта службы
FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build
ARG BUILD_CONFIGURATION=Release
WORKDIR /src
COPY ["Delivery.Core/Delivery.Core.csproj", "Delivery.Core/"]
COPY ["Delivery.Infrastructure/Delivery.Infrastructure.csproj", "Delivery.Infrastructure/"]
COPY ["Delivery.Application/Delivery.Application.csproj", "Delivery.Application/"]
COPY ["Delivery.Web/Delivery.Web.csproj", "Delivery.Web/"]

RUN dotnet restore "./Delivery.Web/Delivery.Web.csproj"
COPY . .
WORKDIR "/src/Delivery.Web"
RUN dotnet build "./Delivery.Web.csproj" -c $BUILD_CONFIGURATION -o /app/build

# Этот этап используется для публикации проекта службы, который будет скопирован на последний этап
FROM build AS publish
ARG BUILD_CONFIGURATION=Release
RUN dotnet publish "./Delivery.Web.csproj" -c $BUILD_CONFIGURATION -o /app/publish /p:UseAppHost=false

# Этот этап используется в рабочей среде или при запуске из VS в обычном режиме (по умолчанию, когда конфигурация отладки не используется)
FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "Delivery.Web.dll"]