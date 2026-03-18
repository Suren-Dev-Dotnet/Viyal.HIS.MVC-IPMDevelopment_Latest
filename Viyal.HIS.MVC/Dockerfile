#See https://aka.ms/customizecontainer to learn how to customize your debug container and how Visual Studio uses this Dockerfile to build your images for faster debugging.

FROM mcr.microsoft.com/dotnet/aspnet:6.0 AS base
WORKDIR /app
EXPOSE 80
EXPOSE 443

FROM mcr.microsoft.com/dotnet/sdk:6.0 AS build
WORKDIR /src
COPY ["Viyal.HIS.MVC/Viyal.HIS.MVC.csproj", "Viyal.HIS.MVC/"]
RUN dotnet restore "Viyal.HIS.MVC/Viyal.HIS.MVC.csproj"
COPY . .
WORKDIR "/src/Viyal.HIS.MVC"
RUN dotnet build "Viyal.HIS.MVC.csproj" -c Release -o /app/build

FROM build AS publish
RUN dotnet publish "Viyal.HIS.MVC.csproj" -c Release -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "Viyal.HIS.MVC.dll"]