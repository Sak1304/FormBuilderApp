using FormBuilderApp.Data;
using FormBuilderApp.Models;
using FormBuilderApp.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FormBuilderApp.Controllers
{
    public class FormsController : Controller
    {
        private readonly FormBuilderContext _context;

        public FormsController(FormBuilderContext context)
        {
            _context = context;
        }

        // GET: /Forms  -> list of all created forms
        public async Task<IActionResult> Index()
        {
            var forms = await _context.FormDefinitions
                .Include(f => f.Fields)
                .Include(f => f.Submissions)
                .OrderByDescending(f => f.CreatedAt)
                .ToListAsync();

            return View(forms);
        }

        // GET: /Forms/Create -> blank form builder page, starts with one empty field row
        public IActionResult Create()
        {
            var model = new FormBuilderViewModel();
            model.Fields.Add(new FormFieldViewModel());
            return View(model);
        }

        // POST: /Forms/Create -> handles three cases via the "command" button value:
        //   "add"          -> appends one empty field row and redisplays the page
        //   "remove:{i}"   -> removes field row i and redisplays the page
        //   "save"         -> validates and persists the form
        // All of this is plain server-side postback - no JavaScript involved.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(FormBuilderViewModel model, string command)
        {
            model.Fields ??= new List<FormFieldViewModel>();

            if (command == "add")
            {
                ModelState.Clear();
                model.Fields.Add(new FormFieldViewModel());
                return View(model);
            }

            if (!string.IsNullOrEmpty(command) && command.StartsWith("remove:"))
            {
                ModelState.Clear();
                if (int.TryParse(command.Substring("remove:".Length), out var idx)
                    && idx >= 0 && idx < model.Fields.Count)
                {
                    model.Fields.RemoveAt(idx);
                }
                if (model.Fields.Count == 0)
                {
                    model.Fields.Add(new FormFieldViewModel());
                }
                return View(model);
            }

            // command == "save"
            if (string.IsNullOrWhiteSpace(model.Title))
            {
                ModelState.AddModelError(nameof(model.Title), "Title is required.");
            }

            var validFields = model.Fields.Where(f => !string.IsNullOrWhiteSpace(f.Label)).ToList();
            if (validFields.Count == 0)
            {
                ModelState.AddModelError(string.Empty, "Add at least one field with a label before saving.");
            }

            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var form = new FormDefinition
            {
                Title = model.Title,
                Description = model.Description
            };

            int order = 0;
            foreach (var f in validFields)
            {
                form.Fields.Add(new FormField
                {
                    Label = f.Label,
                    FieldType = f.FieldType,
                    IsRequired = f.IsRequired,
                    OptionsCsv = f.OptionsCsv,
                    Order = order++
                });
            }

            _context.FormDefinitions.Add(form);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }

        // GET: /Forms/Fill/5 -> renders the actual fillable form for end users
        public async Task<IActionResult> Fill(int id)
        {
            var form = await _context.FormDefinitions
                .Include(f => f.Fields)
                .FirstOrDefaultAsync(f => f.Id == id);

            if (form == null) return NotFound();

            form.Fields = form.Fields.OrderBy(x => x.Order).ToList();
            return View(form);
        }

        // POST: /Forms/Fill/5 -> saves one submission (answers) against the form
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Fill(int id, IFormCollection formPost)
        {
            var formDef = await _context.FormDefinitions
                .Include(f => f.Fields)
                .FirstOrDefaultAsync(f => f.Id == id);

            if (formDef == null) return NotFound();

            var submission = new FormSubmission { FormDefinitionId = formDef.Id };

            foreach (var field in formDef.Fields)
            {
                var key = $"field_{field.Id}";
                string? value = formPost.ContainsKey(key) ? formPost[key].ToString() : null;

                if (field.IsRequired && string.IsNullOrWhiteSpace(value))
                {
                    ModelState.AddModelError(key, $"{field.Label} is required.");
                }

                submission.Values.Add(new FormFieldValue
                {
                    FormFieldId = field.Id,
                    Value = value
                });
            }

            if (!ModelState.IsValid)
            {
                formDef.Fields = formDef.Fields.OrderBy(x => x.Order).ToList();
                return View(formDef);
            }

            _context.FormSubmissions.Add(submission);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(ThankYou), new { id });
        }

        // GET: /Forms/ThankYou/5
        public IActionResult ThankYou(int id)
        {
            ViewBag.FormId = id;
            return View();
        }

        // GET: /Forms/Results/5 -> table of all submitted responses
        public async Task<IActionResult> Results(int id)
        {
            var form = await _context.FormDefinitions
                .Include(f => f.Fields)
                .Include(f => f.Submissions)
                    .ThenInclude(s => s.Values)
                .FirstOrDefaultAsync(f => f.Id == id);

            if (form == null) return NotFound();

            form.Fields = form.Fields.OrderBy(x => x.Order).ToList();
            return View(form);
        }

        // POST: /Forms/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var form = await _context.FormDefinitions.FindAsync(id);
            if (form != null)
            {
                _context.FormDefinitions.Remove(form);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Index));
        }
    }
}
