# syntax=docker/dockerfile:1
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

COPY ["YK.LanguageLearn.slnx", "./"]
COPY ["src/YK.Domain/YK.Domain.csproj",             "src/YK.Domain/"]
COPY ["src/YK.SharedKernel/YK.SharedKernel.csproj", "src/YK.SharedKernel/"]
COPY ["src/YK.Application/YK.Application.csproj",   "src/YK.Application/"]
COPY ["src/YK.Infrastructure/YK.Infrastructure.csproj", "src/YK.Infrastructure/"]
COPY ["src/YK.Presentation/YK.Presentation.csproj", "src/YK.Presentation/"]

RUN dotnet restore "src/YK.Presentation/YK.Presentation.csproj"

COPY . .
WORKDIR /src/src/YK.Presentation
RUN dotnet publish -c Release -o /app/publish --no-restore

FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS final
WORKDIR /app

RUN groupadd -r appgroup && useradd -r -g appgroup appuser

COPY --from=build /app/publish .
RUN mkdir -p /app/wwwroot/uploads && chown -R appuser:appgroup /app

USER appuser
EXPOSE 8080

ENTRYPOINT ["dotnet", "YK.Presentation.dll"]
