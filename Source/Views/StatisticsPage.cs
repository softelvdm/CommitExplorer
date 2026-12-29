using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using CommitExplorer.Controls;
using CommitExplorer.Git;
using Softelvdm.SftChartNET;

namespace CommitExplorer.Views {

    // Charts about the commits. Days are those of the authors, wherever they are.
    internal partial class StatisticsPage : ScaledView {

        private const int MostAuthors = 8;
        private const int Weeks = 53;

        private RepositoryState state;

        public StatisticsPage() {
            InitializeComponent();
        }

        internal SftChart OverTime => overTime;
        internal SftChart Authors => authors;
        internal SftChart Weekdays => weekdays;
        internal SftChart Activity => activity;
        internal string Summary => summary.Visible ? summary.Text : "";

        protected override void OnThemeChanged() {
            if (state != null)
                Fill();
        }

        internal void Show(RepositoryState shown) {
            if (state == shown)
                return;
            state = shown;
            Fill();
        }

        private void Fill() {
            List<Commit> commits = state.Commits;
            overTime.Visible = authors.Visible = weekdays.Visible = activity.Visible = commits.Count > 0;
            int people = commits.Select(c => c.Author).Distinct().Count();
            summary.Text = commits.Count == 0 ? "There are no commits yet." : Count(commits.Count) + " by " + (people == 1 ? "1 author" : people.ToString("N0") + " authors") + " from " + commits.Min(c => c.Date.Date).ToString("D") + " to " + commits.Max(c => c.Date.Date).ToString("D");
            if (commits.Count == 0)
                return;
            FillOverTime(commits);
            FillAuthors(commits);
            FillWeekdays(commits);
            FillActivity(commits);
        }

        private static string Count(int count) {
            return count == 1 ? "1 commit" : count.ToString("N0") + " commits";
        }

        // Each chart has one series, which its title names.
        private static SeriesClass Restart(SftChart chart) {
            ChartAreaClass area = chart.ChartAreas[0];
            area.AxisX.CustomLabels.Clear();
            area.AxisY.CustomLabels.Clear();
            area.AxisX.MajorGrid.LineColor = area.AxisY.MajorGrid.LineColor = Theme.GridLine;
            SeriesClass series = chart.Series[0];
            series.Points.Clear();
            series.Color = Theme.Accent;
            return series;
        }

        private static void AddPoint(SeriesClass series, string toolTip, int index) {
            series.Points[index].ToolTip = toolTip.Replace("#", "##");
        }

        // Weeks for a young repository, otherwise months, and quarters when there are many of those
        private void FillOverTime(List<Commit> commits) {
            SeriesClass series = Restart(overTime);
            DateTime first = commits.Min(c => c.Date.Date);
            DateTime last = commits.Max(c => c.Date.Date);
            double days = (last - first).TotalDays;
            Func<DateTime, DateTime> start = days < 250 ? WeekOf : days < 365 * 8 ? d => new DateTime(d.Year, d.Month, 1) : d => new DateTime(d.Year, (d.Month - 1) / 3 * 3 + 1, 1);
            Func<DateTime, DateTime> next = days < 250 ? d => d.AddDays(7) : days < 365 * 8 ? d => d.AddMonths(1) : d => d.AddMonths(3);
            Func<DateTime, string> name = days < 250 ? d => "Week of " + d.ToString("d") : days < 365 * 8 ? d => d.ToString("MMMM yyyy") : d => d.ToString("MMMM yyyy") + " to " + d.AddMonths(2).ToString("MMMM yyyy");
            overTime.Titles[0].Text = days < 250 ? "Commits per week" : days < 365 * 8 ? "Commits per month" : "Commits per quarter";
            Dictionary<DateTime, int> counts = commits.GroupBy(c => start(c.Date.Date)).ToDictionary(g => g.Key, g => g.Count());
            int index = 0;
            List<DateTime> starts = new List<DateTime>();
            for (DateTime period = start(first); period <= last; period = next(period))
                starts.Add(period);
            foreach (DateTime period in starts) {
                int count = counts.GetValueOrDefault(period);
                AddPoint(series, name(period) + ": " + Count(count), series.Points.AddXY(index++, count));
            }
            LabelPeriods(overTime.ChartAreas[0].AxisX, starts);
        }

