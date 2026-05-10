using Lab08_Yadira_Zeballos.DTOs.Client;
using Lab08_Yadira_Zeballos.DTOs.Order;
using Lab08_Yadira_Zeballos.DTOs.OrderDetail;
using Lab08_Yadira_Zeballos.DTOs.Product;

namespace Lab08_Yadira_Zeballos.Controllers;

public class LinqController
{
    public List<ProductDTO> Products { get; set; }
    public List<ClientDTO> Client { get; set; }
    public List<OrderDTO> Order { get; set; }
    public List<OrderDetailDTO> Orderdetail { get; set; }

    
}

