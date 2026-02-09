using ServiceConnect.Models;

namespace ServiceConnect.BL
{
    public interface IProviders
    {
        public List<TbProvides> GetAllProviders();
        public bool Save(TbProvides provides);
        public TbProvides Edit(int? id);
        public bool Delete(int? id);
    }
}
