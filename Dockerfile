# Stage 1: Build .NET Core backend
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

# Copy csproj and restore dependencies
COPY ToDo.Api/ToDo.Api.csproj ./ToDo.Api/
RUN dotnet restore ToDo.Api/ToDo.Api.csproj

# Copy backend source files
COPY ToDo.Api/. ./ToDo.Api/
WORKDIR /src/ToDo.Api

# Build backend
RUN dotnet build ToDo.Api.csproj -c Release -o /app/build

# Stage 2: Build React frontend
FROM node:18 AS react-build
WORKDIR /app

# Copy package files and install dependencies
COPY todo-frontend/package*.json ./
RUN npm install --legacy-peer-deps

# Copy all frontend source files and build
COPY todo-frontend/. ./
RUN npm run build

# Stage 3: Publish backend
FROM build AS publish
RUN dotnet publish ToDo.Api.csproj -c Release -o /app/publish /p:UseAppHost=false

# Stage 4: Final runtime image
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS final
WORKDIR /app

# Set ASP.NET Core to listen on port 8080
ENV ASPNETCORE_URLS=http://+:8080

# Copy published backend files
COPY --from=publish /app/publish ./

# Copy React build output into wwwroot for static file serving
COPY --from=react-build /app/build ./wwwroot

# Expose port
EXPOSE 8080

# Run the backend
ENTRYPOINT ["dotnet", "ToDo.Api.dll"]
