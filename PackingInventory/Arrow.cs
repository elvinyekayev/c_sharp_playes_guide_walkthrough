namespace PackingInventory
{

    internal class Arrow : InventoryItem
    {
        public string Name { get; }

        public Arrow() : base(0.1, 0.05)
        {
            Name = "Arrow";
        }

        public override string ToString()
        {
            return Name;
        }
    }
}
