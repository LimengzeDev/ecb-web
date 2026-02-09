using System;
using System.Collections;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Design;
using System.Globalization;
using System.Runtime.InteropServices;
using System.Security;
using System.Security.Permissions;
using System.Text;
using System.Windows.Forms.Layout;
using System.Windows.Forms.VisualStyles;
using Accessibility;

namespace System.Windows.Forms
{
	// Token: 0x020002BC RID: 700
	[ComVisible(true)]
	[ClassInterface(ClassInterfaceType.AutoDispatch)]
	[Designer("System.Windows.Forms.Design.ListBoxDesigner, System.Design, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a")]
	[DefaultEvent("SelectedIndexChanged")]
	[DefaultProperty("Items")]
	[DefaultBindingProperty("SelectedValue")]
	[SRDescription("DescriptionListBox")]
	public class ListBox : ListControl
	{
		// Token: 0x0600288A RID: 10378 RVA: 0x000BD6C4 File Offset: 0x000BB8C4
		public ListBox()
		{
			base.SetStyle(ControlStyles.UserPaint | ControlStyles.StandardClick | ControlStyles.UseTextForAccessibility, false);
			base.SetState2(2048, true);
			base.SetBounds(0, 0, 120, 96);
			this.requestedHeight = base.Height;
			this.PrepareForDrawing();
		}

		// Token: 0x0600288B RID: 10379 RVA: 0x000BD754 File Offset: 0x000BB954
		protected override void RescaleConstantsForDpi(int deviceDpiOld, int deviceDpiNew)
		{
			base.RescaleConstantsForDpi(deviceDpiOld, deviceDpiNew);
			this.PrepareForDrawing();
		}

		// Token: 0x0600288C RID: 10380 RVA: 0x000BD764 File Offset: 0x000BB964
		private void PrepareForDrawing()
		{
			if (DpiHelper.EnableCheckedListBoxHighDpiImprovements)
			{
				this.scaledListItemStartPosition = base.LogicalToDeviceUnits(1);
				this.scaledListItemBordersHeight = 2 * base.LogicalToDeviceUnits(1);
				this.scaledListItemPaddingBuffer = base.LogicalToDeviceUnits(3);
			}
		}

		// Token: 0x170009D3 RID: 2515
		// (get) Token: 0x0600288D RID: 10381 RVA: 0x0001FE4B File Offset: 0x0001E04B
		// (set) Token: 0x0600288E RID: 10382 RVA: 0x00012099 File Offset: 0x00010299
		public override Color BackColor
		{
			get
			{
				if (this.ShouldSerializeBackColor())
				{
					return base.BackColor;
				}
				return SystemColors.Window;
			}
			set
			{
				base.BackColor = value;
			}
		}

		// Token: 0x170009D4 RID: 2516
		// (get) Token: 0x0600288F RID: 10383 RVA: 0x000120A2 File Offset: 0x000102A2
		// (set) Token: 0x06002890 RID: 10384 RVA: 0x000120AA File Offset: 0x000102AA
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

		// Token: 0x140001DB RID: 475
		// (add) Token: 0x06002891 RID: 10385 RVA: 0x0001FE61 File Offset: 0x0001E061
		// (remove) Token: 0x06002892 RID: 10386 RVA: 0x0001FE6A File Offset: 0x0001E06A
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

		// Token: 0x170009D5 RID: 2517
		// (get) Token: 0x06002893 RID: 10387 RVA: 0x000120B3 File Offset: 0x000102B3
		// (set) Token: 0x06002894 RID: 10388 RVA: 0x000120BB File Offset: 0x000102BB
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

		// Token: 0x140001DC RID: 476
		// (add) Token: 0x06002895 RID: 10389 RVA: 0x0001FE73 File Offset: 0x0001E073
		// (remove) Token: 0x06002896 RID: 10390 RVA: 0x0001FE7C File Offset: 0x0001E07C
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

