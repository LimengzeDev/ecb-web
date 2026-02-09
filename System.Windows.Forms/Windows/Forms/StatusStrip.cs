using System;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Drawing;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using System.Windows.Forms.Layout;

namespace System.Windows.Forms
{
	// Token: 0x0200036C RID: 876
	[ComVisible(true)]
	[ClassInterface(ClassInterfaceType.AutoDispatch)]
	[SRDescription("DescriptionStatusStrip")]
	public class StatusStrip : ToolStrip
	{
		// Token: 0x060036F6 RID: 14070 RVA: 0x000F9020 File Offset: 0x000F7220
		public StatusStrip()
		{
			base.SuspendLayout();
			this.CanOverflow = false;
			this.LayoutStyle = ToolStripLayoutStyle.Table;
			base.RenderMode = ToolStripRenderMode.System;
			this.GripStyle = ToolStripGripStyle.Hidden;
			base.SetStyle(ControlStyles.ResizeRedraw, true);
			this.Stretch = true;
			this.state[StatusStrip.stateSizingGrip] = true;
			base.ResumeLayout(true);
		}

		// Token: 0x17000D75 RID: 3445
		// (get) Token: 0x060036F7 RID: 14071 RVA: 0x000D0C50 File Offset: 0x000CEE50
		// (set) Token: 0x060036F8 RID: 14072 RVA: 0x000D0C58 File Offset: 0x000CEE58
		[DefaultValue(false)]
		[SRDescription("ToolStripCanOverflowDescr")]
		[SRCategory("CatLayout")]
		[Browsable(false)]
		public new bool CanOverflow
		{
			get
			{
				return base.CanOverflow;
			}
			set
			{
				base.CanOverflow = value;
			}
		}

		// Token: 0x17000D76 RID: 3446
		// (get) Token: 0x060036F9 RID: 14073 RVA: 0x0000E0D4 File Offset: 0x0000C2D4
		protected override bool DefaultShowItemToolTips
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17000D77 RID: 3447
		// (get) Token: 0x060036FA RID: 14074 RVA: 0x000F907D File Offset: 0x000F727D
		protected override Size DefaultSize
		{
			get
			{
				return new Size(200, 22);
			}
		}

		// Token: 0x17000D78 RID: 3448
		// (get) Token: 0x060036FB RID: 14075 RVA: 0x000F908C File Offset: 0x000F728C
		protected override Padding DefaultPadding
		{
			get
			{
				if (base.Orientation != Orientation.Horizontal)
				{
					return new Padding(1, 3, 1, this.DefaultSize.Height);
				}
				if (this.RightToLeft == RightToLeft.No)
				{
					return new Padding(1, 0, 14, 0);
				}
				return new Padding(14, 0, 1, 0);
			}
		}

		// Token: 0x17000D79 RID: 3449
		// (get) Token: 0x060036FC RID: 14076 RVA: 0x0000E241 File Offset: 0x0000C441
		protected override DockStyle DefaultDock
		{
			get
			{
				return DockStyle.Bottom;
			}
		}

		// Token: 0x17000D7A RID: 3450
		// (get) Token: 0x060036FD RID: 14077 RVA: 0x000F90D5 File Offset: 0x000F72D5
		// (set) Token: 0x060036FE RID: 14078 RVA: 0x000F90DD File Offset: 0x000F72DD
		[DefaultValue(DockStyle.Bottom)]
		public override DockStyle Dock
		{
			get
			{
				return base.Dock;
			}
			set
			{
				base.Dock = value;
			}
		}

		// Token: 0x17000D7B RID: 3451
		// (get) Token: 0x060036FF RID: 14079 RVA: 0x000D0D19 File Offset: 0x000CEF19
		// (set) Token: 0x06003700 RID: 14080 RVA: 0x000D0D21 File Offset: 0x000CEF21
		[DefaultValue(ToolStripGripStyle.Hidden)]
		public new ToolStripGripStyle GripStyle
		{
			get
			{
				return base.GripStyle;
			}
			set
			{
				base.GripStyle = value;
			}
		}

