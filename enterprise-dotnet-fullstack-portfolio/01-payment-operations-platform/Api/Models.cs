using Microsoft.EntityFrameworkCore;
namespace Payments;
public class Payment { public int Id {get;set;} public string Reference {get;set;}=""; public long AmountCents {get;set;} public string Status {get;set;}="Pending"; public string? Exception {get;set;} }
public record PaymentRequest(string Reference,long AmountCents);
public record ReconcileRequest(long SettlementCents);
public static class Rules { public static bool Valid(long amount)=>amount>0 && amount<=100000000; public static string Reconcile(long expected,long actual)=>expected==actual?"Reconciled":"Exception"; }
public class DemoDb(DbContextOptions<DemoDb> options):DbContext(options) { public DbSet<Payment> Items=>Set<Payment>(); protected override void OnModelCreating(ModelBuilder modelBuilder){modelBuilder.Entity<Payment>().HasIndex(x=>x.Reference).IsUnique();} }
