using Nethereum.ABI.FunctionEncoding.Attributes;
using System.Numerics;

[FunctionOutput]
public class GameDTO : IFunctionOutputDTO
{
    [Parameter("string", "uri", 1)]
    public string Uri { get; set; }

    [Parameter("uint256", "price", 2)]
    public BigInteger Price { get; set; }

    [Parameter("bool", "exists", 3)]
    public bool Exists { get; set; }
}
