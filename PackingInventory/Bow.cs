namespace PackingInventory
{
    internal class Bow : InventoryItem
    {
        public string Name { get; }
        public Bow() : base(1, 4)
        {
            Name = "Bow";
        }

        public override string ToString()
        {
            return Name;
        }
    }
}
