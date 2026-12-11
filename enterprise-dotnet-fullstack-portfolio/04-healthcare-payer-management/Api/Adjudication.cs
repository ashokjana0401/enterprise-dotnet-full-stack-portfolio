namespace PayerDemo;
public static class Adjudication {
 public static bool Eligible(Member m, DateOnly date) => date >= m.Effective && date <= m.Expiration;
 public static Claim Evaluate(Submission s,Member m,Provider p) {
  if(s.Billed <= 0 || s.Billed > 1000000) throw new ArgumentOutOfRangeException(nameof(s.Billed));
  if(p.ContractRate < 0 || p.ContractRate > 1) throw new ArgumentOutOfRangeException(nameof(p.ContractRate));
  var c = new Claim { MemberId=s.MemberId,ProviderId=s.ProviderId,ServiceDate=s.ServiceDate,Billed=s.Billed };
  if(!Eligible(m,s.ServiceDate)){c.Status="Denied";c.Reason="Coverage inactive on service date";return c;}
  c.Allowed=Math.Round(s.Billed*p.ContractRate,2,MidpointRounding.AwayFromZero);
  c.Paid=Math.Round(c.Allowed*0.8m,2,MidpointRounding.AwayFromZero);
  c.Status="Approved";c.Reason="Illustrative contract and coinsurance rules";return c;
 }
}
