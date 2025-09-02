using System;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MMUpdater
{
    public partial class Main : Form
    {
        private const string LineToAppend = "MachineVC:Unchecked";
        private const string BackupFolderName = "Backup MM Files";

        public Main()
        {
            InitializeComponent();
            this.Text = "MM File Updater";

            // Ensure we do not scan our backup folder
            if (string.IsNullOrWhiteSpace(txtExcludePatterns.Text))
                txtExcludePatterns.Text = BackupFolderName;
            else if (!txtExcludePatterns.Text.Contains(BackupFolderName, StringComparison.OrdinalIgnoreCase))
                txtExcludePatterns.Text += (txtExcludePatterns.Text.EndsWith(",") ? "" : ",") + BackupFolderName;
        }

        private void btnBrowse_Click(object sender, EventArgs e)
        {
            using var dlg = new FolderBrowserDialog
            {
                Description = "Select the root folder containing .mm files"
            };
            if (dlg.ShowDialog(this) == DialogResult.OK)
            {
                txtFolder.Text = dlg.SelectedPath;
            }
        }

        private async void btnRun_Click(object sender, EventArgs e)
        {
            var root = txtFolder.Text.Trim();
            if (string.IsNullOrWhiteSpace(root) || !Directory.Exists(root))
            {
                MessageBox.Show(this, "Please select a valid folder.", this.Text,
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var exclude = ParsePatterns(txtExcludePatterns.Text);
            bool dryRun = chkDryRun.Checked;

            // Where backups will live (plain .mm copies)
            string backupRoot = Path.Combine(root, BackupFolderName);
            if (chkBackup.Checked && !dryRun)
                Directory.CreateDirectory(backupRoot);

            ToggleUi(false);
            txtLog.Clear();
            lblStatus.Text = "Scanning...";
            progressBar.Visible = true;
            progressBar.Value = 0;

            try
            {
                var searchOption = chkRecurse.Checked ? SearchOption.AllDirectories : SearchOption.TopDirectoryOnly;
                var all = Directory.EnumerateFiles(root, "*.mm", searchOption).ToArray();

                // Exclude by patterns and always exclude our backup folder
                var files = all
                    .Where(p => !IsInBackups(p, root))
                    .Where(p => !IsExcluded(p, root, exclude))
                    .ToArray();

                progressBar.Maximum = Math.Max(1, files.Length);
                Log($"Found {files.Length} .mm file(s).");
                if (exclude.Length > 0) Log("Excluding patterns: " + string.Join(", ", exclude));
                Log($"Backups will be written to: {backupRoot}");

                int changed = 0, skipped = 0, failed = 0;

                await Task.Run(() =>
                {
                    for (int i = 0; i < files.Length; i++)
                    {
                        string path = files[i];
                        try
                        {
                            AppendMarkerIfNeeded(path, root, backupRoot, chkBackup.Checked, dryRun,
                                out bool wasChanged, out string note);
                            if (wasChanged) changed++; else skipped++;

                            LogThreadSafe($"{note}  [{i + 1}/{files.Length}] {path}");
                        }
                        catch (Exception ex)
                        {
                            failed++;
                            LogThreadSafe($"ERROR: {path}\r\n    {ex.Message}");
                        }

                        BeginInvoke(new Action(() =>
                        {
                            if (progressBar.Value < progressBar.Maximum)
                                progressBar.Value++;
                        }));
                    }
                });

                lblStatus.Text = $"Done. Changed: {changed}, Skipped: {skipped}, Failed: {failed}.";
                Log($"Summary: Changed={changed}, Skipped={skipped}, Failed={failed}");
                if (dryRun) Log("Dry run mode was ON (no files were modified).");
            }
            finally
            {
                progressBar.Visible = false;
                ToggleUi(true);
            }
        }

        private static string[] ParsePatterns(string raw)
        {
            return (raw ?? string.Empty)
                .Split(new[] { ',', ';', '\n' }, StringSplitOptions.RemoveEmptyEntries)
                .Select(s => s.Trim())
                .Where(s => s.Length > 0)
                .ToArray();
        }

        private static bool IsInBackups(string fullPath, string root)
        {
            // If the relative path starts with "Backup MM Files\"
            var rel = Path.GetRelativePath(root, fullPath)
                          .Replace(Path.AltDirectorySeparatorChar, Path.DirectorySeparatorChar);
            var prefix = BackupFolderName + Path.DirectorySeparatorChar;
            return rel.StartsWith(prefix, StringComparison.OrdinalIgnoreCase);
        }

        private static bool IsExcluded(string fullPath, string root, string[] patterns)
        {
            if (patterns == null || patterns.Length == 0) return false;

            string rel = Path.GetRelativePath(root, fullPath)
                              .Replace(Path.AltDirectorySeparatorChar, Path.DirectorySeparatorChar);

            foreach (var p in patterns)
            {
                if (rel.IndexOf(p, StringComparison.OrdinalIgnoreCase) >= 0)
                    return true;
            }
            return false;
        }

        private void ToggleUi(bool enabled)
        {
            btnBrowse.Enabled = enabled;
            btnRun.Enabled = enabled;
            chkRecurse.Enabled = enabled;
            chkBackup.Enabled = enabled;
            chkDryRun.Enabled = enabled;
            txtExcludePatterns.Enabled = enabled;
        }

        private void Log(string text)
        {
            txtLog.AppendText(text + (text.EndsWith("\r\n") ? "" : "\r\n"));
        }
        private void LogThreadSafe(string text)
        {
            if (InvokeRequired) BeginInvoke(new Action<string>(Log), text);
            else Log(text);
        }

        /// <summary>
        /// Appends the marker unless already the last non-empty line.
        /// Writes plain .mm backups under backupRoot mirroring the original tree.
        /// Respects newline style; supports dry-run.
        /// </summary>
        private static void AppendMarkerIfNeeded(
            string sourcePath,
            string root,
            string backupRoot,
            bool createBackup,
            bool dryRun,
            out bool changed,
            out string note)
        {
            changed = false;
            note = "Skipped";

            byte[] bytes = File.ReadAllBytes(sourcePath);
            var enc = DetectEncoding(bytes);
            string text = enc.GetString(bytes);

            string newline = text.Contains("\r\n") ? "\r\n" : "\n";
            string lastNonEmpty = GetLastNonEmptyLine(text);

            if (string.Equals(lastNonEmpty, LineToAppend, StringComparison.Ordinal))
            {
                note = "No change (already present at end)";
                return;
            }

            // Would change
            if (dryRun)
            {
                changed = true;
                note = "DRY RUN: would append";
                return;
            }

            // Build append payload
            bool needsLeadingNewline =
                !(text.EndsWith("\r\n", StringComparison.Ordinal) || text.EndsWith("\n", StringComparison.Ordinal));
            string toAppend = (needsLeadingNewline ? newline : "") + LineToAppend + newline;

            // Backup (plain .mm into "<root>\Backup MM Files\..."):
            if (createBackup)
            {
                string bakPath = BuildBackupPath(sourcePath, root, backupRoot);
                var bakDir = Path.GetDirectoryName(bakPath);
                if (!string.IsNullOrEmpty(bakDir))
                    Directory.CreateDirectory(bakDir);
                File.Copy(sourcePath, bakPath, overwrite: true);
            }

            // Append to the original file
            using var fs = new FileStream(sourcePath, FileMode.Append, FileAccess.Write, FileShare.Read);
            using var writer = new StreamWriter(fs, GetNoBomVariant(enc));
            writer.Write(toAppend);

            changed = true;
            note = "Appended";
        }

        private static string BuildBackupPath(string sourcePath, string root, string backupRoot)
        {
            // Mirror the relative path under "Backup MM Files" and keep the original filename/ext
            string rel = Path.GetRelativePath(root, sourcePath)
                            .Replace(Path.AltDirectorySeparatorChar, Path.DirectorySeparatorChar);
            return Path.Combine(backupRoot, rel);
        }

        private static string GetLastNonEmptyLine(string text)
        {
            string trimmed = text.TrimEnd('\r', '\n');
            if (trimmed.Length == 0) return string.Empty;

            var lines = trimmed.Replace("\r\n", "\n").Split('\n');
            for (int i = lines.Length - 1; i >= 0; i--)
                if (!string.IsNullOrWhiteSpace(lines[i])) return lines[i];

            return string.Empty;
        }

        // BOM-aware encoding detect (ASCII-only literals to avoid save prompts)
        private static Encoding DetectEncoding(byte[] bytes)
        {
            if (bytes.Length >= 3 &&
                bytes[0] == 0xEF && bytes[1] == 0xBB && bytes[2] == 0xBF) return new UTF8Encoding(true);
            if (bytes.Length >= 2)
            {
                if (bytes[0] == 0xFF && bytes[1] == 0xFE) return new UnicodeEncoding(false, true);  // UTF-16 LE BOM
                if (bytes[0] == 0xFE && bytes[1] == 0xFF) return new UnicodeEncoding(true, true);   // UTF-16 BE BOM
            }
            if (bytes.Length >= 4)
            {
                if (bytes[0] == 0xFF && bytes[1] == 0xFE && bytes[2] == 0x00 && bytes[3] == 0x00) return new UTF32Encoding(false, true);
                if (bytes[0] == 0x00 && bytes[1] == 0x00 && bytes[2] == 0xFE && bytes[3] == 0xFF) return new UTF32Encoding(true, true);
            }
            return new UTF8Encoding(false); // no BOM -> UTF-8
        }

        private static Encoding GetNoBomVariant(Encoding enc)
        {
            if (enc is UTF8Encoding) return new UTF8Encoding(false);
            if (enc.CodePage == Encoding.Unicode.CodePage) return new UnicodeEncoding(false, false);
            if (enc.CodePage == Encoding.BigEndianUnicode.CodePage) return new UnicodeEncoding(true, false);
            if (enc.CodePage == 12000) return new UTF32Encoding(false, false);
            if (enc.CodePage == 12001) return new UTF32Encoding(true, false);
            return enc;
        }
    }
}
