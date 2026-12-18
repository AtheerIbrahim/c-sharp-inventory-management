namespace InventoryManagement;
public class Store
{
    private List<Item> items = new List<Item>(); // data storage
    private int capacity;
    public Store(int capacity)
    {
        this.capacity = capacity;
    }

    public void AddItem(Item item)
    {
        if (items.Count >= capacity)
        {
            Console.WriteLine($"Error!!! inventory reached the maximum capacity, not allowed to add more items.");
        }
        else
        {
            bool IsItemExist = items.Any( i => i.Name == item.Name);
            if (IsItemExist)
            {
                Console.WriteLine("Error!!! item already exist.");
            }
            else
            {
                items.Add(item);
                Console.WriteLine("Item added successfully");
            }
        }
    }

    public void DeleteItem(string name)
    {
        Item? DeletedItem = items.FirstOrDefault( i => i.Name == name);
        if (DeletedItem == null)
        {
            Console.WriteLine($"Item: {name}, not found.");
        }
        else
        {
            items.Remove(DeletedItem);
            Console.WriteLine($"Item: {name}, deleted successfully.");
        }
    }
    
    public int GetCurrentVolume()
    {
        return items.Sum( i => i.Quantity);
    }
    
    
    public void FindItemByName(string name)
    {
        Item? selectedItem = items.Find(i => i.Name == name);
        if (selectedItem == null)
        {
            Console.WriteLine($"{name} not found!");
        }
        else
        {
            Console.WriteLine(selectedItem);
        }
    }
    
    
    public List<Item> SortByNameAsc()
    {
        return items = items.OrderBy(i => i.Name).ToList();
    }
    
    public void PrintItems()
    {
        foreach (var i in items)
        {
            Console.WriteLine($"Item: {i.Name}, Quantity: {i.Quantity}, Created At: {i.CreatedDate}");
        }
    }

    public List<Item> SortByDate(SortOrder sortOrder)
    {
        if (sortOrder == SortOrder.ASC)
        {
            return items = items.OrderBy(i => i.CreatedDate).ToList(); // to return entire list
        }
        return items = items.OrderByDescending(i => i.CreatedDate).ToList();
    }

    public void GroupByDate()
    {
        var threeMonthsAgo = DateTime.Now.AddMonths(-3);
        
        var grouped = items.GroupBy(i => (i.CreatedDate >= threeMonthsAgo) ? "New Arrival" : "Old")
        .Select( g => new
        {
            groupName = g.Key,
            groupItem = g.Select( i => new { i.Name, i.Quantity}).ToList()
        }).ToList();

        foreach (var groupe in grouped)
        {
            Console.WriteLine(groupe.groupName);
            foreach (var item in groupe.groupItem)
            {
                Console.WriteLine($"Name : {item.Name}, Quantity : {item.Quantity}");
            }
        }
    }
}