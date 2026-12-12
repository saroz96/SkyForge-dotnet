using Microsoft.EntityFrameworkCore;
using SkyForge.Data;
using SkyForge.DTOs.Hms.AppointmentDto;
using SkyForge.Models.Hms.AppointmentModel;
using SkyForge.Models.Hms.DoctorModel;
using SkyForge.Models.Hms.SharedEnums;
using SkyForge.Services.Hms;

namespace SkyForge.Services.Hms
{
    public class AvailabilityService : IAvailabilityService
    {
        private readonly ApplicationDbContext _db;
        public AvailabilityService(ApplicationDbContext db) => _db = db;

        public async Task<List<AvailableSlotDto>> GetAvailableSlotsAsync(
            Guid companyId, int doctorId, DateTime date, CancellationToken ct = default)
        {
            var day = date.Date;

            // 1. Doctor on approved leave that day?
            var onLeave = await _db.DoctorLeaves.AnyAsync(l =>
                l.CompanyId == companyId &&
                l.DoctorId == doctorId &&
                l.Status == LeaveStatus.Approved &&
                l.StartDate.Date <= day &&
                l.EndDate.Date >= day, ct);

            if (onLeave) return new List<AvailableSlotDto>();

            // 2. Schedules that apply on this weekday
            var schedules = await _db.DoctorSchedules
                .Where(s => s.DoctorId == doctorId
                         && s.CompanyId == companyId
                         && s.DayOfWeek == day.DayOfWeek
                         && s.Status == ScheduleStatus.Active
                         && (s.ValidFrom == null || s.ValidFrom <= day)
                         && (s.ValidTo == null || s.ValidTo >= day))
                .ToListAsync(ct);

            if (schedules.Count == 0) return new List<AvailableSlotDto>();

            // 3. Generate slot grid
            var allSlots = new List<AvailableSlotDto>();
            foreach (var sch in schedules)
            {
                var cursor = sch.StartTime;
                while (cursor + TimeSpan.FromMinutes(sch.SlotDurationMinutes) <= sch.EndTime)
                {
                    var slotEnd = cursor + TimeSpan.FromMinutes(sch.SlotDurationMinutes);
                    allSlots.Add(new AvailableSlotDto
                    {
                        Start = cursor,
                        End = slotEnd,
                        RoomNumber = sch.RoomNumber
                    });
                    cursor = slotEnd;
                }
            }

            // 4. Remove already-booked slots
            var bookedStarts = await _db.Appointments
                .Where(a => a.CompanyId == companyId
                         && a.DoctorId == doctorId
                         && a.AppointmentDate.Date == day
                         && a.Status != AppointmentStatus.Cancelled
                         && a.Status != AppointmentStatus.NoShow
                         && a.Status != AppointmentStatus.Rescheduled)
                .Select(a => a.SlotStart)
                .ToListAsync(ct);

            return allSlots
                .Where(s => !bookedStarts.Contains(s.Start))
                .OrderBy(s => s.Start)
                .ToList();
        }

        public async Task<SlotCheckResult> CheckSlotAsync(
            Guid companyId, int doctorId, DateTime date, TimeSpan slotStart, CancellationToken ct = default)
        {
            var day = date.Date;

            // 1. Leave?
            var onLeave = await _db.DoctorLeaves.AnyAsync(l =>
                l.CompanyId == companyId &&
                l.DoctorId == doctorId &&
                l.Status == LeaveStatus.Approved &&
                l.StartDate.Date <= day &&
                l.EndDate.Date >= day, ct);

            if (onLeave)
                return new SlotCheckResult { IsFree = false, Reason = "Doctor is on approved leave." };

            // 2. Booked?
            var booked = await _db.Appointments.AnyAsync(a =>
                a.CompanyId == companyId &&
                a.DoctorId == doctorId &&
                a.AppointmentDate.Date == day &&
                a.SlotStart == slotStart &&
                a.Status != AppointmentStatus.Cancelled &&
                a.Status != AppointmentStatus.NoShow &&
                a.Status != AppointmentStatus.Rescheduled, ct);

            if (booked)
                return new SlotCheckResult { IsFree = false, Reason = "Slot already booked." };

            // 3. Inside a schedule?
            var dayOfWeek = day.DayOfWeek;
            var insideSchedule = await _db.DoctorSchedules.AnyAsync(s =>
                s.DoctorId == doctorId &&
                s.CompanyId == companyId &&
                s.DayOfWeek == dayOfWeek &&
                s.Status == ScheduleStatus.Active &&
                s.StartTime <= slotStart &&
                s.EndTime > slotStart &&
                (s.ValidFrom == null || s.ValidFrom <= day) &&
                (s.ValidTo == null || s.ValidTo >= day), ct);

            if (!insideSchedule)
                return new SlotCheckResult { IsFree = false, Reason = "Slot is outside the doctor's schedule." };

            return new SlotCheckResult { IsFree = true };
        }
    }
}