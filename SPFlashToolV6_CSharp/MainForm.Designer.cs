namespace SPFlashToolV6_CSharp
{
    partial class MainForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.richTextBox_Log = new System.Windows.Forms.RichTextBox();
            this.progressBar = new System.Windows.Forms.ProgressBar();
            this.button_Flash = new System.Windows.Forms.Button();
            this.button_ResetFRP = new System.Windows.Forms.Button();
            this.button_UnlockBootloader = new System.Windows.Forms.Button();
            this.button_ImeiRepair = new System.Windows.Forms.Button();
            this.button_Cancel = new System.Windows.Forms.Button();
            this.button_GetDeviceInfo = new System.Windows.Forms.Button();
            this.textBox_ScatterFile = new System.Windows.Forms.TextBox();
            this.button_SelectScatter = new System.Windows.Forms.Button();
            this.dataGridView_Partitions = new System.Windows.Forms.DataGridView();
            this.label_Scatter = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView_Partitions)).BeginInit();
            this.SuspendLayout();
            //
            // label_Scatter
            //
            this.label_Scatter.AutoSize = true;
            this.label_Scatter.Location = new System.Drawing.Point(12, 15);
            this.label_Scatter.Name = "label_Scatter";
            this.label_Scatter.Size = new System.Drawing.Size(65, 13);
            this.label_Scatter.TabIndex = 8;
            this.label_Scatter.Text = "Scatter File:";
            //
            // textBox_ScatterFile
            //
            this.textBox_ScatterFile.Location = new System.Drawing.Point(83, 12);
            this.textBox_ScatterFile.Name = "textBox_ScatterFile";
            this.textBox_ScatterFile.Size = new System.Drawing.Size(579, 20);
            this.textBox_ScatterFile.TabIndex = 9;
            //
            // button_SelectScatter
            //
            this.button_SelectScatter.Location = new System.Drawing.Point(668, 10);
            this.button_SelectScatter.Name = "button_SelectScatter";
            this.button_SelectScatter.Size = new System.Drawing.Size(120, 23);
            this.button_SelectScatter.TabIndex = 10;
            this.button_SelectScatter.Text = "Select Scatter";
            this.button_SelectScatter.UseVisualStyleBackColor = true;
            //
            // dataGridView_Partitions
            //
            this.dataGridView_Partitions.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView_Partitions.Location = new System.Drawing.Point(12, 38);
            this.dataGridView_Partitions.Name = "dataGridView_Partitions";
            this.dataGridView_Partitions.Size = new System.Drawing.Size(776, 200);
            this.dataGridView_Partitions.TabIndex = 11;
            //
            // richTextBox_Log
            //
            this.richTextBox_Log.Location = new System.Drawing.Point(12, 244);
            this.richTextBox_Log.Name = "richTextBox_Log";
            this.richTextBox_Log.ReadOnly = true;
            this.richTextBox_Log.Size = new System.Drawing.Size(776, 100);
            this.richTextBox_Log.TabIndex = 0;
            this.richTextBox_Log.Text = "";
            //
            // progressBar
            //
            this.progressBar.Location = new System.Drawing.Point(12, 350);
            this.progressBar.Name = "progressBar";
            this.progressBar.Size = new System.Drawing.Size(776, 23);
            this.progressBar.TabIndex = 1;
            //
            // button_Flash
            //
            this.button_Flash.Location = new System.Drawing.Point(12, 379);
            this.button_Flash.Name = "button_Flash";
            this.button_Flash.Size = new System.Drawing.Size(120, 23);
            this.button_Flash.TabIndex = 2;
            this.button_Flash.Text = "Flash";
            this.button_Flash.UseVisualStyleBackColor = true;
            //
            // button_ResetFRP
            //
            this.button_ResetFRP.Location = new System.Drawing.Point(138, 379);
            this.button_ResetFRP.Name = "button_ResetFRP";
            this.button_ResetFRP.Size = new System.Drawing.Size(120, 23);
            this.button_ResetFRP.TabIndex = 3;
            this.button_ResetFRP.Text = "Reset FRP";
            this.button_ResetFRP.UseVisualStyleBackColor = true;
            //
            // button_UnlockBootloader
            //
            this.button_UnlockBootloader.Location = new System.Drawing.Point(264, 379);
            this.button_UnlockBootloader.Name = "button_UnlockBootloader";
            this.button_UnlockBootloader.Size = new System.Drawing.Size(120, 23);
            this.button_UnlockBootloader.TabIndex = 4;
            this.button_UnlockBootloader.Text = "Unlock Bootloader";
            this.button_UnlockBootloader.UseVisualStyleBackColor = true;
            //
            // button_ImeiRepair
            //
            this.button_ImeiRepair.Location = new System.Drawing.Point(390, 379);
            this.button_ImeiRepair.Name = "button_ImeiRepair";
            this.button_ImeiRepair.Size = new System.Drawing.Size(120, 23);
            this.button_ImeiRepair.TabIndex = 5;
            this.button_ImeiRepair.Text = "IMEI Repair";
            this.button_ImeiRepair.UseVisualStyleBackColor = true;
            //
            // button_Cancel
            //
            this.button_Cancel.Location = new System.Drawing.Point(668, 379);
            this.button_Cancel.Name = "button_Cancel";
            this.button_Cancel.Size = new System.Drawing.Size(120, 23);
            this.button_Cancel.TabIndex = 6;
            this.button_Cancel.Text = "Cancel";
            this.button_Cancel.UseVisualStyleBackColor = true;
            //
            // button_GetDeviceInfo
            //
            this.button_GetDeviceInfo.Location = new System.Drawing.Point(516, 379);
            this.button_GetDeviceInfo.Name = "button_GetDeviceInfo";
            this.button_GetDeviceInfo.Size = new System.Drawing.Size(120, 23);
            this.button_GetDeviceInfo.TabIndex = 7;
            this.button_GetDeviceInfo.Text = "Get Device Info";
            this.button_GetDeviceInfo.UseVisualStyleBackColor = true;
            //
            // MainForm
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 414);
            this.Controls.Add(this.dataGridView_Partitions);
            this.Controls.Add(this.button_SelectScatter);
            this.Controls.Add(this.textBox_ScatterFile);
            this.Controls.Add(this.label_Scatter);
            this.Controls.Add(this.button_GetDeviceInfo);
            this.Controls.Add(this.button_Cancel);
            this.Controls.Add(this.button_ImeiRepair);
            this.Controls.Add(this.button_UnlockBootloader);
            this.Controls.Add(this.button_ResetFRP);
            this.Controls.Add(this.button_Flash);
            this.Controls.Add(this.progressBar);
            this.Controls.Add(this.richTextBox_Log);
            this.Name = "MainForm";
            this.Text = "SP Flash Tool V6 - C#";
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView_Partitions)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.RichTextBox richTextBox_Log;
        private System.Windows.Forms.ProgressBar progressBar;
        private System.Windows.Forms.Button button_Flash;
        private System.Windows.Forms.Button button_ResetFRP;
        private System.Windows.Forms.Button button_UnlockBootloader;
        private System.Windows.Forms.Button button_ImeiRepair;
        private System.Windows.Forms.Button button_Cancel;
        private System.Windows.Forms.Button button_GetDeviceInfo;
        private System.ComponentModel.BackgroundWorker backgroundWorker;
        private System.Windows.Forms.Label label_Scatter;
        private System.Windows.Forms.TextBox textBox_ScatterFile;
        private System.Windows.Forms.Button button_SelectScatter;
        private System.Windows.Forms.DataGridView dataGridView_Partitions;
    }
}
