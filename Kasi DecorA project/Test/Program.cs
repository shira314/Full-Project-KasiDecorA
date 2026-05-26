using Model;
using System.Security.Cryptography;
using ViewModel;

Console.WriteLine();
//CountriesDB db = new CountriesDB();
//CountriesList dl = db.SelectAll();
//foreach (var item in dl)
//{
//    Console.WriteLine(item);
//}
//Countries countriesToUpdate = dl[1];
//countriesToUpdate.CountryName += "HEY";
//db.Update(countriesToUpdate);
//int x = db.SaveChanges();
//Console.WriteLine($"{x} rows were updated");

//CountriesDB dda = new CountriesDB();
//Countries newCountry = new Countries();
//newCountry.CountryName = "Test";
//db.Insert(newCountry);
//int inserted = db.SaveChanges();
//Console.WriteLine($"{inserted} rows were inserted");
//CountriesList list = db.SelectAll();
//foreach (Countries c in list)
//{
//    Console.WriteLine($"{c.Id} - {c.CountryName}");
//}

//Countries countryToDelete = CountriesDB.SelectById(11);

//if (countryToDelete != null)
//{
//    CountriesDB db = new CountriesDB();


//    db.Delete(countryToDelete);


//    int deleted = db.SaveChanges();

//    Console.WriteLine($"{deleted} rows deleted successfully.");
//}
//else
//{
//    Console.WriteLine("Country not found.");
//}
//CountriesDB couDb = new CountriesDB();
//CountriesList CountriesAfterDelete = couDb.SelectAll();
//foreach (var s in CountriesAfterDelete)
//{
//    Console.WriteLine($"{s.Id} - {s.CountryName}");
//}
//CategoriesDB aa = new CategoriesDB();
//CategoriesList ab = aa.SelectAll();
//foreach (Categories p in ab)
//{
//    Console.WriteLine(p.CategoryName);
//}
//Categories categoriesToUpdate = ab[0];
//categoriesToUpdate.CategoryName += "HEY";
//aa.Update(categoriesToUpdate);
//int x12 = aa.SaveChanges();
//Console.WriteLine($"{x12} rows were updated");

//CategoriesDB da = new CategoriesDB();
//Categories newCategory = new Categories();
//newCategory.CategoryName = "Test";
//aa.Insert(newCategory);
//int inserted1 = aa.SaveChanges();
//Console.WriteLine($"{inserted1} rows were inserted");
//CategoriesList list1 = aa.SelectAll();
//foreach (Categories c in list1)
//{
//    Console.WriteLine($"{c.Id} - {c.CategoryName}");
//}

//Categories categoryToDelete = CategoriesDB.SelectById(9);

//if (categoryToDelete != null)
//{
//    CategoriesDB db = new CategoriesDB();


//    db.Delete(categoryToDelete);

//    int deleted = db.SaveChanges();

//    Console.WriteLine($"{deleted} rows deleted successfully.");
//}
//else
//{
//    Console.WriteLine("Category not found.");
//}
//CategoriesDB catDb = new CategoriesDB();
//CategoriesList CategoriesAfterDelete = catDb.SelectAll();
//foreach (var s in CategoriesAfterDelete)
//{
//    Console.WriteLine($"{s.Id} - {s.CategoryName}");
//}

//ItemColorDB aaa = new ItemColorDB();
//ItemColorList abb = aaa.SelectAll();
//foreach (var item in abb)
//{
//    Console.WriteLine(item);

//}
//ItemColor itemColorToUpdate = abb[0];
//itemColorToUpdate.ColorName += "HEY";
//aaa.Update(itemColorToUpdate);
//int x4 = aaa.SaveChanges();
//Console.WriteLine($"{x4} rows were updated");

//ItemColorDB dsa = new ItemColorDB();
//ItemColor newColor = new ItemColor();
//newColor.ColorName = "Test";
//aaa.Insert(newColor);
//int inserted2 = aaa.SaveChanges();
//Console.WriteLine($"{inserted2} rows were inserted");
//ItemColorList list2 = aaa.SelectAll();
//foreach (ItemColor c in list2)
//{
//    Console.WriteLine($"{c.Id} - {c.ColorName}");
//}


//ItemColor itemColorToDelete = ItemColorDB.SelectById(10);

