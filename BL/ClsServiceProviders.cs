using Microsoft.AspNetCore.Mvc;
using ServiceConnect.Models;

namespace ServiceConnect.BL
{
    public class ClsServiceProviders : IServiceProviders
    {
        ServiceConnectContext DbContext;

        public ClsServiceProviders(ServiceConnectContext dbContext)
        {
            DbContext = dbContext;
        }
        public bool Save(int provideId, int[] ServiceId, int Price)
        {
           try
            {
                var entities = ServiceId.Select(sp => new TbServiesProviders
                {
                    ServiesId = sp,
                    ProvideId = provideId,
                    Price = Price
                }).ToList();
                DbContext.TbServiesProviders.AddRange(entities);
                DbContext.SaveChanges();
                return true;
            }
            catch(Exception ex)
            {
                Console.WriteLine(ex.Message);
                return false;
            }
        }
    }
}
