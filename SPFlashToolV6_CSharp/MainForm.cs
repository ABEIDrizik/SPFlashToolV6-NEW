using System;
using System.ComponentModel;
using System.Linq;
using System.Windows.Forms;
using LibUsbDotNet;
using LibUsbDotNet.Main;

namespace SPFlashToolV6_CSharp
{
    public partial class MainForm : Form
    {
        private MtkProtocol mtk;
        private ScatterFile scatterFile;

        public MainForm()
        {
            InitializeComponent();

            mtk = new MtkProtocol();
            scatterFile = new ScatterFile();

            // Initialize BackgroundWorker
            this.backgroundWorker.DoWork += new DoWorkEventHandler(this.backgroundWorker_DoWork);
            this.backgroundWorker.ProgressChanged += new ProgressChangedEventHandler(this.backgroundWorker_ProgressChanged);
            this.backgroundWorker.RunWorkerCompleted += new RunWorkerCompletedEventHandler(this.backgroundWorker_RunWorkerCompleted);
            this.backgroundWorker.WorkerReportsProgress = true;
            this.backgroundWorker.WorkerSupportsCancellation = true;

            // Wire up button click events
            this.button_GetDeviceInfo.Click += new System.EventHandler(this.button_GetDeviceInfo_Click);
            this.button_UnlockBootloader.Click += new System.EventHandler(this.button_UnlockBootloader_Click);
            this.button_ResetFRP.Click += new System.EventHandler(this.button_ResetFRP_Click);
            this.button_SelectScatter.Click += new System.EventHandler(this.button_SelectScatter_Click);
            this.button_Flash.Click += new System.EventHandler(this.button_Flash_Click);
            this.button_Cancel.Click += new System.EventHandler(this.button_Cancel_Click);
        }