		// Token: 0x17000D7C RID: 3452
		// (get) Token: 0x06003701 RID: 14081 RVA: 0x000F90E6 File Offset: 0x000F72E6
		// (set) Token: 0x06003702 RID: 14082 RVA: 0x000F90EE File Offset: 0x000F72EE
		[DefaultValue(ToolStripLayoutStyle.Table)]
		public new ToolStripLayoutStyle LayoutStyle
		{
			get
			{
				return base.LayoutStyle;
			}
			set
			{
				base.LayoutStyle = value;
			}
		}

		// Token: 0x17000D7D RID: 3453
		// (get) Token: 0x06003703 RID: 14083 RVA: 0x0002057A File Offset: 0x0001E77A
		// (set) Token: 0x06003704 RID: 14084 RVA: 0x00020582 File Offset: 0x0001E782
		[Browsable(false)]
		public new Padding Padding
		{
			get
			{
				return base.Padding;
			}
			set
			{
				base.Padding = value;
			}
		}

		// Token: 0x140002B3 RID: 691
		// (add) Token: 0x06003705 RID: 14085 RVA: 0x0002058B File Offset: 0x0001E78B
		// (remove) Token: 0x06003706 RID: 14086 RVA: 0x00020594 File Offset: 0x0001E794
		[Browsable(false)]
		public new event EventHandler PaddingChanged
		{
			add
			{
				base.PaddingChanged += value;
			}
			remove
			{
				base.PaddingChanged -= value;
			}
		}

		// Token: 0x17000D7E RID: 3454
		// (get) Token: 0x06003707 RID: 14087 RVA: 0x000F90F7 File Offset: 0x000F72F7
		private Control RTLGrip
		{
			get
			{
				if (this.rtlLayoutGrip == null)
				{
					this.rtlLayoutGrip = new StatusStrip.RightToLeftLayoutGrip();
				}
				return this.rtlLayoutGrip;
			}
		}

		// Token: 0x17000D7F RID: 3455
		// (get) Token: 0x06003708 RID: 14088 RVA: 0x000D0D76 File Offset: 0x000CEF76
		// (set) Token: 0x06003709 RID: 14089 RVA: 0x000D0D7E File Offset: 0x000CEF7E
		[DefaultValue(false)]
		[SRDescription("ToolStripShowItemToolTipsDescr")]
		[SRCategory("CatBehavior")]
		public new bool ShowItemToolTips
		{
			get
			{
				return base.ShowItemToolTips;
			}
			set
			{
				base.ShowItemToolTips = value;
			}
		}

		// Token: 0x17000D80 RID: 3456
		// (get) Token: 0x0600370A RID: 14090 RVA: 0x000F9114 File Offset: 0x000F7314
		private bool ShowSizingGrip
		{
			get
			{
				if (this.SizingGrip && base.IsHandleCreated)
				{
					if (base.DesignMode)
					{
						return true;
					}
					HandleRef rootHWnd = WindowsFormsUtils.GetRootHWnd(this);
					if (rootHWnd.Handle != IntPtr.Zero)
					{
						return !UnsafeNativeMethods.IsZoomed(rootHWnd);
					}
				}
				return false;
			}
		}

		// Token: 0x17000D81 RID: 3457
		// (get) Token: 0x0600370B RID: 14091 RVA: 0x000F9160 File Offset: 0x000F7360
		// (set) Token: 0x0600370C RID: 14092 RVA: 0x000F9172 File Offset: 0x000F7372
		[SRCategory("CatAppearance")]
		[DefaultValue(true)]
		[SRDescription("StatusStripSizingGripDescr")]
		public bool SizingGrip
		{
			get
			{
				return this.state[StatusStrip.stateSizingGrip];
			}
			set
			{
				if (value != this.state[StatusStrip.stateSizingGrip])
				{
					this.state[StatusStrip.stateSizingGrip] = value;
					this.EnsureRightToLeftGrip();
					base.Invalidate(true);
				}
			}
		}

		// Token: 0x17000D82 RID: 3458
		// (get) Token: 0x0600370D RID: 14093 RVA: 0x000F91A8 File Offset: 0x000F73A8
		[Browsable(false)]
		public Rectangle SizeGripBounds
		{
			get
			{
				if (!this.SizingGrip)
				{
					return Rectangle.Empty;
				}
				Size size = base.Size;
				int num = Math.Min(this.DefaultSize.Height, size.Height);
				if (this.RightToLeft == RightToLeft.Yes)
				{
					return new Rectangle(0, size.Height - num, 12, num);
				}
				return new Rectangle(size.Width - 12, size.Height - num, 12, num);
			}
		}

