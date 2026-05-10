namespace Lab08_Yadira_Zeballos.DTOs.Order;

public class OrderDTO
{
    public int Id { get; set; }
    public string CustomerName { get; set; }
    public DateTime OrderDate { get; set; }
    public decimal TotalAmount { get; set; }
}