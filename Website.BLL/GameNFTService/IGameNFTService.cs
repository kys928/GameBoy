using System.Numerics;

namespace Website.BLL.GameNFTService
{
    public interface IGameNFTService
    {
        Task<string> BuyGameAsync(BigInteger gameId, decimal ethToSend);
        Task<string> AddGameAsync(BigInteger gameId, string uri, BigInteger price);
        Task<string> WithdrawAsync();
        Task<string> GetTokenUriAsync(BigInteger tokenId);
        Task<BigInteger> GetNextTokenIdAsync();
        Task<GameNFTDTO> GetGameAsync(BigInteger gameId);
        Task<bool> HasAdminRoleAsync(string address);
        Task<string> PurchaseGameNFTAsync(int userId, int gameId);
    }
}
