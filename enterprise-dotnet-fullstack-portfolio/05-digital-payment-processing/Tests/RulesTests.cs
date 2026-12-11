using Xunit;
using DigitalPayments;
public class RulesTests { [Theory][InlineData("Authorized","capture","Captured")][InlineData("Captured","refund","Refunded")][InlineData("Authorized","refund",null)][InlineData("Authorized","void","Voided")]public void Lifecycle(string state,string action,string? result)=>Assert.Equal(result,Rules.Transition(state,action));[Fact]public void NegativeAmount()=>Assert.False(Rules.Valid(-1)); }
