using System;
using System.ComponentModel;
using System.Drawing;
using System.Runtime.InteropServices;
using System.Windows.Forms.Design;

namespace System.Windows.Forms
{
	// Token: 0x020003EE RID: 1006
	[ToolStripItemDesignerAvailability(ToolStripItemDesignerAvailability.ToolStrip | ToolStripItemDesignerAvailability.ContextMenuStrip)]
	public class ToolStripSeparator : ToolStripItem
	{
		// Token: 0x060043B0 RID: 17328 RVA: 0x00122259 File Offset: 0x00120459
		public ToolStripSeparator()
		{
			this.ForeColor = SystemColors.ControlDark;
		}

		// Token: 0x170010F1 RID: 4337
		// (get) Token: 0x060043B1 RID: 17329 RVA: 0x0010A720 File Offset: 0x00108920
		// (set) Token: 0x060043B2 RID: 17330 RVA: 0x0010A728 File Offset: 0x00108928
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public new bool AutoToolTip
		{
			get
			{
				return base.AutoToolTip;
			}
			set
			{
				base.AutoToolTip = value;
			}
		}

		// Token: 0x170010F2 RID: 4338
		// (get) Token: 0x060043B3 RID: 17331 RVA: 0x0012226C File Offset: 0x0012046C
		// (set) Token: 0x060043B4 RID: 17332 RVA: 0x00122274 File Offset: 0x00120474
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public override Image BackgroundImage
		{
			get
			{
				return base.BackgroundImage;
			}
			set
			{
				base.BackgroundImage = value;
			}
		}

		// Token: 0x170010F3 RID: 4339
		// (get) Token: 0x060043B5 RID: 17333 RVA: 0x0012227D File Offset: 0x0012047D
		// (set) Token: 0x060043B6 RID: 17334 RVA: 0x00122285 File Offset: 0x00120485
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public override ImageLayout BackgroundImageLayout
		{
			get
			{
				return base.BackgroundImageLayout;
			}
			set
			{
				base.BackgroundImageLayout = value;
			}
		}

		// Token: 0x170010F4 RID: 4340
		// (get) Token: 0x060043B7 RID: 17335 RVA: 0x00105AD9 File Offset: 0x00103CD9
		public override bool CanSelect
		{
			get
			{
				return base.DesignMode;
			}
		}

		// Token: 0x170010F5 RID: 4341
		// (get) Token: 0x060043B8 RID: 17336 RVA: 0x0012228E File Offset: 0x0012048E
		protected override Size DefaultSize
		{
			get
			{
				return new Size(6, 6);
			}
		}

		// Token: 0x170010F6 RID: 4342
		// (get) Token: 0x060043B9 RID: 17337 RVA: 0x00011AA9 File Offset: 0x0000FCA9
		protected internal override Padding DefaultMargin
		{
			get
			{
				return Padding.Empty;
			}
		}

		// Token: 0x170010F7 RID: 4343
		// (get) Token: 0x060043BA RID: 17338 RVA: 0x0010B2E5 File Offset: 0x001094E5
		// (set) Token: 0x060043BB RID: 17339 RVA: 0x0010B2ED File Offset: 0x001094ED
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public new bool DoubleClickEnabled
		{
			get
			{
				return base.DoubleClickEnabled;
			}
			set
			{
				base.DoubleClickEnabled = value;
			}
		}

		// Token: 0x170010F8 RID: 4344
		// (get) Token: 0x060043BC RID: 17340 RVA: 0x00122297 File Offset: 0x00120497
		// (set) Token: 0x060043BD RID: 17341 RVA: 0x00118C1D File Offset: 0x00116E1D
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public override bool Enabled
		{
			get
			{
				return base.Enabled;
			}
			set
			{
				base.Enabled = value;
			}
		}

		// Token: 0x14000378 RID: 888
		// (add) Token: 0x060043BE RID: 17342 RVA: 0x0012229F File Offset: 0x0012049F
		// (remove) Token: 0x060043BF RID: 17343 RVA: 0x001222A8 File Offset: 0x001204A8
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		public new event EventHandler EnabledChanged
		{
			add
			{
				base.EnabledChanged += value;
			}
			remove
			{
				base.EnabledChanged -= value;
			}
		}

