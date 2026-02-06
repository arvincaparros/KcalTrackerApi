namespace CaloriesTracker.Dto
{
    public class UpdateFoodEntryDto
    {
        public string FoodName { get; set; }
        public int Calories { get; set; }
        public DateTime Date { get; set; }
    }
}
