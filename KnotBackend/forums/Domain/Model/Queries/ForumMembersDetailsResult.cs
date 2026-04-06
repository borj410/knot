namespace KnotBackend.forums.Domain.Model.Queries;

public record ForumMemberSummaryResult(
    int UserId,
    string Username,
    string Icon
);

public record ForumMembersDetailsResult(
    int ForumId,
    ForumMemberSummaryResult Owner,
    IEnumerable<ForumMemberSummaryResult> Members
);