using System;
using System.ComponentModel;
using System.Drawing;
using System.Globalization;
using System.Runtime.InteropServices;
using System.Security;
using System.Security.Permissions;

namespace System.Windows.Forms
{
	// Token: 0x0200035D RID: 861
	[ComVisible(true)]
	[ClassInterface(ClassInterfaceType.AutoDispatch)]
	[DefaultEvent("SplitterMoved")]
	[DefaultProperty("Dock")]
	[SRDescription("DescriptionSplitter")]
	[Designer("System.Windows.Forms.Design.SplitterDesigner, System.Design, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a")]
	public class Splitter : Control
	{
		// Token: 0x060035D8 RID: 13784 RVA: 0x000F6A54 File Offset: 0x000F4C54
		public Splitter()
		{
			base.SetStyle(ControlStyles.Selectable, false);
			this.TabStop = false;
			this.minSize = 25;
			this.minExtra = 25;
			this.Dock = DockStyle.Left;
		}

		// Token: 0x17000D1E RID: 3358
		// (get) Token: 0x060035D9 RID: 13785 RVA: 0x0000E0D4 File Offset: 0x0000C2D4
		// (set) Token: 0x060035DA RID: 13786 RVA: 0x0000704A File Offset: 0x0000524A
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		[DefaultValue(AnchorStyles.None)]
		public override AnchorStyles Anchor
		{
			get
			{
				return AnchorStyles.None;
			}
			set
			{
			}
		}

		// Token: 0x17000D1F RID: 3359
		// (get) Token: 0x060035DB RID: 13787 RVA: 0x000B0E0D File Offset: 0x000AF00D
		// (set) Token: 0x060035DC RID: 13788 RVA: 0x000B0E15 File Offset: 0x000AF015
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		public override bool AllowDrop
		{
			get
			{
				return base.AllowDrop;
			}
			set
			{
				base.AllowDrop = value;
			}
		}

		// Token: 0x17000D20 RID: 3360
		// (get) Token: 0x060035DD RID: 13789 RVA: 0x000F6AC1 File Offset: 0x000F4CC1
		protected override Size DefaultSize
		{
			get
			{
				return new Size(3, 3);
			}
		}

		// Token: 0x17000D21 RID: 3361
		// (get) Token: 0x060035DE RID: 13790 RVA: 0x000F6ACC File Offset: 0x000F4CCC
		protected override Cursor DefaultCursor
		{
			get
			{
				DockStyle dock = this.Dock;
				if (dock - DockStyle.Top <= 1)
				{
					return Cursors.HSplit;
				}
				if (dock - DockStyle.Left > 1)
				{
					return base.DefaultCursor;
				}
				return Cursors.VSplit;
			}
		}

		// Token: 0x17000D22 RID: 3362
		// (get) Token: 0x060035DF RID: 13791 RVA: 0x00012162 File Offset: 0x00010362
		// (set) Token: 0x060035E0 RID: 13792 RVA: 0x0001216A File Offset: 0x0001036A
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		public override Color ForeColor
		{
			get
			{
				return base.ForeColor;
			}
			set
			{
				base.ForeColor = value;
			}
		}

		// Token: 0x14000297 RID: 663
		// (add) Token: 0x060035E1 RID: 13793 RVA: 0x000529B6 File Offset: 0x00050BB6
		// (remove) Token: 0x060035E2 RID: 13794 RVA: 0x000529BF File Offset: 0x00050BBF
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		public new event EventHandler ForeColorChanged
		{
			add
			{
				base.ForeColorChanged += value;
			}
			remove
			{
				base.ForeColorChanged -= value;
			}
		}

		// Token: 0x17000D23 RID: 3363
		// (get) Token: 0x060035E3 RID: 13795 RVA: 0x000120A2 File Offset: 0x000102A2
		// (set) Token: 0x060035E4 RID: 13796 RVA: 0x000120AA File Offset: 0x000102AA
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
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

		// Token: 0x14000298 RID: 664
		// (add) Token: 0x060035E5 RID: 13797 RVA: 0x0001FE61 File Offset: 0x0001E061
		// (remove) Token: 0x060035E6 RID: 13798 RVA: 0x0001FE6A File Offset: 0x0001E06A
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		public new event EventHandler BackgroundImageChanged
		{
			add
			{
				base.BackgroundImageChanged += value;
			}
			remove
			{
				base.BackgroundImageChanged -= value;
			}
		}

