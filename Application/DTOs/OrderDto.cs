public class OrderInsertDto
{
    public int TableId{get;set;}
    public string WaiterId{get;set;}
    public OrderStatus Status{get;set;}
}
public class OrderUpdateDto
{
    public int Id{get;set;}
    public int TableId{get;set;}
    public string WaiterId{get;set;}
    public OrderStatus Status{get;set;}
}
public class OrderGetDto
{
    public int Id{get;set;}
    public int TableId{get;set;}
    public string WaiterId{get;set;}
    public OrderStatus Status{get;set;}
    public DateTime CreatedAt{get;set;}=DateTime.UtcNow;
}
public class OrderGetWithTableAndWaiterJoinDto
{
    public int Id{get;set;}
    public int TableId{get;set;}
    public Table? Table{get;set;}
    public string WaiterId{get;set;}
    public ApplicationUser? Waiter{get;set;}
    public List<OrderItem> OrderItems{get;set;}=new();
    public Payment? Payment{get;set;}
    public OrderStatus Status{get;set;}
}