//if (itemColorToDelete != null)
//{
//    ItemColorDB db = new ItemColorDB();


//    db.Delete(itemColorToDelete);


//    int deleted = db.SaveChanges();

//    Console.WriteLine($"{deleted} rows deleted successfully.");
//}
//else
//{
//    Console.WriteLine("itemColor not found.");
//}
//ItemColorDB colorDb = new ItemColorDB();
//ItemColorList ItemColorAfterDelete = colorDb.SelectAll();
//foreach (var s in ItemColorAfterDelete)
//{
//    Console.WriteLine($"{s.Id} - {s.ColorName}");
//}

//ItemPatternDB aaaa = new ItemPatternDB();
//ItemPatternList abbb = aaaa.SelectAll();
//foreach (var item in abbb)
//{
//    Console.WriteLine(item);

//}
//ItemPattern itemPatternToUpdate = abbb[0];
//itemPatternToUpdate.Pattern += "HEY";
//aaaa.Update(itemPatternToUpdate);
//int x5 = aaaa.SaveChanges();
//Console.WriteLine($"{x5} rows were updated");


//ItemPatternDB daa = new ItemPatternDB();
//ItemPattern newPattern = new ItemPattern();
//newPattern.Pattern = "Test";
//aaaa.Insert(newPattern);
//int inserted3 = aaaa.SaveChanges();
//Console.WriteLine($"{inserted3} rows were inserted");
//ItemPatternList list3 = aaaa.SelectAll();
//foreach (ItemPattern c in list3)
//{
//    Console.WriteLine($"{c.Id} - {c.Pattern}");
//}

//ItemPattern itemPatternToDelete = ItemPatternDB.SelectById(9);

//if (itemPatternToDelete != null)
//{
//    ItemPatternDB db = new ItemPatternDB();


//    db.Delete(itemPatternToDelete);


//    int deleted = db.SaveChanges();

//    Console.WriteLine($"{deleted} rows deleted successfully.");
//}
//else
//{
//    Console.WriteLine("ItemPattern not found.");
//}
//ItemPatternDB pattDb = new ItemPatternDB();
//ItemPatternList ItemPatternAfterDelete = pattDb.SelectAll();
//foreach (var s in ItemPatternAfterDelete)
//{
//    Console.WriteLine($"{s.Id} - {s.Pattern}");
//}

//CustomerDB aaaab = new CustomerDB();
//CustomerList abba = aaaab.SelectAll();
//foreach (var item in abba)
//{
//    Console.WriteLine(item);

//}
//Customer customerToUpdate = abba[0];
//Customer customerToUpdate1 = abba[3];
//customerToUpdate1.Address += "HEY";
//customerToUpdate.Country = dl.Last();
//aaaab.Update(customerToUpdate1);
//aaaab.Update(customerToUpdate);
//int x1 = aaaab.SaveChanges();
//Console.WriteLine($"{x1} rows were updated");
//Customer customerToUpdate2 = abba[0];
//customerToUpdate2.UserName += "HEY";
//aaaab.Update(customerToUpdate2);
//int x6 = aaaab.SaveChanges();
//Console.WriteLine($"{x6} rows were updated");

//CustomerDB dsb = new CustomerDB();
//Countries usa = CountriesDB.SelectById(1);
//Customer newCustomer = new Customer();
//newCustomer.UserName = "Noa123";
//newCustomer.CustomerPassword = "12345";
//newCustomer.Mail = "noa@gmail.com";
//newCustomer.Address = "Tel Aviv 5";
//newCustomer.PhoneNumber = "050-5555555";
//newCustomer.Country = usa;
//dsb.Insert(newCustomer);
//int inserted4 = dsb.SaveChanges();
//Console.WriteLine($"{inserted} rows were inserted");
//CustomerList list4 = dsb.SelectAll();
//foreach (Customer c in list4)
//{
//    Console.WriteLine($"{c.Id} - {c.UserName} - {c.Mail} - {c.Country}");
//}

//Customer customerToDelete = CustomerDB.SelectById(14);

//if (customerToDelete != null)
//{
//    CustomerDB db = new CustomerDB();


//    db.Delete(customerToDelete);


//    int deleted = db.SaveChanges();

