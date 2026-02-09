using System;
using System.Drawing;
using System.Drawing.Printing;
using System.Security.Permissions;
using System.Threading;

namespace System.Windows.Forms
{
	// Token: 0x0200043C RID: 1084
	public class PrintControllerWithStatusDialog : PrintController
	{
		// Token: 0x06004B75 RID: 19317 RVA: 0x001370C0 File Offset: 0x001352C0
		public PrintControllerWithStatusDialog(PrintController underlyingController) : this(underlyingController, SR.GetString("PrintControllerWithStatusDialog_DialogTitlePrint"))
		{
		}

		// Token: 0x06004B76 RID: 19318 RVA: 0x001370D3 File Offset: 0x001352D3
		public PrintControllerWithStatusDialog(PrintController underlyingController, string dialogTitle)
		{
			this.underlyingController = underlyingController;
			this.dialogTitle = dialogTitle;
		}

		// Token: 0x17001282 RID: 4738
		// (get) Token: 0x06004B77 RID: 19319 RVA: 0x001370E9 File Offset: 0x001352E9
		public override bool IsPreview
		{
			get
			{
				return this.underlyingController != null && this.underlyingController.IsPreview;
			}
		}

		// Token: 0x06004B78 RID: 19320 RVA: 0x00137100 File Offset: 0x00135300
		public override void OnStartPrint(PrintDocument document, PrintEventArgs e)
		{
			base.OnStartPrint(document, e);
			this.document = document;
			this.pageNumber = 1;
			if (SystemInformation.UserInteractive)
			{
				this.backgroundThread = new PrintControllerWithStatusDialog.BackgroundThread(this);
			}
			try
			{
				this.underlyingController.OnStartPrint(document, e);
			}
			catch
			{
				if (this.backgroundThread != null)
				{
					this.backgroundThread.Stop();
				}
				throw;
			}
			finally
			{
				if (this.backgroundThread != null && this.backgroundThread.canceled)
				{
					e.Cancel = true;
				}
			}
		}

		// Token: 0x06004B79 RID: 19321 RVA: 0x00137198 File Offset: 0x00135398
		public override Graphics OnStartPage(PrintDocument document, PrintPageEventArgs e)
		{
			base.OnStartPage(document, e);
			if (this.backgroundThread != null)
			{
				this.backgroundThread.UpdateLabel();
			}
			Graphics result = this.underlyingController.OnStartPage(document, e);
			if (this.backgroundThread != null && this.backgroundThread.canceled)
			{
				e.Cancel = true;
			}
			return result;
		}

		// Token: 0x06004B7A RID: 19322 RVA: 0x001371EC File Offset: 0x001353EC
		public override void OnEndPage(PrintDocument document, PrintPageEventArgs e)
		{
			this.underlyingController.OnEndPage(document, e);
			if (this.backgroundThread != null && this.backgroundThread.canceled)
			{
				e.Cancel = true;
			}
			this.pageNumber++;
			base.OnEndPage(document, e);
		}

		// Token: 0x06004B7B RID: 19323 RVA: 0x00137238 File Offset: 0x00135438
		public override void OnEndPrint(PrintDocument document, PrintEventArgs e)
		{
			this.underlyingController.OnEndPrint(document, e);
			if (this.backgroundThread != null && this.backgroundThread.canceled)
			{
				e.Cancel = true;
			}
			if (this.backgroundThread != null)
			{
				this.backgroundThread.Stop();
			}
			base.OnEndPrint(document, e);
		}

		// Token: 0x04002795 RID: 10133
		private PrintController underlyingController;

		// Token: 0x04002796 RID: 10134
		private PrintDocument document;

		// Token: 0x04002797 RID: 10135
		private PrintControllerWithStatusDialog.BackgroundThread backgroundThread;

		// Token: 0x04002798 RID: 10136
		private int pageNumber;

		// Token: 0x04002799 RID: 10137
		private string dialogTitle;

		// Token: 0x02000807 RID: 2055
		private class BackgroundThread
		{
			// Token: 0x06006E60 RID: 28256 RVA: 0x001944B1 File Offset: 0x001926B1
			internal BackgroundThread(PrintControllerWithStatusDialog parent)
			{
				this.parent = parent;
				this.thread = new Thread(new ThreadStart(this.Run));
				this.thread.SetApartmentState(ApartmentState.STA);
				this.thread.Start();
			}

			// Token: 0x06006E61 RID: 28257 RVA: 0x001944F0 File Offset: 0x001926F0
			[UIPermission(SecurityAction.Assert, Window = UIPermissionWindow.AllWindows)]
			[SecurityPermission(SecurityAction.Assert, Flags = SecurityPermissionFlag.UnmanagedCode)]
			private void Run()
			{
				try
				{
					lock (this)
					{
						if (this.alreadyStopped)
						{
							return;
						}
						this.dialog = new PrintControllerWithStatusDialog.StatusDialog(this, this.parent.dialogTitle);
						this.ThreadUnsafeUpdateLabel();
						this.dialog.Visible = true;
					}
					if (!this.alreadyStopped)
					{
						Application.Run(this.dialog);
					}
				}
				finally
				{
					lock (this)
					{
						if (this.dialog != null)
						{
							this.dialog.Dispose();
							this.dialog = null;
						}
					}
				}
			}

