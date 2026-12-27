# Приложение для создания комментариев

Веб-приложение для создания и просмотра комментариев.

## Технологический стек

-   **Frontend:** Angular
-   **Backend:** C# / ASP.NET Core Web API
-   **Обмен данными:** HTTP / REST API
-   **Формат данных:** JSON

## Основные возможности

-   Просмотр списка комментариев.
-   Добавление нового комментария.
-   Получение комментариев через REST API.
-   Валидация вводимых данных на клиентской и серверной сторонах.

## Структура проекта

Примерная структура решения:

``` text
project/
├── frontend/                 # Angular-приложение
│   ├── src/
│   ├── comment-list/
│   ├── comment-item/
│   ├── comment-form/
│   ├── comment-captcha/
│   ├── angular.json
│   └── package.json
│
├── backend/                  # ASP.NET Core Web API
│   ├── Controllers/
│   ├── Models/
│   ├── Services/
│   ├── Data/
│   ├── ViewModel/
│   └── *.csproj
│
└── README.md
```


## Требования

Для запуска проекта установите:

-   Node.js и npm;
-   Angular CLI;
-   .NET SDK 

Проверить установленные версии можно командами:

``` bash
node --version
npm --version
ng version
dotnet --version
```

## Запуск

1.  Перейдите в каталог backend:

    ``` bash
    cd Comments.Server
    ```

2.  При необходимости настройте строку подключения и другие параметры в
    `appsettings.json` или `appsettings.Development.json`.

3.  Восстановите зависимости и запустите приложение:

    ``` bash
    dotnet restore
    dotnet run
    ```

4.  Адрес API и порт будут выведены в консоль.

## API

Ниже приведён REST API

  Метод    Маршрут                Назначение
  -------- ---------------------- ------------------------------
  GET      `/api/comments`        Получить список комментариев
  GET      `/api/comments/{id}`   Получить комментарий по ID
  POST     `/api/comments`        Создать комментарий
  PUT      `/api/comments/{id}`   Изменить комментарий
  DELETE   `/api/comments/{id}`   Удалить комментарий


## Конфигурация

Перед запуском проверьте:

-   порт и URL Backend;
-   параметры CORS, чтобы Frontend мог обращаться к Backend;

## Сборка

Сборка:

``` bash
cd Comments.Server
dotnet publish -c Release
```
