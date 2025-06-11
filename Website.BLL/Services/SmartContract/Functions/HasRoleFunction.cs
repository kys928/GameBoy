using Nethereum.ABI.FunctionEncoding.Attributes;
using Nethereum.Contracts;

[Function("hasRole", "bool")]
public class HasRoleFunction : FunctionMessage
{
    [Parameter("bytes32", "role", 1)]
    public byte[] Role { get; set; }

    [Parameter("address", "account", 2)]
    public string Account { get; set; }
}
