# МебельОрг (MebelOrg)

![.NET Framework](https://img.shields.io/badge/.NET%20Framework-4.7.2-512BD4?logo=dotnet&logoColor=white)
![Platform](https://img.shields.io/badge/Platform-Windows%20WinForms-0078D4?logo=windows&logoColor=white)
![Database](https://img.shields.io/badge/Database-MS%20SQL%20Server-CC2927?logo=microsoftsqlserver&logoColor=white)
![License](https://img.shields.io/badge/License-MIT-green.svg)

Настольное приложение на **C# (Windows Forms)** для управления каталогом товаров и заказами мебельного магазина **ООО «МебельОрг»** с хранением данных в **Microsoft SQL Server**.

## Скриншоты

### Окно входа
![Окно входа МебельОрг](docs/screenshots/login.png)

### Каталог товаров (пример данных из `Database/02_InsertData.sql`)
![Каталог товаров МебельОрг](docs/screenshots/catalog.png)

## Возможности

- **Авторизация и гостевой режим**: вход по логину и паролю либо просмотр каталога без авторизации.
- **Разграничение прав по ролям**:
  - **Гость / Авторизированный клиент** — просмотр списка товаров.
  - **Менеджер** — поиск по всем текстовым полям, сортировка (по цене и остатку), фильтрация по диапазону скидки, просмотр списка заказов.
  - **Администратор** — полный CRUD товаров (с загрузкой и автоматическим масштабированием изображений до `300×200`) и заказов.
- **Подсветка строк каталога**:
  - нет в наличии (`StockQuantity == 0`) — серый фон (`LightGray`);
  - скидка более `15%` — фон `#008080` и контрастный светлый текст;
  - при наличии скидки исходная цена отображается перечёркнутой, рядом выводится итоговая цена.
- **Контроль целостности**:
  - нельзя удалить товар, который присутствует в заказах;
  - создание/редактирование заказа и его позиции выполняется в одной SQL-транзакции;
  - проверка уникальности артикула до сохранения изображения товара на диск.

## Технологический стек

- **Язык и UI**: C#, Windows Forms, .NET Framework 4.7.2
- **Доступ к данным**: ADO.NET (`System.Data.SqlClient`), `System.Configuration`
- **СУБД**: Microsoft SQL Server (SQLEXPRESS / LocalDB)
- **Сборка**: Visual Studio / MSBuild (`.sln` + классический `.csproj`, без внешних NuGet-пакетов)

## Структура проекта

```text
Furniture-organization/
├── Database/
│   ├── 01_CreateDatabase.sql   # Создание БД MebelOrgDB и всех таблиц
│   └── 02_InsertData.sql       # Заполнение справочников, товаров, пользователей и заказов
├── MebelOrg/
│   ├── App.config              # Строка подключения MebelOrgDB
│   ├── Data/
│   │   └── DatabaseHelper.cs   # Авторизация, справочники и CRUD-операции (SQL + транзакции)
│   ├── Forms/
│   │   ├── LoginForm.*         # Экран входа и гостевого доступа
│   │   ├── MainForm.*          # Главный каталог товаров с поиском, фильтром и сортировкой
│   │   ├── ProductEditForm.*   # Добавление и редактирование товара с изображением
│   │   ├── OrderListForm.*     # Список заказов
│   │   └── OrderEditForm.*     # Добавление и редактирование заказа
│   ├── Models/
│   │   ├── Order.cs
│   │   ├── OrderItem.cs
│   │   ├── Product.cs
│   │   └── User.cs
│   ├── Properties/
│   │   └── AssemblyInfo.cs
│   ├── Resources/              # Иконка, логотип-заглушка и фото товаров (1.JPG–10.JPG)
│   ├── MebelOrg.csproj
│   └── Program.cs              # Точка входа и безопасная загрузка ресурсов
├── MebelOrg.sln
├── LICENSE
└── README.md
```

## Требования

- Windows 10/11
- [.NET Framework 4.7.2 Developer Pack](https://dotnet.microsoft.com/download/dotnet-framework/net472) (для сборки) и среда выполнения .NET Framework 4.7.2
- Visual Studio 2019/2022/2026 (с рабочей нагрузкой «Разработка классических приложений .NET») или Build Tools / `MSBuild.exe`
- Microsoft SQL Server (например, SQL Server Express или LocalDB)

## Установка и запуск

### 1. Клонирование

```powershell
git clone https://github.com/Crown350/MebelOrg.git
cd MebelOrg
```

### 2. Подготовка базы данных

Выполните SQL-скрипты по порядку в **SQL Server Management Studio (SSMS)** (или через `sqlcmd` с указанием кодировки UTF-8 `-f 65001`):

```powershell
sqlcmd -S ".\SQLEXPRESS" -E -f 65001 -i Database\01_CreateDatabase.sql
sqlcmd -S ".\SQLEXPRESS" -E -f 65001 -i Database\02_InsertData.sql
```

> **Внимание:** `01_CreateDatabase.sql` пересоздаёт базу данных `MebelOrgDB` (если она уже существует, старая БД будет удалена).

### 3. Настройка подключения

При необходимости обновите параметр `Data Source` в [`MebelOrg/App.config`](MebelOrg/App.config):

```xml
<add name="MebelOrgDB"
     connectionString="Data Source=.\SQLEXPRESS;Initial Catalog=MebelOrgDB;Integrated Security=True"
     providerName="System.Data.SqlClient" />
```

Для LocalDB используйте `Data Source=(localdb)\MSSQLLocalDB`.

### 4. Сборка и запуск

**Через Visual Studio:** откройте `MebelOrg.sln`, выберите конфигурацию `Debug` или `Release` и нажмите `F5`.

**Через MSBuild (PowerShell):**

```powershell
msbuild MebelOrg.sln /p:Configuration=Release /t:Rebuild
.\MebelOrg\bin\Release\MebelOrg.exe
```

При сборке папка `MebelOrg\Resources` автоматически копируется рядом с `MebelOrg.exe`.

## Учебные учётные записи

Скрипт `Database/02_InsertData.sql` добавляет тестовые аккаунты для проверки ролей:

| Роль | Логин | Пароль |
| --- | --- | --- |
| Администратор | `94d5ous@gmail.com` | `uzWC67` |
| Менеджер | `ptec8ym@yahoo.com` | `LdNyos` |
| Авторизированный клиент | `yzls62@outlook.com` | `JlFRCZ` |

> **Примечание по безопасности:** проект является учебным. Пароли в таблице `Users` хранятся в открытом виде в соответствии с учебной схемой БД. Перед использованием в реальной системе необходимо добавить хеширование паролей (например, PBKDF2/Argon2/BCrypt) и аудит доступа.

## Проверка и известные ограничения

- **Автоматические тесты** в репозитории отсутствуют; проверка выполняется сборкой `MebelOrg.sln` и ручным тестированием сценариев работы с БД.
- **Платформа**: только Windows (используются Windows Forms и `.NET Framework 4.7.2`).
- **Редактирование заказа**: форма `OrderEditForm` работает с первой позицией заказа (дополнительные позиции существующего заказа в БД сохраняются без изменений).
- **Изображения товаров**: при замене изображения старый файл удаляется из каталога `Resources` только после успешного сохранения записи в БД.

## Лицензия

Проект распространяется под лицензией [MIT](LICENSE).