		// Token: 0x17000D24 RID: 3364
		// (get) Token: 0x060035E7 RID: 13799 RVA: 0x000120B3 File Offset: 0x000102B3
		// (set) Token: 0x060035E8 RID: 13800 RVA: 0x000120BB File Offset: 0x000102BB
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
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

		// Token: 0x14000299 RID: 665
		// (add) Token: 0x060035E9 RID: 13801 RVA: 0x0001FE73 File Offset: 0x0001E073
		// (remove) Token: 0x060035EA RID: 13802 RVA: 0x0001FE7C File Offset: 0x0001E07C
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		public new event EventHandler BackgroundImageLayoutChanged
		{
			add
			{
				base.BackgroundImageLayoutChanged += value;
			}
			remove
			{
				base.BackgroundImageLayoutChanged -= value;
			}
		}

		// Token: 0x17000D25 RID: 3365
		// (get) Token: 0x060035EB RID: 13803 RVA: 0x00012151 File Offset: 0x00010351
		// (set) Token: 0x060035EC RID: 13804 RVA: 0x00012159 File Offset: 0x00010359
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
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

		// Token: 0x1400029A RID: 666
		// (add) Token: 0x060035ED RID: 13805 RVA: 0x000529C8 File Offset: 0x00050BC8
		// (remove) Token: 0x060035EE RID: 13806 RVA: 0x000529D1 File Offset: 0x00050BD1
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		public new event EventHandler FontChanged
		{
			add
			{
				base.FontChanged += value;
			}
			remove
			{
				base.FontChanged -= value;
			}
		}

		// Token: 0x17000D26 RID: 3366
		// (get) Token: 0x060035EF RID: 13807 RVA: 0x000F6B00 File Offset: 0x000F4D00
		// (set) Token: 0x060035F0 RID: 13808 RVA: 0x000F6B08 File Offset: 0x000F4D08
		[DefaultValue(BorderStyle.None)]
		[SRCategory("CatAppearance")]
		[DispId(-504)]
		[SRDescription("SplitterBorderStyleDescr")]
		public BorderStyle BorderStyle
		{
			get
			{
				return this.borderStyle;
			}
			set
			{
				if (!ClientUtils.IsEnumValid(value, (int)value, 0, 2))
				{
					throw new InvalidEnumArgumentException("value", (int)value, typeof(BorderStyle));
				}
				if (this.borderStyle != value)
				{
					this.borderStyle = value;
					base.UpdateStyles();
				}
			}
		}

		// Token: 0x17000D27 RID: 3367
		// (get) Token: 0x060035F1 RID: 13809 RVA: 0x000F6B48 File Offset: 0x000F4D48
		protected override CreateParams CreateParams
		{
			[SecurityPermission(SecurityAction.LinkDemand, Flags = SecurityPermissionFlag.UnmanagedCode)]
			get
			{
				CreateParams createParams = base.CreateParams;
				createParams.ExStyle &= -513;
				createParams.Style &= -8388609;
				BorderStyle borderStyle = this.borderStyle;
				if (borderStyle != BorderStyle.FixedSingle)
				{
					if (borderStyle == BorderStyle.Fixed3D)
					{
						createParams.ExStyle |= 512;
					}
				}
				else
				{
					createParams.Style |= 8388608;
				}
				return createParams;
			}
		}

		// Token: 0x17000D28 RID: 3368
		// (get) Token: 0x060035F2 RID: 13810 RVA: 0x0001BC73 File Offset: 0x00019E73
		protected override ImeMode DefaultImeMode
		{
			get
			{
				return ImeMode.Disable;
			}
		}

		// Token: 0x17000D29 RID: 3369
		// (get) Token: 0x060035F3 RID: 13811 RVA: 0x000F3FEE File Offset: 0x000F21EE
		// (set) Token: 0x060035F4 RID: 13812 RVA: 0x000F6BB8 File Offset: 0x000F4DB8
		[Localizable(true)]
		[DefaultValue(DockStyle.Left)]
		public override DockStyle Dock
		{
			get
			{
				return base.Dock;
			}
			set
			{
				if (value != DockStyle.Top && value != DockStyle.Bottom && value != DockStyle.Left && value != DockStyle.Right)
				{
					throw new ArgumentException(SR.GetString("SplitterInvalidDockEnum"));
				}
				int num = this.splitterThickness;
				base.Dock = value;
				DockStyle dock = this.Dock;
				if (dock - DockStyle.Top > 1)
				{
					if (dock - DockStyle.Left > 1)
					{
						return;
					}
					if (this.splitterThickness != -1)
					{
						base.Width = num;
					}
				}
				else if (this.splitterThickness != -1)
				{
					base.Height = num;
					return;
				}
			}
		}

