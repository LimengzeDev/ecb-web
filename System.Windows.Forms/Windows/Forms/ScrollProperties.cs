using System;
using System.ComponentModel;
using System.Globalization;
using System.Runtime.InteropServices;

namespace System.Windows.Forms
{
	// Token: 0x0200034D RID: 845
	public abstract class ScrollProperties
	{
		// Token: 0x17000CE3 RID: 3299
		// (get) Token: 0x060034FB RID: 13563 RVA: 0x000F1EB8 File Offset: 0x000F00B8
		protected ScrollableControl ParentControl
		{
			get
			{
				return this.parent;
			}
		}

		// Token: 0x060034FC RID: 13564 RVA: 0x000F1EC0 File Offset: 0x000F00C0
		protected ScrollProperties(ScrollableControl container)
		{
			this.parent = container;
		}

		// Token: 0x17000CE4 RID: 3300
		// (get) Token: 0x060034FD RID: 13565 RVA: 0x000F1EED File Offset: 0x000F00ED
		// (set) Token: 0x060034FE RID: 13566 RVA: 0x000F1EF5 File Offset: 0x000F00F5
		[SRCategory("CatBehavior")]
		[DefaultValue(true)]
		[SRDescription("ScrollBarEnableDescr")]
		public bool Enabled
		{
			get
			{
				return this.enabled;
			}
			set
			{
				if (this.parent.AutoScroll)
				{
					return;
				}
				if (value != this.enabled)
				{
					this.enabled = value;
					this.EnableScroll(value);
				}
			}
		}

		// Token: 0x17000CE5 RID: 3301
		// (get) Token: 0x060034FF RID: 13567 RVA: 0x000F1F1C File Offset: 0x000F011C
		// (set) Token: 0x06003500 RID: 13568 RVA: 0x000F1F38 File Offset: 0x000F0138
		[SRCategory("CatBehavior")]
		[DefaultValue(10)]
		[SRDescription("ScrollBarLargeChangeDescr")]
		[RefreshProperties(RefreshProperties.Repaint)]
		public int LargeChange
		{
			get
			{
				return Math.Min(this.largeChange, this.maximum - this.minimum + 1);
			}
			set
			{
				if (this.largeChange != value)
				{
					if (value < 0)
					{
						throw new ArgumentOutOfRangeException("LargeChange", SR.GetString("InvalidLowBoundArgumentEx", new object[]
						{
							"LargeChange",
							value.ToString(CultureInfo.CurrentCulture),
							0.ToString(CultureInfo.CurrentCulture)
						}));
					}
					this.largeChange = value;
					this.largeChangeSetExternally = true;
					this.UpdateScrollInfo();
				}
			}
		}

		// Token: 0x17000CE6 RID: 3302
		// (get) Token: 0x06003501 RID: 13569 RVA: 0x000F1FA9 File Offset: 0x000F01A9
		// (set) Token: 0x06003502 RID: 13570 RVA: 0x000F1FB4 File Offset: 0x000F01B4
		[SRCategory("CatBehavior")]
		[DefaultValue(100)]
		[SRDescription("ScrollBarMaximumDescr")]
		[RefreshProperties(RefreshProperties.Repaint)]
		public int Maximum
		{
			get
			{
				return this.maximum;
			}
			set
			{
				if (this.parent.AutoScroll)
				{
					return;
				}
				if (this.maximum != value)
				{
					if (this.minimum > value)
					{
						this.minimum = value;
					}
					if (value < this.value)
					{
						this.Value = value;
					}
					this.maximum = value;
					this.maximumSetExternally = true;
					this.UpdateScrollInfo();
				}
			}
		}

		// Token: 0x17000CE7 RID: 3303
		// (get) Token: 0x06003503 RID: 13571 RVA: 0x000F200C File Offset: 0x000F020C
		// (set) Token: 0x06003504 RID: 13572 RVA: 0x000F2014 File Offset: 0x000F0214
		[SRCategory("CatBehavior")]
		[DefaultValue(0)]
		[SRDescription("ScrollBarMinimumDescr")]
		[RefreshProperties(RefreshProperties.Repaint)]
		public int Minimum
		{
			get
			{
				return this.minimum;
			}
			set
			{
				if (this.parent.AutoScroll)
				{
					return;
				}
				if (this.minimum != value)
				{
					if (value < 0)
					{
						throw new ArgumentOutOfRangeException("Minimum", SR.GetString("InvalidLowBoundArgumentEx", new object[]
						{
							"Minimum",
							value.ToString(CultureInfo.CurrentCulture),
							0.ToString(CultureInfo.CurrentCulture)
						}));
					}
					if (this.maximum < value)
					{
						this.maximum = value;
					}
					if (value > this.value)
					{
						this.value = value;
					}
					this.minimum = value;
					this.UpdateScrollInfo();
				}
			}
		}

		// Token: 0x17000CE8 RID: 3304
		// (get) Token: 0x06003505 RID: 13573
		internal abstract int PageSize { get; }

		// Token: 0x17000CE9 RID: 3305
		// (get) Token: 0x06003506 RID: 13574
		internal abstract int Orientation { get; }

		// Token: 0x17000CEA RID: 3306
		// (get) Token: 0x06003507 RID: 13575
		internal abstract int HorizontalDisplayPosition { get; }

		// Token: 0x17000CEB RID: 3307
		// (get) Token: 0x06003508 RID: 13576
		internal abstract int VerticalDisplayPosition { get; }

