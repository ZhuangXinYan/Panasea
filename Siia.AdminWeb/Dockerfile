# 请参阅 https://aka.ms/customizecontainer 以了解如何自定义调试容器，以及 Visual Studio 如何使用此 Dockerfile 生成映像以更快地进行调试。

# 此阶段用于在快速模式(默认为调试配置)下从 VS 运行时
FROM mcr.microsoft.com/dotnet/aspnet:3.1 AS base
WORKDIR /app
EXPOSE 8080


# 此阶段用于生成服务项目
FROM mcr.microsoft.com/dotnet/sdk:3.1 AS build
ARG BUILD_CONFIGURATION=Release
WORKDIR /src
COPY ["Siia.AdminWeb/Siia.AdminWeb.csproj", "Siia.AdminWeb/"]
COPY ["Siia.AutofacIoc/Siia.AutofacIoc.csproj", "Siia.AutofacIoc/"]
COPY ["Siia.AutoMapper/Siia.AutoMapper.csproj", "Siia.AutoMapper/"]
COPY ["Siia.Model/Siia.Model.csproj", "Siia.Model/"]
COPY ["Siia.DataCore/Siia.DataCore.csproj", "Siia.DataCore/"]
COPY ["Siia.Common/Siia.Common.csproj", "Siia.Common/"]
COPY ["Siia.IRepository/Siia.IRepository.csproj", "Siia.IRepository/"]
COPY ["Siia.IServices/Siia.IService.csproj", "Siia.IServices/"]
COPY ["Siia.Repository/Siia.Repository.csproj", "Siia.Repository/"]
COPY ["Siia.Service/Siia.Service.csproj", "Siia.Service/"]
COPY ["Siia.RedisCache/Siia.RedisCache.csproj", "Siia.RedisCache/"]
COPY ["Siia.ThirdPartyService/Siia.ThirdPartyService.csproj", "Siia.ThirdPartyService/"]
RUN dotnet restore "./Siia.AdminWeb/Siia.AdminWeb.csproj"
COPY . .
WORKDIR "/src/Siia.AdminWeb"
RUN dotnet build "./Siia.AdminWeb.csproj" -c $BUILD_CONFIGURATION -o /app/build

# 此阶段用于发布要复制到最终阶段的服务项目
FROM build AS publish
ARG BUILD_CONFIGURATION=Release
RUN dotnet publish "./Siia.AdminWeb.csproj" -c $BUILD_CONFIGURATION -o /app/publish /p:UseAppHost=false

# 此阶段在生产中使用，或在常规模式下从 VS 运行时使用(在不使用调试配置时为默认值)
FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "Siia.AdminWeb.dll"]