		// Token: 0x170010F9 RID: 4345
		// (get) Token: 0x060043C0 RID: 17344 RVA: 0x0010B2AE File Offset: 0x001094AE
		// (set) Token: 0x060043C1 RID: 17345 RVA: 0x0010B2B6 File Offset: 0x001094B6
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public new ToolStripItemDisplayStyle DisplayStyle
		{
			get
			{
				return base.DisplayStyle;
			}
			set
			{
				base.DisplayStyle = value;
			}
		}

		// Token: 0x14000379 RID: 889
		// (add) Token: 0x060043C2 RID: 17346 RVA: 0x001222B1 File Offset: 0x001204B1
		// (remove) Token: 0x060043C3 RID: 17347 RVA: 0x001222BA File Offset: 0x001204BA
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		public new event EventHandler DisplayStyleChanged
		{
			add
			{
				base.DisplayStyleChanged += value;
			}
			remove
			{
				base.DisplayStyleChanged -= value;
			}
		}

		// Token: 0x170010FA RID: 4346
		// (get) Token: 0x060043C4 RID: 17348 RVA: 0x001222C3 File Offset: 0x001204C3
		// (set) Token: 0x060043C5 RID: 17349 RVA: 0x001222CB File Offset: 0x001204CB
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public override Font Font
		{
			get
			{
				return base.Font;
			}
			set
			{
				base.Font = value;
			}
		}

		// Token: 0x170010FB RID: 4347
		// (get) Token: 0x060043C6 RID: 17350 RVA: 0x0010B3D3 File Offset: 0x001095D3
		// (set) Token: 0x060043C7 RID: 17351 RVA: 0x0010B3DB File Offset: 0x001095DB
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public new ContentAlignment ImageAlign
		{
			get
			{
				return base.ImageAlign;
			}
			set
			{
				base.ImageAlign = value;
			}
		}

		// Token: 0x170010FC RID: 4348
		// (get) Token: 0x060043C8 RID: 17352 RVA: 0x0010B3A0 File Offset: 0x001095A0
		// (set) Token: 0x060043C9 RID: 17353 RVA: 0x0010B3A8 File Offset: 0x001095A8
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public override Image Image
		{
			get
			{
				return base.Image;
			}
			set
			{
				base.Image = value;
			}
		}

