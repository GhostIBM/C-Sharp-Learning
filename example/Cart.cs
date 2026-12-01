using System;

namespace Coding.Exercise
{
    public class Exercise
    {
        // TODO
        public class Cart {
            private string ownerName;
            private int maxItems = 0;
            private int currentItems = 0;
            
            public Cart(string ownerName, int maxItems) {
                this.ownerName = ownerName;
                this.maxItems = maxItems;
                Console.WriteLine($"The cart has been created for {ownerName}");
            }
            
            public string CartOwner {
                set {
                    ownerName = value;
                }
                get {
                    return ownerName;
                }
            }
            
            public void AddItem(string itemName) {
                if (currentItems < maxItems) {
                    currentItems++;
                    Console.Write($"Item '{itemName}' added to the shopping cart.");
                } else {
                    Console.Write("Shopping cart is full. Cannot add more items.");
                }
            }
            
            public void DisplayItems() {
                Console.WriteLine($"Items in {ownerName} shopping cart: {currentItems}");
            }
            
            ~Cart() {
                Console.WriteLine("The cart is destroyed.");
            }
        }
    
        public class Program {
            public static void Main(string[] args) {
                Console.Write("Enter the cart owner's name: ");
                string ownerName = Console.ReadLine() ?? string.Empty;
                Console.Write("Enter the maximum number of items to add in the cart: ");
                int maxItems = Convert.ToInt32(Console.ReadLine() ?? "0");
                
                Cart cart = new Cart(ownerName, maxItems);
                
                Console.WriteLine("The items can now be entered.");
                
                do {
                    Console.Write("Enter the item name: ");
                    string itemName = Console.ReadLine() ?? string.Empty;
                    cart.AddItem(itemName);
                    maxItems--;
                } while (maxItems >= 0);
                
                cart.DisplayItems();
                
            }
        }
        
    }
}
