// Name: Randall Rojas
// Email: rrojas5@student.cnm.edu
// File: AddMultipleCommand.cs
// Assignment: RojasP4
// Purpose: Adds a random number of inventory items and can undo that action.

using System;
using System.Collections.Generic;

namespace RojasP4
{
    public class AddMultipleCommand : IInventoryCommand
    {
        private static Random random = new Random();
        private int number;

        public InventoryItem Item { get; set; }
        public List<InventoryItem> TargetList { get; set; }

        public AddMultipleCommand(InventoryItem item, List<InventoryItem> targetList)
        {
            Item = item;
            TargetList = targetList;
        }

        public void Do()
        {
            number = random.Next(1, 6);

            for (int i = 0; i < number; i++)
            {
                TargetList.Add(Item);
            }
        }

        public void Undo()
        {
            for (int i = 0; i < number; i++)
            {
                TargetList.Remove(Item);
            }
        }
    }
}