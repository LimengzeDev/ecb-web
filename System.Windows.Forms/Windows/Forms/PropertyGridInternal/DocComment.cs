using System;
using System.Drawing;

namespace System.Windows.Forms.PropertyGridInternal
{
	// Token: 0x0200047C RID: 1148
	internal class DocComment : PropertyGrid.SnappableControl
	{
		// Token: 0x06004D4C RID: 19788 RVA: 0x0013CE80 File Offset: 0x0013B080
		internal DocComment(PropertyGrid owner) : base(owner)
		{
			base.SuspendLayout();
			this.m_labelTitle = new Label();
			this.m_labelTitle.UseMnemonic = false;
			this.m_labelTitle.Cursor = Cursors.Default;
			this.m_labelDesc = new Label();
			this.m_labelDesc.AutoEllipsis = true;
			this.m_labelDesc.Cursor = Cursors.Default;
			this.UpdateTextRenderingEngine();
			base.Controls.Add(this.m_labelTitle);
			base.Controls.Add(this.m_labelDesc);
			if (DpiHelper.EnableDpiChangedHighDpiImprovements)
			{
				this.cBorder = base.LogicalToDeviceUnits(3);
				this.cydef = base.LogicalToDeviceUnits(59);
			}
			base.Size = new Size(0, this.cydef);
			this.Text = SR.GetString("PBRSDocCommentPaneTitle");
			base.SetStyle(ControlStyles.Selectable, false);
			base.ResumeLayout(false);
		}

		// Token: 0x17001319 RID: 4889
		// (get) Token: 0x06004D4D RID: 19789 RVA: 0x0013CF88 File Offset: 0x0013B188
		// (set) Token: 0x06004D4E RID: 19790 RVA: 0x0013CF9D File Offset: 0x0013B19D
		public virtual int Lines
		{
			get
			{
				this.UpdateUIWithFont();
				return base.Height / this.lineHeight;
			}
			set
			{
				this.UpdateUIWithFont();
				base.Size = new Size(base.Width, 1 + value * this.lineHeight);
			}
		}

		// Token: 0x06004D4F RID: 19791 RVA: 0x0013CFC0 File Offset: 0x0013B1C0
		public override int GetOptimalHeight(int width)
		{
			this.UpdateUIWithFont();
			int num = this.m_labelTitle.Size.Height;
			if (this.ownerGrid.IsHandleCreated && !base.IsHandleCreated)
			{
				base.CreateControl();
			}
			Graphics graphics = this.m_labelDesc.CreateGraphicsInternal();
			SizeF value = PropertyGrid.MeasureTextHelper.MeasureText(this.ownerGrid, graphics, this.m_labelTitle.Text, this.Font, width);
			Size size = Size.Ceiling(value);
			graphics.Dispose();
			int num2 = DpiHelper.EnableDpiChangedHighDpiImprovements ? base.LogicalToDeviceUnits(2) : 2;
			num += size.Height * 2 + num2;
			return Math.Max(num + 2 * num2, DpiHelper.EnableDpiChangedHighDpiImprovements ? base.LogicalToDeviceUnits(59) : 59);
		}

		// Token: 0x06004D50 RID: 19792 RVA: 0x0000704A File Offset: 0x0000524A
		internal virtual void LayoutWindow()
		{
		}

		// Token: 0x06004D51 RID: 19793 RVA: 0x0013D07B File Offset: 0x0013B27B
		protected override void OnFontChanged(EventArgs e)
		{
			this.needUpdateUIWithFont = true;
			base.PerformLayout();
			base.OnFontChanged(e);
		}

		// Token: 0x06004D52 RID: 19794 RVA: 0x0013D091 File Offset: 0x0013B291
		protected override void OnLayout(LayoutEventArgs e)
		{
			this.UpdateUIWithFont();
			this.SetChildLabelsBounds();
			this.m_labelDesc.Text = this.fullDesc;
			this.m_labelDesc.AccessibleName = this.fullDesc;
			base.OnLayout(e);
		}

		// Token: 0x06004D53 RID: 19795 RVA: 0x0013D0C8 File Offset: 0x0013B2C8
		protected override void OnResize(EventArgs e)
		{
			Rectangle clientRectangle = base.ClientRectangle;
			if (!this.rect.IsEmpty && clientRectangle.Width > this.rect.Width)
			{
				Rectangle rc = new Rectangle(this.rect.Width - 1, 0, clientRectangle.Width - this.rect.Width + 1, this.rect.Height);
				base.Invalidate(rc);
			}
			if (DpiHelper.EnableDpiChangedHighDpiImprovements)
			{
				this.lineHeight = this.Font.Height + base.LogicalToDeviceUnits(2);
				if (base.ClientRectangle.Width != this.rect.Width || base.ClientRectangle.Height != this.rect.Height)
				{
					this.m_labelTitle.Location = new Point(this.cBorder, this.cBorder);
					this.m_labelDesc.Location = new Point(this.cBorder, this.cBorder + this.lineHeight);
					this.SetChildLabelsBounds();
				}
			}
			this.rect = clientRectangle;
			base.OnResize(e);
		}

