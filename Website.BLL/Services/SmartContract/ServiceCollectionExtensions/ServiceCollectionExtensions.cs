using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using Nethereum.Web3;
using Nethereum.Web3.Accounts;
using Website.BLL.GameNFTService;
using Website.BLL.SmartContractService;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddBlockchainServices(this IServiceCollection services, IConfiguration config)
    {
        var privateKey = config["Blockchain:PrivateKey"];
        var rpcUrl = config["Blockchain:RpcUrl"];
        var contractAddress = config["Blockchain:ContractAddress"];

        var account = new Account(privateKey);
        var web3 = new Web3(account, rpcUrl);

        services.Configure<BlockchainSettings>(config.GetSection("Blockchain"));




        services.AddSingleton(account);
        services.AddSingleton(web3);
        services.AddSingleton<IGameNFTService>(sp =>
        {
            var acc = sp.GetRequiredService<Account>();
            var w3 = sp.GetRequiredService<Web3>();
            var settings = sp.GetRequiredService<IOptions<BlockchainSettings>>();
            return new GameNFTService(w3, acc, settings);
        });

        return services;
    }
}
