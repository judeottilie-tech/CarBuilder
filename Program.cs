using CarBuilderAPI.Models;
using CarBuilderAPI.Models.DTOs;

List<PaintColor> paintColors = new List<PaintColor>
{  
    new PaintColor()
    {
        Id = 1,
        Price = 20.00M,
        Color = "Silver"
    },
    new PaintColor()
    {
        Id = 2,
        Price = 10.00M,
        Color = "Midnight Blue"
    },
    new PaintColor()
    {
        Id = 3,
        Price = 15.99M,
        Color = "Firebrick Red"
    },
    new PaintColor()
    {
        Id = 4,
        Price = 25.99M,
        Color = "Spring Green"
    }
};

List<Interior> interiors = new List<Interior>
{
    new Interior()
    {
        Id = 1,
        Price = 50.00M,
        Material = "Beige Fabric"
    },
    new Interior()
    {
        Id = 2,
        Price = 60.50M,
        Material = "Charcoal Fabric"
    },
    new Interior()
    {
        Id = 3,
        Price = 250.99M,
        Material = "White Leather"
    },
    new Interior()
    {
        Id = 4,
        Price = 500.90M,
        Material = "Black Leather"
    }
};

List<Technology> technologies = new List<Technology>
{
    new Technology()
    {
        Id = 1,
        Price = 200.99M,
        Package = "Basic Package (basic sound system)"
    },
    new Technology()
    {
        Id = 2,
        Price = 350.99M,
        Package = "Navigation Package (includes integrated navigation controls)"
    },
    new Technology()
    {
        Id = 3,
        Price = 300.00M,
        Package = "Visibility Package (includes side and rear cameras)"
    },
    new Technology()
    {
        Id = 4,
        Price = 600.00M,
        Package = "Ultra Package (includes navigation and visibility packages)"
    }
};

List<Wheels> wheels = new List<Wheels>
{
    new Wheels()
    {
        Id = 1,
        Price = 200.00M,
        Style = "17-inch Pair Radial"
    },
    new Wheels()
    {
        Id = 2,
        Price = 250.00M,
        Style = "17-inch Pair Radial Black"
    },
    new Wheels()
    {
        Id = 3,
        Price = 300.00M,
        Style = "18-inch Pair Spoke Silver"
    },
    new Wheels()
    {
        Id = 4,
        Price = 400.00M,
        Style = "18-inch Pair Spoke Black"
    },
};

List<Order> orders = new List<Order>
{};

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddCors();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
    app.UseCors(options =>
    {
        options.AllowAnyOrigin();
        options.AllowAnyMethod();
        options.AllowAnyHeader();
    });
}

app.UseHttpsRedirection();



app.MapGet("/paintcolors", () =>
{
    return paintColors.Select(pc => new PaintColorDTO
    {
        Id = pc.Id,
        Price = pc.Price,
        Color = pc.Color,
    });
});

app.MapGet("/interiors", () =>
{
    return interiors.Select(ir => new InteriorDTO
    {
        Id = ir.Id,
        Price = ir.Price,
        Material = ir.Material,
    });
});

app.MapGet("/technologies", () =>
{
    return technologies.Select(t => new TechnologyDTO
    {
        Id = t.Id,
        Price = t.Price,
        Package = t.Package
    });
});

app.MapGet("/wheels", () =>
{
    return wheels.Select(w => new WheelsDTO
    {
        Id = w.Id,
        Price = w.Price,
        Style = w.Style
    });
});

//orders cus itll be messy

//
//
//


app.MapGet("/orders", (int? paintId) =>
{
    foreach (Order order in orders)
    {
        order.Wheels = wheels.First(w => w.Id == order.WheelId);
        order.Technology = technologies.First(w => w.Id == order.TechnologyId);
        order.PaintColor = paints.First(w => w.Id == order.PaintId);
        order.Interior = interiors.First(w => w.Id == order.InteriorId);
    }

    List<Order> filteredOrders = orders.Where(o => !o.Fulfilled).ToList();

    if (paintId != null)
    {
        filteredOrders = filteredOrders.Where(order => order.PaintId == paintId).ToList();
    }

    return filteredOrders.Select(o => new OrderDTO
    {
        Id = o.Id,
        Timestamp = o.Timestamp,
        TechnologyId = o.TechnologyId,
        Technology = new TechnologyDTO
        {
            Id = o.Technology.Id,
            Package = o.Technology.Package,
            Price = o.Technology.Price
        },
        WheelId = o.WheelId,
        Wheels = new WheelsDTO
        {
            Id = o.Wheels.Id,
            Style = o.Wheels.Style,
            Price = o.Wheels.Price
        },
        InteriorId = o.InteriorId,
        Interior = new InteriorDTO
        {
            Id = o.Interior.Id,
            Material = o.Interior.Material,
            Price = o.Interior.Price
        },
        PaintId = o.PaintId,
        PaintColor = new PaintColorDTO
        {
            Id = o.PaintColor.Id,
            Color = o.PaintColor.Color,
            Price = o.PaintColor.Price
        },
    }).ToList();
});


app.MapPost("/orders", (Order order) =>
{
    order.Timestamp = DateTime.Now;
    order.Id = orders.Any() ? orders.Max(o => o.Id) + 1 : 1;
    orders.Add(order);

    return Results.Created($"/orders/{order.Id}", new OrderDTO
    {
        Id = order.Id,
        Timestamp = order.Timestamp,
        PaintId = order.PaintId,
        InteriorId = order.InteriorId,
        TechnologyId = order.TechnologyId,
        WheelId = order.WheelId
    });
});

app.MapPost("/orders/{id}/fulfill", (int id) =>
{
    Order order = orders.FirstOrDefault(o => o.Id == id);

    if (order == null)
    {
        return Results.NotFound();
    }

    order.Fulfilled = true;
    return Results.NoContent();
});
















app.Run();
