using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ViewModel;
using Model;

namespace MyService
{
    public interface MyAPIService
    {

        //לשאול על הINT ID
        public Task<CountriesList> GetAllCountries();
        public Task<int> InsertACountry(Countries country);
        public Task<int> UpdateACountry(Countries country);
       public Task<int> DeleteACountry(int id);

        public Task<CategoriesList> GetAllCategories();
        public Task<int> InsertACategory(Categories category);
        public Task<int> UpdateACategory(Categories category);
        public Task<int> DeleteACategory(int id);

        public Task<CustomerList> GetAllCustomers();
        public Task<int> InsertACustomer(Customer customer);
        public Task<int> UpdateACustomer(Customer customer);
        public Task<int> DeleteACustomer(int id);

        public Task<AdminList> GetAllAdmins();
        public Task<int> InsertAAdmin(Admin admin);
        public Task<int> UpdateAAdmin(Admin admin);
        public Task<int> DeleteAAdmin(int id);


        public Task<ItemCartList> GetAllItemCart();
        public Task<int> InsertAItemCart(ItemCart itemCart);
        public Task<int> UpdateAItemCart(ItemCart itemCart);
        public Task<int> DeleteAItemCart(int id);

        public Task<ItemColorList> GetAllItemColor();
        public Task<int> InsertAItemColor(ItemColor itemColor);
        public Task<int> UpdateAItemColor(ItemColor itemColor);
        public Task<int> DeleteAItemColor(int id);

        public Task<ItemPatternList> GetAllItemPattern();
        public Task<int> InsertAItemPattern(ItemPattern itemPattern);
        public Task<int> UpdateAItemPattern(ItemPattern itemPattern);
        public Task<int> DeleteAItemPattern(int id);

        public Task<ItemsList> GetAllItems();
        public Task<int> InsertAItem(Items item);
        public Task<int> UpdateAItem(Items item);
        public Task<int> DeleteAItem(int id);

        public Task<OrderList> GetAllOrders();
        public Task<int> InsertAOrder(Order order);
        public Task<int> UpdateAOrder(Order order);
        public Task<int> DeleteAOrder(int id);

        public Task<PaymentList> GetAllPayments();
        public Task<int> InsertAPayment(Payment payment);
        public Task<int> UpdateAPayment(Payment payment);
        public Task<int> DeleteAPayment(int id);

        public Task<ShippingAreasList> GetAllShippingAreas();
        public Task<int> InsertAShippingArea(ShippingAreas shippingAreas);
        public Task<int> UpdateAShippingArea(ShippingAreas shippingAreas);
        public Task<int> DeleteAShippingArea(int id);

        public Task<SubscriptionCustomerList> GetAllSubscriptionCustomers();
        public Task<int> InsertASubscriptionCustomer(SubscriptionCustomer subscriptionCustomer);
        public Task<int> UpdateASubscriptionCustomer(SubscriptionCustomer subscriptionCustomer);
        public Task<int> DeleteASubscriptionCustomer(int id);


    }
}
