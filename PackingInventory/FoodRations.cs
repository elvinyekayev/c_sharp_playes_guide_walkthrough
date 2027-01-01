namespace PackingInventory
{
    internal class FoodRations : InventoryItem
    {
        public string Name { get; }
        public FoodRations() : base(1, 0.5)
        {
            Name = "Food";
        }

        public override string ToString()
        {
            return Name;
        }
    }
}
