using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using SK_TECH.DAL;
using SK_TECH.DomainModels.Entites;
using SK_TECH.Services.Implementation;
using SK_TECH.Services.Interface;
using SK_TECH.Shared_Utilies.Implementation;
using SK_TECH.Shared_Utilies.Interface;
using SK_TECH.Shared_Utilies.Model;
using System;
using static Azure.Core.HttpHeader;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("Data"))
);
builder.Services.AddIdentity<User, Role>().
                AddEntityFrameworkStores<AppDbContext>().AddDefaultTokenProviders();

builder.Services.AddScoped<DbContext, AppDbContext>();
builder.Services.AddTransient<IRepo<User>, Repo<User>>();
builder.Services.AddScoped<IService<User>,Service<User>>();
builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
var app = builder.Build();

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
