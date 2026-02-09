using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Design;
using System.Globalization;
using System.Runtime.InteropServices;
using System.Text;
using System.Windows.Forms.Layout;

namespace System.Windows.Forms
{
	// Token: 0x0200038C RID: 908
	[ComVisible(true)]
	[ClassInterface(ClassInterfaceType.AutoDispatch)]
	[Designer("System.Windows.Forms.Design.TabPageDesigner, System.Design, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a")]
	[ToolboxItem(false)]
	[DesignTimeVisible(false)]
	[DefaultEvent("Click")]
	[DefaultProperty("Text")]
	public class TabPage : Panel
	{
		// Token: 0x060038FD RID: 14589 RVA: 0x000FEB1D File Offset: 0x000FCD1D
		public TabPage()
		{
			base.SetStyle(ControlStyles.CacheText, true);
			this.Text = null;
		}

		// Token: 0x17000E3D RID: 3645
		// (get) Token: 0x060038FE RID: 14590 RVA: 0x0000E244 File Offset: 0x0000C444
		// (set) Token: 0x060038FF RID: 14591 RVA: 0x0000704A File Offset: 0x0000524A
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

		// Token: 0x17000E3E RID: 3646
		// (get) Token: 0x06003900 RID: 14592 RVA: 0x000F77D9 File Offset: 0x000F59D9
		// (set) Token: 0x06003901 RID: 14593 RVA: 0x000F77E1 File Offset: 0x000F59E1
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public override bool AutoSize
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

		// Token: 0x140002C2 RID: 706
		// (add) Token: 0x06003902 RID: 14594 RVA: 0x000F77EA File Offset: 0x000F59EA
		// (remove) Token: 0x06003903 RID: 14595 RVA: 0x000F77F3 File Offset: 0x000F59F3
		[SRCategory("CatPropertyChanged")]
		[SRDescription("ControlOnAutoSizeChangedDescr")]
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

		// Token: 0x17000E3F RID: 3647
		// (get) Token: 0x06003904 RID: 14596 RVA: 0x000FEB44 File Offset: 0x000FCD44
		// (set) Token: 0x06003905 RID: 14597 RVA: 0x000FEB94 File Offset: 0x000FCD94
		[SRCategory("CatAppearance")]
		[SRDescription("ControlBackColorDescr")]
		public override Color BackColor
		{
			get
			{
				Color backColor = base.BackColor;
				if (backColor != Control.DefaultBackColor)
				{
					return backColor;
				}
				TabControl tabControl = this.ParentInternal as TabControl;
				if (Application.RenderWithVisualStyles && this.UseVisualStyleBackColor && tabControl != null && tabControl.Appearance == TabAppearance.Normal)
				{
					return Color.Transparent;
				}
				return backColor;
			}
			set
			{
				if (base.DesignMode)
				{
					if (value != Color.Empty)
					{
						PropertyDescriptor propertyDescriptor = TypeDescriptor.GetProperties(this)["UseVisualStyleBackColor"];
						if (propertyDescriptor != null)
						{
							propertyDescriptor.SetValue(this, false);
						}
					}
				}
				else
				{
					this.UseVisualStyleBackColor = false;
				}
				base.BackColor = value;
			}
		}

		// Token: 0x06003906 RID: 14598 RVA: 0x000FEBE7 File Offset: 0x000FCDE7
		protected override Control.ControlCollection CreateControlsInstance()
		{
			return new TabPage.TabPageControlCollection(this);
		}

		// Token: 0x17000E40 RID: 3648
		// (get) Token: 0x06003907 RID: 14599 RVA: 0x000FEBEF File Offset: 0x000FCDEF
		internal ImageList.Indexer ImageIndexer
		{
			get
			{
				if (this.imageIndexer == null)
				{
					this.imageIndexer = new ImageList.Indexer();
				}
				return this.imageIndexer;
			}
		}

