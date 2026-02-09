using ServiceConnect.Models;

namespace ServiceConnect.BL
{
    public class ClsCustomers : ICustomers
    {
        ServiceConnectContext DbContext;

        public ClsCustomers(ServiceConnectContext dbContext)
        {
            DbContext = dbContext;
        }

        public bool Delete(int? id)
        {
           try
            {
                var DeleteCustomer = DbContext.TbCustomers.FirstOrDefault(c=>c.Id
                 == id);
                if(DeleteCustomer == null)
                {
                    return false;
                }

                DbContext.TbCustomers.Remove(DeleteCustomer);
                DbContext.SaveChanges();
                return true;

            }
            catch(Exception ex)
            {
                Console.WriteLine(ex.Message);
                return false;
            }
        }

        public List<TbCustomers> GetAllCustomers()
        {
            try
            {
               var Customers = DbContext.TbCustomers.ToList();
              if(Customers == null)
                {
                    return new List<TbCustomers> { new TbCustomers() };
                }

                return Customers;
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                return new List<TbCustomers>();
            }

        }

        public TbCustomers GetCustomerById(int? id)
        {
            try
            {
                var customer = DbContext.TbCustomers.FirstOrDefault(c => c.Id == id);
                if(customer == null)
                {
                    return new TbCustomers();
                }

                return customer;
            }
            catch(Exception ex)
            {
                Console.WriteLine(ex.Message);
                return new TbCustomers();
            }

        }

        public bool Save(TbCustomers customers)
        {
            try
            {
                DbContext.TbCustomers.Add(customers);
                DbContext.SaveChanges();
                return true;
            }
            catch(Exception ex) 
                {
                Console.WriteLine($"{ex.Message}");
                return false;
                }
        }


    }
}