		// Token: 0x17000D2A RID: 3370
		// (get) Token: 0x060035F5 RID: 13813 RVA: 0x000F6C28 File Offset: 0x000F4E28
		private bool Horizontal
		{
			get
			{
				DockStyle dock = this.Dock;
				return dock == DockStyle.Left || dock == DockStyle.Right;
			}
		}

		// Token: 0x17000D2B RID: 3371
		// (get) Token: 0x060035F6 RID: 13814 RVA: 0x000120C4 File Offset: 0x000102C4
		// (set) Token: 0x060035F7 RID: 13815 RVA: 0x000120CC File Offset: 0x000102CC
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		public new ImeMode ImeMode
		{
			get
			{
				return base.ImeMode;
			}
			set
			{
				base.ImeMode = value;
			}
		}

		// Token: 0x1400029B RID: 667
		// (add) Token: 0x060035F8 RID: 13816 RVA: 0x0001C00C File Offset: 0x0001A20C
		// (remove) Token: 0x060035F9 RID: 13817 RVA: 0x0001C015 File Offset: 0x0001A215
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		public new event EventHandler ImeModeChanged
		{
			add
			{
				base.ImeModeChanged += value;
			}
			remove
			{
				base.ImeModeChanged -= value;
			}
		}

		// Token: 0x17000D2C RID: 3372
		// (get) Token: 0x060035FA RID: 13818 RVA: 0x000F6C46 File Offset: 0x000F4E46
		// (set) Token: 0x060035FB RID: 13819 RVA: 0x000F6C4E File Offset: 0x000F4E4E
		[SRCategory("CatBehavior")]
		[Localizable(true)]
		[DefaultValue(25)]
		[SRDescription("SplitterMinExtraDescr")]
		public int MinExtra
		{
			get
			{
				return this.minExtra;
			}
			set
			{
				if (value < 0)
				{
					value = 0;
				}
				this.minExtra = value;
			}
		}

		// Token: 0x17000D2D RID: 3373
		// (get) Token: 0x060035FC RID: 13820 RVA: 0x000F6C5E File Offset: 0x000F4E5E
		// (set) Token: 0x060035FD RID: 13821 RVA: 0x000F6C66 File Offset: 0x000F4E66
		[SRCategory("CatBehavior")]
		[Localizable(true)]
		[DefaultValue(25)]
		[SRDescription("SplitterMinSizeDescr")]
		public int MinSize
		{
			get
			{
				return this.minSize;
			}
			set
			{
				if (value < 0)
				{
					value = 0;
				}
				this.minSize = value;
			}
		}

		// Token: 0x17000D2E RID: 3374
		// (get) Token: 0x060035FE RID: 13822 RVA: 0x000F6C76 File Offset: 0x000F4E76
		// (set) Token: 0x060035FF RID: 13823 RVA: 0x000F6C94 File Offset: 0x000F4E94
		[SRCategory("CatLayout")]
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[SRDescription("SplitterSplitPositionDescr")]
		public int SplitPosition
		{
			get
			{
				if (this.splitSize == -1)
				{
					this.splitSize = this.CalcSplitSize();
				}
				return this.splitSize;
			}
			set
			{
				Splitter.SplitData splitData = this.CalcSplitBounds();
				if (value > this.maxSize)
				{
					value = this.maxSize;
				}
				if (value < this.minSize)
				{
					value = this.minSize;
				}
				this.splitSize = value;
				this.DrawSplitBar(3);
				if (splitData.target == null)
				{
					this.splitSize = -1;
					return;
				}
				Rectangle bounds = splitData.target.Bounds;
				switch (this.Dock)
				{
				case DockStyle.Top:
					bounds.Height = value;
					break;
				case DockStyle.Bottom:
					bounds.Y += bounds.Height - this.splitSize;
					bounds.Height = value;
					break;
				case DockStyle.Left:
					bounds.Width = value;
					break;
				case DockStyle.Right:
					bounds.X += bounds.Width - this.splitSize;
					bounds.Width = value;
					break;
				}
				splitData.target.Bounds = bounds;
				Application.DoEvents();
				this.OnSplitterMoved(new SplitterEventArgs(base.Left, base.Top, base.Left + bounds.Width / 2, base.Top + bounds.Height / 2));
			}
		}

