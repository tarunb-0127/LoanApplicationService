namespace LoanApplicationService.Models
{
    public class LoanApplication
    {
        public int Id {  get; set; }
        public string Category { get; set; }
        public float Amount {  get; set; }
        public int CreditScore {  get; set; }

    }
}
