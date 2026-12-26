namespace FFStore.Records;

public sealed record LocaleDataset(
    IReadOnlyList<string> Genres,
    IReadOnlyList<string> TitleAdjectives,
    IReadOnlyList<string> TitleNouns,
    IReadOnlyList<string> TitlePatterns,
    IReadOnlyList<string> ReviewTemplates,
    IReadOnlyList<string> ReviewPhrases
);