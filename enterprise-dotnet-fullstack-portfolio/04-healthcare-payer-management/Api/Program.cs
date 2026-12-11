using Microsoft.EntityFrameworkCore;
using PayerDemo;
var builder=WebApplication.CreateBuilder(args);
var connection=builder.Configuration.GetConnectionString("Payer") ?? throw new InvalidOperationException("Set ConnectionStrings__Payer");
builder.Services.AddDbContext<PayerDb>(o=>o.UseSqlServer(connection));
var app=builder.Build();
app.UseDefaultFiles();app.UseStaticFiles();
using(var scope=app.Services.CreateScope()) {
 var db=scope.ServiceProvider.GetRequiredService<PayerDb>();
 await db.Database.EnsureCreatedAsync();
 if(!await db.Members.AnyAsync()) {db.Members.Add(new Member(0,"Demo Member",new DateOnly(2026,1,1),new DateOnly(2026,12,31)));await db.SaveChangesAsync();}
 if(!await db.Providers.AnyAsync()) {db.Providers.Add(new Provider(0,"Demo Clinic",0.75m));await db.SaveChangesAsync();}
}
app.MapGet("/api/members",async(PayerDb db)=>await db.Members.AsNoTracking().ToListAsync());
app.MapGet("/api/providers",async(PayerDb db)=>await db.Providers.AsNoTracking().ToListAsync());
app.MapGet("/api/eligibility/{id:int}",async(int id,DateOnly date,PayerDb db)=>{
 var m=await db.Members.FindAsync(id);return m is null?Results.NotFound():Results.Ok(new{memberId=id,date,eligible=Adjudication.Eligible(m,date)});
});
app.MapGet("/api/claims",async(PayerDb db)=>await db.Claims.AsNoTracking().OrderByDescending(c=>c.Id).Take(100).ToListAsync());
app.MapPost("/api/claims",async(Submission s,PayerDb db)=>{
 if(s.Billed<=0 || s.Billed>1000000 || decimal.Round(s.Billed,2)!=s.Billed || s.ServiceDate==default) return Results.BadRequest("Invalid billed amount or service date");
 var m=await db.Members.FindAsync(s.MemberId);var p=await db.Providers.FindAsync(s.ProviderId);
 if(m is null || p is null) return Results.BadRequest("Unknown member or provider");
 var c=Adjudication.Evaluate(s,m,p);db.Claims.Add(c);await db.SaveChangesAsync();return Results.Created($"/api/claims/{c.Id}",c);
});
app.MapGet("/api/claims/{id:int}",async(int id,PayerDb db)=>await db.Claims.FindAsync(id) is Claim c?Results.Ok(c):Results.NotFound());
app.MapGet("/api/claims/{id:int}/remittance",async(int id,PayerDb db)=>{
 var c=await db.Claims.FindAsync(id);return c is null?Results.NotFound():Results.Ok(new{claimId=c.Id,c.Billed,c.Allowed,c.Paid,adjustment=c.Billed-c.Paid,c.Status,c.Reason,format="Demo JSON; not an X12 835 transaction"});
});
app.Run();
