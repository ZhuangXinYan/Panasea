#See https://aka.ms/containerfastmode to understand how Visual Studio uses this Dockerfile to build your images for faster debugging.

FROM mcr.microsoft.com/dotnet/core/aspnet:3.1-buster-slim AS base
WORKDIR /app
EXPOSE 15320

COPY publish .
ENV ASPNETCORE_URLS http://0.0.0.0:15320
ENTRYPOINT ["dotnet", "Siia.MobileWeb.dll"]
