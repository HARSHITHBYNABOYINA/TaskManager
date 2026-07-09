using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using TaskManager.Data;
using TaskManager.Services;
using TaskManager.ViewModels;

using TaskItemModel = TaskManager.Models.TaskItem;

namespace TaskManager.Controllers
{
    [Authorize]
    public class TaskController : Controller
    {
        private readonly AppDbContext _context;
        private readonly IEmailService _emailService;

        public TaskController(AppDbContext context, IEmailService emailService)
        {
            _context = context;
            _emailService = emailService;
        }

        private int CurrentUserId => int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        private string CurrentUserEmail => User.FindFirstValue(ClaimTypes.Email)!;
        private string CurrentUserName => User.FindFirstValue(ClaimTypes.Name)!;

        // GET: /Task/Index
        public async Task<IActionResult> Index()
        {
            var tasks = await _context.Tasks
                .Where(t => t.UserId == CurrentUserId)
                .OrderByDescending(t => t.CreatedDate)
                .ToListAsync();

            ViewBag.UserName = CurrentUserName;
            ViewBag.PendingCount = tasks.Count(t => !t.IsCompleted);
            ViewBag.CompletedCount = tasks.Count(t => t.IsCompleted);

            return View(tasks);
        }

        // GET: /Task/Create
        [HttpGet]
        public IActionResult Create() => View(new TaskCreateVM());

        // POST: /Task/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(TaskCreateVM model)
        {
            if (!ModelState.IsValid)
                return View(model);

            var task = new TaskItemModel
            {
                TaskName = model.TaskName,
                CreatedDate = DateTime.Now,
                IsCompleted = false,
                UserId = CurrentUserId
            };

            _context.Tasks.Add(task);
            await _context.SaveChangesAsync();

            // Send email notification to the logged-in user's registered email
            var subject = "New Task Added - Don't Forget to Complete It!";
            var body = $"Hello {CurrentUserName},\n\n" +
                       $"You added this task:\n\n" +
                       $"Task Name : {task.TaskName}\n" +
                       $"Added On  : {task.CreatedDate:dd-MMM-yyyy hh:mm tt}\n" +
                       $"Status    : Pending\n\n" +
                       $"Don't forget to complete it!\n\n" +
                       $"Happy Coding!";

            await _emailService.SendEmailAsync(CurrentUserEmail, subject, body);

            TempData["Success"] = "Task added and a confirmation email was sent to your inbox.";
            return RedirectToAction(nameof(Index));
        }

        // GET: /Task/Edit/5
        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var task = await _context.Tasks.FirstOrDefaultAsync(t => t.Id == id && t.UserId == CurrentUserId);
            if (task == null) return NotFound();

            return View(new TaskEditVM { Id = task.Id, TaskName = task.TaskName });
        }

        // POST: /Task/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, TaskEditVM model)
        {
            if (id != model.Id) return NotFound();
            if (!ModelState.IsValid) return View(model);

            var task = await _context.Tasks.FirstOrDefaultAsync(t => t.Id == id && t.UserId == CurrentUserId);
            if (task == null) return NotFound();

            task.TaskName = model.TaskName;
            await _context.SaveChangesAsync();

            TempData["Success"] = "Task updated successfully.";
            return RedirectToAction(nameof(Index));
        }

        // GET: /Task/Delete/5
        [HttpGet]
        public async Task<IActionResult> Delete(int id)
        {
            var task = await _context.Tasks.FirstOrDefaultAsync(t => t.Id == id && t.UserId == CurrentUserId);
            if (task == null) return NotFound();

            return View(task);
        }

        // POST: /Task/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var task = await _context.Tasks.FirstOrDefaultAsync(t => t.Id == id && t.UserId == CurrentUserId);
            if (task == null) return NotFound();

            _context.Tasks.Remove(task);
            await _context.SaveChangesAsync();

            TempData["Success"] = "Task deleted.";
            return RedirectToAction(nameof(Index));
        }

        // POST: /Task/ToggleComplete/5  (checkbox AJAX or form post)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ToggleComplete(int id, bool isCompleted)
        {
            var task = await _context.Tasks.FirstOrDefaultAsync(t => t.Id == id && t.UserId == CurrentUserId);
            if (task == null) return NotFound();

            task.IsCompleted = isCompleted;
            task.CompletedDate = isCompleted ? DateTime.Now : null;

            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }
    }
}
