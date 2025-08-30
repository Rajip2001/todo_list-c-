using Microsoft.AspNetCore.Mvc;
using Todo.Data;
using Todo.Models;

namespace Todo.Controllers
{
    public class ToDoController : Controller
    {
        private readonly ToDoContext _context;

        public ToDoController(ToDoContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            var items = _context.ToDoItems.ToList();
            return View(items);
        }

        [HttpPost]
        public IActionResult Add(string task)
        {
            if (!string.IsNullOrEmpty(task))
            {
                _context.ToDoItems.Add(new ToDoItem { Task = task, IsCompleted = false });
                _context.SaveChanges();
            }
            return RedirectToAction("Index");
        }

        public IActionResult Complete(int id)
        {
            var item = _context.ToDoItems.Find(id);
            if (item != null)
            {
                item.IsCompleted = true;
                _context.SaveChanges();
            }
            return RedirectToAction("Index");
        }

        public IActionResult Delete(int id)
        {
            var item = _context.ToDoItems.Find(id);
            if (item != null)
            {
                _context.ToDoItems.Remove(item);
                _context.SaveChanges();
            }
            return RedirectToAction("Index");
        }
    }
}
