using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebApStudentEnrolment.Controllers;
using WebApStudentEnrolment.Data;
using WebApStudentEnrolment.Models;

namespace WebApStudentEnrolment.Repositories
{
    public class EnrolmentRepo : IEnrolments
    {
        public EnrolmentRepo() { }
        private readonly StudentEnrolmentContext _context;
        public EnrolmentRepo(StudentEnrolmentContext context)
        {
            _context = context;
        }

        public int Count { get; private set; }

        public async Task AddEnrolment(Enrolment enrolment)
        {
            // Implementation for adding an enrolment
            try
            {
                await _context.Enrolments.AddAsync(enrolment);
                await _context.SaveChangesAsync();
            }
            catch(Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
            
            return; // Return an appropriate result, e.g., Ok or Created
        }

        public async Task<Enrolment> GetEnrolmentById(int enrolmentId)
        {
            // Implementation for retrieving an enrolment by ID
            //var enrolment = await _context.Enrolments.FindAsync(enrolmentId);

            try
            {
                // var enrolment = await _context.Enrolments.FindAsync(enrolmentId);
                var enrolment = await _context.Enrolments
                     .Include(e => e.Student) // Include related Student entity
                     .Include(e => e.Course)  // Include related Course entity
                     .FirstOrDefaultAsync(e => e.Id == enrolmentId);
                if (enrolment == null)
                {
                    Console.WriteLine("Inside get enrollment by Id - repo - enrolment is null");
                    return null; // Return null if not found
                }
                return enrolment; // Return the enrolment object
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        public async Task<IEnumerable<Enrolment>> GetAllEnrolments()
        {
            // Implementation for retrieving all enrolments
            //var enrolments = await _context.Enrolments.ToListAsync();
            var enrolments = await _context.Enrolments
                .Include(e => e.Student)
                .Include(e => e.Course)
                .ToListAsync();
            return enrolments; // Return the list of enrolments
        }

        public async Task UpdateEnrolment(int enrolmentId, Enrolment enrolment)
        {
            // Implementation for updating an enrolment
            try
            {
                var existingEnrolment = await _context.Enrolments.FindAsync(enrolmentId);
                if (existingEnrolment == null)
                {
                    return;
                }
                // Update properties as needed
                existingEnrolment.StudentId = enrolment.StudentId;
                existingEnrolment.CourseId = enrolment.CourseId;
                existingEnrolment.EnrolmentDate = enrolment.EnrolmentDate;
                _context.Enrolments.Update(existingEnrolment);
                await _context.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                throw new Exception(ex.ToString());
            }
        }

        public async Task DeleteEnrolment(int enrolmentId)
        {
            // Implementation for deleting an enrolment
            try
            {
                var enrolment = await _context.Enrolments.FindAsync(enrolmentId);
                if (enrolment == null)
                {
                    return; // Return if not found
                }
                _context.Enrolments.Remove(enrolment);
                await _context.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }
        }
}
