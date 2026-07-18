using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Windows;
using System.Windows.Input;
using System.Xml.Linq;
using System.Xml.Serialization;
using Microsoft.Win32;
using TC = TextCompare.TextCompare;
using UnityDiff.UnityFiles;

namespace UnityDiff
{
	// Token: 0x02000007 RID: 7
	internal class CompareCmd : ICommand
	{
		// Token: 0x14000001 RID: 1
		// (add) Token: 0x06000014 RID: 20 RVA: 0x00002724 File Offset: 0x00000924
		// (remove) Token: 0x06000015 RID: 21 RVA: 0x0000275C File Offset: 0x0000095C
		public event EventHandler CanExecuteChanged;

		// Token: 0x06000016 RID: 22 RVA: 0x00002791 File Offset: 0x00000991
		public bool CanExecute(object parameter)
		{
			return true;
		}

		// Token: 0x06000017 RID: 23 RVA: 0x00002794 File Offset: 0x00000994
		public void Execute(object parameter)
		{
			Model.Instance.OldFile = this.OpenFile("Открыть старый проект");
			Model.Instance.NewFile = this.OpenFile("Открыть новый проект");
			if (Model.Instance.OldFile != null && Model.Instance.NewFile != null)
			{
				Model.Instance.filenameOld = Model.Instance.OldFile.filename;
				Model.Instance.filenameNew = Model.Instance.NewFile.filename;
				Model.Instance.ReportItems.Clear();
				this.dialog = new ProgressDialog(this.progressModel);
				this.dialog.Show();
				BackgroundWorker backgroundWorker = new BackgroundWorker();
				backgroundWorker.ProgressChanged += this.BackgroundWorker_ProgressChanged;
				backgroundWorker.RunWorkerCompleted += this.BackgroundWorker_RunWorkerCompleted;
				backgroundWorker.DoWork += this.BackgroundWorker_DoWork;
				backgroundWorker.WorkerReportsProgress = true;
				backgroundWorker.RunWorkerAsync();
			}
		}

		// Token: 0x06000018 RID: 24 RVA: 0x00002890 File Offset: 0x00000A90
		private void BackgroundWorker_DoWork(object sender, DoWorkEventArgs e)
		{
			BackgroundWorker worker = sender as BackgroundWorker;
			try
			{
				worker.ReportProgress(5, new StatusReport(5, 0, "Анализ конфигурации ПЛК", ""));
				Model.Instance.AddReportItem(this.CompareConfig("Параметры связи",
					ConfigDumper.DumpCommParameters(Model.Instance.OldFile.RawXml),
					ConfigDumper.DumpCommParameters(Model.Instance.NewFile.RawXml)));
				Model.Instance.AddReportItem(this.CompareConfig("Конфигурация ПЛК",
					ConfigDumper.DumpPLCConfig(Model.Instance.OldFile.RawXml),
					ConfigDumper.DumpPLCConfig(Model.Instance.NewFile.RawXml)));
				Model.Instance.AddReportItem(this.CompareNetworkTree(
					Model.Instance.OldFile.RawXml,
					Model.Instance.NewFile.RawXml));
				Model.Instance.AddReportItem(this.CompareConfig("Конфигурация задач",
					ConfigDumper.DumpLogicConf(Model.Instance.OldFile.RawXml),
					ConfigDumper.DumpLogicConf(Model.Instance.NewFile.RawXml)));

				worker.ReportProgress(33, new StatusReport(33, 0, "Анализ блоков FB", ""));
				Model.Instance.AddReportItem(this.CompareFBTypes(sender, Model.Instance.OldFile.FBSource, Model.Instance.NewFile.FBSource));
				Model.Instance.AddReportItem(this.CompareConfig("Определяемые типы (DDT)",
					ConfigDumper.DumpDDTSources(Model.Instance.OldFile.RawXml),
					ConfigDumper.DumpDDTSources(Model.Instance.NewFile.RawXml)));
				Model.Instance.AddReportItem(this.CompareConfig("EFB блоки",
					ConfigDumper.DumpEFBSources(Model.Instance.OldFile.RawXml),
					ConfigDumper.DumpEFBSources(Model.Instance.NewFile.RawXml)));
				worker.ReportProgress(66, new StatusReport(66, 0, "Анализ секций", ""));
				Model.Instance.AddReportItem(this.CompareProgram(sender, Model.Instance.OldFile.program, Model.Instance.NewFile.program));
				worker.ReportProgress(80, new StatusReport(80, 0, "Анализ таблицы переменных", ""));
				Model.Instance.AddReportItem(this.CompareVariables(sender, Model.Instance.OldFile.variables, Model.Instance.NewFile.variables));
				worker.ReportProgress(100);
			}
			catch (Exception)
			{
			}
		}

