using Microsoft.AspNetCore.Mvc;
using MiniCRM.Models;
using MiniCRM.Services;

namespace MiniCRM.Controllers
{
    public class LeadsController : Controller
    {
        private readonly LeadRepository _repo;

        public LeadsController(LeadRepository repo)
        {
            _repo = repo;
        }

        // GET /Leads  — Dashboard with optional search
        public IActionResult Index(string? search)
        {
            ViewBag.Search = search ?? "";
            var leads = _repo.Search(search ?? "");
            return View(leads);
        }

        // GET /Leads/Create  — Show blank form
        public IActionResult Create()
        {
            return View(new Lead());
        }

        // POST /Leads/Create  — Save new lead
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(Lead lead)
        {
            try
            {
                // Extra server-side mobile guard (bug-fix requirement)
                if (!string.IsNullOrEmpty(lead.Mobile) && !lead.Mobile.All(char.IsDigit))
                    ModelState.AddModelError("Mobile", "Mobile Number must contain only digits.");

                if (!ModelState.IsValid)
                    return View(lead);

                // ── Automation logic ──────────────────────────────────────
                lead.Status = lead.Source switch
                {
                    "Website"  => "New",
                    "Referral" => "Qualified",
                    _          => lead.Status   // Ads keeps user choice
                };
                // ─────────────────────────────────────────────────────────

                // Duplicate mobile check
                if (_repo.MobileExists(lead.Mobile))
                {
                    ModelState.AddModelError("Mobile", "A lead with this mobile number already exists.");
                    return View(lead);
                }

                _repo.Add(lead);
                TempData["Success"] = $"Lead \"{lead.Name}\" added successfully!";
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", $"Unexpected error: {ex.Message}");
                return View(lead);
            }
        }

        // POST /Leads/Delete/{id}
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Delete(int id)
        {
            var lead = _repo.GetById(id);
            if (lead != null)
            {
                _repo.Delete(id);
                TempData["Success"] = $"Lead \"{lead.Name}\" deleted.";
            }
            return RedirectToAction(nameof(Index));
        }

        // GET /Leads/ExportCsv
        public IActionResult ExportCsv()
        {
            var csv = _repo.ExportCsv();
            var bytes = System.Text.Encoding.UTF8.GetBytes(csv);
            return File(bytes, "text/csv", $"leads_{DateTime.Now:yyyyMMdd_HHmm}.csv");
        }
    }
}