		// Token: 0x17000D2F RID: 3375
		// (get) Token: 0x06003600 RID: 13824 RVA: 0x000AA365 File Offset: 0x000A8565
		// (set) Token: 0x06003601 RID: 13825 RVA: 0x000AA36D File Offset: 0x000A856D
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		public new bool TabStop
		{
			get
			{
				return base.TabStop;
			}
			set
			{
				base.TabStop = value;
			}
		}

		// Token: 0x1400029C RID: 668
		// (add) Token: 0x06003602 RID: 13826 RVA: 0x000AA376 File Offset: 0x000A8576
		// (remove) Token: 0x06003603 RID: 13827 RVA: 0x000AA37F File Offset: 0x000A857F
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		public new event EventHandler TabStopChanged
		{
			add
			{
				base.TabStopChanged += value;
			}
			remove
			{
				base.TabStopChanged -= value;
			}
		}

		// Token: 0x17000D30 RID: 3376
		// (get) Token: 0x06003604 RID: 13828 RVA: 0x0001C085 File Offset: 0x0001A285
		// (set) Token: 0x06003605 RID: 13829 RVA: 0x0001C08D File Offset: 0x0001A28D
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		[Bindable(false)]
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

		// Token: 0x1400029D RID: 669
		// (add) Token: 0x06003606 RID: 13830 RVA: 0x0003E685 File Offset: 0x0003C885
		// (remove) Token: 0x06003607 RID: 13831 RVA: 0x0003E68E File Offset: 0x0003C88E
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

		// Token: 0x1400029E RID: 670
		// (add) Token: 0x06003608 RID: 13832 RVA: 0x000DAF0C File Offset: 0x000D910C
		// (remove) Token: 0x06003609 RID: 13833 RVA: 0x000DAF15 File Offset: 0x000D9115
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		public new event EventHandler Enter
		{
			add
			{
				base.Enter += value;
			}
			remove
			{
				base.Enter -= value;
			}
		}

		// Token: 0x1400029F RID: 671
		// (add) Token: 0x0600360A RID: 13834 RVA: 0x000B10DC File Offset: 0x000AF2DC
		// (remove) Token: 0x0600360B RID: 13835 RVA: 0x000B10E5 File Offset: 0x000AF2E5
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		public new event KeyEventHandler KeyUp
		{
			add
			{
				base.KeyUp += value;
			}
			remove
			{
				base.KeyUp -= value;
			}
		}

		// Token: 0x140002A0 RID: 672
		// (add) Token: 0x0600360C RID: 13836 RVA: 0x000B10EE File Offset: 0x000AF2EE
		// (remove) Token: 0x0600360D RID: 13837 RVA: 0x000B10F7 File Offset: 0x000AF2F7
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		public new event KeyEventHandler KeyDown
		{
			add
			{
				base.KeyDown += value;
			}
			remove
			{
				base.KeyDown -= value;
			}
		}

		// Token: 0x140002A1 RID: 673
		// (add) Token: 0x0600360E RID: 13838 RVA: 0x000B1100 File Offset: 0x000AF300
		// (remove) Token: 0x0600360F RID: 13839 RVA: 0x000B1109 File Offset: 0x000AF309
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		public new event KeyPressEventHandler KeyPress
		{
			add
			{
				base.KeyPress += value;
			}
			remove
			{
				base.KeyPress -= value;
			}
		}

		// Token: 0x140002A2 RID: 674
		// (add) Token: 0x06003610 RID: 13840 RVA: 0x000DAF1E File Offset: 0x000D911E
		// (remove) Token: 0x06003611 RID: 13841 RVA: 0x000DAF27 File Offset: 0x000D9127
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		public new event EventHandler Leave
		{
			add
			{
				base.Leave += value;
			}
			remove
			{
				base.Leave -= value;
			}
		}

