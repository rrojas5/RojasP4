// Name: Randall Rojas
// Email: rrojas5@student.cnm.edu
// File: AddOneCommand.cs
// Assignment: RojasP4
// Purpose: Adds one inventory item and can undo that action.

using System.Collections.Generic;

namespace RojasP4
{
    public class AddOneCommand : IInventoryCommand
    {
        public InventoryItem Item { get; set; }
        public List<InventoryItem> TargetList { get; set; }

        public AddOneCommand(InventoryItem item, List<InventoryItem> targetList)
        {
            Item = item;
            TargetList = targetList;
        }

        public void Do()
        {
            TargetList.Add(Item);
        }

        public void Undo()
        {
            TargetList.Remove(Item);
        }
    }
}