using Xunit;
using Subscribers;
public class RulesTests { [Theory][InlineData("Basic",2999)][InlineData("Premium",7999)][InlineData("Unknown",0)] public void Price(string plan,long cents)=>Assert.Equal(cents,Rules.Price(plan)); }
