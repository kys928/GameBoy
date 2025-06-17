using Website.BLL.DTOs;
using Website.BLL.GameNFTService;
using Website.DAL.PurchaseRepo;

public class PurchaseService : IPurchaseService
{
	private readonly IPurchaseRepository _purchaseRepository;
	private readonly IGameNFTService _gameNFTService;

	public PurchaseService(IPurchaseRepository purchaseRepository, IGameNFTService gameNFTService)
	{
		_purchaseRepository = purchaseRepository;
		_gameNFTService = gameNFTService;
	}

	public async Task<bool> PurchaseGameAsync(int userId, int gameId)
	{
		if (await _purchaseRepository.UserOwnsGameKeyAsync(userId, gameId))
			return false;

		// 1. Call blockchain to mint/transfer NFT
		var txHash = await _gameNFTService.PurchaseGameNFTAsync(userId, gameId);
		//var activationCode = await _purchaseRepository.GetGameKeyAsync(userId, gameId);
		if (string.IsNullOrEmpty(txHash)) return false;

		// 2. Save purchase in local DB


		return await _purchaseRepository.AssignGameKeyToUserAsync(userId, gameId, txHash);
	}

	public async Task<bool> UserOwnsGameKeyAsync(int userId, int gameId)
	{
		return await _purchaseRepository.UserOwnsGameKeyAsync(userId, gameId);
	}

	public async Task<List<GameKeyDTO>> GetGameKeysByUserIdAsync(int userId)
	{
		var gameKeys = await _purchaseRepository.GetGameKeysByUserIdAsync(userId);

		if (gameKeys == null || !gameKeys.Any())
		{
			Console.WriteLine("No game keys found for user.");
			return new List<GameKeyDTO>();
		}

		return gameKeys.Select(gk => new GameKeyDTO
		{
			ActivationCode = gk.ActivationCode ?? string.Empty,
			TransactionHash = gk.TransactionHash ?? string.Empty,
			PurchaseDate = gk.PurchaseDate,
			GameTitle = gk.Game?.Title ?? "Unknown Game"
		}).ToList();
	}

	public async Task<GameKeyDTO> GetGameKeyDtoAsync(int userId, int gameId)
	{
		var gameKey = await _purchaseRepository.GetGameKeyAsync(userId, gameId);

		if (gameKey == null)
		{
			Console.WriteLine("GameKey is null");
			return null;
		}

		return new GameKeyDTO
		{

			UserId = userId,
			GameId = gameId,
			ActivationCode = gameKey.ActivationCode ?? string.Empty,
			TransactionHash = gameKey.TransactionHash ?? string.Empty,
			PurchaseDate = gameKey.PurchaseDate,
			GameTitle = gameKey.Game?.Title ?? "Unknown Game"
		};
	}
}
