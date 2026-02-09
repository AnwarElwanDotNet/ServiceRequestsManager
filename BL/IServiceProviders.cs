using Microsoft.AspNetCore.Mvc;

namespace ServiceConnect.BL
{
    public interface IServiceProviders
    {
        public bool Save(int provideId, int[] ServiceId,int Price);
    }
}
