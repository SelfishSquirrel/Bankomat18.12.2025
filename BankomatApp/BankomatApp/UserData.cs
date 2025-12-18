namespace BankomatApp
{
    public class UserData
    {
        public string Pin { get; set; }
        public decimal Balance { get; set; }

        public UserData()
        {
            Pin = string.Empty;
            Balance = 0;
        }

        public UserData(string pin, decimal balance = 0)
        {
            Pin = pin;
            Balance = balance;
        }
    }
}
