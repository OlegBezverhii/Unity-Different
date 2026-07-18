using System;
using System.CodeDom.Compiler;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Text;
using System.Timers;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Ribbon;
using System.Windows.Input;
using System.Windows.Markup;
using System.Xml;
using ICSharpCode.AvalonEdit;
using ICSharpCode.AvalonEdit.Highlighting;
using ICSharpCode.AvalonEdit.Highlighting.Xshd;
using Microsoft.Win32;

namespace UnityDiff
{
	// Token: 0x02000011 RID: 17
	public partial class MainWindow : RibbonWindow
	{
		// Token: 0x0600006A RID: 106 RVA: 0x00003BF4 File Offset: 0x00001DF4
		public MainWindow()
		{
			this.InitializeComponent();
			this.CompareButton.Command = Model.Instance.CompareCommand;
			base.DataContext = Model.Instance;
			Model.Instance.parent = this;
			using (Stream s = File.OpenRead("Resources/st.xshd"))
			{
				using (XmlTextReader reader = new XmlTextReader(s))
				{
					this.oldDocument.SyntaxHighlighting = HighlightingLoader.Load(reader, HighlightingManager.Instance);
				}
			}
			using (Stream s2 = File.OpenRead("Resources/st.xshd"))
			{
				using (XmlTextReader reader2 = new XmlTextReader(s2))
				{
					this.newDocument.SyntaxHighlighting = HighlightingLoader.Load(reader2, HighlightingManager.Instance);
				}
			}
			this.oldDocument.PreviewMouseWheel += this.OldDocument_MouseWheel;
			this.newDocument.PreviewMouseWheel += this.NewDocument_PreviewMouseWheel;
			this.offsetTimer = new Timer(10.0);
			this.offsetTimer.Enabled = false;
			this.offsetTimer.Elapsed += this.OffsetTimer_Elapsed;
			this.offsetTimer.AutoReset = false;
			this.offsetTimer2 = new Timer(10.0);
			this.offsetTimer2.Enabled = false;
			this.offsetTimer2.Elapsed += this.OffsetTimer2_Elapsed;
			this.offsetTimer2.AutoReset = false;
		}

		// Token: 0x0600006B RID: 107 RVA: 0x00003D9C File Offset: 0x00001F9C
		private void OldDocument_MouseWheel(object sender, MouseWheelEventArgs e)
		{
			this.offsetTimer.Enabled = true;
		}

		// Token: 0x0600006C RID: 108 RVA: 0x00003DAA File Offset: 0x00001FAA
		private void NewDocument_PreviewMouseWheel(object sender, MouseWheelEventArgs e)
		{
			this.offsetTimer2.Enabled = true;
		}

		// Token: 0x0600006D RID: 109 RVA: 0x00003DB8 File Offset: 0x00001FB8
		private void OffsetTimer_Elapsed(object sender, ElapsedEventArgs e)
		{
			base.Dispatcher.BeginInvoke(new MainWindow.TimerDelegate(this.TimerMethod1), Array.Empty<object>());
		}

		// Token: 0x0600006E RID: 110 RVA: 0x00003DD7 File Offset: 0x00001FD7
		private void TimerMethod1()
		{
			this.newDocument.ScrollToVerticalOffset(this.oldDocument.VerticalOffset);
		}

		// Token: 0x0600006F RID: 111 RVA: 0x00003DEF File Offset: 0x00001FEF
		private void TimerMethod2()
		{
			this.oldDocument.ScrollToVerticalOffset(this.newDocument.VerticalOffset);
		}

		// Token: 0x06000070 RID: 112 RVA: 0x00003E07 File Offset: 0x00002007
		private void OffsetTimer2_Elapsed(object sender, ElapsedEventArgs e)
		{
			base.Dispatcher.BeginInvoke(new MainWindow.TimerDelegate(this.TimerMethod2), Array.Empty<object>());
		}

