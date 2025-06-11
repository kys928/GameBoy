using Nethereum.Hex.HexTypes;
using Nethereum.Web3;
using Nethereum.Web3.Accounts;

namespace Website.BLL.Services.SmartContractService.Deployer
{
    public class ContractDeployer
    {
        private readonly Web3 _web3;

        public ContractDeployer(string privateKey, string rpcUrl)
        {
            var account = new Account(privateKey);
            _web3 = new Web3(account, rpcUrl);
        }

        public async Task<string> DeployGameNFTAsync(string abi, string bytecode)
        {
            var gas = new HexBigInteger(6000000);



            var txnHash = await _web3.Eth.DeployContract.SendRequestAsync(
                abi, bytecode, _web3.TransactionManager.Account.Address, gas);

            Console.WriteLine($"🔄 Sent deployment transaction: {txnHash}");

            var receipt = await _web3.Eth.Transactions.GetTransactionReceipt.SendRequestAsync(txnHash);

            while (receipt == null)
            {
                Console.WriteLine("⌛ Waiting for receipt...");
                await Task.Delay(5000);
                receipt = await _web3.Eth.Transactions.GetTransactionReceipt.SendRequestAsync(txnHash);
            }

            if (receipt.ContractAddress == null)
            {
                throw new Exception($"Contract code not deployed successfully Gas Used: {receipt.GasUsed}");

            }

            if (receipt.Status.Value == 0)
            {
                throw new Exception("Deployment transaction reverted");
            }


            return receipt.ContractAddress;

        }
    }
}
