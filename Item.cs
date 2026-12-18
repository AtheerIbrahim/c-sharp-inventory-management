namespace InventoryManagement;
public class Item
{
    public string Name { get; } // make it readonly by property
    public int Quantity { get; private set;}
    public DateTime CreatedDate { get; private set;}

    public Item(string name, int quantity, DateTime createdDate = default)
    {
        if (quantity < 0)
        {
            throw new ArgumentException("Error!!! negative quantity not accepted."); // stop executing
        }
        else if(string.IsNullOrWhiteSpace(name))
        {
            throw new ArgumentException("Error!!! name can't be null or empty.."); // stop executing
        }
        else
        {
            Name = name;
            Quantity = quantity;
            CreatedDate = createdDate == default ? DateTime.Now :createdDate ;
        }
    }
    public override string ToString() // to display item details by CWL
    {
        return $"Name : {Name}, Quantity : {Quantity}, Date : {CreatedDate}";
    }
}