//    Console.WriteLine($"{deleted} rows deleted successfully.");
//}
//else
//{
//    Console.WriteLine("Customer not found.");
//}
//CustomerDB CustomerDb = new CustomerDB();
//CustomerList CustomerAfterDelete = CustomerDb.SelectAll();
//foreach (var o in CustomerAfterDelete)
//{
//    Console.WriteLine($"{o.Id} - {o.UserName} - {o.Mail} - {o.Country}");
//}

//OrderDB aaaabb = new OrderDB();
//OrderList abbaa = aaaabb.SelectAll();
//foreach (var item in abbaa)
//{
//    Console.WriteLine(item);

//}
//Order orderToUpdate = abbaa[0];
//orderToUpdate.Customer = abba.Last();
//aaaabb.Update(orderToUpdate);
//int x3 = aaaabb.SaveChanges();
//Console.WriteLine($"{x3} rows were updated");



//OrderDB orderDb = new OrderDB();
//Customer shira21 = CustomerDB.SelectById(2);

//Order newOrder = new Order();
//newOrder.OrderDate = new DateTime(2025, 06, 21);
//newOrder.Customer = shira21;

//orderDb.Insert(newOrder);


//int rowsInserted = orderDb.SaveChanges();

//Console.WriteLine($"{rowsInserted} rows were inserted");


//OrderList list5 = orderDb.SelectAll();
//foreach (Order c in list5)
//{
//    Console.WriteLine($"{c.Id} - {c.OrderDate} - {c.Customer.UserName}");
//}


//Order orderToDelete = OrderDB.SelectById(30);

//if (orderToDelete != null)
//{
//    OrderDB db = new OrderDB();


//    db.Delete(orderToDelete);


//    int deleted = db.SaveChanges();

//    Console.WriteLine($"{deleted} rows deleted successfully.");
//}
//else
//{
//    Console.WriteLine("Order not found.");
//}

//OrderDB orderDb = new OrderDB();
//OrderList ordersAfterDelete = orderDb.SelectAll();
//foreach (var o in ordersAfterDelete)
//{
//    Console.WriteLine($"{o.Id}, {o.OrderDate}, {o.Customer.Id}");
//}




//ItemsDB aaaabba = new ItemsDB();
//ItemsList abbaab = aaaabba.SelectAll();
//foreach (var item in abbaab)
//{
//    Console.WriteLine(item);

//}
//Items itemsToUpdate = abbaab[0];
//itemsToUpdate.Category = ab.Last();
//aaaabba.Update(itemsToUpdate);
//int x7 = aaaabba.SaveChanges();
//Console.WriteLine($"{x7} rows were updated");

//ItemsDB dsbb = new ItemsDB();
//Categories Stationery = CategoriesDB.SelectById(2);

//Items newItem = new Items();
//newItem.ProductName = "markers";
//newItem.Price = "24";
//newItem.Picture = "";
//newItem.Description = "";
//newItem.QuantityInStock = "40";
//newItem.Category = Stationery;

//dsbb.Insert(newItem);


//int inserted6 = dsbb.SaveChanges();
//Console.WriteLine($"{inserted6} rows were inserted");

//ItemsList list6 = dsbb.SelectAll();
//foreach (Items c in list6)
//{
//    Console.WriteLine($"{c.Id} - {c.ProductName} - {c.Price} - {c.Category.CategoryName}");
//}


//Items itemsToUpdate1 = abbaab[1];
//itemsToUpdate1.ProductName += "HEY";
//aaaabba.Update(itemsToUpdate1);
//int x8 = aaaabba.SaveChanges();
//Console.WriteLine($"{x8} rows were updated");

//Items itemsToDelete = ItemsDB.SelectById(19);

//if (itemsToDelete != null)
//{
//    ItemsDB db = new ItemsDB();


//    db.Delete(itemsToDelete);


//    int deleted = db.SaveChanges();

//    Console.WriteLine($"{deleted} rows deleted successfully.");
//}
//else
//{
//    Console.WriteLine("item not found.");
//}
//ItemsDB itemsDb = new ItemsDB();
//ItemsList itemsAfterDelete = itemsDb.SelectAll();
//foreach (var item in itemsAfterDelete)
//{
//    Console.WriteLine($"{item.Id}, {item.ProductName}, {item.Price}");
//}