		// Token: 0x06000019 RID: 25 RVA: 0x00002968 File Offset: 0x00000B68
		private void BackgroundWorker_RunWorkerCompleted(object sender, RunWorkerCompletedEventArgs e)
		{
			if (this.dialog != null)
			{
				this.dialog.Close();
			}
		}

		// Token: 0x0600001A RID: 26 RVA: 0x00002980 File Offset: 0x00000B80
		private void BackgroundWorker_ProgressChanged(object sender, ProgressChangedEventArgs e)
		{
			Model.Instance.StatusProgress = e.ProgressPercentage;
			StatusReport stat = e.UserState as StatusReport;
			if (stat != null)
			{
				this.progressModel.FullProgress = stat._processPercent;
				this.progressModel.TaskProgress = stat._taskPercent;
				this.progressModel.TaskStatus = stat._taskStatus;
				this.progressModel.ProgressStatus = stat._processStatus;
			}
		}

		// Token: 0x0600001B RID: 27 RVA: 0x000029F0 File Offset: 0x00000BF0
		public void Invalidate()
		{
			this.CanExecuteChanged(this, new EventArgs());
		}

		// Token: 0x0600001C RID: 28 RVA: 0x00002A04 File Offset: 0x00000C04
		private BaseReportElement CompareFBTypes(object sender, IEnumerable<FBSource> oldFB, IEnumerable<FBSource> newFB)
		{
			BackgroundWorker worker = sender as BackgroundWorker;
			if (newFB != null && newFB.Count<FBSource>() > 0)
			{
				BaseReportElement cmpFB = new BaseReportElement("FB блоки");
				for (int i = 0; i < newFB.Count<FBSource>(); i++)
				{
					FBSource newFBitem = newFB.ElementAt(i);
					int percentage = i * 100 / newFB.Count<FBSource>();
					if (worker != null)
					{
						worker.ReportProgress(33, new StatusReport(33, percentage, "Анализ блоков FB", newFBitem.nameOfFBType));
					}
					IEnumerable<FBSource> findResult = from other in oldFB
					where other.nameOfFBType == newFBitem.nameOfFBType
					select other;
					BaseReportElement cmpFBitem = null;
					if (findResult.Count<FBSource>() > 0)
					{
						FBSource oldFBitem = findResult.ElementAt(0);
						cmpFBitem = new BaseReportElement(newFBitem.nameOfFBType);
						BaseReportElement temp = this.CompareVariables(null, oldFBitem.inOutParameters, newFBitem.inOutParameters);
						if (temp.Status != ElementCompareStatus.NoChanges)
						{
							cmpFBitem.Status = ElementCompareStatus.Changed;
						}
						temp.Header = "InOut переменные";
						cmpFBitem.Items.Add(temp);
						temp = this.CompareVariables(null, oldFBitem.inputParameters, newFBitem.inputParameters);
						if (temp.Status != ElementCompareStatus.NoChanges)
						{
							cmpFBitem.Status = ElementCompareStatus.Changed;
						}
						temp.Header = "input переменные";
						cmpFBitem.Items.Add(temp);
						temp = this.CompareVariables(null, oldFBitem.outputParameters, newFBitem.outputParameters);
						if (temp.Status != ElementCompareStatus.NoChanges)
						{
							cmpFBitem.Status = ElementCompareStatus.Changed;
						}
						temp.Header = "output переменные";
						cmpFBitem.Items.Add(temp);
						temp = this.CompareVariables(null, oldFBitem.publicLocalVariables, newFBitem.publicLocalVariables);
						if (temp.Status != ElementCompareStatus.NoChanges)
						{
							cmpFBitem.Status = ElementCompareStatus.Changed;
						}
						temp.Header = "public переменные";
						cmpFBitem.Items.Add(temp);
						temp = this.CompareVariables(null, oldFBitem.privateLocalVariables, newFBitem.privateLocalVariables);
						if (temp.Status != ElementCompareStatus.NoChanges)
						{
							cmpFBitem.Status = ElementCompareStatus.Changed;
						}
						temp.Header = "private переменные";
						cmpFBitem.Items.Add(temp);
						BaseReportElement fbSectionsCompare = this.CompareProgram(null, oldFBitem.FBProgram, newFBitem.FBProgram);
						if (fbSectionsCompare.Status != ElementCompareStatus.NoChanges)
						{
							cmpFBitem.Status = ElementCompareStatus.Changed;
						}
						cmpFBitem.Items.Add(fbSectionsCompare);
						if (cmpFBitem != null)
						{
							cmpFB.Items.Add(cmpFBitem);
							if (cmpFBitem.Status != ElementCompareStatus.NoChanges)
							{
								cmpFB.Status = ElementCompareStatus.Changed;
							}
						}
					}
					else
					{
						cmpFB.Status = ElementCompareStatus.Changed;
						cmpFBitem = new BaseReportElement();
						cmpFBitem.Header = newFBitem.nameOfFBType;
						cmpFBitem.Status = ElementCompareStatus.Added;
						BaseReportElement temp = new BaseReportElement();
						temp.Header = "InOut переменные";
						temp.NewDocument = this.GetVariablesList(newFBitem.inOutParameters);
						cmpFBitem.Items.Add(temp);
						temp = new BaseReportElement();
						temp.Header = "input переменные";
						temp.NewDocument = this.GetVariablesList(newFBitem.inputParameters);
						cmpFBitem.Items.Add(temp);
						temp = new BaseReportElement();
						temp.Header = "output переменные";
						temp.NewDocument = this.GetVariablesList(newFBitem.outputParameters);
						cmpFBitem.Items.Add(temp);
						temp = new BaseReportElement();
						temp.Header = "public переменные";
						temp.NewDocument = this.GetVariablesList(newFBitem.publicLocalVariables);
						cmpFBitem.Items.Add(temp);
						temp = new BaseReportElement();
						temp.Header = "private переменные";
						temp.NewDocument = this.GetVariablesList(newFBitem.privateLocalVariables);
						cmpFBitem.Items.Add(temp);
						temp = new BaseReportElement();
						temp.Header = "Секции";
						foreach (BaseUnityProgram prg in newFBitem.FBProgram)
						{
							BaseReportElement sectionReport = new BaseReportElement(prg.GetName());
							sectionReport.NewDocument = prg.STSource;
							temp.Items.Add(sectionReport);
						}
						cmpFBitem.Items.Add(temp);
						cmpFB.Items.Add(cmpFBitem);
					}
				}
				IEnumerable<FBSource> deletedFBlist = oldFB.Except(newFB, new CompareCmd.FBEqualityComparer());
				if (deletedFBlist != null && deletedFBlist.Count<FBSource>() > 0)
				{
					foreach (FBSource deletedFBitem in deletedFBlist)
					{
						cmpFB.Status = ElementCompareStatus.Changed;
						BaseReportElement cmpFBitem2 = new BaseReportElement();
						cmpFBitem2.Header = deletedFBitem.nameOfFBType;
						cmpFBitem2.Status = ElementCompareStatus.Removed;
						BaseReportElement temp2 = new BaseReportElement();
						temp2.Header = "InOut переменные";
						temp2.NewDocument = this.GetVariablesList(deletedFBitem.inOutParameters);
						cmpFBitem2.Items.Add(temp2);
						temp2 = new BaseReportElement();
						temp2.Header = "input переменные";
						temp2.NewDocument = this.GetVariablesList(deletedFBitem.inputParameters);
						cmpFBitem2.Items.Add(temp2);
						temp2 = new BaseReportElement();
						temp2.Header = "output переменные";
						temp2.NewDocument = this.GetVariablesList(deletedFBitem.outputParameters);
						cmpFBitem2.Items.Add(temp2);
						temp2 = new BaseReportElement();
						temp2.Header = "public переменные";
						temp2.NewDocument = this.GetVariablesList(deletedFBitem.publicLocalVariables);
						cmpFBitem2.Items.Add(temp2);
						temp2 = new BaseReportElement();
						temp2.Header = "private переменные";
						temp2.NewDocument = this.GetVariablesList(deletedFBitem.privateLocalVariables);
						cmpFBitem2.Items.Add(temp2);
						temp2 = new BaseReportElement();
						temp2.Header = "Секции";
						foreach (BaseUnityProgram prg2 in deletedFBitem.FBProgram)
						{
							BaseReportElement sectionReport2 = new BaseReportElement(prg2.GetName());
							sectionReport2.NewDocument = prg2.STSource;
							temp2.Items.Add(sectionReport2);
						}
						cmpFBitem2.Items.Add(temp2);
						cmpFB.Items.Add(cmpFBitem2);
					}
				}
				return cmpFB;
			}
			return null;
		}

