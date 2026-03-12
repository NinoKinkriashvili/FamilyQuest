FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

COPY ["EventManagement/EventManagement.API.csproj", "EventManagement/"]
COPY ["EventManagement.Application/EventManagement.Application.csproj", "EventManagement.Application/"]
COPY ["EventManagement.Domain/EventManagement.Domain.csproj", "EventManagement.Domain/"]
COPY ["EventManagement.Infrastructure/EventManagement.Infrastructure.csproj", "EventManagement.Infrastructure/"]
COPY ["EventManagement.Persistence/EventManagement.Persistence.csproj", "EventManagement.Persistence/"]
COPY *.sln ./ 

RUN dotnet restore "EventManagement/EventManagement.API.csproj"

COPY . .

FROM build AS publish
WORKDIR "/src/EventManagement"
RUN dotnet publish "EventManagement.API.csproj" -c Release -o /app/publish /p:UseAppHost=false

FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS runtime
WORKDIR /app
EXPOSE 8080

COPY --from=publish /app/publish .

# Environment variable for Swagger
ENV ASPNETCORE_ENVIRONMENT=Development

ENTRYPOINT ["dotnet", "EventManagement.API.dll"]
