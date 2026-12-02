using GymApi.Models;
using GymApi.Models.DTOs;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GymApi.Controllers
{
    [Route("api/lessons")]
    [ApiController]
    public class LessonsController : ControllerBase
    {
        private readonly GymdbContext _context;

        public LessonsController(GymdbContext context)
        {
            _context = context;
        }

        [HttpPost("/lessons/newLesson")]

        public async Task<object> NewLesson([FromBody] NewLessonDto newLessonDto)
        {
            try
            {
                var lesson = new Lesson
                {
                    Id = Guid.NewGuid(),
                    Name = newLessonDto.Name,
                    Trainer = newLessonDto.Trainer,
                    DurationMinutes = newLessonDto.DurationMinutes,
                    Level = newLessonDto.Level,
                    RegTime = DateTime.Now
                };
                if (lesson is not null)
                {
                    await _context.Lessons.AddAsync(lesson);
                    await _context.SaveChangesAsync();
                    return StatusCode(201, new { message = "Lesson created successfully", result = lesson });
                }
                return StatusCode(400, new { message = "Lesson creation failed" });
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpGet("/lessons/allLesson")]

        public async Task<object> GetAllLessons()
        {
            try
            {
                var lessons = await _context.Lessons.ToListAsync();
                if (lessons is not null)
                {
                    return StatusCode(200, new { message = "Lessons retrieved successfully", result = lessons });
                }
                return StatusCode(404, new { message = "No lessons found" });
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpGet("/lessons/byId")]
        public async Task<object> GetLessonById([FromQuery] Guid id)
        {
            try
            {
                var lesson = await _context.Lessons.FirstOrDefaultAsync(l => l.Id == id);
                if (lesson is not null)
                {
                    return StatusCode(200, new { message = "Lesson retrieved successfully", result = lesson });
                }
                return StatusCode(404, new { message = "Lesson not found" });
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPut("/lessons/update/{id}")]

        public async Task<object> UpdateLesson([FromRoute] Guid id, [FromBody] UpdateLessonsDto updateLessonDto)
        {
            try
            {
                var lesson = await _context.Lessons.FirstOrDefaultAsync(l => l.Id == id);
                if (lesson is not null)
                {
                    lesson.Name = updateLessonDto.Name;
                    lesson.Trainer = updateLessonDto.Trainer;
                    lesson.DurationMinutes = updateLessonDto.DurationMinutes;
                    lesson.Level = updateLessonDto.Level;
                    _context.Lessons.Update(lesson);
                    await _context.SaveChangesAsync();
                    return StatusCode(200, new { message = "Lesson updated successfully", result = lesson });
                }
                return StatusCode(404, new { message = "Lesson not found" });
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpDelete("/lessons/deleteLesson/{id}")]

        public async Task<object> DeleteLesson([FromRoute] Guid id)
        {
            try
            {
                var lesson = await _context.Lessons.FirstOrDefaultAsync(l => l.Id == id);
                if (lesson is not null)
                {
                    _context.Lessons.Remove(lesson);
                    await _context.SaveChangesAsync();
                    return StatusCode(200, new { message = "Lesson deleted successfully" });
                }
                return StatusCode(404, new { message = "Lesson not found" });
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }



    }
}
