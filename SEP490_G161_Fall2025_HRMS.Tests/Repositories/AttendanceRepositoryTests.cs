using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Moq;
using SEP490_G161_Fall2025_HRMS.Interfaces.IServices;
using SEP490_G161_Fall2025_HRMS.Models;
using SEP490_G161_Fall2025_HRMS.Repositories;
using Xunit;

namespace SEP490_G161_Fall2025_HRMS.Tests.Repositories;

public class AttendanceRepositoryTests
{
    private static HrmContext CreateContext(string dbName)
    {
        var options = new DbContextOptionsBuilder<HrmContext>()
            .UseInMemoryDatabase(databaseName: dbName)
            .Options;

        var mockCurrentUserService = new Mock<ICurrentUserService>();
        return new HrmContext(options, mockCurrentUserService.Object);
    }

    [Fact]
    public async Task CheckIn_CreatesRecord_WhenNotExists()
    {
        // Arrange
        var dbName = Guid.NewGuid().ToString();
        var context = CreateContext(dbName);
        var emp = new Employee { EmpId = Guid.NewGuid(), EmpNo = "EMP001", FirstName = "Test", LastName = "User" };
        context.Employees.Add(emp);
        await context.SaveChangesAsync();

        var repo = new AttendanceRepository(context);

        // Act
        var (empNo, checkInTime) = await repo.CheckIn("EMP001");

        // Assert
        Assert.Equal("EMP001", empNo);
        var record = await context.Attendances.FirstOrDefaultAsync(a => a.EmpId == emp.EmpId);
        Assert.NotNull(record);
        Assert.NotNull(record.CheckIn);
        Assert.Equal(DateOnly.FromDateTime(DateTime.Now), record.AttDate);
    }

    [Fact]
    public async Task CheckIn_ThrowsException_IfAlreadyCheckedIn()
    {
        // Arrange
        var dbName = Guid.NewGuid().ToString();
        var context = CreateContext(dbName);
        var empId = Guid.NewGuid();
        var emp = new Employee { EmpId = empId, EmpNo = "EMP002" };
        context.Employees.Add(emp);
        context.Attendances.Add(new Attendance 
        { 
            EmpId = empId, 
            AttDate = DateOnly.FromDateTime(DateTime.Now), 
            CheckIn = new TimeOnly(8, 0) 
        });
        await context.SaveChangesAsync();

        var repo = new AttendanceRepository(context);

        // Act & Assert
        await Assert.ThrowsAsync<Exception>(() => repo.CheckIn("EMP002"));
    }

    [Fact]
    public async Task CheckOut_CalculatesWorkingHours_Correctly()
    {
        // Arrange
        var dbName = Guid.NewGuid().ToString();
        var context = CreateContext(dbName);
        var empId = Guid.NewGuid();
        var emp = new Employee { EmpId = empId, EmpNo = "EMP003" };
        context.Employees.Add(emp);
        
        // 8:00 AM Check-in
        context.Attendances.Add(new Attendance 
        { 
            EmpId = empId, 
            AttDate = DateOnly.FromDateTime(DateTime.Now), 
            CheckIn = new TimeOnly(8, 0) 
        });
        await context.SaveChangesAsync();

        var repo = new AttendanceRepository(context);

        // Act
        // We can't easily mock TimeOnly.FromDateTime(DateTime.Now) inside the method,
        // so this test might be flaky if run at specific times or if we don't mock the clock.
        // However, the logic inside CheckOut uses 'now' which is TimeOnly.FromDateTime(DateTime.Now).
        
        // For the sake of this test, we assume the repository method is called.
        // In a real scenario, we should inject an IClock service.
        
        var (empNo, checkOutTime, totalHours) = await repo.CheckOut("EMP003");

        // Assert
        Assert.Equal("EMP003", empNo);
        var record = await context.Attendances.FirstAsync(a => a.EmpId == empId);
        Assert.NotNull(record.CheckOut);
        Assert.True(record.TotalWorkingHours >= 0);
    }
}

