using System;
using System.Collections.Generic;

namespace CommitExplorer.Git {

    // A line in one half of a row, from one lane to another; the color is that of the lane it belongs to.
    internal readonly record struct GraphLine(int From, int To, int Color);

    internal sealed class GraphRow {
        internal int Lane { get; init; }
        internal int Color { get; init; }
        internal int LaneCount { get; init; }
        // from the row's upper edge to its middle, and from its middle to its lower edge
        internal GraphLine[] Upper { get; init; }
        internal GraphLine[] Lower { get; init; }
    }

    // Places the commits in lanes. The commits have to be in an order in which a parent never comes before its children.
    internal static class GraphLayout {

        private struct Lane {
            internal string Next;
            internal int Color;
        }

        internal static void Apply(IReadOnlyList<Commit> commits) {
            List<Lane> lanes = new List<Lane>();
            int colors = 0;
            foreach (Commit commit in commits) {
                List<GraphLine> upper = new List<GraphLine>();
                List<GraphLine> lower = new List<GraphLine>();
                int own = Find(lanes, commit.Hash);
                if (commit.IsWorkingFolder || own < 0)
                    own = Open(lanes, colors++);
                int color = lanes[own].Color;

                int before = lanes.Count;
                bool[] passing = new bool[before];
                for (int i = 0; i < before; ++i) {
                    if (lanes[i].Next == null)
                        continue;
                    if (lanes[i].Next == commit.Hash) {
                        upper.Add(new GraphLine(i, own, lanes[i].Color));
                        lanes[i] = default;
                    } else {
                        upper.Add(new GraphLine(i, i, lanes[i].Color));
                        passing[i] = true;
                    }
                }
                for (int p = 0; p < commit.Parents.Length; ++p) {
                    int lane = Find(lanes, commit.Parents[p]);
                    if (lane < 0) {
                        lane = p == 0 ? own : Open(lanes, colors++);
                        lanes[lane] = new Lane { Next = commit.Parents[p], Color = p == 0 ? color : lanes[lane].Color };
                    }
                    lower.Add(new GraphLine(own, lane, p == 0 && lane != own ? color : lanes[lane].Color));
                }
                for (int i = 0; i < before; ++i) {
                    if (passing[i])
                        lower.Add(new GraphLine(i, i, lanes[i].Color));
                }
                commit.Graph = new GraphRow { Lane = own, Color = color, LaneCount = Math.Max(before, lanes.Count), Upper = upper.ToArray(), Lower = lower.ToArray() };
                while (lanes.Count > 0 && lanes[lanes.Count - 1].Next == null)
                    lanes.RemoveAt(lanes.Count - 1);
            }
        }

        private static int Find(List<Lane> lanes, string hash) {
            return hash == null ? -1 : lanes.FindIndex(l => l.Next == hash);
        }

        private static int Open(List<Lane> lanes, int color) {
            int lane = lanes.FindIndex(l => l.Next == null);
            if (lane < 0) {
                lane = lanes.Count;
                lanes.Add(default);
            }
            lanes[lane] = new Lane { Color = color };
            return lane;
        }
    }
}