        // Labels the first period of a month or a year, as far as there is room for the texts.
        private static void LabelPeriods(AxisClass axis, List<DateTime> starts) {
            bool years = starts.Count > 0 && (starts[^1] - starts[0]).TotalDays > 365 * 2;
            double room = !years && starts.Count > 1 && (starts[1] - starts[0]).TotalDays > 7 ? 0.5 : 2;
            for (int i = 0; i < starts.Count; ++i) {
                bool isFirst = i == 0 ? room < 1 : years ? starts[i].Year != starts[i - 1].Year : starts[i].Month != starts[i - 1].Month;
                if (isFirst)
                    axis.CustomLabels.Add(i - room, i + room, starts[i].ToString(years ? "yyyy" : "MMM"), 0);
            }
        }

        private static DateTime WeekOf(DateTime day) {
            int first = (int)CultureInfo.CurrentCulture.DateTimeFormat.FirstDayOfWeek;
            return day.AddDays(-(((int)day.DayOfWeek - first + 7) % 7));
        }

        private void FillAuthors(List<Commit> commits) {
            SeriesClass series = Restart(authors);
            List<(string Name, int Count)> all = commits.GroupBy(c => c.Author).Select(g => (g.Key, g.Count())).OrderByDescending(a => a.Item2).ToList();
            List<(string Name, int Count)> shown = all.Take(all.Count > MostAuthors ? MostAuthors - 1 : MostAuthors).ToList();
            if (all.Count > shown.Count)
                shown.Add((all.Count - shown.Count + " others", all.Skip(shown.Count).Sum(a => a.Count)));
            AxisClass names = authors.ChartAreas[0].AxisX;
            foreach ((string name, int count) in shown) {
                int index = series.Points.AddXY(series.Points.Count, count);
                AddPoint(series, name + ": " + Count(count), index);
                names.CustomLabels.Add(index - 0.5, index + 0.5, name.Length > 24 ? name.Substring(0, 23) + "\u2026" : name, 0);
            }
            LeaveRoomForValues(authors);
        }

        private void FillWeekdays(List<Commit> commits) {
            SeriesClass series = Restart(weekdays);
            DateTimeFormatInfo format = CultureInfo.CurrentCulture.DateTimeFormat;
            ILookup<DayOfWeek, Commit> days = commits.ToLookup(c => c.Date.DayOfWeek);
            for (int i = 0; i < 7; ++i) {
                DayOfWeek day = (DayOfWeek)(((int)format.FirstDayOfWeek + i) % 7);
                int count = days[day].Count();
                AddPoint(series, format.GetDayName(day) + ": " + Count(count), series.Points.AddXY(i, count));
                weekdays.ChartAreas[0].AxisX.CustomLabels.Add(i - 0.5, i + 0.5, format.GetAbbreviatedDayName(day), 0);
            }
            LeaveRoomForValues(weekdays);
        }

        // The values stand at the bars, also at the longest one.
        private static void LeaveRoomForValues(SftChart chart) {
            chart.ChartAreas[0].AxisY.Maximum = Math.Max(1, chart.Series[0].Points.Select(p => p.YValues[0]).DefaultIfEmpty().Max() * 1.15);
        }

        private void FillActivity(List<Commit> commits) {
            SeriesClass series = Restart(activity);
            DateTimeFormatInfo format = CultureInfo.CurrentCulture.DateTimeFormat;
            DateTime today = DateTime.Today;
            DateTime first = WeekOf(today).AddDays(-7 * (Weeks - 1));
            Dictionary<DateTime, int> counts = commits.Where(c => c.Date.Date >= first).GroupBy(c => c.Date.Date).ToDictionary(g => g.Key, g => g.Count());
            AxisClass weeks = activity.ChartAreas[0].AxisX;
            AxisClass days = activity.ChartAreas[0].AxisY;
            for (int week = 0; week < Weeks; ++week) {
                DateTime start = first.AddDays(7 * week);
                for (int day = 0; day < 7 && start.AddDays(day) <= today; ++day) {
                    int count = counts.GetValueOrDefault(start.AddDays(day));
                    AddPoint(series, start.AddDays(day).ToString("D") + ": " + Count(count), series.Points.AddXY(week, day, count));
                }
                if (week > 0 && start.Month != start.AddDays(-7).Month)
                    weeks.CustomLabels.Add(week - 2, week + 2, start.ToString("MMM"), 0);
            }
            for (int day = 0; day < 7; day += 2)
                days.CustomLabels.Add(day - 0.5, day + 0.5, format.GetAbbreviatedDayName((DayOfWeek)(((int)format.FirstDayOfWeek + day) % 7)), 0);
            series.BorderColor = Theme.Window;
            series.Heatmap.LowColor = Theme.HeatLow;
            series.Heatmap.HighColor = Theme.HeatHigh;
            series.Heatmap.Maximum = Math.Max(4, counts.Count == 0 ? 0 : counts.Values.Max());
        }
    }
}
