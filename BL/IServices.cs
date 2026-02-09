using ServiceConnect.Models;

namespace ServiceConnect.BL
{
    public interface IServices
    {
        public List<TbServices> GetAllSevices();
        public bool Save(TbServices services);
        public TbServices Edit(int? id);
        public bool Delete(int? id);
    }
}
