namespace SmartContractService
{

	class Program
	{
		static async Task Main(string[] args)
		{

			var privateKey = "0x463414fe100de258f239f001972bb2edd39e3ff38fd87a8a8e6b8e10e06ed80b";
			var rpcUrl = "https://tea-sepolia.g.alchemy.com/v2/ykawgqJ8-332btCFHPcWttehdzrkYTCG";
			var abi = ContractData.ABI;
			var ByteCode = ContractData.BYTECODE;

			try
			{
				var deployer = new ContractDeployer(privateKey, rpcUrl);
				var contractAddress = await deployer.DeployGameNFTAsync(abi, ByteCode);
				Console.WriteLine($"✅ Contract deployed to address: {contractAddress}");
			}
			catch (Exception ex)
			{
				Console.WriteLine($"❌ Deployment failed: {ex.Message}");
			}
		}
	}
}


