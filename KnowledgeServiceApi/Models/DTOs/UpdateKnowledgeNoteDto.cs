using System;
namespace KnowledgeServiceApi.Models.DTOs
{
	
      public record UpdateKnowledgeNoteDto(
            string Title,
            string Content,
            List<string>? Tags
        );
    
}

