using Pulumi.Aws.DynamoDB;
using Pulumi.Aws.DynamoDB.Inputs;

namespace nest.iac.generalinfra.Resources;

public sealed class DynamoTableCreator(string tableName)
{
    public Table Build() => new(tableName, new TableArgs
    {
        Name = tableName,
        BillingMode = "PAY_PER_REQUEST",
        HashKey = "id",
        RangeKey = "sk",
        Attributes = new[] { new TableAttributeArgs { Name = "id", Type = "S" }, new TableAttributeArgs { Name = "sk", Type = "S" } },
        Ttl = new TableTtlArgs { AttributeName = "ttl", Enabled = true }
    });
}