		// Token: 0x170010FD RID: 4349
		// (get) Token: 0x060043CA RID: 17354 RVA: 0x001222D4 File Offset: 0x001204D4
		// (set) Token: 0x060043CB RID: 17355 RVA: 0x001222DC File Offset: 0x001204DC
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		[RefreshProperties(RefreshProperties.Repaint)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public new int ImageIndex
		{
			get
			{
				return base.ImageIndex;
			}
			set
			{
				base.ImageIndex = value;
			}
		}

		// Token: 0x170010FE RID: 4350
		// (get) Token: 0x060043CC RID: 17356 RVA: 0x001222E5 File Offset: 0x001204E5
		// (set) Token: 0x060043CD RID: 17357 RVA: 0x001222ED File Offset: 0x001204ED
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public new string ImageKey
		{
			get
			{
				return base.ImageKey;
			}
			set
			{
				base.ImageKey = value;
			}
		}

		// Token: 0x170010FF RID: 4351
		// (get) Token: 0x060043CE RID: 17358 RVA: 0x0010B3C2 File Offset: 0x001095C2
		// (set) Token: 0x060043CF RID: 17359 RVA: 0x0010B3CA File Offset: 0x001095CA
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public new Color ImageTransparentColor
		{
			get
			{
				return base.ImageTransparentColor;
			}
			set
			{
				base.ImageTransparentColor = value;
			}
		}

		// Token: 0x17001100 RID: 4352
		// (get) Token: 0x060043D0 RID: 17360 RVA: 0x0010B3B1 File Offset: 0x001095B1
		// (set) Token: 0x060043D1 RID: 17361 RVA: 0x0010B3B9 File Offset: 0x001095B9
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public new ToolStripItemImageScaling ImageScaling
		{
			get
			{
				return base.ImageScaling;
			}
			set
			{
				base.ImageScaling = value;
			}
		}

		// Token: 0x17001101 RID: 4353
		// (get) Token: 0x060043D2 RID: 17362 RVA: 0x001222F8 File Offset: 0x001204F8
		private bool IsVertical
		{
			get
			{
				ToolStrip toolStrip = base.ParentInternal;
				if (toolStrip == null)
				{
					toolStrip = base.Owner;
				}
				ToolStripDropDownMenu toolStripDropDownMenu = toolStrip as ToolStripDropDownMenu;
				if (toolStripDropDownMenu != null)
				{
					return false;
				}
				switch (toolStrip.LayoutStyle)
				{
				case ToolStripLayoutStyle.VerticalStackWithOverflow:
					return false;
				}
				return true;
			}
		}

		// Token: 0x17001102 RID: 4354
		// (get) Token: 0x060043D3 RID: 17363 RVA: 0x00122346 File Offset: 0x00120546
		// (set) Token: 0x060043D4 RID: 17364 RVA: 0x0012234E File Offset: 0x0012054E
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public override string Text
		{
			get
			{
				return base.Text;
			}
			set
			{
				base.Text = value;
			}
		}

		// Token: 0x1400037A RID: 890
		// (add) Token: 0x060043D5 RID: 17365 RVA: 0x001205F4 File Offset: 0x0011E7F4
		// (remove) Token: 0x060043D6 RID: 17366 RVA: 0x001205FD File Offset: 0x0011E7FD
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		public new event EventHandler TextChanged
		{
			add
			{
				base.TextChanged += value;
			}
			remove
			{
				base.TextChanged -= value;
			}
		}

		// Token: 0x17001103 RID: 4355
		// (get) Token: 0x060043D7 RID: 17367 RVA: 0x0010B5F0 File Offset: 0x001097F0
		// (set) Token: 0x060043D8 RID: 17368 RVA: 0x0010B5F8 File Offset: 0x001097F8
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public new ContentAlignment TextAlign
		{
			get
			{
				return base.TextAlign;
			}
			set
			{
				base.TextAlign = value;
			}
		}

		// Token: 0x17001104 RID: 4356
		// (get) Token: 0x060043D9 RID: 17369 RVA: 0x0010B601 File Offset: 0x00109801
		// (set) Token: 0x060043DA RID: 17370 RVA: 0x0010B609 File Offset: 0x00109809
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		[DefaultValue(ToolStripTextDirection.Horizontal)]
		public override ToolStripTextDirection TextDirection
		{
			get
			{
				return base.TextDirection;
			}
			set
			{
				base.TextDirection = value;
			}
		}

		// Token: 0x17001105 RID: 4357
		// (get) Token: 0x060043DB RID: 17371 RVA: 0x0010B612 File Offset: 0x00109812
		// (set) Token: 0x060043DC RID: 17372 RVA: 0x0010B61A File Offset: 0x0010981A
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public new TextImageRelation TextImageRelation
		{
			get
			{
				return base.TextImageRelation;
			}
			set
			{
				base.TextImageRelation = value;
			}
		}

		// Token: 0x17001106 RID: 4358
		// (get) Token: 0x060043DD RID: 17373 RVA: 0x00115691 File Offset: 0x00113891
		// (set) Token: 0x060043DE RID: 17374 RVA: 0x00122357 File Offset: 0x00120557
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public new string ToolTipText
		{
			get
			{
				return base.ToolTipText;
			}
			set
			{
				base.ToolTipText = value;
			}
		}

		// Token: 0x17001107 RID: 4359
		// (get) Token: 0x060043DF RID: 17375 RVA: 0x0010B4D4 File Offset: 0x001096D4
		// (set) Token: 0x060043E0 RID: 17376 RVA: 0x0010B4DC File Offset: 0x001096DC
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public new bool RightToLeftAutoMirrorImage
		{
			get
			{
				return base.RightToLeftAutoMirrorImage;
			}
			set
			{
				base.RightToLeftAutoMirrorImage = value;
			}
		}

		// Token: 0x060043E1 RID: 17377 RVA: 0x00122360 File Offset: 0x00120560
		[EditorBrowsable(EditorBrowsableState.Advanced)]
		protected override AccessibleObject CreateAccessibilityInstance()
		{
			return new ToolStripSeparator.ToolStripSeparatorAccessibleObject(this);
		}

		// Token: 0x060043E2 RID: 17378 RVA: 0x00122368 File Offset: 0x00120568
		public override Size GetPreferredSize(Size constrainingSize)
		{
			ToolStrip toolStrip = base.ParentInternal;
			if (toolStrip == null)
			{
				toolStrip = base.Owner;
			}
			if (toolStrip == null)
			{
				return new Size(6, 6);
			}
			ToolStripDropDownMenu toolStripDropDownMenu = toolStrip as ToolStripDropDownMenu;
			if (toolStripDropDownMenu != null)
			{
				return new Size(toolStrip.Width - (toolStrip.Padding.Horizontal - toolStripDropDownMenu.ImageMargin.Width), 6);
			}
			if (toolStrip.LayoutStyle != ToolStripLayoutStyle.HorizontalStackWithOverflow || toolStrip.LayoutStyle != ToolStripLayoutStyle.VerticalStackWithOverflow)
			{
				constrainingSize.Width = 23;
				constrainingSize.Height = 23;
			}
			if (this.IsVertical)
			{
				return new Size(6, constrainingSize.Height);
			}
			return new Size(constrainingSize.Width, 6);
		}

		// Token: 0x060043E3 RID: 17379 RVA: 0x0012240D File Offset: 0x0012060D
		protected override void OnPaint(PaintEventArgs e)
		{
			if (base.Owner != null && base.ParentInternal != null)
			{
				base.Renderer.DrawSeparator(new ToolStripSeparatorRenderEventArgs(e.Graphics, this, this.IsVertical));
			}
		}

		// Token: 0x060043E4 RID: 17380 RVA: 0x0012243C File Offset: 0x0012063C
		[EditorBrowsable(EditorBrowsableState.Never)]
		protected override void OnFontChanged(EventArgs e)
		{
			base.RaiseEvent(ToolStripItem.EventFontChanged, e);
		}

		// Token: 0x060043E5 RID: 17381 RVA: 0x0012244A File Offset: 0x0012064A
		[EditorBrowsable(EditorBrowsableState.Never)]
		internal override bool ShouldSerializeForeColor()
		{
			return this.ForeColor != SystemColors.ControlDark;
		}

		// Token: 0x060043E6 RID: 17382 RVA: 0x0012245C File Offset: 0x0012065C
		protected internal override void SetBounds(Rectangle rect)
		{
			ToolStripDropDownMenu toolStripDropDownMenu = base.Owner as ToolStripDropDownMenu;
			if (toolStripDropDownMenu != null && toolStripDropDownMenu != null)
			{
				rect.X = 2;
				rect.Width = toolStripDropDownMenu.Width - 4;
			}
			base.SetBounds(rect);
		}

		// Token: 0x040025B2 RID: 9650
		private const int WINBAR_SEPARATORTHICKNESS = 6;

		// Token: 0x040025B3 RID: 9651
		private const int WINBAR_SEPARATORHEIGHT = 23;

		// Token: 0x0200074D RID: 1869
		[ComVisible(true)]
		internal class ToolStripSeparatorAccessibleObject : ToolStripItem.ToolStripItemAccessibleObject
		{
			// Token: 0x06006202 RID: 25090 RVA: 0x00191CA7 File Offset: 0x0018FEA7
			public ToolStripSeparatorAccessibleObject(ToolStripSeparator ownerItem) : base(ownerItem)
			{
				this.ownerItem = ownerItem;
			}

			// Token: 0x17001766 RID: 5990
			// (get) Token: 0x06006203 RID: 25091 RVA: 0x00191CB8 File Offset: 0x0018FEB8
			public override AccessibleRole Role
			{
				get
				{
					AccessibleRole accessibleRole = this.ownerItem.AccessibleRole;
					if (accessibleRole != AccessibleRole.Default)
					{
						return accessibleRole;
					}
					return AccessibleRole.Separator;
				}
			}

			// Token: 0x06006204 RID: 25092 RVA: 0x00191CD9 File Offset: 0x0018FED9
			internal override object GetPropertyValue(int propertyID)
			{
				if (AccessibilityImprovements.Level3 && propertyID == 30003)
				{
					return 50038;
				}
				return base.GetPropertyValue(propertyID);
			}

			// Token: 0x040041A8 RID: 16808
			private ToolStripSeparator ownerItem;
		}
	}
}