		// Token: 0x17000E41 RID: 3649
		// (get) Token: 0x06003908 RID: 14600 RVA: 0x000FEC0A File Offset: 0x000FCE0A
		// (set) Token: 0x06003909 RID: 14601 RVA: 0x000FEC18 File Offset: 0x000FCE18
		[TypeConverter(typeof(ImageIndexConverter))]
		[Editor("System.Windows.Forms.Design.ImageIndexEditor, System.Design, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a", typeof(UITypeEditor))]
		[Localizable(true)]
		[RefreshProperties(RefreshProperties.Repaint)]
		[DefaultValue(-1)]
		[SRDescription("TabItemImageIndexDescr")]
		public int ImageIndex
		{
			get
			{
				return this.ImageIndexer.Index;
			}
			set
			{
				if (value < -1)
				{
					throw new ArgumentOutOfRangeException("ImageIndex", SR.GetString("InvalidLowBoundArgumentEx", new object[]
					{
						"imageIndex",
						value.ToString(CultureInfo.CurrentCulture),
						-1.ToString(CultureInfo.CurrentCulture)
					}));
				}
				TabControl tabControl = this.ParentInternal as TabControl;
				if (tabControl != null)
				{
					this.ImageIndexer.ImageList = tabControl.ImageList;
				}
				this.ImageIndexer.Index = value;
				this.UpdateParent();
			}
		}

		// Token: 0x17000E42 RID: 3650
		// (get) Token: 0x0600390A RID: 14602 RVA: 0x000FEC9E File Offset: 0x000FCE9E
		// (set) Token: 0x0600390B RID: 14603 RVA: 0x000FECAC File Offset: 0x000FCEAC
		[TypeConverter(typeof(ImageKeyConverter))]
		[Editor("System.Windows.Forms.Design.ImageIndexEditor, System.Design, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a", typeof(UITypeEditor))]
		[Localizable(true)]
		[DefaultValue("")]
		[RefreshProperties(RefreshProperties.Repaint)]
		[SRDescription("TabItemImageIndexDescr")]
		public string ImageKey
		{
			get
			{
				return this.ImageIndexer.Key;
			}
			set
			{
				this.ImageIndexer.Key = value;
				TabControl tabControl = this.ParentInternal as TabControl;
				if (tabControl != null)
				{
					this.ImageIndexer.ImageList = tabControl.ImageList;
				}
				this.UpdateParent();
			}
		}

		// Token: 0x0600390C RID: 14604 RVA: 0x000FECEB File Offset: 0x000FCEEB
		public TabPage(string text) : this()
		{
			this.Text = text;
		}

		// Token: 0x17000E43 RID: 3651
		// (get) Token: 0x0600390D RID: 14605 RVA: 0x000F77FC File Offset: 0x000F59FC
		// (set) Token: 0x0600390E RID: 14606 RVA: 0x000F7804 File Offset: 0x000F5A04
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		public override AnchorStyles Anchor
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

		// Token: 0x17000E44 RID: 3652
		// (get) Token: 0x0600390F RID: 14607 RVA: 0x000F3FEE File Offset: 0x000F21EE
		// (set) Token: 0x06003910 RID: 14608 RVA: 0x000F781E File Offset: 0x000F5A1E
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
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

		// Token: 0x140002C3 RID: 707
		// (add) Token: 0x06003911 RID: 14609 RVA: 0x000F7928 File Offset: 0x000F5B28
		// (remove) Token: 0x06003912 RID: 14610 RVA: 0x000F7931 File Offset: 0x000F5B31
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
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

		// Token: 0x17000E45 RID: 3653
		// (get) Token: 0x06003913 RID: 14611 RVA: 0x00012140 File Offset: 0x00010340
		// (set) Token: 0x06003914 RID: 14612 RVA: 0x00012148 File Offset: 0x00010348
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		public new bool Enabled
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

		// Token: 0x140002C4 RID: 708
		// (add) Token: 0x06003915 RID: 14613 RVA: 0x000FECFA File Offset: 0x000FCEFA
		// (remove) Token: 0x06003916 RID: 14614 RVA: 0x000FED03 File Offset: 0x000FCF03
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

		// Token: 0x17000E46 RID: 3654
		// (get) Token: 0x06003917 RID: 14615 RVA: 0x000FED0C File Offset: 0x000FCF0C
		// (set) Token: 0x06003918 RID: 14616 RVA: 0x000FED14 File Offset: 0x000FCF14
		[DefaultValue(false)]
		[SRCategory("CatAppearance")]
		[SRDescription("TabItemUseVisualStyleBackColorDescr")]
		public bool UseVisualStyleBackColor
		{
			get
			{
				return this.useVisualStyleBackColor;
			}
			set
			{
				this.useVisualStyleBackColor = value;
				base.Invalidate(true);
			}
		}

