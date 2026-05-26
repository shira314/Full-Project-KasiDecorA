using Model;
using System;
using System.Collections.Generic;
using System.Diagnostics.Metrics;
using System.Linq;
using System.Net.Http.Json;
using System.Text;
using System.Threading.Tasks;

namespace MyService
{

   
    public class ApiService : MyAPIService
    {

        // string url = "http://localhost:5075/";
        string url = "http://localhost:5075/";
       
        HttpClient client = new HttpClient();
        public async Task<int> DeleteACategory(int id)
        {
            return (await client.DeleteAsync(url + $"api/Controllers/DeleteCategory/{id}")).IsSuccessStatusCode ? 1 : 0;
                             
        }

        public async Task<int> DeleteACountry(int id)
        {
            return (await client.DeleteAsync(url + "api/Controllers/DeleteCountry/" + id)).IsSuccessStatusCode ? 1 : 0;

        }

        public async Task<int> DeleteACustomer(int id)
        {
            return (await client.DeleteAsync(url + "api/Controllers/DeleteCustomer/" + id)).IsSuccessStatusCode ? 1 : 0;

        }

        public async Task<int> DeleteAItem(int id)
        {
            return (await client.DeleteAsync(url + "api/Controllers/DeleteItem/" + id)).IsSuccessStatusCode ? 1 : 0;

        }

        public async Task<int> DeleteAItemCart(int id)
        {
            return (await client.DeleteAsync(url + "api/Controllers/DeleteItemCart/" + id)).IsSuccessStatusCode ? 1 : 0;

        }

        public async Task<int> DeleteAItemColor(int id)
        {
            return (await client.DeleteAsync(url + "api/Controllers/DeleteItemColor/" + id)).IsSuccessStatusCode ? 1 : 0;

        }

        public async Task<int> DeleteAItemPattern(int id)
        {
            return (await client.DeleteAsync(url + "api/Controllers/DeleteItemPattern/" + id)).IsSuccessStatusCode ? 1 : 0;

        }

        public async  Task<int> DeleteAOrder(int id)
        {
            return (await client.DeleteAsync(url + "api/Controllers/DeleteOrder/" + id)).IsSuccessStatusCode ? 1 : 0;

        }

        public async Task<int> DeleteAPayment(int id)
        {
            return (await client.DeleteAsync(url + "api/Controllers/DeletePayment/" + id)).IsSuccessStatusCode ? 1 : 0;

        }

        public async Task<int> DeleteAShippingArea(int id)
        {
            return (await client.DeleteAsync(url + "api/Controllers/DeleteShippingAreas/" + id)).IsSuccessStatusCode ? 1 : 0;

        }

        public async Task<int> DeleteASubscriptionCustomer(int id)
        {
            return (await client.DeleteAsync(url + "api/Controllers/DeleteSubscriptionCustomer/" + id)).IsSuccessStatusCode ? 1 : 0;

        }

        public async Task<CategoriesList> GetAllCategories()
        {
            return await client.GetFromJsonAsync<CategoriesList>(url + "api/Controllers/CategoriesSelector");

        }

        public async Task<CountriesList> GetAllCountries()
        {
            return await client.GetFromJsonAsync<CountriesList>(url + "api/Controllers/CountriesSelector");

        }

        public async Task<CustomerList> GetAllCustomers()
        {
            return await client.GetFromJsonAsync<CustomerList>(url + "api/Controllers/CustomerSelector");

        }

        public async Task<ItemCartList> GetAllItemCart()
        {
            return await client.GetFromJsonAsync<ItemCartList>(url + "api/Controllers/ItemCartSelector");

        }

        public async Task<ItemColorList> GetAllItemColor()
        {
            return await client.GetFromJsonAsync<ItemColorList>(url + "api/Controllers/ItemColorSelector");

        }

        public async Task<ItemPatternList> GetAllItemPattern()
        {
            return await client.GetFromJsonAsync<ItemPatternList>(url + "api/Controllers/ItemPatternSelector");

        }

        public async Task<ItemsList> GetAllItems()
        {
            return await client.GetFromJsonAsync<ItemsList>(url + "api/Controllers/ItemsSelector");

        }

        public async Task<OrderList> GetAllOrders()
        {
            return await client.GetFromJsonAsync<OrderList>(url + "api/Controllers/OrderSelector");

        }

        public async Task<PaymentList> GetAllPayments()
        {
            return await client.GetFromJsonAsync<PaymentList>(url + "api/Controllers/PaymentSelector");

        }

        public async Task<ShippingAreasList> GetAllShippingAreas()
        {
            return await client.GetFromJsonAsync<ShippingAreasList>(url + "api/Controllers/ShippingAreasSelector");

        }

        public async Task<SubscriptionCustomerList> GetAllSubscriptionCustomers()
        {
            return await client.GetFromJsonAsync<SubscriptionCustomerList>(url + "api/Controllers/SubscriptionCustomerSelector");

        }

        public async Task<int> InsertACategory(Categories category)
        {
           return (await client.PostAsJsonAsync<Categories>(url+ "api/Controllers/InsertCategory", category)).IsSuccessStatusCode ? 1 : 0;

        }

        public async Task<int> InsertACountry(Countries country)
        {
            return (await client.PostAsJsonAsync<Countries>(url + "api/Controllers/InsertCountry", country)).IsSuccessStatusCode ? 1 : 0;

        }

        public async Task<int> InsertACustomer(Customer customer)
        {
            return (await client.PostAsJsonAsync<Customer>(url + "api/Controllers/InsertCustomer", customer)).IsSuccessStatusCode ? 1 : 0;

        }

