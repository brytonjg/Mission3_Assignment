using Mission3_Assignment;

List<FoodItem> foods = new List<FoodItem>();
bool cont = true;

while (cont) 
{
    Console.WriteLine("\nSelect what you want to do:");
    Console.WriteLine("1: Add Food Item");
    Console.WriteLine("2: Delete Food Items");
    Console.WriteLine("3: Print Current Food Items");
    Console.WriteLine("4: Exit the Program");
    string userSelection = Console.ReadLine();

    if (userSelection == "1")
    {
        Console.WriteLine("Enter Food Item Name: ");
        string name = Console.ReadLine();
        Console.WriteLine("Enter Food Item Category:");
        string category = Console.ReadLine();
        Console.WriteLine("Enter Food Item Quantity: ");
        int quantity = int.Parse(Console.ReadLine());
        Console.WriteLine("Enter Food Item Expiration Date: ");
        string expirationDate = Console.ReadLine();
        
        FoodItem newItem = new FoodItem(name, category, quantity, expirationDate);
        foods.Add(newItem);
        
        Console.WriteLine($"Food Item '{name}' Added."); 
    }
    else if (userSelection == "2")
    {
        
        if (foods.Count == 0)
        {
            Console.WriteLine("No food items to delete.");
        }
        else
        {
            Console.WriteLine("Current Food Items:");
            for (int i = 0; i < foods.Count; i++)
            {
                Console.WriteLine($"{i + 1}. {foods[i].Name}");
            }
            
            Console.WriteLine("Enter the Number of the item to delete: ");
            int index = int.Parse(Console.ReadLine()) - 1;

            if (index >= 0 && index < foods.Count)
            {
                string deletedName = foods[index].Name;
                foods.RemoveAt(index);
                Console.WriteLine($"Food Item '{deletedName}' Deleted.");
            }
            else
            {
                Console.WriteLine("Invalid selection.");
            }
        }
    }
    else if (userSelection == "3") 
    {
        if (foods.Count == 0)
        {
            Console.WriteLine("No food items in inventory.");
        }
        else
        {
            Console.WriteLine("\n=== Current Food Inventory ===");
            foreach (var food in foods)
            {
                Console.WriteLine($"\nName: {food.Name}");
                Console.WriteLine($"Category: {food.Category}");
                Console.WriteLine($"Quantity: {food.Quantity}");
                Console.WriteLine($"Expiration Date: {food.ExpirationDate}");
            }
        }
    }
    else if (userSelection == "4")
    {
        Console.WriteLine("Exiting program. Goodbye!");
        cont = false;
    }
    else
    {
        Console.WriteLine("Invalid choice. Please select 1-4.");
    }
}