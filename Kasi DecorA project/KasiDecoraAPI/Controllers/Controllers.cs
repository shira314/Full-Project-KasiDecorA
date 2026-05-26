
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Data.OleDb;
using Model;
using ViewModel;
using System.Reflection.Metadata.Ecma335;


namespace KasiDecoraAPI.Controllers
{
    [Route("api/[controller]/[action]")]
    [ApiController]
    public class Controllers : ControllerBase
    {

        // start select 

        [HttpGet]
        [ActionName("CategoriesSelector")]

        public CategoriesList SelectAllCategories()
        {
            CategoriesDB dB = new CategoriesDB();
            CategoriesList categories = dB.SelectAll();
            return categories;

        }

        [HttpGet]
        [ActionName("CountriesSelector")]

        public CountriesList SelectAllCountries()
        {
            CountriesDB dB = new CountriesDB();
            CountriesList countries = dB.SelectAll();
            return countries;

        }


        [HttpGet]
        [ActionName("CustomerSelector")]

        public CustomerList SelectAllCustomer()
        {
            CustomerDB dB = new CustomerDB();
            CustomerList customer = dB.SelectAll();
            return customer;

        }

        [HttpGet]
        [ActionName("ItemCartSelector")]
        public List<ItemCart> SelectAllItemCart()
        {
            ItemCartDB dB = new ItemCartDB();
            // במקום להחזיר אובייקט רשימה עטוף, נחזיר פשוט רשימה של אובייקטים
            return dB.SelectAll().Cast<ItemCart>().ToList();
        }

        [HttpGet]
        [ActionName("ItemColorSelector")]

        public ItemColorList SelectAllItemColor()
        {
            ItemColorDB dB = new ItemColorDB();
            ItemColorList itemColors = dB.SelectAll();
            return itemColors;

        }

        [HttpGet]
        [ActionName("ItemPatternSelector")]

        public ItemPatternList SelectAllItemPattern()
        {
            ItemPatternDB dB = new ItemPatternDB();
            ItemPatternList itemPatterns = dB.SelectAll();
            return itemPatterns;

        }

        [HttpGet]
        [ActionName("ItemsSelector")]

        public ItemsList SelectAllItems()
        {
            ItemsDB dB = new ItemsDB();
            ItemsList items = dB.SelectAll();
            return items;

        }

        [HttpGet]
        [ActionName("OrderSelector")]

        public OrderList SelectAllOrders()
        {
            OrderDB dB = new OrderDB();
            OrderList orders = dB.SelectAll();
            return orders;

        }

        [HttpGet]
        [ActionName("PaymentSelector")]

        public PaymentList SelectAllPayments()
        {
            PaymentDB dB = new PaymentDB();
            PaymentList payments = dB.SelectAll();
            return payments;

        }

        [HttpGet]
        [ActionName("ShippingAreasSelector")]

        public ShippingAreasList SelectAllShippingAreas()
        {
            ShippingAreasDB dB = new ShippingAreasDB();
            ShippingAreasList shippingAreas = dB.SelectAll();
            return shippingAreas;

        }

        [HttpGet]
        [ActionName("SubscriptionCustomerSelector")]

        public SubscriptionCustomerList SelectAllSubscriptionCustomers()
        {
            SubscriptionCustomerDB dB = new SubscriptionCustomerDB();
            SubscriptionCustomerList subscriptionCustomers = dB.SelectAll();
            return subscriptionCustomers;

        }

        [HttpGet]
        [ActionName("AdminSelector")]
        public AdminList SelectAllAdmins()
        {
            AdminDB dB = new AdminDB();
            AdminList admins = dB.SelectAll();
            return admins;
        }

        // end select

        // start insert

        [HttpPost]
        [ActionName("InsertCountry")]
        public int InsertACountry([FromBody] Countries country)
        {
            CountriesDB dB = new CountriesDB();
            dB.Insert(country);
            int x = dB.SaveChanges();
            return x;
        }

