using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using SEP490_G161_Fall2025_HRMS.Models;

public class NotificationBackgroundService : BackgroundService
{
    private readonly IServiceScopeFactory _scopeFactory;
    private readonly ConcurrentQueue<Notifications> _queue = new();

    public void Enqueue(Notifications notification) => _queue.Enqueue(notification);

    public NotificationBackgroundService(IServiceScopeFactory scopeFactory)
    {
        _scopeFactory = scopeFactory;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        var lastStatusCheck = DateTime.MinValue;

        while (!stoppingToken.IsCancellationRequested)
        {
            // Process notification queue as before
            if (_queue.TryDequeue(out var notification))
            {
                using var scope = _scopeFactory.CreateScope();
                var context = scope.ServiceProvider.GetRequiredService<HrmContext>();

                List<Guid> receivers = new();
                if (notification.ReceiverId.HasValue)
                    receivers.Add(notification.ReceiverId.Value);
                else if (notification.DeptId.HasValue)
                    receivers = await context.Employees
                        .Where(e => e.DeptId == notification.DeptId)
                        .Select(e => e.EmpId)
                        .ToListAsync();
                else
                    receivers = await context.Employees
                        .Select(e => e.EmpId)
                        .ToListAsync();

                foreach (var empId in receivers)
                {
                    context.NotificationReceivers.Add(new NotificationReceiver
                    {
                        NotiId = notification.NotiId,
                        ReceiverId = empId,
                        IsRead = false
                    });
                }

                await context.SaveChangesAsync();
            }
            else
            {
                await Task.Delay(500, stoppingToken);
            }

            // Check for expired notifications every 5 minutes
            if ((DateTime.Now - lastStatusCheck).TotalMinutes >= 5)
            {
                using var scope = _scopeFactory.CreateScope();
                var context = scope.ServiceProvider.GetRequiredService<HrmContext>();

                var expired = await context.Notifications
                    .Where(n => n.Status != "Inactive" && n.EndDate < DateTime.Now)
                    .ToListAsync();

                foreach (var noti in expired)
                {
                    noti.Status = "Inactive";
                }

                if (expired.Count > 0)
                    await context.SaveChangesAsync();

                lastStatusCheck = DateTime.Now;
            }
        }
    }
}
