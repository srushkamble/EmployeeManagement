
# Stage 1: Runtime
FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS base
WORKDIR /app
ENV ASPNETCORE_HTTP_PORTS=8080
EXPOSE 8080

# Stage 2: Build
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

# Copy project files
COPY ["EmployeeManagement/EmployeeManagement.csproj", "EmployeeManagement/"]
COPY ["EmployeeManagement.BLL/EmployeeManagement.BLL.csproj", "EmployeeManagement.BLL/"]
COPY ["EmployeeManagement.DAL/EmployeeManagement.DAL.csproj", "EmployeeManagement.DAL/"]

# Restore dependencies
RUN dotnet restore "EmployeeManagement/EmployeeManagement.csproj"

# Copy source code
COPY . .

# Build and publish
WORKDIR "/src/EmployeeManagement"
RUN dotnet publish "EmployeeManagement.csproj" -c Release -o /app/publish /p:UseAppHost=false

# Stage 3: Final image
FROM base AS final
WORKDIR /app
COPY --from=build /app/publish .
ENTRYPOINT ["dotnet", "EmployeeManagement.dll"]