		// Token: 0x06000071 RID: 113 RVA: 0x00003E28 File Offset: 0x00002028
		private void projectTree_SelectedItemChanged(object sender, RoutedPropertyChangedEventArgs<object> e)
		{
			try
			{
				var item = e.NewValue as BaseReportElement;
				this.oldDocument.Text = item.OldDocument;
				this.newDocument.Text = item.NewDocument;

				bool isIO = item != null && item.SupportsIOTable;
				this.IOTableButton.IsEnabled = isIO && Model.Instance.HasComparison;
				if (!isIO)
				{
					this.IOTableButton.IsChecked = false;
				}
				else if (this.IOTableButton.IsChecked == true)
				{
					this.PopulateIOTable(item.Tag);
				}

				bool hasDiff = item != null && item.Status == ElementCompareStatus.Changed;
				this.PrevChangeButton.IsEnabled = hasDiff;
				this.NextChangeButton.IsEnabled = hasDiff;
			}
			catch
			{
				this.IOTableButton.IsEnabled = false;
				this.PrevChangeButton.IsEnabled = false;
				this.NextChangeButton.IsEnabled = false;
			}
		}

		private void ExitMenuItem_Click(object sender, RoutedEventArgs e)
		{
			Application.Current.Shutdown();
		}

		private void PrevChangeButton_Click(object sender, RoutedEventArgs e)
		{
			this.ScrollToChange(-1);
		}

		private void NextChangeButton_Click(object sender, RoutedEventArgs e)
		{
			this.ScrollToChange(1);
		}

		private void ScrollToChange(int direction)
		{
			try
			{
				string text = this.oldDocument.Text;
				if (string.IsNullOrEmpty(text)) return;

				var lines = text.Split(new[] { '\n' }, StringSplitOptions.None);

				int currentTopLine = 1;
				try
				{
					var topLine = this.oldDocument.TextArea.TextView.GetDocumentLineByVisualTop(
						this.oldDocument.VerticalOffset);
					if (topLine != null) currentTopLine = topLine.LineNumber;
				}
				catch { }

				int searchFrom = direction > 0
					? currentTopLine
					: currentTopLine - 1;

				for (int i = searchFrom; i >= 0 && i < lines.Length; i += direction)
				{
					if (direction > 0 && i <= currentTopLine) continue;
					if (direction < 0 && i >= currentTopLine) continue;

					string line = lines[i];
					if (line.StartsWith("--") || line.StartsWith("++"))
					{
						this.oldDocument.ScrollToLine(i + 1);
						return;
					}
				}
			}
			catch { }
		}

		private void IOTable_LoadingRow(object sender, DataGridRowEventArgs e)
		{
			var row = e.Row.DataContext as IOSLineRow;
			if (row != null)
			{
				switch (row.Status)
				{
					case ElementCompareStatus.Added:
						e.Row.Background = new System.Windows.Media.SolidColorBrush(System.Windows.Media.Color.FromRgb(0x7B, 0xF1, 0xA6));
						break;
					case ElementCompareStatus.Removed:
						e.Row.Background = new System.Windows.Media.SolidColorBrush(System.Windows.Media.Color.FromRgb(0xF1, 0x86, 0x7B));
						break;
					case ElementCompareStatus.Changed:
						e.Row.Background = new System.Windows.Media.SolidColorBrush(System.Windows.Media.Color.FromRgb(0xF5, 0xF5, 0x65));
						break;
				}
			}
		}

		private void IOTableButton_Checked(object sender, RoutedEventArgs e)
		{
			try
			{
				var item = this.projectTree.SelectedItem as BaseReportElement;
				string ethName = item?.Tag;
				if (string.IsNullOrEmpty(ethName)) return;
				this.PopulateIOTable(ethName);
			}
			catch
			{
				this.IOTableButton.IsChecked = false;
			}
		}

		private void IOTableButton_Unchecked(object sender, RoutedEventArgs e)
		{
			oldDocument.Visibility = Visibility.Visible;
			newDocument.Visibility = Visibility.Visible;
			IOTable.Visibility = Visibility.Collapsed;
		}

