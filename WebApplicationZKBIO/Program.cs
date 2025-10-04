using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.EntityFrameworkCore;
using WebApplicationZKBIO;
using WebApplicationZKBIO.Models;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddEndpointsApiExplorer();


builder.Services.AddDbContext<ZkbioContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddSwaggerGen();
var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}



app.MapGet("/api/acctransactions/paged", async (
    ZkbioContext db, 
    int page,
    int pageSize,
    string? personnelID,
    string? deviceName,
    string? departmentNumber,
    string? departmentName,
    string? eventDescription,
    string? readerName,
    string? areaName,
    string? eventPoint,
    string? Name,
    string? serialNumber,
    string? cardNumber,
    DateTime? fromDate,
    DateTime? toDate

    ) =>
{
    if (page <= 0) page = 1;
    if (pageSize <= 0) pageSize = 50;
    var query = db.AccTransactions.AsNoTracking().AsQueryable();

    if (!string.IsNullOrEmpty(personnelID))
        query = query.Where(x => x.Pin.Contains(personnelID));

    if (!string.IsNullOrEmpty(deviceName))
        query = query.Where(x => x.DevAlias.Contains(deviceName));

    if (!string.IsNullOrEmpty(departmentNumber))
        query = query.Where(x => x.DeptCode.Contains(departmentNumber));

    if (!string.IsNullOrEmpty(departmentName))
        query = query.Where(x => x.DeptName.Contains(departmentName));

    //if (!string.IsNullOrEmpty(eventDescription))
    //    query = query.Where(x => x.EventDescription.Contains(eventDescription));

    if (!string.IsNullOrEmpty(readerName))
        query = query.Where(x => x.ReaderName.Contains(readerName));

    if (!string.IsNullOrEmpty(areaName))
        query = query.Where(x => x.AreaName.Contains(areaName));

    if (!string.IsNullOrEmpty(eventPoint))
        query = query.Where(x => x.EventPointName.Contains(eventPoint));


    if (!string.IsNullOrEmpty(Name))
        query = query.Where(x => x.Name.Contains(Name));

    if (!string.IsNullOrEmpty(serialNumber))
        query = query.Where(x => x.DevSn.Contains(serialNumber));

    //if (!string.IsNullOrEmpty(cardNumber))
    //    query = query.Where(x => x..Contains(cardNumber));

    if (fromDate.HasValue)
        query = query.Where(x => x.EventTime >= fromDate.Value);

    if (toDate.HasValue)
        query = query.Where(x => x.EventTime <= toDate.Value);

    var totalRecords = await query.CountAsync();
    var totalPages = (int)Math.Ceiling(totalRecords / (double)pageSize);

    var data = await query
       .OrderBy(x => x.EventTime) // nhớ thay Id = cột PK
       .Skip((page - 1) * pageSize)
       .Take(pageSize)
       .Select(p => new TransactionDto
       {
           AreaName = p.AreaName,
           DeptCode = p.DeptCode,
           DeptName = p.DeptName,
           DevAlias = p.DevAlias,
           DevSn = p.DevSn,
           EventPointName   = p.EventPointName,
           LastName = p.LastName,
           Name = p.Name,
           ReaderName = p.ReaderName,
           Pin = p.Pin,
       })
       .ToListAsync();
    return Results.Ok(new PagedResult<TransactionDto>
    {
        Total = totalRecords,
        Page = page,
        PageSize = pageSize,
        Data = data
    });





});


app.Run();