
# Use .NET 10 SDK to compile
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build

# Set the working directory inside the container
WORKDIR /src

# Copy the project file separately
COPY ["CA 2.csproj", "./"]

# Restore Nuget dependencies
RUN dotnet restore "CA 2.csproj"

# Copy the remaining files
COPY . .

# Compile and publish the release version
RUN dotnet publish "CA 2.csproj" \
    -c Release \
    -o /app/publish \
    --no-restore \
    /p:UseAppHost=false


# Use the smaller ASP.NET Core image
FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS final

WORKDIR /app

# Render routes outside traffic to this port
ENV ASPNETCORE_URLS=http://0.0.0.0:10000

EXPOSE 10000

# Copy only the published application
COPY --from=build /app/publish .

# Start the API
ENTRYPOINT ["dotnet", "CA 2.dll"]
