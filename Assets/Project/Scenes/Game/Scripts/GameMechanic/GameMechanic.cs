using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public enum MatchType
{
    Three,
    Four,
    Five,
    Cross
}

public static class GameMechanic
{
    public class MatchResult
    {
        public HashSet<Vector2Int> positions = new HashSet<Vector2Int>();
        public MatchType type;
    }

    public static List<MatchResult> FindMatches(MapBlock[,] grid)
    {
        int rows = grid.GetLength(0);     // vertical (x)
        int cols = grid.GetLength(1);     // horizontal (y)

        var horizontalMatches = new List<HashSet<Vector2Int>>();
        var verticalMatches = new List<HashSet<Vector2Int>>();

        // Horizontal match check (row by row)
        for (int x = 0; x < rows; x++)
        {
            int y = 0;
            while (y < cols)
            {
                var match = new HashSet<Vector2Int>();
                var current = grid[x, y]?.LinkedItemBlock;

                if (current == null)
                {
                    y++;
                    continue;
                }

                var type = current.ItemBlockType;
                match.Add(new Vector2Int(x, y));
                int yNext = y + 1;

                while (yNext < cols &&
                       grid[x, yNext]?.LinkedItemBlock?.ItemBlockType == type)
                {
                    match.Add(new Vector2Int(x, yNext));
                    yNext++;
                }

                if (match.Count >= 3)
                    horizontalMatches.Add(match);

                y = yNext;
            }
        }

        // Vertical match check (column by column)
        for (int y = 0; y < cols; y++)
        {
            int x = 0;
            while (x < rows)
            {
                var match = new HashSet<Vector2Int>();
                var current = grid[x, y]?.LinkedItemBlock;

                if (current == null)
                {
                    x++;
                    continue;
                }

                var type = current.ItemBlockType;
                match.Add(new Vector2Int(x, y));
                int xNext = x + 1;

                while (xNext < rows &&
                       grid[xNext, y]?.LinkedItemBlock?.ItemBlockType == type)
                {
                    match.Add(new Vector2Int(xNext, y));
                    xNext++;
                }

                if (match.Count >= 3)
                    verticalMatches.Add(match);

                x = xNext;
            }
        }

        // Combine matches
        var allMatches = horizontalMatches.Concat(verticalMatches).ToList();
        var mergedResults = MergeOverlappingMatches(allMatches);

        // Set match type
        foreach (var result in mergedResults)
        {
            if (IsCross(result.positions))
                result.type = MatchType.Cross;
            else if (result.positions.Count >= 5)
                result.type = MatchType.Five;
            else if (result.positions.Count == 4)
                result.type = MatchType.Four;
            else
                result.type = MatchType.Three;
        }

        Debug.Log($"[Match Detection] Found {mergedResults.Count} match groups.");
        return mergedResults;
    }

    public static bool HasAnyMatches(MapBlock[,] grid)
    {
        return FindMatches(grid).Count > 0;
    }

    private static List<MatchResult> MergeOverlappingMatches(List<HashSet<Vector2Int>> matches)
    {
        var results = new List<MatchResult>();

        foreach (var match in matches)
        {
            bool merged = false;

            foreach (var result in results)
            {
                if (result.positions.Overlaps(match))
                {
                    result.positions.UnionWith(match);
                    merged = true;
                    break;
                }
            }

            if (!merged)
            {
                results.Add(new MatchResult { positions = new HashSet<Vector2Int>(match) });
            }
        }

        return results;
    }

    private static bool IsCross(HashSet<Vector2Int> positions)
    {
        if (positions.Count != 5) return false;

        foreach (var pos in positions)
        {
            bool up = positions.Contains(pos + Vector2Int.up);
            bool down = positions.Contains(pos + Vector2Int.down);
            bool left = positions.Contains(pos + Vector2Int.left);
            bool right = positions.Contains(pos + Vector2Int.right);

            if (up && down && left && right)
                return true;
        }

        return false;
    }
}
