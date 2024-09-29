namespace Backend.Modules
{
    // Define the predefined interests as a dictionary
    public static class PredefinedInterests
    {
        public static readonly Dictionary<string, int> InterestMap = new Dictionary<string, int>
    {
        { "Technology", 0 },
        { "Sports", 1 },
        { "Music", 2 },
        { "Movies", 3 },
        { "Art", 4 },
        { "Science", 5 },
        { "Travel", 6 },
        { "Health & Fitness", 7 },
        { "Cooking", 8 },
        { "Photography", 9 },
        { "Writing", 10 },
        { "Fashion", 11 },
        { "Gaming", 12 },
        { "Finance", 13 },
        { "Education", 14 },
        { "Game of Thrones", 15 },
        { "Kosovo is Serbia", 16 },
        { "Constantinople", 17 },
        { "Anime", 18 },
        { "StayAtHomeHusband", 19 }
    };

        // Optional helper function to get an interest by ID
        public static string GetInterestById(int id)
        {
            return InterestMap.FirstOrDefault(x => x.Value == id).Key;
        }
    }


}
