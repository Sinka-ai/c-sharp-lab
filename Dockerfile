# Используем официальный образ .NET SDK для сборки
FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build
WORKDIR /src

# Копируем csproj и восстанавливаем зависимости
COPY ["ToDoApp.csproj", "./"]
RUN dotnet restore "ToDoApp.csproj"

# Копируем остальные файлы и собираем проект
COPY . .
RUN dotnet publish "ToDoApp.csproj" -c Release -o /app/publish

# Используем легкий образ для запуска
FROM mcr.microsoft.com/dotnet/aspnet:9.0 AS final
WORKDIR /app
COPY --from=build /app/publish .

# Переменная окружения для указания порта (Render использует PORT)
ENV ASPNETCORE_URLS=http://+:8080
EXPOSE 8080

# Создаем директорию для БД и даем права (важно для Linux)
RUN mkdir -p /app/data && chmod 777 /app/data

# Точка входа
ENTRYPOINT ["dotnet", "ToDoApp.dll"]
