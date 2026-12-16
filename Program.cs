
using System;
using System.Globalization;

namespace Chapter02Workshop
{
    class Program
    {
        static void Main(string[] args)
        {
            CultureInfo.CurrentCulture =
                CultureInfo.GetCultureInfo("en-US");

            // Constants
            const decimal DiscountRate = 0.10m;
            const decimal VatRate = 0.07m;
            const decimal DiscountMinimum = 1000m;

            // Variables
            string productName = "";
            decimal unitPrice = 0;
            int quantity = 0;

            decimal subtotal = 0;
            decimal discount = 0;
            decimal afterDiscount = 0;
            decimal vat = 0;
            decimal netTotal = 0;

            // Input and validate product name
            while (string.IsNullOrWhiteSpace(productName))
            {
                Console.Write("Product name: ");
                productName = Console.ReadLine() ?? "";

                if (string.IsNullOrWhiteSpace(productName))
                {
                    Console.WriteLine("Invalid product name.");
                }
            }

            // Input and validate unit price
            while (true)
            {
                Console.Write("Unit price: ");
                string priceText = Console.ReadLine() ?? "";

                if (decimal.TryParse(priceText, out unitPrice) &&
                    unitPrice >= 0)
                {
                    break;
                }

                Console.WriteLine("Invalid input.");
            }

            // Input and validate quantity
            while (true)
            {
                Console.Write("Quantity: ");
                string quantityText = Console.ReadLine() ?? "";

                if (int.TryParse(quantityText, out quantity) &&
                    quantity > 0)
                {
                    break;
                }

                Console.WriteLine("Invalid input.");
            }

           
// Calculate subtotal
subtotal = unitPrice * quantity;

// Calculate discount
if (subtotal >= DiscountMinimum)
{
    discount = subtotal * DiscountRate;
}
else
{
    discount = 0;
}

// Calculate total after discount
afterDiscount = subtotal - discount;
       
 // Calculate VAT
vat = afterDiscount * VatRate;

// Calculate net total
netTotal = afterDiscount + vat;

// Temporary test output
Console.WriteLine($"VAT: {vat:N2}");
Console.WriteLine($"Net total: {netTotal:N2}");


          // Display report
Console.WriteLine();
Console.WriteLine("=== Product Summary ===");
Console.WriteLine($"Product: {productName}");
Console.WriteLine($"Quantity: {quantity}");
Console.WriteLine($"Total: {subtotal:N2}");
Console.WriteLine($"Discount: {discount:N2}");
Console.WriteLine($"VAT: {vat:N2}");
Console.WriteLine($"Net amount: {netTotal:N2}");
        }
    }
}
