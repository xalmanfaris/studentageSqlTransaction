using Microsoft.AspNetCore.Mvc;
using sqldatabase.Models;
using sqldatabase.Repository;
using System.Data;

namespace sqldatabase.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class StudentsController : ControllerBase
    {
        private readonly StudentRepository _repo;

        public StudentsController(StudentRepository repo)
        {
            _repo = repo;
        }
        [HttpGet]
        public IActionResult GetAll()
        {
            return Ok(_repo.GetAll());
        }

        
        [HttpPost]
        public IActionResult Insert(Student s)
        {
            return Ok(_repo.Insert(s));
        }

       
        [HttpPut]
        public IActionResult Update(Student s)
        {
            return Ok(_repo.Update(s));
        }

       
        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            return Ok(_repo.Delete(id));
        }

        [HttpGet("dataset")]
        public IActionResult GetDataSet()
        {
            DataSet ds = _repo.GetDataSet();
            return Ok(ds);
        }

        [HttpPut("update-dataset")]
        public IActionResult UpdateDataSet([FromBody] DataSet ds)
        {
            _repo.UpdateDataSet(ds);
            return Ok("DataSet updated successfully");
        }

        [HttpGet("filter-by-age/{age}")]
        public IActionResult FilterByAge(int age)
        {
            DataSet ds = _repo.GetDataSet();
            DataView dv = _repo.FilterByAge(ds, age);
            return Ok(dv);
        }

        [HttpGet("{id}")]
        public IActionResult GetStudentByID(int id)
        {
            var student = _repo.GetStudentByID(id);
            if (student == null)
            {
                return NotFound();
            }
            return Ok(student);
        }

        [HttpPost("insert-multiple")]
        public IActionResult InsertMultipleStudents([FromBody] List<Student> students)
        {
            try
            {
                _repo.InsertMultipleStudents(students);
                return Ok("Multiple students inserted successfully");
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
    }
}