		// Token: 0x17000D83 RID: 3459
		// (get) Token: 0x0600370E RID: 14094 RVA: 0x000D0D87 File Offset: 0x000CEF87
		// (set) Token: 0x0600370F RID: 14095 RVA: 0x000D0D8F File Offset: 0x000CEF8F
		[DefaultValue(true)]
		[SRCategory("CatLayout")]
		[SRDescription("ToolStripStretchDescr")]
		public new bool Stretch
		{
			get
			{
				return base.Stretch;
			}
			set
			{
				base.Stretch = value;
			}
		}

		// Token: 0x17000D84 RID: 3460
		// (get) Token: 0x06003710 RID: 14096 RVA: 0x000F921C File Offset: 0x000F741C
		private TableLayoutSettings TableLayoutSettings
		{
			get
			{
				return base.LayoutSettings as TableLayoutSettings;
			}
		}

		// Token: 0x06003711 RID: 14097 RVA: 0x000F9229 File Offset: 0x000F7429
		protected override AccessibleObject CreateAccessibilityInstance()
		{
			return new StatusStrip.StatusStripAccessibleObject(this);
		}

		// Token: 0x06003712 RID: 14098 RVA: 0x000F9231 File Offset: 0x000F7431
		protected internal override ToolStripItem CreateDefaultItem(string text, Image image, EventHandler onClick)
		{
			return new ToolStripStatusLabel(text, image, onClick);
		}

		// Token: 0x06003713 RID: 14099 RVA: 0x000F923B File Offset: 0x000F743B
		protected override void Dispose(bool disposing)
		{
			if (disposing && this.rtlLayoutGrip != null)
			{
				this.rtlLayoutGrip.Dispose();
				this.rtlLayoutGrip = null;
			}
			base.Dispose(disposing);
		}

		// Token: 0x06003714 RID: 14100 RVA: 0x000F9264 File Offset: 0x000F7464
		private void EnsureRightToLeftGrip()
		{
			if (this.SizingGrip && this.RightToLeft == RightToLeft.Yes)
			{
				this.RTLGrip.Bounds = this.SizeGripBounds;
				if (!base.Controls.Contains(this.RTLGrip))
				{
					WindowsFormsUtils.ReadOnlyControlCollection readOnlyControlCollection = base.Controls as WindowsFormsUtils.ReadOnlyControlCollection;
					if (readOnlyControlCollection != null)
					{
						readOnlyControlCollection.AddInternal(this.RTLGrip);
						return;
					}
				}
			}
			else if (this.rtlLayoutGrip != null && base.Controls.Contains(this.rtlLayoutGrip))
			{
				WindowsFormsUtils.ReadOnlyControlCollection readOnlyControlCollection2 = base.Controls as WindowsFormsUtils.ReadOnlyControlCollection;
				if (readOnlyControlCollection2 != null)
				{
					readOnlyControlCollection2.RemoveInternal(this.rtlLayoutGrip);
				}
				this.rtlLayoutGrip.Dispose();
				this.rtlLayoutGrip = null;
			}
		}

		// Token: 0x06003715 RID: 14101 RVA: 0x000F930C File Offset: 0x000F750C
		internal override Size GetPreferredSizeCore(Size proposedSize)
		{
			if (this.LayoutStyle != ToolStripLayoutStyle.Table)
			{
				return base.GetPreferredSizeCore(proposedSize);
			}
			if (proposedSize.Width == 1)
			{
				proposedSize.Width = int.MaxValue;
			}
			if (proposedSize.Height == 1)
			{
				proposedSize.Height = int.MaxValue;
			}
			if (base.Orientation == Orientation.Horizontal)
			{
				return ToolStrip.GetPreferredSizeHorizontal(this, proposedSize) + this.Padding.Size;
			}
			return ToolStrip.GetPreferredSizeVertical(this, proposedSize) + this.Padding.Size;
		}

