namespace Paintball.Web.Services;

public sealed record TournamentPlan(int GroupCount, IReadOnlyList<int> TeamsPerGroup, int GroupMatches, int Qualifiers, int KnockoutMatches)
{
    public int TotalMatches => GroupMatches + KnockoutMatches;
    public int MinimumMatchesPerTeam => TeamsPerGroup.Count == 0 ? 0 : TeamsPerGroup.Min() - 1;
}

public static class TournamentPlanner
{
    public static TournamentPlan Create(int teamCount)
    {
        if (teamCount < 2) throw new ArgumentOutOfRangeException(nameof(teamCount));

        var powerOfTwoGroups = Enumerable.Range(0, 10).Select(i => 1 << i)
            .Where(g => g <= teamCount && teamCount / g >= 3 && (teamCount + g - 1) / g <= 5)
            .ToArray();

        int groupCount;
        if (powerOfTwoGroups.Length > 0)
        {
            groupCount = powerOfTwoGroups
                .OrderBy(g => Math.Abs((double)teamCount / g - 4))
                .ThenBy(g => g)
                .First();
        }
        else
        {
            var balancedOptions = Enumerable.Range(1, teamCount)
                .Where(g => teamCount / g >= 3 && (teamCount + g - 1) / g <= 5)
                .ToArray();
            groupCount = balancedOptions.Length > 0
                ? balancedOptions.OrderBy(g => Math.Abs((double)teamCount / g - 4)).ThenBy(g => g).First()
                : Math.Max(1, (teamCount + 4) / 5);
        }

        var sizes = Enumerable.Range(0, groupCount)
            .Select(i => teamCount / groupCount + (i < teamCount % groupCount ? 1 : 0))
            .ToArray();
        var groupMatches = sizes.Sum(size => size * (size - 1) / 2);
        var qualifiers = Math.Min(teamCount, groupCount * 2);
        // Theo quy ước giải: K-1 trận tranh chức vô địch và thêm 1 trận tranh hạng ba.
        var knockoutMatches = qualifiers >= 2 ? qualifiers : 0;

        return new TournamentPlan(groupCount, sizes, groupMatches, qualifiers, knockoutMatches);
    }
}
