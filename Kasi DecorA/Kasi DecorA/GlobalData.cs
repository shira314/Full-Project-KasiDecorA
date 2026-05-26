using Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Json;
using System.Threading.Tasks;

namespace Kasi_DecorA
{
    public static class GlobalData
    {
        public static Customer ConnectedCustomer { get; set; }
        public static List<ItemCart> CurrentCart { get; set; } = new List<ItemCart>();

        public static async Task RefreshCustomerData()
        {
            if (ConnectedCustomer == null) return;

            try
            {
                using (HttpClient client = new HttpClient())
                {
                    string url = "http://localhost:5075/api/Controllers/CustomerSelector";
                    var customers = await client.GetFromJsonAsync<List<Customer>>(url);

                    if (customers != null)
                    {
                        Customer updated = null;

                        // אם הלקוח בזיכרון הוא עם Id 0, נמצא אותו ברשימה מהשרת לפי המייל
                        if (ConnectedCustomer.Id == 0)
                        {
                            updated = customers.FirstOrDefault(c => c.Mail == ConnectedCustomer.Mail);
                        }
                        else
                        {
                            updated = customers.FirstOrDefault(c => c.Id == ConnectedCustomer.Id);
                        }

                        if (updated != null)
                        {
                            ConnectedCustomer = updated; // עכשיו ה-Id האמיתי מעודכן בזיכרון!
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("Refresh failed: " + ex.Message);
            }
        }
        public static void Logout()
        {
            ConnectedCustomer = null;
            CurrentCart.Clear();
        }
    }
}