		// Token: 0x06003716 RID: 14102 RVA: 0x000F9393 File Offset: 0x000F7593
		protected override void OnPaintBackground(PaintEventArgs e)
		{
			base.OnPaintBackground(e);
			if (this.ShowSizingGrip)
			{
				base.Renderer.DrawStatusStripSizingGrip(new ToolStripRenderEventArgs(e.Graphics, this));
			}
		}

		// Token: 0x06003717 RID: 14103 RVA: 0x000F93BC File Offset: 0x000F75BC
		protected override void OnLayout(LayoutEventArgs levent)
		{
			this.state[StatusStrip.stateCalledSpringTableLayout] = false;
			bool flag = false;
			ToolStripItem toolStripItem = levent.AffectedComponent as ToolStripItem;
			int count = this.DisplayedItems.Count;
			if (toolStripItem != null)
			{
				flag = this.DisplayedItems.Contains(toolStripItem);
			}
			if (this.LayoutStyle == ToolStripLayoutStyle.Table)
			{
				this.OnSpringTableLayoutCore();
			}
			base.OnLayout(levent);
			if ((count != this.DisplayedItems.Count || (toolStripItem != null && flag != this.DisplayedItems.Contains(toolStripItem))) && this.LayoutStyle == ToolStripLayoutStyle.Table)
			{
				this.OnSpringTableLayoutCore();
				base.OnLayout(levent);
			}
			this.EnsureRightToLeftGrip();
		}

		// Token: 0x17000D85 RID: 3461
		// (get) Token: 0x06003718 RID: 14104 RVA: 0x00020CFB File Offset: 0x0001EEFB
		internal override bool SupportsUiaProviders
		{
			get
			{
				return AccessibilityImprovements.Level3 && !base.DesignMode;
			}
		}

		// Token: 0x06003719 RID: 14105 RVA: 0x000F9458 File Offset: 0x000F7658
		protected override void SetDisplayedItems()
		{
			if (this.state[StatusStrip.stateCalledSpringTableLayout])
			{
				bool flag = base.Orientation == Orientation.Horizontal && this.RightToLeft == RightToLeft.Yes;
				Point location = this.DisplayRectangle.Location;
				location.X += base.ClientSize.Width + 1;
				location.Y += base.ClientSize.Height + 1;
				bool flag2 = false;
				Rectangle rectangle = Rectangle.Empty;
				ToolStripItem toolStripItem = null;
				for (int i = 0; i < this.Items.Count; i++)
				{
					ToolStripItem toolStripItem2 = this.Items[i];
					if (flag2 || ((IArrangedElement)toolStripItem2).ParticipatesInLayout)
					{
						if (flag2 || (this.SizingGrip && toolStripItem2.Bounds.IntersectsWith(this.SizeGripBounds)))
						{
							base.SetItemLocation(toolStripItem2, location);
							toolStripItem2.SetPlacement(ToolStripItemPlacement.None);
						}
					}
					else if (toolStripItem != null && rectangle.IntersectsWith(toolStripItem2.Bounds))
					{
						base.SetItemLocation(toolStripItem2, location);
						toolStripItem2.SetPlacement(ToolStripItemPlacement.None);
					}
					else if (toolStripItem2.Bounds.Width == 1)
					{
						ToolStripStatusLabel toolStripStatusLabel = toolStripItem2 as ToolStripStatusLabel;
						if (toolStripStatusLabel != null && toolStripStatusLabel.Spring)
						{
							base.SetItemLocation(toolStripItem2, location);
							toolStripItem2.SetPlacement(ToolStripItemPlacement.None);
						}
					}
					if (toolStripItem2.Bounds.Location != location)
					{
						toolStripItem = toolStripItem2;
						rectangle = toolStripItem.Bounds;
					}
					else if (((IArrangedElement)toolStripItem2).ParticipatesInLayout)
					{
						flag2 = true;
					}
				}
			}
			base.SetDisplayedItems();
		}

		// Token: 0x0600371A RID: 14106 RVA: 0x000F95F5 File Offset: 0x000F77F5
		internal override void ResetRenderMode()
		{
			base.RenderMode = ToolStripRenderMode.System;
		}

		// Token: 0x0600371B RID: 14107 RVA: 0x000F95FE File Offset: 0x000F77FE
		internal override bool ShouldSerializeRenderMode()
		{
			return base.RenderMode != ToolStripRenderMode.System && base.RenderMode > ToolStripRenderMode.Custom;
		}

