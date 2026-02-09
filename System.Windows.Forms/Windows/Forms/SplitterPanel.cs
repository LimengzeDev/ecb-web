using System;
using System.ComponentModel;
using System.Drawing;
using System.Runtime.InteropServices;

namespace System.Windows.Forms
{
	// Token: 0x02000362 RID: 866
	[ComVisible(true)]
	[ClassInterface(ClassInterfaceType.AutoDispatch)]
	[Docking(DockingBehavior.Never)]
	[Designer("System.Windows.Forms.Design.SplitterPanelDesigner, System.Design, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a")]
	[ToolboxItem(false)]
	public sealed class SplitterPanel : Panel
	{
		// Token: 0x06003640 RID: 13888 RVA: 0x000F77B0 File Offset: 0x000F59B0
		public SplitterPanel(SplitContainer owner)
		{
			this.owner = owner;
			base.SetStyle(ControlStyles.ResizeRedraw, true);
		}

		// Token: 0x17000D39 RID: 3385
		// (get) Token: 0x06003641 RID: 13889 RVA: 0x000F77C8 File Offset: 0x000F59C8
		// (set) Token: 0x06003642 RID: 13890 RVA: 0x000F77D0 File Offset: 0x000F59D0
		internal bool Collapsed
		{
			get
			{
				return this.collapsed;
			}
			set
			{
				this.collapsed = value;
			}
		}

