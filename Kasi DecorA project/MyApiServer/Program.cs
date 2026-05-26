using Model;
using MyService;
using KasiDecoraAPI;

namespace TestAPI
{
    public class Program
    {
        static async Task Main(string[] args)
        {
            ApiService api = new ApiService();

            CategoriesList categoriesList = await api.GetAllCategories();
            Console.WriteLine(categoriesList.Count);
            int id = categoriesList.Last().Id;
            await api.DeleteACategory(id);
            categoriesList = await api.GetAllCategories();
            Console.WriteLine(categoriesList.Count);
            Categories category = new Categories() { CategoryName = "test" };
            await api.InsertACategory(category);
            Categories myCategory = categoriesList.First();
            myCategory.CategoryName = "test2";
            await api.UpdateACategory(myCategory);
            Console.WriteLine();

            CountriesList countriesList = await api.GetAllCountries();
            Console.WriteLine(countriesList.Count);
            id = countriesList.Last().Id;
            await api.DeleteACountry(id);
            countriesList = await api.GetAllCountries();
            Console.WriteLine(countriesList.Count);
            Countries country = new Countries() { CountryName = "test" };
            await api.InsertACountry(country);
            Countries myCountry = countriesList.First();
            myCountry.CountryName = "test2";
            await api.UpdateACountry(myCountry);
            Console.WriteLine();

            CustomerList customerList = await api.GetAllCustomers();
            Console.WriteLine(customerList.Count);
            id = customerList.Last().Id;
            await api.DeleteACustomer(id);
            customerList = await api.GetAllCustomers();
            Console.WriteLine(customerList.Count);
            Customer customer = new Customer() { UserName = "test" };
            await api.InsertACustomer(customer);
            Customer myCustomer = customerList.First();
            myCustomer.UserName = "test2";
            await api.UpdateACustomer(myCustomer);
            Console.WriteLine();

            ItemCartList itemCartList = await api.GetAllItemCart();
            Console.WriteLine(itemCartList.Count);
            id = itemCartList.Last().Id;
            await api.DeleteAItemCart(id);
            itemCartList = await api.GetAllItemCart();
            Console.WriteLine(itemCartList.Count);
            ItemCart itemCart = new ItemCart() { Amount = "test" };
            await api.InsertAItemCart(itemCart);
            ItemCart myItemCart = itemCartList.First();
            myItemCart.Amount = "test2";
            await api.UpdateAItemCart(myItemCart);
            Console.WriteLine();

            ItemColorList itemColorList = await api.GetAllItemColor();
            Console.WriteLine(itemColorList.Count);
            id = itemColorList.Last().Id;
            await api.DeleteAItemColor(id);
            itemColorList = await api.GetAllItemColor();
            Console.WriteLine(itemColorList.Count);
            ItemColor itemColor = new ItemColor() { ColorName = "test" };
            await api.InsertAItemColor(itemColor);
            ItemColor myItemColor = itemColorList.First();
            myItemColor.ColorName = "test2";
            await api.UpdateAItemColor(myItemColor);
            Console.WriteLine();


            ItemPatternList itemPatternList = await api.GetAllItemPattern();
            Console.WriteLine(itemPatternList.Count);
            id = itemPatternList.Last().Id;
            await api.DeleteAItemPattern(id);
            itemPatternList = await api.GetAllItemPattern();
            Console.WriteLine(itemPatternList.Count);
            ItemPattern itemPattern = new ItemPattern() { Pattern = "test" };
            await api.InsertAItemPattern(itemPattern);
            ItemPattern myItemPattern = itemPatternList.First();
            myItemPattern.Pattern = "test2";
            await api.UpdateAItemPattern(myItemPattern);
            Console.WriteLine();


            ItemsList itemsList = await api.GetAllItems();
            Console.WriteLine(itemsList.Count);
            id = itemsList.Last().Id;
            await api.DeleteAItem(id);
            itemsList = await api.GetAllItems();
            Console.WriteLine(itemsList.Count);
            Items items = new Items() { ProductName = "test" };
            await api.InsertAItem(items);
            Items myItems = itemsList.First();
            myItems.ProductName = "test2";
            await api.UpdateAItem(myItems);
            Console.WriteLine();


            OrderList orderList = await api.GetAllOrders();
            Console.WriteLine(orderList.Count);
            id = orderList.Last().Id;
            await api.DeleteAOrder(id);
            orderList = await api.GetAllOrders();
            Console.WriteLine(orderList.Count);
            Order order = new Order() { OrderDate = new DateTime(2025, 08, 17) };
            await api.InsertAOrder(order);
            Order myOrder = orderList.First();
            myOrder.OrderDate = new DateTime(2025, 09, 15);
            await api.UpdateAOrder(myOrder);
            Console.WriteLine();

            PaymentList paymentList = await api.GetAllPayments();
            Console.WriteLine(paymentList.Count);
            id = paymentList.Last().Id;
            await api.DeleteAPayment(id);
            paymentList = await api.GetAllPayments();
            Console.WriteLine(paymentList.Count);
            Payment payment = new Payment() { CardNumber = "444567" };
            await api.InsertAPayment(payment);
            Payment myPayment = paymentList.First();
            myPayment.CardNumber = "334466";
            await api.UpdateAPayment(myPayment);
            Console.WriteLine();

            ShippingAreasList shippingAreasList = await api.GetAllShippingAreas();
            Console.WriteLine(shippingAreasList.Count);
            id = shippingAreasList.Last().Id;
            await api.DeleteAShippingArea(id);
            shippingAreasList = await api.GetAllShippingAreas();
            Console.WriteLine(shippingAreasList.Count);
            ShippingAreas shippingAreas = new ShippingAreas() { ShippingPrice = "8" };
            await api.InsertAShippingArea(shippingAreas);
            ShippingAreas myShippingAreas = shippingAreasList.First();
            myShippingAreas.ShippingPrice = "9";
            await api.UpdateAShippingArea(myShippingAreas);
            Console.WriteLine();


            SubscriptionCustomerList subscriptionCustomerList = await api.GetAllSubscriptionCustomers();
            Console.WriteLine(subscriptionCustomerList.Count);
            id = subscriptionCustomerList.Last().Id;
            await api.DeleteASubscriptionCustomer(id);
            subscriptionCustomerList = await api.GetAllSubscriptionCustomers();
            Console.WriteLine(subscriptionCustomerList.Count);
            SubscriptionCustomer subscriptionCustomer = new SubscriptionCustomer() { StartDate = new DateTime(2025, 07, 31) };
            await api.InsertASubscriptionCustomer(subscriptionCustomer);
            SubscriptionCustomer mySubscriptionCustomer = subscriptionCustomerList.First();
            mySubscriptionCustomer.StartDate = new DateTime(2025, 04, 09);
            await api.UpdateASubscriptionCustomer(mySubscriptionCustomer);
            Console.WriteLine();



        }
    }
}
