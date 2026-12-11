using PayerDemo;
using Xunit;
public class AdjudicationTests {
 readonly Member member=new(1,"Synthetic",new(2026,1,1),new(2026,12,31));
 readonly Provider provider=new(1,"Demo",0.75m);
 [Fact] public void ActiveClaimCalculatesPayment(){var c=Adjudication.Evaluate(new(1,1,new(2026,6,1),100),member,provider);Assert.Equal("Approved",c.Status);Assert.Equal(75m,c.Allowed);Assert.Equal(60m,c.Paid);}
 [Fact] public void ExpiredCoverageDenies(){var c=Adjudication.Evaluate(new(1,1,new(2027,1,1),100),member,provider);Assert.Equal("Denied",c.Status);Assert.Equal(0m,c.Paid);}
 [Fact] public void RejectsNegativeAmount()=>Assert.Throws<ArgumentOutOfRangeException>(()=>Adjudication.Evaluate(new(1,1,new(2026,6,1),-1),member,provider));
 [Fact] public void CoverageBoundaryIsInclusive()=>Assert.True(Adjudication.Eligible(member,new(2026,12,31)));
}
