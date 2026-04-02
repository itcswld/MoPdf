using iText.Layout.Element;
using System;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Printing;
using System.IO;
using System.Linq;
using System.Text.Json;
using System.Windows.Forms;
using static MoPdf.Config;

namespace MoPdf
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            // set default output folder and ensure it exists
            if (this.txtOutput != null)
            {
                var defaultOut = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments), "MoPdfOutput");
                this.txtOutput.Text = defaultOut;
                try { if (!Directory.Exists(defaultOut)) Directory.CreateDirectory(defaultOut); } catch { }
            }
        }
        private string importedPdfPath = string.Empty;
        // password will be read from txtPassword input
        private string outputFolder = string.Empty;

        private void CombineA5ToA4(System.Collections.Generic.List<string> files, string outputPath)
        {
            // Collect all pages from input PDFs as form XObjects, then place two per A4 page (top and bottom).
            using var writer = new iText.Kernel.Pdf.PdfWriter(outputPath);
            using var pdf = new iText.Kernel.Pdf.PdfDocument(writer);
            var a4 = iText.Kernel.Geom.PageSize.A4;

            var xobjs = new System.Collections.Generic.List<(iText.Kernel.Pdf.Xobject.PdfFormXObject xobj, float w, float h)>();
            foreach (var file in files)
            {
                try
                {
                    using var r = new iText.Kernel.Pdf.PdfReader(file);
                    using var d = new iText.Kernel.Pdf.PdfDocument(r);
                    int np = d.GetNumberOfPages();
                    for (int p = 1; p <= np; p++)
                    {
                        var srcPage = d.GetPage(p);
                        var rect = srcPage.GetPageSize();
                        var xobj = srcPage.CopyAsFormXObject(pdf);
                        xobjs.Add((xobj as iText.Kernel.Pdf.Xobject.PdfFormXObject, (float)rect.GetWidth(), (float)rect.GetHeight()));
                    }
                }
                catch { }
            }

            for (int i = 0; i < xobjs.Count; i += 2)
            {
                var page = pdf.AddNewPage(a4);
                var canvas = new iText.Kernel.Pdf.Canvas.PdfCanvas(page);
                // top item
                var top = xobjs[i];
                {
                    float targetW = a4.GetWidth();
                    float targetH = a4.GetHeight() / 2f;
                    float scaleX = targetW / top.w;
                    float scaleY = targetH / top.h;
                    float scale = Math.Min(scaleX, scaleY);
                    float placedW = top.w * scale;
                    float placedH = top.h * scale;
                    float tx = (targetW - placedW) / 2f;
                    float ty = (a4.GetHeight() / 2f) + ((targetH - placedH) / 2f);
                    // transformation: a=scale, b=0, c=0, d=scale, e=tx, f=ty
                    canvas.AddXObjectWithTransformationMatrix(top.xobj, scale, 0, 0, scale, tx, ty);
                }
                // bottom item
                if (i + 1 < xobjs.Count)
                {
                    var bot = xobjs[i + 1];
                    float targetW = a4.GetWidth();
                    float targetH = a4.GetHeight() / 2f;
                    float scaleX = targetW / bot.w;
                    float scaleY = targetH / bot.h;
                    float scale = Math.Min(scaleX, scaleY);
                    float placedW = bot.w * scale;
                    float placedH = bot.h * scale;
                    float tx = (targetW - placedW) / 2f;
                    float ty = ((targetH - placedH) / 2f);
                    // transformation: a=scale, b=0, c=0, d=scale, e=tx, f=ty
                    canvas.AddXObjectWithTransformationMatrix(bot.xobj, scale, 0, 0, scale, tx, ty);
                }
                // else leave bottom blank
            }

            pdf.Close();
        }
        private void BtnImportPdf_Click(object? sender, EventArgs e)
        {
            using var ofd = new OpenFileDialog();
            ofd.Filter = "PDF Files|*.pdf";
            if (ofd.ShowDialog() == DialogResult.OK)
            {
                importedPdfPath = ofd.FileName;
                MessageBox.Show($"Imported: {importedPdfPath}");
            }
        }

        // password file button removed; password is read from txtPassword input

        private void BtnBrowseOut_Click(object? sender, EventArgs e)
        {
            using var fbd = new FolderBrowserDialog();
            if (fbd.ShowDialog() == DialogResult.OK)
            {
                var t = Controls.Find("txtOutput", true).FirstOrDefault() as TextBox;
                if (t != null) t.Text = fbd.SelectedPath;
            }
        }

        private void BtnProcess_Click(object? sender, EventArgs e)
        {
            if (this.txtOutput != null) outputFolder = this.txtOutput.Text;
            if (string.IsNullOrEmpty(importedPdfPath) || !File.Exists(importedPdfPath))
            {
                MessageBox.Show("Please import a PDF first.");
                return;
            }

            string password = string.Empty;
            if (this.txtPassword != null) password = this.txtPassword.Text ?? string.Empty;

            ProcessPdf(importedPdfPath, password, outputFolder);
            // refresh list to show newly created files
            RefreshList(outputFolder);
            MessageBox.Show("Processing complete.");
        }

        private void BtnSearch_Click(object? sender, EventArgs e)
        {
            var search = this.txtSearch?.Text?.Trim();
            var lst = this.lstFiles;
            lst?.Items.Clear();
            var outDir = this.txtOutput?.Text?.Trim();
            if (string.IsNullOrEmpty(search) || string.IsNullOrEmpty(outDir) || !Directory.Exists(outDir)) return;
            foreach (var f in Directory.GetFiles(outDir, "*.pdf"))
            {
                if (Path.GetFileNameWithoutExtension(f).IndexOf(search, StringComparison.OrdinalIgnoreCase) >= 0)
                    lst?.Items.Add(Path.GetFileName(f), true);
            }
        }

        private void BtnSql_Click(object? sender, EventArgs e)
        {
            var batchNo = this.txtSql?.Text?.Trim() ?? string.Empty;
            if (string.IsNullOrEmpty(batchNo)) return;

            // load config
            var cfg = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "config.json");
            if (!File.Exists(cfg))
            {
                var config = new ConfigRoot
                {
                    ConnectionString = new List<Connection>
                {
                    new Connection
                    {
                        DataSource = "dbserver",
                        Database = "db",
                        UserID = "username",
                        Password = "pwd"
                    }
                },
                            Queries = new List<Query>
                {
                    new Query { GetFilesCommand = "sql query" }
                }
                        };

                // Serialize with indentation for readability
                var options = new JsonSerializerOptions { WriteIndented = true };
                string jsonString = JsonSerializer.Serialize(config, options);

                // Write to file
                File.WriteAllText(cfg, jsonString);

                MessageBox.Show(this, "Config file mp_config.json not found.", "Config", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            string conn = string.Empty;
            string sqlCmd = string.Empty;

            try
            {
                var doc = JsonDocument.Parse(File.ReadAllText(cfg));
                if (doc.RootElement.TryGetProperty("ConnectionString", out var cs))
                {
                    var first = cs.EnumerateArray().FirstOrDefault();
                    if (first.ValueKind != JsonValueKind.Undefined)
                    {
                        var ds = first.GetProperty("DataSource").GetString();
                        var db = first.GetProperty("Database").GetString();
                        var uid = first.GetProperty("UserID").GetString();
                        var pwd = first.GetProperty("Password").GetString();
                        conn = $"Data Source={ds};Initial Catalog={db};User ID={uid};Password={pwd};Encrypt=True;TrustServerCertificate=True;";
                    }
                }
                if (doc.RootElement.TryGetProperty("queries", out var qs))
                {
                    var firstq = qs.EnumerateArray().FirstOrDefault();
                    if (firstq.ValueKind != JsonValueKind.Undefined && firstq.TryGetProperty("GetFilesCommand", out var gc))
                    {
                        sqlCmd = gc.GetString() ?? string.Empty;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, "Failed to read config: " + ex.Message, "Config", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            

            if (string.IsNullOrEmpty(conn) || string.IsNullOrEmpty(sqlCmd))
            {
                MessageBox.Show(this, "Invalid config entries.", "Config", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            var foundList = this.lstFiles;
            var missingList = this.lstMissing;
            foundList?.Items.Clear();
            missingList?.Items.Clear();



            try
            {
                using var cn = new Microsoft.Data.SqlClient.SqlConnection(conn);
                cn.Open();
                using var cmd = cn.CreateCommand();
                cmd.CommandText = sqlCmd; // expected to contain parameter @BatchNo
                cmd.Parameters.AddWithValue("@BatchNo", batchNo);
                using var rdr = cmd.ExecuteReader();
                var requested = new System.Collections.Generic.List<string>();
                while (rdr.Read())
                {
                    var fn = rdr.GetString(0);
                    requested.Add(fn);
                }
                cn.Close();


                var outDir = this.txtOutput?.Text?.Trim() ?? outputFolder;
                Console.WriteLine(requested.Count);
                foreach (var fn in requested)
                {
                    foreach (var f in Directory.GetFiles(outDir, "*.pdf"))
                    {
                        if (Path.GetFileNameWithoutExtension(f).IndexOf(fn, StringComparison.OrdinalIgnoreCase) >= 0)
                        {
                            if (!foundList!.Items.Contains(fn)) foundList.Items.Add(Path.GetFileName(fn), true);
                        }
                        else if (!missingList!.Items.Contains(fn)) missingList?.Items.Add(fn);

                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, "SQL error: " + ex.Message, "SQL", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnPrint_Click(object? sender, EventArgs e)
        {
            var lst = this.lstFiles;
            if (lst == null || lst.CheckedItems.Count == 0) return;

            // Perform dialog display on the UI thread after the click completes to avoid focus/blocking issues.
            this.BeginInvoke(new Action(() =>
            {
                // Try to show the standard PrintDialog first. If it doesn't return OK, fall back to the custom dialog.
                string? printerName = null;
                try
                {
                    using (var pd = new PrintDialog())
                    {
                        pd.PrinterSettings = new PrinterSettings();
                        pd.AllowSomePages = false;
                        pd.ShowHelp = false;
                        pd.UseEXDialog = true; // try the modern dialog first
                        var res = DialogResult.None;
                        try { res = pd.ShowDialog(); } catch { res = DialogResult.None; }
                        if (res == DialogResult.OK) printerName = pd.PrinterSettings.PrinterName;
                        else
                        {
                            // try legacy dialog if EX dialog failed or was canceled
                            pd.UseEXDialog = false;
                            try { res = pd.ShowDialog(); } catch { res = DialogResult.None; }
                            if (res == DialogResult.OK) printerName = pd.PrinterSettings.PrinterName;
                        }
                    }
                }
                catch { printerName = null; }

                if (string.IsNullOrEmpty(printerName))
                {
                    printerName = SelectPrinterDialog();
                }
                if (string.IsNullOrEmpty(printerName))
                {
                    MessageBox.Show(this, "No printer selected.", "Print", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                var outDir = this.txtOutput?.Text?.Trim() ?? outputFolder;
                var files = new System.Collections.Generic.List<string>();
                foreach (var item in lst.CheckedItems)
                {
                    var filename = Path.Combine(outDir ?? outputFolder, item.ToString() ?? string.Empty);
                    if (File.Exists(filename)) files.Add(filename);
                }
                if (files.Count == 0) return;

                // Combine checked A5 PDFs into one A4 PDF and print that combined file only.
                var combined = Path.Combine(Path.GetTempPath(), "MoPdf_Combined_" + Guid.NewGuid().ToString("N") + ".pdf");
                try
                {
                    CombineA5ToA4(files, combined);
                    var psi = new ProcessStartInfo(combined)
                    {
                        Verb = "printto",
                        Arguments = $"\"{printerName}\"",
                        CreateNoWindow = true,
                        WindowStyle = ProcessWindowStyle.Hidden,
                        UseShellExecute = true
                    };
                    Process.Start(psi);
                    // Schedule delete
                    System.Threading.Tasks.Task.Delay(3000).ContinueWith(_ => { try { if (File.Exists(combined)) File.Delete(combined); } catch { } });
                }
                catch
                {
                    MessageBox.Show(this, "Failed to combine or print files.", "Print Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    try { if (File.Exists(combined)) File.Delete(combined); } catch { }
                }
            }));
        }

        private void BtnSelectAll_Click(object? sender, EventArgs e)
        {
            if (this.lstFiles == null) return;
            for (int i = 0; i < this.lstFiles.Items.Count; i++) this.lstFiles.SetItemChecked(i, true);
        }

        private void BtnClearSelection_Click(object? sender, EventArgs e)
        {
            if (this.lstFiles == null) return;
            for (int i = 0; i < this.lstFiles.Items.Count; i++) this.lstFiles.SetItemChecked(i, false);
        }

        private string? SelectPrinterDialog()
        {
            var printers = System.Drawing.Printing.PrinterSettings.InstalledPrinters.Cast<string>().ToArray();
            Console.WriteLine(printers);
            if (printers.Length == 0) return null;
            using var dlg = new Form();
            dlg.StartPosition = FormStartPosition.CenterParent;
            dlg.FormBorderStyle = FormBorderStyle.FixedDialog;
            dlg.ClientSize = new Size(400, 120);
            dlg.Text = "Select Printer";

            var cb = new ComboBox() { Left = 12, Top = 12, Width = 360, DropDownStyle = ComboBoxStyle.DropDownList };
            cb.Items.AddRange(printers);
            cb.SelectedIndex = 0;
            dlg.Controls.Add(cb);

            var btnOk = new Button() { Text = "OK", DialogResult = DialogResult.OK, Left = 220, Width = 75, Top = 50 };
            var btnCancel = new Button() { Text = "Cancel", DialogResult = DialogResult.Cancel, Left = 300, Width = 75, Top = 50 };
            dlg.Controls.Add(btnOk);
            dlg.Controls.Add(btnCancel);
            dlg.AcceptButton = btnOk;
            dlg.CancelButton = btnCancel;

            var res = dlg.ShowDialog(this);
            if (res == DialogResult.OK)
            {
                return cb.SelectedItem as string;
            }
            return null;
        }

        private void ProcessPdf(string pdfPath, string password, string outFolder)
        {
            // Use iText7 to open (with password if provided), iterate pages, split each page into two A5 PDFs
            // Extract text and find EC_NO prefix "訂單編號:" followed by allowed chars [A-Za-z0-9_-]+
            try
            {
                if (!string.IsNullOrEmpty(password) && !string.IsNullOrEmpty(outFolder))
                {
                    // save the password to txtPasswrod.txt as requested and read from it for decryption
                    var pwFile = Path.Combine(outFolder, "txtPasswrod.txt");
                    File.WriteAllText(pwFile, password);
                    // read back
                    password = File.ReadAllText(pwFile).Trim();
                }
            }
            catch { }

            using var pdfReader = new iText.Kernel.Pdf.PdfReader(pdfPath, new iText.Kernel.Pdf.ReaderProperties().SetPassword(string.IsNullOrEmpty(password) ? null : System.Text.Encoding.Default.GetBytes(password)));
            using var pdfDoc = new iText.Kernel.Pdf.PdfDocument(pdfReader);
            int total = pdfDoc.GetNumberOfPages();
            for (int i = 1; i <= total; ++i)
            {
                var page = pdfDoc.GetPage(i);
                var rect = page.GetPageSize();
                // Assume page is A4 portrait and contains two A5 stacked vertically or side-by-side? The user said Each page = A4, containing two A5 documents
                // We'll split horizontally into two A5 pages (top and bottom)
                var left = 0; var bottom = 0; var width = rect.GetWidth(); var height = rect.GetHeight();
                // Create two new pdfs from cropbox
                for (int part = 0; part < 2; part++)
                {
                    var destFileName = Path.Combine(outFolder, $"tmp_{i}_{part}.pdf");
                    using var writer = new iText.Kernel.Pdf.PdfWriter(destFileName);
                    using var newDoc = new iText.Kernel.Pdf.PdfDocument(writer);
                    var newPage = newDoc.AddNewPage(new iText.Kernel.Geom.PageSize(width, height / 2));
                    // copy content with transformation
                    page.CopyAsFormXObject(newDoc).GetPdfObject();
                    var canvas = new iText.Kernel.Pdf.Canvas.PdfCanvas(newPage);
                    var xobj = page.CopyAsFormXObject(newDoc);
                    // translate Y to show upper or lower half
                    if (part == 0)
                        canvas.AddXObject(xobj, 0, -height / 2);
                    else
                        canvas.AddXObject(xobj, 0, 0);
                    newDoc.Close();
                    // Extract text from the generated file
                    string ec = ExtractEcNo(destFileName);
                    if (string.IsNullOrEmpty(ec)) ec = Path.GetFileNameWithoutExtension(destFileName);
                    var finalName = Path.Combine(outFolder, ec + ".pdf");
                    try
                    {
                        // If final exists, overwrite it
                        if (File.Exists(finalName)) File.Delete(finalName);
                        File.Move(destFileName, finalName);
                    }
                    catch
                    {
                        // fallback: try copy-overwrite
                        try
                        {
                            File.Copy(destFileName, finalName, true);
                            if (File.Exists(destFileName)) File.Delete(destFileName);
                        }
                        catch { }
                    }
                }
            }
        }

        private void RefreshList(string outDir)
        {
            if (string.IsNullOrEmpty(outDir) || !Directory.Exists(outDir)) return;
            this.lstFiles.Items.Clear();
            foreach (var f in Directory.GetFiles(outDir, "*.pdf")) this.lstFiles.Items.Add(Path.GetFileName(f), true);
        }

        private string ExtractEcNo(string pdfFile)
        {
            try
            {
                using var reader = new iText.Kernel.Pdf.PdfReader(pdfFile);
                using var doc = new iText.Kernel.Pdf.PdfDocument(reader);
                var strategy = new iText.Kernel.Pdf.Canvas.Parser.Listener.SimpleTextExtractionStrategy();
                var text = new System.Text.StringBuilder();
                for (int i = 1; i <= doc.GetNumberOfPages(); i++)
                {
                    var p = iText.Kernel.Pdf.Canvas.Parser.PdfTextExtractor.GetTextFromPage(doc.GetPage(i), strategy);
                    text.AppendLine(p);
                }
                var m = System.Text.RegularExpressions.Regex.Match(text.ToString(), "訂單編號:([A-Za-z0-9_-]+)");
                if (m.Success) return m.Groups[1].Value;
            }
            catch { }
            return string.Empty;
        }

        private void lstMissing_KeyDown(object sender, KeyEventArgs e)
        {
            copyToClipboard(e);
        }

        private void copyToClipboard(KeyEventArgs e)
        {

            if (e.Control)
            {
                if (e.KeyCode == Keys.A)
                {
                    for (int i = 0; i < lstMissing.Items.Count; i++)
                        lstMissing.SetSelected(i, true);
                }

                if (e.KeyCode == Keys.C)
                {
                    var selectedText = string.Join(Environment.NewLine, lstMissing.SelectedItems.Cast<object>());
                    Clipboard.SetText(selectedText);
                }

            }
        }


    }
}