		// Token: 0x0600001D RID: 29 RVA: 0x000030D0 File Offset: 0x000012D0
		private BaseReportElement CompareProgram(object sender, IEnumerable<BaseUnityProgram> oldProgram, IEnumerable<BaseUnityProgram> newProgram)
		{
			BackgroundWorker worker = sender as BackgroundWorker;
			BaseReportElement Sections = new BaseReportElement("Секции");
			if (newProgram != null && newProgram.Count<BaseUnityProgram>() > 0)
			{
				Sections.Items = new ObservableCollection<BaseReportElement>();
				for (int i = 0; i < newProgram.Count<BaseUnityProgram>(); i++)
				{
					BaseUnityProgram prg = newProgram.ElementAt(i);
					int percentage = i * 100 / newProgram.Count<BaseUnityProgram>();
					if (worker != null)
					{
						worker.ReportProgress(66, new StatusReport(66, percentage, "Анализ секций", prg.GetName()));
					}
					BaseReportElement sectionReport = new BaseReportElement(prg.GetName());
					IEnumerable<BaseUnityProgram> findResult = from program in oldProgram
					where program.GetName() == prg.GetName()
					select program;
					if (findResult.Count<BaseUnityProgram>() > 0)
					{
						BaseUnityProgram oldSection = findResult.ElementAt(0);
						if (oldSection != null && oldSection.STSource != null && prg.STSource != null)
						{
							string oldDocument;
							string newDocument;
							if (TC.CompareText(oldSection.STSource, prg.STSource, out oldDocument, out newDocument))
							{
								sectionReport.Status = ElementCompareStatus.Changed;
								Sections.Status = ElementCompareStatus.Changed;
							}
							sectionReport.OldDocument = oldDocument;
							sectionReport.NewDocument = newDocument;
						}
						Sections.Items.Add(sectionReport);
					}
					else
					{
						sectionReport.NewDocument = prg.STSource;
						sectionReport.OldDocument = "";
						sectionReport.Status = ElementCompareStatus.Added;
						Sections.Items.Add(sectionReport);
						Sections.Status = ElementCompareStatus.Changed;
					}
				}
				IEnumerable<BaseUnityProgram> deletedSections = oldProgram.Except(newProgram, new CompareCmd.SectionEqualityComparer());
				if (deletedSections != null && deletedSections.Count<BaseUnityProgram>() > 0)
				{
					foreach (BaseUnityProgram prg2 in deletedSections)
					{
						BaseReportElement deletedSection = new BaseReportElement(prg2.GetName());
						deletedSection.OldDocument = prg2.STSource;
						deletedSection.NewDocument = "";
						deletedSection.Status = ElementCompareStatus.Removed;
						Sections.Items.Add(deletedSection);
						Sections.Status = ElementCompareStatus.Changed;
					}
				}
			}
			return Sections;
		}