			// Token: 0x06006E62 RID: 28258 RVA: 0x001945B8 File Offset: 0x001927B8
			internal void Stop()
			{
				lock (this)
				{
					if (this.dialog != null && this.dialog.IsHandleCreated)
					{
						this.dialog.BeginInvoke(new MethodInvoker(this.dialog.Close));
					}
					else
					{
						this.alreadyStopped = true;
					}
				}
			}

			// Token: 0x06006E63 RID: 28259 RVA: 0x00194628 File Offset: 0x00192828
			private void ThreadUnsafeUpdateLabel()
			{
				this.dialog.label1.Text = SR.GetString("PrintControllerWithStatusDialog_NowPrinting", new object[]
				{
					this.parent.pageNumber,
					this.parent.document.DocumentName
				});
			}

			// Token: 0x06006E64 RID: 28260 RVA: 0x0019467B File Offset: 0x0019287B
			internal void UpdateLabel()
			{
				if (this.dialog != null && this.dialog.IsHandleCreated)
				{
					this.dialog.BeginInvoke(new MethodInvoker(this.ThreadUnsafeUpdateLabel));
				}
			}

			// Token: 0x04004244 RID: 16964
			private PrintControllerWithStatusDialog parent;

			// Token: 0x04004245 RID: 16965
			private PrintControllerWithStatusDialog.StatusDialog dialog;

			// Token: 0x04004246 RID: 16966
			private Thread thread;

			// Token: 0x04004247 RID: 16967
			internal bool canceled;

			// Token: 0x04004248 RID: 16968
			private bool alreadyStopped;
		}

		// Token: 0x02000808 RID: 2056
		private class StatusDialog : Form
		{
			// Token: 0x06006E65 RID: 28261 RVA: 0x001946AA File Offset: 0x001928AA
			internal StatusDialog(PrintControllerWithStatusDialog.BackgroundThread backgroundThread, string dialogTitle)
			{
				this.InitializeComponent();
				this.backgroundThread = backgroundThread;
				this.Text = dialogTitle;
				this.MinimumSize = base.Size;
			}

			// Token: 0x170017DA RID: 6106
			// (get) Token: 0x06006E66 RID: 28262 RVA: 0x000EF0B9 File Offset: 0x000ED2B9
			private static bool IsRTLResources
			{
				get
				{
					return SR.GetString("RTL") != "RTL_False";
				}
			}

			// Token: 0x06006E67 RID: 28263 RVA: 0x001946D4 File Offset: 0x001928D4
			private void InitializeComponent()
			{
				if (PrintControllerWithStatusDialog.StatusDialog.IsRTLResources)
				{
					this.RightToLeft = RightToLeft.Yes;
				}
				this.tableLayoutPanel1 = new TableLayoutPanel();
				this.label1 = new Label();
				this.button1 = new Button();
				this.label1.AutoSize = true;
				this.label1.Location = new Point(8, 16);
				this.label1.TextAlign = ContentAlignment.MiddleCenter;
				this.label1.Size = new Size(240, 64);
				this.label1.TabIndex = 1;
				this.label1.Anchor = AnchorStyles.None;
				this.button1.AutoSize = true;
				this.button1.Size = new Size(75, 23);
				this.button1.TabIndex = 0;
				this.button1.Text = SR.GetString("PrintControllerWithStatusDialog_Cancel");
				this.button1.Location = new Point(88, 88);
				this.button1.Anchor = AnchorStyles.None;
				this.button1.Click += this.button1_Click;
				this.tableLayoutPanel1.AutoSize = true;
				this.tableLayoutPanel1.ColumnCount = 1;
				this.tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100f));
				this.tableLayoutPanel1.Dock = DockStyle.Fill;
				this.tableLayoutPanel1.Location = new Point(0, 0);
				this.tableLayoutPanel1.RowCount = 2;
				this.tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 50f));
				this.tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 50f));
				this.tableLayoutPanel1.TabIndex = 0;
				this.tableLayoutPanel1.Controls.Add(this.label1, 0, 0);
				this.tableLayoutPanel1.Controls.Add(this.button1, 0, 1);
				base.AutoScaleDimensions = new Size(6, 13);
				base.AutoScaleMode = AutoScaleMode.Font;
				base.MaximizeBox = false;
				base.ControlBox = false;
				base.MinimizeBox = false;
				Size size = new Size(256, 122);
				if (DpiHelper.IsScalingRequired)
				{
					base.ClientSize = DpiHelper.LogicalToDeviceUnits(size, 0);
				}
				else
				{
					base.ClientSize = size;
				}
				base.CancelButton = this.button1;
				base.SizeGripStyle = SizeGripStyle.Hide;
				base.Controls.Add(this.tableLayoutPanel1);
			}

			// Token: 0x06006E68 RID: 28264 RVA: 0x00194933 File Offset: 0x00192B33
			private void button1_Click(object sender, EventArgs e)
			{
				this.button1.Enabled = false;
				this.label1.Text = SR.GetString("PrintControllerWithStatusDialog_Canceling");
				this.backgroundThread.canceled = true;
			}

			// Token: 0x04004249 RID: 16969
			internal Label label1;

			// Token: 0x0400424A RID: 16970
			private Button button1;

			// Token: 0x0400424B RID: 16971
			private TableLayoutPanel tableLayoutPanel1;

			// Token: 0x0400424C RID: 16972
			private PrintControllerWithStatusDialog.BackgroundThread backgroundThread;
		}
	}
}
