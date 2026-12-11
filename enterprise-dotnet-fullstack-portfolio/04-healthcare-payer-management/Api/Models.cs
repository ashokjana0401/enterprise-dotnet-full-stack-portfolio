using Microsoft.EntityFrameworkCore;
namespace PayerDemo;
public record Member(int Id, string Name, DateOnly Effective, DateOnly Expiration);
public record Provider(int Id, string Name, decimal ContractRate);
public class Claim {
 public int Id {get;set;} public int MemberId {get;set;} public int ProviderId {get;set;}
 public DateOnly ServiceDate {get;set;} public decimal Billed {get;set;}
 public decimal Allowed {get;set;} public decimal Paid {get;set;}
 public string Status {get;set;} = "Pending";
 public string Reason {get;set;} = "";
}
public record Submission(int MemberId,int ProviderId,DateOnly ServiceDate,decimal Billed);
public class PayerDb(DbContextOptions<PayerDb> options):DbContext(options) {
 public DbSet<Member> Members => Set<Member>(); public DbSet<Provider> Providers => Set<Provider>(); public DbSet<Claim> Claims => Set<Claim>();
 protected override void OnModelCreating(ModelBuilder b) {
  b.Entity<Claim>().HasOne<Member>().WithMany().HasForeignKey(x=>x.MemberId);
  b.Entity<Claim>().HasOne<Provider>().WithMany().HasForeignKey(x=>x.ProviderId);
  foreach(var p in new[]{nameof(Claim.Billed),nameof(Claim.Allowed),nameof(Claim.Paid)}) b.Entity<Claim>().Property<decimal>(p).HasPrecision(18,2);
  b.Entity<Provider>().Property(x=>x.ContractRate).HasPrecision(5,4);
 }
}
