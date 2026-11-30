namespace CrewlyAPI.Shared.Services.UserInterest;

public interface IUserInterestService
{
    /// <summary>
    /// Handles like and unlike events by updating the weights of tags associated with the post.
    /// </summary>
    Task HandleLikeInteractionAsync(int userId, int postId, bool isLiked);

    /// <summary>
    /// Stores user interest when a new post is created with specific tags' category.
    /// </summary>
    Task HandlePostCreatedAsync(int userId, List<int> tagIds);

    /// <summary>
    /// Updates the user's interest matrix based on their favorite games.
    /// </summary>
    Task SyncFavouriteGamesAsync(int userId, List<int> currentFavTagIds, List<int> newFavTagIds);

    /// <summary>
    /// Analyzes the user's profile description and extracts relevant keywords and games.
    /// </summary>
    Task ParseAndSyncDescriptionAsync(int userId, string description);

    /// <summary>
    /// Returns a dictionary containing the user's tag weights (TagId -> Weight).
    /// </summary>
    Task<Dictionary<int, float>> GetUserTagWeightsAsync(int userId);

    /// <summary>
    /// Calculates the user's total interest weight for cold start checks.
    /// </summary>
    Task<float> GetUserTotalWeightAsync(int userId);
}