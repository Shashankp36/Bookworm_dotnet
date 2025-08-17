namespace Bookworm.Model
{
    public class ViewTotalRoyaltiesByPayee
    {
        public int Payee_Id { get; set; }
        public string Payee_Type { get; set; }
        public string Payee_Name { get; set; }
        public decimal Total_Amount { get; set; }
    }
}
