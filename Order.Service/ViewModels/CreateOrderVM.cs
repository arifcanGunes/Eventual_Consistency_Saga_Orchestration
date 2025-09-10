namespace Order.Service.ViewModels;

public class CreateOrderVM
{
    public int BuyerId { get; set; }
    public List<OrderItemVM> OrderItems { get; set; }
}