		// Token: 0x140002A3 RID: 675
		// (add) Token: 0x06003612 RID: 13842 RVA: 0x000F6DBB File Offset: 0x000F4FBB
		// (remove) Token: 0x06003613 RID: 13843 RVA: 0x000F6DCE File Offset: 0x000F4FCE
		[SRCategory("CatBehavior")]
		[SRDescription("SplitterSplitterMovingDescr")]
		public event SplitterEventHandler SplitterMoving
		{
			add
			{
				base.Events.AddHandler(Splitter.EVENT_MOVING, value);
			}
			remove
			{
				base.Events.RemoveHandler(Splitter.EVENT_MOVING, value);
			}
		}

		// Token: 0x140002A4 RID: 676
		// (add) Token: 0x06003614 RID: 13844 RVA: 0x000F6DE1 File Offset: 0x000F4FE1
		// (remove) Token: 0x06003615 RID: 13845 RVA: 0x000F6DF4 File Offset: 0x000F4FF4
		[SRCategory("CatBehavior")]
		[SRDescription("SplitterSplitterMovedDescr")]
		public event SplitterEventHandler SplitterMoved
		{
			add
			{
				base.Events.AddHandler(Splitter.EVENT_MOVED, value);
			}
			remove
			{
				base.Events.RemoveHandler(Splitter.EVENT_MOVED, value);
			}
		}

		// Token: 0x06003616 RID: 13846 RVA: 0x000F6E08 File Offset: 0x000F5008
		private void DrawSplitBar(int mode)
		{
			if (mode != 1 && this.lastDrawSplit != -1)
			{
				this.DrawSplitHelper(this.lastDrawSplit);
				this.lastDrawSplit = -1;
			}
			else if (mode != 1 && this.lastDrawSplit == -1)
			{
				return;
			}
			if (mode != 3)
			{
				this.DrawSplitHelper(this.splitSize);
				this.lastDrawSplit = this.splitSize;
				return;
			}
			if (this.lastDrawSplit != -1)
			{
				this.DrawSplitHelper(this.lastDrawSplit);
			}
			this.lastDrawSplit = -1;
		}

		// Token: 0x06003617 RID: 13847 RVA: 0x000F6E80 File Offset: 0x000F5080
		private Rectangle CalcSplitLine(int splitSize, int minWeight)
		{
			Rectangle bounds = base.Bounds;
			Rectangle bounds2 = this.splitTarget.Bounds;
			switch (this.Dock)
			{
			case DockStyle.Top:
				if (bounds.Height < minWeight)
				{
					bounds.Height = minWeight;
				}
				bounds.Y = bounds2.Y + splitSize;
				break;
			case DockStyle.Bottom:
				if (bounds.Height < minWeight)
				{
					bounds.Height = minWeight;
				}
				bounds.Y = bounds2.Y + bounds2.Height - splitSize - bounds.Height;
				break;
			case DockStyle.Left:
				if (bounds.Width < minWeight)
				{
					bounds.Width = minWeight;
				}
				bounds.X = bounds2.X + splitSize;
				break;
			case DockStyle.Right:
				if (bounds.Width < minWeight)
				{
					bounds.Width = minWeight;
				}
				bounds.X = bounds2.X + bounds2.Width - splitSize - bounds.Width;
				break;
			}
			return bounds;
		}

		// Token: 0x06003618 RID: 13848 RVA: 0x000F6F78 File Offset: 0x000F5178
		private int CalcSplitSize()
		{
			Control control = this.FindTarget();
			if (control == null)
			{
				return -1;
			}
			Rectangle bounds = control.Bounds;
			DockStyle dock = this.Dock;
			if (dock - DockStyle.Top <= 1)
			{
				return bounds.Height;
			}
			if (dock - DockStyle.Left > 1)
			{
				return -1;
			}
			return bounds.Width;
		}