		// Token: 0x17000CEC RID: 3308
		// (get) Token: 0x06003509 RID: 13577 RVA: 0x000F20AC File Offset: 0x000F02AC
		// (set) Token: 0x0600350A RID: 13578 RVA: 0x000F20C0 File Offset: 0x000F02C0
		[SRCategory("CatBehavior")]
		[DefaultValue(1)]
		[SRDescription("ScrollBarSmallChangeDescr")]
		public int SmallChange
		{
			get
			{
				return Math.Min(this.smallChange, this.LargeChange);
			}
			set
			{
				if (this.smallChange != value)
				{
					if (value < 0)
					{
						throw new ArgumentOutOfRangeException("SmallChange", SR.GetString("InvalidLowBoundArgumentEx", new object[]
						{
							"SmallChange",
							value.ToString(CultureInfo.CurrentCulture),
							0.ToString(CultureInfo.CurrentCulture)
						}));
					}
					this.smallChange = value;
					this.smallChangeSetExternally = true;
					this.UpdateScrollInfo();
				}
			}
		}

		// Token: 0x17000CED RID: 3309
		// (get) Token: 0x0600350B RID: 13579 RVA: 0x000F2131 File Offset: 0x000F0331
		// (set) Token: 0x0600350C RID: 13580 RVA: 0x000F213C File Offset: 0x000F033C
		[SRCategory("CatBehavior")]
		[DefaultValue(0)]
		[Bindable(true)]
		[SRDescription("ScrollBarValueDescr")]
		public int Value
		{
			get
			{
				return this.value;
			}
			set
			{
				if (this.value != value)
				{
					if (value < this.minimum || value > this.maximum)
					{
						throw new ArgumentOutOfRangeException("Value", SR.GetString("InvalidBoundArgument", new object[]
						{
							"Value",
							value.ToString(CultureInfo.CurrentCulture),
							"'minimum'",
							"'maximum'"
						}));
					}
					this.value = value;
					this.UpdateScrollInfo();
					this.parent.SetDisplayFromScrollProps(this.HorizontalDisplayPosition, this.VerticalDisplayPosition);
				}
			}
		}

		// Token: 0x17000CEE RID: 3310
		// (get) Token: 0x0600350D RID: 13581 RVA: 0x000F21CA File Offset: 0x000F03CA
		// (set) Token: 0x0600350E RID: 13582 RVA: 0x000F21D4 File Offset: 0x000F03D4
		[SRCategory("CatBehavior")]
		[DefaultValue(false)]
		[SRDescription("ScrollBarVisibleDescr")]
		public bool Visible
		{
			get
			{
				return this.visible;
			}
			set
			{
				if (this.parent.AutoScroll)
				{
					return;
				}
				if (value != this.visible)
				{
					this.visible = value;
					this.parent.UpdateStylesCore();
					this.UpdateScrollInfo();
					this.parent.SetDisplayFromScrollProps(this.HorizontalDisplayPosition, this.VerticalDisplayPosition);
				}
			}
		}

		// Token: 0x0600350F RID: 13583 RVA: 0x000F2228 File Offset: 0x000F0428
		internal void UpdateScrollInfo()
		{
			if (this.parent.IsHandleCreated && this.visible)
			{
				NativeMethods.SCROLLINFO scrollinfo = new NativeMethods.SCROLLINFO();
				scrollinfo.cbSize = Marshal.SizeOf(typeof(NativeMethods.SCROLLINFO));
				scrollinfo.fMask = 23;
				scrollinfo.nMin = this.minimum;
				scrollinfo.nMax = this.maximum;
				scrollinfo.nPage = (this.parent.AutoScroll ? this.PageSize : this.LargeChange);
				scrollinfo.nPos = this.value;
				scrollinfo.nTrackPos = 0;
				UnsafeNativeMethods.SetScrollInfo(new HandleRef(this.parent, this.parent.Handle), this.Orientation, scrollinfo, true);
			}
		}

		// Token: 0x06003510 RID: 13584 RVA: 0x000F22E4 File Offset: 0x000F04E4
		private void EnableScroll(bool enable)
		{
			if (enable)
			{
				UnsafeNativeMethods.EnableScrollBar(new HandleRef(this.parent, this.parent.Handle), this.Orientation, 0);
				return;
			}
			UnsafeNativeMethods.EnableScrollBar(new HandleRef(this.parent, this.parent.Handle), this.Orientation, 3);
		}

		// Token: 0x0400208B RID: 8331
		internal int minimum;

		// Token: 0x0400208C RID: 8332
		internal int maximum = 100;

		// Token: 0x0400208D RID: 8333
		internal int smallChange = 1;

		// Token: 0x0400208E RID: 8334
		internal int largeChange = 10;

		// Token: 0x0400208F RID: 8335
		internal int value;

		// Token: 0x04002090 RID: 8336
		internal bool maximumSetExternally;

		// Token: 0x04002091 RID: 8337
		internal bool smallChangeSetExternally;

		// Token: 0x04002092 RID: 8338
		internal bool largeChangeSetExternally;

		// Token: 0x04002093 RID: 8339
		private ScrollableControl parent;

		// Token: 0x04002094 RID: 8340
		private const int SCROLL_LINE = 5;

		// Token: 0x04002095 RID: 8341
		internal bool visible;

		// Token: 0x04002096 RID: 8342
		private bool enabled = true;
	}
}
