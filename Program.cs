using Microsoft.EntityFrameworkCore;
using Payments;
var builder=WebApplication.CreateBuilder(args);
builder.Services.AddDbContext<DemoDb>(o=>o.UseSqlite(builder.Configuration.GetConnectionString("Demo")??"Data Source=demo.db"));
var app=builder.Build();
app.UseDefaultFiles();app.UseStaticFiles();
using(var scope=app.Services.CreateScope()){await scope.ServiceProvider.GetRequiredService<DemoDb>().Database.EnsureCreatedAsync();}
app.MapGet("/health",()=>Results.Ok(new{status="ok"}));
app.MapGet("/api/items",async(DemoDb db)=>await db.Items.AsNoTracking().OrderByDescending(x=>x.Id).Take(100).ToListAsync());
app.MapGet("/api/items/{id:int}",async(int id,DemoDb db)=>await db.Items.FindAsync(id) is Payment item?Results.Ok(item):Results.NotFound());
app.MapPost("/api/items",async(PaymentRequest r,DemoDb db)=>{ if(string.IsNullOrWhiteSpace(r.Reference)||r.Reference.Length>80||!Rules.Valid(r.AmountCents))return Results.BadRequest("Invalid reference or amount"); if(await db.Items.AnyAsync(x=>x.Reference==r.Reference))return Results.Conflict("Duplicate reference"); var item=new Payment{Reference=r.Reference,AmountCents=r.AmountCents}; db.Items.Add(item); await db.SaveChangesAsync(); return Results.Created($"/api/items/{item.Id}",item); });
app.MapPost("/api/items/{id:int}/reconcile",async(int id,ReconcileRequest r,DemoDb db)=>{var item=await db.Items.FindAsync(id);if(item is null)return Results.NotFound();if(!Rules.Valid(r.SettlementCents))return Results.BadRequest("Invalid settlement");if(item.Status=="Reconciled")return Results.Conflict("Already reconciled");item.Status=Rules.Reconcile(item.AmountCents,r.SettlementCents);item.Exception=item.Status=="Exception"?"Settlement mismatch":null;await db.SaveChangesAsync();return Results.Ok(item);});
app.Run();
