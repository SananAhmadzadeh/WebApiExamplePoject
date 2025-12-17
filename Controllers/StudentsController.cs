using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Net;
using WebApiExamplePoject2.DAL.EFCore;
using WebApiExamplePoject2.Entities;
using WebApiExamplePoject2.Entities.DTOs.StudentDTOs;

namespace WebApiExamplePoject2.Controllers
{
    [Route("api/[controller]/[action]")]
    [ApiController]
    public class StudentsController : ControllerBase
    {
        private readonly WebApiExampleProject2DbContext _context;

        public StudentsController(WebApiExampleProject2DbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<IActionResult> GetAllStudents()
        {
            var result = await _context.Students.ToListAsync();
            return StatusCode((int)HttpStatusCode.Accepted, result);
        }

        [HttpGet("Id")]
        public async Task<IActionResult> GetStudentById(int id)
        {
            var student = await _context.Students.FirstOrDefaultAsync(s => s.Id == id);
            if (student == null)
            {
                return NotFound();
            }
            return StatusCode((int)HttpStatusCode.Found, student);
        }

        [HttpPost]
        public async Task<IActionResult> AddStudent(AddStudentDto dtoStudent)
        {
            Student student = new Student
            {
                Name = dtoStudent.Name,
                Surname = dtoStudent.Surname,
                Age = dtoStudent.Age
            };
            await _context.Students.AddAsync(student);
            await _context.SaveChangesAsync();
            return NoContent();
        }

        [HttpPut]
        public async Task<IActionResult> UpdateStudent(int id, UpdateStudentDto dtoStudent)
        {
            var findedStudent = await _context.Students.FirstOrDefaultAsync(s => s.Id == id);
            if (findedStudent == null)
            {
                return NotFound();
            }

            findedStudent.Name = dtoStudent.Name == null ? findedStudent.Name : dtoStudent.Name;
            findedStudent.Surname = dtoStudent.Surname == null ? findedStudent.Surname : dtoStudent.Surname;
            findedStudent.Age = dtoStudent.Age == null ? findedStudent.Age : dtoStudent.Age;
            _context.Update(findedStudent);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        [HttpDelete]
        public async Task<IActionResult> DeleteStudent(int id)
        {
            var deletedStudent = await _context.Students.FirstOrDefaultAsync(s => s.Id == id);
            if (deletedStudent == null)
            {
                return NotFound();
            }
            _context.Students.Remove(deletedStudent);
            await _context.SaveChangesAsync();
            return Ok();
        }
    }
}