		private void PopulateIOTable(string ethName)
		{
			if (string.IsNullOrEmpty(ethName)) return;

			var oldRows = UnityFiles.ConfigDumper.ParseIOScanning(Model.Instance.OldFile.RawXml, ethName);
			var newRows = UnityFiles.ConfigDumper.ParseIOScanning(Model.Instance.NewFile.RawXml, ethName);

			var merged = new System.Collections.ObjectModel.ObservableCollection<IOSLineRow>();

			var newByKey = new System.Collections.Generic.Dictionary<string, int>();
			for (int i = 0; i < newRows.Count; i++)
			{
				string k = newRows[i].IP + "|" + newRows[i].RDMaster + "|" + newRows[i].WRMaster;
				if (!newByKey.ContainsKey(k))
					newByKey[k] = i;
			}

			foreach (var oldRow in oldRows)
			{
				string key = oldRow.IP + "|" + oldRow.RDMaster + "|" + oldRow.WRMaster;
				if (newByKey.TryGetValue(key, out int matchIdx))
				{
					newByKey.Remove(key);
					var match = newRows[matchIdx];
					bool changed = oldRow.Description != match.Description
						|| oldRow.RDMaster != match.RDMaster
						|| oldRow.RDCount != match.RDCount
						|| oldRow.WRMaster != match.WRMaster
						|| oldRow.WRCount != match.WRCount
						|| oldRow.HealthTimeOut != match.HealthTimeOut
						|| oldRow.RepRate != match.RepRate;
					merged.Add(new IOSLineRow
					{
						IP = oldRow.IP,
						Description = changed ? oldRow.Description + " → " + match.Description : match.Description,
						RDMaster = changed ? oldRow.RDMaster + " → " + match.RDMaster : match.RDMaster,
						RDCount = changed ? oldRow.RDCount + " → " + match.RDCount : match.RDCount,
						WRMaster = changed ? oldRow.WRMaster + " → " + match.WRMaster : match.WRMaster,
						WRCount = changed ? oldRow.WRCount + " → " + match.WRCount : match.WRCount,
						HealthTimeOut = changed ? oldRow.HealthTimeOut + " → " + match.HealthTimeOut : match.HealthTimeOut,
						RepRate = changed ? oldRow.RepRate + " → " + match.RepRate : match.RepRate,
						Status = changed ? ElementCompareStatus.Changed : ElementCompareStatus.NoChanges
					});
				}
				else
				{
					oldRow.Status = ElementCompareStatus.Removed;
					merged.Add(oldRow);
				}
			}

			foreach (var kv in newByKey)
			{
				newRows[kv.Value].Status = ElementCompareStatus.Added;
				merged.Add(newRows[kv.Value]);
			}

			IOTable.ItemsSource = merged;
			oldDocument.Visibility = Visibility.Collapsed;
			newDocument.Visibility = Visibility.Collapsed;
			IOTable.Visibility = Visibility.Visible;
		}

		private void SaveDiffButton_Click(object sender, RoutedEventArgs e)
		{
			this.SaveReport(false);
		}

		private void SaveFullButton_Click(object sender, RoutedEventArgs e)
		{
			this.SaveReport(true);
		}

