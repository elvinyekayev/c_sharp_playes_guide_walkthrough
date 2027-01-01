namespace PackingInventory
{
    internal class Water : InventoryItem
    {
        public string Name { get; }
        public Water() : base(2, 3)
        {
            Name = "Water";
        }

        public override string ToString()
        {
            return Name;
        }
    }
}