        public async Task<int> InsertAItem(Items item)
        {
            return (await client.PostAsJsonAsync<Items>(url + "api/Controllers/InsertItem", item)).IsSuccessStatusCode ? 1 : 0;

        }

        public async Task<int> InsertAItemCart(ItemCart itemCart)
        {
            return (await client.PostAsJsonAsync<ItemCart>(url + "api/Controllers/InsertItemCart", itemCart)).IsSuccessStatusCode ? 1 : 0;

        }

        public async Task<int> InsertAItemColor(ItemColor itemColor)
        {
            return (await client.PostAsJsonAsync<ItemColor>(url + "api/Controllers/InsertItemColor", itemColor)).IsSuccessStatusCode ? 1 : 0;

        }

        public async Task<int> InsertAItemPattern(ItemPattern itemPattern)
        {
            return (await client.PostAsJsonAsync<ItemPattern>(url + "api/Controllers/InsertItemPattern", itemPattern)).IsSuccessStatusCode ? 1 : 0;

        }

        public async Task<int> InsertAOrder(Order order)
        {
            return (await client.PostAsJsonAsync<Order>(url + "api/Controllers/InsertOrder", order)).IsSuccessStatusCode ? 1 : 0;

        }

        public async Task<int> InsertAPayment(Payment payment)
        {
            return (await client.PostAsJsonAsync<Payment>(url + "api/Controllers/InsertPayment", payment)).IsSuccessStatusCode ? 1 : 0;

        }

        public async Task<int> InsertAShippingArea(ShippingAreas shippingAreas)
        {
            return (await client.PostAsJsonAsync<ShippingAreas>(url + "api/Controllers/InsertShippingArea", shippingAreas)).IsSuccessStatusCode ? 1 : 0;

        }

        public async Task<int> InsertASubscriptionCustomer(SubscriptionCustomer subscriptionCustomer)
        {
            return (await client.PostAsJsonAsync<SubscriptionCustomer>(url + "api/Controllers/InsertSubscriptionCustomer", subscriptionCustomer)).IsSuccessStatusCode ? 1 : 0;

        }

        public async Task<int> UpdateACategory(Categories category)
        {
            return (await client.PutAsJsonAsync<Categories>(url + "api/Controllers/UpdateCategory", category)).IsSuccessStatusCode ? 1 : 0;

        }

        public async Task<int> UpdateACountry(Countries country)
        {
            return (await client.PutAsJsonAsync<Countries>(url + "api/Controllers/UpdateCountry", country)).IsSuccessStatusCode ? 1 : 0;

        }

        public async Task<int> UpdateACustomer(Customer customer)
        {
            return (await client.PutAsJsonAsync<Customer>(url + "api/Controllers/UpdateCustomer", customer)).IsSuccessStatusCode ? 1 : 0;

        }

        public async Task<int> UpdateAItem(Items item)
        {
            return (await client.PutAsJsonAsync<Items>(url + "api/Controllers/UpdateItems", item)).IsSuccessStatusCode ? 1 : 0;

        }

        public async Task<int> UpdateAItemCart(ItemCart itemCart)
        {
            return (await client.PutAsJsonAsync<ItemCart>(url + "api/Controllers/UpdateItemCart", itemCart)).IsSuccessStatusCode ? 1 : 0;

        }

        public async Task<int> UpdateAItemColor(ItemColor itemColor)
        {
            return (await client.PutAsJsonAsync<ItemColor>(url + "api/Controllers/UpdateItemColor", itemColor)).IsSuccessStatusCode ? 1 : 0;

        }

        public async Task<int> UpdateAItemPattern(ItemPattern itemPattern)
        {
            return (await client.PutAsJsonAsync<ItemPattern>(url + "api/Controllers/UpdateItemPattern", itemPattern)).IsSuccessStatusCode ? 1 : 0;

        }

        public async Task<int> UpdateAOrder(Order order)
        {
            return (await client.PutAsJsonAsync<Order>(url + "api/Controllers/UpdateOrder", order)).IsSuccessStatusCode ? 1 : 0;

        }

        public async Task<int> UpdateAPayment(Payment payment)
        {
            return (await client.PutAsJsonAsync<Payment>(url + "api/Controllers/UpdatePayment", payment)).IsSuccessStatusCode ? 1 : 0;

        }

        public async Task<int> UpdateAShippingArea(ShippingAreas shippingAreas)
        {
            return (await client.PutAsJsonAsync<ShippingAreas>(url + "api/Controllers/UpdateShippingAreas", shippingAreas)).IsSuccessStatusCode ? 1 : 0;

        }

        public async Task<int> UpdateASubscriptionCustomer(SubscriptionCustomer subscriptionCustomer)
        {
            return (await client.PutAsJsonAsync<SubscriptionCustomer>(url + "api/Controllers/UpdateSubscriptionCustomer", subscriptionCustomer)).IsSuccessStatusCode ? 1 : 0;

        }

        public async Task<AdminList> GetAllAdmins()
        {
            return await client.GetFromJsonAsync<AdminList>(url + "api/Controllers/AdminSelector");
        }

        public async Task<int> InsertAAdmin(Admin admin)
        {
            return (await client.PostAsJsonAsync<Admin>(url + "api/Controllers/InsertAdmin", admin)).IsSuccessStatusCode ? 1 : 0;
        }

        public async Task<int> UpdateAAdmin(Admin admin)
        {
            return (await client.PutAsJsonAsync<Admin>(url + "api/Controllers/UpdateAdmin", admin)).IsSuccessStatusCode ? 1 : 0;
        }

        public async Task<int> DeleteAAdmin(int id)
        {
            return (await client.DeleteAsync(url + "api/Controllers/DeleteAdmin/" + id)).IsSuccessStatusCode ? 1 : 0;
        }

    }
}