		// Token: 0x0600001E RID: 30 RVA: 0x000032E8 File Offset: 0x000014E8
		private BaseReportElement CompareVariables(object sender, IEnumerable<Variables> oldVariables, IEnumerable<Variables> newVariables)
		{
			Model.Instance.NewFile.variables.Sort(new VariableComparer());
			Model.Instance.OldFile.variables.Sort(new VariableComparer());
			string NewFileVariablesList = this.GetVariablesList(newVariables);
			string variablesList = this.GetVariablesList(oldVariables);
			string OldVariablesResult = "";
			string NewVariablesResult = "";
			BaseReportElement VariablesReport = new BaseReportElement("Переменные");
			if (TC.CompareText(variablesList, NewFileVariablesList, out OldVariablesResult, out NewVariablesResult))
			{
				VariablesReport.Status = ElementCompareStatus.Changed;
			}
			VariablesReport.OldDocument = OldVariablesResult;
			VariablesReport.NewDocument = NewVariablesResult;
			return VariablesReport;
		}

		private BaseReportElement CompareNetworkTree(string oldXml, string newXml)
		{
			BaseReportElement networkRoot = new BaseReportElement("Сеть");
			try
			{
				var oldEthNames = ConfigDumper.GetEthernetNames(oldXml);
				var newEthNames = ConfigDumper.GetEthernetNames(newXml);
				var allNames = oldEthNames.Union(newEthNames).OrderBy(n => n).ToList();

				foreach (string ethName in allNames)
				{
					bool inOld = oldEthNames.Contains(ethName);
					bool inNew = newEthNames.Contains(ethName);

					BaseReportElement ethNode = new BaseReportElement(ethName);
					if (!inOld) ethNode.Status = ElementCompareStatus.Added;
					else if (!inNew) ethNode.Status = ElementCompareStatus.Removed;

					string oldEthInfo = inOld ? ConfigDumper.DumpEthernetInfo(oldXml, ethName) : "";
					string newEthInfo = inNew ? ConfigDumper.DumpEthernetInfo(newXml, ethName) : "";
					BaseReportElement ethInfoNode = CompareConfig("Интерфейс", oldEthInfo, newEthInfo);
					if (ethInfoNode.Status != ElementCompareStatus.NoChanges)
						ethNode.Status = ElementCompareStatus.Changed;
					ethNode.Items.Add(ethInfoNode);

					string oldIO = inOld ? ConfigDumper.DumpIOForEthernet(oldXml, ethName) : "";
					string newIO = inNew ? ConfigDumper.DumpIOForEthernet(newXml, ethName) : "";
					BaseReportElement ioNode = CompareConfig("IO линии", oldIO, newIO);
					ioNode.SupportsIOTable = true;
					ioNode.Tag = ethName;
					if (ioNode.Status != ElementCompareStatus.NoChanges)
						ethNode.Status = ElementCompareStatus.Changed;
					ethNode.Items.Add(ioNode);

					string oldMsg = inOld ? ConfigDumper.DumpMessagingForEthernet(oldXml, ethName) : "";
					string newMsg = inNew ? ConfigDumper.DumpMessagingForEthernet(newXml, ethName) : "";
					BaseReportElement msgNode = CompareConfig("Messaging", oldMsg, newMsg);
					if (msgNode.Status != ElementCompareStatus.NoChanges)
						ethNode.Status = ElementCompareStatus.Changed;
					ethNode.Items.Add(msgNode);

					if (ethNode.Status != ElementCompareStatus.NoChanges)
						networkRoot.Status = ElementCompareStatus.Changed;
					networkRoot.Items.Add(ethNode);
				}
			}
			catch { }
			return networkRoot;
		}

