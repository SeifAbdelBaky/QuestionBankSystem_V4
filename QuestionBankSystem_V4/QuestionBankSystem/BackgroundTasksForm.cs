using System;
using System.Drawing;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace QuestionBankSystem
{
    public partial class BackgroundTasksForm : Form
    {
        private CancellationTokenSource? cancellation;
        private readonly object counterLock = new object();
        private int sharedCounter;

        public BackgroundTasksForm()
        {
            InitializeComponent();
            FormClosing += BackgroundTasksForm_FormClosing;
        }

        private async void Start_Click(object? sender, EventArgs e)
        {
            cancellation?.Dispose();
            cancellation = new CancellationTokenSource();
            CancellationToken token = cancellation.Token;
            sharedCounter = 0;
            progressBar.Value = 0;
            lblCounter.Text = "Shared counter: 0";
            lblStatus.Text = "Status: Working...";
            btnStart.Enabled = false; btnCancel.Enabled = true;

            IProgress<int> progress = new Progress<int>(value =>
            {
                if (IsDisposed || Disposing) return;
                progressBar.Value = Math.Max(0, Math.Min(100, value));
                lblStatus.Text = "Progress: " + value + "%";
            });

            try
            {
                await Task.Run(() =>
                {
                    Thread workerThread = new Thread(() =>
                    {
                        for (int i = 0; i < 100; i++)
                        {
                            if (token.IsCancellationRequested) break;
                            lock (counterLock) { sharedCounter++; }
                            Thread.Sleep(2);
                        }
                    });
                    workerThread.Start();
                    try
                    {
                        for (int i = 1; i <= 100; i++)
                        {
                            token.ThrowIfCancellationRequested();
                            lock (counterLock) { sharedCounter++; }
                            progress.Report(i);
                            Thread.Sleep(20);
                        }
                    }
                    finally
                    {
                        workerThread.Join();
                    }
                }, token);

                if (!IsDisposed && !Disposing) lblStatus.Text = "Status: Completed";
            }
            catch (OperationCanceledException)
            {
                if (!IsDisposed && !Disposing) lblStatus.Text = "Status: Cancelled";
            }
            catch (Exception ex)
            {
                if (!IsDisposed && !Disposing)
                {
                    MessageBox.Show("Background work error: " + ex.Message);
                    lblStatus.Text = "Status: Error";
                }
            }
            finally
            {
                if (!IsDisposed && !Disposing)
                {
                    lock (counterLock) { lblCounter.Text = "Shared counter: " + sharedCounter; }
                    btnStart.Enabled = true; btnCancel.Enabled = false;
                }
                cancellation?.Dispose(); cancellation = null;
            }
        }

        private async void RaceDemo_Click(object? sender, EventArgs e)
        {
            btnRaceDemo.Enabled = false;
            try
            {
                int[] results = await Task.Run(() =>
                {
                    const int iterations = 100000;
                    int value = 0;
                    Thread first = new Thread(() =>
                    {
                        for (int i = 0; i < iterations; i++) value++;
                    });
                    Thread second = new Thread(() =>
                    {
                        for (int i = 0; i < iterations; i++) value++;
                    });
                    first.Start(); second.Start(); first.Join(); second.Join();
                    int withoutLock = value;

                    value = 0;
                    first = new Thread(() =>
                    {
                        for (int i = 0; i < iterations; i++) { lock (counterLock) { value++; } }
                    });
                    second = new Thread(() =>
                    {
                        for (int i = 0; i < iterations; i++) { lock (counterLock) { value++; } }
                    });
                    first.Start(); second.Start(); first.Join(); second.Join();
                    return new int[] { withoutLock, value };
                });
                MessageBox.Show("Expected result: 200000\nWithout lock: " + results[0] + "\nWith lock: " + results[1], "Race Condition Test");
            }
            catch (Exception ex) { MessageBox.Show("Race test error: " + ex.Message); }
            finally { btnRaceDemo.Enabled = true; }
        }

        private void FreezeDemo_Click(object? sender, EventArgs e)
        {
            MessageBox.Show("The form will pause for 3 seconds because Thread.Sleep is running on the UI thread. This is only a demonstration of what NOT to do.");
            Thread.Sleep(3000);
            lblStatus.Text = "UI Freeze Demo completed. Use Task.Run + await for real work.";
        }

        private void Cancel_Click(object? sender, EventArgs e)
        {
            cancellation?.Cancel();
            lblStatus.Text = "Status: Cancelling...";
        }

        private void BackgroundTasksForm_FormClosing(object? sender, FormClosingEventArgs e)
        {
            cancellation?.Cancel();
        }
    }
}
