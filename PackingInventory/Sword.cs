namespace PackingInventory
{
    internal class Sword : InventoryItem
    {

        public string Name { get; }
        public Sword() : base(5, 3)
        {
            Name = "Sword";
        }

        public override string ToString()
        {
            return Name;
        }
    }
}