		// Token: 0x17000E47 RID: 3655
		// (get) Token: 0x06003919 RID: 14617 RVA: 0x000A95A1 File Offset: 0x000A77A1
		// (set) Token: 0x0600391A RID: 14618 RVA: 0x000A95A9 File Offset: 0x000A77A9
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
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

		// Token: 0x140002C5 RID: 709
		// (add) Token: 0x0600391B RID: 14619 RVA: 0x000F793A File Offset: 0x000F5B3A
		// (remove) Token: 0x0600391C RID: 14620 RVA: 0x000F7943 File Offset: 0x000F5B43
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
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

		// Token: 0x17000E48 RID: 3656
		// (get) Token: 0x0600391D RID: 14621 RVA: 0x000204B7 File Offset: 0x0001E6B7
		// (set) Token: 0x0600391E RID: 14622 RVA: 0x000F7877 File Offset: 0x000F5A77
		[DefaultValue(typeof(Size), "0, 0")]
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		public override Size MaximumSize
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

		// Token: 0x17000E49 RID: 3657
		// (get) Token: 0x0600391F RID: 14623 RVA: 0x000204D4 File Offset: 0x0001E6D4
		// (set) Token: 0x06003920 RID: 14624 RVA: 0x000F786E File Offset: 0x000F5A6E
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		public override Size MinimumSize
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

		// Token: 0x17000E4A RID: 3658
		// (get) Token: 0x06003921 RID: 14625 RVA: 0x000FED24 File Offset: 0x000FCF24
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		public new Size PreferredSize
		{
			get
			{
				return base.PreferredSize;
			}
		}

		// Token: 0x17000E4B RID: 3659
		// (get) Token: 0x06003922 RID: 14626 RVA: 0x000AA342 File Offset: 0x000A8542
		// (set) Token: 0x06003923 RID: 14627 RVA: 0x000AA34A File Offset: 0x000A854A
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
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

		// Token: 0x17000E4C RID: 3660
		// (get) Token: 0x06003924 RID: 14628 RVA: 0x0000E244 File Offset: 0x0000C444
		internal override bool RenderTransparencyWithVisualStyles
		{
			get
			{
				return true;
			}
		}

		// Token: 0x140002C6 RID: 710
		// (add) Token: 0x06003925 RID: 14629 RVA: 0x000AA353 File Offset: 0x000A8553
		// (remove) Token: 0x06003926 RID: 14630 RVA: 0x000AA35C File Offset: 0x000A855C
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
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

		// Token: 0x17000E4D RID: 3661
		// (get) Token: 0x06003927 RID: 14631 RVA: 0x000F78C0 File Offset: 0x000F5AC0
		// (set) Token: 0x06003928 RID: 14632 RVA: 0x000F78C8 File Offset: 0x000F5AC8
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

		// Token: 0x140002C7 RID: 711
		// (add) Token: 0x06003929 RID: 14633 RVA: 0x000AA376 File Offset: 0x000A8576
		// (remove) Token: 0x0600392A RID: 14634 RVA: 0x000AA37F File Offset: 0x000A857F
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

		// Token: 0x17000E4E RID: 3662
		// (get) Token: 0x0600392B RID: 14635 RVA: 0x000FED2C File Offset: 0x000FCF2C
		// (set) Token: 0x0600392C RID: 14636 RVA: 0x000FED34 File Offset: 0x000FCF34
		[Localizable(true)]
		[Browsable(true)]
		[EditorBrowsable(EditorBrowsableState.Always)]
		public override string Text
		{
			get
			{
				return base.Text;
			}
			set
			{
				base.Text = value;
				this.UpdateParent();
			}
		}

		// Token: 0x140002C8 RID: 712
		// (add) Token: 0x0600392D RID: 14637 RVA: 0x000FED43 File Offset: 0x000FCF43
		// (remove) Token: 0x0600392E RID: 14638 RVA: 0x000FED4C File Offset: 0x000FCF4C
		[Browsable(true)]
		[EditorBrowsable(EditorBrowsableState.Always)]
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

