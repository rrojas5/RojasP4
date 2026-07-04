// Name: Randall Rojas
// Email: rrojas5@student.cnm.edu
// File: MainWindow.xaml.cs
// Assignment: RojasP4
// Purpose: WPF inventory program demonstrating interfaces and the command pattern with undo.

using System.Collections.Generic;
using System.Windows;

namespace RojasP4
{
    public partial class MainWindow : Window
    {
        private List<InventoryItem> inventoryItems = new List<InventoryItem>();
        private List<IInventoryCommand> commands = new List<IInventoryCommand>();

        public MainWindow()
        {
            InitializeComponent();

            Title = "Randall Rojas Inventory With Undo";
        }

        private void btnAddOne_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtItemName.Text))
            {
                MessageBox.Show("Please enter an item name.");
                return;
            }

            InventoryItem item = new InventoryItem(txtItemName.Text);

            AddOneCommand command = new AddOneCommand(item, inventoryItems);
            command.Do();

            commands.Add(command);

            RefreshInventoryList();
        }

        private void btnAddRandom_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtItemName.Text))
            {
                MessageBox.Show("Please enter an item name.");
                return;
            }

            InventoryItem item = new InventoryItem(txtItemName.Text);

            AddMultipleCommand command = new AddMultipleCommand(item, inventoryItems);
            command.Do();

            commands.Add(command);

            RefreshInventoryList();
        }

        private void btnUndo_Click(object sender, RoutedEventArgs e)
        {
            if (commands.Count == 0)
            {
                MessageBox.Show("There is nothing to undo.");
                return;
            }

            int lastIndex = commands.Count - 1;

            commands[lastIndex].Undo();
            commands.RemoveAt(lastIndex);

            RefreshInventoryList();
        }

        private void RefreshInventoryList()
        {
            lstInventory.ItemsSource = null;
            lstInventory.ItemsSource = inventoryItems;
        }
    }
}