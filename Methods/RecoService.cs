using Backend.Modules;

using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace Backend.Methods
{
    /// <summary>
    /// 
    /// </summary>
    public class RecommendationService
    {
        private string _connectionString;
        private readonly ModeratorSpecial moderatorCollection;

        private readonly Dictionary<string, int> Interests;
        private int numUsers;       // Number of users (M)
        private int numTopics;      // Number of topics (N)
        private int numFeatures;    // Number of latent features (K)
        private double[,] V;        // User feature matrix (M x K)
        private double[,] F;        // Topic feature matrix (K x N)
        private double learningRate; // Learning rate (η)
        private double regularization; // Regularization term (to prevent overfitting)
        private double[,]? ratingsMatrix; // User-topic ratings matrix (M x N)
        private double[,]? interestMatrix; // User-topic interest matrix (M x N)
        private HashSet<(int, int)> knownEntries; // Set S of known entries (i,j)


        // Constructor: Initialize the matrix factorization model
        private RecommendationService(string connectionString,  int numFeatures, double learningRate, double regularization)
        {
            moderatorCollection = new ModeratorSpecial(connectionString);
            this.Interests = PredefinedInterests.InterestMap;
            _connectionString = connectionString;
            this.numUsers = moderatorCollection.GetUsersCount();
            this.numTopics = this.Interests.Count;
            this.numFeatures = numFeatures;
            this.learningRate = learningRate;
            this.regularization = regularization;

            // Initialize user and topic feature matrices V and F randomly
            V = InitializeMatrix(numUsers, numFeatures);
            F = InitializeMatrix(numFeatures, numTopics);

            knownEntries = new HashSet<(int, int)>();
        }

        //MATCH A TOPIC/INTEREST TO A NUMBER SO WE CAN FACTORIZE LATER
        private int GetTopicIndex(string topic)
        {
            if (this.Interests.ContainsKey(topic))
            {
                return this.Interests[topic];
            }
            else
            {
                Console.WriteLine($"Topic '{topic}' is unknown. Returning -1.");
                return -1; // Return -1 for unknown topics
            }
        }

        //MATRIX INITIALIZER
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
        public void ValueUserInterests(int userId)
        {
            // Dictionaries to track the weighted interest scores for each topic (expresssed in its int matched id)
            Dictionary<int, double> interestScores = new Dictionary<int, double>();

            // Fetch interests from liked articles (higher priority)
            List<string> likedTopics = moderatorCollection.TopicsFromLikedArticles(userId);
            foreach (var topic in likedTopics)
            {
                int topicId = GetTopicIndex(topic);
                if (topicId != -1) // Only add known topics
                {
                    if (!interestScores.ContainsKey(topicId))
                        interestScores[topicId] = 0;
                    interestScores[topicId] += 5; // Assign a weight of 5 for likes
                }
            }

            // Fetch interests from commented articles (medium priority)
            List<string> commentedTopics =  moderatorCollection.ArticleTopicsOnThemUserCommented(userId);
            foreach (var topic in commentedTopics)
            {
                int topicId = GetTopicIndex(topic);
                if (topicId != -1)
                {
                    if (!interestScores.ContainsKey(topicId))
                        interestScores[topicId] = 0;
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
                        interestScores[topicId] = 0;
                    interestScores[topicId] += 1; // Assign a weight of 1 for views
                }
            }

            // Now, we assign the scores to the interest matrix
            interestMatrix = new double[numUsers, numTopics];
            foreach (var topic in interestScores)
            {
                interestMatrix[userId, topic.Key] = topic.Value;
                knownEntries.Add((userId, topic.Key)); // Add known (i,j) pairs to S
            }//SOS MAP USERS TO ASCENDING IDS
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
            for (int iter = 0; iter < maxIterations; iter++)
            {
                foreach (var (i, j) in knownEntries)
                {
                    // Predict the rating for (i, j)
                    double predictedRating = PredictInterest(i, j);
                    double actualRating = interestMatrix[i, j];

                    // Compute error eij = actual - predicted
                    double error = actualRating - predictedRating;

                    // Update user feature matrix V and topic feature matrix F
                    for (int k = 0; k < numFeatures; k++)
                    {
                        double oldVik = V[i, k];
                        double oldFkj = F[k, j];

                        // Gradient descent update rules
                        V[i, k] += learningRate * (error * oldFkj - regularization * oldVik);
                        F[k, j] += learningRate * (error * oldVik - regularization * oldFkj);
                    }
                }

                // Calculate RMSE
                double rmse = ComputeRMSE();
                Console.WriteLine($"Iteration {iter + 1}, RMSE: {rmse}");

                // If RMSE is not decreasing, terminate early
                if (iter > 1 && Math.Abs(rmse) < 0.001)
                {
                    break;
                }
            }
        }


        // Predict the interest score for user i on topic j
        private double PredictInterest(int i, int j)
        {
            double interestScore = 0;
            for (int k = 0; k < numFeatures; k++)
            {
                interestScore += V[i, k] * F[k, j];
            }
            return interestScore;
        }


        // Compute Root Mean Square Error (RMSE) on the known entries
        private double ComputeRMSE()
        {
            double sumSquaredError = 0;
            foreach (var (i, j) in knownEntries)
            {
                double predictedRating = PredictInterest(i, j);
                double actualRating = interestMatrix[i, j];
                double error = actualRating - predictedRating;
                sumSquaredError += error * error;
            }

            return Math.Sqrt(sumSquaredError / knownEntries.Count);
        }

        
    }
}
