# 🌡️ TemperatureControlSystem

[![.NET](https://img.shields.io/badge/.NET-8.0-blue?logo=dotnet)](https://dotnet.microsoft.com/)
[![C#](https://img.shields.io/badge/C%23-12.0-purple?logo=csharp)](https://docs.microsoft.com/en-us/dotnet/csharp/)
[![Avalonia UI](https://img.shields.io/badge/Avalonia_UI-11.0-orange?logo=avaloniaui)](https://avaloniaui.net/)
[![Platforms](https://img.shields.io/badge/Platforms-Windows,_Android-green)](#)
[![License: MIT](https://img.shields.io/badge/License-MIT-yellow.svg)](https://opensource.org/licenses/MIT)

**Кроссплатформенная система для автоматизированного учёта температурного режима хранения лекарственных средств в медицинских учреждениях.**

---

## 🎯 Цель проекта

Данный проект разработан для **ГБУЗ АО «Архангельский клинический онкологический диспансер»** с целью замены бумажных журналов регистрации температуры в холодильниках с вакцинами, инсулинами и химиопрепаратами. Система обеспечивает контроль соблюдения нормативных требований и оперативное оповещение о нарушениях температурного режима.

## 🛠 Технологии и архитектура

**Стек:**
- **Фреймворк:** .NET 8.0 LTS
- **Язык:** C# 12.0
- **UI-платформа:** Avalonia UI 11.0 (кроссплатформенный MVVM-фреймворк)
- **Платформы:** Windows 10/11, Android 8.0+
- **База данных:** Microsoft SQL Server
- **ORM:** Entity Framework Core 6
- **Библиотеки:**
  - CommunityToolkit.Mvvm – реализация паттерна MVVM
  - LiveChartsCore.SkiaSharpView.Avalonia – построение интерактивных графиков
  - QuestPDF – генерация PDF-отчётов
  - BCrypt.Net-Next – хеширование паролей
  - Microsoft.Extensions.DependencyInjection – внедрение зависимостей

**Архитектура:**
Проект построен на паттерне **MVVM** (Model-View-ViewModel) с использованием CommunityToolkit.Mvvm, что обеспечивает четкое разделение логики приложения и пользовательского интерфейса. Навигация организована через сервис NavigationService.

**Структура решения:**
1. **`TemperatureControlSystem`** — основная библиотека с моделями, ViewModel и бизнес-логикой.
2. **`TemperatureControlSystem.Desktop`** — проект для Windows.
3. **`TemperatureControlSystem.Android`** — проект для Android.

## ⚡️ Основной функционал

### Для медицинского персонала:
- ✅ Авторизация с разделением ролей (Admin/User)
- ✅ Дашборд с цветовой индикацией состояния холодильников
- ✅ Просмотр детальной информации по каждому холодильнику
- ✅ Добавление новых измерений с автоматической проверкой допустимого диапазона
- ✅ Просмотр истории измерений с фильтрацией по дате, холодильнику, статусу
- ✅ Формирование отчётов (журнал учета, нарушения, сводка) с экспортом в Excel (CSV) и PDF

### Для администратора:
- ✅ Управление пользователями
- ✅ Управление локациями и холодильниками
- ✅ Просмотр и анализ всех данных системы

## 🗄 База данных

**СУБД:** Microsoft SQL Server  
**Доступ к данным:** Entity Framework Core 6

Основные сущности:
- `Users` — пользователи системы (логин, хеш пароля, роль)
- `Locations` — локации (отделения больницы)
- `Refrigerators` — холодильники (название, допустимый диапазон температур, локация)
- `Measurements` — измерения температуры (значение, дата/время, статус, примечание)

## 🚀 Как запустить локально

### Предварительные требования

- Установленный **.NET 8.0 SDK**
- **Visual Studio 2022** с рабочими нагрузками:
  - Разработка классических приложений .NET
  - Разработка мобильных приложений на .NET (MAUI) – для Android
- **Microsoft SQL Server** (Express или выше)
- **SQL Server Management Studio (SSMS)** – для работы с БД

### Шаги для запуска

1.  **Клонируйте репозиторий:**
    ```bash
    git clone https://github.com/GSEvgenievich/TemperatureControlSystem.git
    cd TemperatureControlSystem
    ```

2.  **Настройте базу данных:**
    - Откройте SSMS и создайте новую базу данных (например, `TemperatureDB`).
    - Выполните скрипт создания таблиц (если он есть в репозитории) или используйте миграции Entity Framework.
    - Обновите строку подключения в `appsettings.json` или через User Secrets.

3.  **Откройте решение:**
    - Запустите `TemperatureControlSystem.sln` в Visual Studio 2022.

4.  **Выберите целевой проект:**
    - Для Windows: `TemperatureControlSystem.Desktop`
    - Для Android: `TemperatureControlSystem.Android`

5.  **Восстановите зависимости и запустите:**
    - Нажмите `F5` или используйте `dotnet run`.

## 📱 Скриншоты

*(Добавьте скриншоты вашего приложения)*

## 📬 Контакты

- **Telegram:** [@Siezap](https://t.me/SIezap)
- **Email:** Stepan.geras2006@yandex.ru
- **GitHub:** [github.com/GSEvgenievich](https://github.com/GSEvgenievich)

## 📄 Лицензия

Проект распространяется по лицензии MIT.