		// Token: 0x170009D6 RID: 2518
		// (get) Token: 0x06002897 RID: 10391 RVA: 0x000BD796 File Offset: 0x000BB996
		// (set) Token: 0x06002898 RID: 10392 RVA: 0x000BD7A0 File Offset: 0x000BB9A0
		[SRCategory("CatAppearance")]
		[DefaultValue(BorderStyle.Fixed3D)]
		[DispId(-504)]
		[SRDescription("ListBoxBorderDescr")]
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
				if (value != this.borderStyle)
				{
					this.borderStyle = value;
					base.RecreateHandle();
					this.integralHeightAdjust = true;
					try
					{
						base.Height = this.requestedHeight;
					}
					finally
					{
						this.integralHeightAdjust = false;
					}
				}
			}
		}

		// Token: 0x170009D7 RID: 2519
		// (get) Token: 0x06002899 RID: 10393 RVA: 0x000BD818 File Offset: 0x000BBA18
		// (set) Token: 0x0600289A RID: 10394 RVA: 0x000BD820 File Offset: 0x000BBA20
		[SRCategory("CatBehavior")]
		[Localizable(true)]
		[DefaultValue(0)]
		[SRDescription("ListBoxColumnWidthDescr")]
		public int ColumnWidth
		{
			get
			{
				return this.columnWidth;
			}
			set
			{
				if (value < 0)
				{
					throw new ArgumentException(SR.GetString("InvalidLowBoundArgumentEx", new object[]
					{
						"value",
						value.ToString(CultureInfo.CurrentCulture),
						0.ToString(CultureInfo.CurrentCulture)
					}));
				}
				if (this.columnWidth != value)
				{
					this.columnWidth = value;
					if (this.columnWidth == 0)
					{
						base.RecreateHandle();
						return;
					}
					if (base.IsHandleCreated)
					{
						base.SendMessage(405, this.columnWidth, 0);
					}
				}
			}
		}

		// Token: 0x170009D8 RID: 2520
		// (get) Token: 0x0600289B RID: 10395 RVA: 0x000BD8AC File Offset: 0x000BBAAC
		protected override CreateParams CreateParams
		{
			[SecurityPermission(SecurityAction.LinkDemand, Flags = SecurityPermissionFlag.UnmanagedCode)]
			get
			{
				CreateParams createParams = base.CreateParams;
				createParams.ClassName = "LISTBOX";
				createParams.Style |= 2097217;
				if (this.scrollAlwaysVisible)
				{
					createParams.Style |= 4096;
				}
				if (!this.integralHeight)
				{
					createParams.Style |= 256;
				}
				if (this.useTabStops)
				{
					createParams.Style |= 128;
				}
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
				if (this.multiColumn)
				{
					createParams.Style |= 1049088;
				}
				else if (this.horizontalScrollbar)
				{
					createParams.Style |= 1048576;
				}
				switch (this.selectionMode)
				{
				case SelectionMode.None:
					createParams.Style |= 16384;
					break;
				case SelectionMode.MultiSimple:
					createParams.Style |= 8;
					break;
				case SelectionMode.MultiExtended:
					createParams.Style |= 2048;
					break;
				}
				switch (this.drawMode)
				{
				case DrawMode.OwnerDrawFixed:
					createParams.Style |= 16;
					break;
				case DrawMode.OwnerDrawVariable:
					createParams.Style |= 32;
					break;
				}
				return createParams;
			}
		}

		// Token: 0x170009D9 RID: 2521
		// (get) Token: 0x0600289C RID: 10396 RVA: 0x000BDA27 File Offset: 0x000BBC27
		// (set) Token: 0x0600289D RID: 10397 RVA: 0x000BDA2F File Offset: 0x000BBC2F
		[SRCategory("CatBehavior")]
		[DefaultValue(false)]
		[Browsable(false)]
		public bool UseCustomTabOffsets
		{
			get
			{
				return this.useCustomTabOffsets;
			}
			set
			{
				if (this.useCustomTabOffsets != value)
				{
					this.useCustomTabOffsets = value;
					base.RecreateHandle();
				}
			}
		}

		// Token: 0x170009DA RID: 2522
		// (get) Token: 0x0600289E RID: 10398 RVA: 0x000BDA47 File Offset: 0x000BBC47
		protected override Size DefaultSize
		{
			get
			{
				return new Size(120, 96);
			}
		}

		// Token: 0x170009DB RID: 2523
		// (get) Token: 0x0600289F RID: 10399 RVA: 0x000BDA52 File Offset: 0x000BBC52
		// (set) Token: 0x060028A0 RID: 10400 RVA: 0x000BDA5C File Offset: 0x000BBC5C
		[SRCategory("CatBehavior")]
		[DefaultValue(DrawMode.Normal)]
		[SRDescription("ListBoxDrawModeDescr")]
		[RefreshProperties(RefreshProperties.Repaint)]
		public virtual DrawMode DrawMode
		{
			get
			{
				return this.drawMode;
			}
			set
			{
				if (!ClientUtils.IsEnumValid(value, (int)value, 0, 2))
				{
					throw new InvalidEnumArgumentException("value", (int)value, typeof(DrawMode));
				}
				if (this.drawMode != value)
				{
					if (this.MultiColumn && value == DrawMode.OwnerDrawVariable)
					{
						throw new ArgumentException(SR.GetString("ListBoxVarHeightMultiCol"), "value");
					}
					this.drawMode = value;
					base.RecreateHandle();
					if (this.drawMode == DrawMode.OwnerDrawVariable)
					{
						LayoutTransaction.DoLayoutIf(this.AutoSize, this.ParentInternal, this, PropertyNames.DrawMode);
					}
				}
			}
		}

		// Token: 0x170009DC RID: 2524
		// (get) Token: 0x060028A1 RID: 10401 RVA: 0x000BDAE6 File Offset: 0x000BBCE6
		internal int FocusedIndex
		{
			get
			{
				if (base.IsHandleCreated)
				{
					return (int)((long)base.SendMessage(415, 0, 0));
				}
				return -1;
			}
		}

		// Token: 0x170009DD RID: 2525
		// (get) Token: 0x060028A2 RID: 10402 RVA: 0x00012151 File Offset: 0x00010351
		// (set) Token: 0x060028A3 RID: 10403 RVA: 0x000BDB05 File Offset: 0x000BBD05
		public override Font Font
		{
			get
			{
				return base.Font;
			}
			set
			{
				base.Font = value;
				if (!this.integralHeight)
				{
					this.RefreshItems();
				}
			}
		}

		// Token: 0x170009DE RID: 2526
		// (get) Token: 0x060028A4 RID: 10404 RVA: 0x000202B0 File Offset: 0x0001E4B0
		// (set) Token: 0x060028A5 RID: 10405 RVA: 0x0001216A File Offset: 0x0001036A
		public override Color ForeColor
		{
			get
			{
				if (this.ShouldSerializeForeColor())
				{
					return base.ForeColor;
				}
				return SystemColors.WindowText;
			}
			set
			{
				base.ForeColor = value;
			}
		}

		// Token: 0x170009DF RID: 2527
		// (get) Token: 0x060028A6 RID: 10406 RVA: 0x000BDB1C File Offset: 0x000BBD1C
		// (set) Token: 0x060028A7 RID: 10407 RVA: 0x000BDB24 File Offset: 0x000BBD24
		[SRCategory("CatBehavior")]
		[DefaultValue(0)]
		[Localizable(true)]
		[SRDescription("ListBoxHorizontalExtentDescr")]
		public int HorizontalExtent
		{
			get
			{
				return this.horizontalExtent;
			}
			set
			{
				if (value != this.horizontalExtent)
				{
					this.horizontalExtent = value;
					this.UpdateHorizontalExtent();
				}
			}
		}

		// Token: 0x170009E0 RID: 2528
		// (get) Token: 0x060028A8 RID: 10408 RVA: 0x000BDB3C File Offset: 0x000BBD3C
		// (set) Token: 0x060028A9 RID: 10409 RVA: 0x000BDB44 File Offset: 0x000BBD44
		[SRCategory("CatBehavior")]
		[DefaultValue(false)]
		[Localizable(true)]
		[SRDescription("ListBoxHorizontalScrollbarDescr")]
		public bool HorizontalScrollbar
		{
			get
			{
				return this.horizontalScrollbar;
			}
			set
			{
				if (value != this.horizontalScrollbar)
				{
					this.horizontalScrollbar = value;
					this.RefreshItems();
					if (!this.MultiColumn)
					{
						base.RecreateHandle();
					}
				}
			}
		}

		// Token: 0x170009E1 RID: 2529
		// (get) Token: 0x060028AA RID: 10410 RVA: 0x000BDB6A File Offset: 0x000BBD6A
		// (set) Token: 0x060028AB RID: 10411 RVA: 0x000BDB74 File Offset: 0x000BBD74
		[SRCategory("CatBehavior")]
		[DefaultValue(true)]
		[Localizable(true)]
		[SRDescription("ListBoxIntegralHeightDescr")]
		[RefreshProperties(RefreshProperties.Repaint)]
		public bool IntegralHeight
		{
			get
			{
				return this.integralHeight;
			}
			set
			{
				if (this.integralHeight != value)
				{
					this.integralHeight = value;
					base.RecreateHandle();
					this.integralHeightAdjust = true;
					try
					{
						base.Height = this.requestedHeight;
					}
					finally
					{
						this.integralHeightAdjust = false;
					}
				}
			}
		}

		// Token: 0x170009E2 RID: 2530
		// (get) Token: 0x060028AC RID: 10412 RVA: 0x000BDBC4 File Offset: 0x000BBDC4
		// (set) Token: 0x060028AD RID: 10413 RVA: 0x000BDBE8 File Offset: 0x000BBDE8
		[SRCategory("CatBehavior")]
		[DefaultValue(13)]
		[Localizable(true)]
		[SRDescription("ListBoxItemHeightDescr")]
		[RefreshProperties(RefreshProperties.Repaint)]
		public virtual int ItemHeight
		{
			get
			{
				if (this.drawMode == DrawMode.OwnerDrawFixed || this.drawMode == DrawMode.OwnerDrawVariable)
				{
					return this.itemHeight;
				}
				return this.GetItemHeight(0);
			}
			set
			{
				if (value < 1 || value > 255)
				{
					throw new ArgumentOutOfRangeException("ItemHeight", SR.GetString("InvalidExBoundArgument", new object[]
					{
						"ItemHeight",
						value.ToString(CultureInfo.CurrentCulture),
						0.ToString(CultureInfo.CurrentCulture),
						"256"
					}));
				}
				if (this.itemHeight != value)
				{
					this.itemHeight = value;
					if (this.drawMode == DrawMode.OwnerDrawFixed && base.IsHandleCreated)
					{
						this.BeginUpdate();
						base.SendMessage(416, 0, value);
						if (this.IntegralHeight)
						{
							Size size = base.Size;
							base.Size = new Size(size.Width + 1, size.Height);
							base.Size = size;
						}
						this.EndUpdate();
					}
				}
			}
		}

		// Token: 0x170009E3 RID: 2531
		// (get) Token: 0x060028AE RID: 10414 RVA: 0x000BDCB8 File Offset: 0x000BBEB8
		[SRCategory("CatData")]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		[Localizable(true)]
		[SRDescription("ListBoxItemsDescr")]
		[Editor("System.Windows.Forms.Design.ListControlStringCollectionEditor, System.Design, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a", typeof(UITypeEditor))]
		[MergableProperty(false)]
		public ListBox.ObjectCollection Items
		{
			get
			{
				if (this.itemsCollection == null)
				{
					this.itemsCollection = this.CreateItemCollection();
				}
				return this.itemsCollection;
			}
		}

		// Token: 0x170009E4 RID: 2532
		// (get) Token: 0x060028AF RID: 10415 RVA: 0x000BDCD4 File Offset: 0x000BBED4
		internal virtual int MaxItemWidth
		{
			get
			{
				if (this.horizontalExtent > 0)
				{
					return this.horizontalExtent;
				}
				if (this.DrawMode != DrawMode.Normal)
				{
					return -1;
				}
				if (this.maxWidth > -1)
				{
					return this.maxWidth;
				}
				this.maxWidth = this.ComputeMaxItemWidth(this.maxWidth);
				return this.maxWidth;
			}
		}

		// Token: 0x170009E5 RID: 2533
		// (get) Token: 0x060028B0 RID: 10416 RVA: 0x000BDD23 File Offset: 0x000BBF23
		// (set) Token: 0x060028B1 RID: 10417 RVA: 0x000BDD2B File Offset: 0x000BBF2B
		[SRCategory("CatBehavior")]
		[DefaultValue(false)]
		[SRDescription("ListBoxMultiColumnDescr")]
		public bool MultiColumn
		{
			get
			{
				return this.multiColumn;
			}
			set
			{
				if (this.multiColumn != value)
				{
					if (value && this.drawMode == DrawMode.OwnerDrawVariable)
					{
						throw new ArgumentException(SR.GetString("ListBoxVarHeightMultiCol"), "value");
					}
					this.multiColumn = value;
					base.RecreateHandle();
				}
			}
		}

		// Token: 0x170009E6 RID: 2534
		// (get) Token: 0x060028B2 RID: 10418 RVA: 0x000BDD64 File Offset: 0x000BBF64
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Advanced)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[SRDescription("ListBoxPreferredHeightDescr")]
		public int PreferredHeight
		{
			get
			{
				int num = 0;
				if (this.drawMode == DrawMode.OwnerDrawVariable)
				{
					if (base.RecreatingHandle || base.GetState(262144))
					{
						num = base.Height;
					}
					else if (this.itemsCollection != null)
					{
						int count = this.itemsCollection.Count;
						for (int i = 0; i < count; i++)
						{
							num += this.GetItemHeight(i);
						}
					}
				}
				else
				{
					int num2 = (this.itemsCollection == null || this.itemsCollection.Count == 0) ? 1 : this.itemsCollection.Count;
					num = this.GetItemHeight(0) * num2;
				}
				if (this.borderStyle != BorderStyle.None)
				{
					num += SystemInformation.BorderSize.Height * 4 + 3;
				}
				return num;
			}
		}

		// Token: 0x060028B3 RID: 10419 RVA: 0x000BDE14 File Offset: 0x000BC014
		internal override Size GetPreferredSizeCore(Size proposedConstraints)
		{
			int preferredHeight = this.PreferredHeight;
			if (base.IsHandleCreated)
			{
				int num = this.SizeFromClientSize(new Size(this.MaxItemWidth, preferredHeight)).Width;
				num += SystemInformation.VerticalScrollBarWidth + 4;
				return new Size(num, preferredHeight) + this.Padding.Size;
			}
			return this.DefaultSize;
		}

		// Token: 0x170009E7 RID: 2535
		// (get) Token: 0x060028B4 RID: 10420 RVA: 0x000BDE78 File Offset: 0x000BC078
		// (set) Token: 0x060028B5 RID: 10421 RVA: 0x000BDE89 File Offset: 0x000BC089
		public override RightToLeft RightToLeft
		{
			get
			{
				if (!ListBox.RunningOnWin2K)
				{
					return RightToLeft.No;
				}
				return base.RightToLeft;
			}
			set
			{
				base.RightToLeft = value;
			}
		}

		// Token: 0x170009E8 RID: 2536
		// (get) Token: 0x060028B6 RID: 10422 RVA: 0x000BDE92 File Offset: 0x000BC092
		private static bool RunningOnWin2K
		{
			get
			{
				if (!ListBox.checkedOS && (Environment.OSVersion.Platform != PlatformID.Win32NT || Environment.OSVersion.Version.Major < 5))
				{
					ListBox.runningOnWin2K = false;
					ListBox.checkedOS = true;
				}
				return ListBox.runningOnWin2K;
			}
		}

		// Token: 0x170009E9 RID: 2537
		// (get) Token: 0x060028B7 RID: 10423 RVA: 0x000BDECB File Offset: 0x000BC0CB
		// (set) Token: 0x060028B8 RID: 10424 RVA: 0x000BDED3 File Offset: 0x000BC0D3
		[SRCategory("CatBehavior")]
		[DefaultValue(false)]
		[Localizable(true)]
		[SRDescription("ListBoxScrollIsVisibleDescr")]
		public bool ScrollAlwaysVisible
		{
			get
			{
				return this.scrollAlwaysVisible;
			}
			set
			{
				if (this.scrollAlwaysVisible != value)
				{
					this.scrollAlwaysVisible = value;
					base.RecreateHandle();
				}
			}
		}

		// Token: 0x170009EA RID: 2538
		// (get) Token: 0x060028B9 RID: 10425 RVA: 0x000BDEEB File Offset: 0x000BC0EB
		protected override bool AllowSelection
		{
			get
			{
				return this.selectionMode > SelectionMode.None;
			}
		}

		// Token: 0x170009EB RID: 2539
		// (get) Token: 0x060028BA RID: 10426 RVA: 0x000BDEF8 File Offset: 0x000BC0F8
		// (set) Token: 0x060028BB RID: 10427 RVA: 0x000BDF70 File Offset: 0x000BC170
		[Browsable(false)]
		[Bindable(true)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[SRDescription("ListBoxSelectedIndexDescr")]
		public override int SelectedIndex
		{
			get
			{
				SelectionMode selectionMode = this.selectionModeChanging ? this.cachedSelectionMode : this.selectionMode;
				if (selectionMode == SelectionMode.None)
				{
					return -1;
				}
				if (selectionMode == SelectionMode.One && base.IsHandleCreated)
				{
					return (int)((long)base.SendMessage(392, 0, 0));
				}
				if (this.itemsCollection != null && this.SelectedItems.Count > 0)
				{
					return this.Items.IndexOfIdentifier(this.SelectedItems.GetObjectAt(0));
				}
				return -1;
			}
			set
			{
				int num = (this.itemsCollection == null) ? 0 : this.itemsCollection.Count;
				if (value < -1 || value >= num)
				{
					throw new ArgumentOutOfRangeException("SelectedIndex", SR.GetString("InvalidArgument", new object[]
					{
						"SelectedIndex",
						value.ToString(CultureInfo.CurrentCulture)
					}));
				}
				if (this.selectionMode == SelectionMode.None)
				{
					throw new ArgumentException(SR.GetString("ListBoxInvalidSelectionMode"), "SelectedIndex");
				}
				if (this.selectionMode == SelectionMode.One && value != -1)
				{
					int selectedIndex = this.SelectedIndex;
					if (selectedIndex != value)
					{
						if (selectedIndex != -1)
						{
							this.SelectedItems.SetSelected(selectedIndex, false);
						}
						this.SelectedItems.SetSelected(value, true);
						if (base.IsHandleCreated)
						{
							this.NativeSetSelected(value, true);
						}
						this.OnSelectedIndexChanged(EventArgs.Empty);
						return;
					}
				}
				else if (value == -1)
				{
					if (this.SelectedIndex != -1)
					{
						this.ClearSelected();
						return;
					}
				}
				else if (!this.SelectedItems.GetSelected(value))
				{
					this.SelectedItems.SetSelected(value, true);
					if (base.IsHandleCreated)
					{
						this.NativeSetSelected(value, true);
					}
					this.OnSelectedIndexChanged(EventArgs.Empty);
				}
			}
		}

		// Token: 0x170009EC RID: 2540
		// (get) Token: 0x060028BC RID: 10428 RVA: 0x000BE08A File Offset: 0x000BC28A
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[SRDescription("ListBoxSelectedIndicesDescr")]
		public ListBox.SelectedIndexCollection SelectedIndices
		{
			get
			{
				if (this.selectedIndices == null)
				{
					this.selectedIndices = new ListBox.SelectedIndexCollection(this);
				}
				return this.selectedIndices;
			}
		}

		// Token: 0x170009ED RID: 2541
		// (get) Token: 0x060028BD RID: 10429 RVA: 0x000BE0A6 File Offset: 0x000BC2A6
		// (set) Token: 0x060028BE RID: 10430 RVA: 0x000BE0C4 File Offset: 0x000BC2C4
		[Browsable(false)]
		[Bindable(true)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[SRDescription("ListBoxSelectedItemDescr")]
		public object SelectedItem
		{
			get
			{
				if (this.SelectedItems.Count > 0)
				{
					return this.SelectedItems[0];
				}
				return null;
			}
			set
			{
				if (this.itemsCollection != null)
				{
					if (value != null)
					{
						int num = this.itemsCollection.IndexOf(value);
						if (num != -1)
						{
							this.SelectedIndex = num;
							return;
						}
					}
					else
					{
						this.SelectedIndex = -1;
					}
				}
			}
		}

		// Token: 0x170009EE RID: 2542
		// (get) Token: 0x060028BF RID: 10431 RVA: 0x000BE0FC File Offset: 0x000BC2FC
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[SRDescription("ListBoxSelectedItemsDescr")]
		public ListBox.SelectedObjectCollection SelectedItems
		{
			get
			{
				if (this.selectedItems == null)
				{
					this.selectedItems = new ListBox.SelectedObjectCollection(this);
				}
				return this.selectedItems;
			}
		}

		// Token: 0x170009EF RID: 2543
		// (get) Token: 0x060028C0 RID: 10432 RVA: 0x000BE118 File Offset: 0x000BC318
		// (set) Token: 0x060028C1 RID: 10433 RVA: 0x000BE120 File Offset: 0x000BC320
		[SRCategory("CatBehavior")]
		[DefaultValue(SelectionMode.One)]
		[SRDescription("ListBoxSelectionModeDescr")]
		public virtual SelectionMode SelectionMode
		{
			get
			{
				return this.selectionMode;
			}
			set
			{
				if (!ClientUtils.IsEnumValid(value, (int)value, 0, 3))
				{
					throw new InvalidEnumArgumentException("value", (int)value, typeof(SelectionMode));
				}
				if (this.selectionMode != value)
				{
					this.SelectedItems.EnsureUpToDate();
					this.selectionMode = value;
					try
					{
						this.selectionModeChanging = true;
						base.RecreateHandle();
					}
					finally
					{
						this.selectionModeChanging = false;
						this.cachedSelectionMode = this.selectionMode;
						if (base.IsHandleCreated)
						{
							this.NativeUpdateSelection();
						}
					}
				}
			}
		}

		// Token: 0x170009F0 RID: 2544
		// (get) Token: 0x060028C2 RID: 10434 RVA: 0x000BE1B0 File Offset: 0x000BC3B0
		// (set) Token: 0x060028C3 RID: 10435 RVA: 0x000BE1B8 File Offset: 0x000BC3B8
		[SRCategory("CatBehavior")]
		[DefaultValue(false)]
		[SRDescription("ListBoxSortedDescr")]
		public bool Sorted
		{
			get
			{
				return this.sorted;
			}
			set
			{
				if (this.sorted != value)
				{
					this.sorted = value;
					if (this.sorted && this.itemsCollection != null && this.itemsCollection.Count >= 1)
					{
						this.Sort();
					}
				}
			}
		}

		// Token: 0x170009F1 RID: 2545
		// (get) Token: 0x060028C4 RID: 10436 RVA: 0x000BE1EE File Offset: 0x000BC3EE
		// (set) Token: 0x060028C5 RID: 10437 RVA: 0x000BE230 File Offset: 0x000BC430
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Advanced)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Bindable(false)]
		public override string Text
		{
			get
			{
				if (this.SelectionMode == SelectionMode.None || this.SelectedItem == null)
				{
					return base.Text;
				}
				if (base.FormattingEnabled)
				{
					return base.GetItemText(this.SelectedItem);
				}
				return base.FilterItemOnProperty(this.SelectedItem).ToString();
			}
			set
			{
				base.Text = value;
				if (this.SelectionMode != SelectionMode.None && value != null && (this.SelectedItem == null || !value.Equals(base.GetItemText(this.SelectedItem))))
				{
					int count = this.Items.Count;
					for (int i = 0; i < count; i++)
					{
						if (string.Compare(value, base.GetItemText(this.Items[i]), true, CultureInfo.CurrentCulture) == 0)
						{
							this.SelectedIndex = i;
							return;
						}
					}
				}
			}
		}

		// Token: 0x140001DD RID: 477
		// (add) Token: 0x060028C6 RID: 10438 RVA: 0x0003E685 File Offset: 0x0003C885
		// (remove) Token: 0x060028C7 RID: 10439 RVA: 0x0003E68E File Offset: 0x0003C88E
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Advanced)]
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

		// Token: 0x170009F2 RID: 2546
		// (get) Token: 0x060028C8 RID: 10440 RVA: 0x000BE2AB File Offset: 0x000BC4AB
		// (set) Token: 0x060028C9 RID: 10441 RVA: 0x000BE2CF File Offset: 0x000BC4CF
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[SRDescription("ListBoxTopIndexDescr")]
		public int TopIndex
		{
			get
			{
				if (base.IsHandleCreated)
				{
					return (int)((long)base.SendMessage(398, 0, 0));
				}
				return this.topIndex;
			}
			set
			{
				if (base.IsHandleCreated)
				{
					base.SendMessage(407, value, 0);
					return;
				}
				this.topIndex = value;
			}
		}

		// Token: 0x170009F3 RID: 2547
		// (get) Token: 0x060028CA RID: 10442 RVA: 0x000BE2EF File Offset: 0x000BC4EF
		// (set) Token: 0x060028CB RID: 10443 RVA: 0x000BE2F7 File Offset: 0x000BC4F7
		[SRCategory("CatBehavior")]
		[DefaultValue(true)]
		[SRDescription("ListBoxUseTabStopsDescr")]
		public bool UseTabStops
		{
			get
			{
				return this.useTabStops;
			}
			set
			{
				if (this.useTabStops != value)
				{
					this.useTabStops = value;
					base.RecreateHandle();
				}
			}
		}

		// Token: 0x170009F4 RID: 2548
		// (get) Token: 0x060028CC RID: 10444 RVA: 0x000BE30F File Offset: 0x000BC50F
		[SRCategory("CatBehavior")]
		[SRDescription("ListBoxCustomTabOffsetsDescr")]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		[Browsable(false)]
		public ListBox.IntegerCollection CustomTabOffsets
		{
			get
			{
				if (this.customTabOffsets == null)
				{
					this.customTabOffsets = new ListBox.IntegerCollection(this);
				}
				return this.customTabOffsets;
			}
		}

		// Token: 0x060028CD RID: 10445 RVA: 0x000BE32C File Offset: 0x000BC52C
		[Obsolete("This method has been deprecated.  There is no replacement.  http://go.microsoft.com/fwlink/?linkid=14202")]
		protected virtual void AddItemsCore(object[] value)
		{
			if (value == null || value.Length == 0)
			{
				return;
			}
			this.Items.AddRangeInternal(value);
		}

		// Token: 0x140001DE RID: 478
		// (add) Token: 0x060028CE RID: 10446 RVA: 0x000A2DC2 File Offset: 0x000A0FC2
		// (remove) Token: 0x060028CF RID: 10447 RVA: 0x000A2DCB File Offset: 0x000A0FCB
		[Browsable(true)]
		[EditorBrowsable(EditorBrowsableState.Always)]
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

		// Token: 0x140001DF RID: 479
		// (add) Token: 0x060028D0 RID: 10448 RVA: 0x000A3239 File Offset: 0x000A1439
		// (remove) Token: 0x060028D1 RID: 10449 RVA: 0x000A3242 File Offset: 0x000A1442
		[Browsable(true)]
		[EditorBrowsable(EditorBrowsableState.Always)]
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

		// Token: 0x170009F5 RID: 2549
		// (get) Token: 0x060028D2 RID: 10450 RVA: 0x0002057A File Offset: 0x0001E77A
		// (set) Token: 0x060028D3 RID: 10451 RVA: 0x00020582 File Offset: 0x0001E782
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

		// Token: 0x140001E0 RID: 480
		// (add) Token: 0x060028D4 RID: 10452 RVA: 0x0002058B File Offset: 0x0001E78B
		// (remove) Token: 0x060028D5 RID: 10453 RVA: 0x00020594 File Offset: 0x0001E794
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

		// Token: 0x140001E1 RID: 481
		// (add) Token: 0x060028D6 RID: 10454 RVA: 0x00020E17 File Offset: 0x0001F017
		// (remove) Token: 0x060028D7 RID: 10455 RVA: 0x00020E20 File Offset: 0x0001F020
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

		// Token: 0x140001E2 RID: 482
		// (add) Token: 0x060028D8 RID: 10456 RVA: 0x000BE353 File Offset: 0x000BC553
		// (remove) Token: 0x060028D9 RID: 10457 RVA: 0x000BE366 File Offset: 0x000BC566
		[SRCategory("CatBehavior")]
		[SRDescription("drawItemEventDescr")]
		public event DrawItemEventHandler DrawItem
		{
			add
			{
				base.Events.AddHandler(ListBox.EVENT_DRAWITEM, value);
			}
			remove
			{
				base.Events.RemoveHandler(ListBox.EVENT_DRAWITEM, value);
			}
		}

		// Token: 0x140001E3 RID: 483
		// (add) Token: 0x060028DA RID: 10458 RVA: 0x000BE379 File Offset: 0x000BC579
		// (remove) Token: 0x060028DB RID: 10459 RVA: 0x000BE38C File Offset: 0x000BC58C
		[SRCategory("CatBehavior")]
		[SRDescription("measureItemEventDescr")]
		public event MeasureItemEventHandler MeasureItem
		{
			add
			{
				base.Events.AddHandler(ListBox.EVENT_MEASUREITEM, value);
			}
			remove
			{
				base.Events.RemoveHandler(ListBox.EVENT_MEASUREITEM, value);
			}
		}

		// Token: 0x140001E4 RID: 484
		// (add) Token: 0x060028DC RID: 10460 RVA: 0x000BE39F File Offset: 0x000BC59F
		// (remove) Token: 0x060028DD RID: 10461 RVA: 0x000BE3B2 File Offset: 0x000BC5B2
		[SRCategory("CatBehavior")]
		[SRDescription("selectedIndexChangedEventDescr")]
		public event EventHandler SelectedIndexChanged
		{
			add
			{
				base.Events.AddHandler(ListBox.EVENT_SELECTEDINDEXCHANGED, value);
			}
			remove
			{
				base.Events.RemoveHandler(ListBox.EVENT_SELECTEDINDEXCHANGED, value);
			}
		}

		// Token: 0x060028DE RID: 10462 RVA: 0x000BE3C5 File Offset: 0x000BC5C5
		public void BeginUpdate()
		{
			base.BeginUpdateInternal();
			this.updateCount++;
		}

		// Token: 0x060028DF RID: 10463 RVA: 0x000BE3DB File Offset: 0x000BC5DB
		private void CheckIndex(int index)
		{
			if (index < 0 || index >= this.Items.Count)
			{
				throw new ArgumentOutOfRangeException("index", SR.GetString("IndexOutOfRange", new object[]
				{
					index.ToString(CultureInfo.CurrentCulture)
				}));
			}
		}

		// Token: 0x060028E0 RID: 10464 RVA: 0x000BE419 File Offset: 0x000BC619
		private void CheckNoDataSource()
		{
			if (base.DataSource != null)
			{
				throw new ArgumentException(SR.GetString("DataSourceLocksItems"));
			}
		}

		// Token: 0x060028E1 RID: 10465 RVA: 0x000BE433 File Offset: 0x000BC633
		protected virtual ListBox.ObjectCollection CreateItemCollection()
		{
			return new ListBox.ObjectCollection(this);
		}

		// Token: 0x060028E2 RID: 10466 RVA: 0x000BE43C File Offset: 0x000BC63C
		internal virtual int ComputeMaxItemWidth(int oldMax)
		{
			string[] array = new string[this.Items.Count];
			for (int i = 0; i < this.Items.Count; i++)
			{
				array[i] = base.GetItemText(this.Items[i]);
			}
			return Math.Max(oldMax, LayoutUtils.OldGetLargestStringSizeInCollection(this.Font, array).Width);
		}

		// Token: 0x060028E3 RID: 10467 RVA: 0x000BE4A0 File Offset: 0x000BC6A0
		public void ClearSelected()
		{
			bool flag = false;
			int num = (this.itemsCollection == null) ? 0 : this.itemsCollection.Count;
			for (int i = 0; i < num; i++)
			{
				if (this.SelectedItems.GetSelected(i))
				{
					flag = true;
					this.SelectedItems.SetSelected(i, false);
					if (base.IsHandleCreated)
					{
						this.NativeSetSelected(i, false);
					}
				}
			}
			if (flag)
			{
				this.OnSelectedIndexChanged(EventArgs.Empty);
			}
		}

		// Token: 0x060028E4 RID: 10468 RVA: 0x000BE50D File Offset: 0x000BC70D
		public void EndUpdate()
		{
			base.EndUpdateInternal();
			this.updateCount--;
		}

		// Token: 0x060028E5 RID: 10469 RVA: 0x000BE524 File Offset: 0x000BC724
		public int FindString(string s)
		{
			return this.FindString(s, -1);
		}

		// Token: 0x060028E6 RID: 10470 RVA: 0x000BE530 File Offset: 0x000BC730
		public int FindString(string s, int startIndex)
		{
			if (s == null)
			{
				return -1;
			}
			int num = (this.itemsCollection == null) ? 0 : this.itemsCollection.Count;
			if (num == 0)
			{
				return -1;
			}
			if (startIndex < -1 || startIndex >= num)
			{
				throw new ArgumentOutOfRangeException("startIndex");
			}
			return base.FindStringInternal(s, this.Items, startIndex, false);
		}

		// Token: 0x060028E7 RID: 10471 RVA: 0x000BE580 File Offset: 0x000BC780
		public int FindStringExact(string s)
		{
			return this.FindStringExact(s, -1);
		}

		// Token: 0x060028E8 RID: 10472 RVA: 0x000BE58C File Offset: 0x000BC78C
		public int FindStringExact(string s, int startIndex)
		{
			if (s == null)
			{
				return -1;
			}
			int num = (this.itemsCollection == null) ? 0 : this.itemsCollection.Count;
			if (num == 0)
			{
				return -1;
			}
			if (startIndex < -1 || startIndex >= num)
			{
				throw new ArgumentOutOfRangeException("startIndex");
			}
			return base.FindStringInternal(s, this.Items, startIndex, true);
		}

		// Token: 0x060028E9 RID: 10473 RVA: 0x000BE5DC File Offset: 0x000BC7DC
		public int GetItemHeight(int index)
		{
			int num = (this.itemsCollection == null) ? 0 : this.itemsCollection.Count;
			if (index < 0 || (index > 0 && index >= num))
			{
				throw new ArgumentOutOfRangeException("index", SR.GetString("InvalidArgument", new object[]
				{
					"index",
					index.ToString(CultureInfo.CurrentCulture)
				}));
			}
			if (this.drawMode != DrawMode.OwnerDrawVariable)
			{
				index = 0;
			}
			if (!base.IsHandleCreated)
			{
				return this.itemHeight;
			}
			int num2 = (int)((long)base.SendMessage(417, index, 0));
			if (num2 == -1)
			{
				throw new Win32Exception();
			}
			return num2;
		}

		// Token: 0x060028EA RID: 10474 RVA: 0x000BE678 File Offset: 0x000BC878
		public Rectangle GetItemRectangle(int index)
		{
			this.CheckIndex(index);
			NativeMethods.RECT rect = default(NativeMethods.RECT);
			base.SendMessage(408, index, ref rect);
			return Rectangle.FromLTRB(rect.left, rect.top, rect.right, rect.bottom);
		}

		// Token: 0x060028EB RID: 10475 RVA: 0x000BE6C0 File Offset: 0x000BC8C0
		[EditorBrowsable(EditorBrowsableState.Advanced)]
		protected override Rectangle GetScaledBounds(Rectangle bounds, SizeF factor, BoundsSpecified specified)
		{
			bounds.Height = this.requestedHeight;
			return base.GetScaledBounds(bounds, factor, specified);
		}

		// Token: 0x060028EC RID: 10476 RVA: 0x000BE6D8 File Offset: 0x000BC8D8
		public bool GetSelected(int index)
		{
			this.CheckIndex(index);
			return this.GetSelectedInternal(index);
		}

		// Token: 0x060028ED RID: 10477 RVA: 0x000BE6E8 File Offset: 0x000BC8E8
		private bool GetSelectedInternal(int index)
		{
			if (!base.IsHandleCreated)
			{
				return this.itemsCollection != null && this.SelectedItems.GetSelected(index);
			}
			int num = (int)((long)base.SendMessage(391, index, 0));
			if (num == -1)
			{
				throw new Win32Exception();
			}
			return num > 0;
		}

		// Token: 0x060028EE RID: 10478 RVA: 0x000BE739 File Offset: 0x000BC939
		public int IndexFromPoint(Point p)
		{
			return this.IndexFromPoint(p.X, p.Y);
		}

		// Token: 0x060028EF RID: 10479 RVA: 0x000BE750 File Offset: 0x000BC950
		public int IndexFromPoint(int x, int y)
		{
			NativeMethods.RECT rect = default(NativeMethods.RECT);
			UnsafeNativeMethods.GetClientRect(new HandleRef(this, base.Handle), ref rect);
			if (rect.left <= x && x < rect.right && rect.top <= y && y < rect.bottom)
			{
				int n = (int)((long)base.SendMessage(425, 0, (int)((long)NativeMethods.Util.MAKELPARAM(x, y))));
				if (NativeMethods.Util.HIWORD(n) == 0)
				{
					return NativeMethods.Util.LOWORD(n);
				}
			}
			return -1;
		}

		// Token: 0x060028F0 RID: 10480 RVA: 0x000BE7D0 File Offset: 0x000BC9D0
		private int NativeAdd(object item)
		{
			int num = (int)((long)base.SendMessage(384, 0, base.GetItemText(item)));
			if (num == -2)
			{
				throw new OutOfMemoryException();
			}
			if (num == -1)
			{
				throw new OutOfMemoryException(SR.GetString("ListBoxItemOverflow"));
			}
			return num;
		}

		// Token: 0x060028F1 RID: 10481 RVA: 0x000BE817 File Offset: 0x000BCA17
		private void NativeClear()
		{
			base.SendMessage(388, 0, 0);
		}

		// Token: 0x060028F2 RID: 10482 RVA: 0x000BE828 File Offset: 0x000BCA28
		internal string NativeGetItemText(int index)
		{
			int num = (int)((long)base.SendMessage(394, index, 0));
			StringBuilder stringBuilder = new StringBuilder(num + 1);
			UnsafeNativeMethods.SendMessage(new HandleRef(this, base.Handle), 393, index, stringBuilder);
			return stringBuilder.ToString();
		}

		// Token: 0x060028F3 RID: 10483 RVA: 0x000BE874 File Offset: 0x000BCA74
		private int NativeInsert(int index, object item)
		{
			int num = (int)((long)base.SendMessage(385, index, base.GetItemText(item)));
			if (num == -2)
			{
				throw new OutOfMemoryException();
			}
			if (num == -1)
			{
				throw new OutOfMemoryException(SR.GetString("ListBoxItemOverflow"));
			}
			return num;
		}

		// Token: 0x060028F4 RID: 10484 RVA: 0x000BE8BC File Offset: 0x000BCABC
		private void NativeRemoveAt(int index)
		{
			bool flag = (int)((long)base.SendMessage(391, (IntPtr)index, IntPtr.Zero)) > 0;
			base.SendMessage(386, index, 0);
			if (flag)
			{
				this.OnSelectedIndexChanged(EventArgs.Empty);
			}
		}

		// Token: 0x060028F5 RID: 10485 RVA: 0x000BE905 File Offset: 0x000BCB05
		private void NativeSetSelected(int index, bool value)
		{
			if (this.selectionMode == SelectionMode.One)
			{
				base.SendMessage(390, value ? index : -1, 0);
				return;
			}
			base.SendMessage(389, value ? -1 : 0, index);
		}

		// Token: 0x060028F6 RID: 10486 RVA: 0x000BE93C File Offset: 0x000BCB3C
		private void NativeUpdateSelection()
		{
			int count = this.Items.Count;
			for (int i = 0; i < count; i++)
			{
				this.SelectedItems.SetSelected(i, false);
			}
			int[] array = null;
			SelectionMode selectionMode = this.selectionMode;
			if (selectionMode != SelectionMode.One)
			{
				if (selectionMode - SelectionMode.MultiSimple <= 1)
				{
					int num = (int)((long)base.SendMessage(400, 0, 0));
					if (num > 0)
					{
						array = new int[num];
						UnsafeNativeMethods.SendMessage(new HandleRef(this, base.Handle), 401, num, array);
					}
				}
			}
			else
			{
				int num2 = (int)((long)base.SendMessage(392, 0, 0));
				if (num2 >= 0)
				{
					array = new int[]
					{
						num2
					};
				}
			}
			if (array != null)
			{
				foreach (int index in array)
				{
					this.SelectedItems.SetSelected(index, true);
				}
			}
		}

		// Token: 0x060028F7 RID: 10487 RVA: 0x000BEA15 File Offset: 0x000BCC15
		protected override void OnChangeUICues(UICuesEventArgs e)
		{
			base.Invalidate();
			base.OnChangeUICues(e);
		}

		// Token: 0x060028F8 RID: 10488 RVA: 0x000BEA24 File Offset: 0x000BCC24
		protected virtual void OnDrawItem(DrawItemEventArgs e)
		{
			DrawItemEventHandler drawItemEventHandler = (DrawItemEventHandler)base.Events[ListBox.EVENT_DRAWITEM];
			if (drawItemEventHandler != null)
			{
				drawItemEventHandler(this, e);
			}
		}

		// Token: 0x060028F9 RID: 10489 RVA: 0x000BEA54 File Offset: 0x000BCC54
		protected override void OnHandleCreated(EventArgs e)
		{
			base.OnHandleCreated(e);
			base.SendMessage(421, CultureInfo.CurrentCulture.LCID, 0);
			if (this.columnWidth != 0)
			{
				base.SendMessage(405, this.columnWidth, 0);
			}
			if (this.drawMode == DrawMode.OwnerDrawFixed)
			{
				base.SendMessage(416, 0, this.ItemHeight);
			}
			if (this.topIndex != 0)
			{
				base.SendMessage(407, this.topIndex, 0);
			}
			if (this.UseCustomTabOffsets && this.CustomTabOffsets != null)
			{
				int count = this.CustomTabOffsets.Count;
				int[] array = new int[count];
				this.CustomTabOffsets.CopyTo(array, 0);
				UnsafeNativeMethods.SendMessage(new HandleRef(this, base.Handle), 402, count, array);
			}
			if (this.itemsCollection != null)
			{
				int count2 = this.itemsCollection.Count;
				for (int i = 0; i < count2; i++)
				{
					this.NativeAdd(this.itemsCollection[i]);
					if (this.selectionMode != SelectionMode.None && this.selectedItems != null)
					{
						this.selectedItems.PushSelectionIntoNativeListBox(i);
					}
				}
			}
			if (this.selectedItems != null && this.selectedItems.Count > 0 && this.selectionMode == SelectionMode.One)
			{
				this.SelectedItems.Dirty();
				this.SelectedItems.EnsureUpToDate();
			}
			this.UpdateHorizontalExtent();
		}

		// Token: 0x060028FA RID: 10490 RVA: 0x000BEBA4 File Offset: 0x000BCDA4
		protected override void OnHandleDestroyed(EventArgs e)
		{
			this.SelectedItems.EnsureUpToDate();
			if (base.Disposing)
			{
				this.itemsCollection = null;
			}
			base.OnHandleDestroyed(e);
		}

		// Token: 0x060028FB RID: 10491 RVA: 0x000BEBC8 File Offset: 0x000BCDC8
		protected virtual void OnMeasureItem(MeasureItemEventArgs e)
		{
			MeasureItemEventHandler measureItemEventHandler = (MeasureItemEventHandler)base.Events[ListBox.EVENT_MEASUREITEM];
			if (measureItemEventHandler != null)
			{
				measureItemEventHandler(this, e);
			}
		}

		// Token: 0x060028FC RID: 10492 RVA: 0x000BEBF6 File Offset: 0x000BCDF6
		protected override void OnFontChanged(EventArgs e)
		{
			base.OnFontChanged(e);
			this.UpdateFontCache();
		}

		// Token: 0x060028FD RID: 10493 RVA: 0x000BEC05 File Offset: 0x000BCE05
		protected override void OnParentChanged(EventArgs e)
		{
			base.OnParentChanged(e);
			if (this.ParentInternal != null)
			{
				base.RecreateHandle();
			}
		}

		// Token: 0x060028FE RID: 10494 RVA: 0x000BEC1C File Offset: 0x000BCE1C
		protected override void OnResize(EventArgs e)
		{
			base.OnResize(e);
			if (this.RightToLeft == RightToLeft.Yes || this.HorizontalScrollbar)
			{
				base.Invalidate();
			}
		}

		// Token: 0x060028FF RID: 10495 RVA: 0x000BEC3C File Offset: 0x000BCE3C
		protected override void OnSelectedIndexChanged(EventArgs e)
		{
			base.OnSelectedIndexChanged(e);
			if (base.DataManager != null && base.DataManager.Position != this.SelectedIndex && (!base.FormattingEnabled || this.SelectedIndex != -1))
			{
				base.DataManager.Position = this.SelectedIndex;
			}
			EventHandler eventHandler = (EventHandler)base.Events[ListBox.EVENT_SELECTEDINDEXCHANGED];
			if (eventHandler != null)
			{
				eventHandler(this, e);
			}
		}

		// Token: 0x06002900 RID: 10496 RVA: 0x000BECAE File Offset: 0x000BCEAE
		protected override void OnSelectedValueChanged(EventArgs e)
		{
			base.OnSelectedValueChanged(e);
			this.selectedValueChangedFired = true;
		}

		// Token: 0x06002901 RID: 10497 RVA: 0x000BECBE File Offset: 0x000BCEBE
		protected override void OnDataSourceChanged(EventArgs e)
		{
			if (base.DataSource == null)
			{
				this.BeginUpdate();
				this.SelectedIndex = -1;
				this.Items.ClearInternal();
				this.EndUpdate();
			}
			base.OnDataSourceChanged(e);
			this.RefreshItems();
		}

		// Token: 0x06002902 RID: 10498 RVA: 0x000BECF3 File Offset: 0x000BCEF3
		protected override void OnDisplayMemberChanged(EventArgs e)
		{
			base.OnDisplayMemberChanged(e);
			this.RefreshItems();
			if (this.SelectionMode != SelectionMode.None && base.DataManager != null)
			{
				this.SelectedIndex = base.DataManager.Position;
			}
		}

		// Token: 0x06002903 RID: 10499 RVA: 0x000BED24 File Offset: 0x000BCF24
		public override void Refresh()
		{
			if (this.drawMode == DrawMode.OwnerDrawVariable)
			{
				int count = this.Items.Count;
				Graphics graphics = base.CreateGraphicsInternal();
				try
				{
					for (int i = 0; i < count; i++)
					{
						MeasureItemEventArgs e = new MeasureItemEventArgs(graphics, i, this.ItemHeight);
						this.OnMeasureItem(e);
					}
				}
				finally
				{
					graphics.Dispose();
				}
			}
			base.Refresh();
		}

		// Token: 0x06002904 RID: 10500 RVA: 0x000BED90 File Offset: 0x000BCF90
		protected override void RefreshItems()
		{
			ListBox.ObjectCollection objectCollection = this.itemsCollection;
			this.itemsCollection = null;
			this.selectedIndices = null;
			if (base.IsHandleCreated)
			{
				this.NativeClear();
			}
			object[] array = null;
			if (base.DataManager != null && base.DataManager.Count != -1)
			{
				array = new object[base.DataManager.Count];
				for (int i = 0; i < array.Length; i++)
				{
					array[i] = base.DataManager[i];
				}
			}
			else if (objectCollection != null)
			{
				array = new object[objectCollection.Count];
				objectCollection.CopyTo(array, 0);
			}
			if (array != null)
			{
				this.Items.AddRangeInternal(array);
			}
			if (this.SelectionMode != SelectionMode.None)
			{
				if (base.DataManager != null)
				{
					this.SelectedIndex = base.DataManager.Position;
					return;
				}
				if (objectCollection != null)
				{
					int count = objectCollection.Count;
					for (int j = 0; j < count; j++)
					{
						if (objectCollection.InnerArray.GetState(j, ListBox.SelectedObjectCollection.SelectedObjectMask))
						{
							this.SelectedItem = objectCollection[j];
						}
					}
				}
			}
		}

		// Token: 0x06002905 RID: 10501 RVA: 0x000BEE8C File Offset: 0x000BD08C
		protected override void RefreshItem(int index)
		{
			this.Items.SetItemInternal(index, this.Items[index]);
		}

		// Token: 0x06002906 RID: 10502 RVA: 0x000BEEA6 File Offset: 0x000BD0A6
		public override void ResetBackColor()
		{
			base.ResetBackColor();
		}

		// Token: 0x06002907 RID: 10503 RVA: 0x000BEEAE File Offset: 0x000BD0AE
		public override void ResetForeColor()
		{
			base.ResetForeColor();
		}

		// Token: 0x06002908 RID: 10504 RVA: 0x000BEEB6 File Offset: 0x000BD0B6
		private void ResetItemHeight()
		{
			this.itemHeight = 13;
		}

		// Token: 0x06002909 RID: 10505 RVA: 0x000BEEC0 File Offset: 0x000BD0C0
		protected override void ScaleControl(SizeF factor, BoundsSpecified specified)
		{
			if (factor.Width != 1f && factor.Height != 1f)
			{
				this.UpdateFontCache();
			}
			base.ScaleControl(factor, specified);
		}

		// Token: 0x0600290A RID: 10506 RVA: 0x000BEEEC File Offset: 0x000BD0EC
		protected override void SetBoundsCore(int x, int y, int width, int height, BoundsSpecified specified)
		{
			if (!this.integralHeightAdjust && height != base.Height)
			{
				this.requestedHeight = height;
			}
			base.SetBoundsCore(x, y, width, height, specified);
		}

		// Token: 0x0600290B RID: 10507 RVA: 0x000BEF18 File Offset: 0x000BD118
		protected override void SetItemsCore(IList value)
		{
			this.BeginUpdate();
			this.Items.ClearInternal();
			this.Items.AddRangeInternal(value);
			this.SelectedItems.Dirty();
			if (base.DataManager != null)
			{
				if (base.DataSource is ICurrencyManagerProvider)
				{
					this.selectedValueChangedFired = false;
				}
				if (base.IsHandleCreated)
				{
					base.SendMessage(390, base.DataManager.Position, 0);
				}
				if (!this.selectedValueChangedFired)
				{
					this.OnSelectedValueChanged(EventArgs.Empty);
					this.selectedValueChangedFired = false;
				}
			}
			this.EndUpdate();
		}

		// Token: 0x0600290C RID: 10508 RVA: 0x000BEFA9 File Offset: 0x000BD1A9
		protected override void SetItemCore(int index, object value)
		{
			this.Items.SetItemInternal(index, value);
		}

		// Token: 0x0600290D RID: 10509 RVA: 0x000BEFB8 File Offset: 0x000BD1B8
		public void SetSelected(int index, bool value)
		{
			int num = (this.itemsCollection == null) ? 0 : this.itemsCollection.Count;
			if (index < 0 || index >= num)
			{
				throw new ArgumentOutOfRangeException("index", SR.GetString("InvalidArgument", new object[]
				{
					"index",
					index.ToString(CultureInfo.CurrentCulture)
				}));
			}
			if (this.selectionMode == SelectionMode.None)
			{
				throw new InvalidOperationException(SR.GetString("ListBoxInvalidSelectionMode"));
			}
			this.SelectedItems.SetSelected(index, value);
			if (base.IsHandleCreated)
			{
				this.NativeSetSelected(index, value);
			}
			this.SelectedItems.Dirty();
			this.OnSelectedIndexChanged(EventArgs.Empty);
		}

		// Token: 0x0600290E RID: 10510 RVA: 0x000BF064 File Offset: 0x000BD264
		protected virtual void Sort()
		{
			this.CheckNoDataSource();
			ListBox.SelectedObjectCollection selectedObjectCollection = this.SelectedItems;
			selectedObjectCollection.EnsureUpToDate();
			if (this.sorted && this.itemsCollection != null)
			{
				this.itemsCollection.InnerArray.Sort();
				if (base.IsHandleCreated)
				{
					this.NativeClear();
					int count = this.itemsCollection.Count;
					for (int i = 0; i < count; i++)
					{
						this.NativeAdd(this.itemsCollection[i]);
						if (selectedObjectCollection.GetSelected(i))
						{
							this.NativeSetSelected(i, true);
						}
					}
				}
			}
		}

		// Token: 0x0600290F RID: 10511 RVA: 0x000BF0F0 File Offset: 0x000BD2F0
		public override string ToString()
		{
			string text = base.ToString();
			if (this.itemsCollection != null)
			{
				text = text + ", Items.Count: " + this.Items.Count.ToString(CultureInfo.CurrentCulture);
				if (this.Items.Count > 0)
				{
					string itemText = base.GetItemText(this.Items[0]);
					string str = (itemText.Length > 40) ? itemText.Substring(0, 40) : itemText;
					text = text + ", Items[0]: " + str;
				}
			}
			return text;
		}

		// Token: 0x06002910 RID: 10512 RVA: 0x000BF178 File Offset: 0x000BD378
		private void UpdateFontCache()
		{
			this.fontIsChanged = true;
			this.integralHeightAdjust = true;
			try
			{
				base.Height = this.requestedHeight;
			}
			finally
			{
				this.integralHeightAdjust = false;
			}
			this.maxWidth = -1;
			this.UpdateHorizontalExtent();
			CommonProperties.xClearPreferredSizeCache(this);
		}

		// Token: 0x06002911 RID: 10513 RVA: 0x000BF1CC File Offset: 0x000BD3CC
		private void UpdateHorizontalExtent()
		{
			if (!this.multiColumn && this.horizontalScrollbar && base.IsHandleCreated)
			{
				int maxItemWidth = this.horizontalExtent;
				if (maxItemWidth == 0)
				{
					maxItemWidth = this.MaxItemWidth;
				}
				base.SendMessage(404, maxItemWidth, 0);
			}
		}

		// Token: 0x06002912 RID: 10514 RVA: 0x000BF210 File Offset: 0x000BD410
		private void UpdateMaxItemWidth(object item, bool removing)
		{
			if (!this.horizontalScrollbar || this.horizontalExtent > 0)
			{
				this.maxWidth = -1;
				return;
			}
			if (this.maxWidth > -1)
			{
				int num;
				using (Graphics graphics = base.CreateGraphicsInternal())
				{
					num = (int)Math.Ceiling((double)graphics.MeasureString(base.GetItemText(item), this.Font).Width);
				}
				if (removing)
				{
					if (num >= this.maxWidth)
					{
						this.maxWidth = -1;
						return;
					}
				}
				else if (num > this.maxWidth)
				{
					this.maxWidth = num;
				}
			}
		}

		// Token: 0x06002913 RID: 10515 RVA: 0x000BF2AC File Offset: 0x000BD4AC
		private void UpdateCustomTabOffsets()
		{
			if (base.IsHandleCreated && this.UseCustomTabOffsets && this.CustomTabOffsets != null)
			{
				int count = this.CustomTabOffsets.Count;
				int[] array = new int[count];
				this.CustomTabOffsets.CopyTo(array, 0);
				UnsafeNativeMethods.SendMessage(new HandleRef(this, base.Handle), 402, count, array);
				base.Invalidate();
			}
		}

		// Token: 0x06002914 RID: 10516 RVA: 0x000BF310 File Offset: 0x000BD510
		private void WmPrint(ref Message m)
		{
			base.WndProc(ref m);
			if ((2 & (int)m.LParam) != 0 && Application.RenderWithVisualStyles && this.BorderStyle == BorderStyle.Fixed3D)
			{
				IntSecurity.UnmanagedCode.Assert();
				try
				{
					using (Graphics graphics = Graphics.FromHdc(m.WParam))
					{
						Rectangle rect = new Rectangle(0, 0, base.Size.Width - 1, base.Size.Height - 1);
						using (Pen pen = new Pen(VisualStyleInformation.TextControlBorder))
						{
							graphics.DrawRectangle(pen, rect);
						}
						rect.Inflate(-1, -1);
						graphics.DrawRectangle(SystemPens.Window, rect);
					}
				}
				finally
				{
					CodeAccessPermission.RevertAssert();
				}
			}
		}

		// Token: 0x06002915 RID: 10517 RVA: 0x000BF3FC File Offset: 0x000BD5FC
		[SecurityPermission(SecurityAction.InheritanceDemand, Flags = SecurityPermissionFlag.UnmanagedCode)]
		[SecurityPermission(SecurityAction.LinkDemand, Flags = SecurityPermissionFlag.UnmanagedCode)]
		protected virtual void WmReflectCommand(ref Message m)
		{
			int num = NativeMethods.Util.HIWORD(m.WParam);
			if (num != 1)
			{
				return;
			}
			if (this.selectedItems != null)
			{
				this.selectedItems.Dirty();
			}
			this.OnSelectedIndexChanged(EventArgs.Empty);
		}

		// Token: 0x06002916 RID: 10518 RVA: 0x000BF43C File Offset: 0x000BD63C
		private void WmReflectDrawItem(ref Message m)
		{
			NativeMethods.DRAWITEMSTRUCT drawitemstruct = (NativeMethods.DRAWITEMSTRUCT)m.GetLParam(typeof(NativeMethods.DRAWITEMSTRUCT));
			IntPtr hDC = drawitemstruct.hDC;
			IntPtr intPtr = Control.SetUpPalette(hDC, false, false);
			try
			{
				Graphics graphics = Graphics.FromHdcInternal(hDC);
				try
				{
					Rectangle rect = Rectangle.FromLTRB(drawitemstruct.rcItem.left, drawitemstruct.rcItem.top, drawitemstruct.rcItem.right, drawitemstruct.rcItem.bottom);
					if (this.HorizontalScrollbar)
					{
						if (this.MultiColumn)
						{
							rect.Width = Math.Max(this.ColumnWidth, rect.Width);
						}
						else
						{
							rect.Width = Math.Max(this.MaxItemWidth, rect.Width);
						}
					}
					this.OnDrawItem(new DrawItemEventArgs(graphics, this.Font, rect, drawitemstruct.itemID, (DrawItemState)drawitemstruct.itemState, this.ForeColor, this.BackColor));
				}
				finally
				{
					graphics.Dispose();
				}
			}
			finally
			{
				if (intPtr != IntPtr.Zero)
				{
					SafeNativeMethods.SelectPalette(new HandleRef(null, hDC), new HandleRef(null, intPtr), 0);
				}
			}
			m.Result = (IntPtr)1;
		}

		// Token: 0x06002917 RID: 10519 RVA: 0x000BF570 File Offset: 0x000BD770
		private void WmReflectMeasureItem(ref Message m)
		{
			NativeMethods.MEASUREITEMSTRUCT measureitemstruct = (NativeMethods.MEASUREITEMSTRUCT)m.GetLParam(typeof(NativeMethods.MEASUREITEMSTRUCT));
			if (this.drawMode == DrawMode.OwnerDrawVariable && measureitemstruct.itemID >= 0)
			{
				Graphics graphics = base.CreateGraphicsInternal();
				MeasureItemEventArgs measureItemEventArgs = new MeasureItemEventArgs(graphics, measureitemstruct.itemID, this.ItemHeight);
				try
				{
					this.OnMeasureItem(measureItemEventArgs);
					measureitemstruct.itemHeight = measureItemEventArgs.ItemHeight;
					goto IL_6A;
				}
				finally
				{
					graphics.Dispose();
				}
			}
			measureitemstruct.itemHeight = this.ItemHeight;
			IL_6A:
			Marshal.StructureToPtr(measureitemstruct, m.LParam, false);
			m.Result = (IntPtr)1;
		}

		// Token: 0x06002918 RID: 10520 RVA: 0x000BF610 File Offset: 0x000BD810
		[SecurityPermission(SecurityAction.LinkDemand, Flags = SecurityPermissionFlag.UnmanagedCode)]
		protected override void WndProc(ref Message m)
		{
			int msg = m.Msg;
			if (msg <= 791)
			{
				if (msg != 71)
				{
					switch (msg)
					{
					case 513:
						if (this.selectedItems != null)
						{
							this.selectedItems.Dirty();
						}
						base.WndProc(ref m);
						return;
					case 514:
					{
						int x = NativeMethods.Util.SignedLOWORD(m.LParam);
						int y = NativeMethods.Util.SignedHIWORD(m.LParam);
						Point p = new Point(x, y);
						p = base.PointToScreen(p);
						bool capture = base.Capture;
						if (capture && UnsafeNativeMethods.WindowFromPoint(p.X, p.Y) == base.Handle)
						{
							if (!this.doubleClickFired && !base.ValidationCancelled)
							{
								this.OnClick(new MouseEventArgs(MouseButtons.Left, 1, NativeMethods.Util.SignedLOWORD(m.LParam), NativeMethods.Util.SignedHIWORD(m.LParam), 0));
								this.OnMouseClick(new MouseEventArgs(MouseButtons.Left, 1, NativeMethods.Util.SignedLOWORD(m.LParam), NativeMethods.Util.SignedHIWORD(m.LParam), 0));
							}
							else
							{
								this.doubleClickFired = false;
								if (!base.ValidationCancelled)
								{
									this.OnDoubleClick(new MouseEventArgs(MouseButtons.Left, 2, NativeMethods.Util.SignedLOWORD(m.LParam), NativeMethods.Util.SignedHIWORD(m.LParam), 0));
									this.OnMouseDoubleClick(new MouseEventArgs(MouseButtons.Left, 2, NativeMethods.Util.SignedLOWORD(m.LParam), NativeMethods.Util.SignedHIWORD(m.LParam), 0));
								}
							}
						}
						if (base.GetState(2048))
						{
							base.DefWndProc(ref m);
						}
						else
						{
							base.WndProc(ref m);
						}
						this.doubleClickFired = false;
						return;
					}
					case 515:
						this.doubleClickFired = true;
						base.WndProc(ref m);
						return;
					case 516:
						break;
					case 517:
					{
						int x2 = NativeMethods.Util.SignedLOWORD(m.LParam);
						int y2 = NativeMethods.Util.SignedHIWORD(m.LParam);
						Point p2 = new Point(x2, y2);
						p2 = base.PointToScreen(p2);
						bool capture2 = base.Capture;
						if (capture2 && UnsafeNativeMethods.WindowFromPoint(p2.X, p2.Y) == base.Handle && this.selectedItems != null)
						{
							this.selectedItems.Dirty();
						}
						base.WndProc(ref m);
						return;
					}
					default:
						if (msg == 791)
						{
							this.WmPrint(ref m);
							return;
						}
						break;
					}
				}
				else
				{
					base.WndProc(ref m);
					if (this.integralHeight && this.fontIsChanged)
					{
						base.Height = Math.Max(base.Height, this.ItemHeight);
						this.fontIsChanged = false;
						return;
					}
					return;
				}
			}
			else
			{
				if (msg == 8235)
				{
					this.WmReflectDrawItem(ref m);
					return;
				}
				if (msg == 8236)
				{
					this.WmReflectMeasureItem(ref m);
					return;
				}
				if (msg == 8465)
				{
					this.WmReflectCommand(ref m);
					return;
				}
			}
			base.WndProc(ref m);
		}

		// Token: 0x06002919 RID: 10521 RVA: 0x000BF8BA File Offset: 0x000BDABA
		protected override AccessibleObject CreateAccessibilityInstance()
		{
			if (AccessibilityImprovements.Level3)
			{
				return new ListBox.ListBoxAccessibleObject(this);
			}
			return base.CreateAccessibilityInstance();
		}

		// Token: 0x040011A2 RID: 4514
		public const int NoMatches = -1;

		// Token: 0x040011A3 RID: 4515
		public const int DefaultItemHeight = 13;

		// Token: 0x040011A4 RID: 4516
		private const int maxWin9xHeight = 32767;

		// Token: 0x040011A5 RID: 4517
		private static readonly object EVENT_SELECTEDINDEXCHANGED = new object();

		// Token: 0x040011A6 RID: 4518
		private static readonly object EVENT_DRAWITEM = new object();

		// Token: 0x040011A7 RID: 4519
		private static readonly object EVENT_MEASUREITEM = new object();

		// Token: 0x040011A8 RID: 4520
		private static bool checkedOS = false;

		// Token: 0x040011A9 RID: 4521
		private static bool runningOnWin2K = true;

		// Token: 0x040011AA RID: 4522
		private ListBox.SelectedObjectCollection selectedItems;

		// Token: 0x040011AB RID: 4523
		private ListBox.SelectedIndexCollection selectedIndices;

		// Token: 0x040011AC RID: 4524
		private ListBox.ObjectCollection itemsCollection;

		// Token: 0x040011AD RID: 4525
		private int itemHeight = 13;

		// Token: 0x040011AE RID: 4526
		private int columnWidth;

		// Token: 0x040011AF RID: 4527
		private int requestedHeight;

		// Token: 0x040011B0 RID: 4528
		private int topIndex;

		// Token: 0x040011B1 RID: 4529
		private int horizontalExtent;

		// Token: 0x040011B2 RID: 4530
		private int maxWidth = -1;

		// Token: 0x040011B3 RID: 4531
		private int updateCount;

		// Token: 0x040011B4 RID: 4532
		private bool sorted;

		// Token: 0x040011B5 RID: 4533
		private bool scrollAlwaysVisible;

		// Token: 0x040011B6 RID: 4534
		private bool integralHeight = true;

		// Token: 0x040011B7 RID: 4535
		private bool integralHeightAdjust;

		// Token: 0x040011B8 RID: 4536
		private bool multiColumn;

		// Token: 0x040011B9 RID: 4537
		private bool horizontalScrollbar;

		// Token: 0x040011BA RID: 4538
		private bool useTabStops = true;

		// Token: 0x040011BB RID: 4539
		private bool useCustomTabOffsets;

		// Token: 0x040011BC RID: 4540
		private bool fontIsChanged;

		// Token: 0x040011BD RID: 4541
		private bool doubleClickFired;

		// Token: 0x040011BE RID: 4542
		private bool selectedValueChangedFired;

		// Token: 0x040011BF RID: 4543
		private DrawMode drawMode;

		// Token: 0x040011C0 RID: 4544
		private BorderStyle borderStyle = BorderStyle.Fixed3D;

		// Token: 0x040011C1 RID: 4545
		private SelectionMode selectionMode = SelectionMode.One;

		// Token: 0x040011C2 RID: 4546
		private SelectionMode cachedSelectionMode = SelectionMode.One;

		// Token: 0x040011C3 RID: 4547
		private bool selectionModeChanging;

		// Token: 0x040011C4 RID: 4548
		private ListBox.IntegerCollection customTabOffsets;

		// Token: 0x040011C5 RID: 4549
		private const int defaultListItemStartPos = 1;

		// Token: 0x040011C6 RID: 4550
		private const int defaultListItemBorderHeight = 1;

		// Token: 0x040011C7 RID: 4551
		private const int defaultListItemPaddingBuffer = 3;

		// Token: 0x040011C8 RID: 4552
		internal int scaledListItemStartPosition = 1;

		// Token: 0x040011C9 RID: 4553
		internal int scaledListItemBordersHeight = 2;

		// Token: 0x040011CA RID: 4554
		internal int scaledListItemPaddingBuffer = 3;

		// Token: 0x02000603 RID: 1539
		internal class ItemArray : IComparer
		{
			// Token: 0x06005C4B RID: 23627 RVA: 0x00181355 File Offset: 0x0017F555
			public ItemArray(ListControl listControl)
			{
				this.listControl = listControl;
			}

			// Token: 0x17001622 RID: 5666
			// (get) Token: 0x06005C4C RID: 23628 RVA: 0x00181364 File Offset: 0x0017F564
			public int Version
			{
				get
				{
					return this.version;
				}
			}

			// Token: 0x06005C4D RID: 23629 RVA: 0x0018136C File Offset: 0x0017F56C
			public object Add(object item)
			{
				this.EnsureSpace(1);
				this.version++;
				this.entries[this.count] = new ListBox.ItemArray.Entry(item);
				ListBox.ItemArray.Entry[] array = this.entries;
				int num = this.count;
				this.count = num + 1;
				return array[num];
			}

			// Token: 0x06005C4E RID: 23630 RVA: 0x001813BC File Offset: 0x0017F5BC
			public void AddRange(ICollection items)
			{
				if (items == null)
				{
					throw new ArgumentNullException("items");
				}
				this.EnsureSpace(items.Count);
				foreach (object item in items)
				{
					ListBox.ItemArray.Entry[] array = this.entries;
					int num = this.count;
					this.count = num + 1;
					array[num] = new ListBox.ItemArray.Entry(item);
				}
				this.version++;
			}

			// Token: 0x06005C4F RID: 23631 RVA: 0x0018144C File Offset: 0x0017F64C
			public void Clear()
			{
				if (this.count > 0)
				{
					Array.Clear(this.entries, 0, this.count);
				}
				this.count = 0;
				this.version++;
			}

			// Token: 0x06005C50 RID: 23632 RVA: 0x00181480 File Offset: 0x0017F680
			public static int CreateMask()
			{
				int result = ListBox.ItemArray.lastMask;
				ListBox.ItemArray.lastMask <<= 1;
				return result;
			}

			// Token: 0x06005C51 RID: 23633 RVA: 0x001814A0 File Offset: 0x0017F6A0
			private void EnsureSpace(int elements)
			{
				if (this.entries == null)
				{
					this.entries = new ListBox.ItemArray.Entry[Math.Max(elements, 4)];
					return;
				}
				if (this.count + elements >= this.entries.Length)
				{
					int num = Math.Max(this.entries.Length * 2, this.entries.Length + elements);
					ListBox.ItemArray.Entry[] array = new ListBox.ItemArray.Entry[num];
					this.entries.CopyTo(array, 0);
					this.entries = array;
				}
			}

			// Token: 0x06005C52 RID: 23634 RVA: 0x00181510 File Offset: 0x0017F710
			public int GetActualIndex(int virtualIndex, int stateMask)
			{
				if (stateMask == 0)
				{
					return virtualIndex;
				}
				int num = -1;
				for (int i = 0; i < this.count; i++)
				{
					if ((this.entries[i].state & stateMask) != 0)
					{
						num++;
						if (num == virtualIndex)
						{
							return i;
						}
					}
				}
				return -1;
			}

			// Token: 0x06005C53 RID: 23635 RVA: 0x00181554 File Offset: 0x0017F754
			public int GetCount(int stateMask)
			{
				if (stateMask == 0)
				{
					return this.count;
				}
				int num = 0;
				for (int i = 0; i < this.count; i++)
				{
					if ((this.entries[i].state & stateMask) != 0)
					{
						num++;
					}
				}
				return num;
			}

			// Token: 0x06005C54 RID: 23636 RVA: 0x00181594 File Offset: 0x0017F794
			public IEnumerator GetEnumerator(int stateMask)
			{
				return this.GetEnumerator(stateMask, false);
			}

			// Token: 0x06005C55 RID: 23637 RVA: 0x0018159E File Offset: 0x0017F79E
			public IEnumerator GetEnumerator(int stateMask, bool anyBit)
			{
				return new ListBox.ItemArray.EntryEnumerator(this, stateMask, anyBit);
			}

			// Token: 0x06005C56 RID: 23638 RVA: 0x001815A8 File Offset: 0x0017F7A8
			public object GetItem(int virtualIndex, int stateMask)
			{
				int actualIndex = this.GetActualIndex(virtualIndex, stateMask);
				if (actualIndex == -1)
				{
					throw new IndexOutOfRangeException();
				}
				return this.entries[actualIndex].item;
			}

			// Token: 0x06005C57 RID: 23639 RVA: 0x001815D8 File Offset: 0x0017F7D8
			internal object GetEntryObject(int virtualIndex, int stateMask)
			{
				int actualIndex = this.GetActualIndex(virtualIndex, stateMask);
				if (actualIndex == -1)
				{
					throw new IndexOutOfRangeException();
				}
				return this.entries[actualIndex];
			}

			// Token: 0x06005C58 RID: 23640 RVA: 0x00181600 File Offset: 0x0017F800
			public bool GetState(int index, int stateMask)
			{
				return (this.entries[index].state & stateMask) == stateMask;
			}

			// Token: 0x06005C59 RID: 23641 RVA: 0x00181614 File Offset: 0x0017F814
			public int IndexOf(object item, int stateMask)
			{
				int num = -1;
				for (int i = 0; i < this.count; i++)
				{
					if (stateMask == 0 || (this.entries[i].state & stateMask) != 0)
					{
						num++;
						if (this.entries[i].item.Equals(item))
						{
							return num;
						}
					}
				}
				return -1;
			}

			// Token: 0x06005C5A RID: 23642 RVA: 0x00181664 File Offset: 0x0017F864
			public int IndexOfIdentifier(object identifier, int stateMask)
			{
				int num = -1;
				for (int i = 0; i < this.count; i++)
				{
					if (stateMask == 0 || (this.entries[i].state & stateMask) != 0)
					{
						num++;
						if (this.entries[i] == identifier)
						{
							return num;
						}
					}
				}
				return -1;
			}

			// Token: 0x06005C5B RID: 23643 RVA: 0x001816AC File Offset: 0x0017F8AC
			public void Insert(int index, object item)
			{
				this.EnsureSpace(1);
				if (index < this.count)
				{
					Array.Copy(this.entries, index, this.entries, index + 1, this.count - index);
				}
				this.entries[index] = new ListBox.ItemArray.Entry(item);
				this.count++;
				this.version++;
			}

			// Token: 0x06005C5C RID: 23644 RVA: 0x00181710 File Offset: 0x0017F910
			public void Remove(object item)
			{
				int num = this.IndexOf(item, 0);
				if (num != -1)
				{
					this.RemoveAt(num);
				}
			}

			// Token: 0x06005C5D RID: 23645 RVA: 0x00181734 File Offset: 0x0017F934
			public void RemoveAt(int index)
			{
				this.count--;
				for (int i = index; i < this.count; i++)
				{
					this.entries[i] = this.entries[i + 1];
				}
				this.entries[this.count] = null;
				this.version++;
			}

			// Token: 0x06005C5E RID: 23646 RVA: 0x0018178E File Offset: 0x0017F98E
			public void SetItem(int index, object item)
			{
				this.entries[index].item = item;
			}

			// Token: 0x06005C5F RID: 23647 RVA: 0x0018179E File Offset: 0x0017F99E
			public void SetState(int index, int stateMask, bool value)
			{
				if (value)
				{
					this.entries[index].state |= stateMask;
				}
				else
				{
					this.entries[index].state &= ~stateMask;
				}
				this.version++;
			}

			// Token: 0x06005C60 RID: 23648 RVA: 0x001817DE File Offset: 0x0017F9DE
			public int BinarySearch(object element)
			{
				return Array.BinarySearch(this.entries, 0, this.count, element, this);
			}

			// Token: 0x06005C61 RID: 23649 RVA: 0x001817F4 File Offset: 0x0017F9F4
			public void Sort()
			{
				Array.Sort(this.entries, 0, this.count, this);
			}

			// Token: 0x06005C62 RID: 23650 RVA: 0x00181809 File Offset: 0x0017FA09
			public void Sort(Array externalArray)
			{
				Array.Sort(externalArray, this);
			}

			// Token: 0x06005C63 RID: 23651 RVA: 0x00181814 File Offset: 0x0017FA14
			int IComparer.Compare(object item1, object item2)
			{
				if (item1 == null)
				{
					if (item2 == null)
					{
						return 0;
					}
					return -1;
				}
				else
				{
					if (item2 == null)
					{
						return 1;
					}
					if (item1 is ListBox.ItemArray.Entry)
					{
						item1 = ((ListBox.ItemArray.Entry)item1).item;
					}
					if (item2 is ListBox.ItemArray.Entry)
					{
						item2 = ((ListBox.ItemArray.Entry)item2).item;
					}
					string itemText = this.listControl.GetItemText(item1);
					string itemText2 = this.listControl.GetItemText(item2);
					CompareInfo compareInfo = Application.CurrentCulture.CompareInfo;
					return compareInfo.Compare(itemText, itemText2, CompareOptions.StringSort);
				}
			}

			// Token: 0x040039F0 RID: 14832
			private static int lastMask = 1;

			// Token: 0x040039F1 RID: 14833
			private ListControl listControl;

			// Token: 0x040039F2 RID: 14834
			private ListBox.ItemArray.Entry[] entries;

			// Token: 0x040039F3 RID: 14835
			private int count;

			// Token: 0x040039F4 RID: 14836
			private int version;

			// Token: 0x02000894 RID: 2196
			private class Entry
			{
				// Token: 0x060070C7 RID: 28871 RVA: 0x0019C8CC File Offset: 0x0019AACC
				public Entry(object item)
				{
					this.item = item;
					this.state = 0;
				}

				// Token: 0x040043F2 RID: 17394
				public object item;

				// Token: 0x040043F3 RID: 17395
				public int state;
			}

			// Token: 0x02000895 RID: 2197
			private class EntryEnumerator : IEnumerator
			{
				// Token: 0x060070C8 RID: 28872 RVA: 0x0019C8E2 File Offset: 0x0019AAE2
				public EntryEnumerator(ListBox.ItemArray items, int state, bool anyBit)
				{
					this.items = items;
					this.state = state;
					this.anyBit = anyBit;
					this.version = items.version;
					this.current = -1;
				}

				// Token: 0x060070C9 RID: 28873 RVA: 0x0019C914 File Offset: 0x0019AB14
				bool IEnumerator.MoveNext()
				{
					if (this.version != this.items.version)
					{
						throw new InvalidOperationException(SR.GetString("ListEnumVersionMismatch"));
					}
					while (this.current < this.items.count - 1)
					{
						this.current++;
						if (this.anyBit)
						{
							if ((this.items.entries[this.current].state & this.state) != 0)
							{
								return true;
							}
						}
						else if ((this.items.entries[this.current].state & this.state) == this.state)
						{
							return true;
						}
					}
					this.current = this.items.count;
					return false;
				}

				// Token: 0x060070CA RID: 28874 RVA: 0x0019C9CB File Offset: 0x0019ABCB
				void IEnumerator.Reset()
				{
					if (this.version != this.items.version)
					{
						throw new InvalidOperationException(SR.GetString("ListEnumVersionMismatch"));
					}
					this.current = -1;
				}

				// Token: 0x17001882 RID: 6274
				// (get) Token: 0x060070CB RID: 28875 RVA: 0x0019C9F8 File Offset: 0x0019ABF8
				object IEnumerator.Current
				{
					get
					{
						if (this.current == -1 || this.current == this.items.count)
						{
							throw new InvalidOperationException(SR.GetString("ListEnumCurrentOutOfRange"));
						}
						return this.items.entries[this.current].item;
					}
				}

				// Token: 0x040043F4 RID: 17396
				private ListBox.ItemArray items;

				// Token: 0x040043F5 RID: 17397
				private bool anyBit;

				// Token: 0x040043F6 RID: 17398
				private int state;

				// Token: 0x040043F7 RID: 17399
				private int current;

				// Token: 0x040043F8 RID: 17400
				private int version;
			}
		}

		// Token: 0x02000604 RID: 1540
		[ListBindable(false)]
		public class ObjectCollection : IList, ICollection, IEnumerable
		{
			// Token: 0x06005C65 RID: 23653 RVA: 0x00181894 File Offset: 0x0017FA94
			public ObjectCollection(ListBox owner)
			{
				this.owner = owner;
			}

			// Token: 0x06005C66 RID: 23654 RVA: 0x001818A3 File Offset: 0x0017FAA3
			public ObjectCollection(ListBox owner, ListBox.ObjectCollection value)
			{
				this.owner = owner;
				this.AddRange(value);
			}

			// Token: 0x06005C67 RID: 23655 RVA: 0x001818B9 File Offset: 0x0017FAB9
			public ObjectCollection(ListBox owner, object[] value)
			{
				this.owner = owner;
				this.AddRange(value);
			}

			// Token: 0x17001623 RID: 5667
			// (get) Token: 0x06005C68 RID: 23656 RVA: 0x001818CF File Offset: 0x0017FACF
			public int Count
			{
				get
				{
					return this.InnerArray.GetCount(0);
				}
			}

			// Token: 0x17001624 RID: 5668
			// (get) Token: 0x06005C69 RID: 23657 RVA: 0x001818DD File Offset: 0x0017FADD
			internal ListBox.ItemArray InnerArray
			{
				get
				{
					if (this.items == null)
					{
						this.items = new ListBox.ItemArray(this.owner);
					}
					return this.items;
				}
			}

			// Token: 0x17001625 RID: 5669
			// (get) Token: 0x06005C6A RID: 23658 RVA: 0x000069ED File Offset: 0x00004BED
			object ICollection.SyncRoot
			{
				get
				{
					return this;
				}
			}

			// Token: 0x17001626 RID: 5670
			// (get) Token: 0x06005C6B RID: 23659 RVA: 0x0000E0D4 File Offset: 0x0000C2D4
			bool ICollection.IsSynchronized
			{
				get
				{
					return false;
				}
			}

			// Token: 0x17001627 RID: 5671
			// (get) Token: 0x06005C6C RID: 23660 RVA: 0x0000E0D4 File Offset: 0x0000C2D4
			bool IList.IsFixedSize
			{
				get
				{
					return false;
				}
			}

			// Token: 0x17001628 RID: 5672
			// (get) Token: 0x06005C6D RID: 23661 RVA: 0x0000E0D4 File Offset: 0x0000C2D4
			public bool IsReadOnly
			{
				get
				{
					return false;
				}
			}

			// Token: 0x06005C6E RID: 23662 RVA: 0x00181900 File Offset: 0x0017FB00
			public int Add(object item)
			{
				this.owner.CheckNoDataSource();
				int result = this.AddInternal(item);
				this.owner.UpdateHorizontalExtent();
				return result;
			}

			// Token: 0x06005C6F RID: 23663 RVA: 0x0018192C File Offset: 0x0017FB2C
			private int AddInternal(object item)
			{
				if (item == null)
				{
					throw new ArgumentNullException("item");
				}
				int num = -1;
				if (!this.owner.sorted)
				{
					this.InnerArray.Add(item);
				}
				else
				{
					if (this.Count > 0)
					{
						num = this.InnerArray.BinarySearch(item);
						if (num < 0)
						{
							num = ~num;
						}
					}
					else
					{
						num = 0;
					}
					this.InnerArray.Insert(num, item);
				}
				bool flag = false;
				try
				{
					if (this.owner.sorted)
					{
						if (this.owner.IsHandleCreated)
						{
							this.owner.NativeInsert(num, item);
							this.owner.UpdateMaxItemWidth(item, false);
							if (this.owner.selectedItems != null)
							{
								this.owner.selectedItems.Dirty();
							}
						}
					}
					else
					{
						num = this.Count - 1;
						if (this.owner.IsHandleCreated)
						{
							this.owner.NativeAdd(item);
							this.owner.UpdateMaxItemWidth(item, false);
						}
					}
					flag = true;
				}
				finally
				{
					if (!flag)
					{
						this.InnerArray.Remove(item);
					}
				}
				return num;
			}

			// Token: 0x06005C70 RID: 23664 RVA: 0x00181A40 File Offset: 0x0017FC40
			int IList.Add(object item)
			{
				return this.Add(item);
			}

			// Token: 0x06005C71 RID: 23665 RVA: 0x00181A49 File Offset: 0x0017FC49
			public void AddRange(ListBox.ObjectCollection value)
			{
				this.owner.CheckNoDataSource();
				this.AddRangeInternal(value);
			}

			// Token: 0x06005C72 RID: 23666 RVA: 0x00181A49 File Offset: 0x0017FC49
			public void AddRange(object[] items)
			{
				this.owner.CheckNoDataSource();
				this.AddRangeInternal(items);
			}

			// Token: 0x06005C73 RID: 23667 RVA: 0x00181A60 File Offset: 0x0017FC60
			internal void AddRangeInternal(ICollection items)
			{
				if (items == null)
				{
					throw new ArgumentNullException("items");
				}
				this.owner.BeginUpdate();
				try
				{
					foreach (object item in items)
					{
						this.AddInternal(item);
					}
				}
				finally
				{
					this.owner.UpdateHorizontalExtent();
					this.owner.EndUpdate();
				}
			}

			// Token: 0x17001629 RID: 5673
			[Browsable(false)]
			[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
			public virtual object this[int index]
			{
				get
				{
					if (index < 0 || index >= this.InnerArray.GetCount(0))
					{
						throw new ArgumentOutOfRangeException("index", SR.GetString("InvalidArgument", new object[]
						{
							"index",
							index.ToString(CultureInfo.CurrentCulture)
						}));
					}
					return this.InnerArray.GetItem(index, 0);
				}
				set
				{
					this.owner.CheckNoDataSource();
					this.SetItemInternal(index, value);
				}
			}

			// Token: 0x06005C76 RID: 23670 RVA: 0x00181B60 File Offset: 0x0017FD60
			public virtual void Clear()
			{
				this.owner.CheckNoDataSource();
				this.ClearInternal();
			}

			// Token: 0x06005C77 RID: 23671 RVA: 0x00181B74 File Offset: 0x0017FD74
			internal void ClearInternal()
			{
				int count = this.owner.Items.Count;
				for (int i = 0; i < count; i++)
				{
					this.owner.UpdateMaxItemWidth(this.InnerArray.GetItem(i, 0), true);
				}
				if (this.owner.IsHandleCreated)
				{
					this.owner.NativeClear();
				}
				this.InnerArray.Clear();
				this.owner.maxWidth = -1;
				this.owner.UpdateHorizontalExtent();
			}

			// Token: 0x06005C78 RID: 23672 RVA: 0x00181BF1 File Offset: 0x0017FDF1
			public bool Contains(object value)
			{
				return this.IndexOf(value) != -1;
			}

			// Token: 0x06005C79 RID: 23673 RVA: 0x00181C00 File Offset: 0x0017FE00
			public void CopyTo(object[] destination, int arrayIndex)
			{
				int count = this.InnerArray.GetCount(0);
				for (int i = 0; i < count; i++)
				{
					destination[i + arrayIndex] = this.InnerArray.GetItem(i, 0);
				}
			}

			// Token: 0x06005C7A RID: 23674 RVA: 0x00181C38 File Offset: 0x0017FE38
			void ICollection.CopyTo(Array destination, int index)
			{
				int count = this.InnerArray.GetCount(0);
				for (int i = 0; i < count; i++)
				{
					destination.SetValue(this.InnerArray.GetItem(i, 0), i + index);
				}
			}

			// Token: 0x06005C7B RID: 23675 RVA: 0x00181C74 File Offset: 0x0017FE74
			public IEnumerator GetEnumerator()
			{
				return this.InnerArray.GetEnumerator(0);
			}

			// Token: 0x06005C7C RID: 23676 RVA: 0x00181C82 File Offset: 0x0017FE82
			public int IndexOf(object value)
			{
				if (value == null)
				{
					throw new ArgumentNullException("value");
				}
				return this.InnerArray.IndexOf(value, 0);
			}

			// Token: 0x06005C7D RID: 23677 RVA: 0x00181C9F File Offset: 0x0017FE9F
			internal int IndexOfIdentifier(object value)
			{
				if (value == null)
				{
					throw new ArgumentNullException("value");
				}
				return this.InnerArray.IndexOfIdentifier(value, 0);
			}

			// Token: 0x06005C7E RID: 23678 RVA: 0x00181CBC File Offset: 0x0017FEBC
			public void Insert(int index, object item)
			{
				this.owner.CheckNoDataSource();
				if (index < 0 || index > this.InnerArray.GetCount(0))
				{
					throw new ArgumentOutOfRangeException("index", SR.GetString("InvalidArgument", new object[]
					{
						"index",
						index.ToString(CultureInfo.CurrentCulture)
					}));
				}
				if (item == null)
				{
					throw new ArgumentNullException("item");
				}
				if (this.owner.sorted)
				{
					this.Add(item);
				}
				else
				{
					this.InnerArray.Insert(index, item);
					if (this.owner.IsHandleCreated)
					{
						bool flag = false;
						try
						{
							this.owner.NativeInsert(index, item);
							this.owner.UpdateMaxItemWidth(item, false);
							flag = true;
						}
						finally
						{
							if (!flag)
							{
								this.InnerArray.RemoveAt(index);
							}
						}
					}
				}
				this.owner.UpdateHorizontalExtent();
			}

			// Token: 0x06005C7F RID: 23679 RVA: 0x00181DA4 File Offset: 0x0017FFA4
			public void Remove(object value)
			{
				int num = this.InnerArray.IndexOf(value, 0);
				if (num != -1)
				{
					this.RemoveAt(num);
				}
			}

			// Token: 0x06005C80 RID: 23680 RVA: 0x00181DCC File Offset: 0x0017FFCC
			public void RemoveAt(int index)
			{
				this.owner.CheckNoDataSource();
				if (index < 0 || index >= this.InnerArray.GetCount(0))
				{
					throw new ArgumentOutOfRangeException("index", SR.GetString("InvalidArgument", new object[]
					{
						"index",
						index.ToString(CultureInfo.CurrentCulture)
					}));
				}
				this.owner.UpdateMaxItemWidth(this.InnerArray.GetItem(index, 0), true);
				this.InnerArray.RemoveAt(index);
				if (this.owner.IsHandleCreated)
				{
					this.owner.NativeRemoveAt(index);
				}
				this.owner.UpdateHorizontalExtent();
			}

			// Token: 0x06005C81 RID: 23681 RVA: 0x00181E74 File Offset: 0x00180074
			internal void SetItemInternal(int index, object value)
			{
				if (value == null)
				{
					throw new ArgumentNullException("value");
				}
				if (index < 0 || index >= this.InnerArray.GetCount(0))
				{
					throw new ArgumentOutOfRangeException("index", SR.GetString("InvalidArgument", new object[]
					{
						"index",
						index.ToString(CultureInfo.CurrentCulture)
					}));
				}
				this.owner.UpdateMaxItemWidth(this.InnerArray.GetItem(index, 0), true);
				this.InnerArray.SetItem(index, value);
				if (this.owner.IsHandleCreated)
				{
					bool flag = this.owner.SelectedIndex == index;
					if (string.Compare(this.owner.GetItemText(value), this.owner.NativeGetItemText(index), true, CultureInfo.CurrentCulture) != 0)
					{
						this.owner.NativeRemoveAt(index);
						this.owner.SelectedItems.SetSelected(index, false);
						this.owner.NativeInsert(index, value);
						this.owner.UpdateMaxItemWidth(value, false);
						if (flag)
						{
							this.owner.SelectedIndex = index;
						}
					}
					else if (flag)
					{
						this.owner.OnSelectedIndexChanged(EventArgs.Empty);
					}
				}
				this.owner.UpdateHorizontalExtent();
			}

			// Token: 0x040039F5 RID: 14837
			private ListBox owner;

			// Token: 0x040039F6 RID: 14838
			private ListBox.ItemArray items;
		}

		// Token: 0x02000605 RID: 1541
		public class IntegerCollection : IList, ICollection, IEnumerable
		{
			// Token: 0x06005C82 RID: 23682 RVA: 0x00181FA6 File Offset: 0x001801A6
			public IntegerCollection(ListBox owner)
			{
				this.owner = owner;
			}

			// Token: 0x1700162A RID: 5674
			// (get) Token: 0x06005C83 RID: 23683 RVA: 0x00181FB5 File Offset: 0x001801B5
			[Browsable(false)]
			public int Count
			{
				get
				{
					return this.count;
				}
			}

			// Token: 0x1700162B RID: 5675
			// (get) Token: 0x06005C84 RID: 23684 RVA: 0x000069ED File Offset: 0x00004BED
			object ICollection.SyncRoot
			{
				get
				{
					return this;
				}
			}

			// Token: 0x1700162C RID: 5676
			// (get) Token: 0x06005C85 RID: 23685 RVA: 0x0000E244 File Offset: 0x0000C444
			bool ICollection.IsSynchronized
			{
				get
				{
					return true;
				}
			}

			// Token: 0x1700162D RID: 5677
			// (get) Token: 0x06005C86 RID: 23686 RVA: 0x0000E0D4 File Offset: 0x0000C2D4
			bool IList.IsFixedSize
			{
				get
				{
					return false;
				}
			}

			// Token: 0x1700162E RID: 5678
			// (get) Token: 0x06005C87 RID: 23687 RVA: 0x0000E0D4 File Offset: 0x0000C2D4
			bool IList.IsReadOnly
			{
				get
				{
					return false;
				}
			}

			// Token: 0x06005C88 RID: 23688 RVA: 0x00181FBD File Offset: 0x001801BD
			public bool Contains(int item)
			{
				return this.IndexOf(item) != -1;
			}

			// Token: 0x06005C89 RID: 23689 RVA: 0x00181FCC File Offset: 0x001801CC
			bool IList.Contains(object item)
			{
				return item is int && this.Contains((int)item);
			}

			// Token: 0x06005C8A RID: 23690 RVA: 0x00181FE4 File Offset: 0x001801E4
			public void Clear()
			{
				this.count = 0;
				this.innerArray = null;
			}

			// Token: 0x06005C8B RID: 23691 RVA: 0x00181FF4 File Offset: 0x001801F4
			public int IndexOf(int item)
			{
				int num = -1;
				if (this.innerArray != null)
				{
					num = Array.IndexOf<int>(this.innerArray, item);
					if (num >= this.count)
					{
						num = -1;
					}
				}
				return num;
			}

			// Token: 0x06005C8C RID: 23692 RVA: 0x00182024 File Offset: 0x00180224
			int IList.IndexOf(object item)
			{
				if (item is int)
				{
					return this.IndexOf((int)item);
				}
				return -1;
			}

			// Token: 0x06005C8D RID: 23693 RVA: 0x0018203C File Offset: 0x0018023C
			private int AddInternal(int item)
			{
				this.EnsureSpace(1);
				int num = this.IndexOf(item);
				if (num == -1)
				{
					int[] array = this.innerArray;
					int num2 = this.count;
					this.count = num2 + 1;
					array[num2] = item;
					Array.Sort<int>(this.innerArray, 0, this.count);
					num = this.IndexOf(item);
				}
				return num;
			}

			// Token: 0x06005C8E RID: 23694 RVA: 0x00182090 File Offset: 0x00180290
			public int Add(int item)
			{
				int result = this.AddInternal(item);
				this.owner.UpdateCustomTabOffsets();
				return result;
			}

			// Token: 0x06005C8F RID: 23695 RVA: 0x001820B1 File Offset: 0x001802B1
			int IList.Add(object item)
			{
				if (!(item is int))
				{
					throw new ArgumentException("item");
				}
				return this.Add((int)item);
			}

			// Token: 0x06005C90 RID: 23696 RVA: 0x001820D2 File Offset: 0x001802D2
			public void AddRange(int[] items)
			{
				this.AddRangeInternal(items);
			}

			// Token: 0x06005C91 RID: 23697 RVA: 0x001820D2 File Offset: 0x001802D2
			public void AddRange(ListBox.IntegerCollection value)
			{
				this.AddRangeInternal(value);
			}

			// Token: 0x06005C92 RID: 23698 RVA: 0x001820DC File Offset: 0x001802DC
			private void AddRangeInternal(ICollection items)
			{
				if (items == null)
				{
					throw new ArgumentNullException("items");
				}
				this.owner.BeginUpdate();
				try
				{
					this.EnsureSpace(items.Count);
					foreach (object obj in items)
					{
						if (!(obj is int))
						{
							throw new ArgumentException("item");
						}
						this.AddInternal((int)obj);
					}
					this.owner.UpdateCustomTabOffsets();
				}
				finally
				{
					this.owner.EndUpdate();
				}
			}

			// Token: 0x06005C93 RID: 23699 RVA: 0x00182190 File Offset: 0x00180390
			private void EnsureSpace(int elements)
			{
				if (this.innerArray == null)
				{
					this.innerArray = new int[Math.Max(elements, 4)];
					return;
				}
				if (this.count + elements >= this.innerArray.Length)
				{
					int num = Math.Max(this.innerArray.Length * 2, this.innerArray.Length + elements);
					int[] array = new int[num];
					this.innerArray.CopyTo(array, 0);
					this.innerArray = array;
				}
			}

			// Token: 0x06005C94 RID: 23700 RVA: 0x001821FF File Offset: 0x001803FF
			void IList.Clear()
			{
				this.Clear();
			}

			// Token: 0x06005C95 RID: 23701 RVA: 0x00182207 File Offset: 0x00180407
			void IList.Insert(int index, object value)
			{
				throw new NotSupportedException(SR.GetString("ListBoxCantInsertIntoIntegerCollection"));
			}

			// Token: 0x06005C96 RID: 23702 RVA: 0x00182218 File Offset: 0x00180418
			void IList.Remove(object value)
			{
				if (!(value is int))
				{
					throw new ArgumentException("value");
				}
				this.Remove((int)value);
			}

			// Token: 0x06005C97 RID: 23703 RVA: 0x00182239 File Offset: 0x00180439
			void IList.RemoveAt(int index)
			{
				this.RemoveAt(index);
			}

			// Token: 0x06005C98 RID: 23704 RVA: 0x00182244 File Offset: 0x00180444
			public void Remove(int item)
			{
				int num = this.IndexOf(item);
				if (num != -1)
				{
					this.RemoveAt(num);
				}
			}

			// Token: 0x06005C99 RID: 23705 RVA: 0x00182264 File Offset: 0x00180464
			public void RemoveAt(int index)
			{
				if (index < 0 || index >= this.count)
				{
					throw new ArgumentOutOfRangeException("index", SR.GetString("InvalidArgument", new object[]
					{
						"index",
						index.ToString(CultureInfo.CurrentCulture)
					}));
				}
				this.count--;
				for (int i = index; i < this.count; i++)
				{
					this.innerArray[i] = this.innerArray[i + 1];
				}
			}

			// Token: 0x1700162F RID: 5679
			public int this[int index]
			{
				get
				{
					return this.innerArray[index];
				}
				set
				{
					if (index < 0 || index >= this.count)
					{
						throw new ArgumentOutOfRangeException("index", SR.GetString("InvalidArgument", new object[]
						{
							"index",
							index.ToString(CultureInfo.CurrentCulture)
						}));
					}
					this.innerArray[index] = value;
					this.owner.UpdateCustomTabOffsets();
				}
			}

			// Token: 0x17001630 RID: 5680
			object IList.this[int index]
			{
				get
				{
					return this[index];
				}
				set
				{
					if (!(value is int))
					{
						throw new ArgumentException("value");
					}
					this[index] = (int)value;
				}
			}

			// Token: 0x06005C9E RID: 23710 RVA: 0x0018237C File Offset: 0x0018057C
			public void CopyTo(Array destination, int index)
			{
				int num = this.Count;
				for (int i = 0; i < num; i++)
				{
					destination.SetValue(this[i], i + index);
				}
			}

			// Token: 0x06005C9F RID: 23711 RVA: 0x001823B1 File Offset: 0x001805B1
			IEnumerator IEnumerable.GetEnumerator()
			{
				return new ListBox.IntegerCollection.CustomTabOffsetsEnumerator(this);
			}

			// Token: 0x040039F7 RID: 14839
			private ListBox owner;

			// Token: 0x040039F8 RID: 14840
			private int[] innerArray;

			// Token: 0x040039F9 RID: 14841
			private int count;

			// Token: 0x02000896 RID: 2198
			private class CustomTabOffsetsEnumerator : IEnumerator
			{
				// Token: 0x060070CC RID: 28876 RVA: 0x0019CA48 File Offset: 0x0019AC48
				public CustomTabOffsetsEnumerator(ListBox.IntegerCollection items)
				{
					this.items = items;
					this.current = -1;
				}

				// Token: 0x060070CD RID: 28877 RVA: 0x0019CA5E File Offset: 0x0019AC5E
				bool IEnumerator.MoveNext()
				{
					if (this.current < this.items.Count - 1)
					{
						this.current++;
						return true;
					}
					this.current = this.items.Count;
					return false;
				}

				// Token: 0x060070CE RID: 28878 RVA: 0x0019CA97 File Offset: 0x0019AC97
				void IEnumerator.Reset()
				{
					this.current = -1;
				}

				// Token: 0x17001883 RID: 6275
				// (get) Token: 0x060070CF RID: 28879 RVA: 0x0019CAA0 File Offset: 0x0019ACA0
				object IEnumerator.Current
				{
					get
					{
						if (this.current == -1 || this.current == this.items.Count)
						{
							throw new InvalidOperationException(SR.GetString("ListEnumCurrentOutOfRange"));
						}
						return this.items[this.current];
					}
				}

				// Token: 0x040043F9 RID: 17401
				private ListBox.IntegerCollection items;

				// Token: 0x040043FA RID: 17402
				private int current;
			}
		}

		// Token: 0x02000606 RID: 1542
		public class SelectedIndexCollection : IList, ICollection, IEnumerable
		{
			// Token: 0x06005CA0 RID: 23712 RVA: 0x001823B9 File Offset: 0x001805B9
			public SelectedIndexCollection(ListBox owner)
			{
				this.owner = owner;
			}

			// Token: 0x17001631 RID: 5681
			// (get) Token: 0x06005CA1 RID: 23713 RVA: 0x001823C8 File Offset: 0x001805C8
			[Browsable(false)]
			public int Count
			{
				get
				{
					return this.owner.SelectedItems.Count;
				}
			}

			// Token: 0x17001632 RID: 5682
			// (get) Token: 0x06005CA2 RID: 23714 RVA: 0x000069ED File Offset: 0x00004BED
			object ICollection.SyncRoot
			{
				get
				{
					return this;
				}
			}

			// Token: 0x17001633 RID: 5683
			// (get) Token: 0x06005CA3 RID: 23715 RVA: 0x0000E244 File Offset: 0x0000C444
			bool ICollection.IsSynchronized
			{
				get
				{
					return true;
				}
			}

			// Token: 0x17001634 RID: 5684
			// (get) Token: 0x06005CA4 RID: 23716 RVA: 0x0000E244 File Offset: 0x0000C444
			bool IList.IsFixedSize
			{
				get
				{
					return true;
				}
			}

			// Token: 0x17001635 RID: 5685
			// (get) Token: 0x06005CA5 RID: 23717 RVA: 0x0000E244 File Offset: 0x0000C444
			public bool IsReadOnly
			{
				get
				{
					return true;
				}
			}

			// Token: 0x06005CA6 RID: 23718 RVA: 0x001823DA File Offset: 0x001805DA
			public bool Contains(int selectedIndex)
			{
				return this.IndexOf(selectedIndex) != -1;
			}

			// Token: 0x06005CA7 RID: 23719 RVA: 0x001823E9 File Offset: 0x001805E9
			bool IList.Contains(object selectedIndex)
			{
				return selectedIndex is int && this.Contains((int)selectedIndex);
			}

			// Token: 0x06005CA8 RID: 23720 RVA: 0x00182404 File Offset: 0x00180604
			public int IndexOf(int selectedIndex)
			{
				if (selectedIndex >= 0 && selectedIndex < this.InnerArray.GetCount(0) && this.InnerArray.GetState(selectedIndex, ListBox.SelectedObjectCollection.SelectedObjectMask))
				{
					return this.InnerArray.IndexOf(this.InnerArray.GetItem(selectedIndex, 0), ListBox.SelectedObjectCollection.SelectedObjectMask);
				}
				return -1;
			}

			// Token: 0x06005CA9 RID: 23721 RVA: 0x00182456 File Offset: 0x00180656
			int IList.IndexOf(object selectedIndex)
			{
				if (selectedIndex is int)
				{
					return this.IndexOf((int)selectedIndex);
				}
				return -1;
			}

			// Token: 0x06005CAA RID: 23722 RVA: 0x0018246E File Offset: 0x0018066E
			int IList.Add(object value)
			{
				throw new NotSupportedException(SR.GetString("ListBoxSelectedIndexCollectionIsReadOnly"));
			}

			// Token: 0x06005CAB RID: 23723 RVA: 0x0018246E File Offset: 0x0018066E
			void IList.Clear()
			{
				throw new NotSupportedException(SR.GetString("ListBoxSelectedIndexCollectionIsReadOnly"));
			}

			// Token: 0x06005CAC RID: 23724 RVA: 0x0018246E File Offset: 0x0018066E
			void IList.Insert(int index, object value)
			{
				throw new NotSupportedException(SR.GetString("ListBoxSelectedIndexCollectionIsReadOnly"));
			}

			// Token: 0x06005CAD RID: 23725 RVA: 0x0018246E File Offset: 0x0018066E
			void IList.Remove(object value)
			{
				throw new NotSupportedException(SR.GetString("ListBoxSelectedIndexCollectionIsReadOnly"));
			}

			// Token: 0x06005CAE RID: 23726 RVA: 0x0018246E File Offset: 0x0018066E
			void IList.RemoveAt(int index)
			{
				throw new NotSupportedException(SR.GetString("ListBoxSelectedIndexCollectionIsReadOnly"));
			}

			// Token: 0x17001636 RID: 5686
			public int this[int index]
			{
				get
				{
					object entryObject = this.InnerArray.GetEntryObject(index, ListBox.SelectedObjectCollection.SelectedObjectMask);
					return this.InnerArray.IndexOfIdentifier(entryObject, 0);
				}
			}

			// Token: 0x17001637 RID: 5687
			object IList.this[int index]
			{
				get
				{
					return this[index];
				}
				set
				{
					throw new NotSupportedException(SR.GetString("ListBoxSelectedIndexCollectionIsReadOnly"));
				}
			}

			// Token: 0x17001638 RID: 5688
			// (get) Token: 0x06005CB2 RID: 23730 RVA: 0x001824BA File Offset: 0x001806BA
			private ListBox.ItemArray InnerArray
			{
				get
				{
					this.owner.SelectedItems.EnsureUpToDate();
					return this.owner.Items.InnerArray;
				}
			}

			// Token: 0x06005CB3 RID: 23731 RVA: 0x001824DC File Offset: 0x001806DC
			public void CopyTo(Array destination, int index)
			{
				int count = this.Count;
				for (int i = 0; i < count; i++)
				{
					destination.SetValue(this[i], i + index);
				}
			}

			// Token: 0x06005CB4 RID: 23732 RVA: 0x00182511 File Offset: 0x00180711
			public void Clear()
			{
				if (this.owner != null)
				{
					this.owner.ClearSelected();
				}
			}

			// Token: 0x06005CB5 RID: 23733 RVA: 0x00182528 File Offset: 0x00180728
			public void Add(int index)
			{
				if (this.owner != null)
				{
					ListBox.ObjectCollection items = this.owner.Items;
					if (items != null && index != -1 && !this.Contains(index))
					{
						this.owner.SetSelected(index, true);
					}
				}
			}

			// Token: 0x06005CB6 RID: 23734 RVA: 0x00182568 File Offset: 0x00180768
			public void Remove(int index)
			{
				if (this.owner != null)
				{
					ListBox.ObjectCollection items = this.owner.Items;
					if (items != null && index != -1 && this.Contains(index))
					{
						this.owner.SetSelected(index, false);
					}
				}
			}

			// Token: 0x06005CB7 RID: 23735 RVA: 0x001825A6 File Offset: 0x001807A6
			public IEnumerator GetEnumerator()
			{
				return new ListBox.SelectedIndexCollection.SelectedIndexEnumerator(this);
			}

			// Token: 0x040039FA RID: 14842
			private ListBox owner;

			// Token: 0x02000897 RID: 2199
			private class SelectedIndexEnumerator : IEnumerator
			{
				// Token: 0x060070D0 RID: 28880 RVA: 0x0019CAEF File Offset: 0x0019ACEF
				public SelectedIndexEnumerator(ListBox.SelectedIndexCollection items)
				{
					this.items = items;
					this.current = -1;
				}

				// Token: 0x060070D1 RID: 28881 RVA: 0x0019CB05 File Offset: 0x0019AD05
				bool IEnumerator.MoveNext()
				{
					if (this.current < this.items.Count - 1)
					{
						this.current++;
						return true;
					}
					this.current = this.items.Count;
					return false;
				}

				// Token: 0x060070D2 RID: 28882 RVA: 0x0019CB3E File Offset: 0x0019AD3E
				void IEnumerator.Reset()
				{
					this.current = -1;
				}

				// Token: 0x17001884 RID: 6276
				// (get) Token: 0x060070D3 RID: 28883 RVA: 0x0019CB48 File Offset: 0x0019AD48
				object IEnumerator.Current
				{
					get
					{
						if (this.current == -1 || this.current == this.items.Count)
						{
							throw new InvalidOperationException(SR.GetString("ListEnumCurrentOutOfRange"));
						}
						return this.items[this.current];
					}
				}

				// Token: 0x040043FB RID: 17403
				private ListBox.SelectedIndexCollection items;

				// Token: 0x040043FC RID: 17404
				private int current;
			}
		}

		// Token: 0x02000607 RID: 1543
		public class SelectedObjectCollection : IList, ICollection, IEnumerable
		{
			// Token: 0x06005CB8 RID: 23736 RVA: 0x001825AE File Offset: 0x001807AE
			public SelectedObjectCollection(ListBox owner)
			{
				this.owner = owner;
				this.stateDirty = true;
				this.lastVersion = -1;
			}

			// Token: 0x17001639 RID: 5689
			// (get) Token: 0x06005CB9 RID: 23737 RVA: 0x001825CC File Offset: 0x001807CC
			public int Count
			{
				get
				{
					if (!this.owner.IsHandleCreated)
					{
						if (this.lastVersion != this.InnerArray.Version)
						{
							this.lastVersion = this.InnerArray.Version;
							this.count = this.InnerArray.GetCount(ListBox.SelectedObjectCollection.SelectedObjectMask);
						}
						return this.count;
					}
					switch (this.owner.selectionModeChanging ? this.owner.cachedSelectionMode : this.owner.selectionMode)
					{
					case SelectionMode.None:
						return 0;
					case SelectionMode.One:
					{
						int selectedIndex = this.owner.SelectedIndex;
						if (selectedIndex >= 0)
						{
							return 1;
						}
						return 0;
					}
					case SelectionMode.MultiSimple:
					case SelectionMode.MultiExtended:
						return (int)((long)this.owner.SendMessage(400, 0, 0));
					default:
						return 0;
					}
				}
			}

			// Token: 0x1700163A RID: 5690
			// (get) Token: 0x06005CBA RID: 23738 RVA: 0x000069ED File Offset: 0x00004BED
			object ICollection.SyncRoot
			{
				get
				{
					return this;
				}
			}

			// Token: 0x1700163B RID: 5691
			// (get) Token: 0x06005CBB RID: 23739 RVA: 0x0000E0D4 File Offset: 0x0000C2D4
			bool ICollection.IsSynchronized
			{
				get
				{
					return false;
				}
			}

			// Token: 0x1700163C RID: 5692
			// (get) Token: 0x06005CBC RID: 23740 RVA: 0x0000E244 File Offset: 0x0000C444
			bool IList.IsFixedSize
			{
				get
				{
					return true;
				}
			}

			// Token: 0x06005CBD RID: 23741 RVA: 0x00182695 File Offset: 0x00180895
			internal void Dirty()
			{
				this.stateDirty = true;
			}

			// Token: 0x1700163D RID: 5693
			// (get) Token: 0x06005CBE RID: 23742 RVA: 0x0018269E File Offset: 0x0018089E
			private ListBox.ItemArray InnerArray
			{
				get
				{
					this.EnsureUpToDate();
					return this.owner.Items.InnerArray;
				}
			}

			// Token: 0x06005CBF RID: 23743 RVA: 0x001826B6 File Offset: 0x001808B6
			internal void EnsureUpToDate()
			{
				if (this.stateDirty)
				{
					this.stateDirty = false;
					if (this.owner.IsHandleCreated)
					{
						this.owner.NativeUpdateSelection();
					}
				}
			}

			// Token: 0x1700163E RID: 5694
			// (get) Token: 0x06005CC0 RID: 23744 RVA: 0x0000E244 File Offset: 0x0000C444
			public bool IsReadOnly
			{
				get
				{
					return true;
				}
			}

			// Token: 0x06005CC1 RID: 23745 RVA: 0x001826DF File Offset: 0x001808DF
			public bool Contains(object selectedObject)
			{
				return this.IndexOf(selectedObject) != -1;
			}

			// Token: 0x06005CC2 RID: 23746 RVA: 0x001826EE File Offset: 0x001808EE
			public int IndexOf(object selectedObject)
			{
				return this.InnerArray.IndexOf(selectedObject, ListBox.SelectedObjectCollection.SelectedObjectMask);
			}

			// Token: 0x06005CC3 RID: 23747 RVA: 0x00182701 File Offset: 0x00180901
			int IList.Add(object value)
			{
				throw new NotSupportedException(SR.GetString("ListBoxSelectedObjectCollectionIsReadOnly"));
			}

			// Token: 0x06005CC4 RID: 23748 RVA: 0x00182701 File Offset: 0x00180901
			void IList.Clear()
			{
				throw new NotSupportedException(SR.GetString("ListBoxSelectedObjectCollectionIsReadOnly"));
			}

			// Token: 0x06005CC5 RID: 23749 RVA: 0x00182701 File Offset: 0x00180901
			void IList.Insert(int index, object value)
			{
				throw new NotSupportedException(SR.GetString("ListBoxSelectedObjectCollectionIsReadOnly"));
			}

			// Token: 0x06005CC6 RID: 23750 RVA: 0x00182701 File Offset: 0x00180901
			void IList.Remove(object value)
			{
				throw new NotSupportedException(SR.GetString("ListBoxSelectedObjectCollectionIsReadOnly"));
			}

			// Token: 0x06005CC7 RID: 23751 RVA: 0x00182701 File Offset: 0x00180901
			void IList.RemoveAt(int index)
			{
				throw new NotSupportedException(SR.GetString("ListBoxSelectedObjectCollectionIsReadOnly"));
			}

			// Token: 0x06005CC8 RID: 23752 RVA: 0x00182712 File Offset: 0x00180912
			internal object GetObjectAt(int index)
			{
				return this.InnerArray.GetEntryObject(index, ListBox.SelectedObjectCollection.SelectedObjectMask);
			}

			// Token: 0x1700163F RID: 5695
			[Browsable(false)]
			[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
			public object this[int index]
			{
				get
				{
					return this.InnerArray.GetItem(index, ListBox.SelectedObjectCollection.SelectedObjectMask);
				}
				set
				{
					throw new NotSupportedException(SR.GetString("ListBoxSelectedObjectCollectionIsReadOnly"));
				}
			}

			// Token: 0x06005CCB RID: 23755 RVA: 0x00182738 File Offset: 0x00180938
			public void CopyTo(Array destination, int index)
			{
				int num = this.InnerArray.GetCount(ListBox.SelectedObjectCollection.SelectedObjectMask);
				for (int i = 0; i < num; i++)
				{
					destination.SetValue(this.InnerArray.GetItem(i, ListBox.SelectedObjectCollection.SelectedObjectMask), i + index);
				}
			}

			// Token: 0x06005CCC RID: 23756 RVA: 0x0018277C File Offset: 0x0018097C
			public IEnumerator GetEnumerator()
			{
				return this.InnerArray.GetEnumerator(ListBox.SelectedObjectCollection.SelectedObjectMask);
			}

			// Token: 0x06005CCD RID: 23757 RVA: 0x0018278E File Offset: 0x0018098E
			internal bool GetSelected(int index)
			{
				return this.InnerArray.GetState(index, ListBox.SelectedObjectCollection.SelectedObjectMask);
			}

			// Token: 0x06005CCE RID: 23758 RVA: 0x001827A4 File Offset: 0x001809A4
			internal void PushSelectionIntoNativeListBox(int index)
			{
				bool state = this.owner.Items.InnerArray.GetState(index, ListBox.SelectedObjectCollection.SelectedObjectMask);
				if (state)
				{
					this.owner.NativeSetSelected(index, true);
				}
			}

			// Token: 0x06005CCF RID: 23759 RVA: 0x001827DD File Offset: 0x001809DD
			internal void SetSelected(int index, bool value)
			{
				this.InnerArray.SetState(index, ListBox.SelectedObjectCollection.SelectedObjectMask, value);
			}

			// Token: 0x06005CD0 RID: 23760 RVA: 0x001827F1 File Offset: 0x001809F1
			public void Clear()
			{
				if (this.owner != null)
				{
					this.owner.ClearSelected();
				}
			}

			// Token: 0x06005CD1 RID: 23761 RVA: 0x00182808 File Offset: 0x00180A08
			public void Add(object value)
			{
				if (this.owner != null)
				{
					ListBox.ObjectCollection items = this.owner.Items;
					if (items != null && value != null)
					{
						int num = items.IndexOf(value);
						if (num != -1 && !this.GetSelected(num))
						{
							this.owner.SelectedIndex = num;
						}
					}
				}
			}

			// Token: 0x06005CD2 RID: 23762 RVA: 0x00182850 File Offset: 0x00180A50
			public void Remove(object value)
			{
				if (this.owner != null)
				{
					ListBox.ObjectCollection items = this.owner.Items;
					if (items != null & value != null)
					{
						int num = items.IndexOf(value);
						if (num != -1 && this.GetSelected(num))
						{
							this.owner.SetSelected(num, false);
						}
					}
				}
			}

			// Token: 0x040039FB RID: 14843
			internal static int SelectedObjectMask = ListBox.ItemArray.CreateMask();

			// Token: 0x040039FC RID: 14844
			private ListBox owner;

			// Token: 0x040039FD RID: 14845
			private bool stateDirty;

			// Token: 0x040039FE RID: 14846
			private int lastVersion;

			// Token: 0x040039FF RID: 14847
			private int count;
		}

		// Token: 0x02000608 RID: 1544
		private sealed class ListBoxAccessibleObject : Control.ControlAccessibleObject
		{
			// Token: 0x06005CD4 RID: 23764 RVA: 0x001828AA File Offset: 0x00180AAA
			public ListBoxAccessibleObject(ListBox control) : base(control)
			{
				this.owner = control;
			}

			// Token: 0x06005CD5 RID: 23765 RVA: 0x0000E244 File Offset: 0x0000C444
			internal override bool IsIAccessibleExSupported()
			{
				return true;
			}

			// Token: 0x06005CD6 RID: 23766 RVA: 0x001828BC File Offset: 0x00180ABC
			internal override object GetObjectForChild(int childId)
			{
				IAccessible systemIAccessibleInternal = base.GetSystemIAccessibleInternal();
				if (ListBox.ListBoxAccessibleObject.IsChildIdValid(childId, systemIAccessibleInternal) && (AccessibleRole)systemIAccessibleInternal.get_accRole(childId) == AccessibleRole.ListItem)
				{
					return new ListBox.ListBoxAccessibleObject.ListBoxItemAccessibleObject(this.owner, childId);
				}
				return base.GetObjectForChild(childId);
			}

			// Token: 0x06005CD7 RID: 23767 RVA: 0x00182902 File Offset: 0x00180B02
			private static bool IsChildIdValid(int childId, IAccessible systemIAccessible)
			{
				return childId > 0 && childId <= systemIAccessible.accChildCount;
			}

			// Token: 0x04003A00 RID: 14848
			private readonly ListBox owner;

			// Token: 0x02000898 RID: 2200
			private sealed class ListBoxItemAccessibleObject : AccessibleObject
			{
				// Token: 0x060070D4 RID: 28884 RVA: 0x0019CB97 File Offset: 0x0019AD97
				public ListBoxItemAccessibleObject(ListBox owner, int childId)
				{
					this.owner = owner;
					this.childId = childId;
				}

				// Token: 0x060070D5 RID: 28885 RVA: 0x0000E244 File Offset: 0x0000C444
				internal override bool IsIAccessibleExSupported()
				{
					return true;
				}

				// Token: 0x060070D6 RID: 28886 RVA: 0x0019CBAD File Offset: 0x0019ADAD
				internal override bool IsPatternSupported(int patternId)
				{
					return patternId == 10017 || base.IsPatternSupported(patternId);
				}

				// Token: 0x060070D7 RID: 28887 RVA: 0x0019CBC0 File Offset: 0x0019ADC0
				internal override void ScrollIntoView()
				{
					if (this.owner.IsHandleCreated && ListBox.ListBoxAccessibleObject.IsChildIdValid(this.childId, this.owner.AccessibilityObject.GetSystemIAccessibleInternal()))
					{
						this.owner.TopIndex = this.childId - 1;
					}
				}

				// Token: 0x040043FD RID: 17405
				private readonly int childId;

				// Token: 0x040043FE RID: 17406
				private readonly ListBox owner;
			}
		}
	}
}
