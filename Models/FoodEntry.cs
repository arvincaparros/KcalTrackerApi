namespace CaloriesTracker.Models
{
    public class FoodEntry
    {
        public int Id { get; set; }
        public int UserId { get; set; }  // logged-in user ID
        public string FoodName { get; set; }
        public int Calories { get; set; }
        public DateTime Date { get; set; }

        public User User { get; set; }
    }
}
