using HyperLinkPractical.Models;
using HyperLinkPractical.Services;
using Microsoft.AspNetCore.Mvc;

namespace HyperLinkPractical.Controllers
{
    public class ContactController : Controller
    {
        private readonly IContactService _service;

        public ContactController(IContactService service)
        {
            _service = service;
        }

        public async Task<IActionResult> Index()
        {
            var res = new ContactViewModel();
            res.Contacts = await _service.GetAllContactsAsync();
            return View(res);
        }

        [HttpPost]
        public async Task<IActionResult> Load(ContactViewModel model)
        {
            var result = new ContactViewModel();
            Func<Contact, bool> filterCriteria = c => c.JoiningDate > model.JoiningDateCriteria;

            Func<Contact, bool> isMemberCriteria = c => c.IsActive
                && model.MemberTypesForIsMember.Contains(c.MemberType, StringComparer.OrdinalIgnoreCase);

            try
            {
                await _service.LoadDataAndSaveAsync(model.MappingJson, model.MappingJsonType, filterCriteria, isMemberCriteria);
                TempData["Success"] = "Contacts loaded successfully.";
            }
            catch (Exception ex)
            {
                TempData["Error"] = $"Error loading contacts: {ex.Message}";
            }
            var res = new ContactViewModel();
            res.Contacts = await _service.GetAllContactsAsync();
            return RedirectToAction("Index");
        }
    }

}