		// Token: 0x0600371C RID: 14108 RVA: 0x000F9614 File Offset: 0x000F7814
		protected virtual void OnSpringTableLayoutCore()
		{
			if (this.LayoutStyle == ToolStripLayoutStyle.Table)
			{
				this.state[StatusStrip.stateCalledSpringTableLayout] = true;
				base.SuspendLayout();
				if (this.lastOrientation != base.Orientation)
				{
					TableLayoutSettings tableLayoutSettings = this.TableLayoutSettings;
					tableLayoutSettings.RowCount = 0;
					tableLayoutSettings.ColumnCount = 0;
					tableLayoutSettings.ColumnStyles.Clear();
					tableLayoutSettings.RowStyles.Clear();
				}
				this.lastOrientation = base.Orientation;
				if (base.Orientation == Orientation.Horizontal)
				{
					this.TableLayoutSettings.GrowStyle = TableLayoutPanelGrowStyle.AddColumns;
					int count = this.TableLayoutSettings.ColumnStyles.Count;
					for (int i = 0; i < this.DisplayedItems.Count; i++)
					{
						if (i >= count)
						{
							this.TableLayoutSettings.ColumnStyles.Add(new ColumnStyle());
						}
						ToolStripStatusLabel toolStripStatusLabel = this.DisplayedItems[i] as ToolStripStatusLabel;
						bool flag = toolStripStatusLabel != null && toolStripStatusLabel.Spring;
						this.DisplayedItems[i].Anchor = (flag ? (AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right) : (AnchorStyles.Top | AnchorStyles.Bottom));
						ColumnStyle columnStyle = this.TableLayoutSettings.ColumnStyles[i];
						columnStyle.Width = 100f;
						columnStyle.SizeType = (flag ? SizeType.Percent : SizeType.AutoSize);
					}
					if (this.TableLayoutSettings.RowStyles.Count > 1 || this.TableLayoutSettings.RowStyles.Count == 0)
					{
						this.TableLayoutSettings.RowStyles.Clear();
						this.TableLayoutSettings.RowStyles.Add(new RowStyle());
					}
					this.TableLayoutSettings.RowCount = 1;
					this.TableLayoutSettings.RowStyles[0].SizeType = SizeType.Absolute;
					this.TableLayoutSettings.RowStyles[0].Height = (float)Math.Max(0, this.DisplayRectangle.Height);
					this.TableLayoutSettings.ColumnCount = this.DisplayedItems.Count + 1;
					for (int j = this.DisplayedItems.Count; j < this.TableLayoutSettings.ColumnStyles.Count; j++)
					{
						this.TableLayoutSettings.ColumnStyles[j].SizeType = SizeType.AutoSize;
					}
				}
				else
				{
					this.TableLayoutSettings.GrowStyle = TableLayoutPanelGrowStyle.AddRows;
					int count2 = this.TableLayoutSettings.RowStyles.Count;
					for (int k = 0; k < this.DisplayedItems.Count; k++)
					{
						if (k >= count2)
						{
							this.TableLayoutSettings.RowStyles.Add(new RowStyle());
						}
						ToolStripStatusLabel toolStripStatusLabel2 = this.DisplayedItems[k] as ToolStripStatusLabel;
						bool flag2 = toolStripStatusLabel2 != null && toolStripStatusLabel2.Spring;
						this.DisplayedItems[k].Anchor = (flag2 ? (AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right) : (AnchorStyles.Left | AnchorStyles.Right));
						RowStyle rowStyle = this.TableLayoutSettings.RowStyles[k];
						rowStyle.Height = 100f;
						rowStyle.SizeType = (flag2 ? SizeType.Percent : SizeType.AutoSize);
					}
					this.TableLayoutSettings.ColumnCount = 1;
					if (this.TableLayoutSettings.ColumnStyles.Count > 1 || this.TableLayoutSettings.ColumnStyles.Count == 0)
					{
						this.TableLayoutSettings.ColumnStyles.Clear();
						this.TableLayoutSettings.ColumnStyles.Add(new ColumnStyle());
					}
					this.TableLayoutSettings.ColumnCount = 1;
					this.TableLayoutSettings.ColumnStyles[0].SizeType = SizeType.Absolute;
					this.TableLayoutSettings.ColumnStyles[0].Width = (float)Math.Max(0, this.DisplayRectangle.Width);
					this.TableLayoutSettings.RowCount = this.DisplayedItems.Count + 1;
					for (int l = this.DisplayedItems.Count; l < this.TableLayoutSettings.RowStyles.Count; l++)
					{
						this.TableLayoutSettings.RowStyles[l].SizeType = SizeType.AutoSize;
					}
				}
				base.ResumeLayout(false);
			}
		}

