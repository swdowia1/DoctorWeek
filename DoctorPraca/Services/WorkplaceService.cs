using DoctorPraca.Extensions;
using DoctorPraca.Model;
using DoctorPraca.VMclass;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace DoctorPraca.Services
{
    public class WorkplaceService
    {
        private readonly AppDbContext _context;

        public WorkplaceService(AppDbContext context)
        {
            _context = context;
        }

        #region placowka

        public async Task ExportToXmlAsync(string filePath)
        {
            var workplaces = await _context.Workplaces
                .AsNoTracking()
                .ToListAsync();

            var rateTypes = await _context.RateTypes
                .AsNoTracking()
                .ToListAsync();

            var workEntries = await _context.WorkEntries
                .AsNoTracking()
                .ToListAsync();

            var workSchedules = await _context.WorkSchedules
                .AsNoTracking()
                .ToListAsync();

            var xml = new XDocument(
                new XDeclaration("1.0", "utf-8", null),

                new XElement("DoctorPracaBackup",
                    new XAttribute("Version", "1.1"),
                    new XAttribute("CreatedAt", DateTime.Now.ToString("O")),

                    new XElement("Workplaces",
                        workplaces.Select(x =>
                            new XElement("Workplace",
                                new XElement("Id", x.Id),
                                new XElement("Name", x.Name),
                                new XElement("Address", x.Address),
                                new XElement("Notes", x.Notes)
                            )
                        )
                    ),

                    new XElement("RateTypes",
                        rateTypes.Select(x =>
                            new XElement("RateType",
                                new XElement("Id", x.Id),
                                new XElement("WorkplaceId", x.WorkplaceId),
                                new XElement("Name", x.Name),
                                new XElement("Rate", x.Rate),
                                new XElement("ColorHex", x.ColorHex)
                            )
                        )
                    ),

                    new XElement("WorkEntries",
                        workEntries.Select(x =>
                            new XElement("WorkEntry",
                                new XElement("Id", x.Id),
                                new XElement("WorkplaceId", x.WorkplaceId),
                                new XElement("RateTypeId", x.RateTypeId),
                                new XElement("Date", x.Date.ToString("O")),
                                new XElement("Quantity", x.Quantity),
                                new XElement("RateSnapshot", x.RateSnapshot),
                                new XElement("TotalAmount",
                                    x.TotalAmount.ToString(CultureInfo.InvariantCulture)),
                                new XElement("Notes", x.Notes),
                                new XElement("CreatedAt", x.CreatedAt.ToString("O"))
                            )
                        )
                    ),

                    new XElement("WorkSchedules",
                        workSchedules.Select(x =>
                            new XElement("WorkSchedule",
                                new XElement("Id", x.Id),
                               new XElement("DayOfWeek", x.DayOfWeek),
                                new XElement("RateTypeId", x.RateTypeId),
                                new XElement("Quantity", x.Quantity)
                            )
                        )
                    )
                )
            );

            xml.Save(filePath);
        }
        public async Task<WorkplaceActivity> GetWorkplaceActivityAsync( int workplaceId)
        {
            var today = DateTime.Today;

            int diff = ((int)today.DayOfWeek + 6) % 7;
            var weekStart = today.AddDays(-diff);

            var monthStart = new DateTime(today.Year, today.Month, 1);

            var entries = await _context.WorkEntries
                .AsNoTracking()
                .Where(x =>
                    x.WorkplaceId == workplaceId &&
                    x.Date >= monthStart &&
                    x.Date < today.AddDays(1))
                .ToListAsync();

            return new WorkplaceActivity
            {
                HasWorkToday = entries.Any(x => x.Date.Date == today),
                TodayCount = entries
                    .Where(x => x.Date.Date == today)
                    .Sum(x => x.Quantity),

                WeekCount = entries
                    .Where(x => x.Date.Date >= weekStart)
                    .Sum(x => x.Quantity),

                MonthCount = entries.Sum(x => x.Quantity)
            };
        }
        #endregion

        #region planowanie 
        public async Task<List<WorkSchedule>> GetWorkSchedules(int workplaceId)
        {
            return await _context.WorkSchedules
                .Where(x => x.RateType.WorkplaceId == workplaceId)
                .ToListAsync();
        }
        #endregion
        public async Task<List<WorkEntry>> GetWorkEntriesAsync(
     int workplaceId,
     DateTime dateFrom,
     DateTime dateTo)
        {
            return await _context.WorkEntries
                .AsNoTracking()
                .Include(x => x.RateType)
                .Where(x =>
                    x.WorkplaceId == workplaceId &&
                    x.Date >= dateFrom.Date &&
                    x.Date < dateTo.Date.AddDays(1))
                .OrderBy(x => x.Date)
                .ToListAsync();
        }
        public async Task AddWorkplaceAsync(
    string name,
    string? address,
    string? notes)
        {
            if (string.IsNullOrWhiteSpace(name))
                throw new ArgumentException("Podaj nazwę przychodni.");

            var workplace = new Workplace
            {
                Name = name.Trim(),
                Address = string.IsNullOrWhiteSpace(address)
                    ? null
                    : address.Trim(),
                Notes = string.IsNullOrWhiteSpace(notes)
                    ? null
                    : notes.Trim()
           
            };

            _context.Workplaces.Add(workplace);

            await _context.SaveChangesAsync();
            RateType defaultRateType = new RateType
            {
                WorkplaceId = workplace.Id,
                Name = "Inne",
                Rate = 0
            };
            _context.RateTypes.Add(defaultRateType);
            await _context.SaveChangesAsync();
        }
        public async Task<List<WorkEntry>> GetByDateAsync(
    int workplaceId,
    DateTime date)
        {
            var start = date.Date;
            var end = start.AddDays(1);

            return await _context.WorkEntries
                .Include(x => x.RateType)
                .Where(x =>
                    x.WorkplaceId == workplaceId &&
                    x.Date >= start &&
                    x.Date < end)
                .OrderBy(x => x.CreatedAt)
                .AsNoTracking()
                .ToListAsync();
        }
      

        // Pobierz wszystkie miejsca pracy
        public async Task<List<Workplace>> GetAllAsync()
        {
            return await _context.Workplaces
                .OrderBy(x => x.Id)
                .ToListAsync();
        }

        // Pobierz aktywne miejsca pracy
        public async Task<List<Workplace>> GetActiveAsync()
        {
            return await _context.Workplaces
                .OrderBy(x => x.Name)
                .ToListAsync();
        }

        // Pobierz miejsce pracy po ID
        public async Task<Workplace?> GetByIdAsync(int id)
        {
            return await _context.Workplaces
                .FirstOrDefaultAsync(x => x.Id == id);
        }

        // Dodaj miejsce pracy
        public async Task<Workplace> AddAsync(Workplace workplace)
        {
            if (string.IsNullOrWhiteSpace(workplace.Name))
                throw new ArgumentException("Nazwa miejsca pracy jest wymagana.");

            workplace.Name = workplace.Name.Trim();

            _context.Workplaces.Add(workplace);
            await _context.SaveChangesAsync();

            return workplace;
        }

        // Aktualizuj miejsce pracy
        public async Task<bool> UpdateAsync(Workplace workplace)
        {
            if (string.IsNullOrWhiteSpace(workplace.Name))
                throw new ArgumentException("Nazwa miejsca pracy jest wymagana.");

            var existing = await _context.Workplaces
                .FirstOrDefaultAsync(x => x.Id == workplace.Id);

            if (existing == null)
                return false;

            existing.Name = workplace.Name.Trim();
            existing.Address = workplace.Address;
            existing.Notes = workplace.Notes;
         

            await _context.SaveChangesAsync();

            return true;
        }

       

        public async Task<bool> DeleteAsync(int id)
        {
            var workplace = await _context.Workplaces
                .FirstOrDefaultAsync(x => x.Id == id);

            if (workplace == null)
                return false;

            // Sprawdź, czy przychodnia ma przypisane stawki lub wpisy pracy
            bool hasRateTypes = await _context.RateTypes
                .AnyAsync(x => x.WorkplaceId == id);

            bool hasWorkEntries = await _context.WorkEntries
                .AnyAsync(x => x.WorkplaceId == id);

            if (hasRateTypes || hasWorkEntries)
            {
                throw new InvalidOperationException(
                    "Nie można usunąć przychodni, ponieważ posiada przypisane cenniki lub historię pracy.");
            }

            _context.Workplaces.Remove(workplace);

            await _context.SaveChangesAsync();

            return true;
        }
        public async Task<bool> DeleteAllAsync(int id)
        {
            var workplace = await _context.Workplaces
                .Include(x => x.RateTypes)
                .Include(x => x.WorkEntries)
                .FirstOrDefaultAsync(x => x.Id == id);

            if (workplace == null)
                return false;

            // Usuń wpisy pracy
            _context.WorkEntries.RemoveRange(workplace.WorkEntries);

            // Usuń rodzaje stawek
            _context.RateTypes.RemoveRange(workplace.RateTypes);

            // Usuń przychodnię
            _context.Workplaces.Remove(workplace);

            await _context.SaveChangesAsync();

            return true;
        }

        internal async Task<IEnumerable<RateType>> GetActiveRateTypesAsync(int id)
        {
            var rateTypes = await _context.RateTypes
     .Where(x => x.WorkplaceId == id)
     .OrderBy(x => x.Id)
     .AsNoTracking()
     .ToListAsync();
            return rateTypes;
        }


        public async Task AddWork(
            int workplaceId,
            DateTime date,
            int rateTypeId,
            decimal minutes)
        {
            if (minutes <= 0)
                throw new ArgumentException("Czas pracy musi być większy od zera.");

            // Sprawdź, czy przychodnia istnieje.
            bool workplaceExists = await _context.Workplaces
                .AnyAsync(x => x.Id == workplaceId);

            if (!workplaceExists)
                throw new InvalidOperationException("Nie znaleziono przychodni.");

            // Pobierz typ pracy przypisany do tej przychodni.
            var rateType = await _context.RateTypes
                .FirstOrDefaultAsync(x =>
                    x.Id == rateTypeId &&
                    x.WorkplaceId == workplaceId);

            if (rateType == null)
                throw new InvalidOperationException("Nie znaleziono aktywnego rodzaju pracy.");

            // Utwórz wpis pracy.
            var workEntry = new WorkEntry
            {
                WorkplaceId = workplaceId,
                RateTypeId = rateTypeId,
                Date = date.Date,
                Quantity = minutes,
                RateSnapshot = rateType.Rate,
                Notes = rateType.Name
            };

            _context.WorkEntries.Add(workEntry);

            await _context.SaveChangesAsync();
        }
        public async Task AddWorkOther(
           int workplaceId,
           DateTime date,
           string notes,
           decimal minutes,
           int rate)
        {
            if (minutes <= 0)
                throw new ArgumentException("Czas pracy musi być większy od zera.");

            // Sprawdź, czy przychodnia istnieje.
            bool workplaceExists = await _context.Workplaces
                .AnyAsync(x => x.Id == workplaceId);

            if (!workplaceExists)
                throw new InvalidOperationException("Nie znaleziono przychodni.");

            var raretype = await _context.RateTypes
                .FirstOrDefaultAsync(x =>
                    x.Rate==0 &&
                    x.WorkplaceId == workplaceId);

            // Utwórz wpis pracy.
            var workEntry = new WorkEntry
            {
                WorkplaceId = workplaceId,
                RateTypeId = raretype.Id,
                Date = date.Date,
                Quantity = minutes,
                RateSnapshot = rate,
                Notes =notes
            };

            _context.WorkEntries.Add(workEntry);

            await _context.SaveChangesAsync();
        }
        /// <summary>
        /// usuwanie wpisu pracy
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        internal async Task DeleteWorkAsync(int id)
        {
            var workEntry = await _context.WorkEntries
                .FirstOrDefaultAsync(x => x.Id == id);
            _context.WorkEntries.Remove(workEntry);
            await _context.SaveChangesAsync();
        }

        internal async Task AddRateTypeAsync(RateType rateType)
        {
            await _context.RateTypes.AddAsync(rateType);
            await _context.SaveChangesAsync();
        }

        internal async Task DeleteRateTypeAsync(int id)
        {
            var rateType = await _context.RateTypes
                .Include(x => x.WorkEntries)
                .FirstOrDefaultAsync(x => x.Id == id);

            if (rateType == null)
                return;

            // Usuń wszystkie powiązane wpisy pracy
            _context.WorkEntries.RemoveRange(rateType.WorkEntries);

            // Usuń typ płatności
            _context.RateTypes.Remove(rateType);

            await _context.SaveChangesAsync();
        }

        internal async Task UpdateRateTypeAsync(RateType rateType)
        {
            var rateTypeUpdate = await _context.RateTypes
                .Include(x => x.WorkEntries)
                .FirstOrDefaultAsync(x => x.Id == rateType.Id);

            if (rateTypeUpdate == null)
                return;
            rateTypeUpdate.Rate = rateType.Rate;
            rateTypeUpdate.Name = rateType.Name;
            _context.RateTypes.Update(rateTypeUpdate);
           await _context.SaveChangesAsync();
        }

        internal async Task<IEnumerable<RateType>> GetRateTypesAsync(int id)
        {
           return await _context.RateTypes
                .Where(x => x.WorkplaceId == id &&x.Rate>0)
                .OrderBy(x => x.Id)
                .AsNoTracking()
                .ToListAsync(); 
        }

        internal async Task<bool> ChangeNameWorkPlace(int workPlaceId, string newName)
        {
            var workplace = await _context.Workplaces
               .Include(x => x.RateTypes)
               .Include(x => x.WorkEntries)
               .FirstOrDefaultAsync(x => x.Id == workPlaceId);

            if (workplace == null)
                return false;
            workplace.Name = newName;
            _context.Workplaces.Update(workplace);
            _context.SaveChangesAsync();
                        return true;

        }

        internal async Task UpdateWorkScheduleForMonth(
      List<RateTypeScheduleViewModel> items,
      int year,
      int month)
        {
            int workplaceId = items.FirstOrDefault()?.RateType.WorkplaceId ?? 0;

            if (workplaceId == 0)
                throw new InvalidOperationException("Nie znaleziono przychodni.");

            await using var transaction =
                await _context.Database.BeginTransactionAsync();

            try
            {
                // 1. Usuwamy dotychczasowy harmonogram
                var deleteSchedules = await _context.WorkSchedules
                    .Where(x => x.RateType.WorkplaceId == workplaceId &&
                                x.DayOfWeek >= 1 &&
                                x.DayOfWeek <= 7)
                    .ToListAsync();

                _context.WorkSchedules.RemoveRange(deleteSchedules);

                // 2. Dodajemy nowy harmonogram
                var schedules = MapToWorkSchedules(items);

                _context.WorkSchedules.AddRange(schedules);

                // 3. Usuwamy wpisy WorkEntry z wybranego miesiąca
                var workEntriesToUpdate = await _context.WorkEntries
                    .Where(x => x.WorkplaceId == workplaceId &&
                                x.Date.Year == year &&
                                x.Date.Month == month)
                    .ToListAsync();

                _context.WorkEntries.RemoveRange(workEntriesToUpdate);

                // 4. Generujemy nowe WorkEntry na podstawie harmonogramu
                var newWorkEntries = MapToWorkEntries(
                    items,
                    year,
                    month,
                    workplaceId);

                _context.WorkEntries.AddRange(newWorkEntries);

                // 5. Zapisujemy zmiany
                await _context.SaveChangesAsync();

                await transaction.CommitAsync();
            }
            catch
            {
                await transaction.RollbackAsync();
                throw;
            }
        }
        private List<WorkEntry> MapToWorkEntries(
    List<RateTypeScheduleViewModel> items,
    int year,
    int month,
    int workplaceId)
        {
            var result = new List<WorkEntry>();

            int daysInMonth = DateTime.DaysInMonth(year, month);

            var culture = new System.Globalization.CultureInfo("pl-PL");

            foreach (var item in items)
            {
                for (int day = 1; day <= daysInMonth; day++)
                {
                    var date = new DateTime(year, month, day);

                    // Poniedziałek = 1, niedziela = 7
                    int dayOfWeek = ((int)date.DayOfWeek + 6) % 7 + 1;

                    string value = dayOfWeek switch
                    {
                        1 => item.Monday,
                        2 => item.Tuesday,
                        3 => item.Wednesday,
                        4 => item.Thursday,
                        5 => item.Friday,
                        6 => item.Saturday,
                        7 => item.Sunday,
                        _ => ""
                    };

                    if (!decimal.TryParse(
                        value,
                        System.Globalization.NumberStyles.Number,
                        culture,
                        out decimal quantity))
                    {
                        continue;
                    }

                    if (quantity <= 0)
                        continue;

                    result.Add(new WorkEntry
                    {
                        WorkplaceId = workplaceId,
                        RateTypeId = item.RateType.Id,
                        Date = date,
                        Quantity = quantity,
                        RateSnapshot = item.RateType.Rate
                    });
                }
            }

            return result;
        }
        private List<WorkSchedule> MapToWorkSchedules(
    List<RateTypeScheduleViewModel> items)
        {
            var result = new List<WorkSchedule>();

            foreach (var item in items)
            {
                AddSchedule(result, item, 1, item.Monday);
                AddSchedule(result, item, 2, item.Tuesday);
                AddSchedule(result, item, 3, item.Wednesday);
                AddSchedule(result, item, 4, item.Thursday);
                AddSchedule(result, item, 5, item.Friday);
                AddSchedule(result, item, 6, item.Saturday);
                AddSchedule(result, item, 7, item.Sunday);
            }

            return result;
        }
        private void AddSchedule(
    List<WorkSchedule> result,
    RateTypeScheduleViewModel item,
    int dayOfWeek,
    string value)
        {
            if (string.IsNullOrWhiteSpace(value))
                return;

            if (!decimal.TryParse(value, out decimal quantity))
                return;

            if (quantity <= 0)
                return;

            result.Add(new WorkSchedule
            {
                Id = Guid.NewGuid(),
                RateTypeId = item.RateType.Id,
                DayOfWeek = dayOfWeek,
                Quantity = quantity
            });
        }
    }
}
