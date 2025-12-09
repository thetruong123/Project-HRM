using System;
using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;
using Moq;
using SEP490_G161_Fall2025_HRMS.Dtos;
using SEP490_G161_Fall2025_HRMS.Interfaces.Repositories;
using SEP490_G161_Fall2025_HRMS.Models;
using SEP490_G161_Fall2025_HRMS.Services;
using Xunit;

namespace SEP490_G161_Fall2025_HRMS.Tests.Services;

public class HolidaysServiceTests
{
    private readonly Mock<IHolidaysRepository> _repo = new();

    private HolidaysService CreateService() => new(_repo.Object);

    [Fact]
    public async Task CreateAsync_WhenDuplicateDate_ThrowsInvalidOperation()
    {
        // Arrange
        var dto = new HolidaysCreateDto { Name = "Test", Date = new DateOnly(2025, 1, 1), Description = "Dup" };
        _repo.Setup(r => r.ExistsByDateAsync(dto.Date)).ReturnsAsync(true);
        var service = CreateService();

        // Act & Assert
        await Assert.ThrowsAsync<InvalidOperationException>(() => service.CreateAsync(dto));
        _repo.Verify(r => r.AddAsync(It.IsAny<Holidays>()), Times.Never);
    }

    [Fact]
    public async Task UpdateAsync_WhenNotFound_ReturnsFalse()
    {
        // Arrange
        var dto = new HolidaysUpdateDto { Name = "X", Date = new DateOnly(2025, 1, 1), Description = "" };
        _repo.Setup(r => r.GetByIdAsync(10)).ReturnsAsync((Holidays?)null);
        var service = CreateService();

        // Act
        var result = await service.UpdateAsync(10, dto);

        // Assert
        Assert.False(result);
        _repo.Verify(r => r.UpdateAsync(It.IsAny<Holidays>()), Times.Never);
    }

    [Fact]
    public async Task UpdateAsync_WhenDuplicateOtherRecord_ThrowsInvalidOperation()
    {
        // Arrange
        var existing = new Holidays { HolidaysId = 5, Date = new DateOnly(2025, 2, 2), Name = "Old" };
        var duplicate = new Holidays { HolidaysId = 6, Date = new DateOnly(2025, 3, 3), Name = "Dup" };
        var dto = new HolidaysUpdateDto { Name = "Updated", Date = duplicate.Date, Description = "desc" };

        _repo.Setup(r => r.GetByIdAsync(existing.HolidaysId)).ReturnsAsync(existing);
        _repo.Setup(r => r.GetByDateAsync(duplicate.Date)).ReturnsAsync(duplicate);

        var service = CreateService();

        // Act & Assert
        await Assert.ThrowsAsync<InvalidOperationException>(() => service.UpdateAsync(existing.HolidaysId, dto));
        _repo.Verify(r => r.UpdateAsync(It.IsAny<Holidays>()), Times.Never);
    }

    [Fact]
    public async Task ImportFromJsonFileAsync_ImportsOnlyNationalAndSkipsExisting()
    {
        // Arrange sample data
        var tempFile = Path.GetTempFileName();
        var existingDate = new DateOnly(2025, 1, 1);
        var newDate = new DateOnly(2025, 9, 2);

        var json = """
        {
          "response": {
            "holidays": [
              { "name": "National Day", "description": "VN", "primary_type": "National holiday", "type": ["National holiday"], "date": { "iso": "2025-09-02" } },
              { "name": "Company Event", "primary_type": "Observance", "type": ["Observance"], "date": { "iso": "2025-03-01" } },
              { "name": "Existing National", "primary_type": "National holiday", "date": { "iso": "2025-01-01" } }
            ]
          }
        }
        """;
        await File.WriteAllTextAsync(tempFile, json);

        _repo.Setup(r => r.ExistsByDateAsync(existingDate)).ReturnsAsync(true);
        _repo.Setup(r => r.ExistsByDateAsync(newDate)).ReturnsAsync(false);
        _repo.Setup(r => r.AddAsync(It.IsAny<Holidays>()))
             .ReturnsAsync((Holidays h) => h);

        var added = new List<Holidays>();
        _repo.Setup(r => r.AddAsync(It.IsAny<Holidays>()))
             .Callback<Holidays>(h => added.Add(h))
             .ReturnsAsync((Holidays h) => h);

        var service = CreateService();

        try
        {
            // Act
            var (imported, skipped) = await service.ImportFromJsonFileAsync(tempFile);

            // Assert
            Assert.Equal(1, imported);  // only the new national holiday
            Assert.Equal(1, skipped);   // existing national holiday
            Assert.Single(added);
            Assert.Equal(newDate, added[0].Date);
            Assert.Equal("National Day", added[0].Name);
        }
        finally
        {
            File.Delete(tempFile);
        }
    }
}