		// Token: 0x17000E4F RID: 3663
		// (get) Token: 0x0600392F RID: 14639 RVA: 0x000FED55 File Offset: 0x000FCF55
		// (set) Token: 0x06003930 RID: 14640 RVA: 0x000FED5D File Offset: 0x000FCF5D
		[DefaultValue("")]
		[Localizable(true)]
		[SRDescription("TabItemToolTipTextDescr")]
		public string ToolTipText
		{
			get
			{
				return this.toolTipText;
			}
			set
			{
				if (value == null)
				{
					value = "";
				}
				if (value == this.toolTipText)
				{
					return;
				}
				this.toolTipText = value;
				this.UpdateParent();
			}
		}

		// Token: 0x17000E50 RID: 3664
		// (get) Token: 0x06003931 RID: 14641 RVA: 0x000F78D1 File Offset: 0x000F5AD1
		// (set) Token: 0x06003932 RID: 14642 RVA: 0x000F78D9 File Offset: 0x000F5AD9
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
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

		// Token: 0x140002C9 RID: 713
		// (add) Token: 0x06003933 RID: 14643 RVA: 0x000F7916 File Offset: 0x000F5B16
		// (remove) Token: 0x06003934 RID: 14644 RVA: 0x000F791F File Offset: 0x000F5B1F
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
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

		// Token: 0x06003935 RID: 14645 RVA: 0x000FED85 File Offset: 0x000FCF85
		internal override void AssignParent(Control value)
		{
			if (value != null && !(value is TabControl))
			{
				throw new ArgumentException(SR.GetString("TABCONTROLTabPageNotOnTabControl", new object[]
				{
					value.GetType().FullName
				}));
			}
			base.AssignParent(value);
		}

		// Token: 0x06003936 RID: 14646 RVA: 0x000FEDC0 File Offset: 0x000FCFC0
		public static TabPage GetTabPageOfComponent(object comp)
		{
			if (!(comp is Control))
			{
				return null;
			}
			Control control = (Control)comp;
			while (control != null && !(control is TabPage))
			{
				control = control.ParentInternal;
			}
			return (TabPage)control;
		}

		// Token: 0x06003937 RID: 14647 RVA: 0x000FEDF8 File Offset: 0x000FCFF8
		internal NativeMethods.TCITEM_T GetTCITEM()
		{
			NativeMethods.TCITEM_T tcitem_T = new NativeMethods.TCITEM_T();
			tcitem_T.mask = 0;
			tcitem_T.pszText = null;
			tcitem_T.cchTextMax = 0;
			tcitem_T.lParam = IntPtr.Zero;
			string text = this.Text;
			this.PrefixAmpersands(ref text);
			if (text != null)
			{
				tcitem_T.mask |= 1;
				tcitem_T.pszText = text;
				tcitem_T.cchTextMax = text.Length;
			}
			int imageIndex = this.ImageIndex;
			tcitem_T.mask |= 2;
			tcitem_T.iImage = this.ImageIndexer.ActualIndex;
			return tcitem_T;
		}

		// Token: 0x06003938 RID: 14648 RVA: 0x000FEE88 File Offset: 0x000FD088
		private void PrefixAmpersands(ref string value)
		{
			if (value == null || value.Length == 0)
			{
				return;
			}
			if (value.IndexOf('&') < 0)
			{
				return;
			}
			StringBuilder stringBuilder = new StringBuilder();
			for (int i = 0; i < value.Length; i++)
			{
				if (value[i] == '&')
				{
					if (i < value.Length - 1 && value[i + 1] == '&')
					{
						i++;
					}
					stringBuilder.Append("&&");
				}
				else
				{
					stringBuilder.Append(value[i]);
				}
			}
			value = stringBuilder.ToString();
		}

		// Token: 0x06003939 RID: 14649 RVA: 0x000FEF17 File Offset: 0x000FD117
		internal void FireLeave(EventArgs e)
		{
			this.leaveFired = true;
			this.OnLeave(e);
		}

		// Token: 0x0600393A RID: 14650 RVA: 0x000FEF27 File Offset: 0x000FD127
		internal void FireEnter(EventArgs e)
		{
			this.enterFired = true;
			this.OnEnter(e);
		}

		// Token: 0x0600393B RID: 14651 RVA: 0x000FEF38 File Offset: 0x000FD138
		protected override void OnEnter(EventArgs e)
		{
			TabControl tabControl = this.ParentInternal as TabControl;
			if (tabControl != null)
			{
				if (this.enterFired)
				{
					base.OnEnter(e);
				}
				this.enterFired = false;
			}
		}

