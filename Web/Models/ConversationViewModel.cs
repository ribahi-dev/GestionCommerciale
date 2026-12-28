using Web.Entities;

namespace Web.Models
{
    public class ConversationViewModel
    {
        public IReadOnlyList<Chat> Chats { get; set; } = [];
        public IReadOnlyList<Conversation> Messages { get; set; } = [];
        public int? ChatId { get; set; }
    }
}