		private void SaveReport(bool includeUnchanged)
		{
			try
			{
				SaveFileDialog dialog = new SaveFileDialog();
				dialog.Filter = "HTML файлы(*.html)|*.html";
				dialog.Title = "Сохранить отчёт";
				dialog.FileName = includeUnchanged ? "report-full.html" : "report-diff.html";
				if (dialog.ShowDialog() != true) return;

				ObservableCollection<BaseReportElement> items = Model.Instance.ReportItems;
				StringBuilder sb = new StringBuilder();
				sb.AppendLine("<!DOCTYPE html><html><head><meta charset=\"UTF-8\">");
				sb.AppendLine("<style>");
				sb.AppendLine("body { font-family: Consolas, monospace; font-size: 12px; margin: 10px; }");
				sb.AppendLine(".added { background-color: #7BF1A6; }");
				sb.AppendLine(".removed { background-color: #F1867B; }");
				sb.AppendLine(".changed { background-color: #F5F565; }");
				sb.AppendLine("h2, h3, h4 { border-bottom: 1px solid #ccc; margin: 8px 0 4px 0; }");
				sb.AppendLine(".diff-table { width: 100%; border-collapse: collapse; table-layout: fixed; }");
				sb.AppendLine(".diff-table td { width: 50%; vertical-align: top; padding: 0; }");
				sb.AppendLine(".diff-line { white-space: pre-wrap; word-break: break-all; margin: 0; padding: 1px 4px; font-size: 11px; min-height: 16px; }");
				sb.AppendLine(".diff-line.old-del { background-color: #F1867B; }");
				sb.AppendLine(".diff-line.old-norm { }");
				sb.AppendLine(".diff-line.new-add { background-color: #7BF1A6; }");
				sb.AppendLine(".diff-line.new-norm { }");
				sb.AppendLine(".empty { background-color: #eee; }");
				sb.AppendLine("</style></head><body>");
				sb.AppendFormat("<h1>Отчёт сравнения: {0} vs {1}</h1>", 
					Model.Instance.filenameOld, Model.Instance.filenameNew);
				sb.AppendFormat("<p>Дата: {0}</p>", DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"));

				foreach (var item in items)
				{
					this.AppendReportItem(sb, item, includeUnchanged, 2);
				}

				sb.AppendLine("</body></html>");
				File.WriteAllText(dialog.FileName, sb.ToString());
				MessageBox.Show("Отчёт сохранён: " + dialog.FileName, "Готово", 
					MessageBoxButton.OK, MessageBoxImage.Information);
			}
			catch (Exception ex)
			{
				MessageBox.Show("Ошибка сохранения: " + ex.Message, "Ошибка",
					MessageBoxButton.OK, MessageBoxImage.Error);
			}
		}

		private void AppendReportItem(StringBuilder sb, BaseReportElement item, bool includeUnchanged, int level)
		{
			if (item == null) return;
			bool hasContent = !string.IsNullOrEmpty(item.OldDocument) || !string.IsNullOrEmpty(item.NewDocument);

			if (hasContent && !includeUnchanged && item.Status == ElementCompareStatus.NoChanges)
				return;
			if (!hasContent && !includeUnchanged && item.Status == ElementCompareStatus.NoChanges)
			{
				bool anyChildDiff = item.Items != null && item.Items.Any(c => c.Status != ElementCompareStatus.NoChanges);
				if (!anyChildDiff) return;
			}

			if (level <= 3 || hasContent)
			{
				string cssClass = "unchanged";
				string prefix = "";
				switch (item.Status)
				{
					case ElementCompareStatus.Added: cssClass = "added"; prefix = "[+] "; break;
					case ElementCompareStatus.Removed: cssClass = "removed"; prefix = "[-] "; break;
					case ElementCompareStatus.Changed: cssClass = "changed"; prefix = "[*] "; break;
				}
				sb.AppendFormat("<h{0} class=\"{1}\">{2}{3}</h{0}>",
					Math.Min(level, 6), cssClass, prefix, System.Net.WebUtility.HtmlEncode(item.Header ?? ""));
			}

			if (hasContent)
			{
				var oldLines = (item.OldDocument ?? "").Split(new[] { '\n' }, StringSplitOptions.None);
				var newLines = (item.NewDocument ?? "").Split(new[] { '\n' }, StringSplitOptions.None);
				int maxLines = Math.Max(oldLines.Length, newLines.Length);

				sb.Append("<table class=\"diff-table\"><tr>");
				sb.Append("<td>");
				AppendDiffLines(sb, oldLines, maxLines, includeUnchanged, false);
				sb.Append("</td><td>");
				AppendDiffLines(sb, newLines, maxLines, includeUnchanged, true);
				sb.Append("</td></tr></table>");
			}

			if (item.Items != null && item.Items.Count > 0)
			{
				foreach (var child in item.Items)
				{
					this.AppendReportItem(sb, child, includeUnchanged, level + 1);
				}
			}
		}

		private void AppendDiffLines(StringBuilder sb, string[] lines, int totalRows, bool includeUnchanged, bool isNew)
		{
			for (int i = 0; i < totalRows; i++)
			{
				string line = i < lines.Length ? lines[i] : null;

				if (line == null) continue;

				bool isRemoved = line.StartsWith("--");
				bool isAdded = line.StartsWith("++");

				if (isRemoved)
				{
					if (isNew) continue;
					line = line.Substring(2);
					sb.AppendFormat("<div class=\"diff-line old-del\">{0}</div>",
						System.Net.WebUtility.HtmlEncode(line));
				}
				else if (isAdded)
				{
					if (!isNew) continue;
					line = line.Substring(2);
					sb.AppendFormat("<div class=\"diff-line new-add\">{0}</div>",
						System.Net.WebUtility.HtmlEncode(line));
				}
				else if (includeUnchanged)
				{
					sb.AppendFormat("<div class=\"diff-line old-norm\">{0}</div>",
						System.Net.WebUtility.HtmlEncode(line));
				}
			}
		}

		// Token: 0x04000039 RID: 57
		private Timer offsetTimer;

		// Token: 0x0400003A RID: 58
		private Timer offsetTimer2;

		// Token: 0x02000031 RID: 49
		// (Invoke) Token: 0x0600013A RID: 314
		private delegate void TimerDelegate();
	}
}
