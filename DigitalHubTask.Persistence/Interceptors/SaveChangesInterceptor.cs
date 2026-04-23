using DigitalHubTask.Application.Abstractions.Infrastructure;
using DigitalHubTask.Domain.Constants;
using DigitalHubTask.SharedKernel;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;

namespace DigitalHubTask.Presistence.Interceptors
{
    public class EntitySaveChangesInterceptor : SaveChangesInterceptor
    {
        private readonly ICurrentUserService _currentUserService;
        private readonly IPublisher _publisher;

        public EntitySaveChangesInterceptor(ICurrentUserService currentUserService, IPublisher publisher)
        {
            _currentUserService = currentUserService;
            _publisher = publisher;
        }

        public override InterceptionResult<int> SavingChanges(DbContextEventData eventData, InterceptionResult<int> result)
        {
            UpdateEntities(eventData.Context);
            return base.SavingChanges(eventData, result);
        }

        public override async ValueTask<InterceptionResult<int>> SavingChangesAsync(
            DbContextEventData eventData,
            InterceptionResult<int> result,
            CancellationToken cancellationToken = default)
        {
            UpdateEntities(eventData.Context);

            var save = await base.SavingChangesAsync(eventData, result, cancellationToken);

            await PublishDomainEventsAsync(eventData.Context);

            return save;
        }

        private void UpdateEntities(DbContext? context)
        {
            if (context == null) return;

            var entries = context.ChangeTracker.Entries()
                .Where(e => e.Entity is IAuditable &&
                           (e.State == EntityState.Added || e.State == EntityState.Modified));

            var userId = _currentUserService.UserId ?? SystemConstants.SystemUserId.ToString();
            var now = DateTime.UtcNow;

            foreach (var entry in entries)
            {
                var entity = (IAuditable)entry.Entity;

                if (entry.State == EntityState.Added)
                {
                    var idProperty = entry.Entity.GetType().GetProperty("Id");
                    if (idProperty?.PropertyType == typeof(Guid))
                    {
                        var currentValue = (Guid)idProperty.GetValue(entry.Entity);
                        if (currentValue == Guid.Empty)
                            idProperty.SetValue(entry.Entity, Guid.NewGuid());
                    }

                    entity.CreatedAt = now;
                    entity.CreatedBy = userId;
                }
                else if (entry.State == EntityState.Modified)
                {
                    entity.ModifiedAt = now;
                    entity.ModifiedBy = userId;
                }
            }
        }
        private async Task PublishDomainEventsAsync(DbContext? context)
        {
            if (context == null) return;

            var domainEvents = context.ChangeTracker
                .Entries()
                .Select(entry => entry.Entity)
                .OfType<IHasDomainEvent>()
                .SelectMany(entity =>
                {
                    var events = entity.DomainEvents.ToList();
                    entity.ClearDomainEvents();
                    return events;
                })
                .ToList();

            foreach (IDomainEvent domainEvent in domainEvents)
            {
                await _publisher.Publish(domainEvent);
            }
        }
    }
}
