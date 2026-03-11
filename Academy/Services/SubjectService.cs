using Microsoft.EntityFrameworkCore;
using Academy.Context;
using Academy.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Academy.Services;

    public class SubjectService
    {
        private readonly AcademyDbContext _context;

        public SubjectService(AcademyDbContext context)
        {
            _context = context;
        }

       
        public async Task<Subject> AddSubject(string name, string? description = null)
        {
            var subject = new Subject
            {
                Name = name,
                Description = description
            };

            _context.Subjects.Add(subject);
            await _context.SaveChangesAsync();
            return subject;
        }


        public async Task<List<Subject>> GetAllSubjects()
        {
            return await _context.Subjects
                .AsNoTracking()
                .OrderBy(s => s.Name)
                .ToListAsync();
        }

       
        public async Task<Subject?> GetSubjectById(int id)
        {
            return await _context.Subjects
                .AsNoTracking()
                .FirstOrDefaultAsync(s => s.Id == id);
        }


        public async Task<Subject?> UpdateSubject(int id, string name, string? description = null)
        {
            var subject = await _context.Subjects.FindAsync(id);
            if (subject == null) return null;

            subject.Name = name;
            subject.Description = description;

            await _context.SaveChangesAsync();
            return subject;
        }

     
        public async Task<bool> DeleteSubject(int id)
        {
            var subject = await _context.Subjects
                .Include(s => s.Grades)
                .FirstOrDefaultAsync(s => s.Id == id);

            if (subject == null) return false;


            if (subject.Grades.Any())
            {
                throw new InvalidOperationException(
                    $"Не можна видалити предмет '{subject.Name}'. " +
                    $"Є {subject.Grades.Count} оцінок.");
            }

            _context.Subjects.Remove(subject);
            await _context.SaveChangesAsync();
            return true;
        }
    }