        private void button_SelectScatter_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog openFileDialog = new OpenFileDialog())
            {
                openFileDialog.Filter = "Scatter files (*.txt)|*.txt|All files (*.*)|*.*";
                if (openFileDialog.ShowDialog() == DialogResult.OK)
                {
                    textBox_ScatterFile.Text = openFileDialog.FileName;
                    try
                    {
                        scatterFile.Parse(openFileDialog.FileName);
                        dataGridView_Partitions.DataSource = scatterFile.Partitions;
                        Log("Scatter file loaded and parsed successfully.");
                    }
                    catch (Exception ex)
                    {
                        Log($"Error parsing scatter file: {ex.Message}");
                    }
                }
            }
        }

        private void button_Flash_Click(object sender, EventArgs e)
        {
            if (!backgroundWorker.IsBusy)
            {
                if (scatterFile == null || scatterFile.Partitions.Count == 0)
                {
                    Log("Please load a scatter file first.");
                    return;
                }
                Log("Starting Flash...");
                SetButtonsEnabled(false);
                backgroundWorker.RunWorkerAsync("Flash");
            }
        }

        private void button_GetDeviceInfo_Click(object sender, EventArgs e)
        {
            if (!backgroundWorker.IsBusy)
            {
                Log("Starting Get Device Info...");
                SetButtonsEnabled(false);
                backgroundWorker.RunWorkerAsync("GetDeviceInfo");
            }
        }

        private void button_UnlockBootloader_Click(object sender, EventArgs e)
        {
            if (!backgroundWorker.IsBusy)
            {
                Log("Starting Bootloader Unlock...");
                SetButtonsEnabled(false);
                backgroundWorker.RunWorkerAsync("UnlockBootloader");
            }
        }

        private void button_ResetFRP_Click(object sender, EventArgs e)
        {
            if (!backgroundWorker.IsBusy)
            {
                Log("Starting FRP Reset...");
                SetButtonsEnabled(false);
                backgroundWorker.RunWorkerAsync("ResetFRP");
            }
        }

        private void button_Cancel_Click(object sender, EventArgs e)
        {
            if (backgroundWorker.IsBusy)
            {
                backgroundWorker.CancelAsync();
            }
        }

        private void backgroundWorker_DoWork(object sender, DoWorkEventArgs e)
        {
            string operation = e.Argument as string;

            if (operation == "GetDeviceInfo")
            {
                // Simulate finding a device
                backgroundWorker.ReportProgress(10, "Searching for device...");
                System.Threading.Thread.Sleep(1000);
                if(backgroundWorker.CancellationPending) { e.Cancel = true; return; }

                backgroundWorker.ReportProgress(50, "Device found!");
                System.Threading.Thread.Sleep(500);
                if(backgroundWorker.CancellationPending) { e.Cancel = true; return; }

                backgroundWorker.ReportProgress(70, "Device Info: Simulated MTK Device");
                System.Threading.Thread.Sleep(500);
                if(backgroundWorker.CancellationPending) { e.Cancel = true; return; }

                backgroundWorker.ReportProgress(100, "Device info retrieved successfully.");
            }
            else if (operation == "UnlockBootloader")
            {
                // Simulate unlocking the bootloader
                backgroundWorker.ReportProgress(5, "Searching for device...");
                System.Threading.Thread.Sleep(1000);
                if(backgroundWorker.CancellationPending) { e.Cancel = true; return; }

                backgroundWorker.ReportProgress(10, "Device found. Connecting to BROM...");
                System.Threading.Thread.Sleep(1000);
                if(backgroundWorker.CancellationPending) { e.Cancel = true; return; }

                backgroundWorker.ReportProgress(20, "Uploading DA...");
                System.Threading.Thread.Sleep(1500);
                if(backgroundWorker.CancellationPending) { e.Cancel = true; return; }

                backgroundWorker.ReportProgress(30, "Erasing metadata partition...");
                System.Threading.Thread.Sleep(1000);
                if(backgroundWorker.CancellationPending) { e.Cancel = true; return; }

                backgroundWorker.ReportProgress(40, "Erasing userdata partition...");
                System.Threading.Thread.Sleep(2000);
                if(backgroundWorker.CancellationPending) { e.Cancel = true; return; }

                backgroundWorker.ReportProgress(50, "Erasing md_udc partition...");
                System.Threading.Thread.Sleep(1000);
                if(backgroundWorker.CancellationPending) { e.Cancel = true; return; }

                backgroundWorker.ReportProgress(70, "Sending seccfg unlock command...");
                System.Threading.Thread.Sleep(1000);
                if(backgroundWorker.CancellationPending) { e.Cancel = true; return; }

                backgroundWorker.ReportProgress(90, "Resetting device...");
                System.Threading.Thread.Sleep(500);
                if(backgroundWorker.CancellationPending) { e.Cancel = true; return; }

                backgroundWorker.ReportProgress(100, "Bootloader unlock complete.");
            }
            else if (operation == "ResetFRP")
            {
                // Simulate resetting FRP
                backgroundWorker.ReportProgress(5, "Searching for device...");
                System.Threading.Thread.Sleep(1000);
                if(backgroundWorker.CancellationPending) { e.Cancel = true; return; }

                backgroundWorker.ReportProgress(10, "Device found. Connecting to BROM...");
                System.Threading.Thread.Sleep(1000);
                if(backgroundWorker.CancellationPending) { e.Cancel = true; return; }

                backgroundWorker.ReportProgress(20, "Uploading DA...");
                System.Threading.Thread.Sleep(1500);
                if(backgroundWorker.CancellationPending) { e.Cancel = true; return; }

                backgroundWorker.ReportProgress(50, "Erasing frp partition...");
                System.Threading.Thread.Sleep(1000);
                if(backgroundWorker.CancellationPending) { e.Cancel = true; return; }

                backgroundWorker.ReportProgress(90, "Resetting device...");
                System.Threading.Thread.Sleep(500);
                if(backgroundWorker.CancellationPending) { e.Cancel = true; return; }

                backgroundWorker.ReportProgress(100, "FRP reset complete.");
            }
            else if (operation == "Flash")
            {
                // Simulate flashing
                backgroundWorker.ReportProgress(5, "Searching for device...");
                System.Threading.Thread.Sleep(1000);
                if(backgroundWorker.CancellationPending) { e.Cancel = true; return; }

                backgroundWorker.ReportProgress(10, "Device found. Connecting to BROM...");
                System.Threading.Thread.Sleep(1000);
                if(backgroundWorker.CancellationPending) { e.Cancel = true; return; }

                backgroundWorker.ReportProgress(15, "Uploading DA...");
                System.Threading.Thread.Sleep(1500);
                if(backgroundWorker.CancellationPending) { e.Cancel = true; return; }

                int totalPartitions = scatterFile.Partitions.Count(p => p.IsDownload);
                int flashedPartitions = 0;

                foreach (var partition in scatterFile.Partitions)
                {
                    if (partition.IsDownload)
                    {
                        if(backgroundWorker.CancellationPending) { e.Cancel = true; break; }

                        int progress = 15 + (int)((double)flashedPartitions / totalPartitions * 80);
                        backgroundWorker.ReportProgress(progress, $"Flashing {partition.Name}...");

                        // Simulate writing the partition
                        // mtk.WritePartition(partition);
                        System.Threading.Thread.Sleep(2000);

                        flashedPartitions++;
                    }
                }

                if(e.Cancel) return;

                backgroundWorker.ReportProgress(95, "Finalizing flash...");
                System.Threading.Thread.Sleep(1000);

                backgroundWorker.ReportProgress(100, "Flash complete.");
            }
        }

        private void backgroundWorker_ProgressChanged(object sender, ProgressChangedEventArgs e)
        {
            progressBar.Value = e.ProgressPercentage;
            if (e.UserState != null)
            {
                Log(e.UserState.ToString());
            }
        }

        private void backgroundWorker_RunWorkerCompleted(object sender, RunWorkerCompletedEventArgs e)
        {
            if (e.Cancelled)
            {
                Log("Operation was canceled.");
            }
            else if (e.Error != null)
            {
                Log($"An error occurred: {e.Error.Message}");
            }
            else
            {
                Log("Operation completed successfully.");
            }

            SetButtonsEnabled(true);
        }

        private void Log(string message)
        {
            if (richTextBox_Log.InvokeRequired)
            {
                richTextBox_Log.Invoke(new Action<string>(Log), message);
                return;
            }
            richTextBox_Log.AppendText(message + Environment.NewLine);
        }

        private void SetButtonsEnabled(bool enabled)
        {
            if (this.InvokeRequired)
            {
                this.Invoke(new Action<bool>(SetButtonsEnabled), enabled);
                return;
            }

            button_Flash.Enabled = enabled;
            button_ResetFRP.Enabled = enabled;
            button_UnlockBootloader.Enabled = enabled;
            button_ImeiRepair.Enabled = enabled;
            button_GetDeviceInfo.Enabled = enabled;
            button_Cancel.Enabled = !enabled;
        }
    }
}
