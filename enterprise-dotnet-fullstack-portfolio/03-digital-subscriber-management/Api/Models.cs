using Microsoft.EntityFrameworkCore;
namespace Subscribers;
public class Subscription {public int Id{get;set;}public string Account{get;set;}="";public string Plan{get;set;}="";public long MonthlyCents{get;set;}public string Status{get;set;}="Active";public int Invoices{get;set;}}
public record SubscriptionRequest(string Account,string Plan);
public record PlanRequest(string Plan);
public static class Rules {public static long Price(string plan)=>plan switch{"Basic"=>2999,"Plus"=>4999,"Premium"=>7999,_=>0};}
public class DemoDb(DbContextOptions<DemoDb> options):DbContext(options) { public DbSet<Subscription> Items=>Set<Subscription>(); protected override void OnModelCreating(ModelBuilder modelBuilder){modelBuilder.Entity<Subscription>().HasIndex(x=>x.Account).IsUnique();} }
