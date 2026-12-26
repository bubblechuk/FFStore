using System.Buffers.Binary;
using System.IO.Hashing;
using System.Text;
using System.Text.Json;
using Bogus;
using FFStore.Records;

namespace FFStore;

public sealed class MovieGenerator
{
    private readonly IReadOnlyDictionary<string, LocaleDataset> _datasets;

    public MovieGenerator(IReadOnlyDictionary<string, LocaleDataset> datasets)
        => _datasets = datasets;

    public IReadOnlyList<MovieDto> GeneratePage(
        string locale,
        long seed,
        int page,
        int pageSize,
        double likesAvg,
        double reviewsAvg)
    {
        page = Math.Max(1, page);
        pageSize = Math.Clamp(pageSize, 1, 100);
        likesAvg = Math.Clamp(likesAvg, 0.0, 10.0);
        reviewsAvg = Math.Clamp(reviewsAvg, 0.0, 10.0);

        if (!_datasets.TryGetValue(locale, out var dataset))
            dataset = _datasets.Values.First();
        var list = new List<MovieDto>(pageSize);

        for (int i = 0; i < pageSize; i++)
        {
            int index = (page - 1) * pageSize + i + 1;
            
            int contentSeed = MixSeed(seed, index, salt: 101, locale);
            var faker = new Faker(locale) { Random = new Randomizer(contentSeed) };

            string genre = Pick(faker, dataset.Genres);
            int year = faker.Random.Int(1950, 2026);
            int actorCount = faker.Random.Int(2, 5);
            var actors = Enumerable.Range(0, actorCount)
                .Select(_ => faker.Name.FullName())
                .ToArray();
            string title = BuildTitle(faker, dataset);
            
            int likesSeed = MixSeed(seed, index, salt: 202, locale);
            int likesCount = SampleCount(new Random(likesSeed), likesAvg);
            
            int reviewsSeed = MixSeed(seed, index, salt: 303, locale);
            var reviewRng = new Random(reviewsSeed);
            int reviewCount = SampleCount(reviewRng, reviewsAvg);

            var reviewFaker = new Faker(locale) { Random = new Randomizer(reviewsSeed) };
            var reviews = Enumerable.Range(0, reviewCount)
                .Select(_ => new ReviewDto(
                    Author: reviewFaker.Name.FullName(),
                    Source: reviewFaker.Company.CompanyName(),
                    Text: BuildReviewText(reviewFaker, dataset)
                ))
                .ToArray();

            int trailerSeed = MixSeed(seed, index, salt: 404, locale);

            list.Add(new MovieDto(
                Index: index,
                Title: title,
                Actors: actors,
                Year: year,
                Genre: genre,
                LikesCount: likesCount,
                Reviews: reviews,
                TrailerSeed: trailerSeed
            ));
        }

        return list;
    }

    private static string Pick(Faker f, IReadOnlyList<string> items)
        => items.Count == 0 ? string.Empty : items[f.Random.Int(0, items.Count - 1)];

    private static string BuildTitle(Faker f, LocaleDataset d)
    {
        var pattern = Pick(f, d.TitlePatterns);
        return pattern
            .Replace("{adj}", Pick(f, d.TitleAdjectives))
            .Replace("{noun}", Pick(f, d.TitleNouns))
            .Replace("{company}", f.Company.CompanyName())
            .Replace("{catchPhrase}", f.Company.CatchPhrase());
    }

    private static string BuildReviewText(Faker f, LocaleDataset d)
    {
        string phrase = Pick(f, d.ReviewPhrases);
        string tpl = Pick(f, d.ReviewTemplates);

        return tpl
            .Replace("{phrase}", phrase)
            .Replace("{catchPhrase}", f.Company.CatchPhrase())
            .Replace("{author}", f.Name.FullName())
            .Replace("{company}", f.Company.CompanyName());
    }
    
    private static int SampleCount(Random rng, double avg)
    {
        int whole = (int)Math.Floor(avg);
        double frac = avg - whole;
        return whole + (rng.NextDouble() < frac ? 1 : 0);
    }
    
    private static int MixSeed(long seed, int index, int salt, string locale)
    {
        var hasher = new XxHash32();
        hasher.Append(Encoding.UTF8.GetBytes($"{seed}:{index}:{salt}:{locale}"));
        int raw = BinaryPrimitives.ReadInt32LittleEndian(hasher.GetCurrentHash());
        return raw & int.MaxValue;
    }
}