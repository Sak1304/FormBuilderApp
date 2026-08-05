using System.Globalization;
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

            if (formPost.ContainsKey("Latitude") &&
                decimal.TryParse(formPost["Latitude"], NumberStyles.Any, CultureInfo.InvariantCulture, out var lat))
            {
                submission.Latitude = lat;
            }

            if (formPost.ContainsKey("Longitude") &&
                decimal.TryParse(formPost["Longitude"], NumberStyles.Any, CultureInfo.InvariantCulture, out var lng))
            {
                submission.Longitude = lng;
            }

            foreach (var field in formDef.Fields)
            {
                var key = $"field_{field.Id}";

                // ─── FILE UPLOAD FIELD ───────────────────────────────────────
                if (field.FieldType == FormFieldType.FileUpload)
                {
                    var file = formPost.Files[key];

                    // Required validation
                    if (field.IsRequired && (file == null || file.Length == 0))
                    {
                        ModelState.AddModelError(key, $"{field.Label} is required.");
                        submission.Values.Add(new FormFieldValue { FormFieldId = field.Id });
                        continue;
                    }

                    if (file != null && file.Length > 0)
                    {
                        // ── Validate file size (max 5 MB) ──────────────────
                        if (file.Length > 5 * 1024 * 1024)
                        {
                            ModelState.AddModelError(key, $"{field.Label}: file must be 5 MB or smaller.");
                            submission.Values.Add(new FormFieldValue { FormFieldId = field.Id });
                            continue;
                        }

                        // ── Validate MIME type ─────────────────────────────
                        var allowed = new[] { "application/pdf", "image/jpeg", "image/png" };
                        if (!allowed.Contains(file.ContentType))
                        {
                            ModelState.AddModelError(key, $"{field.Label}: only PDF, JPG and PNG are allowed.");
                            submission.Values.Add(new FormFieldValue { FormFieldId = field.Id });
                            continue;
                        }

                        // ── Build folder path: wwwroot/uploads/yyyy/MM ─────
                        var now = DateTime.UtcNow;
                        var relativeDir = Path.Combine("uploads", now.Year.ToString(), now.Month.ToString("D2"));
                        var absoluteDir = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", relativeDir);
                        Directory.CreateDirectory(absoluteDir);

                        // ── Generate unique filename to avoid collisions ───
                        var ext = Path.GetExtension(file.FileName);
                        var storedFileName = $"{Guid.NewGuid()}{ext}";
                        var absolutePath = Path.Combine(absoluteDir, storedFileName);
                        var relativePath = Path.Combine(relativeDir, storedFileName).Replace('\\', '/');

                        // ── Write file to disk ─────────────────────────────
                        using (var stream = new FileStream(absolutePath, FileMode.Create))
                        {
                            await file.CopyToAsync(stream);
                        }

                        // ── Create FormFieldValue + UploadedFile together ──
                        submission.Values.Add(new FormFieldValue
                        {
                            FormFieldId = field.Id,
                            Value = file.FileName,   // store original name as text fallback
                            UploadedFile = new UploadedFile
                            {
                                OriginalFileName = file.FileName,
                                StoredFileName   = storedFileName,
                                FilePath         = relativePath,
                                ContentType      = file.ContentType,
                                FileSizeBytes    = file.Length,
                                UploadedAt       = now
                            }
                        });
                    }
                    else
                    {
                        // No file uploaded and not required – store empty value
                        submission.Values.Add(new FormFieldValue { FormFieldId = field.Id });
                    }

                    continue;
                }

                // ─── ALL OTHER FIELDS (text, email, etc.) ────────────────────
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
                        .ThenInclude(v => v.UploadedFile)  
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
