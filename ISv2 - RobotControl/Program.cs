using System;
using System.Collections.Generic;
using System.Globalization;
using System.Threading.Tasks; 

namespace ItemSorterRobot
{
    public class Robot
    {
        public void SendUrsript(string urscript)
        {
            Console.WriteLine("(Simulated) Sending URScript to robot:\n" + urscript);
        }
    }

    public class ItemSorterRobot : Robot
    {
        public const string UrsriptTemplate = @"
def move_item_to_shipment_box():
  SBOX_X = 3
  SBOX_Y = 3
  ITEM_X = {0}
  ITEM_Y = 1
  DOWN_Z = 1

  def moveto(x, y, z = 0):
    # simulate movement
  end
end
";

        public void PickUp(uint itemId)
        {
            var script = string.Format(CultureInfo.InvariantCulture, UrsriptTemplate, itemId);
            SendUrsript(script);
        }

        public async Task ProcessOrderAsync(Order order)
        {
            Console.WriteLine($"\nProcessing order for {order.CustomerName}");
            foreach (var line in order.Lines)
            {
                for (int i = 0; i < line.Quantity; i++)
                {
                    Console.WriteLine($"Picking up {line.Item.Name} from location {line.Item.InventoryLocation}");
                    PickUp(line.Item.InventoryLocation);
                    await Task.Delay(1500); // kortere ventetid ved simulation
                }
            }
            Console.WriteLine("Order completed!\n");
        }
    }

    public class Item
    {
        public string Name { get; set; } = "";
        public decimal PricePerUnit { get; set; }
        public uint InventoryLocation { get; set; }
    }

    public class OrderLine
    {
        public Item Item { get; set; } = new();
        public int Quantity { get; set; }
    }

    public class Order
    {
        public string CustomerName { get; set; } = "";
        public List<OrderLine> Lines { get; set; } = new();
        public DateTime Time { get; set; } = DateTime.Now;
    }

    internal class Program
    {
        static async Task Main()
        {
            Console.WriteLine("Item Sorter Robot Simulation");

            var screw = new Item { Name = "M3 screw", PricePerUnit = 1m, InventoryLocation = 1 };
            var nut = new Item { Name = "M3 nut", PricePerUnit = 1.5m, InventoryLocation = 2 };
            var pen = new Item { Name = "Pencil", PricePerUnit = 1m, InventoryLocation = 3 };

            var order1 = new Order
            {
                CustomerName = "Aleyna",
                Lines = new List<OrderLine>
                {
                    new() { Item = screw, Quantity = 1 },
                    new() { Item = nut, Quantity = 2 },
                    new() { Item = pen, Quantity = 1 }
                }
            };

            var order2 = new Order
            {
                CustomerName = "Copenhagen",
                Lines = new List<OrderLine>
                {
                    new() { Item = nut, Quantity = 1 }
                }
            };

            var robot = new ItemSorterRobot();
            await robot.ProcessOrderAsync(order1);
            await robot.ProcessOrderAsync(order2);

            Console.WriteLine("All orders processed, simulation complete.");
        }
    }
}