using Backend.Modules;
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Threading.Tasks;

namespace Backend.Methods
{
    /// <summary>
    /// Recommendation Service to manage user topic recommendations
    /// </summary>
    public class RecommendationService
    {
        private string _connectionString;
        private readonly ModeratorSpecial moderatorCollection;
        private readonly GetArticle _getArticleService;
        private readonly View _viewService;

        private readonly int ITERATIONS_NUMBER = 1000;

        private readonly Dictionary<string, int> Interests; // Maps topic names to indices
        private Dictionary<int, int> userDictionary; // Maps user IDs to user indices
        private int numUsers; // Number of users (M)
        private int numTopics; // Number of topics (N)
        private int numFeatures; // Number of latent features (K)
        private double[,] V; // User feature matrix (M x K)
        private double[,] F; // Topic feature matrix (K x N)
        private double learningRate; // Learning rate (η)
        private double regularization; // Regularization term (to prevent overfitting)
        private double[,]? ratingsMatrix; // User-topic ratings matrix (M x N)
        public double[,]? interestMatrix; // User-topic interest matrix (M x N)
        private HashSet<(int, int)> knownEntries; // Set S of known entries (i,j)
        double ERROR_LIMIT; //error tolerance

        // Now, we assign the scores to the interest matrix
        

        // Constructor: Initialize the matrix factorization model
        public RecommendationService(string connectionString, int numFeatures, double learningRate, double regularization, double error_tolerance)
        {
            ERROR_LIMIT = error_tolerance;
            moderatorCollection = new ModeratorSpecial(connectionString);
            _getArticleService = new GetArticle(connectionString);
            _viewService = new View(connectionString);
            this.Interests = PredefinedInterests.InterestMap;
            _connectionString = connectionString;
            this.numTopics = this.Interests.Count;
            List<int> users =  moderatorCollection.GetAllUsersIdsList(); // Assume this fetches a list of user IDs
            
            this.numFeatures = numFeatures;
            this.learningRate = learningRate;
            this.regularization = regularization;

            // Initialize user and topic feature matrices V and F randomly
            V = InitializeMatrix(0, numFeatures); // Set the initial number of users to 0
            F = InitializeMatrix(numFeatures, numTopics);

            knownEntries = new HashSet<(int, int)>();

            userDictionary = users.OrderBy(userId => userId).Select((userId, index) => new { userId, index })
                                  .ToDictionary(x => x.userId, x => x.index);
            numUsers = userDictionary.Count; // Update numUsers based on the user dictionary


            // Now, we assign the scores to the interest matrix
            this.interestMatrix = new double[numUsers, numTopics];
            V = InitializeMatrix(numUsers, numFeatures); // Re-initialize V with the correct size
        }




        // MATCH A TOPIC/INTEREST TO A NUMBER SO WE CAN FACTORIZE LATER
        private int GetTopicIndex(string topic)
        {
            return this.Interests.TryGetValue(topic, out int topicId) ? topicId : -1; // Return -1 for unknown topics
        }

        // MATRIX INITIALIZER
        private double[,] InitializeMatrix(int rows, int cols)
        {
            Random random = new Random();
            double[,] matrix = new double[rows, cols];
            for (int i = 0; i < rows; i++)
            {
                for (int j = 0; j < cols; j++)
                {
                    matrix[i, j] = random.NextDouble();
                }
            }
            return matrix;
        }

