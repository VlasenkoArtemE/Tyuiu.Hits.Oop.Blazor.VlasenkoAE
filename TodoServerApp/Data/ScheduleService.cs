using Microsoft.EntityFrameworkCore;

namespace TodoServerApp.Data
{
    public class ScheduleService(ApplicationDbContext context)
    {
        public async Task<List<ScheduleEvent>> GetEventsAsync()
        {
            var list = await context.ScheduleEvents
                .Include(e => e.TimeSlot)
                .ToListAsync();

            return list
                .OrderBy(e => e.Date)
                .ThenBy(e => e.TimeSlot?.StartTime)
                .ToList();
        }

        public async Task<ScheduleEvent?> GetEventByIdAsync(int id)
        {
            return await context.ScheduleEvents
                .Include(e => e.TimeSlot)
                .FirstOrDefaultAsync(e => e.Id == id);
        }

        public async Task SaveEventAsync(ScheduleEvent item)
        {
            if (item.Id == 0)
            {
                await context.ScheduleEvents.AddAsync(item);
            }
            else
            {
                context.ScheduleEvents.Update(item);
            }
            await context.SaveChangesAsync();
        }

        public async Task DeleteEventAsync(int id)
        {
            var item = await context.ScheduleEvents.FindAsync(id);
            if (item != null)
            {
                context.ScheduleEvents.Remove(item);
                await context.SaveChangesAsync();
            }
        }

        public async Task<List<TimeSlot>> GetTimeSlotsAsync()
        {
            var slots = await context.TimeSlots.ToListAsync();
            return slots.OrderBy(s => s.StartTime).ToList();
        }

        public async Task ImportEventsAsync(IEnumerable<ScheduleEvent> events)
        {
            foreach (var ev in events)
            {
                ev.Id = 0;
                ev.TimeSlot = null;
                if (ev.TimeSlotId == 0) ev.TimeSlotId = 1;
                await context.ScheduleEvents.AddAsync(ev);
            }
            await context.SaveChangesAsync();
        }
    }
}