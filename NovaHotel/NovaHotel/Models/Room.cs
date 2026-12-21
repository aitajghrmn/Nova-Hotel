namespace NovaHotel.Models
{
    public class Room
    {
        public int Number { get; set; }
        public string Type { get; set; }
        public decimal Price { get; set; }

        public Room()
        {
        }

        public Room(int number, string type, decimal price)
        {
            Number = number;
            Type = type;
            Price = price;
        }

        public override string ToString()
        {
            return Number + " - " + Type;
        }
    }
}
