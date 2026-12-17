# Модуль 1. База данных

Исходные данные находятся в README.md. В одном заказе могли находиться сразу несколько блюд. Имена, телефоны и категории повторялись.

## Нормализация

- В первой нормальной форме каждое блюдо заказа хранится отдельной строкой.
- Во второй нормальной форме сведения о блюдах и самих заказах вынесены в отдельные таблицы.
- В третьей нормальной форме сведения о клиентах, сотрудниках, категориях и способах оплаты хранятся отдельно. Цена в составе заказа — цена на момент покупки.

## ER-диаграмма

```mermaid
erDiagram
    Categories ||--o{ Products : CategoryId
    Customers ||--o{ Orders : CustomerId
    Employees ||--o{ Orders : EmployeeId
    Orders ||--o{ OrderItems : OrderId
    Products ||--o{ OrderItems : ProductId
    Orders ||--o{ Payments : OrderId
    PaymentMethods ||--o{ Payments : PaymentMethodId
    Customers {
        int Id PK
        string Name
        string Phone
    }
    Employees {
        int Id PK
        string Name
    }
    Categories {
        int Id PK
        string Name
    }
    PaymentMethods {
        int Id PK
        string Name
    }
    Products {
        int Id PK
        string Name
        decimal Price
        int CategoryId FK
    }
    Orders {
        int Id PK
        datetime Date
        int CustomerId FK
        int EmployeeId FK
    }
    OrderItems {
        int Id PK
        int OrderId FK
        int ProductId FK
        int Quantity
        decimal Price
    }
    Payments {
        int Id PK
        int OrderId FK
        int PaymentMethodId FK
        decimal Amount
    }
```

## Миграции

Первая миграция создаёт 8 таблиц и внешние ключи. Вторая переносит все 8 заказов из ТЗ в нормализованные таблицы.

В PowerShell из папки проекта:

```powershell
$env:Path += ";$env:USERPROFILE\.dotnet\tools"
sqllocaldb start MSSQLLocalDB
dotnet build
dotnet ef migrations list
dotnet ef database update
```

Ожидаемое количество записей после первого применения миграций:

| Таблица | Записей |
|---|---:|
| Customers | 4 |
| Employees | 2 |
| Categories | 2 |
| PaymentMethods | 3 |
| Products | 6 |
| Orders | 8 |
| OrderItems | 13 |
| Payments | 8 |

Для отчёта нужны настоящие скриншоты исходной таблицы из README, ER-диаграммы, результата миграций и таблиц SQL Server. Скриншоты следует сделать после локального запуска.