        // Function to get and value user interests based on likes, comments, and views
        public async Task ValueUserInterestsAsync(int userId)
        {
            if (!userDictionary.ContainsKey(userId))
            {
                Console.WriteLine($"User ID '{userId}' is unknown. Cannot value interests.");
                return;
            }

            int userIndex = userDictionary[userId]; // Get the index of the user in the dictionary
            Dictionary<int, double> interestScores = new Dictionary<int, double>();

            // Fetch interests from liked articles (higher priority)
            List<string> likedTopics = await moderatorCollection.TopicsFromLikedArticles(userId);
            foreach (var topic in likedTopics)
            {
                int topicId = GetTopicIndex(topic);
                if (topicId != -1) // Only add known topics
                {
                    if (!interestScores.ContainsKey(topicId))
                        interestScores[topicId] = 5;
                    interestScores[topicId] += 5; // Assign a weight of 5 for likes
                }
            }

            // Fetch interests from commented articles (medium priority)
            List<string> commentedTopics = await moderatorCollection.ArticleTopicsOnThemUserCommented(userId);
            foreach (var topic in commentedTopics)
            {
                int topicId = GetTopicIndex(topic);
                if (topicId != -1)
                {
                    if (!interestScores.ContainsKey(topicId))
                        interestScores[topicId] = 3;
                    interestScores[topicId] += 3; // Assign a weight of 3 for comments
                }
            }

            // Fetch interests from viewed articles (lower priority)
            List<string> viewedTopics = moderatorCollection.TopicsFromViewedArticles(userId);
            foreach (var topic in viewedTopics)
            {
                int topicId = GetTopicIndex(topic);
                if (topicId != -1)
                {
                    if (!interestScores.ContainsKey(topicId))
                    {
                        interestScores[topicId] = 1;
                    }
                    else
                    {
                        interestScores[topicId] += 1; // Assign a weight of 1 for views
                    }
                }
            }

            
            foreach (var topic in interestScores)
            {
                Console.WriteLine($"FOR USER {userIndex} inserted at column {topic.Key} value {topic.Value}");
                this.interestMatrix[userIndex, topic.Key] = topic.Value; // Use the user index from the dictionary
                knownEntries.Add((userIndex, topic.Key)); // Add known (i,j) pairs to S
                
            }
        }

        // Initialize known entries based on user interaction data (views, comments, likes)
        public async Task InitializeKnownEntriesAsync(int userId)
        {
            if (!userDictionary.ContainsKey(userId))
            {
                Console.WriteLine($"User ID '{userId}' is unknown. Cannot initialize known entries.");
                return;
            }

            int userIndex = userDictionary[userId]; // Get the user index from the dictionary
            List<int> viewedArticleIds = await _viewService.GetArticleIdsUserViewed(userId); // Get article IDs user viewed
            List<string> likedTopics = await moderatorCollection.TopicsFromLikedArticles(userId); // Get liked article topics
            List<string> commentedTopics = await moderatorCollection.ArticleTopicsOnThemUserCommented(userId); // Get topics user commented on


            // Process viewed articles
            foreach (var articleId in viewedArticleIds)
            {
                // Get the topics of the article
                List<string> articleTopics =  moderatorCollection.TopicsFromViewedArticles(articleId); // Assuming this method exists
                Console.WriteLine($"FOR article id ${articleId} topic count {articleTopics.Count}");
                foreach (var topic in articleTopics)
                {
                    int topicId = GetTopicIndex(topic);
                    Console.WriteLine($"finding {topic}...");
                    if (topicId != -1)
                    { 
                        knownEntries.Add((userIndex, topicId)); // Mark the (user, topic) as a known entry
                    } else
                    {
                        Console.WriteLine($"NOT FOUND ARTICLE WITH NAME: {topic}");
                    }
                }
            }

            // Process commented articles
            foreach (var topic in commentedTopics)
            {
                int topicId = GetTopicIndex(topic);
                if (topicId != -1)
                {
                    knownEntries.Add((userIndex, topicId)); // Mark the (user, topic) as a known entry
                }
            }

            // Process liked articles
            foreach (var topic in likedTopics)
            {
                int topicId = GetTopicIndex(topic);
                if (topicId != -1)
                {
                    knownEntries.Add((userIndex, topicId)); // Mark the (user, topic) as a known entry
                }
            }
        }

