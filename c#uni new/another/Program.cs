//using System;
//using System.Linq;
//using System.Xml.Linq;

//public class Category
//{
//    public int Id { get; set; }
//    public string Name { get; set; }

//    public Category() { }

//    public Category(int id, string name)
//    {
//        Id = id;
//        Name = name;
//    }
//}

//public class Product
//{
//    public int Id { get; set; }
//    public string Name { get; set; }
//    public int CategoryId { get; set; }
//    public decimal Price { get; set; }

//    public Product() { }

//    public Product(int id, string name, int categoryId, decimal price)
//    {
//        Id = id;
//        Name = name;
//        CategoryId = categoryId;
//        Price = price;
//    }
//}

//public class Customer
//{
//    public int Id { get; set; }
//    public string LastName { get; set; }
//    public DateTime RegistrationDate { get; set; }

//    public Customer() { }

//    public Customer(int id, string lastName, DateTime registrationDate)
//    {
//        Id = id;
//        LastName = lastName;
//        RegistrationDate = registrationDate;
//    }
//}

//public class Receipt
//{
//    public DateTime Date { get; set; }
//    public int ProductId { get; set; }
//    public int Quantity { get; set; }
//    public int CustomerId { get; set; }

//    public Receipt() { }

//    public Receipt(DateTime date, int productId, int quantity, int customerId)
//    {
//        Date = date;
//        ProductId = productId;
//        Quantity = quantity;
//        CustomerId = customerId;
//    }
//}

//public class PetShopService
//{
//    private List<Category> categories;
//    private List<Product> products;
//    private List<Customer> customers;
//    private List<Receipt> receipts;

//    public PetShopService(string categoriesFile, string productsFile, string customersFile, params string[] receiptsFiles)
//    {
//        categories = CsvDataLoader.LoadCsv<Category>(categoriesFile);
//        products = CsvDataLoader.LoadCsv<Product>(productsFile);
//        customers = CsvDataLoader.LoadCsv<Customer>(customersFile);
//        receipts = new List<Receipt>();

//        foreach (var file in receiptsFiles)
//        {
//            receipts.AddRange(CsvDataLoader.LoadCsv<Receipt>(file));
//        }
//    }

//    public List<(int CustomerId, string CustomerName, decimal TotalDiscount)> GetCustomerDiscounts()
//    {
//        var customerDiscounts = new List<(int, string, decimal)>();

//        foreach (var customer in customers)
//        {
//            decimal totalDiscount = 0;
//            foreach (var receipt in receipts.Where(r => r.CustomerId == customer.Id))
//            {
//                var product = products.First(p => p.Id == receipt.ProductId);
//                int yearsSinceRegistration = (DateTime.Now - customer.RegistrationDate).Days / 365;
//                decimal discount = 0.05m * yearsSinceRegistration;
//                totalDiscount += product.Price * receipt.Quantity * discount;
//            }
//            customerDiscounts.Add((customer.Id, customer.LastName, totalDiscount));
//        }

//        return customerDiscounts;
//    }

//    public List<(int Year, int Quantity)> GetProductSalesByYear(string categoryName)
//    {
//        var category = categories.First(c => c.Name == categoryName);
//        var productIds = products.Where(p => p.CategoryId == category.Id).Select(p => p.Id);

//        var salesByYear = receipts
//            .Where(r => productIds.Contains(r.ProductId))
//            .GroupBy(r => r.Date.Year)
//            .Select(g => (Year: g.Key, Quantity: g.Sum(r => r.Quantity)))
//            .ToList();

//        return salesByYear;
//    }

//    public List<(int CustomerId, string CustomerName, int Quantity)> GetProductSalesByCustomer(string productName)
//    {
//        var product = products.First(p => p.Name == productName);

//        var salesByCustomer = receipts
//            .Where(r => r.ProductId == product.Id)
//            .GroupBy(r => r.CustomerId)
//            .Select(g => (
//                CustomerId: g.Key,
//                CustomerName: customers.First(c => c.Id == g.Key).LastName,
//                Quantity: g.Sum(r => r.Quantity)))
//            .ToList();

//        return salesByCustomer;
//    }
//}

