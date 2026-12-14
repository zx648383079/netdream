using Microsoft.Extensions.DependencyInjection;
using NetDream.Modules.MessageService.Entities;
using NetDream.Modules.MessageService.Listeners;
using NetDream.Modules.MessageService.Models;
using NetDream.Modules.MessageService.Repositories;
using NetDream.Shared.Events;
using NetDream.Shared.Events.Notifications;
using NetDream.Shared.Interfaces;
using System.Linq;

namespace NetDream.Modules.MessageService
{
    public static class Extension
    {
        public static void ProvideMessageRepositories(this IServiceCollection service)
        {
            service.AddScoped<IMessageProtocol, MessageProtocol>();
            service.AddScoped<MessageRepository>();
            service.AddScoped<StatisticsRepository>();

            service.AddTransient<IRequestHandler<SendTextRequest, bool>, SendTextRequestHandler>();
            service.AddTransient<IRequestHandler<SendCodeRequest, bool>, SendCodeRequestHandler>();
        }

        internal static IQueryable<LogListItem> SelectAs(this IQueryable<LogEntity> query)
        {
            return query.Select(i => new LogListItem()
            {
                Id = i.Id,
                Target = i.Target,
                TemplateName = i.TemplateName,
                Status = i.Status,
                Message = i.Message,
                CreatedAt = i.CreatedAt,
            });
        }

        internal static IQueryable<TemplateListItem> SelectAs(this IQueryable<TemplateEntity> query)
        {
            return query.Select(i => new TemplateListItem()
            {
                Id = i.Id,
                Name = i.Name,
                Type = i.Type,
                TargetNo = i.TargetNo,
                Status = i.Status,
                CreatedAt = i.CreatedAt,
            });
        }
    }
}
