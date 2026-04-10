using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using StudentAPI.Data;
using StudentAPI.Models;

namespace StudentAPI.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    public class StudentController : ControllerBase
    {
        private readonly AppDbContext _context;
        public StudentController(AppDbContext context) { _context = context; }

        [HttpGet]
        public IActionResult GetAll() => Ok(_context.Students.ToList());

        [HttpPost]
        public IActionResult Add(Student student)
        {
            _context.Students.Add(student);
            _context.SaveChanges();
            return Ok(student);
        }

        [HttpPut("{id}")]
        public IActionResult Update(int id, Student student)
        {
            var s = _context.Students.Find(id);
            if (s == null) return NotFound();
            s.Name = student.Name;
            s.Email = student.Email;
            s.Course = student.Course;
            _context.SaveChanges();
            return Ok(s);
        }

        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            var s = _context.Students.Find(id);
            if (s == null) return NotFound();
            _context.Students.Remove(s);
            _context.SaveChanges();
            return Ok();
        }
    }
}
