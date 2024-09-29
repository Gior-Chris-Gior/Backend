using System;
using System.Collections.Generic;
using MySql.Data.MySqlClient;

namespace JobRecommendation
{
    public class JobRecommendationEngine
    {
        private int numFactors = 10; // Number of latent factors
        private double learningRate = 0.01;
        private double regularization = 0.02;
        private int numIterations = 100;

        private int numUsers;
        private int numItems; // Job posts

        private Dictionary<int, int> userIdToIndex; // Map user IDs to matrix row indices
        private Dictionary<int, int> itemIdToIndex; // Map job IDs to matrix column indices

        private int[] indexToUserId; // Map indices back to user IDs
        private int[] indexToItemId; // Map indices back to job IDs

        private double[,] R; // Interaction matrix
        private double[,] P; // User latent factors
        private double[,] Q; // Item latent factors

        private Dictionary<int, List<string>> userSkills; // User ID to list of skills
        private Dictionary<int, List<string>> jobSkills;  // Job ID to list of required skills

        private double alpha = 0.7; // Weight for predicted score

        public JobRecommendationEngine()
        {
            // Initialize dictionaries
            userIdToIndex = new Dictionary<int, int>();
            itemIdToIndex = new Dictionary<int, int>();
            userSkills = new Dictionary<int, List<string>>();
            jobSkills = new Dictionary<int, List<string>>();
        }

        public void LoadData()
        {
            string connectionString = "server=localhost;user id=root;password=yourpassword;database=mydb;";

            using (MySqlConnection conn = new MySqlConnection(connectionString))
            {
                conn.Open();

                // Load users and their skills
                MySqlCommand cmd = new MySqlCommand("SELECT id, interests FROM user", conn);
                MySqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    int userId = reader.GetInt32("id");
                    if (!userIdToIndex.ContainsKey(userId))
                    {
                        int index = userIdToIndex.Count;
                        userIdToIndex[userId] = index;
                    }

                    // Get user skills
                    string interests = reader["interests"].ToString();
                    List<string> skills = new List<string>();
                    if (!string.IsNullOrEmpty(interests))
                    {
                        skills = new List<string>(interests.Split(',')); // Assuming skills are comma-separated
                    }
                    userSkills[userId] = skills;
                }
                reader.Close();

                // Load job posts and their required skills
                cmd = new MySqlCommand("SELECT id, topics FROM job_post", conn);
                reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    int jobId = reader.GetInt32("id");
                    if (!itemIdToIndex.ContainsKey(jobId))
                    {
                        int index = itemIdToIndex.Count;
                        itemIdToIndex[jobId] = index;
                    }

                    // Get job required skills
                    string topics = reader["topics"].ToString();
                    List<string> skills = new List<string>();
                    if (!string.IsNullOrEmpty(topics))
                    {
                        skills = new List<string>(topics.Split(',')); // Assuming topics are comma-separated
                    }
                    jobSkills[jobId] = skills;
                }
                reader.Close();

                numUsers = userIdToIndex.Count;
                numItems = itemIdToIndex.Count;

                indexToUserId = new int[numUsers];
                foreach (var pair in userIdToIndex)
                {
                    indexToUserId[pair.Value] = pair.Key;
                }

                indexToItemId = new int[numItems];
                foreach (var pair in itemIdToIndex)
                {
                    indexToItemId[pair.Value] = pair.Key;
                }

                // Initialize interaction matrix R
                R = new double[numUsers, numItems];

                // Populate R with interactions (views)
                cmd = new MySqlCommand("SELECT user_id, job_id FROM user_views_job", conn);
                reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    int userId = reader.GetInt32("user_id");
                    int jobId = reader.GetInt32("job_id");

