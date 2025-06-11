using Nethereum.ABI.FunctionEncoding.Attributes;
using Nethereum.Contracts;
using System.Numerics;

[Function("addGame")]
public class AddGameFunction : FunctionMessage
{
    [Parameter("uint256", "gameId", 1)]
    public BigInteger GameId { get; set; }

    [Parameter("string", "uri", 2)]
    public string Uri { get; set; }

    [Parameter("uint256", "price", 3)]
    public BigInteger Price { get; set; }
}
