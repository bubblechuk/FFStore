namespace FFStore.Records;

public sealed record MovieDto(
    int Index,
    string Title,
    IReadOnlyList<string> Actors,
    int Year,
    string Genre,
    int LikesCount,
    IReadOnlyList<ReviewDto> Reviews,
    int TrailerSeed
);