		// Token: 0x06003619 RID: 13849 RVA: 0x000F6FC0 File Offset: 0x000F51C0
		private Splitter.SplitData CalcSplitBounds()
		{
			Splitter.SplitData splitData = new Splitter.SplitData();
			Control control = this.FindTarget();
			splitData.target = control;
			if (control != null)
			{
				DockStyle dock = control.Dock;
				if (dock - DockStyle.Top > 1)
				{
					if (dock - DockStyle.Left <= 1)
					{
						this.initTargetSize = control.Bounds.Width;
					}
				}
				else
				{
					this.initTargetSize = control.Bounds.Height;
				}
				Control parentInternal = this.ParentInternal;
				Control.ControlCollection controls = parentInternal.Controls;
				int count = controls.Count;
				int num = 0;
				int num2 = 0;
				for (int i = 0; i < count; i++)
				{
					Control control2 = controls[i];
					if (control2 != control)
					{
						dock = control2.Dock;
						if (dock - DockStyle.Top > 1)
						{
							if (dock - DockStyle.Left <= 1)
							{
								num += control2.Width;
							}
						}
						else
						{
							num2 += control2.Height;
						}
					}
				}
				Size clientSize = parentInternal.ClientSize;
				if (this.Horizontal)
				{
					this.maxSize = clientSize.Width - num - this.minExtra;
				}
				else
				{
					this.maxSize = clientSize.Height - num2 - this.minExtra;
				}
				splitData.dockWidth = num;
				splitData.dockHeight = num2;
			}
			return splitData;
		}

		// Token: 0x0600361A RID: 13850 RVA: 0x000F70E8 File Offset: 0x000F52E8
		private void DrawSplitHelper(int splitSize)
		{
			if (this.splitTarget == null)
			{
				return;
			}
			Rectangle rectangle = this.CalcSplitLine(splitSize, 3);
			IntPtr handle = this.ParentInternal.Handle;
			IntPtr dcex = UnsafeNativeMethods.GetDCEx(new HandleRef(this.ParentInternal, handle), NativeMethods.NullHandleRef, 1026);
			IntPtr handle2 = ControlPaint.CreateHalftoneHBRUSH();
			IntPtr handle3 = SafeNativeMethods.SelectObject(new HandleRef(this.ParentInternal, dcex), new HandleRef(null, handle2));
			SafeNativeMethods.PatBlt(new HandleRef(this.ParentInternal, dcex), rectangle.X, rectangle.Y, rectangle.Width, rectangle.Height, 5898313);
			SafeNativeMethods.SelectObject(new HandleRef(this.ParentInternal, dcex), new HandleRef(null, handle3));
			SafeNativeMethods.DeleteObject(new HandleRef(null, handle2));
			UnsafeNativeMethods.ReleaseDC(new HandleRef(this.ParentInternal, handle), new HandleRef(null, dcex));
		}

		// Token: 0x0600361B RID: 13851 RVA: 0x000F71C4 File Offset: 0x000F53C4
		private Control FindTarget()
		{
			Control parentInternal = this.ParentInternal;
			if (parentInternal == null)
			{
				return null;
			}
			Control.ControlCollection controls = parentInternal.Controls;
			int count = controls.Count;
			DockStyle dock = this.Dock;
			for (int i = 0; i < count; i++)
			{
				Control control = controls[i];
				if (control != this)
				{
					switch (dock)
					{
					case DockStyle.Top:
						if (control.Bottom == base.Top)
						{
							return control;
						}
						break;
					case DockStyle.Bottom:
						if (control.Top == base.Bottom)
						{
							return control;
						}
						break;
					case DockStyle.Left:
						if (control.Right == base.Left)
						{
							return control;
						}
						break;
					case DockStyle.Right:
						if (control.Left == base.Right)
						{
							return control;
						}
						break;
					}
				}
			}
			return null;
		}

		// Token: 0x0600361C RID: 13852 RVA: 0x000F7274 File Offset: 0x000F5474
		private int GetSplitSize(int x, int y)
		{
			int num;
			if (this.Horizontal)
			{
				num = x - this.anchor.X;
			}
			else
			{
				num = y - this.anchor.Y;
			}
			int val = 0;
			switch (this.Dock)
			{
			case DockStyle.Top:
				val = this.splitTarget.Height + num;
				break;
			case DockStyle.Bottom:
				val = this.splitTarget.Height - num;
				break;
			case DockStyle.Left:
				val = this.splitTarget.Width + num;
				break;
			case DockStyle.Right:
				val = this.splitTarget.Width - num;
				break;
			}
			return Math.Max(Math.Min(val, this.maxSize), this.minSize);
		}

		// Token: 0x0600361D RID: 13853 RVA: 0x000F731F File Offset: 0x000F551F
		protected override void OnKeyDown(KeyEventArgs e)
		{
			base.OnKeyDown(e);
			if (this.splitTarget != null && e.KeyCode == Keys.Escape)
			{
				this.SplitEnd(false);
			}
		}

