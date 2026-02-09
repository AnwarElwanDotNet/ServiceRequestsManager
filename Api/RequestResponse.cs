namespace ServiceConnect.Api
{
    public class RequestResponse
    {
        public int Id { get; set; }
        public string ServiceName { get; set; }
        public string provideName { get; set; }
        public string CustomerName { get; set; }
        public string Email { get; set; }
        public DateTime? CreatedDate { get; set; }
        public DateTime? EndDate { get; set; }
    }
}
