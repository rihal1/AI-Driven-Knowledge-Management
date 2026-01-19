namespace KnowledgeNoteServiceApi.Models.Domain
{
    public class KnowledgeNote
    {
        public Guid Id { get; set; }

        public string Title { get; set; }
        public string Content { get; set; }
        public string? Tags { get; set; }

        public string CreatedBy { get; set; }
        public DateTime CreatedAtUtc { get; set; }

        public string? AiSummary { get; set; }
        public string? AiKeyPoints { get; set; }
        public string? AiActions{ get; set; }
        public string? AiRiskLevel { get; set; }
        public DateTime? AiUpdatedAtUtc { get; set; }
    }

}
