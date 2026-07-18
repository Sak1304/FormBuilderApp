# Dynamic Form Builder (ASP.NET Core MVC + EF Core InMemory)

A minimal "Microsoft Forms"-style app: create a form, add any number of fields and
choose each field's type, share it, collect responses, view results.

**No JavaScript anywhere.** Everything - including adding/removing fields while
building a form - is done with plain HTML `<form>` posts handled by C# on the
server.

## How to run

1. Install the [.NET 8 SDK](https://dotnet.microsoft.com/download).
2. From this folder:
   ```
   dotnet restore
   dotnet run
   ```
3. Open the URL shown in the console (e.g. `https://localhost:5001`).

Data is stored with EF Core's **InMemory** provider - nothing to install for a
database, but all data disappears when the app stops.

## Project layout

```
Models/            EF Core entities (FormDefinition, FormField, FormSubmission, FormFieldValue)
Data/              FormBuilderContext (DbContext) - registered with UseInMemoryDatabase()
ViewModels/        Simple binding models used only by the "Create" page
Controllers/       FormsController - all the logic
Views/Forms/       Index, Create, Fill, Results, ThankYou pages
Program.cs         App startup + DI registration
```

## How "configure fields from the frontend" works without any JS

This is the core requirement, so here's the exact flow:

1. `FormBuilderViewModel` has a `List<FormFieldViewModel> Fields`. The `Create`
   GET action starts it off with one empty row.
2. `Create.cshtml` loops over `Model.Fields` with a plain `@for` loop and renders
   one card per field using `asp-for="Fields[i].Label"`,
   `asp-for="Fields[i].FieldType"` (a `<select>` populated from the
   `FormFieldType` enum), `asp-for="Fields[i].OptionsCsv"`, and
   `asp-for="Fields[i].IsRequired"`. This is standard ASP.NET Core list-model
   binding - no JS needed to keep the indices in sync.
3. Three ordinary submit buttons drive everything, all posting to the same
   `Create` action, distinguished only by a `name="command"` value:
   - **"+ Add Field"** -> `command=add`
   - **"✕"** on a row -> `command=remove:{index}`
   - **"Save Form"** -> `command=save`
4. In the controller, `FormsController.Create(FormBuilderViewModel model, string command)`:
   - if `command == "add"`, it appends one empty `FormFieldViewModel` to
     `model.Fields` and returns the same view - the browser does a full page
     reload (a "postback"), but because the already-typed values are bound back
     from the POST into `model`, nothing the user typed is lost.
   - if `command` starts with `"remove:"`, it removes that field from the list
     and redisplays the page the same way.
   - if `command == "save"`, it validates the title and fields, maps each
     `FormFieldViewModel` into a `FormField` entity attached to a new
     `FormDefinition`, and saves it via EF Core.

So the whole "configure fields from the frontend" experience is just a normal
web page doing normal form submissions - the field type dropdown, the required
checkbox, and the options box are all just regular HTML inputs bound by MVC's
model binder. There is no client-side code involved at any point.

## How the rest works

- **Fill a form** (`/Forms/Fill/{id}`): loads the `FormDefinition` with its
  `FormField`s and renders the right HTML input for each field's `FieldType`
  using a `switch` in the Razor view. On submit, the controller loops over the
  form's fields, reads `field_{fieldId}` from the posted form collection, and
  stores each answer as a `FormFieldValue` row linked to a new `FormSubmission`.
  This is effectively a simple EAV (entity-attribute-value) pattern, which is
  what lets the schema stay fixed in code while the actual questions are fully
  dynamic.
- **Results** (`/Forms/Results/{id}`): builds an HTML table with one column per
  field and one row per submission.
- **Delete**: removes a form (and its fields/submissions/values).

## Extending it

- Swap `UseInMemoryDatabase("FormBuilderDb")` in `Program.cs` for
  `UseSqlServer(...)` / `UseSqlite(...)` (plus a connection string and
  `dotnet ef migrations add Init` / `dotnet ef database update`) to persist data
  for real - none of the controllers or views need to change.
- Add more field types by adding a value to `FormFieldType` and a `case` in the
  `Fill.cshtml` switch - the `<select>` in `Create.cshtml` updates itself
  automatically since it's generated from the enum.
