FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

COPY ["FamQuest/FamQuest.Api/FamQuest.Api.csproj", "FamQuest/FamQuest.Api/"]
COPY ["FamQuest/FamQuest.Core/FamQuest.Core.scproj", "FamQuest/FamQuest.Core/"]
COPY ["FamQuest/FamQuest.Infrastructure/FamQuest.Infrastructure.csproj", "FamQuest/FamQuest.Infrastructure/"]
COPY ["FamQuest/FamQuest. ", ""]
COPY *.sln ./

RUN dotnet restore "EFamQuest/FamQuest.API.csproj"

COPY . .

FROM build AS publish
WORKDIR "/src/FamQuest"
RUN dotnet publish "FamQuest.API.csproj" -c Release -o /app/publish /p:UseAppHost=false

FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS runtime
WORKDIR /app
EXPOSE 8080

COPY --from=publish /app/publish .

# Environment variable for Swagger
ENV ASPNETCORE_FAMQUEST=Development

ENTRYPOINT ["dotnet", "FamQuest.API.dll"]