		private BaseReportElement CompareConfig(string header, string oldText, string newText)
		{
			BaseReportElement report = new BaseReportElement(header);
			string oldResult = "";
			string newResult = "";
			if (TC.CompareText(oldText, newText, out oldResult, out newResult))
			{
				report.Status = ElementCompareStatus.Changed;
			}
			report.OldDocument = oldResult;
			report.NewDocument = newResult;
			return report;
		}

		// Token: 0x0600001F RID: 31 RVA: 0x00003378 File Offset: 0x00001578
		private string FormatInstanceElement(InstanceElementDesc e)
		{
			if (e.Children != null && e.Children.Count > 0)
			{
				var children = string.Join("; ", e.Children.Select(c => this.FormatInstanceElement(c)));
				return e.name + "={" + children + "}";
			}
			return e.name + "=" + e.Value;
		}

		private List<string> FlattenElements(string varName, List<InstanceElementDesc> items)
		{
			var result = new List<string>();
			foreach (var item in items)
				FlattenElementRecursive(varName, item.name, item, result);
			return result;
		}

		private void FlattenElementRecursive(string varName, string path, InstanceElementDesc e, List<string> result)
		{
			if (e.Children != null && e.Children.Count > 0)
			{
				foreach (var child in e.Children)
					FlattenElementRecursive(varName, path + "." + child.name, child, result);
			}
			else
			{
				result.Add(string.Format("{0}.{1}={2}", varName, path, e.Value));
			}
		}

