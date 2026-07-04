// Name: Randall Rojas
// Email: rrojas5@student.cnm.edu
// File: InventoryItem.cs
// Assignment: RojasP4
// Purpose: Represents one inventory item.

namespace RojasP4
{
    public class InventoryItem
    {
        public string Name { get; set; }

        public InventoryItem(string name)
        {
            Name = name;
        }

        public override string ToString()
        {
            return Name;
        }
    }
}