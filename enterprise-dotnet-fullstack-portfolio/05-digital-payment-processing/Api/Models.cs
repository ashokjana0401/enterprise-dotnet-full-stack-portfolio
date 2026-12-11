using Microsoft.EntityFrameworkCore;
namespace DigitalPayments;
public class Transaction {public int Id{get;set;} public string Reference{get;set;}="";public long AmountCents{get;set;}public string Status{get;set;}="Authorized";}
public record TransactionRequest(string Reference,long AmountCents);
public static class Rules {public static bool Valid(long cents)=>cents>0&&cents<=10000000;public static string? Transition(string state,string action)=>(state,action) switch {("Authorized","capture")=>"Captured",("Authorized","void")=>"Voided",("Captured","refund")=>"Refunded",_=>null};}
public class DemoDb(DbContextOptions<DemoDb> options):DbContext(options) { public DbSet<Transaction> Items=>Set<Transaction>(); protected override void OnModelCreating(ModelBuilder modelBuilder){modelBuilder.Entity<Transaction>().HasIndex(x=>x.Reference).IsUnique();} }