		private string GetVariablesList(IEnumerable<Variables> varList)
		{
			string result = "";
			if (varList.Count<Variables>() > 0)
			{
				foreach (Variables v in varList)
				{
					string initValue = "";
					if (v.variableInit != null)
					{
						initValue = v.variableInit.value;
					}
					string attrs = "";
					if (v.attribute != null && v.attribute.Count > 0)
					{
						attrs = string.Join(";", v.attribute.Select(a => a.name + "=" + a.value));
					}

					bool hasElements = v.instanceElementDesc != null && v.instanceElementDesc.Count > 0;
					string elements = "";
					if (hasElements)
					{
						elements = string.Join(";", v.instanceElementDesc.Select(e => this.FormatInstanceElement(e)));
					}

					result = string.Concat(new string[]
					{
						result,
						v.name,
						"\t",
						v.typeName,
						"\t",
						v.topologicalAddress,
						"\t",
						initValue,
						"\t",
						v.comment,
						"\t",
						attrs,
						"\t",
						elements,
						"\n"
					});

					if (hasElements)
					{
						var flatLines = this.FlattenElements(v.name, v.instanceElementDesc);
						foreach (string el in flatLines)
						{
							result += el + "\n";
						}
					}
				}
			}
			return result;
		}

		// Token: 0x06000020 RID: 32 RVA: 0x00003420 File Offset: 0x00001620
		private ZEFExchangeFile OpenFile(string title = "")
		{
			OpenFileDialog dialog = new OpenFileDialog();
			dialog.Filter = "Unity XL файлы(*.zef;*.xef;*.xdb;*.xst)|*.zef;*.xef;*.xdb;*.xst";
			dialog.Title = title;
			dialog.ShowDialog();
			ZEFExchangeFile result = null;
			string rawXml = "";
			try
			{
				if (dialog.FileName != "")
				{
					string a = dialog.SafeFileName.Substring(dialog.SafeFileName.IndexOf('.'));
					if (a == ".zef")
					{
						if (Directory.Exists("Temp\\ZefFile\\"))
						{
							Directory.Delete("Temp\\ZefFile\\", true);
						}
						ZipFile.ExtractToDirectory(dialog.FileName, "Temp\\ZefFile\\");
						rawXml = File.ReadAllText("Temp\\ZefFile\\unitpro.xef");
						FileStream stream = File.OpenRead("Temp\\ZefFile\\unitpro.xef");
						XmlSerializer xmlSerializer = new XmlSerializer(typeof(ZEFExchangeFile));
						xmlSerializer.UnknownNode += this.Serializer_UnknownNode;
						xmlSerializer.UnknownAttribute += this.Serializer_UnknownAttribute;
						xmlSerializer.UnknownElement += this.Serializer_UnknownElement;
						result = (ZEFExchangeFile)xmlSerializer.Deserialize(stream);
						stream.Close();
					}
					if (a == ".xef")
					{
						rawXml = File.ReadAllText(dialog.FileName);
						FileStream stream = File.OpenRead(dialog.FileName);
						XmlSerializer xmlSerializer2 = new XmlSerializer(typeof(ZEFExchangeFile));
						xmlSerializer2.UnknownNode += this.Serializer_UnknownNode;
						xmlSerializer2.UnknownAttribute += this.Serializer_UnknownAttribute;
						xmlSerializer2.UnknownElement += this.Serializer_UnknownElement;
						result = (ZEFExchangeFile)xmlSerializer2.Deserialize(stream);
						stream.Close();
					}
					if (a == ".xdb")
					{
						rawXml = File.ReadAllText(dialog.FileName);
						FileStream stream = File.OpenRead(dialog.FileName);
						XmlSerializer xmlSerializer3 = new XmlSerializer(typeof(FBExchangeFile));
						xmlSerializer3.UnknownNode += this.Serializer_UnknownNode;
						xmlSerializer3.UnknownAttribute += this.Serializer_UnknownAttribute;
						xmlSerializer3.UnknownElement += this.Serializer_UnknownElement;
						result = (FBExchangeFile)xmlSerializer3.Deserialize(stream);
						stream.Close();
					}
					if (a == ".xst")
					{
						rawXml = File.ReadAllText(dialog.FileName);
						FileStream stream = File.OpenRead(dialog.FileName);
						XmlSerializer xmlSerializer4 = new XmlSerializer(typeof(STExchangeFile));
						xmlSerializer4.UnknownNode += this.Serializer_UnknownNode;
						xmlSerializer4.UnknownAttribute += this.Serializer_UnknownAttribute;
						xmlSerializer4.UnknownElement += this.Serializer_UnknownElement;
						result = (STExchangeFile)xmlSerializer4.Deserialize(stream);
						stream.Close();
					}
					if (result != null)
					{
						result.filename = dialog.FileName;
						result.RawXml = rawXml;
					}
				}
			}
			catch (Exception ex)
			{
				MessageBox.Show(ex.Message, "Ошибка открытия", MessageBoxButton.OK, MessageBoxImage.Hand);
			}
			return result;
		}

