using Microsoft.EntityFrameworkCore;
using DigitalPayments;
var builder=WebApplication.CreateBuilder(args);
builder.Services.AddDbContext<DemoDb>(o=>o.UseSqlite(builder.Configuration.GetConnectionString("Demo")??"Data Source=demo.db"));
var app=builder.Build();
app.UseDefaultFiles();app.UseStaticFiles();
using(var scope=app.Services.CreateScope()){await scope.ServiceProvider.GetRequiredService<DemoDb>().Database.EnsureCreatedAsync();}
app.MapGet("/health",()=>Results.Ok(new{status="ok"}));
app.MapGet("/api/items",async(DemoDb db)=>await db.Items.AsNoTracking().OrderByDescending(x=>x.Id).Take(100).ToListAsync());
app.MapGet("/api/items/{id:int}",async(int id,DemoDb db)=>await db.Items.FindAsync(id) is Transaction item?Results.Ok(item):Results.NotFound());
app.MapPost("/api/items",async(TransactionRequest r,DemoDb db)=>{if(string.IsNullOrWhiteSpace(r.Reference)||r.Reference.Length>80||!Rules.Valid(r.AmountCents))return Results.BadRequest("Invalid reference or amount");if(await db.Items.AnyAsync(x=>x.Reference==r.Reference))return Results.Conflict("Duplicate reference");var item=new Transaction{Reference=r.Reference,AmountCents=r.AmountCents};db.Items.Add(item);await db.SaveChangesAsync();return Results.Created($"/api/items/{item.Id}",item);});
app.MapPost("/api/items/{id:int}/{action}",async(int id,string action,DemoDb db)=>{var item=await db.Items.FindAsync(id);if(item is null)return Results.NotFound();var next=Rules.Transition(item.Status,action);if(next is null)return Results.Conflict("Invalid payment transition");item.Status=next;await db.SaveChangesAsync();return Results.Ok(item);});
app.Run();
