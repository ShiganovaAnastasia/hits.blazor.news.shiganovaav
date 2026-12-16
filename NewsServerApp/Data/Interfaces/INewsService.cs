namespace NewsServerApp.Data.Interfaces
{
    public interface INewsService
    {
        Task<IEnumerable<Article>> GetAllArticlesAsync();
        Task<IEnumerable<Article>> GetArticlesByCategoryAsync(int categoryId);
        Task<IEnumerable<Article>> GetArticlesBySourceAsync(int sourceId);
        Task<IEnumerable<Article>> GetFilteredArticlesAsync(int? categoryId, int? sourceId, string? searchText, string sortBy = "date");
        Task<IEnumerable<Article>> GetFeaturedArticlesAsync(int count = 3);
        Task<IEnumerable<Article>> GetRelatedArticlesAsync(int articleId, int count = 3);
        Task<Article?> GetArticleByIdAsync(int id);
        Task<IEnumerable<Category>> GetAllCategoriesAsync();
        Task<IEnumerable<Source>> GetAllSourcesAsync();
        Task SaveUserPreferencesAsync(string userId, List<int> preferredCategoryIds);
        Task<List<int>> GetUserPreferencesAsync(string userId);

        // Избранное
        Task ToggleFavoriteAsync(string userId, int articleId);
        Task<bool> IsFavoriteAsync(string userId, int articleId);
        Task<IEnumerable<Article>> GetFavoritesAsync(string userId);
        Task IncrementViewsAsync(int articleId);
    }
}
