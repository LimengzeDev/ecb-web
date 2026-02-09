using System;
using System.ComponentModel;
using System.Drawing;
using System.Globalization;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using System.Windows.Forms.Layout;

namespace System.Windows.Forms
{
	// Token: 0x020003FE RID: 1022
	[ComVisible(true)]
	[ClassInterface(ClassInterfaceType.AutoDispatch)]
	[DefaultProperty("Value")]
	[DefaultEvent("Scroll")]
	[DefaultBindingProperty("Value")]
	[Designer("System.Windows.Forms.Design.TrackBarDesigner, System.Design, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a")]
	[SRDescription("DescriptionTrackBar")]
	public class TrackBar : Control, ISupportInitialize
	{
		// Token: 0x0600456D RID: 17773 RVA: 0x001293EC File Offset: 0x001275EC
		public TrackBar()
		{
			base.SetStyle(ControlStyles.UserPaint, false);
			base.SetStyle(ControlStyles.UseTextForAccessibility, false);
			this.requestedDim = this.PreferredDimension;
		}

		// Token: 0x1700115F RID: 4447
		// (get) Token: 0x0600456E RID: 17774 RVA: 0x0012944A File Offset: 0x0012764A
		// (set) Token: 0x0600456F RID: 17775 RVA: 0x00129454 File Offset: 0x00127654
		[SRCategory("CatBehavior")]
		[DefaultValue(true)]
		[SRDescription("TrackBarAutoSizeDescr")]
		[Browsable(true)]
		[EditorBrowsable(EditorBrowsableState.Always)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
		public override bool AutoSize
		{
			get
			{
				return this.autoSize;
			}
			set
			{
				if (this.autoSize != value)
				{
					this.autoSize = value;
					if (this.orientation == Orientation.Horizontal)
					{
						base.SetStyle(ControlStyles.FixedHeight, this.autoSize);
						base.SetStyle(ControlStyles.FixedWidth, false);
					}
					else
					{
						base.SetStyle(ControlStyles.FixedWidth, this.autoSize);
						base.SetStyle(ControlStyles.FixedHeight, false);
					}
					this.AdjustSize();
					this.OnAutoSizeChanged(EventArgs.Empty);
				}
			}
		}

		// Token: 0x14000387 RID: 903
		// (add) Token: 0x06004570 RID: 17776 RVA: 0x0001BB0E File Offset: 0x00019D0E
		// (remove) Token: 0x06004571 RID: 17777 RVA: 0x0001BB17 File Offset: 0x00019D17
		[SRCategory("CatPropertyChanged")]
		[SRDescription("ControlOnAutoSizeChangedDescr")]
		[Browsable(true)]
		[EditorBrowsable(EditorBrowsableState.Always)]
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

		// Token: 0x17001160 RID: 4448
		// (get) Token: 0x06004572 RID: 17778 RVA: 0x000120A2 File Offset: 0x000102A2
		// (set) Token: 0x06004573 RID: 17779 RVA: 0x000120AA File Offset: 0x000102AA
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

		// Token: 0x14000388 RID: 904
		// (add) Token: 0x06004574 RID: 17780 RVA: 0x0001FE61 File Offset: 0x0001E061
		// (remove) Token: 0x06004575 RID: 17781 RVA: 0x0001FE6A File Offset: 0x0001E06A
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

		// Token: 0x17001161 RID: 4449
		// (get) Token: 0x06004576 RID: 17782 RVA: 0x000120B3 File Offset: 0x000102B3
		// (set) Token: 0x06004577 RID: 17783 RVA: 0x000120BB File Offset: 0x000102BB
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

		// Token: 0x14000389 RID: 905
		// (add) Token: 0x06004578 RID: 17784 RVA: 0x0001FE73 File Offset: 0x0001E073
		// (remove) Token: 0x06004579 RID: 17785 RVA: 0x0001FE7C File Offset: 0x0001E07C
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

		// Token: 0x17001162 RID: 4450
		// (get) Token: 0x0600457A RID: 17786 RVA: 0x001294BC File Offset: 0x001276BC
		protected override CreateParams CreateParams
		{
			[SecurityPermission(SecurityAction.LinkDemand, Flags = SecurityPermissionFlag.UnmanagedCode)]
			get
			{
				CreateParams createParams = base.CreateParams;
				createParams.ClassName = "msctls_trackbar32";
				switch (this.tickStyle)
				{
				case TickStyle.None:
					createParams.Style |= 16;
					break;
				case TickStyle.TopLeft:
					createParams.Style |= 5;
					break;
				case TickStyle.BottomRight:
					createParams.Style |= 1;
					break;
				case TickStyle.Both:
					createParams.Style |= 9;
					break;
				}
				if (this.orientation == Orientation.Vertical)
				{
					createParams.Style |= 2;
				}
				if (this.RightToLeft == RightToLeft.Yes && this.RightToLeftLayout)
				{
					createParams.ExStyle |= 5242880;
					createParams.ExStyle &= -28673;
				}
				return createParams;
			}
		}

		// Token: 0x17001163 RID: 4451
		// (get) Token: 0x0600457B RID: 17787 RVA: 0x0001BC73 File Offset: 0x00019E73
		protected override ImeMode DefaultImeMode
		{
			get
			{
				return ImeMode.Disable;
			}
		}

		// Token: 0x17001164 RID: 4452
		// (get) Token: 0x0600457C RID: 17788 RVA: 0x00129587 File Offset: 0x00127787
		protected override Size DefaultSize
		{
			get
			{
				return new Size(104, this.PreferredDimension);
			}
		}

		// Token: 0x17001165 RID: 4453
		// (get) Token: 0x0600457D RID: 17789 RVA: 0x000A2F02 File Offset: 0x000A1102
		// (set) Token: 0x0600457E RID: 17790 RVA: 0x000A2F0A File Offset: 0x000A110A
		[EditorBrowsable(EditorBrowsableState.Never)]
		protected override bool DoubleBuffered
		{
			get
			{
				return base.DoubleBuffered;
			}
			set
			{
				base.DoubleBuffered = value;
			}
		}

		// Token: 0x17001166 RID: 4454
		// (get) Token: 0x0600457F RID: 17791 RVA: 0x00012151 File Offset: 0x00010351
		// (set) Token: 0x06004580 RID: 17792 RVA: 0x00012159 File Offset: 0x00010359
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

		// Token: 0x1400038A RID: 906
		// (add) Token: 0x06004581 RID: 17793 RVA: 0x000529C8 File Offset: 0x00050BC8
		// (remove) Token: 0x06004582 RID: 17794 RVA: 0x000529D1 File Offset: 0x00050BD1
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

		// Token: 0x17001167 RID: 4455
		// (get) Token: 0x06004583 RID: 17795 RVA: 0x00129596 File Offset: 0x00127796
		// (set) Token: 0x06004584 RID: 17796 RVA: 0x0000704A File Offset: 0x0000524A
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		public override Color ForeColor
		{
			get
			{
				return SystemColors.WindowText;
			}
			set
			{
			}
		}

		// Token: 0x1400038B RID: 907
		// (add) Token: 0x06004585 RID: 17797 RVA: 0x000529B6 File Offset: 0x00050BB6
		// (remove) Token: 0x06004586 RID: 17798 RVA: 0x000529BF File Offset: 0x00050BBF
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

		// Token: 0x17001168 RID: 4456
		// (get) Token: 0x06004587 RID: 17799 RVA: 0x000120C4 File Offset: 0x000102C4
		// (set) Token: 0x06004588 RID: 17800 RVA: 0x000120CC File Offset: 0x000102CC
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

		// Token: 0x1400038C RID: 908
		// (add) Token: 0x06004589 RID: 17801 RVA: 0x0001C00C File Offset: 0x0001A20C
		// (remove) Token: 0x0600458A RID: 17802 RVA: 0x0001C015 File Offset: 0x0001A215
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

		// Token: 0x17001169 RID: 4457
		// (get) Token: 0x0600458B RID: 17803 RVA: 0x0012959D File Offset: 0x0012779D
		// (set) Token: 0x0600458C RID: 17804 RVA: 0x001295A8 File Offset: 0x001277A8
		[SRCategory("CatBehavior")]
		[DefaultValue(5)]
		[SRDescription("TrackBarLargeChangeDescr")]
		public int LargeChange
		{
			get
			{
				return this.largeChange;
			}
			set
			{
				if (value < 0)
				{
					throw new ArgumentOutOfRangeException("LargeChange", SR.GetString("TrackBarLargeChangeError", new object[]
					{
						value
					}));
				}
				if (this.largeChange != value)
				{
					this.largeChange = value;
					if (base.IsHandleCreated)
					{
						base.SendMessage(1045, 0, value);
					}
				}
			}
		}

		// Token: 0x1700116A RID: 4458
		// (get) Token: 0x0600458D RID: 17805 RVA: 0x00129603 File Offset: 0x00127803
		// (set) Token: 0x0600458E RID: 17806 RVA: 0x0012960B File Offset: 0x0012780B
		[SRCategory("CatBehavior")]
		[DefaultValue(10)]
		[RefreshProperties(RefreshProperties.All)]
		[SRDescription("TrackBarMaximumDescr")]
		public int Maximum
		{
			get
			{
				return this.maximum;
			}
			set
			{
				if (this.maximum != value)
				{
					if (value < this.minimum)
					{
						this.minimum = value;
					}
					this.SetRange(this.minimum, value);
				}
			}
		}

		// Token: 0x1700116B RID: 4459
		// (get) Token: 0x0600458F RID: 17807 RVA: 0x00129633 File Offset: 0x00127833
		// (set) Token: 0x06004590 RID: 17808 RVA: 0x0012963B File Offset: 0x0012783B
		[SRCategory("CatBehavior")]
		[DefaultValue(0)]
		[RefreshProperties(RefreshProperties.All)]
		[SRDescription("TrackBarMinimumDescr")]
		public int Minimum
		{
			get
			{
				return this.minimum;
			}
			set
			{
				if (this.minimum != value)
				{
					if (value > this.maximum)
					{
						this.maximum = value;
					}
					this.SetRange(value, this.maximum);
				}
			}
		}

		// Token: 0x1700116C RID: 4460
		// (get) Token: 0x06004591 RID: 17809 RVA: 0x00129663 File Offset: 0x00127863
		// (set) Token: 0x06004592 RID: 17810 RVA: 0x0012966C File Offset: 0x0012786C
		[SRCategory("CatAppearance")]
		[DefaultValue(Orientation.Horizontal)]
		[Localizable(true)]
		[SRDescription("TrackBarOrientationDescr")]
		public Orientation Orientation
		{
			get
			{
				return this.orientation;
			}
			set
			{
				if (!ClientUtils.IsEnumValid(value, (int)value, 0, 1))
				{
					throw new InvalidEnumArgumentException("value", (int)value, typeof(Orientation));
				}
				if (this.orientation != value)
				{
					this.orientation = value;
					if (this.orientation == Orientation.Horizontal)
					{
						base.SetStyle(ControlStyles.FixedHeight, this.autoSize);
						base.SetStyle(ControlStyles.FixedWidth, false);
						base.Width = this.requestedDim;
					}
					else
					{
						base.SetStyle(ControlStyles.FixedHeight, false);
						base.SetStyle(ControlStyles.FixedWidth, this.autoSize);
						base.Height = this.requestedDim;
					}
					if (base.IsHandleCreated)
					{
						Rectangle bounds = base.Bounds;
						base.RecreateHandle();
						base.SetBounds(bounds.X, bounds.Y, bounds.Height, bounds.Width, BoundsSpecified.All);
						this.AdjustSize();
					}
				}
			}
		}

		// Token: 0x1700116D RID: 4461
		// (get) Token: 0x06004593 RID: 17811 RVA: 0x0002057A File Offset: 0x0001E77A
		// (set) Token: 0x06004594 RID: 17812 RVA: 0x00020582 File Offset: 0x0001E782
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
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

		// Token: 0x1400038D RID: 909
		// (add) Token: 0x06004595 RID: 17813 RVA: 0x0002058B File Offset: 0x0001E78B
		// (remove) Token: 0x06004596 RID: 17814 RVA: 0x00020594 File Offset: 0x0001E794
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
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

		// Token: 0x1700116E RID: 4462
		// (get) Token: 0x06004597 RID: 17815 RVA: 0x00129744 File Offset: 0x00127944
		private int PreferredDimension
		{
			get
			{
				int systemMetrics = UnsafeNativeMethods.GetSystemMetrics(3);
				return systemMetrics * 8 / 3;
			}
		}

		// Token: 0x06004598 RID: 17816 RVA: 0x0012975D File Offset: 0x0012795D
		private void RedrawControl()
		{
			if (base.IsHandleCreated)
			{
				base.SendMessage(1032, 1, this.maximum);
				base.Invalidate();
			}
		}

		// Token: 0x1700116F RID: 4463
		// (get) Token: 0x06004599 RID: 17817 RVA: 0x00129780 File Offset: 0x00127980
		// (set) Token: 0x0600459A RID: 17818 RVA: 0x00129788 File Offset: 0x00127988
		[SRCategory("CatAppearance")]
		[Localizable(true)]
		[DefaultValue(false)]
		[SRDescription("ControlRightToLeftLayoutDescr")]
		public virtual bool RightToLeftLayout
		{
			get
			{
				return this.rightToLeftLayout;
			}
			set
			{
				if (value != this.rightToLeftLayout)
				{
					this.rightToLeftLayout = value;
					using (new LayoutTransaction(this, this, PropertyNames.RightToLeftLayout))
					{
						this.OnRightToLeftLayoutChanged(EventArgs.Empty);
					}
				}
			}
		}

		// Token: 0x17001170 RID: 4464
		// (get) Token: 0x0600459B RID: 17819 RVA: 0x001297DC File Offset: 0x001279DC
		// (set) Token: 0x0600459C RID: 17820 RVA: 0x001297E4 File Offset: 0x001279E4
		[SRCategory("CatBehavior")]
		[DefaultValue(1)]
		[SRDescription("TrackBarSmallChangeDescr")]
		public int SmallChange
		{
			get
			{
				return this.smallChange;
			}
			set
			{
				if (value < 0)
				{
					throw new ArgumentOutOfRangeException("SmallChange", SR.GetString("TrackBarSmallChangeError", new object[]
					{
						value
					}));
				}
				if (this.smallChange != value)
				{
					this.smallChange = value;
					if (base.IsHandleCreated)
					{
						base.SendMessage(1047, 0, value);
					}
				}
			}
		}

		// Token: 0x17001171 RID: 4465
		// (get) Token: 0x0600459D RID: 17821 RVA: 0x0001C085 File Offset: 0x0001A285
		// (set) Token: 0x0600459E RID: 17822 RVA: 0x0001C08D File Offset: 0x0001A28D
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		[Bindable(false)]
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

		// Token: 0x1400038E RID: 910
		// (add) Token: 0x0600459F RID: 17823 RVA: 0x0003E685 File Offset: 0x0003C885
		// (remove) Token: 0x060045A0 RID: 17824 RVA: 0x0003E68E File Offset: 0x0003C88E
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

		// Token: 0x17001172 RID: 4466
		// (get) Token: 0x060045A1 RID: 17825 RVA: 0x0012983F File Offset: 0x00127A3F
		// (set) Token: 0x060045A2 RID: 17826 RVA: 0x00129847 File Offset: 0x00127A47
		[SRCategory("CatAppearance")]
		[DefaultValue(TickStyle.BottomRight)]
		[SRDescription("TrackBarTickStyleDescr")]
		public TickStyle TickStyle
		{
			get
			{
				return this.tickStyle;
			}
			set
			{
				if (!ClientUtils.IsEnumValid(value, (int)value, 0, 3))
				{
					throw new InvalidEnumArgumentException("value", (int)value, typeof(TickStyle));
				}
				if (this.tickStyle != value)
				{
					this.tickStyle = value;
					base.RecreateHandle();
				}
			}
		}

		// Token: 0x17001173 RID: 4467
		// (get) Token: 0x060045A3 RID: 17827 RVA: 0x00129885 File Offset: 0x00127A85
		// (set) Token: 0x060045A4 RID: 17828 RVA: 0x0012988D File Offset: 0x00127A8D
		[SRCategory("CatAppearance")]
		[DefaultValue(1)]
		[SRDescription("TrackBarTickFrequencyDescr")]
		public int TickFrequency
		{
			get
			{
				return this.tickFrequency;
			}
			set
			{
				if (this.tickFrequency != value)
				{
					this.tickFrequency = value;
					if (base.IsHandleCreated)
					{
						base.SendMessage(1044, value, 0);
						base.Invalidate();
					}
				}
			}
		}

		// Token: 0x17001174 RID: 4468
		// (get) Token: 0x060045A5 RID: 17829 RVA: 0x001298BB File Offset: 0x00127ABB
		// (set) Token: 0x060045A6 RID: 17830 RVA: 0x001298CC File Offset: 0x00127ACC
		[SRCategory("CatBehavior")]
		[DefaultValue(0)]
		[Bindable(true)]
		[SRDescription("TrackBarValueDescr")]
		public int Value
		{
			get
			{
				this.GetTrackBarValue();
				return this.value;
			}
			set
			{
				if (this.value != value)
				{
					if (!this.initializing && (value < this.minimum || value > this.maximum))
					{
						throw new ArgumentOutOfRangeException("Value", SR.GetString("InvalidBoundArgument", new object[]
						{
							"Value",
							value.ToString(CultureInfo.CurrentCulture),
							"'Minimum'",
							"'Maximum'"
						}));
					}
					this.value = value;
					this.SetTrackBarPosition();
					this.OnValueChanged(EventArgs.Empty);
				}
			}
		}

		// Token: 0x1400038F RID: 911
		// (add) Token: 0x060045A7 RID: 17831 RVA: 0x000A2DC2 File Offset: 0x000A0FC2
		// (remove) Token: 0x060045A8 RID: 17832 RVA: 0x000A2DCB File Offset: 0x000A0FCB
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		public new event EventHandler Click
		{
			add
			{
				base.Click += value;
			}
			remove
			{
				base.Click -= value;
			}
		}

		// Token: 0x14000390 RID: 912
		// (add) Token: 0x060045A9 RID: 17833 RVA: 0x0001B7DB File Offset: 0x000199DB
		// (remove) Token: 0x060045AA RID: 17834 RVA: 0x0001B7E4 File Offset: 0x000199E4
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		public new event EventHandler DoubleClick
		{
			add
			{
				base.DoubleClick += value;
			}
			remove
			{
				base.DoubleClick -= value;
			}
		}

		// Token: 0x14000391 RID: 913
		// (add) Token: 0x060045AB RID: 17835 RVA: 0x000A3239 File Offset: 0x000A1439
		// (remove) Token: 0x060045AC RID: 17836 RVA: 0x000A3242 File Offset: 0x000A1442
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		public new event MouseEventHandler MouseClick
		{
			add
			{
				base.MouseClick += value;
			}
			remove
			{
				base.MouseClick -= value;
			}
		}

		// Token: 0x14000392 RID: 914
		// (add) Token: 0x060045AD RID: 17837 RVA: 0x0001B7ED File Offset: 0x000199ED
		// (remove) Token: 0x060045AE RID: 17838 RVA: 0x0001B7F6 File Offset: 0x000199F6
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		public new event MouseEventHandler MouseDoubleClick
		{
			add
			{
				base.MouseDoubleClick += value;
			}
			remove
			{
				base.MouseDoubleClick -= value;
			}
		}

		// Token: 0x14000393 RID: 915
		// (add) Token: 0x060045AF RID: 17839 RVA: 0x00129956 File Offset: 0x00127B56
		// (remove) Token: 0x060045B0 RID: 17840 RVA: 0x00129969 File Offset: 0x00127B69
		[SRCategory("CatPropertyChanged")]
		[SRDescription("ControlOnRightToLeftLayoutChangedDescr")]
		public event EventHandler RightToLeftLayoutChanged
		{
			add
			{
				base.Events.AddHandler(TrackBar.EVENT_RIGHTTOLEFTLAYOUTCHANGED, value);
			}
			remove
			{
				base.Events.RemoveHandler(TrackBar.EVENT_RIGHTTOLEFTLAYOUTCHANGED, value);
			}
		}

		// Token: 0x14000394 RID: 916
		// (add) Token: 0x060045B1 RID: 17841 RVA: 0x0012997C File Offset: 0x00127B7C
		// (remove) Token: 0x060045B2 RID: 17842 RVA: 0x0012998F File Offset: 0x00127B8F
		[SRCategory("CatBehavior")]
		[SRDescription("TrackBarOnScrollDescr")]
		public event EventHandler Scroll
		{
			add
			{
				base.Events.AddHandler(TrackBar.EVENT_SCROLL, value);
			}
			remove
			{
				base.Events.RemoveHandler(TrackBar.EVENT_SCROLL, value);
			}
		}

		// Token: 0x14000395 RID: 917
		// (add) Token: 0x060045B3 RID: 17843 RVA: 0x00020E17 File Offset: 0x0001F017
		// (remove) Token: 0x060045B4 RID: 17844 RVA: 0x00020E20 File Offset: 0x0001F020
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		public new event PaintEventHandler Paint
		{
			add
			{
				base.Paint += value;
			}
			remove
			{
				base.Paint -= value;
			}
		}

		// Token: 0x14000396 RID: 918
		// (add) Token: 0x060045B5 RID: 17845 RVA: 0x001299A2 File Offset: 0x00127BA2
		// (remove) Token: 0x060045B6 RID: 17846 RVA: 0x001299B5 File Offset: 0x00127BB5
		[SRCategory("CatAction")]
		[SRDescription("valueChangedEventDescr")]
		public event EventHandler ValueChanged
		{
			add
			{
				base.Events.AddHandler(TrackBar.EVENT_VALUECHANGED, value);
			}
			remove
			{
				base.Events.RemoveHandler(TrackBar.EVENT_VALUECHANGED, value);
			}
		}

		// Token: 0x060045B7 RID: 17847 RVA: 0x001299C8 File Offset: 0x00127BC8
		private void AdjustSize()
		{
			if (base.IsHandleCreated)
			{
				int num = this.requestedDim;
				try
				{
					if (this.orientation == Orientation.Horizontal)
					{
						base.Height = (this.autoSize ? this.PreferredDimension : num);
					}
					else
					{
						base.Width = (this.autoSize ? this.PreferredDimension : num);
					}
				}
				finally
				{
					this.requestedDim = num;
				}
			}
		}

		// Token: 0x060045B8 RID: 17848 RVA: 0x00129A38 File Offset: 0x00127C38
		public void BeginInit()
		{
			this.initializing = true;
		}

		// Token: 0x060045B9 RID: 17849 RVA: 0x00129A41 File Offset: 0x00127C41
		private void ConstrainValue()
		{
			if (this.initializing)
			{
				return;
			}
			if (this.Value < this.minimum)
			{
				this.Value = this.minimum;
			}
			if (this.Value > this.maximum)
			{
				this.Value = this.maximum;
			}
		}

		// Token: 0x060045BA RID: 17850 RVA: 0x00129A80 File Offset: 0x00127C80
		protected override void CreateHandle()
		{
			if (!base.RecreatingHandle)
			{
				IntPtr userCookie = UnsafeNativeMethods.ThemingScope.Activate();
				try
				{
					SafeNativeMethods.InitCommonControlsEx(new NativeMethods.INITCOMMONCONTROLSEX
					{
						dwICC = 4
					});
				}
				finally
				{
					UnsafeNativeMethods.ThemingScope.Deactivate(userCookie);
				}
			}
			base.CreateHandle();
		}

		// Token: 0x060045BB RID: 17851 RVA: 0x00129AD0 File Offset: 0x00127CD0
		public void EndInit()
		{
			this.initializing = false;
			this.ConstrainValue();
		}

		// Token: 0x060045BC RID: 17852 RVA: 0x00129AE0 File Offset: 0x00127CE0
		private void GetTrackBarValue()
		{
			if (base.IsHandleCreated)
			{
				this.value = (int)((long)base.SendMessage(1024, 0, 0));
				if (this.orientation == Orientation.Vertical)
				{
					this.value = this.Minimum + this.Maximum - this.value;
				}
				if (this.orientation == Orientation.Horizontal && this.RightToLeft == RightToLeft.Yes && !base.IsMirrored)
				{
					this.value = this.Minimum + this.Maximum - this.value;
				}
			}
		}

		// Token: 0x060045BD RID: 17853 RVA: 0x00129B64 File Offset: 0x00127D64
		protected override bool IsInputKey(Keys keyData)
		{
			if ((keyData & Keys.Alt) == Keys.Alt)
			{
				return false;
			}
			Keys keys = keyData & Keys.KeyCode;
			return keys - Keys.Prior <= 3 || base.IsInputKey(keyData);
		}

		// Token: 0x060045BE RID: 17854 RVA: 0x00129B9C File Offset: 0x00127D9C
		protected override void OnHandleCreated(EventArgs e)
		{
			base.OnHandleCreated(e);
			base.SendMessage(1031, 0, this.minimum);
			base.SendMessage(1032, 0, this.maximum);
			base.SendMessage(1044, this.tickFrequency, 0);
			base.SendMessage(1045, 0, this.largeChange);
			base.SendMessage(1047, 0, this.smallChange);
			this.SetTrackBarPosition();
			this.AdjustSize();
		}

		// Token: 0x060045BF RID: 17855 RVA: 0x00129C1C File Offset: 0x00127E1C
		[EditorBrowsable(EditorBrowsableState.Advanced)]
		protected virtual void OnRightToLeftLayoutChanged(EventArgs e)
		{
			if (base.GetAnyDisposingInHierarchy())
			{
				return;
			}
			if (this.RightToLeft == RightToLeft.Yes)
			{
				base.RecreateHandle();
			}
			EventHandler eventHandler = base.Events[TrackBar.EVENT_RIGHTTOLEFTLAYOUTCHANGED] as EventHandler;
			if (eventHandler != null)
			{
				eventHandler(this, e);
			}
		}

		// Token: 0x060045C0 RID: 17856 RVA: 0x00129C64 File Offset: 0x00127E64
		protected virtual void OnScroll(EventArgs e)
		{
			EventHandler eventHandler = (EventHandler)base.Events[TrackBar.EVENT_SCROLL];
			if (eventHandler != null)
			{
				eventHandler(this, e);
			}
		}

		// Token: 0x060045C1 RID: 17857 RVA: 0x00129C94 File Offset: 0x00127E94
		[EditorBrowsable(EditorBrowsableState.Advanced)]
		protected override void OnMouseWheel(MouseEventArgs e)
		{
			base.OnMouseWheel(e);
			HandledMouseEventArgs handledMouseEventArgs = e as HandledMouseEventArgs;
			if (handledMouseEventArgs != null)
			{
				if (handledMouseEventArgs.Handled)
				{
					return;
				}
				handledMouseEventArgs.Handled = true;
			}
			if ((Control.ModifierKeys & (Keys.Shift | Keys.Alt)) != Keys.None || Control.MouseButtons != MouseButtons.None)
			{
				return;
			}
			int mouseWheelScrollLines = SystemInformation.MouseWheelScrollLines;
			if (mouseWheelScrollLines == 0)
			{
				return;
			}
			this.cumulativeWheelData += e.Delta;
			float num = (float)this.cumulativeWheelData / 120f;
			if (mouseWheelScrollLines == -1)
			{
				mouseWheelScrollLines = this.TickFrequency;
			}
			int num2 = (int)((float)mouseWheelScrollLines * num);
			if (num2 != 0)
			{
				if (num2 > 0)
				{
					int num3 = num2;
					this.Value = Math.Min(num3 + this.Value, this.Maximum);
					this.cumulativeWheelData -= (int)((float)num2 * (120f / (float)mouseWheelScrollLines));
				}
				else
				{
					int num3 = -num2;
					this.Value = Math.Max(this.Value - num3, this.Minimum);
					this.cumulativeWheelData -= (int)((float)num2 * (120f / (float)mouseWheelScrollLines));
				}
			}
			if (e.Delta != this.Value)
			{
				this.OnScroll(EventArgs.Empty);
				this.OnValueChanged(EventArgs.Empty);
			}
		}

		// Token: 0x060045C2 RID: 17858 RVA: 0x00129DB0 File Offset: 0x00127FB0
		protected virtual void OnValueChanged(EventArgs e)
		{
			EventHandler eventHandler = (EventHandler)base.Events[TrackBar.EVENT_VALUECHANGED];
			if (eventHandler != null)
			{
				eventHandler(this, e);
			}
		}

		// Token: 0x060045C3 RID: 17859 RVA: 0x00129DDE File Offset: 0x00127FDE
		protected override void OnBackColorChanged(EventArgs e)
		{
			base.OnBackColorChanged(e);
			this.RedrawControl();
		}

		// Token: 0x060045C4 RID: 17860 RVA: 0x00129DED File Offset: 0x00127FED
		protected override void OnSystemColorsChanged(EventArgs e)
		{
			base.OnSystemColorsChanged(e);
			this.RedrawControl();
		}

		// Token: 0x060045C5 RID: 17861 RVA: 0x00129DFC File Offset: 0x00127FFC
		protected override void SetBoundsCore(int x, int y, int width, int height, BoundsSpecified specified)
		{
			this.requestedDim = ((this.orientation == Orientation.Horizontal) ? height : width);
			if (this.autoSize)
			{
				if (this.orientation == Orientation.Horizontal)
				{
					if ((specified & BoundsSpecified.Height) != BoundsSpecified.None)
					{
						height = this.PreferredDimension;
					}
				}
				else if ((specified & BoundsSpecified.Width) != BoundsSpecified.None)
				{
					width = this.PreferredDimension;
				}
			}
			base.SetBoundsCore(x, y, width, height, specified);
		}

		// Token: 0x060045C6 RID: 17862 RVA: 0x00129E58 File Offset: 0x00128058
		public void SetRange(int minValue, int maxValue)
		{
			if (this.minimum != minValue || this.maximum != maxValue)
			{
				if (minValue > maxValue)
				{
					maxValue = minValue;
				}
				this.minimum = minValue;
				this.maximum = maxValue;
				if (base.IsHandleCreated)
				{
					base.SendMessage(1031, 0, this.minimum);
					base.SendMessage(1032, 1, this.maximum);
					base.Invalidate();
				}
				if (this.value < this.minimum)
				{
					this.value = this.minimum;
				}
				if (this.value > this.maximum)
				{
					this.value = this.maximum;
				}
				this.SetTrackBarPosition();
			}
		}

		// Token: 0x060045C7 RID: 17863 RVA: 0x00129F00 File Offset: 0x00128100
		private void SetTrackBarPosition()
		{
			if (base.IsHandleCreated)
			{
				int lparam = this.value;
				if (this.orientation == Orientation.Vertical)
				{
					lparam = this.Minimum + this.Maximum - this.value;
				}
				if (this.orientation == Orientation.Horizontal && this.RightToLeft == RightToLeft.Yes && !base.IsMirrored)
				{
					lparam = this.Minimum + this.Maximum - this.value;
				}
				base.SendMessage(1029, 1, lparam);
			}
		}

		// Token: 0x060045C8 RID: 17864 RVA: 0x00129F78 File Offset: 0x00128178
		public override string ToString()
		{
			string text = base.ToString();
			return string.Concat(new string[]
			{
				text,
				", Minimum: ",
				this.Minimum.ToString(CultureInfo.CurrentCulture),
				", Maximum: ",
				this.Maximum.ToString(CultureInfo.CurrentCulture),
				", Value: ",
				this.Value.ToString(CultureInfo.CurrentCulture)
			});
		}

		// Token: 0x060045C9 RID: 17865 RVA: 0x00129FF8 File Offset: 0x001281F8
		[SecurityPermission(SecurityAction.LinkDemand, Flags = SecurityPermissionFlag.UnmanagedCode)]
		protected override void WndProc(ref Message m)
		{
			int num = m.Msg;
			if (num - 8468 <= 1)
			{
				num = NativeMethods.Util.LOWORD(m.WParam);
				if ((num <= 3 || num - 5 <= 3) && this.value != this.Value)
				{
					this.OnScroll(EventArgs.Empty);
					this.OnValueChanged(EventArgs.Empty);
					return;
				}
			}
			else
			{
				base.WndProc(ref m);
			}
		}

		// Token: 0x04002619 RID: 9753
		private static readonly object EVENT_SCROLL = new object();

		// Token: 0x0400261A RID: 9754
		private static readonly object EVENT_VALUECHANGED = new object();

		// Token: 0x0400261B RID: 9755
		private static readonly object EVENT_RIGHTTOLEFTLAYOUTCHANGED = new object();

		// Token: 0x0400261C RID: 9756
		private bool autoSize = true;

		// Token: 0x0400261D RID: 9757
		private int largeChange = 5;

		// Token: 0x0400261E RID: 9758
		private int maximum = 10;

		// Token: 0x0400261F RID: 9759
		private int minimum;

		// Token: 0x04002620 RID: 9760
		private Orientation orientation;

		// Token: 0x04002621 RID: 9761
		private int value;

		// Token: 0x04002622 RID: 9762
		private int smallChange = 1;

		// Token: 0x04002623 RID: 9763
		private int tickFrequency = 1;

		// Token: 0x04002624 RID: 9764
		private TickStyle tickStyle = TickStyle.BottomRight;

		// Token: 0x04002625 RID: 9765
		private int requestedDim;

		// Token: 0x04002626 RID: 9766
		private int cumulativeWheelData;

		// Token: 0x04002627 RID: 9767
		private bool initializing;

		// Token: 0x04002628 RID: 9768
		private bool rightToLeftLayout;
	}
}
