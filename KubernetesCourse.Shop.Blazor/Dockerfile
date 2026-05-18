FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS base
WORKDIR /app
EXPOSE 8080
ENV ASPNETCORE_HTTP_PORTS=8080

FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src
COPY ["KubernetesCourse.Shop.Blazor/KubernetesCourse.Shop.Blazor.csproj", "KubernetesCourse.Shop.Blazor/"]
RUN dotnet restore "KubernetesCourse.Shop.Blazor/KubernetesCourse.Shop.Blazor.csproj"
COPY . .
WORKDIR "/src/KubernetesCourse.Shop.Blazor"
RUN dotnet publish "KubernetesCourse.Shop.Blazor.csproj" -c Release -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=build /app/publish .
ENTRYPOINT ["dotnet", "KubernetesCourse.Shop.Blazor.dll"]