        // Set the known ratings matrix (M x N) and populate the set of known (i,j) entries
        public void SetRatingsMatrix(double[,] ratingsMatrix)
        {
            this.ratingsMatrix = ratingsMatrix;

            // Identify the known entries
            for (int i = 0; i < ratingsMatrix.GetLength(0); i++)
            {
                for (int j = 0; j < ratingsMatrix.GetLength(1); j++)
                {
                    if (ratingsMatrix[i, j] > 0) // Assuming a rating > 0 is a known entry
                    {
                        knownEntries.Add((i, j));
                    }
                }
            }
        }

        // Perform matrix factorization using gradient descent
        public void Train(int maxIterations)
        {
            int iterations = 0;
            while (true) 
            //for (int iter = 0; iter < maxIterations; iter++)
            {
                if(ComputeRMSE()<this.ERROR_LIMIT || iterations >= maxIterations){ break; }
                foreach (var (i, j) in knownEntries)
                {
                    // Predict the rating for (i, j)
                    double predictedRating = PredictInterest(i, j);
                    double actualRating = this.interestMatrix[i, j];

                    // Compute error eij = actual - predicted
                    double error = actualRating - predictedRating;
                    // Update user feature matrix V and topic feature matrix F
                    for (int k = 0; k < numFeatures; k++)
                    {
                        double oldVik = V[i, k];
                        double oldFkj = F[k, j];

                        // Apply gradient descent updates to V and F
                        V[i, k] += learningRate * (error * oldFkj - regularization * oldVik);
                        F[k, j] += learningRate * (error * oldVik - regularization * oldFkj);
                    }
                }
                iterations += 1;
            }
        }

        // Predict the interest score between a user i and a topic j
        private double PredictInterest(int i, int j)
        {
            double predictedInterest = 0;
            for (int k = 0; k < numFeatures; k++)
            {
                predictedInterest += V[i, k] * F[k, j];
            }
            return predictedInterest;
        }

        // Compute Root Mean Square Error (RMSE) on the known entries
        private double ComputeRMSE()
        {
            double sumSquaredError = 0;
            foreach (var (i, j) in knownEntries)
            {
                double predictedRating = PredictInterest(i, j);
                double actualRating = this.interestMatrix[i, j];
                double error = actualRating - predictedRating;
                sumSquaredError += error * error;
            }

            return Math.Sqrt(sumSquaredError / knownEntries.Count);
        }

        // Store the highest-rated topics for all users in the database
        public async Task StoreHighestRatedTopicsForAllUsersAsync()
        {
            using (var connection = new MySqlConnection(_connectionString))
            {
                await connection.OpenAsync();

                // Loop through each user and initialize known entries and user interests
                foreach (var (userId, userIndex) in userDictionary)
                {
                    // Initialize known entries (views, likes, comments) for the user
                    await InitializeKnownEntriesAsync(userId);

                    // Value user interests based on their interactions
                    await ValueUserInterestsAsync(userId);
                }

                // Trigger the matrix factorization training process after initializing data
                
                Train(ITERATIONS_NUMBER); // You can adjust the maxIterations as needed
                
                // Now, store the highest-rated topics in the database
                foreach (var (userId, userIndex) in userDictionary) // Iterate through the user dictionary
                {
                    Console.WriteLine($"FOR user : {userId}");
                    // Create a list to store tuples of (topicId, interestScore)
                    var interestScores = new List<(int TopicId, double InterestScore)>();

                    for (int topicId = 0; topicId < numTopics; topicId++)
                    {
                        double interestScore = this.interestMatrix[userIndex, topicId]; // Use userIndex for accessing interestMatrix
                        interestScores.Add((topicId, interestScore));
                        Console.WriteLine($"Topic {GetTopicByIndex(topicId)} scored {interestScore}");
                    }

                    
                    // Sort by InterestScore in descending order
                    var sortedTopics = interestScores.OrderByDescending(t => t.InterestScore).ToList();


                    Console.WriteLine($"\nSorted Interests are {sortedTopics}");

                    var topTopics = sortedTopics.Select(t => GetTopicByIndex(t.TopicId)).Take(5).ToList();

                    // Concatenate topics with a comma
                    string concatenatedTopics = string.Join(", ", topTopics);

                    // Insert or update the user's highest-rated topics in the database
                    string query = @"
                        INSERT INTO reccomendations (user_id, suggested_topics)
                        VALUES (@UserId, @TopTopics)
                        ON DUPLICATE KEY UPDATE suggested_topics = @TopTopics;"; // Using ON DUPLICATE KEY to handle updates

                    using (var command = new MySqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@UserId", userId);
                        command.Parameters.AddWithValue("@TopTopics", concatenatedTopics);

                        await command.ExecuteNonQueryAsync();
                    }
                    }
                }
            }
        





