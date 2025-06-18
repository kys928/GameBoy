using Nethereum.ABI.FunctionEncoding.Attributes;
using Nethereum.Contracts;
using System.Numerics;

[Function("games", typeof(GameNFTDTO))]
public class GamesFunction : FunctionMessage
{
    [Parameter("uint256", "gameId", 1)]
    public BigInteger GameId { get; set; }
}
