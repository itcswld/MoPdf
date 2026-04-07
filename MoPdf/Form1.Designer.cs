using System;
using System.IO;
using System.Drawing;
using System.Windows.Forms;

namespace MoPdf
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        // Designer fields
        private System.Windows.Forms.Button btnImportPdf;
        private System.Windows.Forms.Button btnProcess;
        private System.Windows.Forms.Button btnBrowseOut;
        private System.Windows.Forms.Button btnSearch;
        private System.Windows.Forms.Button btnSql;
        private System.Windows.Forms.Button btnPrint;
        private System.Windows.Forms.TextBox txtOutput;
        private System.Windows.Forms.TextBox txtPassword;
        private System.Windows.Forms.TextBox txtSearch;
        private System.Windows.Forms.TextBox txtSql;
        private System.Windows.Forms.Label lblOutput;
        private System.Windows.Forms.Label lblPassword;
        private System.Windows.Forms.Label lblSearch;
        private System.Windows.Forms.Label lblSql;
        private System.Windows.Forms.CheckedListBox lstFiles;
        private System.Windows.Forms.ListBox lstMissing;
        private System.Windows.Forms.Button btnSelectAll;
        private System.Windows.Forms.Button btnClearSelection;

        private void InitializeComponent()
        {
            btnImportPdf = new Button();
            btnProcess = new Button();
            btnBrowseOut = new Button();
            btnSearch = new Button();
            btnSql = new Button();
            btnPrint = new Button();
            txtOutput = new TextBox();
            txtPassword = new TextBox();
            txtSearch = new TextBox();
            txtSql = new TextBox();
            lblOutput = new Label();
            lblPassword = new Label();
            lblSearch = new Label();
            lblSql = new Label();
            lstFiles = new CheckedListBox();
            btnSelectAll = new Button();
            btnClearSelection = new Button();
            lstMissing = new ListBox();
            lblMissing = new Label();
            SuspendLayout();
            // 
            // btnImportPdf
            // 
            btnImportPdf.Image = Properties.Resources.picture_as_pdf_24dp_666666;
            btnImportPdf.Location = new Point(10, 10);
            btnImportPdf.Name = "btnImportPdf";
            btnImportPdf.Size = new Size(100, 30);
            btnImportPdf.TabIndex = 1;
            btnImportPdf.Click += BtnImportPdf_Click;
            // 
            // btnProcess
            // 
            btnProcess.Image = Properties.Resources.lock_open_24dp_666666;
            btnProcess.Location = new Point(295, 10);
            btnProcess.Name = "btnProcess";
            btnProcess.Size = new Size(57, 30);
            btnProcess.TabIndex = 2;
            btnProcess.Click += BtnProcess_Click;
            // 
            // btnBrowseOut
            // 
            btnBrowseOut.Image = Properties.Resources.folder_open_24dp_666666;
            btnBrowseOut.Location = new Point(649, 54);
            btnBrowseOut.Name = "btnBrowseOut";
            btnBrowseOut.Size = new Size(57, 26);
            btnBrowseOut.TabIndex = 7;
            btnBrowseOut.Click += BtnBrowseOut_Click;
            // 
            // btnSearch
            // 
            btnSearch.Image = Properties.Resources.search_24dp_666666;
            btnSearch.Location = new Point(295, 92);
            btnSearch.Name = "btnSearch";
            btnSearch.Size = new Size(49, 26);
            btnSearch.TabIndex = 10;
            btnSearch.Click += BtnSearch_Click;
            // 
            // btnSql
            // 
            btnSql.Image = Properties.Resources.search_24dp_666666;
            btnSql.Location = new Point(649, 90);
            btnSql.Name = "btnSql";
            btnSql.Size = new Size(57, 26);
            btnSql.TabIndex = 13;
            btnSql.Click += BtnSql_Click;
            // 
            // btnPrint
            // 
            btnPrint.Image = Properties.Resources.print_24dp_666666;
            btnPrint.Location = new Point(10, 546);
            btnPrint.Name = "btnPrint";
            btnPrint.Size = new Size(120, 30);
            btnPrint.TabIndex = 18;
            btnPrint.Click += BtnPrint_Click;
            // 
            // txtOutput
            // 
            txtOutput.Location = new Point(85, 54);
            txtOutput.Name = "txtOutput";
            txtOutput.Size = new Size(554, 23);
            txtOutput.TabIndex = 6;
            // 
            // txtPassword
            // 
            txtPassword.Location = new Point(185, 12);
            txtPassword.Name = "txtPassword";
            txtPassword.Size = new Size(104, 23);
            txtPassword.TabIndex = 4;
            // 
            // txtSearch
            // 
            txtSearch.Location = new Point(85, 94);
            txtSearch.Name = "txtSearch";
            txtSearch.Size = new Size(200, 23);
            txtSearch.TabIndex = 9;
            // 
            // txtSql
            // 
            txtSql.Location = new Point(448, 92);
            txtSql.Name = "txtSql";
            txtSql.Size = new Size(191, 23);
            txtSql.TabIndex = 12;
            // 
            // lblOutput
            // 
            lblOutput.Location = new Point(12, 54);
            lblOutput.Name = "lblOutput";
            lblOutput.Size = new Size(73, 20);
            lblOutput.TabIndex = 5;
            lblOutput.Text = "輸出至:";
            // 
            // lblPassword
            // 
            lblPassword.Location = new Point(120, 14);
            lblPassword.Name = "lblPassword";
            lblPassword.Size = new Size(60, 20);
            lblPassword.TabIndex = 3;
            lblPassword.Text = "密碼:";
            // 
            // lblSearch
            // 
            lblSearch.Location = new Point(12, 94);
            lblSearch.Name = "lblSearch";
            lblSearch.Size = new Size(73, 20);
            lblSearch.TabIndex = 8;
            lblSearch.Text = "訂單編號：";
            // 
            // lblSql
            // 
            lblSql.BackColor = Color.Transparent;
            lblSql.Location = new Point(368, 93);
            lblSql.Name = "lblSql";
            lblSql.Size = new Size(76, 23);
            lblSql.TabIndex = 11;
            lblSql.Text = "截單批次：";
            // 
            // lstFiles
            // 
            lstFiles.CheckOnClick = true;
            lstFiles.Location = new Point(10, 168);
            lstFiles.Name = "lstFiles";
            lstFiles.Size = new Size(359, 364);
            lstFiles.TabIndex = 14;
            // 
            // btnSelectAll
            // 
            btnSelectAll.Location = new Point(10, 132);
            btnSelectAll.Name = "btnSelectAll";
            btnSelectAll.Size = new Size(46, 30);
            btnSelectAll.TabIndex = 15;
            btnSelectAll.Text = "All";
            btnSelectAll.Click += BtnSelectAll_Click;
            // 
            // btnClearSelection
            // 
            btnClearSelection.Location = new Point(62, 132);
            btnClearSelection.Name = "btnClearSelection";
            btnClearSelection.Size = new Size(50, 30);
            btnClearSelection.TabIndex = 16;
            btnClearSelection.Text = "Clear";
            btnClearSelection.Click += BtnClearSelection_Click;
            // 
            // lstMissing
            // 
            lstMissing.Location = new Point(399, 168);
            lstMissing.Name = "lstMissing";
            lstMissing.SelectionMode = SelectionMode.MultiExtended;
            lstMissing.Size = new Size(307, 364);
            lstMissing.TabIndex = 17;
            lstMissing.KeyDown += lstMissing_KeyDown;
            // 
            // lblMissing
            // 
            lblMissing.Location = new Point(399, 142);
            lblMissing.Name = "lblMissing";
            lblMissing.Size = new Size(100, 20);
            lblMissing.TabIndex = 0;
            lblMissing.Text = "Not Found";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(730, 593);
            Controls.Add(lblMissing);
            Controls.Add(btnImportPdf);
            Controls.Add(btnProcess);
            Controls.Add(lblPassword);
            Controls.Add(txtPassword);
            Controls.Add(lblOutput);
            Controls.Add(txtOutput);
            Controls.Add(btnBrowseOut);
            Controls.Add(lblSearch);
            Controls.Add(txtSearch);
            Controls.Add(btnSearch);
            Controls.Add(lblSql);
            Controls.Add(txtSql);
            Controls.Add(btnSql);
            Controls.Add(lstFiles);
            Controls.Add(btnSelectAll);
            Controls.Add(btnClearSelection);
            Controls.Add(lstMissing);
            Controls.Add(btnPrint);
            Name = "Form1";
            Text = "MoPdf v1.0.1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblMissing;
    }
}