/*   using System;
   using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Xml.Linq;
   namespace exix;
   public class Brigade
   {
       public int Id { get; }
       public string Name { get; }
       public Brigade(int id, string name)
       {
           Id = id;
           Name = name;
       }

   }

   public class Worker
   {
       public int Id { get; }
       public string Lastname { get; }
       public int Rozryad { get; set; }
       public int BrogadeId { get; set; }
       public Worker(int id, string lastname, int rozryad, int brogadeId)
       {
           Id = id;
           Lastname = lastname;
           Rozryad = rozryad;
           BrogadeId = brogadeId;
       }
   }
   public class Rozryad
   {
       public int Id { get; }
       public int Price { get; set; }
       public Rozryad(int id, int price)
       {
           Id = id;
           Price = price;
       }
   }
   public class Device
   {
       public string Name { get; }
       public int Id { get; }
       public Device(string name, int id)
       {
           Name = name;
           Id = id;
       }

   }
   public class Naryad
   {
       public int WorkerId { get; }
       public int Hours { get; set; }
       public int DeviceId { get; }
       public int Amount { get; set;}
       public Naryad(int workerId, int hours, int deviceId, int number)
       {
           WorkerId = workerId;
           Hours = hours;
           DeviceId = deviceId;
           Amount = number;
       }
   }

   public class Program
   {
   static void Main(string[] args)
   {
       var brigades = new List<Brigade>
           {
               new Brigade(1,"First"),
               new Brigade(2,"Second"),
           };
       var workers = new List<Worker>
           {
               new Worker(999,"Smith",45,2),
               new Worker(888,"White",75,1),
               new Worker(777,"Pinkman",75,2),
               new Worker(666,"Goodman",45,1)
           };
       var rozryad = new List<Rozryad>
           {
               new Rozryad(34,120),
               new Rozryad(35,100),
               new Rozryad(33,150)
           };
       var devices = new List<Device>
           {
               new Device("Phone",7654),
               new Device("PC",3456),
               new Device("Fridge",1234)
           };

       var naryads = LoadNaryadsFromXmlFiles(new[] { "naryad1.xml", "naryad2.xml" });

       GenerateBrigadeEarningsXml(brigades, workers, rozryad, naryads);
       GenerateDeviceUsageXml(devices, naryads);
   }


   public static List<Naryad> LoadNaryadsFromXmlFiles(string[] fileNames)
   {
       var naryads = new List<Naryad>();
       foreach (var fileName in fileNames)
       {
           var doc = XDocument.Load(fileName);
           var items = doc.Descendants("Item");
           foreach (var item in items)
           {
               naryads.Add(new Naryad(
                   (int)item.Element("WorkerId"),
                   (int)item.Element("Hours"),
                   (int)item.Element("DevicId"),
                   (int)item.Element("Amount")
               ));
           }
       }
       return naryads;
   }

   public static List<XElement> GenerateBrigadeEarningsXml(List<Brigade> brigades, List<Worker> workers, List<Rozryad> rozryads, List<Naryad> naryads)
   {
       var workerEarnings = from n in naryads
                            join w in workers on n.WorkerId equals w.Id
                            join r in rozryads on w.Rozryad equals r.Id
                            group new { n.Hours, r.Price } by new { w.Id, w.Lastname, w.BrogadeId } into g
                            select new
                            {
                                WorkerId = g.Key.Id,
                                Lastname = g.Key.Lastname,
                                BrigadeId = g.Key.BrogadeId,
                                Earnings = g.Sum(x => x.Hours * x.Price)
                            };

       var brigadeEarnings = from w in workerEarnings
                             join b in brigades on w.BrigadeId equals b.Id
                             orderby b.Name, w.Lastname
                             group w by b.Name into g
                             select new
                             {
                                 BrigadeName = g.Key,
                                 Workers = g
                             };

       var brigadeXmlList = new List<XElement>();

       foreach (var brigade in brigadeEarnings)
       {
           var brigadeXml = new XElement("Brigade",
               new XAttribute("Name", brigade.BrigadeName),
               from worker in brigade.Workers
               select new XElement("Worker",
                   new XAttribute("Lastname", worker.Lastname),
                   new XAttribute("Earnings", worker.Earnings)
               )
           );

           brigadeXml.Save("brigade.xml");

       }

       return brigadeXmlList;
   }

   public static void GenerateDeviceUsageXml(List<Device> devices, List<Naryad> naryads)
   {
       var deviceUsage = from n in naryads
                         group n by n.DeviceId into g
                         join d in devices on g.Key equals d.Id
                         orderby g.Sum(x => x.Amount) descending
                         select new
                         {
                             DeviceName = d.Name,
                             TotalAmount = g.Sum(x => x.Amount)
                         };

       var devicesXml = new XElement("Devices",
           from du in deviceUsage
           select new XElement("Device",
               new XAttribute("Name", du.DeviceName),
               new XAttribute("TotalAmount", du.TotalAmount)
           )
       );

       devicesXml.Save("devices_usage.xml");
   }
}*/


