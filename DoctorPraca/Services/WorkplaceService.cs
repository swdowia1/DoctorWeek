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

            var xml = new XDocument(
                new XDeclaration("1.0", "utf-8", null),

                new XElement("DoctorPracaBackup",
                    new XAttribute("Version", "1.0"),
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
        public async Task<string> GenerateHtmlReportAsync(int workplaceId)
        {
            var workplace = await _context.Workplaces
                .AsNoTracking()
                .FirstOrDefaultAsync(x => x.Id == workplaceId);

            if (workplace == null)
                throw new InvalidOperationException("Nie znaleziono przychodni.");

            var entries = await _context.WorkEntries
                .AsNoTracking()
                .Include(x => x.RateType)
                .Where(x => x.WorkplaceId == workplaceId)
                .OrderBy(x => x.Date)
                .ToListAsync();

            var culture = CultureInfo.GetCultureInfo("pl-PL");
            var sb = new StringBuilder();

            string Encode(string? value)
                => WebUtility.HtmlEncode(value ?? "");

            string Money(decimal value)
                => value.ToString("C2", culture);

            string RateMoney(decimal grosze)
                => Money(grosze / 100m);

           

            sb.AppendLine("""
<!DOCTYPE html>
<html lang="pl">
<head>
<meta charset="UTF-8">
<meta name="viewport" content="width=device-width, initial-scale=1">
<title>Raport przychodni</title>

<style>
    * {
        box-sizing: border-box;
    }

    body {
        font-family: Arial, sans-serif;
        background: #f1f5f9;
        color: #1e293b;
        margin: 0;
        padding: 30px;
    }

    .container {
        max-width: 1100px;
        margin: auto;
    }

    .header {
        background: #17324d;
        color: white;
        padding: 30px;
        border-radius: 12px;
        margin-bottom: 25px;
    }

    .header h1 {
        margin: 0 0 10px;
    }

    .header p {
        margin: 5px 0;
        color: #dbeafe;
    }

    .cards {
        display: grid;
        grid-template-columns: repeat(auto-fit, minmax(200px, 1fr));
        gap: 15px;
        margin-bottom: 25px;
    }

    .card {
        background: white;
        padding: 22px;
        border-radius: 10px;
        box-shadow: 0 2px 8px #0000000c;
    }

    .card .label {
        color: #64748b;
        font-size: 14px;
    }

    .card .value {
        font-size: 25px;
        font-weight: bold;
        margin-top: 8px;
        color: #15803d;
    }

    .section {
        background: white;
        padding: 22px;
        border-radius: 10px;
        margin-bottom: 22px;
    }

    h2 {
        margin-top: 0;
        color: #17324d;
    }

    h3 {
        margin-top: 25px;
        color: #334155;
    }

    table {
        width: 100%;
        border-collapse: collapse;
        margin-top: 15px;
    }

    th, td {
        padding: 12px;
        text-align: left;
        border-bottom: 1px solid #e2e8f0;
    }

    th {
        background: #f1f5f9;
        color: #475569;
    }

    .amount {
        text-align: right;
        font-weight: bold;
        white-space: nowrap;
    }

    .description {
        color: #64748b;
        font-size: 13px;
        white-space: pre-wrap;
        margin-top: 4px;
    }

    .subtotal {
        text-align: right;
        font-size: 18px;
        font-weight: bold;
        margin-top: 15px;
        color: #15803d;
    }

    .empty {
        color: #64748b;
        padding: 20px 0;
    }

    .footer {
        text-align: center;
        color: #94a3b8;
        font-size: 12px;
        margin-top: 30px;
    }

    @media print {
        body {
            background: white;
            padding: 0;
        }

        .header {
            print-color-adjust: exact;
            -webkit-print-color-adjust: exact;
        }

        .card, .section {
            box-shadow: none;
            border: 1px solid #ddd;
            break-inside: avoid;
        }

        button {
            display: none;
        }
    }

    @media (max-width: 650px) {
        body {
            padding: 10px;
        }

        .section {
            padding: 12px;
            overflow-x: auto;
        }

        table {
            min-width: 600px;
        }
    }
</style>
</head>
<body>
<div class="container">
""");

            // Nagłówek
            sb.AppendLine("<div class='header'>");
            sb.AppendLine("<h1>Raport pracy</h1>");
            sb.AppendLine($"<h2 style='color:white'>{Encode(workplace.Name)}</h2>");

            if (!string.IsNullOrWhiteSpace(workplace.Address))
                sb.AppendLine($"<p>{Encode(workplace.Address)}</p>");

            if (!string.IsNullOrWhiteSpace(workplace.Notes))
                sb.AppendLine($"<p>{Encode(workplace.Notes)}</p>");

            sb.AppendLine("<p>Pełna historia wpisów</p>");
            sb.AppendLine("</div>");

            // Podsumowanie
            sb.AppendLine("<div class='cards'>");

         

            sb.AppendLine($"""
        <div class="card">
            <div class="label">Liczba wpisów</div>
            <div class="value">{entries.Count}</div>
        </div>
        """);

            sb.AppendLine($"""
        <div class="card">
            <div class="label">Liczba miesięcy z wpisami</div>
            <div class="value">
                {entries.Select(x => new { x.Date.Year, x.Date.Month }).Distinct().Count()}
            </div>
        </div>
        """);

            sb.AppendLine("</div>");

            // Historia pogrupowana według miesięcy i dni
            if (entries.Count == 0)
            {
                sb.AppendLine("<div class='section empty'>Brak wpisów pracy.</div>");
            }

            var months = entries
                .GroupBy(x => new { x.Date.Year, x.Date.Month })
                .OrderBy(x => x.Key.Year)
                .ThenBy(x => x.Key.Month);

            foreach (var month in months)
            {
                var monthDate = new DateTime(
                    month.Key.Year,
                    month.Key.Month,
                    1);

                sb.AppendLine("<div class='section'>");
                sb.AppendLine($"<h2>{Encode(monthDate.ToString("MMMM yyyy", culture))}</h2>");

                var days = month
                    .GroupBy(x => x.Date.Date)
                    .OrderBy(x => x.Key);

                foreach (var day in days)
                {
                    sb.AppendLine("<h3>");
                    sb.AppendLine(Encode(day.Key.ToPolishDate()));
                    sb.AppendLine("</h3>");

                    sb.AppendLine("""
                <table>
                <thead>
                <tr>
                    <th>Rodzaj pracy</th>
                    <th>Ilość</th>
                    <th>Stawka historyczna</th>
                    <th>Opis</th>
                    <th class="amount">Kwota</th>
                </tr>
                </thead>
                <tbody>
                """);
                    decimal subtotalCents = 0;
                    foreach (var entry in day)
                    {
                        string rateName = entry.RateType?.Name ?? "Brak typu";

                        sb.AppendLine("<tr>");

                        sb.AppendLine($"<td>{Encode(rateName)}</td>");
                        sb.AppendLine($"<td>{entry.Quantity}</td>");
                        sb.AppendLine($"<td>{RateMoney(entry.RateSnapshot)}</td>");

                        sb.AppendLine(
                            $"<td class='description'>{Encode(entry.Notes)}</td>");
                        subtotalCents += entry.RateSnapshot * entry.Quantity;
                        sb.AppendLine($"<td>{RateMoney(entry.RateSnapshot*entry.Quantity)}</td>");

                        sb.AppendLine("</tr>");
                    }

                    sb.AppendLine("</tbody></table>");

                    sb.AppendLine($"<div class='subtotal'>{RateMoney(subtotalCents)}</div>");

                  
                }

              

               

                sb.AppendLine("</div>");
            }

            // Podsumowanie według rodzaju rozliczenia
            sb.AppendLine("<div class='section'>");
            sb.AppendLine("<h2>Podsumowanie według rodzaju pracy</h2>");

            sb.AppendLine("""
        <table>
        <thead>
        <tr>
            <th>Rodzaj pracy</th>
            <th>Liczba wpisów</th>
            <th class="amount">Łączna kwota</th>
        </tr>
        </thead>
        <tbody>
        """);

            var rateGroups = entries
                .GroupBy(x => x.RateType?.Name ?? "Brak typu")
                .OrderBy(x => x.Key);

            foreach (var group in rateGroups)
            {
                sb.AppendLine("<tr>");
                sb.AppendLine($"<td>{Encode(group.Key)}</td>");
                sb.AppendLine($"<td>{group.Count()}</td>");
               
                sb.AppendLine("</tr>");
            }

            sb.AppendLine("</tbody></table>");
           
            sb.AppendLine("</div>");

            // Stopka
            sb.AppendLine($"""
        <div class="footer">
            Raport wygenerowany: {DateTime.Now.ToString("dd.MM.yyyy HH:mm", culture)}
            <br>
            DoctorPraca
        </div>
        """);

            sb.AppendLine("</div></body></html>");

            return sb.ToString();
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
    }
}
