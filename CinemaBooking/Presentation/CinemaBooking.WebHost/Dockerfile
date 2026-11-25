FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS base
WORKDIR /app
EXPOSE 8080
EXPOSE 8081

FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
ARG BUILD_CONFIGURATION=Release
WORKDIR /src
COPY ["Presentation/CinemaBooking.WebHost/CinemaBooking.WebHost.csproj", "Presentation/CinemaBooking.WebHost/"]
COPY ["Application/CinemaBooking.Application.Services/CinemaBooking.Application.Services.csproj", "Application/CinemaBooking.Application.Services/"]
COPY ["Application/CinemaBooking.Application.Models/CinemaBooking.Application.Models.csproj", "Application/CinemaBooking.Application.Models/"]
COPY ["Infrastructure/CinemaBooking.Infrastructure.EntityFramework/CinemaBooking.Infrastructure.EntityFramework.csproj", "Infrastructure/CinemaBooking.Infrastructure.EntityFramework/"]
COPY ["Domain/CinemaBooking.Domain/CinemaBooking.Domain.csproj", "Domain/CinemaBooking.Domain/"]
COPY ["Domain/CinemaBooking.ValueObjects/CinemaBooking.ValueObjects.csproj", "Domain/CinemaBooking.ValueObjects/"]
COPY ["Domain/CinemaBooking.Domain.Repositories.Abstractions/CinemaBooking.Domain.Repositories.Abstractions.csproj", "Domain/CinemaBooking.Domain.Repositories.Abstractions/"]
RUN dotnet restore "./Presentation/CinemaBooking.WebHost/CinemaBooking.WebHost.csproj"
COPY . .
WORKDIR "/src/Presentation/CinemaBooking.WebHost"
RUN dotnet build "./CinemaBooking.WebHost.csproj" -c $BUILD_CONFIGURATION -o /app/build

FROM build AS publish
ARG BUILD_CONFIGURATION=Release
RUN dotnet publish "./CinemaBooking.WebHost.csproj" -c $BUILD_CONFIGURATION -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "CinemaBooking.WebHost.dll"]
