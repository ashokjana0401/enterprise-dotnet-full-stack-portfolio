using Microsoft.EntityFrameworkCore;
namespace Transit;
public class Ticket {public int Id{get;set;} public string Route{get;set;}="";public int Zones{get;set;} public bool ReducedFare{get;set;} public long FareCents{get;set;} public string Status{get;set;}="Issued";}
public record TicketRequest(string Route,int Zones,bool ReducedFare);
public static class Rules {public static bool ValidZones(int zones)=>zones>=1&&zones<=5; public static long Fare(int zones,bool reduced){if(!ValidZones(zones))throw new ArgumentOutOfRangeException(nameof(zones));long fare=200+75L*(zones-1);return reduced?fare/2:fare;}}
public class DemoDb(DbContextOptions<DemoDb> options):DbContext(options) { public DbSet<Ticket> Items=>Set<Ticket>(); protected override void OnModelCreating(ModelBuilder modelBuilder){} }
