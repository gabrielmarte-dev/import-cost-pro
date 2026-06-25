namespace ImportCostPro.Application.ViewModels.OrderProducts;

public class EditOrderProductViewModel : CreateOrderProductViewModel
{
    public int Id { get; set; }
    public string ProductName { get; set; } = string.Empty;
}

