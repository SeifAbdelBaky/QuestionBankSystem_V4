using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;

namespace QuestionBankSystem
{
    public partial class StatisticsForm : Form
    {
        private DataTable statistics = new DataTable();
        private readonly string[] difficultyOrder = { "Easy", "Medium", "Hard" };
        private readonly Color[] difficultyColors = { Color.SteelBlue, Color.DarkOrange, Color.SeaGreen };
        private CancellationTokenSource? loadingCancellation;

        public StatisticsForm()
        {
            InitializeComponent();
            FormClosing += (sender, args) => loadingCancellation?.Cancel();
        }

        private async void StatisticsForm_Load(object sender, EventArgs e)
        {
            loadingCancellation?.Dispose();
            loadingCancellation = new CancellationTokenSource();
            CancellationToken token = loadingCancellation.Token;
            lblLoadingStatus.Text = "Loading...";
            progressBar.Value = 0;
            IProgress<int> progress = new Progress<int>(value =>
            {
                if (IsDisposed || Disposing) return;
                progressBar.Value = Math.Max(0, Math.Min(100, value));
                lblLoadingStatus.Text = value + "%";
            });

            try
            {
                DataTable loadedStatistics = await Task.Run(() =>
                {
                    token.ThrowIfCancellationRequested();
                    progress.Report(10);
                    DataTable result = DatabaseHelper.GetStatistics();
                    token.ThrowIfCancellationRequested();
                    progress.Report(65);
                    return result;
                }, token);

                statistics = loadedStatistics;
                int totalQuestions = await Task.Run(() =>
                {
                    token.ThrowIfCancellationRequested();
                    int count = DatabaseHelper.GetQuestionCount();
                    token.ThrowIfCancellationRequested();
                    return count;
                }, token);
                progress.Report(100);
                lblTotal.Text = "Total Questions: " + totalQuestions;
                pnlChart.Invalidate();
                lblLoadingStatus.Text = "Completed";
            }
            catch (OperationCanceledException)
            {
                lblLoadingStatus.Text = "Cancelled";
            }
            catch (SqlException ex)
            {
                lblLoadingStatus.Text = "Database error";
                MessageBox.Show("Database error: " + ex.Message);
            }
            catch (Exception ex)
            {
                lblLoadingStatus.Text = "Error";
                MessageBox.Show("Unable to load statistics: " + ex.Message);
            }
            finally
            {
                loadingCancellation?.Dispose();
                loadingCancellation = null;
            }
        }

        private void PnlChart_Paint(object? sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.Clear(Color.White);

            using Font headingFont = new Font("Segoe UI", 11F, FontStyle.Bold);
            using Font subjectFont = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            using Font rowFont = new Font("Segoe UI", 9F, FontStyle.Bold);
            using Font legendFont = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            using SolidBrush textBrush = new SolidBrush(Color.Black);
            using Pen borderPen = new Pen(Color.FromArgb(70, 70, 70));

            g.DrawString("Questions by Subject and Difficulty", headingFont, textBrush, 28, 20);
            DrawLegend(g, legendFont, textBrush);

            List<string> subjects = statistics.AsEnumerable()
                .Select(row => Convert.ToString(row["Subject"]) ?? "")
                .Where(subject => subject.Length > 0)
                .Distinct()
                .OrderBy(subject => subject)
                .ToList();

            if (subjects.Count == 0)
            {
                g.DrawString("No questions available.", rowFont, textBrush, 28, 75);
                return;
            }

            int maximumCount = 1;
            foreach (DataRow row in statistics.Rows)
                maximumCount = Math.Max(maximumCount, Convert.ToInt32(row["QuestionCount"]));

            int chartTop = 48;
            int availableHeight = Math.Max(72, pnlChart.ClientSize.Height - chartTop - 12);
            int groupHeight = Math.Max(82, availableHeight / subjects.Count);
            int labelX = 22;
            int barX = 112;
            int countX = Math.Max(barX + 300, pnlChart.ClientSize.Width - 105);
            int maxBarWidth = Math.Max(80, countX - barX - 42);

            for (int subjectIndex = 0; subjectIndex < subjects.Count; subjectIndex++)
            {
                string subject = subjects[subjectIndex];
                int groupY = chartTop + subjectIndex * groupHeight;
                int subjectTotal = 0;

                foreach (string difficulty in difficultyOrder)
                    subjectTotal += GetCount(subject, difficulty);

                g.DrawString(subject, subjectFont, textBrush, labelX, groupY);
                string totalText = "Total: " + subjectTotal;
                SizeF totalSize = g.MeasureString(totalText, subjectFont);
                g.DrawString(totalText, subjectFont, textBrush,
                    pnlChart.ClientSize.Width - totalSize.Width - 28, groupY);

                for (int difficultyIndex = 0; difficultyIndex < difficultyOrder.Length; difficultyIndex++)
                {
                    string difficulty = difficultyOrder[difficultyIndex];
                    int count = GetCount(subject, difficulty);
                    int rowY = groupY + 23 + difficultyIndex * 19;
                    int barTop = rowY + 3;
                    int barHeight = 13;
                    int barWidth = count == 0 ? 0 : (int)(maxBarWidth * (double)count / maximumCount);

                    g.DrawString(difficulty, rowFont, textBrush, labelX, rowY);
                    if (barWidth > 0)
                    {
                        using SolidBrush barBrush = new SolidBrush(difficultyColors[difficultyIndex]);
                        g.FillRectangle(barBrush, barX, barTop, barWidth, barHeight);
                        g.DrawRectangle(borderPen, barX, barTop, barWidth, barHeight);
                    }
                    g.DrawString(count.ToString(), rowFont, textBrush, countX, rowY);
                }
            }
        }

        private int GetCount(string subject, string difficulty)
        {
            foreach (DataRow row in statistics.Rows)
            {
                if (string.Equals(Convert.ToString(row["Subject"]), subject, StringComparison.OrdinalIgnoreCase) &&
                    string.Equals(Convert.ToString(row["Difficulty"]), difficulty, StringComparison.OrdinalIgnoreCase))
                {
                    return Convert.ToInt32(row["QuestionCount"]);
                }
            }
            return 0;
        }

        private void DrawLegend(Graphics g, Font font, Brush textBrush)
        {
            int x = Math.Max(470, pnlChart.ClientSize.Width / 2 + 5);
            for (int i = 0; i < difficultyOrder.Length; i++)
            {
                using SolidBrush brush = new SolidBrush(difficultyColors[i]);
                g.FillRectangle(brush, x, 22, 12, 12);
                g.DrawString(difficultyOrder[i], font, textBrush, x + 19, 19);
                x += 110;
            }
        }
    }
}