		// Token: 0x0600393C RID: 14652 RVA: 0x000FEF6C File Offset: 0x000FD16C
		protected override void OnLeave(EventArgs e)
		{
			TabControl tabControl = this.ParentInternal as TabControl;
			if (tabControl != null)
			{
				if (this.leaveFired)
				{
					base.OnLeave(e);
				}
				this.leaveFired = false;
			}
		}

		// Token: 0x0600393D RID: 14653 RVA: 0x000FEFA0 File Offset: 0x000FD1A0
		protected override void OnPaintBackground(PaintEventArgs e)
		{
			TabControl tabControl = this.ParentInternal as TabControl;
			if (Application.RenderWithVisualStyles && this.UseVisualStyleBackColor && tabControl != null && tabControl.Appearance == TabAppearance.Normal)
			{
				Color backColor = this.UseVisualStyleBackColor ? Color.Transparent : this.BackColor;
				Rectangle rectangle = LayoutUtils.InflateRect(this.DisplayRectangle, base.Padding);
				Rectangle bounds = new Rectangle(rectangle.X - 4, rectangle.Y - 2, rectangle.Width + 8, rectangle.Height + 6);
				TabRenderer.DrawTabPage(e.Graphics, bounds);
				if (this.BackgroundImage != null)
				{
					ControlPaint.DrawBackgroundImage(e.Graphics, this.BackgroundImage, backColor, this.BackgroundImageLayout, rectangle, rectangle, this.DisplayRectangle.Location);
					return;
				}
			}
			else
			{
				base.OnPaintBackground(e);
			}
		}

		// Token: 0x0600393E RID: 14654 RVA: 0x000FF078 File Offset: 0x000FD278
		protected override void SetBoundsCore(int x, int y, int width, int height, BoundsSpecified specified)
		{
			Control parentInternal = this.ParentInternal;
			if (parentInternal is TabControl && parentInternal.IsHandleCreated)
			{
				Rectangle displayRectangle = parentInternal.DisplayRectangle;
				base.SetBoundsCore(displayRectangle.X, displayRectangle.Y, displayRectangle.Width, displayRectangle.Height, (specified == BoundsSpecified.None) ? BoundsSpecified.None : BoundsSpecified.All);
				return;
			}
			base.SetBoundsCore(x, y, width, height, specified);
		}

		// Token: 0x0600393F RID: 14655 RVA: 0x000AE55D File Offset: 0x000AC75D
		[EditorBrowsable(EditorBrowsableState.Never)]
		private bool ShouldSerializeLocation()
		{
			return base.Left != 0 || base.Top != 0;
		}

		// Token: 0x06003940 RID: 14656 RVA: 0x000FF0DC File Offset: 0x000FD2DC
		public override string ToString()
		{
			return "TabPage: {" + this.Text + "}";
		}

		// Token: 0x06003941 RID: 14657 RVA: 0x000FF0F4 File Offset: 0x000FD2F4
		internal void UpdateParent()
		{
			TabControl tabControl = this.ParentInternal as TabControl;
			if (tabControl != null)
			{
				tabControl.UpdateTab(this);
			}
		}

		// Token: 0x04002280 RID: 8832
		private ImageList.Indexer imageIndexer;

		// Token: 0x04002281 RID: 8833
		private string toolTipText = "";

		// Token: 0x04002282 RID: 8834
		private bool enterFired;

		// Token: 0x04002283 RID: 8835
		private bool leaveFired;

		// Token: 0x04002284 RID: 8836
		private bool useVisualStyleBackColor;

		// Token: 0x02000726 RID: 1830
		[ComVisible(false)]
		public class TabPageControlCollection : Control.ControlCollection
		{
			// Token: 0x060060B1 RID: 24753 RVA: 0x0018C393 File Offset: 0x0018A593
			public TabPageControlCollection(TabPage owner) : base(owner)
			{
			}

			// Token: 0x060060B2 RID: 24754 RVA: 0x0018C39C File Offset: 0x0018A59C
			public override void Add(Control value)
			{
				if (value is TabPage)
				{
					throw new ArgumentException(SR.GetString("TABCONTROLTabPageOnTabPage"));
				}
				base.Add(value);
			}
		}
	}
}
