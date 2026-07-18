using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Windows;
using System.Windows.Markup;

namespace UnityDiff
{
	// Token: 0x0200000A RID: 10
	public partial class ProgressDialog : Window
	{
		// Token: 0x06000048 RID: 72 RVA: 0x00003995 File Offset: 0x00001B95
		public ProgressDialog()
		{
			this.InitializeComponent();
		}

		// Token: 0x06000049 RID: 73 RVA: 0x000039A3 File Offset: 0x00001BA3
		public ProgressDialog(ProgressDialogViewModel model)
		{
			this.InitializeComponent();
			base.DataContext = model;
		}
	}
}