		// Token: 0x0600371D RID: 14109 RVA: 0x000F9A18 File Offset: 0x000F7C18
		[SecurityPermission(SecurityAction.LinkDemand, Flags = SecurityPermissionFlag.UnmanagedCode)]
		protected override void WndProc(ref Message m)
		{
			if (m.Msg == 132 && this.SizingGrip)
			{
				Rectangle sizeGripBounds = this.SizeGripBounds;
				int x = NativeMethods.Util.LOWORD(m.LParam);
				int y = NativeMethods.Util.HIWORD(m.LParam);
				if (sizeGripBounds.Contains(base.PointToClient(new Point(x, y))))
				{
					HandleRef rootHWnd = WindowsFormsUtils.GetRootHWnd(this);
					if (rootHWnd.Handle != IntPtr.Zero && !UnsafeNativeMethods.IsZoomed(rootHWnd))
					{
						NativeMethods.RECT rect = default(NativeMethods.RECT);
						UnsafeNativeMethods.GetClientRect(rootHWnd, ref rect);
						NativeMethods.POINT point;
						if (this.RightToLeft == RightToLeft.Yes)
						{
							point = new NativeMethods.POINT(this.SizeGripBounds.Left, this.SizeGripBounds.Bottom);
						}
						else
						{
							point = new NativeMethods.POINT(this.SizeGripBounds.Right, this.SizeGripBounds.Bottom);
						}
						UnsafeNativeMethods.MapWindowPoints(new HandleRef(this, base.Handle), rootHWnd, point, 1);
						int num = Math.Abs(rect.bottom - point.y);
						int num2 = Math.Abs(rect.right - point.x);
						if (this.RightToLeft != RightToLeft.Yes && num2 + num < 2)
						{
							m.Result = (IntPtr)17;
							return;
						}
					}
				}
			}
			base.WndProc(ref m);
		}

		// Token: 0x040021E8 RID: 8680
		private const AnchorStyles AllAnchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;

		// Token: 0x040021E9 RID: 8681
		private const AnchorStyles HorizontalAnchor = AnchorStyles.Left | AnchorStyles.Right;

		// Token: 0x040021EA RID: 8682
		private const AnchorStyles VerticalAnchor = AnchorStyles.Top | AnchorStyles.Bottom;

		// Token: 0x040021EB RID: 8683
		private BitVector32 state;

		// Token: 0x040021EC RID: 8684
		private static readonly int stateSizingGrip = BitVector32.CreateMask();

		// Token: 0x040021ED RID: 8685
		private static readonly int stateCalledSpringTableLayout = BitVector32.CreateMask(StatusStrip.stateSizingGrip);

		// Token: 0x040021EE RID: 8686
		private const int gripWidth = 12;

		// Token: 0x040021EF RID: 8687
		private StatusStrip.RightToLeftLayoutGrip rtlLayoutGrip;

		// Token: 0x040021F0 RID: 8688
		private Orientation lastOrientation;

		// Token: 0x0200071F RID: 1823
		private class RightToLeftLayoutGrip : Control
		{
			// Token: 0x0600606A RID: 24682 RVA: 0x0018B65D File Offset: 0x0018985D
			public RightToLeftLayoutGrip()
			{
				base.SetStyle(ControlStyles.SupportsTransparentBackColor, true);
				this.BackColor = Color.Transparent;
			}

