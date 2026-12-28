using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Web.Data;
using Web.Entities;
using Web.Models;

namespace Web.Controllers
{
    [Authorize]
    public class ConversationController : Controller
    {
        private readonly MyDbContext _DB;

        public ConversationController(MyDbContext myDb)
        {
            _DB = myDb;
        }

        [HttpGet]
        public async Task<IActionResult> Index(int? chatId)
        {
            var chats = await _DB.Chat.AsNoTracking()
                .OrderByDescending(chat => chat.DateCreation)
                .ToListAsync();

            if (chatId is null && chats.Count > 0)
                chatId = chats[0].Id;

            if (chatId is not null && chats.All(chat => chat.Id != chatId))
                return NotFound();

            List<Conversation> messages = chatId is null
                ? []
                : await _DB.Conversations.AsNoTracking()
                    .Include(message => message.User)
                    .Where(message => message.ChatId == chatId.Value)
                    .OrderBy(message => message.DateCreation)
                    .ThenBy(message => message.Id)
                    .ToListAsync();

            return View(new ConversationViewModel
            {
                Chats = chats,
                ChatId = chatId,
                Messages = messages
            });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreerChat(string? titre)
        {
            titre = titre?.Trim();
            if (string.IsNullOrWhiteSpace(titre) || titre.Length > 300)
            {
                TempData["Erreur"] = "Le titre doit contenir entre 1 et 300 caractères.";
                return RedirectToAction(nameof(Index));
            }

            var chat = new Chat { Titre = titre, DateCreation = DateTime.UtcNow };
            _DB.Chat.Add(chat);
            await _DB.SaveChangesAsync();

            return RedirectToAction(nameof(Index), new { chatId = chat.Id });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Envoyer(int chatId, string? contenu)
        {
            if (!int.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out var userId))
                return Challenge();

            if (!await _DB.Chat.AnyAsync(chat => chat.Id == chatId))
                return NotFound();

            contenu = contenu?.Trim();
            if (string.IsNullOrWhiteSpace(contenu) || contenu.Length > 2000)
            {
                TempData["Erreur"] = "Le message doit contenir entre 1 et 2000 caractères.";
                return RedirectToAction(nameof(Index), new { chatId });
            }

            _DB.Conversations.Add(new Conversation
            {
                ChatId = chatId,
                UserId = userId,
                Contenu = contenu,
                DateCreation = DateTime.UtcNow
            });
            await _DB.SaveChangesAsync();

            return RedirectToAction(nameof(Index), new { chatId });
        }
    }
}
