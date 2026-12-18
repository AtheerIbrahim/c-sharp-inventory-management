using System;
namespace InventoryManagement;
public class Program
{
    public static void Main(string[] args)
    {
        var store = new Store(7);

        var waterBottle = new Item("Water Bottle", 10, new DateTime(2023, 1, 1));
        var chocolateBar = new Item("Chocolate Bar", 15, new DateTime(2022, 2, 3));
        var tissuePack = new Item("Tissue Pack", 30, new DateTime(2023, 5, 1));
        var chipsBag = new Item("Chips Bag", 25, new DateTime(2025, 1, 1));
        var sodaCan = new Item("Soda Can", 8, new DateTime(2021, 7, 1));
        var coffee = new Item("Coffee", 20);
        var sandwich = new Item("Sandwich", 15);
        var batteries = new Item("Batteries", 10, new DateTime(2026, 10, 1)); // not allowed to add "extra capacity"
        
        store.AddItem(waterBottle);
        store.AddItem(chocolateBar);
        store.AddItem(tissuePack);
        store.AddItem(chipsBag);
        store.AddItem(sodaCan);
        store.AddItem(coffee);
        store.AddItem(sandwich);
        store.AddItem(batteries);

        Console.WriteLine($"-----------------------------------------------------");
        Console.WriteLine($"The Volume of inventory = {store.GetCurrentVolume()}");
        Console.WriteLine($"-----------------------------------------------------");
        store.DeleteItem("Water Bottle");
        Console.WriteLine($"-----------------------------------------------------");
        store.FindItemByName("Chocolate Bar");
        Console.WriteLine($"------------------ Sort By Name ---------------------");
        store.SortByNameAsc();
        store.PrintItems();
        Console.WriteLine($"---------------- Sort By Date Desc ------------------");
        store.SortByDate(SortOrder.DESC);
        store.PrintItems();
        Console.WriteLine($"--------------------- Grouping ----------------------");
        store.GroupByDate();
    }
}