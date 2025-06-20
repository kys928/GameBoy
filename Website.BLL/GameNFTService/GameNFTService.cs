using Microsoft.Extensions.Options;
using Nethereum.Hex.HexConvertors.Extensions;
using Nethereum.Hex.HexTypes;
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
		public GameNFTDTO game;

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

		public async Task<GameNFTDTO> GetGameAsync(BigInteger gameId)
		{

			var handler = _web3.Eth.GetContractQueryHandler<GamesFunction>();
			var query = new GamesFunction { GameId = gameId };
			var result = await handler.QueryDeserializingToObjectAsync<GameNFTDTO>(query, _contractAddress);

			return result;
		}

		public async Task<bool> HasAdminRoleAsync(string address)
		{

			var handler = _web3.Eth.GetContractQueryHandler<HasRoleFunction>();
			var query = new HasRoleFunction
			{
				Role = Nethereum.Util.Sha3Keccack.Current.CalculateHash("ADMIN_ROLE").HexToByteArray(),
				Account = address
			};
			var result = await handler.QueryAsync<bool>(_contractAddress, query);

			return result;
		}

		public async Task<string> PurchaseGameNFTAsync(int userId, int gameId)
		{
			try
			{

				var userAddress = await GetUserWalletAddressAsync(userId);


				var contract = _web3.Eth.GetContract(ContractData.ABI, _contractAddress);
				var buyGameFunction = contract.GetFunction("buyGame");


				var ethToSend = Web3.Convert.ToWei(0.01m);


				// Estimate gas
				var gas = await buyGameFunction.EstimateGasAsync(
					//_web3.TransactionManager.Account.Address,
					//new HexBigInteger(ethToSend), // Ether value
					new BigInteger(gameId) // Only pass gameId
				);


				// Send the transaction
				var txHash = await buyGameFunction.SendTransactionAsync(
					from: _web3.TransactionManager.Account.Address,
					// Let the gas be estimated automatically
					gas: new HexBigInteger(gas),
					value: new HexBigInteger(ethToSend),
					new BigInteger(gameId) // SINGLE required parameter
				);


				return txHash;
			}
			catch (Exception ex)
			{

				return string.Empty;
			}
		}

		private async Task<string> GetUserWalletAddressAsync(int userId)
		{


			var walletAddress = "0xBDd91c0f4dBd94dda376Ec010792cf4af82544ac";

			return walletAddress;
		}
	}

}
