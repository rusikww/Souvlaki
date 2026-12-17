USE Souvlaki;
GO

SELECT * FROM Customers;
SELECT * FROM Employees;
SELECT * FROM Categories;
SELECT * FROM Products;
SELECT * FROM Orders;
SELECT * FROM OrderItems;
SELECT * FROM Payments;
SELECT * FROM PaymentMethods;

SELECT o.Id, c.Name AS Customer, p.Name AS Product,
       i.Quantity, i.Price, i.Quantity * i.Price AS Total
FROM Orders o
JOIN Customers c ON c.Id = o.CustomerId
JOIN OrderItems i ON i.OrderId = o.Id
JOIN Products p ON p.Id = i.ProductId
ORDER BY o.Id;

SELECT o.Id, SUM(i.Price * i.Quantity) AS OrderTotal,
       (SELECT SUM(p.Amount) FROM Payments p WHERE p.OrderId = o.Id) AS Paid
FROM Orders o
JOIN OrderItems i ON i.OrderId = o.Id
GROUP BY o.Id
ORDER BY o.Id;