        // Helper method to get topic name by its index
        private string GetTopicByIndex(int topicId)
        {
            return Interests.FirstOrDefault(x => x.Value == topicId).Key;
        }



        //EXTRA STUFF
        public async Task<List<string>> GetRecommendedTopicsForUserAsync(int user_id)
        {
            string result = string.Empty;
            using (var connection = new MySqlConnection(_connectionString))
            {
                await connection.OpenAsync();

                // Query to fetch jobs with author info
                string query = @"
                SELECT suggested_topics
                FROM reccomendations
                WHERE user_id = @UserId";

                using (var command = new MySqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@UserId", user_id);
                    using (var reader = await command.ExecuteReaderAsync())
                    {
                        while (await reader.ReadAsync())
                        {
                            result = reader.GetString("suggested_topics");
                        }
                    }
                }
            }
            return result.Split(',').Select(topic => topic.Trim()).ToList();
        }

        public async Task<List<Article>> GetTopArticlesForUserAsync(int userId, int topN = 5)
        {
            // Step 1: Retrieve recommended topics for the user
            List<string> recommendedTopics = await GetRecommendedTopicsForUserAsync(userId);

            // Step 2: Create a dictionary to hold article counts based on topic matches
            var articleMatchCounts = new Dictionary<int, int>(); // Assuming article IDs are integers

            // Step 3: Get all articles and their associated topics
            List<Article> allArticles = await _getArticleService.GetAllArticlesAsync(); // Fetch all articles

            // Step 4: Loop through each article and count topic matches
            foreach (Article article in allArticles)
            {
                int matchCount = 0;

                // Count how many of the recommended topics are associated with this article
                foreach (var topic in recommendedTopics)
                {
                    if (article.Topics.Contains(topic)) // Assuming article.Topics is a list of topic names
                    {
                        matchCount++;
                    }
                }

                // Only add to the dictionary if there are matches
                if (matchCount > 0)
                {
                    articleMatchCounts[article.Id] = matchCount; // Assuming article has an Id property
                }
            }

            // Step 5: Sort articles based on match counts
            // Step 5: Sort articles based on match counts
            List<Article> sortedArticles = articleMatchCounts
                .OrderByDescending(kvp => kvp.Value) // Sort by match count
                .ThenBy(kvp =>
                {
                    // Get the first matching topic's index to maintain the order of recommended topics
                    var articleTopics = allArticles.First(a => a.Id == kvp.Key).Topics; // Get topics of the article

                    // Use ToArray() to convert recommendedTopics List to an Array
                    var recommendedTopicsArray = recommendedTopics.ToArray();

                    return articleTopics
                        .Select(topic => Array.IndexOf(recommendedTopicsArray, topic)) // Get indices of article topics in recommended topics
                        .FirstOrDefault(index => index >= 0); // Find the index of the first matching topic (if exists)
                }) // Sort by the first matching topic's order
                .Select(kvp => allArticles.First(a => a.Id == kvp.Key)) // Get the article object
                .Take(topN) // Get top N articles
                .Select(article => new Article
                {
                    Id = article.Id,
                    Title = article.Title,
                    Author = string.Concat(article.Author), // Assuming you have AuthorName and AuthorLastName properties
                    Description = article.Description,
                    Multimedia = article.Multimedia,
                    Likes = article.Likes,
                    Topics = article.Topics,
                    Created_at = article.Created_at // Assuming CreatedAt is the property name for the date
                })
                .ToList();

            return sortedArticles;
        }

    }





}