//2
/*
using System.Threading.Tasks;
using System.Xml.Linq;

public class Brigade
{
    public int Id { get; set; }
    public string Name { get; set; }
    public Brigade(int id, string name)
    {
        Id = id;
        Name = name;
    }
}

public class Prystryi
{
    public int Id { get; set; }
    public string Name { get; set; }
    public Prystryi(int id, string name)
    {
        Id = id;
        Name = name;
    }
}

public class Worker
{
    public int Id { get; set; }
    public string Surname { get; set; }
    public int TariffId { get; set; }
    public int BrigadeId { get; set; }
    public Worker(int id, string surname, int tariffId, int brigadeId)
    {
        Id = id;
        Surname = surname;
        TariffId = tariffId;
        BrigadeId = brigadeId;
    }
}

public class Tariff
{
    public int Id { get; set; }
    public int Cost { get; set; }
    public Tariff(int id, int cost)
    {
        Id = id;
        Cost = cost;
    }
}

public class Receipt
{
    public int WorkerId { get; set; }
    public int HoursSpent { get; set; }
    public int PrystriyId { get; set; }
    public int PrystryiCount { get; set; }
}

public class Data
{
    public List<Brigade> Brigades { get; set; }
    public List<Prystryi> Prystyis { get; set; }
    public List<Worker> Workers { get; set; }
    public List<Tariff> Tariffs { get; set; }
    public List<Receipt> Receipts { get; set; }

    public Data()
    {
        Brigades = new List<Brigade>
        {
            new Brigade(1, "Brigade1"),
            new Brigade(2, "Brigade2")
        };
        Prystyis = new List<Prystryi>
        {
            new Prystryi(1, "Prystryi 1"),
            new Prystryi(2, "Prystryi 2")
        };
        Workers = new List<Worker>
        {
            new Worker(1, "Furman", 1, 1),
            new Worker(2, "Dudynets", 2, 1),
            new Worker(3, "Urbanskyi", 1, 2)
        };
        Tariffs = new List<Tariff>
        {
            new Tariff(1, 20),
            new Tariff(2, 25)
        };
        Receipts = new List<Receipt>();

    }

    public static decimal CalculateCost(int tariffcost, int hours)
    {
        return tariffcost * hours;
    }

    public static decimal CalculateCount(int tariffcost, int hours)
    {
        return tariffcost * hours;
    }
    public List<Receipt> Load1(string filePath)
    {
        XDocument doc = XDocument.Load(filePath);
        return doc.Descendants("Item")
            .Select(x => new Receipt
            {
                WorkerId = (int)x.Element("WorkerId"),
                HoursSpent = (int)x.Element("Hours"),
                PrystriyId = (int)x.Element("DeviceId"),
                PrystryiCount = (int)x.Element("Amount")
            })
            .ToList();
    }

    public List<string> TaskA(string output)
    {
        var query = from receipt in Receipts
                    join worker in Workers on receipt.WorkerId equals worker.Id
                    join prystryi in Prystyis on receipt.PrystriyId equals prystryi.Id
                    join brigade in Brigades on worker.BrigadeId equals brigade.Id
                    join tariff in Tariffs on worker.TariffId equals tariff.Id
                    group new { receipt, worker, prystryi, brigade, tariff } by brigade.Name into grBrigades
                    orderby grBrigades.Key
                    select new
                    {
                        Name = grBrigades.Key,
                        WorkerList = from grB in grBrigades
                                     group new { grB.receipt, grB.worker, grB.prystryi, grB.brigade, grB.tariff }
                                     by grB.worker.Surname into grWorkers
                                     orderby grWorkers.Key
                                     select new
                                     {
                                         Name = grWorkers.Key,
                                         Cost = grWorkers
                                                .Sum(x => CalculateCost(x.tariff.Cost, x.receipt.HoursSpent))
                                     }
                    };


        var doc = new XDocument(
            new XElement("Brigades",
                query.Select(group => new XElement("Brigade",
                    new XAttribute("Name", group.Name),
                    group.WorkerList.Select(st => new XElement("Worker",
                        new XAttribute("Name", st.Name),
                        new XAttribute("TotalCost", st.Cost)
                    )
                )
            )))
        );

        if (output != "")
        {
            doc.Save(output);
        }

        var res = new List<string>();
        foreach (var brigade in query)
        {
            foreach (var worker in brigade.WorkerList)
            {
                res.Add($"{brigade.Name} {worker.Name} {worker.Cost}");
            }
        }

        return res;
    }

    public List<string> TaskB(string output)
    {

        var query = from receipt in Receipts
                    join worker in Workers on receipt.WorkerId equals worker.Id
                    join prystryi in Prystyis on receipt.PrystriyId equals prystryi.Id
                    join brigade in Brigades on worker.BrigadeId equals brigade.Id
                    join tariff in Tariffs on worker.TariffId equals tariff.Id
                    group new { receipt, worker, prystryi, brigade, tariff } by prystryi.Name into grPrystryis
                    //orderby grPrystryis.Key
                    select new
                    {
                        Name = grPrystryis.Key,
                        Count = grPrystryis
                                .Sum(x => x.receipt.PrystryiCount)
                    };

        var doc = new XDocument(new XElement("Prystryis",
            query.OrderByDescending(g => g.Count)
            .Select(g => new XElement("Prystryi",
                new XAttribute("Name", g.Name),
                new XAttribute("Count", g.Count)
            ))
        ));


        if (output != "")
        {
            doc.Save(output);
        }

        var res = new List<string>();

        foreach (var pr in query)
        {
            res.Add($"{pr.Name} {pr.Count}");
        }

        return res;
    }

    public List<string> TaskC(string output)
    {
        var res = new List<string>();
        return res;
    }
}
class Program()
{
    public static void Main(string[] args)
    {
        Data data = new Data();

        //data.Load1("input/input1.xml");

        var res1 = data.Load1("naryad1.xml");
        var res2 = data.Load1("naryad2.xml");
        data.Receipts = res1.Concat(res2).ToList();

        //data.TaskA("output/output1.xml");
        data.TaskB("    output2.xml");
        //data.TaskC("output/output3.xml");
    }
}
*/