		// Token: 0x06000021 RID: 33 RVA: 0x00003698 File Offset: 0x00001898
		private void Serializer_UnknownElement(object sender, XmlElementEventArgs e)
		{
		}

		// Token: 0x06000022 RID: 34 RVA: 0x00003698 File Offset: 0x00001898
		private void Serializer_UnknownAttribute(object sender, XmlAttributeEventArgs e)
		{
		}

		// Token: 0x06000023 RID: 35 RVA: 0x00003698 File Offset: 0x00001898
		private void Serializer_UnknownNode(object sender, XmlNodeEventArgs e)
		{
		}

		// Token: 0x0400000F RID: 15
		private const int FBTaskPercentage = 33;

		// Token: 0x04000010 RID: 16
		private const int SectionsTaskPercentage = 66;

		// Token: 0x04000012 RID: 18
		private ProgressDialog dialog;

		// Token: 0x04000013 RID: 19
		private ProgressDialogViewModel progressModel = new ProgressDialogViewModel();

		// Token: 0x0200002B RID: 43
		private class FBEqualityComparer : IEqualityComparer<FBSource>
		{
			// Token: 0x0600012A RID: 298 RVA: 0x00004730 File Offset: 0x00002930
			public bool Equals(FBSource x, FBSource y)
			{
				return x.nameOfFBType.Equals(y.nameOfFBType);
			}

			// Token: 0x0600012B RID: 299 RVA: 0x00004743 File Offset: 0x00002943
			public int GetHashCode(FBSource obj)
			{
				return obj.nameOfFBType.GetHashCode();
			}
		}

		// Token: 0x0200002C RID: 44
		private class SectionEqualityComparer : IEqualityComparer<BaseUnityProgram>
		{
			// Token: 0x0600012D RID: 301 RVA: 0x00004750 File Offset: 0x00002950
			public bool Equals(BaseUnityProgram x, BaseUnityProgram y)
			{
				return x.GetName().Equals(y.GetName());
			}

			// Token: 0x0600012E RID: 302 RVA: 0x00004763 File Offset: 0x00002963
			public int GetHashCode(BaseUnityProgram obj)
			{
				return obj.GetName().GetHashCode();
			}
		}
	}
}
