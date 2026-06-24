using NetArchTest.Rules;
using Xunit;

namespace IndustrialLogic.Tests;

public class ArchTests
{
    [Fact]
    public void Order_ShouldNotDependOn_OrderStore()
    {
        var result = Types.InAssembly(typeof(Order).Assembly)
            .That().HaveName("Order")
            .ShouldNot().HaveDependencyOn("IndustrialLogic.OrderStore")
            .GetResult();

        Assert.True(result.IsSuccessful,
            "Domain class Order must not depend on persistence class OrderStore.");
    }
}
