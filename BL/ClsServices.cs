using ServiceConnect.Models;

namespace ServiceConnect.BL
{
    public class ClsServices : IServices
    {
        ServiceConnectContext DbContext;

        public ClsServices(ServiceConnectContext dbContext)
        {
            DbContext = dbContext;
        }

        public bool Delete(int? id)
        {
            try
            {
                var DeleteService = DbContext.TbServicescs.FirstOrDefault(s=>s.Id == id);
                if(DeleteService == null)
                {
                    return false;
                }

                DbContext.TbServicescs.Remove(DeleteService);
                DbContext.SaveChanges();
                return true;
            }
            catch
            {
                return false;
            }
        }

        public TbServices Edit(int? id)
        {
           try
            {
                var Service = DbContext.TbServicescs.FirstOrDefault(s=>s.Id == id);
                if(Service == null)
                {
                    return new TbServices();
                }

                return Service;
            }
            catch
            {
                return new TbServices();
            }
        }

        public List<TbServices> GetAllSevices()
        {
            try
            {
                var services = DbContext.TbServicescs.ToList();
                return services;
            }
            catch 
            {
                return new List<TbServices>();
            }
        }

        public bool Save(TbServices services)
        {
            try

            {
                if (services.Id == 0)
                {
                    DbContext.TbServicescs.Add(services);

                }
                else
                {
                 var EditService = DbContext.TbServicescs.FirstOrDefault(s=>s.Id == services.Id);
                    if(EditService == null)
                    {
                        return false;
                    }
                    EditService.Name = services.Name;
                    EditService.Description = services.Description;
                }

                    DbContext.SaveChanges();
                return true;
            }
            catch
            {
                return false;
            }
        }
    }
}
