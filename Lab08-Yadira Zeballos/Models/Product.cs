using System;
using System.Collections.Generic;

namespace Lab08_Yadira_Zeballos.Models;

public partial class Product
{
    public int Productid { get; set; }

    public string Name { get; set; } = null!;

    public string? Description { get; set; }

    public decimal Price { get; set; }

    public virtual ICollection<OrderDetail> Orderdetails { get; set; } = new List<OrderDetail>();
}
