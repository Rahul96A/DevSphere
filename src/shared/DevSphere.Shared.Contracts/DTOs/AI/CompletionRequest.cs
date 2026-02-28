using DevSphere.Shared.Contracts.Enums;

namespace DevSphere.Shared.Contracts.DTOs.AI;

public record CompletionRequest(
    Guid WorkspaceId,
    string FilePath,
    string CodeBefore,
    string CodeAfter,
    AiProvider Provider = AiProvider.Claude);
