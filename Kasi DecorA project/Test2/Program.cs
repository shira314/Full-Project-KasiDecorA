using Model;
using ViewModel;

namespace Test2
{
    internal class Program
    {
        static void Main(string[] args)
        {
          CustomerDB icdb=new CustomerDB();
            CustomerList customers = icdb.SelectAll();

        }
    }
}
