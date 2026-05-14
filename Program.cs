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

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();



app.MapGet("/paintcolor", () =>
{
    return paintColors.Select(pc => new PaintColorDTO
    {
        Id = pc.Id,
        Price = pc.Price,
        Color = pc.Color,
    });
});

app.MapGet("/interior", () =>
{
    return interiors.Select(ir => new InteriorDTO
    {
        Id = ir.Id,
        Price = ir.Price,
        Material = ir.Material,
    });
});

app.MapGet("/techologies", () =>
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


app.MapGet("/orders", () =>
{
    return orders.Select(order =>
    {
    PaintColor paintColor = paintColors.FirstOrDefault(pc => pc.Id == order.PaintId);
    Interior interior = interiors.FirstOrDefault(ir => ir.Id == order.InteriorId);
    Technology technology = technologies.FirstOrDefault(t => t.Id == order.TechnologyId);
    Wheels wheel = wheels.FirstOrDefault(w => w.Id == order.WheelId);

    return new OrderDTO
    {
        Id = order.Id,
        Timestamp = order.Timestamp,
        PaintId = order.PaintId,
        InteriorId = order.InteriorId,
        TechnologyId = order.TechnologyId,
        WheelId = order.WheelId,
        PaintColor = paintColor == null ? null : new PaintColorDTO
        {
            Id = paintColor.Id,
            Price = paintColor.Price,
            Color = paintColor.Color
        },
        Interior = interior == null ? null : new InteriorDTO
        {
            Id = interior.Id,
            Price = interior.Price,
            Material = interior.Material
        },
        Technology = technology == null ? null : new TechnologyDTO
        {
            Id = technology.Id,
            Price = technology.Price,
            Package = technology.Package
        },
        Wheels = wheel == null ? null : new WheelsDTO
        {
            Id = wheel.Id,
            Price = wheel.Price,
            Style = wheel.Style
        }
    };
    }); 
});   


app.MapPost("/orders", (Order order) =>
{
    PaintColor paintColor = paintColors.FirstOrDefault(pc => pc.Id == order.PaintId);

    if (paintColor == null)
    {
        return Results.BadRequest();
    }

    Interior interior = interiors.FirstOrDefault(ir => ir.Id == order.InteriorId);

    if (interior == null)
    {
        return Results.BadRequest();
    }

    Technology technology = technologies.FirstOrDefault(t => t.Id == order.TechnologyId);

    if (technology == null)
    {
        return Results.BadRequest();
    }

    Wheels wheel = wheels.FirstOrDefault(w => w.Id == order.WheelId);

    if (wheels == null)
    {
        return Results.BadRequest();
    }

    order.Timestamp = DateTime.Now;
    order.Id = orders.Max(o => o.Id) + 1;
    orders.Add(order);

    return Results.Created($"/orders/{order.Id}", new OrderDTO
    {
        Id = order.Id,
        Timestamp = order.Timestamp,
        PaintId = order.PaintId,
        InteriorId = order.InteriorId,
        TechnologyId = order.TechnologyId,
        WheelId = order.WheelId,
        PaintColor = paintColor == null ? null : new PaintColorDTO
        {
            Id = paintColor.Id,
            Price = paintColor.Price,
            Color = paintColor.Color
        },
        Interior = interior == null ? null : new InteriorDTO
        {
            Id = interior.Id,
            Price = interior.Price,
            Material = interior.Material
        },
        Technology = technology == null ? null : new TechnologyDTO
        {
            Id = technology.Id,
            Price = technology.Price,
            Package = technology.Package
        },
        Wheels = wheel == null ? null : new WheelsDTO
        {
            Id = wheel.Id,
            Price = wheel.Price,
            Style = wheel.Style
        }
    });
});















app.Run();