		// Token: 0x17000D3A RID: 3386
		// (get) Token: 0x06003643 RID: 13891 RVA: 0x000F77D9 File Offset: 0x000F59D9
		// (set) Token: 0x06003644 RID: 13892 RVA: 0x000F77E1 File Offset: 0x000F59E1
		[EditorBrowsable(EditorBrowsableState.Never)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public new bool AutoSize
		{
			get
			{
				return base.AutoSize;
			}
			set
			{
				base.AutoSize = value;
			}
		}

		// Token: 0x140002A5 RID: 677
		// (add) Token: 0x06003645 RID: 13893 RVA: 0x000F77EA File Offset: 0x000F59EA
		// (remove) Token: 0x06003646 RID: 13894 RVA: 0x000F77F3 File Offset: 0x000F59F3
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		public new event EventHandler AutoSizeChanged
		{
			add
			{
				base.AutoSizeChanged += value;
			}
			remove
			{
				base.AutoSizeChanged -= value;
			}
		}

		// Token: 0x17000D3B RID: 3387
		// (get) Token: 0x06003647 RID: 13895 RVA: 0x0000E244 File Offset: 0x0000C444
		// (set) Token: 0x06003648 RID: 13896 RVA: 0x0000704A File Offset: 0x0000524A
		[EditorBrowsable(EditorBrowsableState.Never)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		[Localizable(false)]
		public override AutoSizeMode AutoSizeMode
		{
			get
			{
				return AutoSizeMode.GrowOnly;
			}
			set
			{
			}
		}

		// Token: 0x17000D3C RID: 3388
		// (get) Token: 0x06003649 RID: 13897 RVA: 0x000F77FC File Offset: 0x000F59FC
		// (set) Token: 0x0600364A RID: 13898 RVA: 0x000F7804 File Offset: 0x000F5A04
		[EditorBrowsable(EditorBrowsableState.Never)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public new AnchorStyles Anchor
		{
			get
			{
				return base.Anchor;
			}
			set
			{
				base.Anchor = value;
			}
		}

		// Token: 0x17000D3D RID: 3389
		// (get) Token: 0x0600364B RID: 13899 RVA: 0x000F780D File Offset: 0x000F5A0D
		// (set) Token: 0x0600364C RID: 13900 RVA: 0x000F7815 File Offset: 0x000F5A15
		[EditorBrowsable(EditorBrowsableState.Never)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public new BorderStyle BorderStyle
		{
			get
			{
				return base.BorderStyle;
			}
			set
			{
				base.BorderStyle = value;
			}
		}

		// Token: 0x17000D3E RID: 3390
		// (get) Token: 0x0600364D RID: 13901 RVA: 0x000F3FEE File Offset: 0x000F21EE
		// (set) Token: 0x0600364E RID: 13902 RVA: 0x000F781E File Offset: 0x000F5A1E
		[EditorBrowsable(EditorBrowsableState.Never)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public new DockStyle Dock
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

		// Token: 0x17000D3F RID: 3391
		// (get) Token: 0x0600364F RID: 13903 RVA: 0x000F7827 File Offset: 0x000F5A27
		[EditorBrowsable(EditorBrowsableState.Never)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public new ScrollableControl.DockPaddingEdges DockPadding
		{
			get
			{
				return base.DockPadding;
			}
		}

		// Token: 0x17000D40 RID: 3392
		// (get) Token: 0x06003650 RID: 13904 RVA: 0x000F782F File Offset: 0x000F5A2F
		// (set) Token: 0x06003651 RID: 13905 RVA: 0x000F7841 File Offset: 0x000F5A41
		[SRCategory("CatLayout")]
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Always)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[SRDescription("ControlHeightDescr")]
		public new int Height
		{
			get
			{
				if (this.Collapsed)
				{
					return 0;
				}
				return base.Height;
			}
			set
			{
				throw new NotSupportedException(SR.GetString("SplitContainerPanelHeight"));
			}
		}

		// Token: 0x17000D41 RID: 3393
		// (get) Token: 0x06003652 RID: 13906 RVA: 0x000F7852 File Offset: 0x000F5A52
		// (set) Token: 0x06003653 RID: 13907 RVA: 0x000F785A File Offset: 0x000F5A5A
		internal int HeightInternal
		{
			get
			{
				return base.Height;
			}
			set
			{
				base.Height = value;
			}
		}

		// Token: 0x17000D42 RID: 3394
		// (get) Token: 0x06003654 RID: 13908 RVA: 0x000A95A1 File Offset: 0x000A77A1
		// (set) Token: 0x06003655 RID: 13909 RVA: 0x000A95A9 File Offset: 0x000A77A9
		[EditorBrowsable(EditorBrowsableState.Never)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public new Point Location
		{
			get
			{
				return base.Location;
			}
			set
			{
				base.Location = value;
			}
		}

		// Token: 0x17000D43 RID: 3395
		// (get) Token: 0x06003656 RID: 13910 RVA: 0x000F7863 File Offset: 0x000F5A63
		protected override Padding DefaultMargin
		{
			get
			{
				return new Padding(0, 0, 0, 0);
			}
		}

		// Token: 0x17000D44 RID: 3396
		// (get) Token: 0x06003657 RID: 13911 RVA: 0x000204D4 File Offset: 0x0001E6D4
		// (set) Token: 0x06003658 RID: 13912 RVA: 0x000F786E File Offset: 0x000F5A6E
		[EditorBrowsable(EditorBrowsableState.Never)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public new Size MinimumSize
		{
			get
			{
				return base.MinimumSize;
			}
			set
			{
				base.MinimumSize = value;
			}
		}

		// Token: 0x17000D45 RID: 3397
		// (get) Token: 0x06003659 RID: 13913 RVA: 0x000204B7 File Offset: 0x0001E6B7
		// (set) Token: 0x0600365A RID: 13914 RVA: 0x000F7877 File Offset: 0x000F5A77
		[EditorBrowsable(EditorBrowsableState.Never)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public new Size MaximumSize
		{
			get
			{
				return base.MaximumSize;
			}
			set
			{
				base.MaximumSize = value;
			}
		}

		// Token: 0x17000D46 RID: 3398
		// (get) Token: 0x0600365B RID: 13915 RVA: 0x000F7880 File Offset: 0x000F5A80
		// (set) Token: 0x0600365C RID: 13916 RVA: 0x000F7888 File Offset: 0x000F5A88
		[EditorBrowsable(EditorBrowsableState.Never)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public new string Name
		{
			get
			{
				return base.Name;
			}
			set
			{
				base.Name = value;
			}
		}

		// Token: 0x17000D47 RID: 3399
		// (get) Token: 0x0600365D RID: 13917 RVA: 0x000F7891 File Offset: 0x000F5A91
		internal SplitContainer Owner
		{
			get
			{
				return this.owner;
			}
		}

		// Token: 0x17000D48 RID: 3400
		// (get) Token: 0x0600365E RID: 13918 RVA: 0x000F7899 File Offset: 0x000F5A99
		// (set) Token: 0x0600365F RID: 13919 RVA: 0x000F78A1 File Offset: 0x000F5AA1
		[EditorBrowsable(EditorBrowsableState.Never)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public new Control Parent
		{
			get
			{
				return base.Parent;
			}
			set
			{
				base.Parent = value;
			}
		}

		// Token: 0x17000D49 RID: 3401
		// (get) Token: 0x06003660 RID: 13920 RVA: 0x000F78AA File Offset: 0x000F5AAA
		// (set) Token: 0x06003661 RID: 13921 RVA: 0x000AA287 File Offset: 0x000A8487
		[EditorBrowsable(EditorBrowsableState.Never)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public new Size Size
		{
			get
			{
				if (this.Collapsed)
				{
					return Size.Empty;
				}
				return base.Size;
			}
			set
			{
				base.Size = value;
			}
		}

		// Token: 0x17000D4A RID: 3402
		// (get) Token: 0x06003662 RID: 13922 RVA: 0x000AA342 File Offset: 0x000A8542
		// (set) Token: 0x06003663 RID: 13923 RVA: 0x000AA34A File Offset: 0x000A854A
		[EditorBrowsable(EditorBrowsableState.Never)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public new int TabIndex
		{
			get
			{
				return base.TabIndex;
			}
			set
			{
				base.TabIndex = value;
			}
		}

		// Token: 0x17000D4B RID: 3403
		// (get) Token: 0x06003664 RID: 13924 RVA: 0x000F78C0 File Offset: 0x000F5AC0
		// (set) Token: 0x06003665 RID: 13925 RVA: 0x000F78C8 File Offset: 0x000F5AC8
		[EditorBrowsable(EditorBrowsableState.Never)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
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

		// Token: 0x17000D4C RID: 3404
		// (get) Token: 0x06003666 RID: 13926 RVA: 0x000F78D1 File Offset: 0x000F5AD1
		// (set) Token: 0x06003667 RID: 13927 RVA: 0x000F78D9 File Offset: 0x000F5AD9
		[EditorBrowsable(EditorBrowsableState.Never)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public new bool Visible
		{
			get
			{
				return base.Visible;
			}
			set
			{
				base.Visible = value;
			}
		}

		// Token: 0x17000D4D RID: 3405
		// (get) Token: 0x06003668 RID: 13928 RVA: 0x000F78E2 File Offset: 0x000F5AE2
		// (set) Token: 0x06003669 RID: 13929 RVA: 0x000F78F4 File Offset: 0x000F5AF4
		[SRCategory("CatLayout")]
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Always)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[SRDescription("ControlWidthDescr")]
		public new int Width
		{
			get
			{
				if (this.Collapsed)
				{
					return 0;
				}
				return base.Width;
			}
			set
			{
				throw new NotSupportedException(SR.GetString("SplitContainerPanelWidth"));
			}
		}

		// Token: 0x17000D4E RID: 3406
		// (get) Token: 0x0600366A RID: 13930 RVA: 0x000F7905 File Offset: 0x000F5B05
		// (set) Token: 0x0600366B RID: 13931 RVA: 0x000F790D File Offset: 0x000F5B0D
		internal int WidthInternal
		{
			get
			{
				return base.Width;
			}
			set
			{
				base.Width = value;
			}
		}

		// Token: 0x140002A6 RID: 678
		// (add) Token: 0x0600366C RID: 13932 RVA: 0x000F7916 File Offset: 0x000F5B16
		// (remove) Token: 0x0600366D RID: 13933 RVA: 0x000F791F File Offset: 0x000F5B1F
		[EditorBrowsable(EditorBrowsableState.Never)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public new event EventHandler VisibleChanged
		{
			add
			{
				base.VisibleChanged += value;
			}
			remove
			{
				base.VisibleChanged -= value;
			}
		}

		// Token: 0x140002A7 RID: 679
		// (add) Token: 0x0600366E RID: 13934 RVA: 0x000F7928 File Offset: 0x000F5B28
		// (remove) Token: 0x0600366F RID: 13935 RVA: 0x000F7931 File Offset: 0x000F5B31
		[EditorBrowsable(EditorBrowsableState.Never)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public new event EventHandler DockChanged
		{
			add
			{
				base.DockChanged += value;
			}
			remove
			{
				base.DockChanged -= value;
			}
		}

		// Token: 0x140002A8 RID: 680
		// (add) Token: 0x06003670 RID: 13936 RVA: 0x000F793A File Offset: 0x000F5B3A
		// (remove) Token: 0x06003671 RID: 13937 RVA: 0x000F7943 File Offset: 0x000F5B43
		[EditorBrowsable(EditorBrowsableState.Never)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public new event EventHandler LocationChanged
		{
			add
			{
				base.LocationChanged += value;
			}
			remove
			{
				base.LocationChanged -= value;
			}
		}

		// Token: 0x140002A9 RID: 681
		// (add) Token: 0x06003672 RID: 13938 RVA: 0x000AA353 File Offset: 0x000A8553
		// (remove) Token: 0x06003673 RID: 13939 RVA: 0x000AA35C File Offset: 0x000A855C
		[EditorBrowsable(EditorBrowsableState.Never)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public new event EventHandler TabIndexChanged
		{
			add
			{
				base.TabIndexChanged += value;
			}
			remove
			{
				base.TabIndexChanged -= value;
			}
		}

		// Token: 0x140002AA RID: 682
		// (add) Token: 0x06003674 RID: 13940 RVA: 0x000AA376 File Offset: 0x000A8576
		// (remove) Token: 0x06003675 RID: 13941 RVA: 0x000AA37F File Offset: 0x000A857F
		[EditorBrowsable(EditorBrowsableState.Never)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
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

		// Token: 0x040021B6 RID: 8630
		private SplitContainer owner;

		// Token: 0x040021B7 RID: 8631
		private bool collapsed;
	}
}
