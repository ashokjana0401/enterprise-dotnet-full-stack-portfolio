using Xunit;
using Payments;
public class RulesTests { [Theory][InlineData(100,100,"Reconciled")][InlineData(100,99,"Exception")] public void Settlement(long expected,long actual,string status)=>Assert.Equal(status,Rules.Reconcile(expected,actual)); [Fact] public void RejectZero()=>Assert.False(Rules.Valid(0)); }
