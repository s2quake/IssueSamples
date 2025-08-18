using System.Collections.Immutable;

namespace IssueSamples.Tests;

public class UnitTest1
{
    [Fact]
    public void Test1()
    {
        var bits = ImmutableArray.Create(true, false, true);
        Assert.Equal([true, false, true], bits);
    }

    [Fact]
    public void Test2()
    {
        var bits = ImmutableArray.Create(true, false, true);
        Assert.Equal([true, false, true], bits.ToArray());
    }
}
