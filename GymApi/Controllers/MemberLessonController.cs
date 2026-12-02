using GymApi.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using GymApi.Models.DTOs;

namespace GymApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class MemberLessonController : ControllerBase
    {
        private readonly GymdbContext _context;
        public MemberLessonController(GymdbContext context)
        {
            _context = context;
        }

        [HttpPost("/memberlesson/assignLesson")]
        public async Task<object> AssignLesson([FromBody] AssignLessonDto assignLessonDto)
        {
            try
            {
                var member = await _context.Members.FirstOrDefaultAsync(m => m.Id == assignLessonDto.MemberId);
                var lesson = await _context.Lessons.FirstOrDefaultAsync(l => l.Id == assignLessonDto.LessonId);

                if (member is null || lesson is null)
                {
                    return StatusCode(404, new { message = "Member or Lesson not found" });
                }

                if (await _context.Members
                    .Where(m => m.Id == assignLessonDto.MemberId)
                    .SelectMany(m => m.Lessons)
                    .AnyAsync(l => l.Id == assignLessonDto.LessonId))
                {
                    return StatusCode(409, new { message = "Lesson is already assigned to this member" });
                }

                member.Lessons.Add(lesson);
                await _context.SaveChangesAsync();

                return StatusCode(201, new { message = "Lesson assigned successfully",
                    result = new
                    {
                        MemberId = member.Id,
                        LessonId = lesson.Id
                    }
                });
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpDelete("/memberlesson/deleteLesson")]
        public async Task<object> DeleteLesson([FromBody] AssignLessonDto assignLessonDto)
        {
            try
            {
                var member = await _context.Members
                    .Include(m => m.Lessons)
                    .FirstOrDefaultAsync(m => m.Id == assignLessonDto.MemberId);
                var lesson = await _context.Lessons.FirstOrDefaultAsync(l => l.Id == assignLessonDto.LessonId);

                if (member is null || lesson is null)
                {
                    return StatusCode(404, new { message = "Member or Lesson not found" });
                }

                if (!member.Lessons.Any(l => l.Id == assignLessonDto.LessonId))
                {
                    return StatusCode(409, new { message = "Lesson is not assigned to this member" });
                }

                member.Lessons.Remove(lesson);
                await _context.SaveChangesAsync();

                return StatusCode(200, new { message = "Lesson assignment deleted successfully" });
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpGet("/memberlesson/allMembersAllLessons")]
        public async Task<object> GetAllMembersAllLessons()
        {
            try
            {
                var members = await _context.Members
                    .Include(m => m.Lessons)
                    .ToListAsync();

                return StatusCode(200, new { message = "Members and lessons retrieved successfully", result = members });
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpGet("/memberlesson/memberAndLessons")]
        public async Task<object> GetMemberAndLessons([FromQuery] Guid id)
        {
            try
            {
                var member = await _context.Members
                    .Include(m => m.Lessons)
                    .FirstOrDefaultAsync(m => m.Id == id);

                if (member is null)
                {
                    return StatusCode(404, new { message = "Member not found" });
                }

                return StatusCode(200, new { message = "Member and lessons retrieved successfully", result = member });
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

    }
}