		// Token: 0x06004D54 RID: 19796 RVA: 0x0013D1E8 File Offset: 0x0013B3E8
		private void SetChildLabelsBounds()
		{
			Size clientSize = base.ClientSize;
			clientSize.Width = Math.Max(0, clientSize.Width - 2 * this.cBorder);
			clientSize.Height = Math.Max(0, clientSize.Height - 2 * this.cBorder);
			this.m_labelTitle.SetBounds(this.m_labelTitle.Top, this.m_labelTitle.Left, clientSize.Width, Math.Min(this.lineHeight, clientSize.Height), BoundsSpecified.Size);
			this.m_labelDesc.SetBounds(this.m_labelDesc.Top, this.m_labelDesc.Left, clientSize.Width, Math.Max(0, clientSize.Height - this.lineHeight - (DpiHelper.EnableDpiChangedHighDpiImprovements ? base.LogicalToDeviceUnits(1) : 1)), BoundsSpecified.Size);
		}

		// Token: 0x06004D55 RID: 19797 RVA: 0x0013D2C2 File Offset: 0x0013B4C2
		protected override void OnHandleCreated(EventArgs e)
		{
			base.OnHandleCreated(e);
			this.UpdateUIWithFont();
		}

		// Token: 0x06004D56 RID: 19798 RVA: 0x0013D2D1 File Offset: 0x0013B4D1
		protected override void RescaleConstantsForDpi(int deviceDpiOld, int deviceDpiNew)
		{
			base.RescaleConstantsForDpi(deviceDpiOld, deviceDpiNew);
			if (DpiHelper.EnableDpiChangedHighDpiImprovements)
			{
				this.cBorder = base.LogicalToDeviceUnits(3);
				this.cydef = base.LogicalToDeviceUnits(59);
			}
		}

		// Token: 0x06004D57 RID: 19799 RVA: 0x0013D300 File Offset: 0x0013B500
		public virtual void SetComment(string title, string desc)
		{
			if (this.m_labelDesc.Text != title)
			{
				this.m_labelTitle.Text = title;
			}
			if (desc != this.fullDesc)
			{
				this.fullDesc = desc;
				this.m_labelDesc.Text = this.fullDesc;
				this.m_labelDesc.AccessibleName = this.fullDesc;
			}
		}

		// Token: 0x06004D58 RID: 19800 RVA: 0x0013D364 File Offset: 0x0013B564
		public override int SnapHeightRequest(int cyNew)
		{
			this.UpdateUIWithFont();
			int num = Math.Max(2, cyNew / this.lineHeight);
			return 1 + num * this.lineHeight;
		}

		// Token: 0x06004D59 RID: 19801 RVA: 0x0013D390 File Offset: 0x0013B590
		protected override AccessibleObject CreateAccessibilityInstance()
		{
			if (AccessibilityImprovements.Level3)
			{
				return new DocCommentAccessibleObject(this, this.ownerGrid);
			}
			return base.CreateAccessibilityInstance();
		}

		// Token: 0x1700131A RID: 4890
		// (get) Token: 0x06004D5A RID: 19802 RVA: 0x000A035F File Offset: 0x0009E55F
		internal override bool SupportsUiaProviders
		{
			get
			{
				return AccessibilityImprovements.Level3;
			}
		}

		// Token: 0x06004D5B RID: 19803 RVA: 0x0013D3AC File Offset: 0x0013B5AC
		internal void UpdateTextRenderingEngine()
		{
			this.m_labelTitle.UseCompatibleTextRendering = this.ownerGrid.UseCompatibleTextRendering;
			this.m_labelDesc.UseCompatibleTextRendering = this.ownerGrid.UseCompatibleTextRendering;
		}

		// Token: 0x06004D5C RID: 19804 RVA: 0x0013D3DC File Offset: 0x0013B5DC
		private void UpdateUIWithFont()
		{
			if (base.IsHandleCreated && this.needUpdateUIWithFont)
			{
				try
				{
					this.m_labelTitle.Font = new Font(this.Font, FontStyle.Bold);
				}
				catch
				{
				}
				this.lineHeight = this.Font.Height + 2;
				this.m_labelTitle.Location = new Point(this.cBorder, this.cBorder);
				this.m_labelDesc.Location = new Point(this.cBorder, this.cBorder + this.lineHeight);
				this.needUpdateUIWithFont = false;
				base.PerformLayout();
			}
		}

		// Token: 0x040032EB RID: 13035
		private Label m_labelTitle;

		// Token: 0x040032EC RID: 13036
		private Label m_labelDesc;

		// Token: 0x040032ED RID: 13037
		private string fullDesc;

		// Token: 0x040032EE RID: 13038
		protected int lineHeight;

		// Token: 0x040032EF RID: 13039
		private bool needUpdateUIWithFont = true;

		// Token: 0x040032F0 RID: 13040
		protected const int CBORDER = 3;

		// Token: 0x040032F1 RID: 13041
		protected const int CXDEF = 0;

		// Token: 0x040032F2 RID: 13042
		protected const int CYDEF = 59;

		// Token: 0x040032F3 RID: 13043
		protected const int MIN_LINES = 2;

		// Token: 0x040032F4 RID: 13044
		private int cydef = 59;

		// Token: 0x040032F5 RID: 13045
		private int cBorder = 3;

		// Token: 0x040032F6 RID: 13046
		internal Rectangle rect = Rectangle.Empty;
	}
}