                    if (userIdToIndex.ContainsKey(userId) && itemIdToIndex.ContainsKey(jobId))
                    {
                        int userIndex = userIdToIndex[userId];
                        int itemIndex = itemIdToIndex[jobId];
                        R[userIndex, itemIndex] = 1.0; // User viewed the job
                    }
                }
                reader.Close();
            }
        }

        public void Train()
        {
            // Initialize P and Q with random values
            Random rand = new Random();
            P = new double[numUsers, numFactors];
            Q = new double[numItems, numFactors];

            for (int u = 0; u < numUsers; u++)
            {
                for (int f = 0; f < numFactors; f++)
                {
                    P[u, f] = rand.NextDouble();
                }
            }

            for (int i = 0; i < numItems; i++)
            {
                for (int f = 0; f < numFactors; f++)
                {
                    Q[i, f] = rand.NextDouble();
                }
            }

            // Stochastic Gradient Descent
            for (int iter = 0; iter < numIterations; iter++)
            {
                for (int u = 0; u < numUsers; u++)
                {
                    for (int i = 0; i < numItems; i++)
                    {
                        if (R[u, i] > 0)
                        {
                            double prediction = Predict(u, i);
                            double error = R[u, i] - prediction;

                            // Update P and Q
                            for (int f = 0; f < numFactors; f++)
                            {
                                double puf = P[u, f];
                                double qif = Q[i, f];

                                P[u, f] += learningRate * (error * qif - regularization * puf);
                                Q[i, f] += learningRate * (error * puf - regularization * qif);
                            }
                        }
                    }
                }

                double loss = ComputeLoss();
                Console.WriteLine($"Iteration {iter + 1}, Loss: {loss}");
            }
        }

        private double Predict(int userIndex, int itemIndex)
        {
            double prediction = 0;
            for (int f = 0; f < numFactors; f++)
            {
                prediction += P[userIndex, f] * Q[itemIndex, f];
            }
            return prediction;
        }

        private double ComputeLoss()
        {
            double loss = 0;
            for (int u = 0; u < numUsers; u++)
            {
                for (int i = 0; i < numItems; i++)
                {
                    if (R[u, i] > 0)
                    {
                        double error = R[u, i] - Predict(u, i);
                        loss += error * error;

                        // Regularization terms
                        for (int f = 0; f < numFactors; f++)
                        {
                            loss += (regularization / 2) * (P[u, f] * P[u, f] + Q[i, f] * Q[i, f]);
                        }
                    }
                }
            }
            return loss;
        }

        private double ComputeSkillMatchScore(int userId, int jobId)
        {
            List<string> userSkillsList = userSkills.ContainsKey(userId) ? userSkills[userId] : new List<string>();
            List<string> jobSkillsList = jobSkills.ContainsKey(jobId) ? jobSkills[jobId] : new List<string>();

            if (userSkillsList.Count == 0 || jobSkillsList.Count == 0)
            {
                return 0.0;
            }

            // Compute Jaccard similarity
            var intersection = new HashSet<string>(userSkillsList);
            intersection.IntersectWith(jobSkillsList);

            var union = new HashSet<string>(userSkillsList);
            union.UnionWith(jobSkillsList);

            double similarity = (double)intersection.Count / union.Count;
            return similarity;
        }

        public List<int> RecommendJobs(int userId, int topN)
        {
            if (!userIdToIndex.ContainsKey(userId))
            {
                return new List<int>(); // No such user
            }

            int userIndex = userIdToIndex[userId];
            Dictionary<int, double> scores = new Dictionary<int, double>();

            for (int i = 0; i < numItems; i++)
            {
                if (R[userIndex, i] == 0) // Not yet viewed
                {
                    double predictedScore = Predict(userIndex, i);
                    int jobId = indexToItemId[i];
                    double skillMatchScore = ComputeSkillMatchScore(userId, jobId);

                    double finalScore = alpha * predictedScore + (1 - alpha) * skillMatchScore;
                    scores[i] = finalScore;
                }
            }

            // Get top N recommendations
            var topItems = new List<KeyValuePair<int, double>>(scores);
            topItems.Sort((pair1, pair2) => pair2.Value.CompareTo(pair1.Value)); // Descending order

            List<int> recommendedJobIds = new List<int>();
            for (int k = 0; k < Math.Min(topN, topItems.Count); k++)
            {
                int itemIndex = topItems[k].Key;
                int jobId = indexToItemId[itemIndex];
                recommendedJobIds.Add(jobId);
            }

            return recommendedJobIds;
        }
    }
}
