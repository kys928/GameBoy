using Microsoft.Extensions.Options;
using Nethereum.Hex.HexConvertors.Extensions;
using Nethereum.Web3;
using Nethereum.Web3.Accounts;
using System.Numerics;
using Website.BLL.GameNFTService;
using Website.BLL.Services.SmartContractService.Data;

namespace Website.BLL.SmartContractService
{
    public class GameNFTService : IGameNFTService
    {
        private readonly Web3 _web3;
        private readonly string _contractAddress;

        public GameNFTService(Web3 web3, Account account, IOptions<BlockchainSettings> settings)
        {
            _web3 = web3;
            _contractAddress = settings.Value.ContractAddress;
        }

        public async Task<string> BuyGameAsync(BigInteger gameId, decimal ethToSend)
        {
            var handler = _web3.Eth.GetContractTransactionHandler<BuyGameFunction>();
            var tx = new BuyGameFunction
            {
                GameId = gameId,
                AmountToSend = Web3.Convert.ToWei(ethToSend),
                Gas = 300000
            };
            return await handler.SendRequestAsync(_contractAddress, tx);
        }

        public async Task<string> AddGameAsync(BigInteger gameId, string uri, BigInteger price)
        {
            var handler = _web3.Eth.GetContractTransactionHandler<AddGameFunction>();
            var tx = new AddGameFunction
            {
                GameId = gameId,
                Uri = uri,
                Price = price,
                Gas = 300000
            };
            return await handler.SendRequestAsync(_contractAddress, tx);
        }

        public async Task<string> WithdrawAsync()
        {
            var handler = _web3.Eth.GetContractTransactionHandler<WithdrawFunction>();
            var tx = new WithdrawFunction
            {
                Gas = 300000
            };
            return await handler.SendRequestAsync(_contractAddress, tx);
        }

        public async Task<string> GetTokenUriAsync(BigInteger tokenId)
        {
            var handler = _web3.Eth.GetContractQueryHandler<TokenURIFunction>();
            var query = new TokenURIFunction { TokenId = tokenId };
            return await handler.QueryAsync<string>(_contractAddress, query);
        }

        public async Task<BigInteger> GetNextTokenIdAsync()
        {
            var handler = _web3.Eth.GetContractQueryHandler<NextTokenIdFunction>();
            return await handler.QueryAsync<BigInteger>(_contractAddress, new NextTokenIdFunction());
        }

        public async Task<GameDTO> GetGameAsync(BigInteger gameId)
        {
            var handler = _web3.Eth.GetContractQueryHandler<GamesFunction>();
            var query = new GamesFunction { GameId = gameId };
            return await handler.QueryDeserializingToObjectAsync<GameDTO>(query, _contractAddress);
        }

        public async Task<bool> HasAdminRoleAsync(string address)
        {

            var handler = _web3.Eth.GetContractQueryHandler<HasRoleFunction>();

            var query = new HasRoleFunction
            {
                Role = Nethereum.Util.Sha3Keccack.Current.CalculateHash("ADMIN_ROLE").HexToByteArray(),
                Account = address
            };
            return await handler.QueryAsync<bool>(_contractAddress, query);
        }

        public async Task<string> PurchaseGameNFTAsync(int userId, int gameId)
        {
            try
            {

                var userAddress = await GetUserWalletAddressAsync(userId);


                var contract = _web3.Eth.GetContract(ContractData.ABI, _contractAddress);


                var mintFunction = contract.GetFunction("mint");


                var gas = await mintFunction.EstimateGasAsync(userAddress, new BigInteger(gameId));


                var txHash = await mintFunction.SendTransactionAsync(_web3.TransactionManager.Account.Address, gas, null, userAddress, new BigInteger(gameId));

                return txHash;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Blockchain minting failed: {ex.Message}");
                return string.Empty;
            }
        }

        private async Task<string> GetUserWalletAddressAsync(int userId)
        {
            // TODO: Query DB for user's wallet address by userId
            return "0xBDd91c0f4dBd94dda376Ec010792cf4af82544ac";
        }

    }

}
