using Website.BLL.DTOs;

public interface IPurchaseService
{
	Task<bool> PurchaseGameAsync(int userId, int gameId);
	Task<bool> UserOwnsGameKeyAsync(int userId, int gameId);
	Task<GameKeyDTO> GetGameKeyDtoAsync(int userId, int gameId);
	Task<List<GameKeyDTO>> GetGameKeysByUserIdAsync(int userId);
}





