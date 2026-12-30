using BankLoanApprovalSystem.Repositories;
using BankLoanApprovalSystem.Repositories.Interfaces;
using BankLoanApprovalSystem.Services;
using BankLoanApprovalSystem.Services.Interfaces;
using BankLoanApprovalSystem.Data;
using Microsoft.EntityFrameworkCore;
using BankLoanApprovalSystem.Middleware;


var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();

builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseNpgsql(
        builder.Configuration.GetConnectionString("DefaultConnection")
    )
);


// 注册 Repository
builder.Services.AddScoped<ILoanRepository, LoanRepository>();

// 注册 Service
builder.Services.AddScoped<ILoanService, LoanService>();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();


app.UseMiddleware<ExceptionHandlingMiddleware>();


using (var scope = app.Services.CreateScope())
{
    var dbContext = scope.ServiceProvider
        .GetRequiredService<ApplicationDbContext>();

    var canConnect = dbContext.Database.CanConnect();

    Console.WriteLine(
        $"PostgreSQL connection: {(canConnect ? "Success" : "Failed")}"
    );
}

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