			// Token: 0x1700170B RID: 5899
			// (get) Token: 0x0600606B RID: 24683 RVA: 0x0018B67C File Offset: 0x0018987C
			protected override CreateParams CreateParams
			{
				[SecurityPermission(SecurityAction.LinkDemand, Flags = SecurityPermissionFlag.UnmanagedCode)]
				get
				{
					CreateParams createParams = base.CreateParams;
					createParams.ExStyle |= 4194304;
					return createParams;
				}
			}

			// Token: 0x0600606C RID: 24684 RVA: 0x0018B6A4 File Offset: 0x001898A4
			[SecurityPermission(SecurityAction.LinkDemand, Flags = SecurityPermissionFlag.UnmanagedCode)]
			protected override void WndProc(ref Message m)
			{
				if (m.Msg == 132)
				{
					int x = NativeMethods.Util.LOWORD(m.LParam);
					int y = NativeMethods.Util.HIWORD(m.LParam);
					if (base.ClientRectangle.Contains(base.PointToClient(new Point(x, y))))
					{
						m.Result = (IntPtr)16;
						return;
					}
				}
				base.WndProc(ref m);
			}
		}

		// Token: 0x02000720 RID: 1824
		[ComVisible(true)]
		internal class StatusStripAccessibleObject : ToolStrip.ToolStripAccessibleObject
		{
			// Token: 0x0600606D RID: 24685 RVA: 0x00186FAC File Offset: 0x001851AC
			public StatusStripAccessibleObject(StatusStrip owner) : base(owner)
			{
			}

			// Token: 0x1700170C RID: 5900
			// (get) Token: 0x0600606E RID: 24686 RVA: 0x0018B708 File Offset: 0x00189908
			public override AccessibleRole Role
			{
				get
				{
					AccessibleRole accessibleRole = base.Owner.AccessibleRole;
					if (accessibleRole != AccessibleRole.Default)
					{
						return accessibleRole;
					}
					return AccessibleRole.StatusBar;
				}
			}

			// Token: 0x0600606F RID: 24687 RVA: 0x0018B729 File Offset: 0x00189929
			internal override object GetPropertyValue(int propertyID)
			{
				if (AccessibilityImprovements.Level3 && propertyID == 30003)
				{
					return 50017;
				}
				return base.GetPropertyValue(propertyID);
			}

			// Token: 0x06006070 RID: 24688 RVA: 0x0018B74C File Offset: 0x0018994C
			internal override UnsafeNativeMethods.IRawElementProviderFragment FragmentNavigate(UnsafeNativeMethods.NavigateDirection direction)
			{
				StatusStrip statusStrip = base.Owner as StatusStrip;
				if (statusStrip == null || statusStrip.Items.Count == 0)
				{
					if (base.Owner.ToolStripControlHost != null && (direction == UnsafeNativeMethods.NavigateDirection.Parent || direction == UnsafeNativeMethods.NavigateDirection.PreviousSibling || direction == UnsafeNativeMethods.NavigateDirection.NextSibling))
					{
						return base.Owner.ToolStripControlHost.AccessibilityObject.FragmentNavigate(direction);
					}
					return null;
				}
				else
				{
					if (direction == UnsafeNativeMethods.NavigateDirection.FirstChild)
					{
						for (int i = 0; i < this.GetChildCount(); i++)
						{
							AccessibleObject child = this.GetChild(i);
							if (child != null && !(child is Control.ControlAccessibleObject))
							{
								return child;
							}
						}
						return null;
					}
					if (direction != UnsafeNativeMethods.NavigateDirection.LastChild)
					{
						return base.FragmentNavigate(direction);
					}
					for (int j = this.GetChildCount() - 1; j >= 0; j--)
					{
						AccessibleObject child2 = this.GetChild(j);
						if (child2 != null && !(child2 is Control.ControlAccessibleObject))
						{
							return child2;
						}
					}
					return null;
				}
			}

			// Token: 0x06006071 RID: 24689 RVA: 0x0017458E File Offset: 0x0017278E
			internal override UnsafeNativeMethods.IRawElementProviderFragment ElementProviderFromPoint(double x, double y)
			{
				return this.HitTest((int)x, (int)y);
			}

			// Token: 0x06006072 RID: 24690 RVA: 0x000E90F0 File Offset: 0x000E72F0
			internal override UnsafeNativeMethods.IRawElementProviderFragment GetFocus()
			{
				return this.GetFocused();
			}
		}
	}
}
