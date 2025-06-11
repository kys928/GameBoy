using Nethereum.ABI.FunctionEncoding.Attributes;
using Nethereum.Contracts;
using System.Numerics;

[Function("buyGame")]
public class BuyGameFunction : FunctionMessage
{
    [Parameter("uint256", "gameId", 1)]
    public BigInteger GameId { get; set; }
}