		// Token: 0x0600361E RID: 13854 RVA: 0x000F7341 File Offset: 0x000F5541
		protected override void OnMouseDown(MouseEventArgs e)
		{
			base.OnMouseDown(e);
			if (e.Button == MouseButtons.Left && e.Clicks == 1)
			{
				this.SplitBegin(e.X, e.Y);
			}
		}

		// Token: 0x0600361F RID: 13855 RVA: 0x000F7374 File Offset: 0x000F5574
		protected override void OnMouseMove(MouseEventArgs e)
		{
			base.OnMouseMove(e);
			if (this.splitTarget != null)
			{
				int x = e.X + base.Left;
				int y = e.Y + base.Top;
				Rectangle rectangle = this.CalcSplitLine(this.GetSplitSize(e.X, e.Y), 0);
				int x2 = rectangle.X;
				int y2 = rectangle.Y;
				this.OnSplitterMoving(new SplitterEventArgs(x, y, x2, y2));
			}
		}

		// Token: 0x06003620 RID: 13856 RVA: 0x000F73E8 File Offset: 0x000F55E8
		protected override void OnMouseUp(MouseEventArgs e)
		{
			base.OnMouseUp(e);
			if (this.splitTarget != null)
			{
				int num = e.X + base.Left;
				int num2 = e.Y + base.Top;
				Rectangle rectangle = this.CalcSplitLine(this.GetSplitSize(e.X, e.Y), 0);
				int x = rectangle.X;
				int y = rectangle.Y;
				this.SplitEnd(true);
			}
		}

		// Token: 0x06003621 RID: 13857 RVA: 0x000F7454 File Offset: 0x000F5654
		protected virtual void OnSplitterMoving(SplitterEventArgs sevent)
		{
			SplitterEventHandler splitterEventHandler = (SplitterEventHandler)base.Events[Splitter.EVENT_MOVING];
			if (splitterEventHandler != null)
			{
				splitterEventHandler(this, sevent);
			}
			if (this.splitTarget != null)
			{
				this.SplitMove(sevent.SplitX, sevent.SplitY);
			}
		}

		// Token: 0x06003622 RID: 13858 RVA: 0x000F749C File Offset: 0x000F569C
		protected virtual void OnSplitterMoved(SplitterEventArgs sevent)
		{
			SplitterEventHandler splitterEventHandler = (SplitterEventHandler)base.Events[Splitter.EVENT_MOVED];
			if (splitterEventHandler != null)
			{
				splitterEventHandler(this, sevent);
			}
			if (this.splitTarget != null)
			{
				this.SplitMove(sevent.SplitX, sevent.SplitY);
			}
		}

		// Token: 0x06003623 RID: 13859 RVA: 0x000F74E4 File Offset: 0x000F56E4
		protected override void SetBoundsCore(int x, int y, int width, int height, BoundsSpecified specified)
		{
			if (this.Horizontal)
			{
				if (width < 1)
				{
					width = 3;
				}
				this.splitterThickness = width;
			}
			else
			{
				if (height < 1)
				{
					height = 3;
				}
				this.splitterThickness = height;
			}
			base.SetBoundsCore(x, y, width, height, specified);
		}

		// Token: 0x06003624 RID: 13860 RVA: 0x000F751C File Offset: 0x000F571C
		private void SplitBegin(int x, int y)
		{
			Splitter.SplitData splitData = this.CalcSplitBounds();
			if (splitData.target != null && this.minSize < this.maxSize)
			{
				this.anchor = new Point(x, y);
				this.splitTarget = splitData.target;
				this.splitSize = this.GetSplitSize(x, y);
				IntSecurity.UnmanagedCode.Assert();
				try
				{
					if (this.splitterMessageFilter != null)
					{
						this.splitterMessageFilter = new Splitter.SplitterMessageFilter(this);
					}
					Application.AddMessageFilter(this.splitterMessageFilter);
				}
				finally
				{
					CodeAccessPermission.RevertAssert();
				}
				base.CaptureInternal = true;
				this.DrawSplitBar(1);
			}
		}

