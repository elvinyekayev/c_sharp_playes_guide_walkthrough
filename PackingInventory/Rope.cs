namespace PackingInventory
{
    internal class Rope : InventoryItem
    {
        public string Name { get; }
        public Rope() : base(1, 1.5)
        {
            Name = "Rope";
        }

        public override string ToString()
        {
            return Name;
        }
    }
}
