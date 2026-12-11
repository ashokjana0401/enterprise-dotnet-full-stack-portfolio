using Xunit;
using Transit;
public class RulesTests { [Theory][InlineData(1,false,200)][InlineData(3,true,175)] public void Fare(int zones,bool reduced,long expected)=>Assert.Equal(expected,Rules.Fare(zones,reduced));[Fact]public void InvalidZone()=>Assert.Throws<ArgumentOutOfRangeException>(()=>Rules.Fare(0,false)); }