        [HttpPost]
        [ActionName("InsertCategory")]
        public int InsertACategory([FromBody] Categories category)
        {
            CategoriesDB dB = new CategoriesDB();
            dB.Insert(category);
            int x = dB.SaveChanges();
            return x;
        }

        [HttpPost]
        [ActionName("InsertCustomer")]
        public int InsertACustomer([FromBody] Customer customer)
        {
            CustomerDB dB = new CustomerDB();
            dB.Insert(customer);
            int x = dB.SaveChanges();
            return x;
        }

        [HttpPost]
        [ActionName("InsertItemCart")]
        public int InsertAItemCart([FromBody] ItemCart itemCart)
        {
            ItemCartDB dB = new ItemCartDB();
            dB.Insert(itemCart);
            int x = dB.SaveChanges();
            return x;
        }

        [HttpPost]
        [ActionName("InsertItemColor")]
        public int InsertAItemColor([FromBody] ItemColor itemColor)
        {
            ItemColorDB dB = new ItemColorDB();
            dB.Insert(itemColor);
            int x = dB.SaveChanges();
            return x;
        }

        [HttpPost]
        [ActionName("InsertItemPattern")]
        public int InsertAItemPattern([FromBody] ItemPattern itemPattern)
        {
            ItemPatternDB dB = new ItemPatternDB();
            dB.Insert(itemPattern);
            int x = dB.SaveChanges();
            return x;
        }

        [HttpPost]
        [ActionName("InsertItems")]
        public int InsertAItems([FromBody] Items item)
        {
            ItemsDB dB = new ItemsDB();
            dB.Insert(item);
            int x = dB.SaveChanges();
            return x;
        }

        [HttpPost]
        [ActionName("InsertOrder")]
        public Order InsertAOrder([FromBody] Order order)
        {
            OrderDB dB = new OrderDB();
            dB.Insert(order);
            dB.SaveChanges();

            return order;
        }

        [HttpPost]
        [ActionName("InsertPayment")]
        public int InsertAPayment([FromBody] Payment payment)
        {
            PaymentDB dB = new PaymentDB();
            dB.Insert(payment);
            int x = dB.SaveChanges();
            return x;
        }

        [HttpPost]
        [ActionName("InsertShippingArea")]
        public int InsertAShippingArea([FromBody] ShippingAreas shippingArea)
        {
            ShippingAreasDB dB = new ShippingAreasDB();
            dB.Insert(shippingArea);
            int x = dB.SaveChanges();
            return x;
        }

        [HttpPost]
        [ActionName("InsertSubscriptionCustomer")]
        public int InsertASubscriptionCustomer([FromBody] SubscriptionCustomer sub)
        {
            SubscriptionCustomerDB dB = new SubscriptionCustomerDB();
            dB.Insert(sub);

            return dB.SaveChanges();
        }

        [HttpPost]
        [ActionName("InsertAdmin")]
        public int InsertAAdmin([FromBody] Admin admin)
        {
            AdminDB dB = new AdminDB();
            dB.Insert(admin);
            int x = dB.SaveChanges();
            return x;
        }
        // end insert 

        // start update 

        [HttpPut]
        [ActionName("UpdateCategory")]
        public int UpdateCategory([FromBody] Categories categoryU)
        {
            CategoriesDB dB = new CategoriesDB();
            dB.Update(categoryU);
            int x = dB.SaveChanges();
            return x;
        }

        [HttpPut]
        [ActionName("UpdateCountry")]
        public int UpdateCountry([FromBody] Countries countryU)
        {
            CountriesDB dB = new CountriesDB();
            dB.Update(countryU);
            int x = dB.SaveChanges();
            return x;
        }

        [HttpPut]
        [ActionName("UpdateCustomer")]
        public int UpdateCustomer([FromBody] Customer customerU)
        {
            CustomerDB dB = new CustomerDB();
            dB.Update(customerU);
            int x = dB.SaveChanges();
            return x;
        }

