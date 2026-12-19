using System;
using System.Collections.Generic;
using System.Text;

namespace MovieCore.Rules
{
    public static class MovieRules
    {
        public const int MaxReviewsPerMovie = 10;
        public const int MaxReviewsForOldMovie = 5;
        public const int OldMovieAgeInYears = 20;
        public const string DocumentaryGenre = "Documentary";
        public const int MaxActorsInDocumentary = 10;
        public const decimal MaxDocumentaryBudget = 1_000_000m;

        public static bool IsOld(int movieYear)
        {
            return DateTime.UtcNow.Year - movieYear > OldMovieAgeInYears;
        }

        public static int MaxReviewsFor(int movieYear)
        {
            return IsOld(movieYear) ? MaxReviewsForOldMovie : MaxReviewsPerMovie;
        }

        public static bool IsDocumentary(string genreName)
        {
            return string.Equals(genreName, DocumentaryGenre, StringComparison.OrdinalIgnoreCase);
        }
    }
}
