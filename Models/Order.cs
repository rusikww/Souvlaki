namespace Souvlaki.Models;

public class Order
{
    public int Id { get; set; }
    public DateTime Date { get; set; }
    public int CustomerId { get; set; }
    public int EmployeeId { get; set; }
}