        [HttpPut]
        [ActionName("UpdateItemCart")]
        public int UpdateItemCart([FromBody] ItemCart itemcartU)
        {
            ItemCartDB dB = new ItemCartDB();
            dB.Update(itemcartU);
            int x = dB.SaveChanges();
            return x;
        }

        [HttpPut]
        [ActionName("UpdateItemColor")]
        public int UpdateItemColor([FromBody] ItemColor itemcolorU)
        {
            ItemColorDB dB = new ItemColorDB();
            dB.Update(itemcolorU);
            int x = dB.SaveChanges();
            return x;
        }

        [HttpPut]
        [ActionName("UpdateItemPattern")]
        public int UpdateItemPattern([FromBody] ItemPattern itempatternU)
        {
            ItemPatternDB dB = new ItemPatternDB();
            dB.Update(itempatternU);
            int x = dB.SaveChanges();
            return x;
        }

        [HttpPut]
        [ActionName("UpdateItems")]
        public int UpdateItems([FromBody] Items itemU)
        {
            ItemsDB dB = new ItemsDB();
            dB.Update(itemU);
            int x = dB.SaveChanges();
            return x;
        }

        [HttpPut]
        [ActionName("UpdateOrder")]
        public int UpdateOrder([FromBody] Order orderU)
        {
            OrderDB dB = new OrderDB();
            dB.Update(orderU);
            int x = dB.SaveChanges();
            return x;
        }

        [HttpPut]
        [ActionName("UpdatePayment")]
        public int UpdatePayment([FromBody] Payment paymentU)
        {
           PaymentDB dB = new PaymentDB();
            dB.Update(paymentU);
            int x = dB.SaveChanges();
            return x;
        }

        [HttpPut]
        [ActionName("UpdateShippingAreas")]
        public int UpdateShippingAreas([FromBody] ShippingAreas shippingareasU)
        {
            ShippingAreasDB dB = new ShippingAreasDB();
            dB.Update(shippingareasU);
            int x = dB.SaveChanges();
            return x;
        }

        [HttpPut]
        [ActionName("UpdateSubscriptionCustomer")]
        public int UpdateSubscriptionCustomer([FromBody] SubscriptionCustomer subscriptioncustomerU)
        {
            SubscriptionCustomerDB dB = new SubscriptionCustomerDB();
            dB.Update(subscriptioncustomerU);
            int x = dB.SaveChanges();
            return x;
        }

        [HttpPut]
        [ActionName("UpdateAdmin")]
        public int UpdateAdmin([FromBody] Admin adminU)
        {
            AdminDB dB = new AdminDB();
            dB.Update(adminU);
            int x = dB.SaveChanges();
            return x;
        }

        //end update

        //start delete

        [HttpDelete("{id}")]
        [ActionName("DeleteAdmin")]
        public int DeleteAAdmin(int id)
        {
            Admin admin = AdminDB.SelectById(id);
            AdminDB dB = new AdminDB();
            dB.Delete(admin);
            int x = dB.SaveChanges();
            return x;
        }

        [HttpDelete("{id}")]
        [ActionName("DeleteCategory")]
        public int DeleteACategory(int id)
        {
            Categories category=CategoriesDB.SelectById(id);
            CategoriesDB dB = new CategoriesDB();
            dB.Delete(category);
            int x = dB.SaveChanges();
            return x;
        }

        [HttpDelete("{id}")]
        [ActionName("DeleteCountry")]
        public int DeleteACountry(int id)
        {
            Countries country = CountriesDB.SelectById(id);
            CountriesDB dB = new CountriesDB();
            dB.Delete(country);
            int x = dB.SaveChanges();
            return x;
        }


        [HttpDelete("{id}")]
        [ActionName("DeleteCustomer")]
        public int DeleteACustomer(int id)
        {
            Customer cust=(new CustomerDB().SelectAll()).Find(x=> x.Id==id);
            CustomerDB dB = new CustomerDB();
            dB.Delete(cust);
            int x = dB.SaveChanges();
            return x;

        }


