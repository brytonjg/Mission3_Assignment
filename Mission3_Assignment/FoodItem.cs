namespace Mission3_Assignment;

public class FoodItem
{
    // Properties to store the data
    public string Name { get; set; }
    public string Category { get; set; }
    public int Quantity { get; set; }
    public string ExpirationDate { get; set; }
    
    // Constructor that accepts parameters
    public FoodItem(string name, string category, int quantity, string expirationDate)
    {
        Name = name;
        Category = category;
        Quantity = quantity;
        ExpirationDate = expirationDate;
    }
}
   
