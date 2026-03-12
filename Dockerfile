FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build
WORKDIR /src

COPY ["FamQuest/FamQuest.Api/FamQuest.Api.csproj", "FamQuest/FamQuest.Api/"]
COPY ["FamQuest/FamQuest.Core/FamQuest.Core.csproj", "FamQuest/FamQuest.Core/"]
COPY ["FamQuest/FamQuest.Infrastructure/FamQuest.Infrastructure.csproj", "FamQuest/FamQuest.Infrastructure/"]
COPY *.sln ./

RUN dotnet restore "FamQuest/FamQuest.Api/FamQuest.Api.csproj"

COPY . .

FROM build AS publish
WORKDIR /src/FamQuest/FamQuest.Api
RUN dotnet publish "FamQuest.Api.csproj" -c Release -o /app/publish /p:UseAppHost=false

FROM mcr.microsoft.com/dotnet/aspnet:9.0 AS runtime
WORKDIR /app
EXPOSE 8080

COPY --from=publish /app/publish .

ENV ASPNETCORE_ENVIRONMENT=Development
ENV ASPNETCORE_URLS=http://+:8080

ENTRYPOINT ["dotnet", "FamQuest.Api.dll"]