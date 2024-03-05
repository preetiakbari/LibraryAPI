using LibraryManagementAPIDemo.Contexts;
using Microsoft.EntityFrameworkCore;
using Serilog.Context;

namespace LibraryManagementAPIDemo.Middleware
{
    public static class CustomLog
    {
        public static void LogObject(LibraryContext context, ILogger logger)
        {
            var entities = context.ChangeTracker.Entries().Where(x => x.State == EntityState.Added || x.State == EntityState.Modified).ToList();

            foreach (var entity in entities)
            {
                LogLevel logLevel = LogLevel.Information;
                var messageTemplate = "{Entity} Was {State}";

                //using (LogContext.PushProperty("LoggingType", value: LoggingType.AuditRequestLog))
                using (entity.State == EntityState.Modified ? LogContext.PushProperty("BeforeObject", entity.OriginalValues.ToObject(), destructureObjects: true) : null)
                using (LogContext.PushProperty("AfterObject", entity.CurrentValues.ToObject(), destructureObjects: true))
                    logger.Log(logLevel, messageTemplate, entity.Metadata.GetTableName(), entity.State.ToString());
            }

            //var entityType = entry.Entity.GetType().Name;
            //var beforeObject = entry.State == EntityState.Modified ? JsonConvert.SerializeObject(entry.OriginalValues.ToObject()) : null;

            //LogContext.PushProperty("BeforeObject", beforeObject);
        }
    }
}
