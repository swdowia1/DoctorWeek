using DoctorPraca.Model;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DoctorPraca.Services
{
    public class WorkplaceService
    {
        private readonly AppDbContext _context;

        public WorkplaceService(AppDbContext context)
        {
            _context = context;
        }

        // Pobierz wszystkie miejsca pracy
        public async Task<List<Workplace>> GetAllAsync()
        {
            return await _context.Workplaces
                .OrderBy(x => x.Name)
                .ToListAsync();
        }

        // Pobierz aktywne miejsca pracy
        public async Task<List<Workplace>> GetActiveAsync()
        {
            return await _context.Workplaces
                .Where(x => x.IsActive)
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
            existing.IsActive = workplace.IsActive;

            await _context.SaveChangesAsync();

            return true;
        }

        // Dezaktywuj miejsce pracy
        public async Task<bool> DeactivateAsync(int id)
        {
            var workplace = await GetByIdAsync(id);

            if (workplace == null)
                return false;

            workplace.IsActive = false;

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

        // Aktywuj ponownie
        public async Task<bool> ActivateAsync(int id)
        {
            var workplace = await GetByIdAsync(id);

            if (workplace == null)
                return false;

            workplace.IsActive = true;

            await _context.SaveChangesAsync();

            return true;
        }
    }
}
