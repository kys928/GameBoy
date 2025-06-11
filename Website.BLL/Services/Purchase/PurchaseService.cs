using Website.BLL.GameNFTService;
using Website.DAL.Models;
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

        if (string.IsNullOrEmpty(txHash)) return false;

        // 2. Save purchase in local DB
        var userGame = new GameKey
        {
            UserId = userId,
            GameId = gameId,
            ActivationCode = Guid.NewGuid().ToString(), // Generate a unique activation code
            PurchaseDate = DateTime.UtcNow,
            TransactionHash = txHash
        };

        return await _purchaseRepository.AddGameKeyAsync(userGame);
    }
}
