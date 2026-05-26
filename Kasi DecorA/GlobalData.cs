using System.Collections.Generic;
using MyService;
using Model; 
// ודאי שזה ה-Namespace שבו נמצאות המחלקות (Items, Customer וכו')

namespace Kasi_DecorA
{
    public static class GlobalData
    {
        // 1. המשתמש המחובר כרגע - נשמר ברגע ה-Login
        public static Customer ConnectedCustomer { get; set; }

        // 2. רשימת הפריטים שהמשתמש הוסיף לסל "בינתיים" במהלך הגלישה
        public static List<ItemCart> CurrentCart { get; set; } = new List<ItemCart>();

        // פונקציה שמנקה את הכל כשרוצים להתנתק מהחשבון
        public static void Logout()
        {
            ConnectedCustomer = null;
            CurrentCart.Clear();
        }
    }
}