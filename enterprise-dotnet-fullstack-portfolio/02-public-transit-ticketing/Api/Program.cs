using Microsoft.EntityFrameworkCore;
using Transit;
var builder=WebApplication.CreateBuilder(args);
builder.Services.AddDbContext<DemoDb>(o=>o.UseSqlite(builder.Configuration.GetConnectionString("Demo")??"Data Source=demo.db"));
var app=builder.Build();
app.UseDefaultFiles();app.UseStaticFiles();
using(var scope=app.Services.CreateScope()){await scope.ServiceProvider.GetRequiredService<DemoDb>().Database.EnsureCreatedAsync();}
app.MapGet("/health",()=>Results.Ok(new{status="ok"}));
app.MapGet("/api/items",async(DemoDb db)=>await db.Items.AsNoTracking().OrderByDescending(x=>x.Id).Take(100).ToListAsync());
app.MapGet("/api/items/{id:int}",async(int id,DemoDb db)=>await db.Items.FindAsync(id) is Ticket item?Results.Ok(item):Results.NotFound());
app.MapGet("/api/routes",()=>new[]{"Blue Line","Green Line","Airport Express"});
app.MapPost("/api/items",async(TicketRequest r,DemoDb db)=>{if(!new[]{"Blue Line","Green Line","Airport Express"}.Contains(r.Route)||!Rules.ValidZones(r.Zones))return Results.BadRequest("Unknown route or invalid zones");var item=new Ticket{Route=r.Route,Zones=r.Zones,ReducedFare=r.ReducedFare,FareCents=Rules.Fare(r.Zones,r.ReducedFare)};db.Items.Add(item);await db.SaveChangesAsync();return Results.Created($"/api/items/{item.Id}",item);});
app.MapPost("/api/items/{id:int}/validate",async(int id,DemoDb db)=>{var item=await db.Items.FindAsync(id);if(item is null)return Results.NotFound();if(item.Status!="Issued")return Results.Conflict("Ticket already used");item.Status="Used";await db.SaveChangesAsync();return Results.Ok(item);});
app.Run();
