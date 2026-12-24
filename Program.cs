using System;
using System.Linq;
using LinqApp.Data;
using LinqApp.Models;

namespace LinqApp
{
    internal class Program
    {
        static int Main(string[] args)
        {
            try
            {
                Run();
                return 0;
            }
            catch (Exception error)
            {
                // A missing database is the normal case on any machine but the one this was written on.
                // It gets a sentence and a non-zero exit, not an unhandled stack trace.
                Console.Error.WriteLine($"The database could not be read: {error.GetType().Name}. Set LINQAPP_CONNECTION to a server that has BikeStores537.");
                return 1;
            }
        }

        static void Run()
        {
            ApplicationDbContext _context = new ApplicationDbContext();

            #region Query 1
            // 1-List all customers' first and last names along with their email addresses.

            var customersInfo = _context.Customers
                .Select(c => new
                {
                    c.FirstName,
                    c.LastName,
                    c.Email
                })
                .ToList();

            foreach (var customer in customersInfo)
            {
                Console.WriteLine($"{customer.FirstName} {customer.LastName} - {customer.Email}");
            }
            #endregion

            #region Query 2
            // 2- Retrieve all orders processed by a specific staff member (e.g., staff_id = 3).

            // Selected staff_id = 3.
            var staffThreeOrders = _context.Orders
                .Where(o => o.StaffId == 3)
                .ToList();

            foreach (var order in staffThreeOrders)
            {
                Console.WriteLine($"Order ID: {order.OrderId}, Staff ID: {order.StaffId}, Order Date: {order.OrderDate}");
            }
            #endregion

            #region Query 3
            // 3- Get all products that belong to a category named "Mountain Bikes".

            var mountainBikeProducts = _context.Products
                .Where(p => p.Category.CategoryName == "Mountain Bikes")
                .ToList();

            foreach (var product in mountainBikeProducts)
            {
                Console.WriteLine($"Product ID: {product.ProductId}, Name: {product.ProductName}, Price: {product.ListPrice}");
            }
            #endregion

            #region Query 4
            // 4-Count the total number of orders per store.

            var ordersPerStore = _context.Orders
                .GroupBy(o => o.StoreId)
                .Select(g => new
                {
                    StoreId = g.Key,
                    TotalOrders = g.Count()
                })
                .ToList();

            foreach (var store in ordersPerStore)
            {
                Console.WriteLine($"Store ID: {store.StoreId}, Total Orders: {store.TotalOrders}");
            }
            #endregion

            #region Query 5
            // 5- List all orders that have not been shipped yet (shipped_date is null).

            var unshippedOrders = _context.Orders
                .Where(o => o.ShippedDate == null)
                .ToList();

            foreach (var order in unshippedOrders)
            {
                Console.WriteLine($"Order ID: {order.OrderId}, Order Date: {order.OrderDate}");
            }
            #endregion

            #region Query 6
            // 6- Display each customer's full name and the number of orders they have placed.

            // Include every customer, including customers with zero orders.
            var customerOrderCounts = _context.Customers
                .Select(c => new
                {
                    FullName = c.FirstName + " " + c.LastName,
                    OrdersCount = c.Orders.Count()
                })
                .ToList();

            foreach (var customer in customerOrderCounts)
            {
                Console.WriteLine($"{customer.FullName} - Orders: {customer.OrdersCount}");
            }
            #endregion

            #region Query 7
            // 7- List all products that have never been ordered (not found in order_items).

            var neverOrderedProducts = _context.Products
                .Where(p => !p.OrderItems.Any())
                .ToList();

            foreach (var product in neverOrderedProducts)
            {
                Console.WriteLine($"Product ID: {product.ProductId}, Name: {product.ProductName}");
            }
            #endregion

            #region Query 8
            // 8- Display products that have a quantity of less than 5 in any store stock.

            var lowStockProducts = _context.Products
                .Where(p => p.Stocks.Any(s => s.Quantity < 5))
                .ToList();

            foreach (var product in lowStockProducts)
            {
                Console.WriteLine($"Product ID: {product.ProductId}, Name: {product.ProductName}");
            }
            #endregion

            #region Query 9
            // 9- Retrieve the first product from the products table.

            // First means the product with the lowest ProductId because the table has no natural order.
            var firstProduct = _context.Products
                .OrderBy(p => p.ProductId)
                .FirstOrDefault();

            if (firstProduct != null)
            {
                Console.WriteLine($"Product ID: {firstProduct.ProductId}, Name: {firstProduct.ProductName}, Price: {firstProduct.ListPrice}");
            }
            #endregion

            #region Query 10
            // 10- Retrieve all products from the products table with a certain model year.

            // Selected model year = 2018.
            var productsModelYear2018 = _context.Products
                .Where(p => p.ModelYear == 2018)
                .ToList();

            foreach (var product in productsModelYear2018)
            {
                Console.WriteLine($"Product ID: {product.ProductId}, Name: {product.ProductName}, Model Year: {product.ModelYear}");
            }
            #endregion

            #region Query 11
            // 11- Display each product with the number of times it was ordered.

            // Count order_items rows, not the sum of ordered quantities.
            var productOrderCounts = _context.Products
                .Select(p => new
                {
                    p.ProductId,
                    p.ProductName,
                    TimesOrdered = p.OrderItems.Count()
                })
                .ToList();

            foreach (var product in productOrderCounts)
            {
                Console.WriteLine($"Product ID: {product.ProductId}, Name: {product.ProductName}, Times Ordered: {product.TimesOrdered}");
            }
            #endregion

            #region Query 12
            // 12- Count the number of products in a specific category.

            // Selected category_id = 6.
            var categorySixProductCount = _context.Products
                .Count(p => p.CategoryId == 6);

            Console.WriteLine($"Number of products in category 6: {categorySixProductCount}");
            #endregion

            #region Query 13
            // 13- Calculate the average list price of products.

            var averageProductPrice = _context.Products
                .Average(p => p.ListPrice);

            Console.WriteLine($"Average List Price: {averageProductPrice}");
            #endregion

            #region Query 14
            // 14- Retrieve a specific product from the products table by ID.

            // Selected product_id = 1.
            // _context.Products.Find(1) works too because ProductId is the primary key.
            var specificProduct = _context.Products
                .FirstOrDefault(p => p.ProductId == 1);

            if (specificProduct != null)
            {
                Console.WriteLine($"Product ID: {specificProduct.ProductId}, Name: {specificProduct.ProductName}, Price: {specificProduct.ListPrice}");
            }
            #endregion

            #region Query 15
            // 15- List all products that were ordered with a quantity greater than 3 in any order.

            var productsOrderedMoreThanThree = _context.Products
                .Where(p => p.OrderItems.Any(oi => oi.Quantity > 3))
                .ToList();

            foreach (var product in productsOrderedMoreThanThree)
            {
                Console.WriteLine($"Product ID: {product.ProductId}, Name: {product.ProductName}");
            }
            #endregion

            #region Query 16
            // 16- Display each staff member's name and how many orders they processed.

            var staffOrderCounts = _context.Staffs
                .Select(s => new
                {
                    FullName = s.FirstName + " " + s.LastName,
                    OrdersCount = s.Orders.Count()
                })
                .ToList();

            foreach (var staff in staffOrderCounts)
            {
                Console.WriteLine($"{staff.FullName} - Orders: {staff.OrdersCount}");
            }
            #endregion

            #region Query 17
            // 17- List active staff members only (active = true) along with their phone numbers.

            // Active is byte, so 1 represents true.
            var activeStaffMembers = _context.Staffs
                .Where(s => s.Active == 1)
                .Select(s => new
                {
                    s.FirstName,
                    s.LastName,
                    s.Phone
                })
                .ToList();

            foreach (var staff in activeStaffMembers)
            {
                Console.WriteLine($"{staff.FirstName} {staff.LastName} - Phone: {staff.Phone}");
            }
            #endregion

            #region Query 18
            // 18- List all products with their brand name and category name.

            var productsWithBrandAndCategory = _context.Products
                .Select(p => new
                {
                    p.ProductId,
                    p.ProductName,
                    BrandName = p.Brand.BrandName,
                    CategoryName = p.Category.CategoryName
                })
                .ToList();

            foreach (var product in productsWithBrandAndCategory)
            {
                Console.WriteLine($"Product ID: {product.ProductId}, Name: {product.ProductName}, Brand: {product.BrandName}, Category: {product.CategoryName}");
            }
            #endregion

            #region Query 19
            // 19- Retrieve orders that are completed.

            // According to the BikeStores script, order_status = 4 means Completed.
            var completedOrders = _context.Orders
                .Where(o => o.OrderStatus == 4)
                .ToList();

            foreach (var order in completedOrders)
            {
                Console.WriteLine($"Order ID: {order.OrderId}, Status: {order.OrderStatus}, Order Date: {order.OrderDate}");
            }
            #endregion

            #region Query 20
            // 20- List each product with the total quantity sold (sum of quantity from order_items).

            // Products without order_items will have a total quantity of 0.
            var productTotalQuantitiesSold = _context.Products
                .Select(p => new
                {
                    p.ProductId,
                    p.ProductName,
                    TotalQuantitySold = p.OrderItems.Sum(oi => (int?)oi.Quantity) ?? 0
                })
                .ToList();

            foreach (var product in productTotalQuantitiesSold)
            {
                Console.WriteLine($"Product ID: {product.ProductId}, Name: {product.ProductName}, Total Quantity Sold: {product.TotalQuantitySold}");
            }
            #endregion
        }
    }
}