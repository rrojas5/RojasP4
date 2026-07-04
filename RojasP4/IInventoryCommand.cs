// Name: Randall Rojas
// Email: rrojas5@student.cnm.edu
// File: IInventoryCommand.cs
// Assignment: RojasP4
// Purpose: Defines the Do and Undo methods for inventory commands.

namespace RojasP4
{
    public interface IInventoryCommand
    {
        void Do();
        void Undo();
    }
}