		// Token: 0x06003625 RID: 13861 RVA: 0x000F75BC File Offset: 0x000F57BC
		private void SplitEnd(bool accept)
		{
			this.DrawSplitBar(3);
			this.splitTarget = null;
			base.CaptureInternal = false;
			if (this.splitterMessageFilter != null)
			{
				Application.RemoveMessageFilter(this.splitterMessageFilter);
				this.splitterMessageFilter = null;
			}
			if (accept)
			{
				this.ApplySplitPosition();
			}
			else if (this.splitSize != this.initTargetSize)
			{
				this.SplitPosition = this.initTargetSize;
			}
			this.anchor = Point.Empty;
		}

		// Token: 0x06003626 RID: 13862 RVA: 0x000F7628 File Offset: 0x000F5828
		private void ApplySplitPosition()
		{
			this.SplitPosition = this.splitSize;
		}

		// Token: 0x06003627 RID: 13863 RVA: 0x000F7638 File Offset: 0x000F5838
		private void SplitMove(int x, int y)
		{
			int num = this.GetSplitSize(x - base.Left + this.anchor.X, y - base.Top + this.anchor.Y);
			if (this.splitSize != num)
			{
				this.splitSize = num;
				this.DrawSplitBar(2);
			}
		}

		// Token: 0x06003628 RID: 13864 RVA: 0x000F768C File Offset: 0x000F588C
		public override string ToString()
		{
			string text = base.ToString();
			return string.Concat(new string[]
			{
				text,
				", MinExtra: ",
				this.MinExtra.ToString(CultureInfo.CurrentCulture),
				", MinSize: ",
				this.MinSize.ToString(CultureInfo.CurrentCulture)
			});
		}

		// Token: 0x0400219D RID: 8605
		private const int DRAW_START = 1;

		// Token: 0x0400219E RID: 8606
		private const int DRAW_MOVE = 2;

		// Token: 0x0400219F RID: 8607
		private const int DRAW_END = 3;

		// Token: 0x040021A0 RID: 8608
		private const int defaultWidth = 3;

		// Token: 0x040021A1 RID: 8609
		private BorderStyle borderStyle;

		// Token: 0x040021A2 RID: 8610
		private int minSize = 25;

		// Token: 0x040021A3 RID: 8611
		private int minExtra = 25;

		// Token: 0x040021A4 RID: 8612
		private Point anchor = Point.Empty;

		// Token: 0x040021A5 RID: 8613
		private Control splitTarget;

		// Token: 0x040021A6 RID: 8614
		private int splitSize = -1;

		// Token: 0x040021A7 RID: 8615
		private int splitterThickness = 3;

		// Token: 0x040021A8 RID: 8616
		private int initTargetSize;

		// Token: 0x040021A9 RID: 8617
		private int lastDrawSplit = -1;

		// Token: 0x040021AA RID: 8618
		private int maxSize;

		// Token: 0x040021AB RID: 8619
		private static readonly object EVENT_MOVING = new object();

		// Token: 0x040021AC RID: 8620
		private static readonly object EVENT_MOVED = new object();

		// Token: 0x040021AD RID: 8621
		private Splitter.SplitterMessageFilter splitterMessageFilter;

		// Token: 0x0200071B RID: 1819
		private class SplitData
		{
			// Token: 0x04004148 RID: 16712
			public int dockWidth = -1;

			// Token: 0x04004149 RID: 16713
			public int dockHeight = -1;

			// Token: 0x0400414A RID: 16714
			internal Control target;
		}

		// Token: 0x0200071C RID: 1820
		private class SplitterMessageFilter : IMessageFilter
		{
			// Token: 0x06006038 RID: 24632 RVA: 0x0018AB1E File Offset: 0x00188D1E
			public SplitterMessageFilter(Splitter splitter)
			{
				this.owner = splitter;
			}

			// Token: 0x06006039 RID: 24633 RVA: 0x0018AB30 File Offset: 0x00188D30
			[SecurityPermission(SecurityAction.LinkDemand, Flags = SecurityPermissionFlag.UnmanagedCode)]
			public bool PreFilterMessage(ref Message m)
			{
				if (m.Msg >= 256 && m.Msg <= 264)
				{
					if (m.Msg == 256 && (int)((long)m.WParam) == 27)
					{
						this.owner.SplitEnd(false);
					}
					return true;
				}
				return false;
			}

			// Token: 0x0400414B RID: 16715
			private Splitter owner;
		}
	}
}
