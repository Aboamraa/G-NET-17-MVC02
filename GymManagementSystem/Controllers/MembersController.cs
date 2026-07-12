using GymManagementSystem.BLL.Services.GymManagementAttachments;
using GymManagementSystem.BLL.Services.Interfaces;
using GymManagementSystem.BLL.ViewModels.MemberViewModels;
using GymManagementSystem.DAL.Models;
using GymManagementSystem.DAL.Repositories.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Infrastructure;
using System.Threading.Tasks;

namespace GymManagementSystem.PL.Controllers
{
    public class MembersController : Controller
    {
        private readonly IMemberService _memberService;
        private readonly IFileAttachmentService _attachment;

        public MembersController(IMemberService memberService, IFileAttachmentService attachment)
        {
            _memberService = memberService;
            _attachment = attachment;
        }

        public async Task<IActionResult> Index(CancellationToken ct)
        {
            var members = await _memberService.GetAllMembersAsync(ct);
            return View(members.entity);
        }
        [HttpGet]
        public async Task<IActionResult> Picture(int id, CancellationToken ct)
        {
            var member = await _memberService.GetMemberDetailsAsync(id, ct);
            if (!member.isSuccess) return NotFound();
            if (string.IsNullOrWhiteSpace(member.entity!.Photo)) return NotFound();
            var userPhoto = _attachment.GetFile("Members", member.entity.Photo);
            if (userPhoto == null) return NotFound();
            return File(userPhoto.Value.fileStream, userPhoto.Value.fileContentType);
        }
        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Create(CreateMemberViewModel createMemberViewModel, CancellationToken ct)
        {
            if (ModelState.IsValid)
            {
                var result = await _memberService.CreateMemberAsync(createMemberViewModel, ct);
                if (result.isSuccess)
                {
                    TempData["SuccessMessage"] = result.message ?? "Member created successfully.";
                }
                else
                {
                    TempData["ErrorMessage"] = result.message ?? "Failed to create member.";
                }
                return Redirect("Index");
            }
            return View();
        }


        public async Task<IActionResult> MemberDetails(int id, CancellationToken ct)
        {
            var member = await _memberService.GetMemberDetailsAsync(id, ct);
            if (!member.isSuccess)
            {
                TempData["ErrorMessage"] = member.message ?? "Error getting member details";
            }
            return View(member.entity);
        }
        public async Task<IActionResult> HealthRecordDetails(int id, CancellationToken ct)
        {
            ViewBag.Title = "Health Record Details";
            var healthRecord = await _memberService.GetMemberHealthRecordAsync(id, ct);
            if (!healthRecord.isSuccess)
                TempData["ErrorMessage"] = "Failed to retrieve health record.";
            return View(healthRecord);
        }

        [HttpGet]
        public async Task<IActionResult> EditMember(int id, CancellationToken ct)
        {
            var memberToUpdate = await _memberService.GetMemberToUpdateAsync(id, ct);
            if (!memberToUpdate.isSuccess)
            {
                TempData["ErrorMessage"] = memberToUpdate.message ?? "Member not found.";
                return RedirectToAction("Index");
            }
            return View(memberToUpdate.entity);
        }
        [HttpPost]
        public async Task<IActionResult> EditMember(int id, MemberToUpdateViewModel memberToUpdateViewModel, CancellationToken ct)
        {
            if (ModelState.IsValid)
            {
                var result = await _memberService.UpdateMemberAsync(id, memberToUpdateViewModel, ct);
                if (result.isSuccess)
                    TempData["SuccessMessage"] = result.message ?? "Member updated successfully.";

                else
                    TempData["ErrorMessage"] = result.message ?? "Failed to update member.";
            }
            return Redirect("Index");
        }
        [HttpPost]
        public async Task<IActionResult> DeleteConfirmed(int id, CancellationToken ct)
        {
            var result = await _memberService.DeleteMemberAsync(id, ct);
            if (result.isSuccess)
                TempData["SuccessMessage"] = result.message ?? "Member deleted successfully.";
            else
                TempData["ErrorMessage"] = result.message ?? "Failed to delete member.";
            return RedirectToAction("Index");
        }
        [HttpGet]
        public async Task<IActionResult> Delete(int id, CancellationToken ct)
        {
            var member = await _memberService.GetMemberDetailsAsync(id, ct);
            if (!member.isSuccess)
            {
                TempData["ErrorMessage"] = member.message ?? "Member not found.";
                return RedirectToAction("Index");
            }
            return View(member.entity);
        }
    }
}
