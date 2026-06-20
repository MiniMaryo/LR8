# Лабораторная работа 8

## Фильтрация и сортировка табличных данных

Выполнил: Кунёв Антон

### Описание работы

В лабораторной работе сделано Windows Forms приложение на C# для работы с базой данных `Rent_Mall`.
Программа выводит таблицу павильонов `Pavilion`, позволяет фильтровать данные и сортировать записи.

### Что реализовано

- подключение к базе данных `Rent_Mall` через Entity Framework;
- модель для таблиц `Mall`, `Pavilion`, `Rent`, `Tenants`, `Workers`;
- вывод данных таблицы `Pavilion` в `DataGridView`;
- фильтрация записей по всем отображаемым столбцам таблицы;
- выбор столбца для сортировки через `ComboBox`;
- переключение сортировки по возрастанию и убыванию через `CheckBox`.

### Структура проекта

- `LabWork8.slnx` - файл решения Visual Studio;
- `LabWork8_Kunev_Anton` - основной проект Windows Forms;
- `Rent_Mall.sql` - скрипт для создания и заполнения базы данных;
- `FolderModel` - классы Entity Framework;
- `MainForm` - форма с таблицей, фильтрацией и сортировкой.

### Как запустить

1. Открыть SQL Server Management Studio.
2. Подключиться к SQL Server, например `localhost\SQLEXPRESS`.
3. Выполнить скрипт `Rent_Mall.sql`.
4. Открыть `LabWork8.slnx` в Visual Studio.
5. Проверить строку подключения в `LabWork8_Kunev_Anton/App.config`.
   По умолчанию используется:

```xml
data source=localhost\SQLEXPRESS;initial catalog=Rent_Mall;integrated security=True
```

6. Если Visual Studio попросит, восстановить NuGet-пакеты.
7. Запустить проект.

### Примечание

Если база создана на другом экземпляре SQL Server, нужно заменить `data source` в `App.config` на своё имя сервера.
