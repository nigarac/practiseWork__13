namespace Interface_Sizov.Models
{
    public class Users
    {
        public int Id { get; set; }
        public string FIO { get; set; }

        public Users() { }

        public Users(int Id, string FIO)
        {
            this.Id = Id;
            this.FIO = FIO;
        }
    }
}
