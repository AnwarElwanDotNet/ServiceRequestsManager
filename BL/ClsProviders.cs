using Microsoft.EntityFrameworkCore;
using ServiceConnect.Models;

namespace ServiceConnect.BL
{
    public class ClsProviders : IProviders
    {
        ServiceConnectContext DbContext;

        public ClsProviders(ServiceConnectContext dbContext)
        {
            DbContext = dbContext;
        }
        public bool Delete(int? id)
        {
            try
            {
                var DeleteProvide = DbContext.TbProvides.FirstOrDefault(p => p.Id == id);
                if (DeleteProvide == null)
                {
                    return false;
                }

                DbContext.TbProvides.Remove(DeleteProvide);
                DbContext.SaveChanges();
                return true;
            }
            catch
            {
                return false;
            }
        }

        public TbProvides Edit(int? id)
        {
            try
            {
                var Provide = DbContext.TbProvides.FirstOrDefault(p => p.Id == id);
                if (Provide == null)
                {
                    return new TbProvides();
                }

                return Provide;
            }
            catch
            {
                return new TbProvides();
            }
        }

        public List<TbProvides> GetAllProviders()
        {

            try
            {
                var providers = DbContext.TbProvides.ToList();
                return providers;
            }
            catch
            {
                return new List<TbProvides>();
            }
        }

        public bool Save(TbProvides provides)
        {
            try

            {
                if (provides.Id == 0)
                {
                    DbContext.TbProvides.Add(provides);

                }
                else
                {
                    var EditProvide = DbContext.TbProvides.FirstOrDefault(s => s.Id == provides.Id);
                    if (EditProvide == null)
                    {
                        return false;
                    }
                    EditProvide.Name = provides.Name;
                    EditProvide.Age = provides.Age;
                    EditProvide.Email = provides.Email;
                    EditProvide.PhoneNumber = provides.PhoneNumber;
                    EditProvide.Description = provides.Description;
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