//ShippingAreasDB ca = new ShippingAreasDB();
//ShippingAreasList cb = ca.SelectAll();
//foreach (var item in cb)
//{
//    Console.WriteLine(item);
//}



//ShippingAreas shippingAreasToUpdate = cb[0];
//shippingAreasToUpdate.Country = dl.Last();
//ca.Update(shippingAreasToUpdate);
//int x13 = ca.SaveChanges();
//Console.WriteLine($"{x13} rows were updated");

//ShippingAreasDB dssb = new ShippingAreasDB();
//Countries France = CountriesDB.SelectById(6);
//Items Calendar = ItemsDB.SelectById(12);
//ShippingAreas newShippingAreas = new ShippingAreas();
//newShippingAreas.ShippingPrice = "9";
//newShippingAreas.ShippingTime = "3";
//newShippingAreas.Item = Calendar;
//newShippingAreas.Country = France;
//dssb.Insert(newShippingAreas);
//int inserted7 = dssb.SaveChanges();
//Console.WriteLine($"{inserted7} rows were inserted");
//ShippingAreasList list7 = dssb.SelectAll();
//foreach (ShippingAreas c in list7)
//{
//    Console.WriteLine($"{c.Id} - {c.ShippingPrice} - {c.ShippingTime} - {c.Country}");
//}

//ShippingAreas shippingAreasToDelete = ShippingAreasDB.SelectById(117);

//if (shippingAreasToDelete != null)
//{
//    ShippingAreasDB db = new ShippingAreasDB();


//    db.Delete(shippingAreasToDelete);


//    int deleted = db.SaveChanges();

//    Console.WriteLine($"{deleted} rows deleted successfully.");
//}
//else
//{
//    Console.WriteLine("ShippingArea not found.");
//}

//ShippingAreasDB shipDb = new ShippingAreasDB();
//ShippingAreasList shippingAfterDelete = shipDb.SelectAll();
//foreach (var s in shippingAfterDelete)
//{
//    Console.WriteLine($"{s.Id}, {s.Item.Id}, {s.Country.Id}, {s.ShippingPrice}, {s.ShippingTime}");
//}

//PaymentDB cba = new PaymentDB();
//PaymentList cab = cba.SelectAll();
//foreach (var item in cab)
//{
//    Console.WriteLine(item);
//}
//Payment paymentToUpdate = cab[0];
//paymentToUpdate.Customer = abba.Last();
//cba.Update(paymentToUpdate);
//int x9 = cba.SaveChanges();
//Console.WriteLine($"{x9} rows were updated");

//PaymentDB dsba = new PaymentDB();
//Customer yarin10 = CustomerDB.SelectById(4);
//Payment newPayment = new Payment();
//newPayment.ExpirationDate = new DateTime(2030, 12, 3);
//newPayment.CardNumber = "12345";
//newPayment.Backdigits = "233";
//newPayment.Customer = yarin10;
//dsba.Insert(newPayment);
//int inserted8 = dsba.SaveChanges();
//Console.WriteLine($"{inserted8} rows were inserted");
//PaymentList list8 = dsba.SelectAll();
//foreach (Payment c in list8)
//{
//    Console.WriteLine($"{c.Id} - {c.ExpirationDate} - {c.CardNumber} - {c.Backdigits}");
//}

//Payment paymentToDelete = PaymentDB.SelectById(15);

//if (paymentToDelete != null)
//{
//    PaymentDB db = new PaymentDB();


//    db.Delete(paymentToDelete);


//    int deleted = db.SaveChanges();

//    Console.WriteLine($"{deleted} rows deleted successfully.");
//}
//else
//{
//    Console.WriteLine("Payment not found.");
//}

//PaymentDB payDb = new PaymentDB();
//PaymentList paymentsAfterDelete = payDb.SelectAll();
//foreach (var p in paymentsAfterDelete)
//{
//    Console.WriteLine($"{p.Id}, {p.Customer.Id}, {p.CardNumber}, {p.ExpirationDate}");
//}

//ItemCartDB cbaa = new ItemCartDB();
//ItemCartList caab = cbaa.SelectAll();
//foreach (var item in caab)
//{
//    Console.WriteLine(item);
//}
//ItemCart itemCartToUpdate = caab[0];
//itemCartToUpdate.Color = abb.Last();
//cbaa.Update(itemCartToUpdate);
//int x11 = cbaa.SaveChanges();
//Console.WriteLine($"{x11} rows were updated");