        [HttpDelete("{id}")]
        [ActionName("DeleteItemCart")]
        public int DeleteAItemCart(int id)
        {
            ItemCart itemC = (new ItemCartDB().SelectAll()).Find(x => x.Id == id);
            ItemCartDB dB = new ItemCartDB();
            dB.Delete(itemC);
            int x = dB.SaveChanges();
            return x;

        }

        [HttpDelete("{id}")]
        [ActionName("DeleteItemColor")]
        public int DeleteAItemColor(int id)
        {
            ItemColor itemCol = ItemColorDB.SelectById(id);
            ItemColorDB dB = new ItemColorDB();
            dB.Delete(itemCol);
            int x = dB.SaveChanges();
            return x;
        }


        [HttpDelete("{id}")]
        [ActionName("DeleteItemPattern")]
        public int DeleteAItemPattern(int id)
        {
            ItemPattern itemP = ItemPatternDB.SelectById(id);
            ItemPatternDB dB = new ItemPatternDB();
            dB.Delete(itemP);
            int x = dB.SaveChanges();
            return x;
        }


        [HttpDelete("{id}")]
        [ActionName("DeleteItem")]
        public int DeleteAItem(int id)
        {
            Items item = (new ItemsDB().SelectAll()).Find(x => x.Id == id);
            ItemsDB dB = new ItemsDB();
            dB.Delete(item);
            int x = dB.SaveChanges();
            return x;

        }

      
        [HttpDelete("{id}")]
        [ActionName("DeleteOrder")]
        public int DeleteAOrder(int id)
        {
            Order ord = (new OrderDB().SelectAll()).Find(x => x.Id == id);
            OrderDB dB = new OrderDB();
            dB.Delete(ord);
            int x = dB.SaveChanges();
            return x;

        }

        [HttpDelete("{id}")]
        [ActionName("DeletePayment")]
        public int DeleteAPayment(int id)
        {
            Payment pay = (new PaymentDB().SelectAll()).Find(x => x.Id == id);
            PaymentDB dB = new PaymentDB();
            dB.Delete(pay);
            int x = dB.SaveChanges();
            return x;

        }


        [HttpDelete("{id}")]
        [ActionName("DeleteShippingAreas")]
        public int DeleteAShippingAreas(int id)
        {
            ShippingAreas ship = (new ShippingAreasDB().SelectAll()).Find(x => x.Id == id);
            ShippingAreasDB dB = new ShippingAreasDB();
            dB.Delete(ship);
            int x = dB.SaveChanges();
            return x;

        }

        [HttpDelete("{id}")]
        [ActionName("DeleteSubscriptionCustomer")]
        public int DeleteASubscriptionCustomer(int id)
        {
            SubscriptionCustomer sub = SubscriptionCustomerDB.SelectById(id);
            SubscriptionCustomerDB dB = new SubscriptionCustomerDB();
            dB.Delete(sub);
            int x = dB.SaveChanges();
            return x;
        }

        
        //end delete

        [HttpGet("{customerId}")]
        [ActionName("ItemCartByCustomer")]
        public List<ItemCart> SelectItemCartByCustomer(int customerId)
        {
            ItemCartDB dB = new ItemCartDB();

            return dB.SelectOpenCartByCustomer(customerId)
                     .Cast<ItemCart>()
                     .ToList();
        }

        [HttpGet("{orderId}")]
        [ActionName("ItemCartByOrder")]
        public List<ItemCart> SelectItemCartByOrder(int orderId)
        {
            ItemCartDB dB = new ItemCartDB();

            return dB.SelectByOrderId(orderId)
                     .Cast<ItemCart>()
                     .ToList();
        }

        [HttpPut("{cartItemId}/{orderId}")]
        [ActionName("ConnectItemToOrder")]
        public int ConnectItemToOrder(int cartItemId, int orderId)
        {
            ItemCartDB dB = new ItemCartDB();
            return dB.ConnectItemToOrder(cartItemId, orderId);
        }

    }

}
