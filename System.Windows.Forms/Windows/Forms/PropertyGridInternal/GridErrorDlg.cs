using System;
using System.ComponentModel;
using System.Drawing;

namespace System.Windows.Forms.PropertyGridInternal
{
	// Token: 0x02000486 RID: 1158
	internal partial class GridErrorDlg : Form
	{
		// Token: 0x1700135D RID: 4957
		// (get) Token: 0x06004E32 RID: 20018 RVA: 0x00140510 File Offset: 0x0013E710
		public bool DetailsButtonExpanded
		{
			get
			{
				return this.detailsButtonExpanded;
			}
		}

		// Token: 0x1700135E RID: 4958
		// (set) Token: 0x06004E33 RID: 20019 RVA: 0x00140518 File Offset: 0x0013E718
		public string Details
		{
			set
			{
				this.details.Text = value;
			}
		}

		// Token: 0x1700135F RID: 4959
		// (set) Token: 0x06004E34 RID: 20020 RVA: 0x00140526 File Offset: 0x0013E726
		public string Message
		{
			set
			{
				this.lblMessage.Text = value;
			}
		}

		// Token: 0x06004E35 RID: 20021 RVA: 0x00140534 File Offset: 0x0013E734
		public GridErrorDlg(PropertyGrid owner)
		{
			this.ownerGrid = owner;
			this.expandImage = new Bitmap(typeof(ThreadExceptionDialog), "down.bmp");
			this.expandImage.MakeTransparent();
			if (DpiHelper.IsScalingRequired)
			{
				DpiHelper.ScaleBitmapLogicalToDevice(ref this.expandImage, 0);
			}
			this.collapseImage = new Bitmap(typeof(ThreadExceptionDialog), "up.bmp");
			this.collapseImage.MakeTransparent();
			if (DpiHelper.IsScalingRequired)
			{
				DpiHelper.ScaleBitmapLogicalToDevice(ref this.collapseImage, 0);
			}
			this.InitializeComponent();
			foreach (object obj in base.Controls)
			{
				Control control = (Control)obj;
				if (control.SupportsUseCompatibleTextRendering)
				{
					control.UseCompatibleTextRenderingInt = this.ownerGrid.UseCompatibleTextRendering;
				}
			}
			this.pictureBox.Image = SystemIcons.Warning.ToBitmap();
			this.detailsBtn.Text = " " + SR.GetString("ExDlgShowDetails");
			this.details.AccessibleName = SR.GetString("ExDlgDetailsText");
			this.okBtn.Text = SR.GetString("ExDlgOk");
			this.cancelBtn.Text = SR.GetString("ExDlgCancel");
			this.detailsBtn.Image = this.expandImage;
		}

		// Token: 0x06004E36 RID: 20022 RVA: 0x001406A8 File Offset: 0x0013E8A8
		private void DetailsClick(object sender, EventArgs devent)
		{
			int num = this.details.Height + 8;
			if (this.details.Visible)
			{
				this.detailsBtn.Image = this.expandImage;
				this.detailsButtonExpanded = false;
				base.Height -= num;
			}
			else
			{
				this.detailsBtn.Image = this.collapseImage;
				this.detailsButtonExpanded = true;
				this.details.Width = this.overarchingTableLayoutPanel.Width - this.details.Margin.Horizontal;
				base.Height += num;
			}
			this.details.Visible = !this.details.Visible;
			if (AccessibilityImprovements.Level1)
			{
				base.AccessibilityNotifyClients(AccessibleEvents.StateChange, -1);
				base.AccessibilityNotifyClients(AccessibleEvents.NameChange, -1);
				this.details.TabStop = !this.details.TabStop;
				if (this.details.Visible)
				{
					this.details.Focus();
				}
			}
		}

		// Token: 0x17001360 RID: 4960
		// (get) Token: 0x06004E37 RID: 20023 RVA: 0x000EF0B9 File Offset: 0x000ED2B9
		private static bool IsRTLResources
		{
			get
			{
				return SR.GetString("RTL") != "RTL_False";
			}
		}

		// Token: 0x06004E39 RID: 20025 RVA: 0x00140F53 File Offset: 0x0013F153
		private void OnButtonClick(object s, EventArgs e)
		{
			base.DialogResult = ((Button)s).DialogResult;
			base.Close();
		}

		// Token: 0x06004E3A RID: 20026 RVA: 0x00140F6C File Offset: 0x0013F16C
		protected override void OnVisibleChanged(EventArgs e)
		{
			if (base.Visible)
			{
				using (Graphics graphics = base.CreateGraphics())
				{
					int num = (int)Math.Ceiling((double)PropertyGrid.MeasureTextHelper.MeasureText(this.ownerGrid, graphics, this.detailsBtn.Text, this.detailsBtn.Font).Width);
					num += this.detailsBtn.Image.Width;
					this.detailsBtn.Width = (int)Math.Ceiling((double)((float)num * (this.ownerGrid.UseCompatibleTextRendering ? 1.15f : 1.4f)));
					this.detailsBtn.Height = this.okBtn.Height;
				}
				int x = this.details.Location.X;
				int num2 = this.detailsBtn.Location.Y + this.detailsBtn.Height + this.detailsBtn.Margin.Bottom;
				Control parent = this.detailsBtn.Parent;
				while (parent != null && !(parent is Form))
				{
					num2 += parent.Location.Y;
					parent = parent.Parent;
				}
				this.details.Location = new Point(x, num2);
				if (this.details.Visible)
				{
					this.DetailsClick(this.details, EventArgs.Empty);
				}
			}
			this.okBtn.Focus();
		}

		// Token: 0x0400333F RID: 13119
		private Bitmap expandImage;

		// Token: 0x04003340 RID: 13120
		private Bitmap collapseImage;

		// Token: 0x04003341 RID: 13121
		private PropertyGrid ownerGrid;

		// Token: 0x04003342 RID: 13122
		private bool detailsButtonExpanded;
	}
}
