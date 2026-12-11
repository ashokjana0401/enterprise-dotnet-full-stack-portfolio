using Microsoft.EntityFrameworkCore;
using Subscribers;
var builder=WebApplication.CreateBuilder(args);
builder.Services.AddDbContext<DemoDb>(o=>o.UseSqlite(builder.Configuration.GetConnectionString("Demo")??"Data Source=demo.db"));
var app=builder.Build();
app.UseDefaultFiles();app.UseStaticFiles();
using(var scope=app.Services.CreateScope()){await scope.ServiceProvider.GetRequiredService<DemoDb>().Database.EnsureCreatedAsync();}
app.MapGet("/health",()=>Results.Ok(new{status="ok"}));
app.MapGet("/api/items",async(DemoDb db)=>await db.Items.AsNoTracking().OrderByDescending(x=>x.Id).Take(100).ToListAsync());
app.MapGet("/api/items/{id:int}",async(int id,DemoDb db)=>await db.Items.FindAsync(id) is Subscription item?Results.Ok(item):Results.NotFound());
app.MapGet("/api/plans",()=>new[]{"Basic","Plus","Premium"}.Select(p=>new{plan=p,monthlyCents=Rules.Price(p)}));
app.MapPost("/api/items",async(SubscriptionRequest r,DemoDb db)=>{if(string.IsNullOrWhiteSpace(r.Account)||r.Account.Length>80||Rules.Price(r.Plan)==0)return Results.BadRequest("Invalid account or plan");if(await db.Items.AnyAsync(x=>x.Account==r.Account))return Results.Conflict("Account exists");var item=new Subscription{Account=r.Account,Plan=r.Plan,MonthlyCents=Rules.Price(r.Plan)};db.Items.Add(item);await db.SaveChangesAsync();return Results.Created($"/api/items/{item.Id}",item);});
app.MapPost("/api/items/{id:int}/change-plan",async(int id,PlanRequest r,DemoDb db)=>{var item=await db.Items.FindAsync(id);if(item is null)return Results.NotFound();if(item.Status!="Active"||Rules.Price(r.Plan)==0)return Results.BadRequest("Invalid plan or inactive account");item.Plan=r.Plan;item.MonthlyCents=Rules.Price(r.Plan);await db.SaveChangesAsync();return Results.Ok(item);});
app.MapPost("/api/items/{id:int}/bill",async(int id,DemoDb db)=>{var item=await db.Items.FindAsync(id);if(item is null)return Results.NotFound();if(item.Status!="Active")return Results.Conflict();item.Invoices++;await db.SaveChangesAsync();return Results.Ok(new{item.Id,item.Invoices,item.MonthlyCents});});
app.Run();
