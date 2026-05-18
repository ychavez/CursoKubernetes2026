FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS base
WORKDIR /app
EXPOSE 8080
ENV ASPNETCORE_HTTP_PORTS=8080

FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src
COPY ["KubernetesCourse.Shop.Api/KubernetesCourse.Shop.Api.csproj", "KubernetesCourse.Shop.Api/"]
COPY ["KubernetesCourse.Shop.Application/KubernetesCourse.Shop.Application.csproj", "KubernetesCourse.Shop.Application/"]
COPY ["KubernetesCourse.Shop.Domain/KubernetesCourse.Shop.Domain.csproj", "KubernetesCourse.Shop.Domain/"]
COPY ["KubernetesCourse.Shop.Infrastructure/KubernetesCourse.Shop.Infrastructure.csproj", "KubernetesCourse.Shop.Infrastructure/"]
RUN dotnet restore "KubernetesCourse.Shop.Api/KubernetesCourse.Shop.Api.csproj"
COPY . .
WORKDIR "/src/KubernetesCourse.Shop.Api"
RUN dotnet publish "KubernetesCourse.Shop.Api.csproj" -c Release -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=build /app/publish .
ENTRYPOINT ["dotnet", "KubernetesCourse.Shop.Api.dll"]
