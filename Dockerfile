FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build
WORKDIR /src

COPY ["iLokal/iLokal.csproj", "iLokal/"]
RUN dotnet restore "iLokal/iLokal.csproj"

COPY . .
WORKDIR /src/iLokal
RUN dotnet publish "iLokal.csproj" -c Release -o /app/publish /p:UseAppHost=false

FROM mcr.microsoft.com/dotnet/aspnet:9.0 AS final
WORKDIR /app
COPY --from=build /app/publish .

EXPOSE 8080
CMD ["sh", "-c", "exec dotnet iLokal.dll --urls http://0.0.0.0:${PORT:-8080}"]