//ItemCartDB dsbc = new ItemCartDB();
//Order first = OrderDB.SelectById(1);
//Items markers = ItemsDB.SelectById(18);
//Customer lucy31 = CustomerDB.SelectById(1);
//ItemColor pink = ItemColorDB.SelectById(1);
//ItemPattern flowers = ItemPatternDB.SelectById(2);
//ItemCart newItemCart = new ItemCart();
//newItemCart.Amount = "30";
//newItemCart.Lettering = "hey";
//newItemCart.Order = first;
//newItemCart.Item = markers;
//newItemCart.Customer = lucy31;
//newItemCart.Color = pink;
//newItemCart.Pattern = flowers;
//dsbc.Insert(newItemCart);
//int inserted9 = dsbc.SaveChanges();
//Console.WriteLine($"{inserted9} rows were inserted");
//ItemCartList list9 = dsbc.SelectAll();
//foreach (ItemCart c in list9)
//{
//    Console.WriteLine($"{c.Id} - {c.Item} - {c.Lettering} - {c.Pattern}- {c.Order} - {c.Color} - {c.Amount}- {c.Customer}");
//}

//ItemCart itemCartToDelete = ItemCartDB.SelectById(33);

//if (itemCartToDelete != null)
//{
//    ItemCartDB db = new ItemCartDB();


//    db.Delete(itemCartToDelete);


//    int deleted = db.SaveChanges();

//    Console.WriteLine($"{deleted} rows deleted successfully.");
//}
//else
//{
//    Console.WriteLine("ItemCart not found.");
//}

//ItemCartDB cartDb = new ItemCartDB();
//ItemCartList cartsAfterDelete = cartDb.SelectAll();
//foreach (var c in cartsAfterDelete)
//{
//    Console.WriteLine($"{c.Id}, {c.Item.Id}, {c.Order.Id},{c.Customer.Id}, {c.Amount}");
//}

//SubscriptionCustomerDB f = new SubscriptionCustomerDB();
//SubscriptionCustomerList h = f.SelectAll();
//foreach (var item in h)
//{
//    Console.WriteLine(item);
//}
//SubscriptionCustomer subscriptionCustomerToUpdate = h[0];
//subscriptionCustomerToUpdate.StartDate = new DateTime(2015, 02, 11);
//f.Update(subscriptionCustomerToUpdate);
//int x10 = f.SaveChanges();
//Console.WriteLine($"{x10} rows were updated");




//Customer existing = CustomerDB.SelectById(7);

//SubscriptionCustomer newSub1 = new SubscriptionCustomer();
//newSub1.StartDate = new DateTime(2025, 2, 4);

//SubscriptionCustomerDB dvb = new SubscriptionCustomerDB();
//dvb.InsertForExistingCustomer(newSub1, existing.Id);
//int inserted11 = dvb.SaveChanges();
//Console.WriteLine($"{inserted11} rows inserted successfully.");
//SubscriptionCustomerList list11 = dvb.SelectAll();
//foreach (SubscriptionCustomer sc in list11)
//{
//    Console.WriteLine($"{sc.Id} -  {sc.StartDate}");
//}

//int idToDelete = 6;
//SubscriptionCustomer subToDelete = SubscriptionCustomerDB.SelectById(idToDelete);

//if (subToDelete != null)
//{
//    Console.WriteLine($"SubscriptionCustomer with ID={idToDelete} FOUND.");
//    Console.WriteLine("Deleting...");

//    SubscriptionCustomerDB db = new SubscriptionCustomerDB();
//    db.Delete(subToDelete);

//    int rowsDeleted = db.SaveChanges();
//    Console.WriteLine($"{rowsDeleted} rows deleted.");
//}
//else
//{
//    Console.WriteLine($"SubscriptionCustomer with ID={idToDelete} does NOT exist.");
//}
//SubscriptionCustomerDB subDb = new SubscriptionCustomerDB();
//var subsAfterDelete = subDb.SelectAll();
//foreach (var s in subsAfterDelete)
//{
//    Console.WriteLine($"{s.Id}, {s.StartDate}");
//}

