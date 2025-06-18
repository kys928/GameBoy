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
			Console.WriteLine($"Initialized GameNFTService with contract address: {_contractAddress}");
		}

		public async Task<string> BuyGameAsync(BigInteger gameId, decimal ethToSend)
		{
			Console.WriteLine($"BuyGameAsync called with gameId: {gameId}, ethToSend: {ethToSend}");
			var handler = _web3.Eth.GetContractTransactionHandler<BuyGameFunction>();
			var tx = new BuyGameFunction
			{
				GameId = gameId,
				AmountToSend = Web3.Convert.ToWei(ethToSend),
				Gas = 300000
			};
			Console.WriteLine($"Sending transaction to BuyGameFunction with GameId: {tx.GameId}, AmountToSend: {tx.AmountToSend}, Gas: {tx.Gas}");
			return await handler.SendRequestAsync(_contractAddress, tx);
		}

		public async Task<string> AddGameAsync(BigInteger gameId, string uri, BigInteger price)
		{
			Console.WriteLine($"AddGameAsync called with gameId: {gameId}, uri: {uri}, price: {price}");
			var handler = _web3.Eth.GetContractTransactionHandler<AddGameFunction>();
			var tx = new AddGameFunction
			{
				GameId = gameId,
				Uri = uri,
				Price = price,
				Gas = 300000
			};
			Console.WriteLine($"Sending transaction to AddGameFunction with GameId: {tx.GameId}, Uri: {tx.Uri}, Price: {tx.Price}, Gas: {tx.Gas}");
			return await handler.SendRequestAsync(_contractAddress, tx);
		}

		public async Task<string> WithdrawAsync()
		{
			Console.WriteLine("WithdrawAsync called");
			var handler = _web3.Eth.GetContractTransactionHandler<WithdrawFunction>();
			var tx = new WithdrawFunction
			{
				Gas = 300000
			};
			Console.WriteLine($"Sending transaction to WithdrawFunction with Gas: {tx.Gas}");
			return await handler.SendRequestAsync(_contractAddress, tx);
		}

		public async Task<string> GetTokenUriAsync(BigInteger tokenId)
		{
			Console.WriteLine($"GetTokenUriAsync called with tokenId: {tokenId}");
			var handler = _web3.Eth.GetContractQueryHandler<TokenURIFunction>();
			var query = new TokenURIFunction { TokenId = tokenId };
			return await handler.QueryAsync<string>(_contractAddress, query);
		}

		public async Task<BigInteger> GetNextTokenIdAsync()
		{
			Console.WriteLine("GetNextTokenIdAsync called");
			var handler = _web3.Eth.GetContractQueryHandler<NextTokenIdFunction>();
			return await handler.QueryAsync<BigInteger>(_contractAddress, new NextTokenIdFunction());
		}

		public async Task<GameNFTDTO> GetGameAsync(BigInteger gameId)
		{
			Console.WriteLine($"GetGameAsync called with gameId: {gameId}");
			var handler = _web3.Eth.GetContractQueryHandler<GamesFunction>();
			var query = new GamesFunction { GameId = gameId };
			var result = await handler.QueryDeserializingToObjectAsync<GameNFTDTO>(query, _contractAddress);
			Console.WriteLine($"GetGameAsync result: Uri={result?.Uri}, Price={result?.Price}, Exists={result?.Exists}");
			return result;
		}

		public async Task<bool> HasAdminRoleAsync(string address)
		{
			Console.WriteLine($"HasAdminRoleAsync called with address: {address}");
			var handler = _web3.Eth.GetContractQueryHandler<HasRoleFunction>();
			var query = new HasRoleFunction
			{
				Role = Nethereum.Util.Sha3Keccack.Current.CalculateHash("ADMIN_ROLE").HexToByteArray(),
				Account = address
			};
			var result = await handler.QueryAsync<bool>(_contractAddress, query);
			Console.WriteLine($"HasAdminRoleAsync result: {result}");
			return result;
		}

		public async Task<string> PurchaseGameNFTAsync(int userId, int gameId)
		{
			try
			{
				Console.WriteLine($"PurchaseGameNFTAsync called with userId: {userId}, gameId: {gameId}");
				var userAddress = await GetUserWalletAddressAsync(userId);
				Console.WriteLine($"User wallet address: {userAddress}");

				var contract = _web3.Eth.GetContract(ContractData.ABI, _contractAddress);
				var buyGameFunction = contract.GetFunction("buyGame");

				// Hardcode the price of the game (e.g., 0.01 Ether)
				var ethToSend = Web3.Convert.ToWei(0.01m); // 0.01 Ether in Wei
				Console.WriteLine($"Hardcoded price (ethToSend): {ethToSend}");

				// Estimate gas
				var gas = await buyGameFunction.EstimateGasAsync(
					//_web3.TransactionManager.Account.Address,
					//new HexBigInteger(ethToSend), // Ether value
					new BigInteger(gameId) // Only pass gameId
				);
				Console.WriteLine($"Estimated gas: {gas.Value}");

				// Send the transaction
				var txHash = await buyGameFunction.SendTransactionAsync(
					from: _web3.TransactionManager.Account.Address,
					// Let the gas be estimated automatically
					gas: new HexBigInteger(gas),
					value: new HexBigInteger(ethToSend),
					new BigInteger(gameId) // SINGLE required parameter
				);
				Console.WriteLine($"Transaction hash: {txHash}");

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
			Console.WriteLine($"GetUserWalletAddressAsync called with userId: {userId}");
			// Simulated wallet address for debugging
			var walletAddress = "0xBDd91c0f4dBd94dda376Ec010792cf4af82544ac";
			Console.WriteLine($"Returning wallet address: {walletAddress}");
			return walletAddress;
		}
	}

}
