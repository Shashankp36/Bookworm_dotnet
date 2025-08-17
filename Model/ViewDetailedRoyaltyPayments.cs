namespace Bookworm.Model
{
    public class ViewDetailedRoyaltyPayments
    {
        public int Royalty_Id { get; set; }
        public decimal Amount { get; set; }
        public int Payee_Id { get; set; }
        public string Payee_Type { get; set; }
        public DateTime Payment_Date { get; set; }
        public string Royalty_Type { get; set; }
        public int? Order_Id { get; set; }
        public int? Product_Id { get; set; }
        public string Payee_Name { get; set; }
        public string Payee_Email { get; set; }
    }
}
