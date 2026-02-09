using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Design;
using System.Globalization;
using System.Runtime.InteropServices;
using System.Security;
using System.Security.Permissions;
using System.Text;
using System.Threading;
using System.Windows.Forms.Internal;
using System.Windows.Forms.Layout;
using Accessibility;

namespace System.Windows.Forms
{
	// Token: 0x0200014F RID: 335
	[ComVisible(true)]
	[ClassInterface(ClassInterfaceType.AutoDispatch)]
	[DefaultEvent("SelectedIndexChanged")]
	[DefaultProperty("Items")]
	[DefaultBindingProperty("Text")]
	[Designer("System.Windows.Forms.Design.ComboBoxDesigner, System.Design, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a")]
	[SRDescription("DescriptionComboBox")]
	public class ComboBox : ListControl
	{
		// Token: 0x06000A90 RID: 2704 RVA: 0x0001FBC4 File Offset: 0x0001DDC4
		public ComboBox()
		{
			base.SetStyle(ControlStyles.UserPaint | ControlStyles.StandardClick | ControlStyles.UseTextForAccessibility, false);
			this.requestedHeight = 150;
			base.SetState2(2048, true);
		}

		// Token: 0x170002F6 RID: 758
		// (get) Token: 0x06000A91 RID: 2705 RVA: 0x0001FC53 File Offset: 0x0001DE53
		// (set) Token: 0x06000A92 RID: 2706 RVA: 0x0001FC5C File Offset: 0x0001DE5C
		[DefaultValue(AutoCompleteMode.None)]
		[SRDescription("ComboBoxAutoCompleteModeDescr")]
		[Browsable(true)]
		[EditorBrowsable(EditorBrowsableState.Always)]
		public AutoCompleteMode AutoCompleteMode
		{
			get
			{
				return this.autoCompleteMode;
			}
			set
			{
				if (!ClientUtils.IsEnumValid(value, (int)value, 0, 3))
				{
					throw new InvalidEnumArgumentException("value", (int)value, typeof(AutoCompleteMode));
				}
				if (this.DropDownStyle == ComboBoxStyle.DropDownList && this.AutoCompleteSource != AutoCompleteSource.ListItems && value != AutoCompleteMode.None)
				{
					throw new NotSupportedException(SR.GetString("ComboBoxAutoCompleteModeOnlyNoneAllowed"));
				}
				if (Application.OleRequired() != ApartmentState.STA)
				{
					throw new ThreadStateException(SR.GetString("ThreadMustBeSTA"));
				}
				bool reset = false;
				if (this.autoCompleteMode != AutoCompleteMode.None && value == AutoCompleteMode.None)
				{
					reset = true;
				}
				this.autoCompleteMode = value;
				this.SetAutoComplete(reset, true);
			}
		}

		// Token: 0x170002F7 RID: 759
		// (get) Token: 0x06000A93 RID: 2707 RVA: 0x0001FCED File Offset: 0x0001DEED
		// (set) Token: 0x06000A94 RID: 2708 RVA: 0x0001FCF8 File Offset: 0x0001DEF8
		[DefaultValue(AutoCompleteSource.None)]
		[SRDescription("ComboBoxAutoCompleteSourceDescr")]
		[Browsable(true)]
		[EditorBrowsable(EditorBrowsableState.Always)]
		public AutoCompleteSource AutoCompleteSource
		{
			get
			{
				return this.autoCompleteSource;
			}
			set
			{
				if (!ClientUtils.IsEnumValid_NotSequential(value, (int)value, new int[]
				{
					128,
					7,
					6,
					64,
					1,
					32,
					2,
					256,
					4
				}))
				{
					throw new InvalidEnumArgumentException("value", (int)value, typeof(AutoCompleteSource));
				}
				if (this.DropDownStyle == ComboBoxStyle.DropDownList && this.AutoCompleteMode != AutoCompleteMode.None && value != AutoCompleteSource.ListItems)
				{
					throw new NotSupportedException(SR.GetString("ComboBoxAutoCompleteSourceOnlyListItemsAllowed"));
				}
				if (Application.OleRequired() != ApartmentState.STA)
				{
					throw new ThreadStateException(SR.GetString("ThreadMustBeSTA"));
				}
				if (value != AutoCompleteSource.None && value != AutoCompleteSource.CustomSource && value != AutoCompleteSource.ListItems)
				{
					new FileIOPermission(PermissionState.Unrestricted)
					{
						AllFiles = FileIOPermissionAccess.PathDiscovery
					}.Demand();
				}
				this.autoCompleteSource = value;
				this.SetAutoComplete(false, true);
			}
		}

		// Token: 0x170002F8 RID: 760
		// (get) Token: 0x06000A95 RID: 2709 RVA: 0x0001FDB3 File Offset: 0x0001DFB3
		// (set) Token: 0x06000A96 RID: 2710 RVA: 0x0001FDE8 File Offset: 0x0001DFE8
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		[Localizable(true)]
		[SRDescription("ComboBoxAutoCompleteCustomSourceDescr")]
		[Editor("System.Windows.Forms.Design.ListControlStringCollectionEditor, System.Design, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a", typeof(UITypeEditor))]
		[Browsable(true)]
		[EditorBrowsable(EditorBrowsableState.Always)]
		public AutoCompleteStringCollection AutoCompleteCustomSource
		{
			get
			{
				if (this.autoCompleteCustomSource == null)
				{
					this.autoCompleteCustomSource = new AutoCompleteStringCollection();
					this.autoCompleteCustomSource.CollectionChanged += this.OnAutoCompleteCustomSourceChanged;
				}
				return this.autoCompleteCustomSource;
			}
			set
			{
				if (this.autoCompleteCustomSource != value)
				{
					if (this.autoCompleteCustomSource != null)
					{
						this.autoCompleteCustomSource.CollectionChanged -= this.OnAutoCompleteCustomSourceChanged;
					}
					this.autoCompleteCustomSource = value;
					if (this.autoCompleteCustomSource != null)
					{
						this.autoCompleteCustomSource.CollectionChanged += this.OnAutoCompleteCustomSourceChanged;
					}
					this.SetAutoComplete(false, true);
				}
			}
		}

		// Token: 0x170002F9 RID: 761
		// (get) Token: 0x06000A97 RID: 2711 RVA: 0x0001FE4B File Offset: 0x0001E04B
		// (set) Token: 0x06000A98 RID: 2712 RVA: 0x00012099 File Offset: 0x00010299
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

		// Token: 0x170002FA RID: 762
		// (get) Token: 0x06000A99 RID: 2713 RVA: 0x000120A2 File Offset: 0x000102A2
		// (set) Token: 0x06000A9A RID: 2714 RVA: 0x000120AA File Offset: 0x000102AA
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

		// Token: 0x170002FB RID: 763
		// (get) Token: 0x06000A9B RID: 2715 RVA: 0x000120B3 File Offset: 0x000102B3
		// (set) Token: 0x06000A9C RID: 2716 RVA: 0x000120BB File Offset: 0x000102BB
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

		// Token: 0x14000058 RID: 88
		// (add) Token: 0x06000A9D RID: 2717 RVA: 0x0001FE61 File Offset: 0x0001E061
		// (remove) Token: 0x06000A9E RID: 2718 RVA: 0x0001FE6A File Offset: 0x0001E06A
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

		// Token: 0x14000059 RID: 89
		// (add) Token: 0x06000A9F RID: 2719 RVA: 0x0001FE73 File Offset: 0x0001E073
		// (remove) Token: 0x06000AA0 RID: 2720 RVA: 0x0001FE7C File Offset: 0x0001E07C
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

		// Token: 0x170002FC RID: 764
		// (get) Token: 0x06000AA1 RID: 2721 RVA: 0x0001FE85 File Offset: 0x0001E085
		internal ComboBox.ChildAccessibleObject ChildEditAccessibleObject
		{
			get
			{
				if (this.childEditAccessibleObject == null)
				{
					this.childEditAccessibleObject = new ComboBox.ComboBoxChildEditUiaProvider(this, this.childEdit.Handle);
				}
				return this.childEditAccessibleObject;
			}
		}

		// Token: 0x170002FD RID: 765
		// (get) Token: 0x06000AA2 RID: 2722 RVA: 0x0001FEAC File Offset: 0x0001E0AC
		internal ComboBox.ChildAccessibleObject ChildListAccessibleObject
		{
			get
			{
				if (this.childListAccessibleObject == null)
				{
					this.childListAccessibleObject = new ComboBox.ComboBoxChildListUiaProvider(this, (this.DropDownStyle == ComboBoxStyle.Simple) ? this.childListBox.Handle : this.dropDownHandle);
				}
				return this.childListAccessibleObject;
			}
		}

		// Token: 0x170002FE RID: 766
		// (get) Token: 0x06000AA3 RID: 2723 RVA: 0x0001FEE3 File Offset: 0x0001E0E3
		internal AccessibleObject ChildTextAccessibleObject
		{
			get
			{
				if (this.childTextAccessibleObject == null)
				{
					this.childTextAccessibleObject = new ComboBox.ComboBoxChildTextUiaProvider(this);
				}
				return this.childTextAccessibleObject;
			}
		}

		// Token: 0x170002FF RID: 767
		// (get) Token: 0x06000AA4 RID: 2724 RVA: 0x0001FF00 File Offset: 0x0001E100
		protected override CreateParams CreateParams
		{
			[SecurityPermission(SecurityAction.LinkDemand, Flags = SecurityPermissionFlag.UnmanagedCode)]
			get
			{
				CreateParams createParams = base.CreateParams;
				createParams.ClassName = "COMBOBOX";
				createParams.Style |= 2097728;
				createParams.ExStyle |= 512;
				if (!this.integralHeight)
				{
					createParams.Style |= 1024;
				}
				switch (this.DropDownStyle)
				{
				case ComboBoxStyle.Simple:
					createParams.Style |= 1;
					break;
				case ComboBoxStyle.DropDown:
					createParams.Style |= 2;
					createParams.Height = this.PreferredHeight;
					break;
				case ComboBoxStyle.DropDownList:
					createParams.Style |= 3;
					createParams.Height = this.PreferredHeight;
					break;
				}
				DrawMode drawMode = this.DrawMode;
				if (drawMode != DrawMode.OwnerDrawFixed)
				{
					if (drawMode == DrawMode.OwnerDrawVariable)
					{
						createParams.Style |= 32;
					}
				}
				else
				{
					createParams.Style |= 16;
				}
				return createParams;
			}
		}

		// Token: 0x17000300 RID: 768
		// (get) Token: 0x06000AA5 RID: 2725 RVA: 0x0001FFF0 File Offset: 0x0001E1F0
		protected override Size DefaultSize
		{
			get
			{
				return new Size(121, this.PreferredHeight);
			}
		}

		// Token: 0x17000301 RID: 769
		// (get) Token: 0x06000AA6 RID: 2726 RVA: 0x0001DA47 File Offset: 0x0001BC47
		// (set) Token: 0x06000AA7 RID: 2727 RVA: 0x0001DA4F File Offset: 0x0001BC4F
		[SRCategory("CatData")]
		[DefaultValue(null)]
		[RefreshProperties(RefreshProperties.Repaint)]
		[AttributeProvider(typeof(IListSource))]
		[SRDescription("ListControlDataSourceDescr")]
		public new object DataSource
		{
			get
			{
				return base.DataSource;
			}
			set
			{
				base.DataSource = value;
			}
		}

		// Token: 0x17000302 RID: 770
		// (get) Token: 0x06000AA8 RID: 2728 RVA: 0x00020000 File Offset: 0x0001E200
		// (set) Token: 0x06000AA9 RID: 2729 RVA: 0x00020028 File Offset: 0x0001E228
		[SRCategory("CatBehavior")]
		[DefaultValue(DrawMode.Normal)]
		[SRDescription("ComboBoxDrawModeDescr")]
		[RefreshProperties(RefreshProperties.Repaint)]
		public DrawMode DrawMode
		{
			get
			{
				bool flag;
				int integer = base.Properties.GetInteger(ComboBox.PropDrawMode, out flag);
				if (flag)
				{
					return (DrawMode)integer;
				}
				return DrawMode.Normal;
			}
			set
			{
				if (this.DrawMode != value)
				{
					if (!ClientUtils.IsEnumValid(value, (int)value, 0, 2))
					{
						throw new InvalidEnumArgumentException("value", (int)value, typeof(DrawMode));
					}
					this.ResetHeightCache();
					base.Properties.SetInteger(ComboBox.PropDrawMode, (int)value);
					base.RecreateHandle();
				}
			}
		}

		// Token: 0x17000303 RID: 771
		// (get) Token: 0x06000AAA RID: 2730 RVA: 0x00020084 File Offset: 0x0001E284
		// (set) Token: 0x06000AAB RID: 2731 RVA: 0x000200B0 File Offset: 0x0001E2B0
		[SRCategory("CatBehavior")]
		[SRDescription("ComboBoxDropDownWidthDescr")]
		public int DropDownWidth
		{
			get
			{
				bool flag;
				int integer = base.Properties.GetInteger(ComboBox.PropDropDownWidth, out flag);
				if (flag)
				{
					return integer;
				}
				return base.Width;
			}
			set
			{
				if (value < 1)
				{
					throw new ArgumentOutOfRangeException("DropDownWidth", SR.GetString("InvalidArgument", new object[]
					{
						"DropDownWidth",
						value.ToString(CultureInfo.CurrentCulture)
					}));
				}
				if (base.Properties.GetInteger(ComboBox.PropDropDownWidth) != value)
				{
					base.Properties.SetInteger(ComboBox.PropDropDownWidth, value);
					if (base.IsHandleCreated)
					{
						base.SendMessage(352, value, 0);
					}
				}
			}
		}

		// Token: 0x17000304 RID: 772
		// (get) Token: 0x06000AAC RID: 2732 RVA: 0x00020130 File Offset: 0x0001E330
		// (set) Token: 0x06000AAD RID: 2733 RVA: 0x00020158 File Offset: 0x0001E358
		[SRCategory("CatBehavior")]
		[SRDescription("ComboBoxDropDownHeightDescr")]
		[Browsable(true)]
		[EditorBrowsable(EditorBrowsableState.Always)]
		[DefaultValue(106)]
		public int DropDownHeight
		{
			get
			{
				bool flag;
				int integer = base.Properties.GetInteger(ComboBox.PropDropDownHeight, out flag);
				if (flag)
				{
					return integer;
				}
				return 106;
			}
			set
			{
				if (value < 1)
				{
					throw new ArgumentOutOfRangeException("DropDownHeight", SR.GetString("InvalidArgument", new object[]
					{
						"DropDownHeight",
						value.ToString(CultureInfo.CurrentCulture)
					}));
				}
				if (base.Properties.GetInteger(ComboBox.PropDropDownHeight) != value)
				{
					base.Properties.SetInteger(ComboBox.PropDropDownHeight, value);
					this.IntegralHeight = false;
				}
			}
		}

		// Token: 0x17000305 RID: 773
		// (get) Token: 0x06000AAE RID: 2734 RVA: 0x000201C6 File Offset: 0x0001E3C6
		// (set) Token: 0x06000AAF RID: 2735 RVA: 0x000201E8 File Offset: 0x0001E3E8
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[SRDescription("ComboBoxDroppedDownDescr")]
		public bool DroppedDown
		{
			get
			{
				return base.IsHandleCreated && (int)((long)base.SendMessage(343, 0, 0)) != 0;
			}
			set
			{
				if (!base.IsHandleCreated)
				{
					this.CreateHandle();
				}
				base.SendMessage(335, value ? -1 : 0, 0);
			}
		}

		// Token: 0x17000306 RID: 774
		// (get) Token: 0x06000AB0 RID: 2736 RVA: 0x0002020C File Offset: 0x0001E40C
		// (set) Token: 0x06000AB1 RID: 2737 RVA: 0x00020214 File Offset: 0x0001E414
		[SRCategory("CatAppearance")]
		[DefaultValue(FlatStyle.Standard)]
		[Localizable(true)]
		[SRDescription("ComboBoxFlatStyleDescr")]
		public FlatStyle FlatStyle
		{
			get
			{
				return this.flatStyle;
			}
			set
			{
				if (!ClientUtils.IsEnumValid(value, (int)value, 0, 3))
				{
					throw new InvalidEnumArgumentException("value", (int)value, typeof(FlatStyle));
				}
				this.flatStyle = value;
				base.Invalidate();
			}
		}

		// Token: 0x17000307 RID: 775
		// (get) Token: 0x06000AB2 RID: 2738 RVA: 0x0002024C File Offset: 0x0001E44C
		public override bool Focused
		{
			get
			{
				if (base.Focused)
				{
					return true;
				}
				IntPtr focus = UnsafeNativeMethods.GetFocus();
				return focus != IntPtr.Zero && ((this.childEdit != null && focus == this.childEdit.Handle) || (this.childListBox != null && focus == this.childListBox.Handle));
			}
		}

		// Token: 0x17000308 RID: 776
		// (get) Token: 0x06000AB3 RID: 2739 RVA: 0x000202B0 File Offset: 0x0001E4B0
		// (set) Token: 0x06000AB4 RID: 2740 RVA: 0x0001216A File Offset: 0x0001036A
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

		// Token: 0x17000309 RID: 777
		// (get) Token: 0x06000AB5 RID: 2741 RVA: 0x000202C6 File Offset: 0x0001E4C6
		// (set) Token: 0x06000AB6 RID: 2742 RVA: 0x000202CE File Offset: 0x0001E4CE
		[SRCategory("CatBehavior")]
		[DefaultValue(true)]
		[Localizable(true)]
		[SRDescription("ComboBoxIntegralHeightDescr")]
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
				}
			}
		}

		// Token: 0x1700030A RID: 778
		// (get) Token: 0x06000AB7 RID: 2743 RVA: 0x000202E8 File Offset: 0x0001E4E8
		// (set) Token: 0x06000AB8 RID: 2744 RVA: 0x0002034C File Offset: 0x0001E54C
		[SRCategory("CatBehavior")]
		[Localizable(true)]
		[SRDescription("ComboBoxItemHeightDescr")]
		public int ItemHeight
		{
			get
			{
				DrawMode drawMode = this.DrawMode;
				if (drawMode == DrawMode.OwnerDrawFixed || drawMode == DrawMode.OwnerDrawVariable || !base.IsHandleCreated)
				{
					bool flag;
					int integer = base.Properties.GetInteger(ComboBox.PropItemHeight, out flag);
					if (flag)
					{
						return integer;
					}
					return base.FontHeight + 2;
				}
				else
				{
					int num = (int)((long)base.SendMessage(340, 0, 0));
					if (num == -1)
					{
						throw new Win32Exception();
					}
					return num;
				}
			}
			set
			{
				if (value < 1)
				{
					throw new ArgumentOutOfRangeException("ItemHeight", SR.GetString("InvalidArgument", new object[]
					{
						"ItemHeight",
						value.ToString(CultureInfo.CurrentCulture)
					}));
				}
				this.ResetHeightCache();
				if (base.Properties.GetInteger(ComboBox.PropItemHeight) != value)
				{
					base.Properties.SetInteger(ComboBox.PropItemHeight, value);
					if (this.DrawMode != DrawMode.Normal)
					{
						this.UpdateItemHeight();
					}
				}
			}
		}

		// Token: 0x1700030B RID: 779
		// (get) Token: 0x06000AB9 RID: 2745 RVA: 0x000203C7 File Offset: 0x0001E5C7
		[SRCategory("CatData")]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		[Localizable(true)]
		[SRDescription("ComboBoxItemsDescr")]
		[Editor("System.Windows.Forms.Design.ListControlStringCollectionEditor, System.Design, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a", typeof(UITypeEditor))]
		[MergableProperty(false)]
		public ComboBox.ObjectCollection Items
		{
			get
			{
				if (this.itemsCollection == null)
				{
					this.itemsCollection = new ComboBox.ObjectCollection(this);
				}
				return this.itemsCollection;
			}
		}

		// Token: 0x1700030C RID: 780
		// (get) Token: 0x06000ABA RID: 2746 RVA: 0x000203E4 File Offset: 0x0001E5E4
		// (set) Token: 0x06000ABB RID: 2747 RVA: 0x00020411 File Offset: 0x0001E611
		private string MatchingText
		{
			get
			{
				string text = (string)base.Properties.GetObject(ComboBox.PropMatchingText);
				if (text != null)
				{
					return text;
				}
				return string.Empty;
			}
			set
			{
				if (value != null || base.Properties.ContainsObject(ComboBox.PropMatchingText))
				{
					base.Properties.SetObject(ComboBox.PropMatchingText, value);
				}
			}
		}

		// Token: 0x1700030D RID: 781
		// (get) Token: 0x06000ABC RID: 2748 RVA: 0x00020439 File Offset: 0x0001E639
		// (set) Token: 0x06000ABD RID: 2749 RVA: 0x00020444 File Offset: 0x0001E644
		[SRCategory("CatBehavior")]
		[DefaultValue(8)]
		[Localizable(true)]
		[SRDescription("ComboBoxMaxDropDownItemsDescr")]
		public int MaxDropDownItems
		{
			get
			{
				return (int)this.maxDropDownItems;
			}
			set
			{
				if (value < 1 || value > 100)
				{
					throw new ArgumentOutOfRangeException("MaxDropDownItems", SR.GetString("InvalidBoundArgument", new object[]
					{
						"MaxDropDownItems",
						value.ToString(CultureInfo.CurrentCulture),
						1.ToString(CultureInfo.CurrentCulture),
						100.ToString(CultureInfo.CurrentCulture)
					}));
				}
				this.maxDropDownItems = (short)value;
			}
		}

		// Token: 0x1700030E RID: 782
		// (get) Token: 0x06000ABE RID: 2750 RVA: 0x000204B7 File Offset: 0x0001E6B7
		// (set) Token: 0x06000ABF RID: 2751 RVA: 0x000204BF File Offset: 0x0001E6BF
		public override Size MaximumSize
		{
			get
			{
				return base.MaximumSize;
			}
			set
			{
				base.MaximumSize = new Size(value.Width, 0);
			}
		}

		// Token: 0x1700030F RID: 783
		// (get) Token: 0x06000AC0 RID: 2752 RVA: 0x000204D4 File Offset: 0x0001E6D4
		// (set) Token: 0x06000AC1 RID: 2753 RVA: 0x000204DC File Offset: 0x0001E6DC
		public override Size MinimumSize
		{
			get
			{
				return base.MinimumSize;
			}
			set
			{
				base.MinimumSize = new Size(value.Width, 0);
			}
		}

		// Token: 0x17000310 RID: 784
		// (get) Token: 0x06000AC2 RID: 2754 RVA: 0x000204F1 File Offset: 0x0001E6F1
		// (set) Token: 0x06000AC3 RID: 2755 RVA: 0x00020503 File Offset: 0x0001E703
		[SRCategory("CatBehavior")]
		[DefaultValue(0)]
		[Localizable(true)]
		[SRDescription("ComboBoxMaxLengthDescr")]
		public int MaxLength
		{
			get
			{
				return base.Properties.GetInteger(ComboBox.PropMaxLength);
			}
			set
			{
				if (value < 0)
				{
					value = 0;
				}
				if (this.MaxLength != value)
				{
					base.Properties.SetInteger(ComboBox.PropMaxLength, value);
					if (base.IsHandleCreated)
					{
						base.SendMessage(321, value, 0);
					}
				}
			}
		}

		// Token: 0x17000311 RID: 785
		// (get) Token: 0x06000AC4 RID: 2756 RVA: 0x0002053C File Offset: 0x0001E73C
		// (set) Token: 0x06000AC5 RID: 2757 RVA: 0x00020544 File Offset: 0x0001E744
		internal bool MouseIsOver
		{
			get
			{
				return this.mouseOver;
			}
			set
			{
				if (this.mouseOver != value)
				{
					this.mouseOver = value;
					if ((!base.ContainsFocus || !Application.RenderWithVisualStyles) && this.FlatStyle == FlatStyle.Popup)
					{
						base.Invalidate();
						base.Update();
					}
				}
			}
		}

		// Token: 0x17000312 RID: 786
		// (get) Token: 0x06000AC6 RID: 2758 RVA: 0x0002057A File Offset: 0x0001E77A
		// (set) Token: 0x06000AC7 RID: 2759 RVA: 0x00020582 File Offset: 0x0001E782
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

		// Token: 0x1400005A RID: 90
		// (add) Token: 0x06000AC8 RID: 2760 RVA: 0x0002058B File Offset: 0x0001E78B
		// (remove) Token: 0x06000AC9 RID: 2761 RVA: 0x00020594 File Offset: 0x0001E794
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

		// Token: 0x17000313 RID: 787
		// (get) Token: 0x06000ACA RID: 2762 RVA: 0x000205A0 File Offset: 0x0001E7A0
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[SRDescription("ComboBoxPreferredHeightDescr")]
		public int PreferredHeight
		{
			get
			{
				if (!base.FormattingEnabled)
				{
					this.prefHeightCache = (short)(TextRenderer.MeasureText(LayoutUtils.TestString, this.Font, new Size(32767, (int)((double)base.FontHeight * 1.25)), TextFormatFlags.SingleLine).Height + SystemInformation.BorderSize.Height * 8 + this.Padding.Size.Height);
					return (int)this.prefHeightCache;
				}
				if (this.prefHeightCache < 0)
				{
					Size size = TextRenderer.MeasureText(LayoutUtils.TestString, this.Font, new Size(32767, (int)((double)base.FontHeight * 1.25)), TextFormatFlags.SingleLine);
					if (this.DropDownStyle == ComboBoxStyle.Simple)
					{
						int num = this.Items.Count + 1;
						this.prefHeightCache = (short)(size.Height * num + SystemInformation.BorderSize.Height * 16 + this.Padding.Size.Height);
					}
					else
					{
						this.prefHeightCache = (short)this.GetComboHeight();
					}
				}
				return (int)this.prefHeightCache;
			}
		}

		// Token: 0x06000ACB RID: 2763 RVA: 0x000206C0 File Offset: 0x0001E8C0
		private int GetComboHeight()
		{
			Size size = Size.Empty;
			using (WindowsFont windowsFont = WindowsFont.FromFont(this.Font))
			{
				size = WindowsGraphicsCacheManager.MeasurementGraphics.GetTextExtent("0", windowsFont);
			}
			int num = size.Height + SystemInformation.Border3DSize.Height;
			if (this.DrawMode != DrawMode.Normal)
			{
				num = this.ItemHeight;
			}
			return 2 * SystemInformation.FixedFrameBorderSize.Height + num;
		}

		// Token: 0x06000ACC RID: 2764 RVA: 0x0002074C File Offset: 0x0001E94C
		private string[] GetStringsForAutoComplete(IList collection)
		{
			if (collection is AutoCompleteStringCollection)
			{
				string[] array = new string[this.AutoCompleteCustomSource.Count];
				for (int i = 0; i < this.AutoCompleteCustomSource.Count; i++)
				{
					array[i] = this.AutoCompleteCustomSource[i];
				}
				return array;
			}
			if (collection is ComboBox.ObjectCollection)
			{
				string[] array2 = new string[this.itemsCollection.Count];
				for (int j = 0; j < this.itemsCollection.Count; j++)
				{
					array2[j] = base.GetItemText(this.itemsCollection[j]);
				}
				return array2;
			}
			return new string[0];
		}

		// Token: 0x17000314 RID: 788
		// (get) Token: 0x06000ACD RID: 2765 RVA: 0x000207E5 File Offset: 0x0001E9E5
		// (set) Token: 0x06000ACE RID: 2766 RVA: 0x0002080C File Offset: 0x0001EA0C
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[SRDescription("ComboBoxSelectedIndexDescr")]
		public override int SelectedIndex
		{
			get
			{
				if (base.IsHandleCreated)
				{
					return (int)((long)base.SendMessage(327, 0, 0));
				}
				return this.selectedIndex;
			}
			set
			{
				if (this.SelectedIndex != value)
				{
					int num = 0;
					if (this.itemsCollection != null)
					{
						num = this.itemsCollection.Count;
					}
					if (value < -1 || value >= num)
					{
						throw new ArgumentOutOfRangeException("SelectedIndex", SR.GetString("InvalidArgument", new object[]
						{
							"SelectedIndex",
							value.ToString(CultureInfo.CurrentCulture)
						}));
					}
					if (base.IsHandleCreated)
					{
						base.SendMessage(334, value, 0);
					}
					else
					{
						this.selectedIndex = value;
					}
					this.UpdateText();
					if (base.IsHandleCreated)
					{
						this.OnTextChanged(EventArgs.Empty);
					}
					this.OnSelectedItemChanged(EventArgs.Empty);
					this.OnSelectedIndexChanged(EventArgs.Empty);
				}
			}
		}

		// Token: 0x17000315 RID: 789
		// (get) Token: 0x06000ACF RID: 2767 RVA: 0x000208C4 File Offset: 0x0001EAC4
		// (set) Token: 0x06000AD0 RID: 2768 RVA: 0x000208EC File Offset: 0x0001EAEC
		[Browsable(false)]
		[Bindable(true)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[SRDescription("ComboBoxSelectedItemDescr")]
		public object SelectedItem
		{
			get
			{
				int num = this.SelectedIndex;
				if (num != -1)
				{
					return this.Items[num];
				}
				return null;
			}
			set
			{
				int num = -1;
				if (this.itemsCollection != null)
				{
					if (value != null)
					{
						num = this.itemsCollection.IndexOf(value);
					}
					else
					{
						this.SelectedIndex = -1;
					}
				}
				if (num != -1)
				{
					this.SelectedIndex = num;
				}
			}
		}

		// Token: 0x17000316 RID: 790
		// (get) Token: 0x06000AD1 RID: 2769 RVA: 0x00020927 File Offset: 0x0001EB27
		// (set) Token: 0x06000AD2 RID: 2770 RVA: 0x00020950 File Offset: 0x0001EB50
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[SRDescription("ComboBoxSelectedTextDescr")]
		public string SelectedText
		{
			get
			{
				if (this.DropDownStyle == ComboBoxStyle.DropDownList)
				{
					return "";
				}
				return this.Text.Substring(this.SelectionStart, this.SelectionLength);
			}
			set
			{
				if (this.DropDownStyle != ComboBoxStyle.DropDownList)
				{
					string lParam = (value == null) ? "" : value;
					base.CreateControl();
					if (base.IsHandleCreated && this.childEdit != null)
					{
						UnsafeNativeMethods.SendMessage(new HandleRef(this, this.childEdit.Handle), 194, NativeMethods.InvalidIntPtr, lParam);
					}
				}
			}
		}

		// Token: 0x17000317 RID: 791
		// (get) Token: 0x06000AD3 RID: 2771 RVA: 0x000209AC File Offset: 0x0001EBAC
		// (set) Token: 0x06000AD4 RID: 2772 RVA: 0x000209E7 File Offset: 0x0001EBE7
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[SRDescription("ComboBoxSelectionLengthDescr")]
		public int SelectionLength
		{
			get
			{
				int[] array = new int[1];
				int[] array2 = new int[1];
				UnsafeNativeMethods.SendMessage(new HandleRef(this, base.Handle), 320, array2, array);
				return array[0] - array2[0];
			}
			set
			{
				this.Select(this.SelectionStart, value);
			}
		}

		// Token: 0x17000318 RID: 792
		// (get) Token: 0x06000AD5 RID: 2773 RVA: 0x000209F8 File Offset: 0x0001EBF8
		// (set) Token: 0x06000AD6 RID: 2774 RVA: 0x00020A28 File Offset: 0x0001EC28
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[SRDescription("ComboBoxSelectionStartDescr")]
		public int SelectionStart
		{
			get
			{
				int[] array = new int[1];
				UnsafeNativeMethods.SendMessage(new HandleRef(this, base.Handle), 320, array, null);
				return array[0];
			}
			set
			{
				if (value < 0)
				{
					throw new ArgumentOutOfRangeException("SelectionStart", SR.GetString("InvalidArgument", new object[]
					{
						"SelectionStart",
						value.ToString(CultureInfo.CurrentCulture)
					}));
				}
				this.Select(value, this.SelectionLength);
			}
		}

		// Token: 0x17000319 RID: 793
		// (get) Token: 0x06000AD7 RID: 2775 RVA: 0x00020A78 File Offset: 0x0001EC78
		// (set) Token: 0x06000AD8 RID: 2776 RVA: 0x00020A80 File Offset: 0x0001EC80
		[SRCategory("CatBehavior")]
		[DefaultValue(false)]
		[SRDescription("ComboBoxSortedDescr")]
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
					if (this.DataSource != null && value)
					{
						throw new ArgumentException(SR.GetString("ComboBoxSortWithDataSource"));
					}
					this.sorted = value;
					this.RefreshItems();
					this.SelectedIndex = -1;
				}
			}
		}

		// Token: 0x1700031A RID: 794
		// (get) Token: 0x06000AD9 RID: 2777 RVA: 0x00020ABC File Offset: 0x0001ECBC
		// (set) Token: 0x06000ADA RID: 2778 RVA: 0x00020AE4 File Offset: 0x0001ECE4
		[SRCategory("CatAppearance")]
		[DefaultValue(ComboBoxStyle.DropDown)]
		[SRDescription("ComboBoxStyleDescr")]
		[RefreshProperties(RefreshProperties.Repaint)]
		public ComboBoxStyle DropDownStyle
		{
			get
			{
				bool flag;
				int integer = base.Properties.GetInteger(ComboBox.PropStyle, out flag);
				if (flag)
				{
					return (ComboBoxStyle)integer;
				}
				return ComboBoxStyle.DropDown;
			}
			set
			{
				if (this.DropDownStyle != value)
				{
					if (!ClientUtils.IsEnumValid(value, (int)value, 0, 2))
					{
						throw new InvalidEnumArgumentException("value", (int)value, typeof(ComboBoxStyle));
					}
					if (value == ComboBoxStyle.DropDownList && this.AutoCompleteSource != AutoCompleteSource.ListItems && this.AutoCompleteMode != AutoCompleteMode.None)
					{
						this.AutoCompleteMode = AutoCompleteMode.None;
					}
					this.ResetHeightCache();
					base.Properties.SetInteger(ComboBox.PropStyle, (int)value);
					if (base.IsHandleCreated)
					{
						base.RecreateHandle();
					}
					this.OnDropDownStyleChanged(EventArgs.Empty);
				}
			}
		}

		// Token: 0x1700031B RID: 795
		// (get) Token: 0x06000ADB RID: 2779 RVA: 0x00020B70 File Offset: 0x0001ED70
		// (set) Token: 0x06000ADC RID: 2780 RVA: 0x00020BD8 File Offset: 0x0001EDD8
		[Localizable(true)]
		[Bindable(true)]
		public override string Text
		{
			get
			{
				if (this.SelectedItem != null && !base.BindingFieldEmpty)
				{
					if (!base.FormattingEnabled)
					{
						return base.FilterItemOnProperty(this.SelectedItem).ToString();
					}
					string itemText = base.GetItemText(this.SelectedItem);
					if (!string.IsNullOrEmpty(itemText) && string.Compare(itemText, base.Text, true, CultureInfo.CurrentCulture) == 0)
					{
						return itemText;
					}
				}
				return base.Text;
			}
			set
			{
				if (this.DropDownStyle == ComboBoxStyle.DropDownList && !base.IsHandleCreated && !string.IsNullOrEmpty(value) && this.FindStringExact(value) == -1)
				{
					return;
				}
				base.Text = value;
				object selectedItem = this.SelectedItem;
				if (!base.DesignMode)
				{
					if (value == null)
					{
						this.SelectedIndex = -1;
						return;
					}
					if (value != null && (selectedItem == null || string.Compare(value, base.GetItemText(selectedItem), false, CultureInfo.CurrentCulture) != 0))
					{
						int num = this.FindStringIgnoreCase(value);
						if (num != -1)
						{
							this.SelectedIndex = num;
						}
					}
				}
			}
		}

		// Token: 0x06000ADD RID: 2781 RVA: 0x00020C5C File Offset: 0x0001EE5C
		private int FindStringIgnoreCase(string value)
		{
			int num = this.FindStringExact(value, -1, false);
			if (num == -1)
			{
				num = this.FindStringExact(value, -1, true);
			}
			return num;
		}

		// Token: 0x06000ADE RID: 2782 RVA: 0x00020C82 File Offset: 0x0001EE82
		private void NotifyAutoComplete()
		{
			this.NotifyAutoComplete(true);
		}

		// Token: 0x06000ADF RID: 2783 RVA: 0x00020C8C File Offset: 0x0001EE8C
		private void NotifyAutoComplete(bool setSelectedIndex)
		{
			string text = this.Text;
			bool flag = text != this.lastTextChangedValue;
			bool flag2 = false;
			if (setSelectedIndex)
			{
				int num = this.FindStringIgnoreCase(text);
				if (num != -1 && num != this.SelectedIndex)
				{
					this.SelectedIndex = num;
					this.SelectionStart = 0;
					this.SelectionLength = text.Length;
					flag2 = true;
				}
			}
			if (flag && !flag2)
			{
				this.OnTextChanged(EventArgs.Empty);
			}
			this.lastTextChangedValue = text;
		}

		// Token: 0x1700031C RID: 796
		// (get) Token: 0x06000AE0 RID: 2784 RVA: 0x00020CFB File Offset: 0x0001EEFB
		internal override bool SupportsUiaProviders
		{
			get
			{
				return AccessibilityImprovements.Level3 && !base.DesignMode;
			}
		}

		// Token: 0x1700031D RID: 797
		// (get) Token: 0x06000AE1 RID: 2785 RVA: 0x00020D0F File Offset: 0x0001EF0F
		private bool SystemAutoCompleteEnabled
		{
			get
			{
				return this.autoCompleteMode != AutoCompleteMode.None && this.DropDownStyle != ComboBoxStyle.DropDownList;
			}
		}

		// Token: 0x1400005B RID: 91
		// (add) Token: 0x06000AE2 RID: 2786 RVA: 0x0001B7DB File Offset: 0x000199DB
		// (remove) Token: 0x06000AE3 RID: 2787 RVA: 0x0001B7E4 File Offset: 0x000199E4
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

		// Token: 0x1400005C RID: 92
		// (add) Token: 0x06000AE4 RID: 2788 RVA: 0x00020D27 File Offset: 0x0001EF27
		// (remove) Token: 0x06000AE5 RID: 2789 RVA: 0x00020D3A File Offset: 0x0001EF3A
		[SRCategory("CatBehavior")]
		[SRDescription("drawItemEventDescr")]
		public event DrawItemEventHandler DrawItem
		{
			add
			{
				base.Events.AddHandler(ComboBox.EVENT_DRAWITEM, value);
			}
			remove
			{
				base.Events.RemoveHandler(ComboBox.EVENT_DRAWITEM, value);
			}
		}

		// Token: 0x1400005D RID: 93
		// (add) Token: 0x06000AE6 RID: 2790 RVA: 0x00020D4D File Offset: 0x0001EF4D
		// (remove) Token: 0x06000AE7 RID: 2791 RVA: 0x00020D60 File Offset: 0x0001EF60
		[SRCategory("CatBehavior")]
		[SRDescription("ComboBoxOnDropDownDescr")]
		public event EventHandler DropDown
		{
			add
			{
				base.Events.AddHandler(ComboBox.EVENT_DROPDOWN, value);
			}
			remove
			{
				base.Events.RemoveHandler(ComboBox.EVENT_DROPDOWN, value);
			}
		}

		// Token: 0x1400005E RID: 94
		// (add) Token: 0x06000AE8 RID: 2792 RVA: 0x00020D73 File Offset: 0x0001EF73
		// (remove) Token: 0x06000AE9 RID: 2793 RVA: 0x00020D8C File Offset: 0x0001EF8C
		[SRCategory("CatBehavior")]
		[SRDescription("measureItemEventDescr")]
		public event MeasureItemEventHandler MeasureItem
		{
			add
			{
				base.Events.AddHandler(ComboBox.EVENT_MEASUREITEM, value);
				this.UpdateItemHeight();
			}
			remove
			{
				base.Events.RemoveHandler(ComboBox.EVENT_MEASUREITEM, value);
				this.UpdateItemHeight();
			}
		}

		// Token: 0x1400005F RID: 95
		// (add) Token: 0x06000AEA RID: 2794 RVA: 0x00020DA5 File Offset: 0x0001EFA5
		// (remove) Token: 0x06000AEB RID: 2795 RVA: 0x00020DB8 File Offset: 0x0001EFB8
		[SRCategory("CatBehavior")]
		[SRDescription("selectedIndexChangedEventDescr")]
		public event EventHandler SelectedIndexChanged
		{
			add
			{
				base.Events.AddHandler(ComboBox.EVENT_SELECTEDINDEXCHANGED, value);
			}
			remove
			{
				base.Events.RemoveHandler(ComboBox.EVENT_SELECTEDINDEXCHANGED, value);
			}
		}

		// Token: 0x14000060 RID: 96
		// (add) Token: 0x06000AEC RID: 2796 RVA: 0x00020DCB File Offset: 0x0001EFCB
		// (remove) Token: 0x06000AED RID: 2797 RVA: 0x00020DDE File Offset: 0x0001EFDE
		[SRCategory("CatBehavior")]
		[SRDescription("selectionChangeCommittedEventDescr")]
		public event EventHandler SelectionChangeCommitted
		{
			add
			{
				base.Events.AddHandler(ComboBox.EVENT_SELECTIONCHANGECOMMITTED, value);
			}
			remove
			{
				base.Events.RemoveHandler(ComboBox.EVENT_SELECTIONCHANGECOMMITTED, value);
			}
		}

		// Token: 0x14000061 RID: 97
		// (add) Token: 0x06000AEE RID: 2798 RVA: 0x00020DF1 File Offset: 0x0001EFF1
		// (remove) Token: 0x06000AEF RID: 2799 RVA: 0x00020E04 File Offset: 0x0001F004
		[SRCategory("CatBehavior")]
		[SRDescription("ComboBoxDropDownStyleChangedDescr")]
		public event EventHandler DropDownStyleChanged
		{
			add
			{
				base.Events.AddHandler(ComboBox.EVENT_DROPDOWNSTYLE, value);
			}
			remove
			{
				base.Events.RemoveHandler(ComboBox.EVENT_DROPDOWNSTYLE, value);
			}
		}

		// Token: 0x14000062 RID: 98
		// (add) Token: 0x06000AF0 RID: 2800 RVA: 0x00020E17 File Offset: 0x0001F017
		// (remove) Token: 0x06000AF1 RID: 2801 RVA: 0x00020E20 File Offset: 0x0001F020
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

		// Token: 0x14000063 RID: 99
		// (add) Token: 0x06000AF2 RID: 2802 RVA: 0x00020E29 File Offset: 0x0001F029
		// (remove) Token: 0x06000AF3 RID: 2803 RVA: 0x00020E3C File Offset: 0x0001F03C
		[SRCategory("CatBehavior")]
		[SRDescription("ComboBoxOnTextUpdateDescr")]
		public event EventHandler TextUpdate
		{
			add
			{
				base.Events.AddHandler(ComboBox.EVENT_TEXTUPDATE, value);
			}
			remove
			{
				base.Events.RemoveHandler(ComboBox.EVENT_TEXTUPDATE, value);
			}
		}

		// Token: 0x14000064 RID: 100
		// (add) Token: 0x06000AF4 RID: 2804 RVA: 0x00020E4F File Offset: 0x0001F04F
		// (remove) Token: 0x06000AF5 RID: 2805 RVA: 0x00020E62 File Offset: 0x0001F062
		[SRCategory("CatBehavior")]
		[SRDescription("ComboBoxOnDropDownClosedDescr")]
		public event EventHandler DropDownClosed
		{
			add
			{
				base.Events.AddHandler(ComboBox.EVENT_DROPDOWNCLOSED, value);
			}
			remove
			{
				base.Events.RemoveHandler(ComboBox.EVENT_DROPDOWNCLOSED, value);
			}
		}

		// Token: 0x06000AF6 RID: 2806 RVA: 0x00020E78 File Offset: 0x0001F078
		[Obsolete("This method has been deprecated.  There is no replacement.  http://go.microsoft.com/fwlink/?linkid=14202")]
		protected virtual void AddItemsCore(object[] value)
		{
			if (value == null || value.Length == 0)
			{
				return;
			}
			this.BeginUpdate();
			try
			{
				this.Items.AddRangeInternal(value);
			}
			finally
			{
				this.EndUpdate();
			}
		}

		// Token: 0x06000AF7 RID: 2807 RVA: 0x00020EC0 File Offset: 0x0001F0C0
		public void BeginUpdate()
		{
			this.updateCount++;
			base.BeginUpdateInternal();
		}

		// Token: 0x06000AF8 RID: 2808 RVA: 0x00020ED6 File Offset: 0x0001F0D6
		private void CheckNoDataSource()
		{
			if (this.DataSource != null)
			{
				throw new ArgumentException(SR.GetString("DataSourceLocksItems"));
			}
		}

		// Token: 0x06000AF9 RID: 2809 RVA: 0x00020EF0 File Offset: 0x0001F0F0
		protected override AccessibleObject CreateAccessibilityInstance()
		{
			if (AccessibilityImprovements.Level3)
			{
				return new ComboBox.ComboBoxUiaProvider(this);
			}
			if (AccessibilityImprovements.Level1)
			{
				return new ComboBox.ComboBoxExAccessibleObject(this);
			}
			return new ComboBox.ComboBoxAccessibleObject(this);
		}

		// Token: 0x06000AFA RID: 2810 RVA: 0x00020F14 File Offset: 0x0001F114
		internal bool UpdateNeeded()
		{
			return this.updateCount == 0;
		}

		// Token: 0x06000AFB RID: 2811 RVA: 0x00020F20 File Offset: 0x0001F120
		internal Point EditToComboboxMapping(Message m)
		{
			if (this.childEdit == null)
			{
				return new Point(0, 0);
			}
			NativeMethods.RECT rect = default(NativeMethods.RECT);
			UnsafeNativeMethods.GetWindowRect(new HandleRef(this, base.Handle), ref rect);
			NativeMethods.RECT rect2 = default(NativeMethods.RECT);
			UnsafeNativeMethods.GetWindowRect(new HandleRef(this, this.childEdit.Handle), ref rect2);
			int x = NativeMethods.Util.SignedLOWORD(m.LParam) + (rect2.left - rect.left);
			int y = NativeMethods.Util.SignedHIWORD(m.LParam) + (rect2.top - rect.top);
			return new Point(x, y);
		}

		// Token: 0x06000AFC RID: 2812 RVA: 0x00020FB8 File Offset: 0x0001F1B8
		private void ChildWndProc(ref Message m)
		{
			int msg = m.Msg;
			if (msg <= 48)
			{
				if (msg <= 8)
				{
					if (msg != 7)
					{
						if (msg == 8)
						{
							if (!base.DesignMode)
							{
								base.OnImeContextStatusChanged(m.HWnd);
							}
							this.DefChildWndProc(ref m);
							if (this.fireLostFocus)
							{
								base.InvokeLostFocus(this, EventArgs.Empty);
							}
							if (this.FlatStyle == FlatStyle.Popup)
							{
								base.Invalidate();
								return;
							}
							return;
						}
					}
					else
					{
						if (!base.DesignMode)
						{
							ImeContext.SetImeStatus(base.CachedImeMode, m.HWnd);
						}
						if (!base.HostedInWin32DialogManager)
						{
							IContainerControl containerControlInternal = base.GetContainerControlInternal();
							if (containerControlInternal != null)
							{
								ContainerControl containerControl = containerControlInternal as ContainerControl;
								if (containerControl != null && !containerControl.ActivateControlInternal(this, false))
								{
									return;
								}
							}
						}
						this.DefChildWndProc(ref m);
						if (this.fireSetFocus)
						{
							if (!base.DesignMode && this.childEdit != null && m.HWnd == this.childEdit.Handle && !LocalAppContextSwitches.EnableLegacyIMEFocusInComboBox)
							{
								base.WmImeSetFocus();
							}
							base.InvokeGotFocus(this, EventArgs.Empty);
						}
						if (this.FlatStyle == FlatStyle.Popup)
						{
							base.Invalidate();
							return;
						}
						return;
					}
				}
				else if (msg != 32)
				{
					if (msg == 48)
					{
						this.DefChildWndProc(ref m);
						if (this.childEdit != null && m.HWnd == this.childEdit.Handle)
						{
							UnsafeNativeMethods.SendMessage(new HandleRef(this, this.childEdit.Handle), 211, 3, 0);
							return;
						}
						return;
					}
				}
				else
				{
					if (this.Cursor != this.DefaultCursor && this.childEdit != null && m.HWnd == this.childEdit.Handle && NativeMethods.Util.LOWORD(m.LParam) == 1)
					{
						Cursor.CurrentInternal = this.Cursor;
						return;
					}
					this.DefChildWndProc(ref m);
					return;
				}
			}
			else if (msg <= 123)
			{
				if (msg == 81)
				{
					this.DefChildWndProc(ref m);
					return;
				}
				if (msg == 123)
				{
					if (this.ContextMenu != null || this.ContextMenuStrip != null)
					{
						UnsafeNativeMethods.SendMessage(new HandleRef(this, base.Handle), 123, m.WParam, m.LParam);
						return;
					}
					this.DefChildWndProc(ref m);
					return;
				}
			}
			else
			{
				switch (msg)
				{
				case 256:
				case 260:
					if (this.SystemAutoCompleteEnabled && !ComboBox.ACNativeWindow.AutoCompleteActive)
					{
						this.finder.FindDropDowns(false);
					}
					if (this.AutoCompleteMode != AutoCompleteMode.None)
					{
						char c = (char)((long)m.WParam);
						if (c == '\u001b')
						{
							this.DroppedDown = false;
						}
						else if (c == '\r' && this.DroppedDown)
						{
							this.UpdateText();
							this.OnSelectionChangeCommittedInternal(EventArgs.Empty);
							this.DroppedDown = false;
						}
					}
					if (this.DropDownStyle == ComboBoxStyle.Simple && m.HWnd == this.childListBox.Handle)
					{
						this.DefChildWndProc(ref m);
						return;
					}
					if (base.PreProcessControlMessage(ref m) == PreProcessControlState.MessageProcessed)
					{
						return;
					}
					if (this.ProcessKeyMessage(ref m))
					{
						return;
					}
					this.DefChildWndProc(ref m);
					return;
				case 257:
				case 261:
					if (this.DropDownStyle == ComboBoxStyle.Simple && m.HWnd == this.childListBox.Handle)
					{
						this.DefChildWndProc(ref m);
					}
					else if (base.PreProcessControlMessage(ref m) != PreProcessControlState.MessageProcessed)
					{
						if (this.ProcessKeyMessage(ref m))
						{
							return;
						}
						this.DefChildWndProc(ref m);
					}
					if (this.SystemAutoCompleteEnabled && !ComboBox.ACNativeWindow.AutoCompleteActive)
					{
						this.finder.FindDropDowns();
						return;
					}
					return;
				case 258:
					if (this.DropDownStyle == ComboBoxStyle.Simple && m.HWnd == this.childListBox.Handle)
					{
						this.DefChildWndProc(ref m);
						return;
					}
					if (base.PreProcessControlMessage(ref m) == PreProcessControlState.MessageProcessed)
					{
						return;
					}
					if (this.ProcessKeyMessage(ref m))
					{
						return;
					}
					this.DefChildWndProc(ref m);
					return;
				case 259:
					break;
				case 262:
					if (this.DropDownStyle == ComboBoxStyle.Simple && m.HWnd == this.childListBox.Handle)
					{
						this.DefChildWndProc(ref m);
						return;
					}
					if (base.PreProcessControlMessage(ref m) == PreProcessControlState.MessageProcessed)
					{
						return;
					}
					if (this.ProcessKeyEventArgs(ref m))
					{
						return;
					}
					this.DefChildWndProc(ref m);
					return;
				default:
					switch (msg)
					{
					case 512:
					{
						Point point = this.EditToComboboxMapping(m);
						this.DefChildWndProc(ref m);
						this.OnMouseEnterInternal(EventArgs.Empty);
						this.OnMouseMove(new MouseEventArgs(Control.MouseButtons, 0, point.X, point.Y, 0));
						return;
					}
					case 513:
					{
						this.mousePressed = true;
						this.mouseEvents = true;
						base.CaptureInternal = true;
						this.DefChildWndProc(ref m);
						Point point2 = this.EditToComboboxMapping(m);
						this.OnMouseDown(new MouseEventArgs(MouseButtons.Left, 1, point2.X, point2.Y, 0));
						return;
					}
					case 514:
					{
						NativeMethods.RECT rect = default(NativeMethods.RECT);
						UnsafeNativeMethods.GetWindowRect(new HandleRef(this, base.Handle), ref rect);
						Rectangle rectangle = new Rectangle(rect.left, rect.top, rect.right - rect.left, rect.bottom - rect.top);
						int x = NativeMethods.Util.SignedLOWORD(m.LParam);
						int y = NativeMethods.Util.SignedHIWORD(m.LParam);
						Point point3 = new Point(x, y);
						point3 = base.PointToScreen(point3);
						if (this.mouseEvents && !base.ValidationCancelled)
						{
							this.mouseEvents = false;
							if (this.mousePressed)
							{
								if (rectangle.Contains(point3))
								{
									this.mousePressed = false;
									this.OnClick(new MouseEventArgs(MouseButtons.Left, 1, NativeMethods.Util.SignedLOWORD(m.LParam), NativeMethods.Util.SignedHIWORD(m.LParam), 0));
									this.OnMouseClick(new MouseEventArgs(MouseButtons.Left, 1, NativeMethods.Util.SignedLOWORD(m.LParam), NativeMethods.Util.SignedHIWORD(m.LParam), 0));
								}
								else
								{
									this.mousePressed = false;
									this.mouseInEdit = false;
									this.OnMouseLeave(EventArgs.Empty);
								}
							}
						}
						this.DefChildWndProc(ref m);
						base.CaptureInternal = false;
						point3 = this.EditToComboboxMapping(m);
						this.OnMouseUp(new MouseEventArgs(MouseButtons.Left, 1, point3.X, point3.Y, 0));
						return;
					}
					case 515:
					{
						this.mousePressed = true;
						this.mouseEvents = true;
						base.CaptureInternal = true;
						this.DefChildWndProc(ref m);
						Point point4 = this.EditToComboboxMapping(m);
						this.OnMouseDown(new MouseEventArgs(MouseButtons.Left, 1, point4.X, point4.Y, 0));
						return;
					}
					case 516:
					{
						this.mousePressed = true;
						this.mouseEvents = true;
						if (this.ContextMenu != null || this.ContextMenuStrip != null)
						{
							base.CaptureInternal = true;
						}
						this.DefChildWndProc(ref m);
						Point point5 = this.EditToComboboxMapping(m);
						this.OnMouseDown(new MouseEventArgs(MouseButtons.Right, 1, point5.X, point5.Y, 0));
						return;
					}
					case 517:
					{
						this.mousePressed = false;
						this.mouseEvents = false;
						if (this.ContextMenu != null)
						{
							base.CaptureInternal = false;
						}
						this.DefChildWndProc(ref m);
						Point point6 = this.EditToComboboxMapping(m);
						this.OnMouseUp(new MouseEventArgs(MouseButtons.Right, 1, point6.X, point6.Y, 0));
						return;
					}
					case 518:
					{
						this.mousePressed = true;
						this.mouseEvents = true;
						base.CaptureInternal = true;
						this.DefChildWndProc(ref m);
						Point point7 = this.EditToComboboxMapping(m);
						this.OnMouseDown(new MouseEventArgs(MouseButtons.Right, 1, point7.X, point7.Y, 0));
						return;
					}
					case 519:
					{
						this.mousePressed = true;
						this.mouseEvents = true;
						base.CaptureInternal = true;
						this.DefChildWndProc(ref m);
						Point point8 = this.EditToComboboxMapping(m);
						this.OnMouseDown(new MouseEventArgs(MouseButtons.Middle, 1, point8.X, point8.Y, 0));
						return;
					}
					case 520:
						this.mousePressed = false;
						this.mouseEvents = false;
						base.CaptureInternal = false;
						this.DefChildWndProc(ref m);
						this.OnMouseUp(new MouseEventArgs(MouseButtons.Middle, 1, NativeMethods.Util.SignedLOWORD(m.LParam), NativeMethods.Util.SignedHIWORD(m.LParam), 0));
						return;
					case 521:
					{
						this.mousePressed = true;
						this.mouseEvents = true;
						base.CaptureInternal = true;
						this.DefChildWndProc(ref m);
						Point point9 = this.EditToComboboxMapping(m);
						this.OnMouseDown(new MouseEventArgs(MouseButtons.Middle, 1, point9.X, point9.Y, 0));
						return;
					}
					default:
						if (msg == 675)
						{
							this.DefChildWndProc(ref m);
							this.OnMouseLeaveInternal(EventArgs.Empty);
							return;
						}
						break;
					}
					break;
				}
			}
			this.DefChildWndProc(ref m);
		}

		// Token: 0x06000AFD RID: 2813 RVA: 0x0002180B File Offset: 0x0001FA0B
		private void OnMouseEnterInternal(EventArgs args)
		{
			if (!this.mouseInEdit)
			{
				this.OnMouseEnter(args);
				this.mouseInEdit = true;
			}
		}

		// Token: 0x06000AFE RID: 2814 RVA: 0x00021824 File Offset: 0x0001FA24
		private void OnMouseLeaveInternal(EventArgs args)
		{
			NativeMethods.RECT rect = default(NativeMethods.RECT);
			UnsafeNativeMethods.GetWindowRect(new HandleRef(this, base.Handle), ref rect);
			Rectangle rectangle = new Rectangle(rect.left, rect.top, rect.right - rect.left, rect.bottom - rect.top);
			Point mousePosition = Control.MousePosition;
			if (!rectangle.Contains(mousePosition))
			{
				this.OnMouseLeave(args);
				this.mouseInEdit = false;
			}
		}

		// Token: 0x06000AFF RID: 2815 RVA: 0x00021898 File Offset: 0x0001FA98
		private void DefChildWndProc(ref Message m)
		{
			if (this.childEdit != null)
			{
				NativeWindow nativeWindow;
				if (m.HWnd == this.childEdit.Handle)
				{
					nativeWindow = this.childEdit;
				}
				else if (AccessibilityImprovements.Level3 && m.HWnd == this.dropDownHandle)
				{
					nativeWindow = this.childDropDown;
				}
				else
				{
					nativeWindow = this.childListBox;
				}
				if (nativeWindow != null)
				{
					nativeWindow.DefWndProc(ref m);
				}
			}
		}

		// Token: 0x06000B00 RID: 2816 RVA: 0x00021904 File Offset: 0x0001FB04
		protected override void Dispose(bool disposing)
		{
			if (disposing)
			{
				if (this.autoCompleteCustomSource != null)
				{
					this.autoCompleteCustomSource.CollectionChanged -= this.OnAutoCompleteCustomSourceChanged;
				}
				if (this.stringSource != null)
				{
					this.stringSource.ReleaseAutoComplete();
					this.stringSource = null;
				}
			}
			base.Dispose(disposing);
		}

		// Token: 0x06000B01 RID: 2817 RVA: 0x00021954 File Offset: 0x0001FB54
		public void EndUpdate()
		{
			this.updateCount--;
			if (this.updateCount == 0 && this.AutoCompleteSource == AutoCompleteSource.ListItems)
			{
				this.SetAutoComplete(false, false);
			}
			if (base.EndUpdateInternal())
			{
				if (this.childEdit != null && this.childEdit.Handle != IntPtr.Zero)
				{
					SafeNativeMethods.InvalidateRect(new HandleRef(this, this.childEdit.Handle), null, false);
				}
				if (this.childListBox != null && this.childListBox.Handle != IntPtr.Zero)
				{
					SafeNativeMethods.InvalidateRect(new HandleRef(this, this.childListBox.Handle), null, false);
				}
			}
		}

		// Token: 0x06000B02 RID: 2818 RVA: 0x00021A04 File Offset: 0x0001FC04
		public int FindString(string s)
		{
			return this.FindString(s, -1);
		}

		// Token: 0x06000B03 RID: 2819 RVA: 0x00021A10 File Offset: 0x0001FC10
		public int FindString(string s, int startIndex)
		{
			if (s == null)
			{
				return -1;
			}
			if (this.itemsCollection == null || this.itemsCollection.Count == 0)
			{
				return -1;
			}
			if (startIndex < -1 || startIndex >= this.itemsCollection.Count)
			{
				throw new ArgumentOutOfRangeException("startIndex");
			}
			return base.FindStringInternal(s, this.Items, startIndex, false);
		}

		// Token: 0x06000B04 RID: 2820 RVA: 0x00021A65 File Offset: 0x0001FC65
		public int FindStringExact(string s)
		{
			return this.FindStringExact(s, -1, true);
		}

		// Token: 0x06000B05 RID: 2821 RVA: 0x00021A70 File Offset: 0x0001FC70
		public int FindStringExact(string s, int startIndex)
		{
			return this.FindStringExact(s, startIndex, true);
		}

		// Token: 0x06000B06 RID: 2822 RVA: 0x00021A7C File Offset: 0x0001FC7C
		internal int FindStringExact(string s, int startIndex, bool ignorecase)
		{
			if (s == null)
			{
				return -1;
			}
			if (this.itemsCollection == null || this.itemsCollection.Count == 0)
			{
				return -1;
			}
			if (startIndex < -1 || startIndex >= this.itemsCollection.Count)
			{
				throw new ArgumentOutOfRangeException("startIndex");
			}
			return base.FindStringInternal(s, this.Items, startIndex, true, ignorecase);
		}

		// Token: 0x06000B07 RID: 2823 RVA: 0x00021AD2 File Offset: 0x0001FCD2
		internal override Rectangle ApplyBoundsConstraints(int suggestedX, int suggestedY, int proposedWidth, int proposedHeight)
		{
			if (this.DropDownStyle == ComboBoxStyle.DropDown || this.DropDownStyle == ComboBoxStyle.DropDownList)
			{
				proposedHeight = this.PreferredHeight;
			}
			return base.ApplyBoundsConstraints(suggestedX, suggestedY, proposedWidth, proposedHeight);
		}

		// Token: 0x06000B08 RID: 2824 RVA: 0x00021AF9 File Offset: 0x0001FCF9
		protected override void ScaleControl(SizeF factor, BoundsSpecified specified)
		{
			if (factor.Width != 1f && factor.Height != 1f)
			{
				this.ResetHeightCache();
			}
			base.ScaleControl(factor, specified);
		}

		// Token: 0x06000B09 RID: 2825 RVA: 0x00021B28 File Offset: 0x0001FD28
		public int GetItemHeight(int index)
		{
			if (this.DrawMode != DrawMode.OwnerDrawVariable)
			{
				return this.ItemHeight;
			}
			if (index < 0 || this.itemsCollection == null || index >= this.itemsCollection.Count)
			{
				throw new ArgumentOutOfRangeException("index", SR.GetString("InvalidArgument", new object[]
				{
					"index",
					index.ToString(CultureInfo.CurrentCulture)
				}));
			}
			if (!base.IsHandleCreated)
			{
				return this.ItemHeight;
			}
			int num = (int)((long)base.SendMessage(340, index, 0));
			if (num == -1)
			{
				throw new Win32Exception();
			}
			return num;
		}

		// Token: 0x06000B0A RID: 2826 RVA: 0x00021BBF File Offset: 0x0001FDBF
		internal IntPtr GetListHandle()
		{
			if (this.DropDownStyle != ComboBoxStyle.Simple)
			{
				return this.dropDownHandle;
			}
			return this.childListBox.Handle;
		}

		// Token: 0x06000B0B RID: 2827 RVA: 0x00021BDB File Offset: 0x0001FDDB
		internal NativeWindow GetListNativeWindow()
		{
			if (this.DropDownStyle != ComboBoxStyle.Simple)
			{
				return this.childDropDown;
			}
			return this.childListBox;
		}

		// Token: 0x06000B0C RID: 2828 RVA: 0x00021BF4 File Offset: 0x0001FDF4
		internal int GetListNativeWindowRuntimeIdPart()
		{
			NativeWindow listNativeWindow = this.GetListNativeWindow();
			if (listNativeWindow == null)
			{
				return 0;
			}
			return listNativeWindow.GetHashCode();
		}

		// Token: 0x06000B0D RID: 2829 RVA: 0x00021C14 File Offset: 0x0001FE14
		internal override IntPtr InitializeDCForWmCtlColor(IntPtr dc, int msg)
		{
			if (msg == 312 && !this.ShouldSerializeBackColor())
			{
				return IntPtr.Zero;
			}
			if (msg == 308 && base.GetStyle(ControlStyles.UserPaint))
			{
				SafeNativeMethods.SetTextColor(new HandleRef(null, dc), ColorTranslator.ToWin32(this.ForeColor));
				SafeNativeMethods.SetBkColor(new HandleRef(null, dc), ColorTranslator.ToWin32(this.BackColor));
				return base.BackColorBrush;
			}
			return base.InitializeDCForWmCtlColor(dc, msg);
		}

		// Token: 0x06000B0E RID: 2830 RVA: 0x00021C88 File Offset: 0x0001FE88
		private bool InterceptAutoCompleteKeystroke(Message m)
		{
			if (m.Msg == 256)
			{
				if ((int)((long)m.WParam) == 46)
				{
					this.MatchingText = "";
					this.autoCompleteTimeStamp = DateTime.Now.Ticks;
					if (this.Items.Count > 0)
					{
						this.SelectedIndex = 0;
					}
					return false;
				}
			}
			else if (m.Msg == 258)
			{
				char c = (char)((long)m.WParam);
				if (c == '\b')
				{
					if (DateTime.Now.Ticks - this.autoCompleteTimeStamp > 10000000L || this.MatchingText.Length <= 1)
					{
						this.MatchingText = "";
						if (this.Items.Count > 0)
						{
							this.SelectedIndex = 0;
						}
					}
					else
					{
						this.MatchingText = this.MatchingText.Remove(this.MatchingText.Length - 1);
						this.SelectedIndex = this.FindString(this.MatchingText);
					}
					this.autoCompleteTimeStamp = DateTime.Now.Ticks;
					return false;
				}
				if (c == '\u001b')
				{
					this.MatchingText = "";
				}
				if (c != '\u001b' && c != '\r' && !this.DroppedDown && this.AutoCompleteMode != AutoCompleteMode.Append)
				{
					this.DroppedDown = true;
				}
				string text;
				if (DateTime.Now.Ticks - this.autoCompleteTimeStamp > 10000000L)
				{
					text = new string(c, 1);
					if (this.FindString(text) != -1)
					{
						this.MatchingText = text;
					}
					this.autoCompleteTimeStamp = DateTime.Now.Ticks;
					return false;
				}
				text = this.MatchingText + c.ToString();
				int num = this.FindString(text);
				if (num != -1)
				{
					this.MatchingText = text;
					if (num != this.SelectedIndex)
					{
						this.SelectedIndex = num;
					}
				}
				this.autoCompleteTimeStamp = DateTime.Now.Ticks;
				return true;
			}
			return false;
		}

		// Token: 0x06000B0F RID: 2831 RVA: 0x00021E6B File Offset: 0x0002006B
		private void InvalidateEverything()
		{
			SafeNativeMethods.RedrawWindow(new HandleRef(this, base.Handle), null, NativeMethods.NullHandleRef, 1157);
		}

		// Token: 0x06000B10 RID: 2832 RVA: 0x00021E8C File Offset: 0x0002008C
		protected override bool IsInputKey(Keys keyData)
		{
			Keys keys = keyData & (Keys.KeyCode | Keys.Alt);
			if (keys == Keys.Return || keys == Keys.Escape)
			{
				if (this.DroppedDown || this.autoCompleteDroppedDown)
				{
					return true;
				}
				if (this.SystemAutoCompleteEnabled && ComboBox.ACNativeWindow.AutoCompleteActive)
				{
					this.autoCompleteDroppedDown = true;
					return true;
				}
			}
			return base.IsInputKey(keyData);
		}

		// Token: 0x06000B11 RID: 2833 RVA: 0x00021EDC File Offset: 0x000200DC
		private int NativeAdd(object item)
		{
			int num = (int)((long)base.SendMessage(323, 0, base.GetItemText(item)));
			if (num < 0)
			{
				throw new OutOfMemoryException(SR.GetString("ComboBoxItemOverflow"));
			}
			return num;
		}

		// Token: 0x06000B12 RID: 2834 RVA: 0x00021F18 File Offset: 0x00020118
		private void NativeClear()
		{
			string text = null;
			if (this.DropDownStyle != ComboBoxStyle.DropDownList)
			{
				text = this.WindowText;
			}
			base.SendMessage(331, 0, 0);
			if (text != null)
			{
				this.WindowText = text;
			}
		}

		// Token: 0x06000B13 RID: 2835 RVA: 0x00021F50 File Offset: 0x00020150
		private string NativeGetItemText(int index)
		{
			int num = (int)((long)base.SendMessage(329, index, 0));
			StringBuilder stringBuilder = new StringBuilder(num + 1);
			UnsafeNativeMethods.SendMessage(new HandleRef(this, base.Handle), 328, index, stringBuilder);
			return stringBuilder.ToString();
		}

		// Token: 0x06000B14 RID: 2836 RVA: 0x00021F9C File Offset: 0x0002019C
		private int NativeInsert(int index, object item)
		{
			int num = (int)((long)base.SendMessage(330, index, base.GetItemText(item)));
			if (num < 0)
			{
				throw new OutOfMemoryException(SR.GetString("ComboBoxItemOverflow"));
			}
			return num;
		}

		// Token: 0x06000B15 RID: 2837 RVA: 0x00021FD8 File Offset: 0x000201D8
		private void NativeRemoveAt(int index)
		{
			if (this.DropDownStyle == ComboBoxStyle.DropDownList && this.SelectedIndex == index)
			{
				base.Invalidate();
			}
			base.SendMessage(324, index, 0);
		}

		// Token: 0x06000B16 RID: 2838 RVA: 0x00022000 File Offset: 0x00020200
		internal override void RecreateHandleCore()
		{
			string windowText = this.WindowText;
			base.RecreateHandleCore();
			if (!string.IsNullOrEmpty(windowText) && string.IsNullOrEmpty(this.WindowText))
			{
				this.WindowText = windowText;
			}
		}

		// Token: 0x06000B17 RID: 2839 RVA: 0x00022038 File Offset: 0x00020238
		protected override void CreateHandle()
		{
			using (new LayoutTransaction(this.ParentInternal, this, PropertyNames.Bounds))
			{
				base.CreateHandle();
			}
		}

		// Token: 0x06000B18 RID: 2840 RVA: 0x0002207C File Offset: 0x0002027C
		protected override void OnHandleCreated(EventArgs e)
		{
			base.OnHandleCreated(e);
			if (this.MaxLength > 0)
			{
				base.SendMessage(321, this.MaxLength, 0);
			}
			bool flag = this.childEdit == null && this.childListBox == null;
			if (flag && this.DropDownStyle != ComboBoxStyle.DropDownList)
			{
				IntPtr window = UnsafeNativeMethods.GetWindow(new HandleRef(this, base.Handle), 5);
				if (window != IntPtr.Zero)
				{
					if (this.DropDownStyle == ComboBoxStyle.Simple)
					{
						this.childListBox = new ComboBox.ComboBoxChildNativeWindow(this, ComboBox.ChildWindowType.ListBox);
						this.childListBox.AssignHandle(window);
						window = UnsafeNativeMethods.GetWindow(new HandleRef(this, window), 2);
					}
					this.childEdit = new ComboBox.ComboBoxChildNativeWindow(this, ComboBox.ChildWindowType.Edit);
					this.childEdit.AssignHandle(window);
					UnsafeNativeMethods.SendMessage(new HandleRef(this, this.childEdit.Handle), 211, 3, 0);
				}
			}
			bool flag2;
			int integer = base.Properties.GetInteger(ComboBox.PropDropDownWidth, out flag2);
			if (flag2)
			{
				base.SendMessage(352, integer, 0);
			}
			flag2 = false;
			int integer2 = base.Properties.GetInteger(ComboBox.PropItemHeight, out flag2);
			if (flag2)
			{
				this.UpdateItemHeight();
			}
			if (this.DropDownStyle == ComboBoxStyle.Simple)
			{
				base.Height = this.requestedHeight;
			}
			try
			{
				this.fromHandleCreate = true;
				this.SetAutoComplete(false, false);
			}
			finally
			{
				this.fromHandleCreate = false;
			}
			if (this.itemsCollection != null)
			{
				foreach (object item in this.itemsCollection)
				{
					this.NativeAdd(item);
				}
				if (this.selectedIndex >= 0)
				{
					base.SendMessage(334, this.selectedIndex, 0);
					this.UpdateText();
					this.selectedIndex = -1;
				}
			}
		}

		// Token: 0x06000B19 RID: 2841 RVA: 0x00022260 File Offset: 0x00020460
		protected override void OnHandleDestroyed(EventArgs e)
		{
			this.dropDownHandle = IntPtr.Zero;
			if (base.Disposing)
			{
				this.itemsCollection = null;
				this.selectedIndex = -1;
			}
			else
			{
				this.selectedIndex = this.SelectedIndex;
			}
			if (this.stringSource != null)
			{
				this.stringSource.ReleaseAutoComplete();
				this.stringSource = null;
			}
			base.OnHandleDestroyed(e);
		}

		// Token: 0x06000B1A RID: 2842 RVA: 0x000222C0 File Offset: 0x000204C0
		protected virtual void OnDrawItem(DrawItemEventArgs e)
		{
			DrawItemEventHandler drawItemEventHandler = (DrawItemEventHandler)base.Events[ComboBox.EVENT_DRAWITEM];
			if (drawItemEventHandler != null)
			{
				drawItemEventHandler(this, e);
			}
		}

		// Token: 0x06000B1B RID: 2843 RVA: 0x000222F0 File Offset: 0x000204F0
		protected virtual void OnDropDown(EventArgs e)
		{
			EventHandler eventHandler = (EventHandler)base.Events[ComboBox.EVENT_DROPDOWN];
			if (eventHandler != null)
			{
				eventHandler(this, e);
			}
			if (AccessibilityImprovements.Level3 && base.IsHandleCreated)
			{
				base.AccessibilityObject.RaiseAutomationPropertyChangedEvent(30070, UnsafeNativeMethods.ExpandCollapseState.Collapsed, UnsafeNativeMethods.ExpandCollapseState.Expanded);
				ComboBox.ComboBoxUiaProvider comboBoxUiaProvider = base.AccessibilityObject as ComboBox.ComboBoxUiaProvider;
				if (comboBoxUiaProvider != null)
				{
					comboBoxUiaProvider.SetComboBoxItemFocus();
				}
			}
		}

		// Token: 0x06000B1C RID: 2844 RVA: 0x00022360 File Offset: 0x00020560
		[EditorBrowsable(EditorBrowsableState.Advanced)]
		protected override void OnKeyDown(KeyEventArgs e)
		{
			if (this.SystemAutoCompleteEnabled)
			{
				if (e.KeyCode == Keys.Return)
				{
					this.NotifyAutoComplete(true);
				}
				else if (e.KeyCode == Keys.Escape && this.autoCompleteDroppedDown)
				{
					this.NotifyAutoComplete(false);
				}
				this.autoCompleteDroppedDown = false;
			}
			base.OnKeyDown(e);
		}

		// Token: 0x06000B1D RID: 2845 RVA: 0x000223B0 File Offset: 0x000205B0
		protected override void OnKeyPress(KeyPressEventArgs e)
		{
			base.OnKeyPress(e);
			if (!e.Handled && (e.KeyChar == '\r' || e.KeyChar == '\u001b') && this.DroppedDown)
			{
				this.dropDown = false;
				if (base.FormattingEnabled)
				{
					this.Text = this.WindowText;
					this.SelectAll();
					e.Handled = false;
					return;
				}
				this.DroppedDown = false;
				e.Handled = true;
			}
		}

		// Token: 0x06000B1E RID: 2846 RVA: 0x00022420 File Offset: 0x00020620
		protected virtual void OnMeasureItem(MeasureItemEventArgs e)
		{
			MeasureItemEventHandler measureItemEventHandler = (MeasureItemEventHandler)base.Events[ComboBox.EVENT_MEASUREITEM];
			if (measureItemEventHandler != null)
			{
				measureItemEventHandler(this, e);
			}
		}

		// Token: 0x06000B1F RID: 2847 RVA: 0x0002244E File Offset: 0x0002064E
		protected override void OnMouseEnter(EventArgs e)
		{
			base.OnMouseEnter(e);
			this.MouseIsOver = true;
		}

		// Token: 0x06000B20 RID: 2848 RVA: 0x0002245E File Offset: 0x0002065E
		protected override void OnMouseLeave(EventArgs e)
		{
			base.OnMouseLeave(e);
			this.MouseIsOver = false;
		}

		// Token: 0x06000B21 RID: 2849 RVA: 0x00022470 File Offset: 0x00020670
		private void OnSelectionChangeCommittedInternal(EventArgs e)
		{
			if (this.allowCommit)
			{
				try
				{
					this.allowCommit = false;
					this.OnSelectionChangeCommitted(e);
				}
				finally
				{
					this.allowCommit = true;
				}
			}
		}

		// Token: 0x06000B22 RID: 2850 RVA: 0x000224B0 File Offset: 0x000206B0
		protected virtual void OnSelectionChangeCommitted(EventArgs e)
		{
			EventHandler eventHandler = (EventHandler)base.Events[ComboBox.EVENT_SELECTIONCHANGECOMMITTED];
			if (eventHandler != null)
			{
				eventHandler(this, e);
			}
			if (this.dropDown)
			{
				this.dropDownWillBeClosed = true;
			}
		}

		// Token: 0x06000B23 RID: 2851 RVA: 0x000224F0 File Offset: 0x000206F0
		protected override void OnSelectedIndexChanged(EventArgs e)
		{
			base.OnSelectedIndexChanged(e);
			EventHandler eventHandler = (EventHandler)base.Events[ComboBox.EVENT_SELECTEDINDEXCHANGED];
			if (eventHandler != null)
			{
				eventHandler(this, e);
			}
			if (this.dropDownWillBeClosed)
			{
				this.dropDownWillBeClosed = false;
			}
			else if (AccessibilityImprovements.Level3 && base.IsHandleCreated)
			{
				ComboBox.ComboBoxUiaProvider comboBoxUiaProvider = base.AccessibilityObject as ComboBox.ComboBoxUiaProvider;
				if (comboBoxUiaProvider != null && (this.DropDownStyle == ComboBoxStyle.DropDownList || this.DropDownStyle == ComboBoxStyle.DropDown))
				{
					if (this.dropDown)
					{
						comboBoxUiaProvider.SetComboBoxItemFocus();
					}
					comboBoxUiaProvider.SetComboBoxItemSelection();
				}
			}
			if (base.DataManager != null && base.DataManager.Position != this.SelectedIndex && (!base.FormattingEnabled || this.SelectedIndex != -1))
			{
				base.DataManager.Position = this.SelectedIndex;
			}
		}

		// Token: 0x06000B24 RID: 2852 RVA: 0x000225B7 File Offset: 0x000207B7
		protected override void OnSelectedValueChanged(EventArgs e)
		{
			base.OnSelectedValueChanged(e);
			this.selectedValueChangedFired = true;
		}

		// Token: 0x06000B25 RID: 2853 RVA: 0x000225C8 File Offset: 0x000207C8
		protected virtual void OnSelectedItemChanged(EventArgs e)
		{
			EventHandler eventHandler = (EventHandler)base.Events[ComboBox.EVENT_SELECTEDITEMCHANGED];
			if (eventHandler != null)
			{
				eventHandler(this, e);
			}
		}

		// Token: 0x06000B26 RID: 2854 RVA: 0x000225F8 File Offset: 0x000207F8
		protected virtual void OnDropDownStyleChanged(EventArgs e)
		{
			EventHandler eventHandler = (EventHandler)base.Events[ComboBox.EVENT_DROPDOWNSTYLE];
			if (eventHandler != null)
			{
				eventHandler(this, e);
			}
		}

		// Token: 0x06000B27 RID: 2855 RVA: 0x00022626 File Offset: 0x00020826
		protected override void OnParentBackColorChanged(EventArgs e)
		{
			base.OnParentBackColorChanged(e);
			if (this.DropDownStyle == ComboBoxStyle.Simple)
			{
				base.Invalidate();
			}
		}

		// Token: 0x06000B28 RID: 2856 RVA: 0x0002263D File Offset: 0x0002083D
		protected override void OnFontChanged(EventArgs e)
		{
			base.OnFontChanged(e);
			this.ResetHeightCache();
			if (this.AutoCompleteMode == AutoCompleteMode.None)
			{
				this.UpdateControl(true);
			}
			else
			{
				base.RecreateHandle();
			}
			CommonProperties.xClearPreferredSizeCache(this);
		}

		// Token: 0x06000B29 RID: 2857 RVA: 0x00022669 File Offset: 0x00020869
		private void OnAutoCompleteCustomSourceChanged(object sender, CollectionChangeEventArgs e)
		{
			if (this.AutoCompleteSource == AutoCompleteSource.CustomSource)
			{
				if (this.AutoCompleteCustomSource.Count == 0)
				{
					this.SetAutoComplete(true, true);
					return;
				}
				this.SetAutoComplete(true, false);
			}
		}

		// Token: 0x06000B2A RID: 2858 RVA: 0x00022693 File Offset: 0x00020893
		protected override void OnBackColorChanged(EventArgs e)
		{
			base.OnBackColorChanged(e);
			this.UpdateControl(false);
		}

		// Token: 0x06000B2B RID: 2859 RVA: 0x000226A3 File Offset: 0x000208A3
		protected override void OnForeColorChanged(EventArgs e)
		{
			base.OnForeColorChanged(e);
			this.UpdateControl(false);
		}

		// Token: 0x06000B2C RID: 2860 RVA: 0x000226B3 File Offset: 0x000208B3
		[EditorBrowsable(EditorBrowsableState.Advanced)]
		protected override void OnGotFocus(EventArgs e)
		{
			if (!this.canFireLostFocus)
			{
				base.OnGotFocus(e);
				this.canFireLostFocus = true;
			}
		}

		// Token: 0x06000B2D RID: 2861 RVA: 0x000226CC File Offset: 0x000208CC
		[EditorBrowsable(EditorBrowsableState.Advanced)]
		protected override void OnLostFocus(EventArgs e)
		{
			if (this.canFireLostFocus)
			{
				if (this.AutoCompleteMode != AutoCompleteMode.None && this.AutoCompleteSource == AutoCompleteSource.ListItems && this.DropDownStyle == ComboBoxStyle.DropDownList)
				{
					this.MatchingText = "";
				}
				base.OnLostFocus(e);
				this.canFireLostFocus = false;
			}
		}

		// Token: 0x06000B2E RID: 2862 RVA: 0x00022718 File Offset: 0x00020918
		[EditorBrowsable(EditorBrowsableState.Advanced)]
		protected override void OnTextChanged(EventArgs e)
		{
			if (this.SystemAutoCompleteEnabled)
			{
				string text = this.Text;
				if (text != this.lastTextChangedValue)
				{
					base.OnTextChanged(e);
					this.lastTextChangedValue = text;
					return;
				}
			}
			else
			{
				base.OnTextChanged(e);
			}
		}

		// Token: 0x06000B2F RID: 2863 RVA: 0x00022758 File Offset: 0x00020958
		[EditorBrowsable(EditorBrowsableState.Advanced)]
		protected override void OnValidating(CancelEventArgs e)
		{
			if (this.SystemAutoCompleteEnabled)
			{
				this.NotifyAutoComplete();
			}
			base.OnValidating(e);
		}

		// Token: 0x06000B30 RID: 2864 RVA: 0x0002276F File Offset: 0x0002096F
		private void UpdateControl(bool recreate)
		{
			this.ResetHeightCache();
			if (base.IsHandleCreated)
			{
				if (this.DropDownStyle == ComboBoxStyle.Simple && recreate)
				{
					base.RecreateHandle();
					return;
				}
				this.UpdateItemHeight();
				this.InvalidateEverything();
			}
		}

		// Token: 0x06000B31 RID: 2865 RVA: 0x0002279F File Offset: 0x0002099F
		protected override void OnResize(EventArgs e)
		{
			base.OnResize(e);
			if (this.DropDownStyle == ComboBoxStyle.Simple)
			{
				this.InvalidateEverything();
			}
		}

		// Token: 0x06000B32 RID: 2866 RVA: 0x000227B8 File Offset: 0x000209B8
		protected override void OnDataSourceChanged(EventArgs e)
		{
			if (this.Sorted && this.DataSource != null && base.Created)
			{
				this.DataSource = null;
				throw new InvalidOperationException(SR.GetString("ComboBoxDataSourceWithSort"));
			}
			if (this.DataSource == null)
			{
				this.BeginUpdate();
				this.SelectedIndex = -1;
				this.Items.ClearInternal();
				this.EndUpdate();
			}
			if (!this.Sorted && base.Created)
			{
				base.OnDataSourceChanged(e);
			}
			this.RefreshItems();
		}

		// Token: 0x06000B33 RID: 2867 RVA: 0x00022837 File Offset: 0x00020A37
		protected override void OnDisplayMemberChanged(EventArgs e)
		{
			base.OnDisplayMemberChanged(e);
			this.RefreshItems();
		}

		// Token: 0x06000B34 RID: 2868 RVA: 0x00022848 File Offset: 0x00020A48
		protected virtual void OnDropDownClosed(EventArgs e)
		{
			EventHandler eventHandler = (EventHandler)base.Events[ComboBox.EVENT_DROPDOWNCLOSED];
			if (eventHandler != null)
			{
				eventHandler(this, e);
			}
			if (AccessibilityImprovements.Level3 && base.IsHandleCreated)
			{
				if (this.DropDownStyle == ComboBoxStyle.DropDown)
				{
					base.AccessibilityObject.RaiseAutomationEvent(20005);
				}
				base.AccessibilityObject.RaiseAutomationPropertyChangedEvent(30070, UnsafeNativeMethods.ExpandCollapseState.Expanded, UnsafeNativeMethods.ExpandCollapseState.Collapsed);
				this.dropDownWillBeClosed = false;
			}
		}

		// Token: 0x06000B35 RID: 2869 RVA: 0x000228C4 File Offset: 0x00020AC4
		protected virtual void OnTextUpdate(EventArgs e)
		{
			EventHandler eventHandler = (EventHandler)base.Events[ComboBox.EVENT_TEXTUPDATE];
			if (eventHandler != null)
			{
				eventHandler(this, e);
			}
		}

		// Token: 0x06000B36 RID: 2870 RVA: 0x000228F2 File Offset: 0x00020AF2
		[SecurityPermission(SecurityAction.LinkDemand, Flags = SecurityPermissionFlag.UnmanagedCode)]
		protected override bool ProcessKeyEventArgs(ref Message m)
		{
			return (this.AutoCompleteMode != AutoCompleteMode.None && this.AutoCompleteSource == AutoCompleteSource.ListItems && this.DropDownStyle == ComboBoxStyle.DropDownList && this.InterceptAutoCompleteKeystroke(m)) || base.ProcessKeyEventArgs(ref m);
		}

		// Token: 0x06000B37 RID: 2871 RVA: 0x00022929 File Offset: 0x00020B29
		private void ResetHeightCache()
		{
			this.prefHeightCache = -1;
		}

		// Token: 0x06000B38 RID: 2872 RVA: 0x00022934 File Offset: 0x00020B34
		protected override void RefreshItems()
		{
			int num = this.SelectedIndex;
			ComboBox.ObjectCollection objectCollection = this.itemsCollection;
			this.itemsCollection = null;
			if (base.IsHandleCreated && base.IsAccessibilityObjectCreated)
			{
				ComboBox.ComboBoxUiaProvider comboBoxUiaProvider = base.AccessibilityObject as ComboBox.ComboBoxUiaProvider;
				if (comboBoxUiaProvider != null)
				{
					comboBoxUiaProvider.ResetListItemAccessibleObjects();
				}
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
			this.BeginUpdate();
			try
			{
				if (base.IsHandleCreated)
				{
					this.NativeClear();
				}
				if (array != null)
				{
					this.Items.AddRangeInternal(array);
				}
				if (base.DataManager != null)
				{
					this.SelectedIndex = base.DataManager.Position;
				}
				else
				{
					this.SelectedIndex = num;
				}
			}
			finally
			{
				this.EndUpdate();
			}
		}

		// Token: 0x06000B39 RID: 2873 RVA: 0x00022A3C File Offset: 0x00020C3C
		protected override void RefreshItem(int index)
		{
			this.Items.SetItemInternal(index, this.Items[index]);
		}

		// Token: 0x06000B3A RID: 2874 RVA: 0x00022A58 File Offset: 0x00020C58
		private void ReleaseChildWindow()
		{
			if (this.childEdit != null)
			{
				this.childEdit.ReleaseHandle();
				this.childEdit = null;
				if (LocalAppContextSwitches.DisconnectUiaProvidersOnWmDestroy)
				{
					ComboBox.ComboBoxChildEditUiaProvider comboBoxChildEditUiaProvider = this.childEditAccessibleObject;
					if (comboBoxChildEditUiaProvider != null)
					{
						comboBoxChildEditUiaProvider.ClearOwner();
					}
				}
			}
			if (this.childListBox != null)
			{
				if (AccessibilityImprovements.Level3 && !LocalAppContextSwitches.DisconnectUiaProvidersOnWmDestroy)
				{
					base.ReleaseUiaProvider(this.childListBox.Handle);
				}
				this.childListBox.ReleaseHandle();
				this.childListBox = null;
			}
			if (this.childDropDown != null)
			{
				if (AccessibilityImprovements.Level3 && !LocalAppContextSwitches.DisconnectUiaProvidersOnWmDestroy)
				{
					base.ReleaseUiaProvider(this.childDropDown.Handle);
				}
				this.childDropDown.ReleaseHandle();
				this.childDropDown = null;
			}
		}

		// Token: 0x06000B3B RID: 2875 RVA: 0x00022B0C File Offset: 0x00020D0C
		internal override void ReleaseUiaProvider(IntPtr handle)
		{
			base.ReleaseUiaProvider(handle);
			ComboBox.ComboBoxUiaProvider comboBoxUiaProvider = base.AccessibilityObject as ComboBox.ComboBoxUiaProvider;
			if (comboBoxUiaProvider != null)
			{
				comboBoxUiaProvider.ResetListItemAccessibleObjects();
			}
		}

		// Token: 0x06000B3C RID: 2876 RVA: 0x00022B35 File Offset: 0x00020D35
		private void ResetAutoCompleteCustomSource()
		{
			this.AutoCompleteCustomSource = null;
		}

		// Token: 0x06000B3D RID: 2877 RVA: 0x00022B3E File Offset: 0x00020D3E
		private void ResetDropDownWidth()
		{
			base.Properties.RemoveInteger(ComboBox.PropDropDownWidth);
		}

		// Token: 0x06000B3E RID: 2878 RVA: 0x00022B50 File Offset: 0x00020D50
		private void ResetItemHeight()
		{
			base.Properties.RemoveInteger(ComboBox.PropItemHeight);
		}

		// Token: 0x06000B3F RID: 2879 RVA: 0x00022B62 File Offset: 0x00020D62
		public override void ResetText()
		{
			base.ResetText();
		}

		// Token: 0x06000B40 RID: 2880 RVA: 0x00022B6C File Offset: 0x00020D6C
		private void SetAutoComplete(bool reset, bool recreate)
		{
			if (!base.IsHandleCreated || this.childEdit == null)
			{
				return;
			}
			if (this.AutoCompleteMode != AutoCompleteMode.None)
			{
				if (!this.fromHandleCreate && recreate && base.IsHandleCreated)
				{
					AutoCompleteMode autoCompleteMode = this.AutoCompleteMode;
					this.autoCompleteMode = AutoCompleteMode.None;
					base.RecreateHandle();
					this.autoCompleteMode = autoCompleteMode;
				}
				if (this.AutoCompleteSource == AutoCompleteSource.CustomSource)
				{
					if (this.AutoCompleteCustomSource == null)
					{
						return;
					}
					if (this.AutoCompleteCustomSource.Count == 0)
					{
						int flags = -1610612736;
						SafeNativeMethods.SHAutoComplete(new HandleRef(this, this.childEdit.Handle), flags);
						return;
					}
					if (this.stringSource != null)
					{
						this.stringSource.RefreshList(this.GetStringsForAutoComplete(this.AutoCompleteCustomSource));
						return;
					}
					this.stringSource = new StringSource(this.GetStringsForAutoComplete(this.AutoCompleteCustomSource));
					if (!this.stringSource.Bind(new HandleRef(this, this.childEdit.Handle), (int)this.AutoCompleteMode))
					{
						throw new ArgumentException(SR.GetString("AutoCompleteFailure"));
					}
					return;
				}
				else if (this.AutoCompleteSource == AutoCompleteSource.ListItems)
				{
					if (this.DropDownStyle == ComboBoxStyle.DropDownList)
					{
						int flags2 = -1610612736;
						SafeNativeMethods.SHAutoComplete(new HandleRef(this, this.childEdit.Handle), flags2);
						return;
					}
					if (this.itemsCollection == null)
					{
						return;
					}
					if (this.itemsCollection.Count == 0)
					{
						int flags3 = -1610612736;
						SafeNativeMethods.SHAutoComplete(new HandleRef(this, this.childEdit.Handle), flags3);
						return;
					}
					if (this.stringSource != null)
					{
						this.stringSource.RefreshList(this.GetStringsForAutoComplete(this.Items));
						return;
					}
					this.stringSource = new StringSource(this.GetStringsForAutoComplete(this.Items));
					if (!this.stringSource.Bind(new HandleRef(this, this.childEdit.Handle), (int)this.AutoCompleteMode))
					{
						throw new ArgumentException(SR.GetString("AutoCompleteFailureListItems"));
					}
					return;
				}
				else
				{
					try
					{
						int num = 0;
						if (this.AutoCompleteMode == AutoCompleteMode.Suggest)
						{
							num |= -1879048192;
						}
						if (this.AutoCompleteMode == AutoCompleteMode.Append)
						{
							num |= 1610612736;
						}
						if (this.AutoCompleteMode == AutoCompleteMode.SuggestAppend)
						{
							num |= 268435456;
							num |= 1073741824;
						}
						int num2 = SafeNativeMethods.SHAutoComplete(new HandleRef(this, this.childEdit.Handle), (int)(this.AutoCompleteSource | (AutoCompleteSource)num));
						return;
					}
					catch (SecurityException)
					{
						return;
					}
				}
			}
			if (reset)
			{
				int flags4 = -1610612736;
				SafeNativeMethods.SHAutoComplete(new HandleRef(this, this.childEdit.Handle), flags4);
			}
		}

		// Token: 0x06000B41 RID: 2881 RVA: 0x00022DF8 File Offset: 0x00020FF8
		public void Select(int start, int length)
		{
			if (start < 0)
			{
				throw new ArgumentOutOfRangeException("start", SR.GetString("InvalidArgument", new object[]
				{
					"start",
					start.ToString(CultureInfo.CurrentCulture)
				}));
			}
			int num = start + length;
			if (num < 0)
			{
				throw new ArgumentOutOfRangeException("length", SR.GetString("InvalidArgument", new object[]
				{
					"length",
					length.ToString(CultureInfo.CurrentCulture)
				}));
			}
			base.SendMessage(322, 0, NativeMethods.Util.MAKELPARAM(start, num));
		}

		// Token: 0x06000B42 RID: 2882 RVA: 0x00022E89 File Offset: 0x00021089
		public void SelectAll()
		{
			this.Select(0, int.MaxValue);
		}

		// Token: 0x06000B43 RID: 2883 RVA: 0x00022E97 File Offset: 0x00021097
		protected override void SetBoundsCore(int x, int y, int width, int height, BoundsSpecified specified)
		{
			if ((specified & BoundsSpecified.Height) != BoundsSpecified.None)
			{
				this.requestedHeight = height;
			}
			base.SetBoundsCore(x, y, width, height, specified);
		}

		// Token: 0x06000B44 RID: 2884 RVA: 0x00022EB4 File Offset: 0x000210B4
		protected override void SetItemsCore(IList value)
		{
			this.BeginUpdate();
			this.Items.ClearInternal();
			this.Items.AddRangeInternal(value);
			if (base.DataManager != null)
			{
				if (this.DataSource is ICurrencyManagerProvider)
				{
					this.selectedValueChangedFired = false;
				}
				if (base.IsHandleCreated)
				{
					base.SendMessage(334, base.DataManager.Position, 0);
				}
				else
				{
					this.selectedIndex = base.DataManager.Position;
				}
				if (!this.selectedValueChangedFired)
				{
					this.OnSelectedValueChanged(EventArgs.Empty);
					this.selectedValueChangedFired = false;
				}
			}
			this.EndUpdate();
		}

		// Token: 0x06000B45 RID: 2885 RVA: 0x00022F4D File Offset: 0x0002114D
		protected override void SetItemCore(int index, object value)
		{
			this.Items.SetItemInternal(index, value);
		}

		// Token: 0x06000B46 RID: 2886 RVA: 0x00022F5C File Offset: 0x0002115C
		private bool ShouldSerializeAutoCompleteCustomSource()
		{
			return this.autoCompleteCustomSource != null && this.autoCompleteCustomSource.Count > 0;
		}

		// Token: 0x06000B47 RID: 2887 RVA: 0x00022F76 File Offset: 0x00021176
		internal bool ShouldSerializeDropDownWidth()
		{
			return base.Properties.ContainsInteger(ComboBox.PropDropDownWidth);
		}

		// Token: 0x06000B48 RID: 2888 RVA: 0x00022F88 File Offset: 0x00021188
		internal bool ShouldSerializeItemHeight()
		{
			return base.Properties.ContainsInteger(ComboBox.PropItemHeight);
		}

		// Token: 0x06000B49 RID: 2889 RVA: 0x00022F9A File Offset: 0x0002119A
		internal override bool ShouldSerializeText()
		{
			return this.SelectedIndex == -1 && base.ShouldSerializeText();
		}

		// Token: 0x06000B4A RID: 2890 RVA: 0x00022FB0 File Offset: 0x000211B0
		public override string ToString()
		{
			string str = base.ToString();
			return str + ", Items.Count: " + ((this.itemsCollection == null) ? 0.ToString(CultureInfo.CurrentCulture) : this.itemsCollection.Count.ToString(CultureInfo.CurrentCulture));
		}

		// Token: 0x06000B4B RID: 2891 RVA: 0x00023000 File Offset: 0x00021200
		private void UpdateDropDownHeight()
		{
			if (this.dropDownHandle != IntPtr.Zero)
			{
				int num = this.DropDownHeight;
				if (num == 106)
				{
					int val = (this.itemsCollection == null) ? 0 : this.itemsCollection.Count;
					int num2 = Math.Min(Math.Max(val, 1), (int)this.maxDropDownItems);
					num = this.ItemHeight * num2 + 2;
				}
				SafeNativeMethods.SetWindowPos(new HandleRef(this, this.dropDownHandle), NativeMethods.NullHandleRef, 0, 0, this.DropDownWidth, num, 6);
			}
		}

		// Token: 0x06000B4C RID: 2892 RVA: 0x00023084 File Offset: 0x00021284
		private void UpdateItemHeight()
		{
			if (!base.IsHandleCreated)
			{
				base.CreateControl();
			}
			if (this.DrawMode == DrawMode.OwnerDrawFixed)
			{
				base.SendMessage(339, -1, this.ItemHeight);
				base.SendMessage(339, 0, this.ItemHeight);
				return;
			}
			if (this.DrawMode == DrawMode.OwnerDrawVariable)
			{
				base.SendMessage(339, -1, this.ItemHeight);
				Graphics graphics = base.CreateGraphicsInternal();
				for (int i = 0; i < this.Items.Count; i++)
				{
					int num = (int)((long)base.SendMessage(340, i, 0));
					MeasureItemEventArgs measureItemEventArgs = new MeasureItemEventArgs(graphics, i, num);
					this.OnMeasureItem(measureItemEventArgs);
					if (measureItemEventArgs.ItemHeight != num)
					{
						base.SendMessage(339, i, measureItemEventArgs.ItemHeight);
					}
				}
				graphics.Dispose();
			}
		}

		// Token: 0x06000B4D RID: 2893 RVA: 0x00023150 File Offset: 0x00021350
		private void UpdateText()
		{
			string text = null;
			if (this.SelectedIndex != -1)
			{
				object obj = this.Items[this.SelectedIndex];
				if (obj != null)
				{
					text = base.GetItemText(obj);
				}
			}
			this.Text = text;
			if (this.DropDownStyle == ComboBoxStyle.DropDown && this.childEdit != null && this.childEdit.Handle != IntPtr.Zero)
			{
				UnsafeNativeMethods.SendMessage(new HandleRef(this, this.childEdit.Handle), 12, IntPtr.Zero, text);
			}
		}

		// Token: 0x06000B4E RID: 2894 RVA: 0x000231D4 File Offset: 0x000213D4
		private void WmEraseBkgnd(ref Message m)
		{
			if (this.DropDownStyle == ComboBoxStyle.Simple && this.ParentInternal != null)
			{
				NativeMethods.RECT rect = default(NativeMethods.RECT);
				SafeNativeMethods.GetClientRect(new HandleRef(this, base.Handle), ref rect);
				Control parentInternal = this.ParentInternal;
				Graphics graphics = Graphics.FromHdcInternal(m.WParam);
				if (parentInternal != null)
				{
					Brush brush = new SolidBrush(parentInternal.BackColor);
					graphics.FillRectangle(brush, rect.left, rect.top, rect.right - rect.left, rect.bottom - rect.top);
					brush.Dispose();
				}
				else
				{
					graphics.FillRectangle(SystemBrushes.Control, rect.left, rect.top, rect.right - rect.left, rect.bottom - rect.top);
				}
				graphics.Dispose();
				m.Result = (IntPtr)1;
				return;
			}
			base.WndProc(ref m);
		}

		// Token: 0x06000B4F RID: 2895 RVA: 0x000232B8 File Offset: 0x000214B8
		private void WmParentNotify(ref Message m)
		{
			base.WndProc(ref m);
			if ((int)((long)m.WParam) == 65536001)
			{
				this.dropDownHandle = m.LParam;
				if (AccessibilityImprovements.Level3)
				{
					if (this.childDropDown != null)
					{
						this.ReleaseUiaProvider(this.childDropDown.Handle);
						this.childDropDown.ReleaseHandle();
					}
					this.childDropDown = new ComboBox.ComboBoxChildNativeWindow(this, ComboBox.ChildWindowType.DropDownList);
					this.childDropDown.AssignHandle(this.dropDownHandle);
					this.childListAccessibleObject = null;
				}
			}
		}

		// Token: 0x06000B50 RID: 2896 RVA: 0x0002333C File Offset: 0x0002153C
		private void WmReflectCommand(ref Message m)
		{
			switch (NativeMethods.Util.HIWORD(m.WParam))
			{
			case 1:
				this.UpdateText();
				this.OnSelectedIndexChanged(EventArgs.Empty);
				return;
			case 2:
			case 3:
			case 4:
				break;
			case 5:
				this.OnTextChanged(EventArgs.Empty);
				return;
			case 6:
				this.OnTextUpdate(EventArgs.Empty);
				return;
			case 7:
				this.currentText = this.Text;
				this.dropDown = true;
				this.OnDropDown(EventArgs.Empty);
				this.UpdateDropDownHeight();
				return;
			case 8:
				this.OnDropDownClosed(EventArgs.Empty);
				if (base.FormattingEnabled && this.Text != this.currentText && this.dropDown)
				{
					this.OnTextChanged(EventArgs.Empty);
				}
				this.dropDown = false;
				return;
			case 9:
				this.OnSelectionChangeCommittedInternal(EventArgs.Empty);
				break;
			default:
				return;
			}
		}

		// Token: 0x06000B51 RID: 2897 RVA: 0x00023420 File Offset: 0x00021620
		private void WmReflectDrawItem(ref Message m)
		{
			NativeMethods.DRAWITEMSTRUCT drawitemstruct = (NativeMethods.DRAWITEMSTRUCT)m.GetLParam(typeof(NativeMethods.DRAWITEMSTRUCT));
			IntPtr intPtr = Control.SetUpPalette(drawitemstruct.hDC, false, false);
			try
			{
				Graphics graphics = Graphics.FromHdcInternal(drawitemstruct.hDC);
				try
				{
					this.OnDrawItem(new DrawItemEventArgs(graphics, this.Font, Rectangle.FromLTRB(drawitemstruct.rcItem.left, drawitemstruct.rcItem.top, drawitemstruct.rcItem.right, drawitemstruct.rcItem.bottom), drawitemstruct.itemID, (DrawItemState)drawitemstruct.itemState, this.ForeColor, this.BackColor));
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
					SafeNativeMethods.SelectPalette(new HandleRef(this, drawitemstruct.hDC), new HandleRef(null, intPtr), 0);
				}
			}
			m.Result = (IntPtr)1;
		}

		// Token: 0x06000B52 RID: 2898 RVA: 0x00023514 File Offset: 0x00021714
		private void WmReflectMeasureItem(ref Message m)
		{
			NativeMethods.MEASUREITEMSTRUCT measureitemstruct = (NativeMethods.MEASUREITEMSTRUCT)m.GetLParam(typeof(NativeMethods.MEASUREITEMSTRUCT));
			if (this.DrawMode == DrawMode.OwnerDrawVariable && measureitemstruct.itemID >= 0)
			{
				Graphics graphics = base.CreateGraphicsInternal();
				MeasureItemEventArgs measureItemEventArgs = new MeasureItemEventArgs(graphics, measureitemstruct.itemID, this.ItemHeight);
				this.OnMeasureItem(measureItemEventArgs);
				measureitemstruct.itemHeight = measureItemEventArgs.ItemHeight;
				graphics.Dispose();
			}
			else
			{
				measureitemstruct.itemHeight = this.ItemHeight;
			}
			Marshal.StructureToPtr(measureitemstruct, m.LParam, false);
			m.Result = (IntPtr)1;
		}

		// Token: 0x06000B53 RID: 2899 RVA: 0x000235A4 File Offset: 0x000217A4
		[SecurityPermission(SecurityAction.LinkDemand, Flags = SecurityPermissionFlag.UnmanagedCode)]
		protected override void WndProc(ref Message m)
		{
			int msg = m.Msg;
			if (msg <= 130)
			{
				if (msg <= 20)
				{
					if (msg <= 8)
					{
						if (msg != 7)
						{
							if (msg != 8)
							{
								goto IL_530;
							}
						}
						else
						{
							try
							{
								this.fireSetFocus = false;
								base.WndProc(ref m);
								return;
							}
							finally
							{
								this.fireSetFocus = true;
							}
						}
						try
						{
							this.fireLostFocus = false;
							base.WndProc(ref m);
							if (!Application.RenderWithVisualStyles && !base.GetStyle(ControlStyles.UserPaint) && this.DropDownStyle == ComboBoxStyle.DropDownList && (this.FlatStyle == FlatStyle.Flat || this.FlatStyle == FlatStyle.Popup))
							{
								UnsafeNativeMethods.PostMessage(new HandleRef(this, base.Handle), 675, 0, 0);
							}
							return;
						}
						finally
						{
							this.fireLostFocus = true;
						}
					}
					else
					{
						if (msg == 15)
						{
							if (!base.GetStyle(ControlStyles.UserPaint) && (this.FlatStyle == FlatStyle.Flat || this.FlatStyle == FlatStyle.Popup))
							{
								using (WindowsRegion windowsRegion = new WindowsRegion(this.FlatComboBoxAdapter.dropDownRect))
								{
									using (WindowsRegion windowsRegion2 = new WindowsRegion(base.Bounds))
									{
										NativeMethods.RegionFlags updateRgn = (NativeMethods.RegionFlags)SafeNativeMethods.GetUpdateRgn(new HandleRef(this, base.Handle), new HandleRef(this, windowsRegion2.HRegion), true);
										windowsRegion.CombineRegion(windowsRegion2, windowsRegion, RegionCombineMode.DIFF);
										Rectangle updateRegionBox = windowsRegion2.ToRectangle();
										this.FlatComboBoxAdapter.ValidateOwnerDrawRegions(this, updateRegionBox);
										NativeMethods.PAINTSTRUCT paintstruct = default(NativeMethods.PAINTSTRUCT);
										bool flag = false;
										IntPtr intPtr;
										if (m.WParam == IntPtr.Zero)
										{
											intPtr = UnsafeNativeMethods.BeginPaint(new HandleRef(this, base.Handle), ref paintstruct);
											flag = true;
										}
										else
										{
											intPtr = m.WParam;
										}
										using (DeviceContext deviceContext = DeviceContext.FromHdc(intPtr))
										{
											using (WindowsGraphics windowsGraphics = new WindowsGraphics(deviceContext))
											{
												if (updateRgn != NativeMethods.RegionFlags.ERROR)
												{
													windowsGraphics.DeviceContext.SetClip(windowsRegion);
												}
												m.WParam = intPtr;
												this.DefWndProc(ref m);
												if (updateRgn != NativeMethods.RegionFlags.ERROR)
												{
													windowsGraphics.DeviceContext.SetClip(windowsRegion2);
												}
												using (Graphics graphics = Graphics.FromHdcInternal(intPtr))
												{
													this.FlatComboBoxAdapter.DrawFlatCombo(this, graphics);
												}
											}
										}
										if (flag)
										{
											UnsafeNativeMethods.EndPaint(new HandleRef(this, base.Handle), ref paintstruct);
										}
										return;
									}
								}
							}
							base.WndProc(ref m);
							return;
						}
						if (msg != 20)
						{
							goto IL_530;
						}
						this.WmEraseBkgnd(ref m);
						return;
					}
				}
				else if (msg <= 48)
				{
					if (msg == 32)
					{
						base.WndProc(ref m);
						return;
					}
					if (msg != 48)
					{
						goto IL_530;
					}
					if (base.Width == 0)
					{
						this.suppressNextWindosPos = true;
					}
					base.WndProc(ref m);
					return;
				}
				else
				{
					if (msg == 71)
					{
						if (!this.suppressNextWindosPos)
						{
							base.WndProc(ref m);
						}
						this.suppressNextWindosPos = false;
						return;
					}
					if (msg != 130)
					{
						goto IL_530;
					}
					base.WndProc(ref m);
					this.ReleaseChildWindow();
					return;
				}
			}
			else if (msg <= 528)
			{
				if (msg <= 513)
				{
					if (msg - 307 > 1)
					{
						if (msg != 513)
						{
							goto IL_530;
						}
						this.mouseEvents = true;
						base.WndProc(ref m);
						return;
					}
				}
				else if (msg != 514)
				{
					if (msg != 528)
					{
						goto IL_530;
					}
					this.WmParentNotify(ref m);
					return;
				}
				else
				{
					NativeMethods.RECT rect = default(NativeMethods.RECT);
					UnsafeNativeMethods.GetWindowRect(new HandleRef(this, base.Handle), ref rect);
					Rectangle rectangle = new Rectangle(rect.left, rect.top, rect.right - rect.left, rect.bottom - rect.top);
					int x = NativeMethods.Util.SignedLOWORD(m.LParam);
					int y = NativeMethods.Util.SignedHIWORD(m.LParam);
					Point point = new Point(x, y);
					point = base.PointToScreen(point);
					if (this.mouseEvents && !base.ValidationCancelled)
					{
						this.mouseEvents = false;
						bool capture = base.Capture;
						if (capture && rectangle.Contains(point))
						{
							this.OnClick(new MouseEventArgs(MouseButtons.Left, 1, NativeMethods.Util.SignedLOWORD(m.LParam), NativeMethods.Util.SignedHIWORD(m.LParam), 0));
							this.OnMouseClick(new MouseEventArgs(MouseButtons.Left, 1, NativeMethods.Util.SignedLOWORD(m.LParam), NativeMethods.Util.SignedHIWORD(m.LParam), 0));
						}
						base.WndProc(ref m);
						return;
					}
					base.CaptureInternal = false;
					this.DefWndProc(ref m);
					return;
				}
			}
			else if (msg <= 792)
			{
				if (msg == 675)
				{
					this.DefWndProc(ref m);
					this.OnMouseLeaveInternal(EventArgs.Empty);
					return;
				}
				if (msg != 792)
				{
					goto IL_530;
				}
				if ((!base.GetStyle(ControlStyles.UserPaint) && this.FlatStyle == FlatStyle.Flat) || this.FlatStyle == FlatStyle.Popup)
				{
					this.DefWndProc(ref m);
					if (((int)((long)m.LParam) & 4) == 4)
					{
						if ((!base.GetStyle(ControlStyles.UserPaint) && this.FlatStyle == FlatStyle.Flat) || this.FlatStyle == FlatStyle.Popup)
						{
							using (Graphics graphics2 = Graphics.FromHdcInternal(m.WParam))
							{
								this.FlatComboBoxAdapter.DrawFlatCombo(this, graphics2);
							}
						}
						return;
					}
				}
				base.WndProc(ref m);
				return;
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
				if (msg != 8465)
				{
					goto IL_530;
				}
				this.WmReflectCommand(ref m);
				return;
			}
			m.Result = this.InitializeDCForWmCtlColor(m.WParam, m.Msg);
			return;
			IL_530:
			if (m.Msg == NativeMethods.WM_MOUSEENTER)
			{
				this.DefWndProc(ref m);
				this.OnMouseEnterInternal(EventArgs.Empty);
				return;
			}
			base.WndProc(ref m);
		}

		// Token: 0x1700031E RID: 798
		// (get) Token: 0x06000B54 RID: 2900 RVA: 0x00023BCC File Offset: 0x00021DCC
		private ComboBox.FlatComboAdapter FlatComboBoxAdapter
		{
			get
			{
				ComboBox.FlatComboAdapter flatComboAdapter = base.Properties.GetObject(ComboBox.PropFlatComboAdapter) as ComboBox.FlatComboAdapter;
				if (flatComboAdapter == null || !flatComboAdapter.IsValid(this))
				{
					flatComboAdapter = this.CreateFlatComboAdapterInstance();
					base.Properties.SetObject(ComboBox.PropFlatComboAdapter, flatComboAdapter);
				}
				return flatComboAdapter;
			}
		}

		// Token: 0x06000B55 RID: 2901 RVA: 0x00023C14 File Offset: 0x00021E14
		internal virtual ComboBox.FlatComboAdapter CreateFlatComboAdapterInstance()
		{
			return new ComboBox.FlatComboAdapter(this, false);
		}

		// Token: 0x040006F8 RID: 1784
		private static readonly object EVENT_DROPDOWN = new object();

		// Token: 0x040006F9 RID: 1785
		private static readonly object EVENT_DRAWITEM = new object();

		// Token: 0x040006FA RID: 1786
		private static readonly object EVENT_MEASUREITEM = new object();

		// Token: 0x040006FB RID: 1787
		private static readonly object EVENT_SELECTEDINDEXCHANGED = new object();

		// Token: 0x040006FC RID: 1788
		private static readonly object EVENT_SELECTIONCHANGECOMMITTED = new object();

		// Token: 0x040006FD RID: 1789
		private static readonly object EVENT_SELECTEDITEMCHANGED = new object();

		// Token: 0x040006FE RID: 1790
		private static readonly object EVENT_DROPDOWNSTYLE = new object();

		// Token: 0x040006FF RID: 1791
		private static readonly object EVENT_TEXTUPDATE = new object();

		// Token: 0x04000700 RID: 1792
		private static readonly object EVENT_DROPDOWNCLOSED = new object();

		// Token: 0x04000701 RID: 1793
		private static readonly int PropMaxLength = PropertyStore.CreateKey();

		// Token: 0x04000702 RID: 1794
		private static readonly int PropItemHeight = PropertyStore.CreateKey();

		// Token: 0x04000703 RID: 1795
		private static readonly int PropDropDownWidth = PropertyStore.CreateKey();

		// Token: 0x04000704 RID: 1796
		private static readonly int PropDropDownHeight = PropertyStore.CreateKey();

		// Token: 0x04000705 RID: 1797
		private static readonly int PropStyle = PropertyStore.CreateKey();

		// Token: 0x04000706 RID: 1798
		private static readonly int PropDrawMode = PropertyStore.CreateKey();

		// Token: 0x04000707 RID: 1799
		private static readonly int PropMatchingText = PropertyStore.CreateKey();

		// Token: 0x04000708 RID: 1800
		private static readonly int PropFlatComboAdapter = PropertyStore.CreateKey();

		// Token: 0x04000709 RID: 1801
		private const int DefaultSimpleStyleHeight = 150;

		// Token: 0x0400070A RID: 1802
		private const int DefaultDropDownHeight = 106;

		// Token: 0x0400070B RID: 1803
		private const int AutoCompleteTimeout = 10000000;

		// Token: 0x0400070C RID: 1804
		private bool autoCompleteDroppedDown;

		// Token: 0x0400070D RID: 1805
		private FlatStyle flatStyle = FlatStyle.Standard;

		// Token: 0x0400070E RID: 1806
		private int updateCount;

		// Token: 0x0400070F RID: 1807
		private long autoCompleteTimeStamp;

		// Token: 0x04000710 RID: 1808
		private int selectedIndex = -1;

		// Token: 0x04000711 RID: 1809
		private bool allowCommit = true;

		// Token: 0x04000712 RID: 1810
		private int requestedHeight;

		// Token: 0x04000713 RID: 1811
		private ComboBox.ComboBoxChildNativeWindow childDropDown;

		// Token: 0x04000714 RID: 1812
		private ComboBox.ComboBoxChildNativeWindow childEdit;

		// Token: 0x04000715 RID: 1813
		private ComboBox.ComboBoxChildNativeWindow childListBox;

		// Token: 0x04000716 RID: 1814
		private IntPtr dropDownHandle;

		// Token: 0x04000717 RID: 1815
		private ComboBox.ObjectCollection itemsCollection;

		// Token: 0x04000718 RID: 1816
		private short prefHeightCache = -1;

		// Token: 0x04000719 RID: 1817
		private short maxDropDownItems = 8;

		// Token: 0x0400071A RID: 1818
		private bool integralHeight = true;

		// Token: 0x0400071B RID: 1819
		private bool mousePressed;

		// Token: 0x0400071C RID: 1820
		private bool mouseEvents;

		// Token: 0x0400071D RID: 1821
		private bool mouseInEdit;

		// Token: 0x0400071E RID: 1822
		private bool sorted;

		// Token: 0x0400071F RID: 1823
		private bool fireSetFocus = true;

		// Token: 0x04000720 RID: 1824
		private bool fireLostFocus = true;

		// Token: 0x04000721 RID: 1825
		private bool mouseOver;

		// Token: 0x04000722 RID: 1826
		private bool suppressNextWindosPos;

		// Token: 0x04000723 RID: 1827
		private bool canFireLostFocus;

		// Token: 0x04000724 RID: 1828
		private string currentText = "";

		// Token: 0x04000725 RID: 1829
		private string lastTextChangedValue;

		// Token: 0x04000726 RID: 1830
		private bool dropDown;

		// Token: 0x04000727 RID: 1831
		private ComboBox.AutoCompleteDropDownFinder finder = new ComboBox.AutoCompleteDropDownFinder();

		// Token: 0x04000728 RID: 1832
		private bool selectedValueChangedFired;

		// Token: 0x04000729 RID: 1833
		private AutoCompleteMode autoCompleteMode;

		// Token: 0x0400072A RID: 1834
		private AutoCompleteSource autoCompleteSource = AutoCompleteSource.None;

		// Token: 0x0400072B RID: 1835
		private AutoCompleteStringCollection autoCompleteCustomSource;

		// Token: 0x0400072C RID: 1836
		private StringSource stringSource;

		// Token: 0x0400072D RID: 1837
		private bool fromHandleCreate;

		// Token: 0x0400072E RID: 1838
		private ComboBox.ComboBoxChildListUiaProvider childListAccessibleObject;

		// Token: 0x0400072F RID: 1839
		private ComboBox.ComboBoxChildEditUiaProvider childEditAccessibleObject;

		// Token: 0x04000730 RID: 1840
		private ComboBox.ComboBoxChildTextUiaProvider childTextAccessibleObject;

		// Token: 0x04000731 RID: 1841
		private bool dropDownWillBeClosed;

		// Token: 0x02000567 RID: 1383
		[ComVisible(true)]
		internal class ComboBoxChildNativeWindow : NativeWindow
		{
			// Token: 0x06005680 RID: 22144 RVA: 0x0016A370 File Offset: 0x00168570
			public ComboBoxChildNativeWindow(ComboBox comboBox, ComboBox.ChildWindowType childWindowType)
			{
				this._owner = comboBox;
				this._childWindowType = childWindowType;
			}

			// Token: 0x06005681 RID: 22145 RVA: 0x0016A388 File Offset: 0x00168588
			protected override void WndProc(ref Message m)
			{
				int msg = m.Msg;
				if (msg != 2)
				{
					if (msg != 61)
					{
						if (msg != 512)
						{
							if (this._childWindowType == ComboBox.ChildWindowType.DropDownList)
							{
								base.DefWndProc(ref m);
								return;
							}
							this._owner.ChildWndProc(ref m);
						}
						else
						{
							if (this._childWindowType != ComboBox.ChildWindowType.DropDownList)
							{
								this._owner.ChildWndProc(ref m);
								return;
							}
							object selectedItem = this._owner.SelectedItem;
							base.DefWndProc(ref m);
							object selectedItem2 = this._owner.SelectedItem;
							if (selectedItem != selectedItem2)
							{
								(this._owner.AccessibilityObject as ComboBox.ComboBoxUiaProvider).SetComboBoxItemFocus();
								return;
							}
						}
						return;
					}
					this.WmGetObject(ref m);
					return;
				}
				else
				{
					if (AccessibilityImprovements.Level3 && LocalAppContextSwitches.DisconnectUiaProvidersOnWmDestroy && (this._childWindowType == ComboBox.ChildWindowType.ListBox || this._childWindowType == ComboBox.ChildWindowType.DropDownList))
					{
						if (base.Handle != IntPtr.Zero)
						{
							UnsafeNativeMethods.UiaReturnRawElementProvider(new HandleRef(this, base.Handle), IntPtr.Zero, IntPtr.Zero, null);
						}
						if (this._accessibilityObject != null && ApiHelper.IsApiAvailable("UIAutomationCore.dll", "UiaDisconnectProvider"))
						{
							int num = UnsafeNativeMethods.UiaDisconnectProvider(this._accessibilityObject);
						}
					}
					if (this._childWindowType == ComboBox.ChildWindowType.DropDownList)
					{
						base.DefWndProc(ref m);
						return;
					}
					this._owner.ChildWndProc(ref m);
					return;
				}
			}

			// Token: 0x06005682 RID: 22146 RVA: 0x0016A4BA File Offset: 0x001686BA
			private ComboBox.ChildAccessibleObject GetChildAccessibleObject(ComboBox.ChildWindowType childWindowType)
			{
				if (childWindowType == ComboBox.ChildWindowType.Edit)
				{
					return this._owner.ChildEditAccessibleObject;
				}
				if (childWindowType == ComboBox.ChildWindowType.ListBox || childWindowType == ComboBox.ChildWindowType.DropDownList)
				{
					return this._owner.ChildListAccessibleObject;
				}
				return new ComboBox.ChildAccessibleObject(this._owner, base.Handle);
			}

			// Token: 0x06005683 RID: 22147 RVA: 0x0016A4F0 File Offset: 0x001686F0
			private void WmGetObject(ref Message m)
			{
				if (AccessibilityImprovements.Level3 && m.LParam == (IntPtr)(-25) && (this._childWindowType == ComboBox.ChildWindowType.ListBox || this._childWindowType == ComboBox.ChildWindowType.DropDownList))
				{
					if (this._accessibilityObject == null)
					{
						this._accessibilityObject = Control.CreateInternalAccessibleObject(this.GetChildAccessibleObject(this._childWindowType));
					}
					m.Result = UnsafeNativeMethods.UiaReturnRawElementProvider(new HandleRef(this, base.Handle), m.WParam, m.LParam, this._accessibilityObject);
					return;
				}
				if (-4 == (int)((long)m.LParam))
				{
					Guid guid = new Guid("{618736E0-3C3D-11CF-810C-00AA00389B71}");
					try
					{
						if (this._accessibilityObject == null)
						{
							AccessibleObject obj = AccessibilityImprovements.Level3 ? this.GetChildAccessibleObject(this._childWindowType) : new ComboBox.ChildAccessibleObject(this._owner, base.Handle);
							this._accessibilityObject = Control.CreateInternalAccessibleObject(obj);
						}
						IntPtr iunknownForObject = Marshal.GetIUnknownForObject(this._accessibilityObject);
						IntSecurity.UnmanagedCode.Assert();
						try
						{
							m.Result = UnsafeNativeMethods.LresultFromObject(ref guid, m.WParam, new HandleRef(this, iunknownForObject));
						}
						finally
						{
							CodeAccessPermission.RevertAssert();
							Marshal.Release(iunknownForObject);
						}
						return;
					}
					catch (Exception innerException)
					{
						throw new InvalidOperationException(SR.GetString("RichControlLresult"), innerException);
					}
				}
				base.DefWndProc(ref m);
			}

			// Token: 0x040037F2 RID: 14322
			private ComboBox _owner;

			// Token: 0x040037F3 RID: 14323
			private InternalAccessibleObject _accessibilityObject;

			// Token: 0x040037F4 RID: 14324
			private ComboBox.ChildWindowType _childWindowType;
		}

		// Token: 0x02000568 RID: 1384
		private sealed class ItemComparer : IComparer
		{
			// Token: 0x06005684 RID: 22148 RVA: 0x0016A644 File Offset: 0x00168844
			public ItemComparer(ComboBox comboBox)
			{
				this.comboBox = comboBox;
			}

			// Token: 0x06005685 RID: 22149 RVA: 0x0016A654 File Offset: 0x00168854
			public int Compare(object item1, object item2)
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
					string itemText = this.comboBox.GetItemText(item1);
					string itemText2 = this.comboBox.GetItemText(item2);
					CompareInfo compareInfo = Application.CurrentCulture.CompareInfo;
					return compareInfo.Compare(itemText, itemText2, CompareOptions.StringSort);
				}
			}

			// Token: 0x040037F5 RID: 14325
			private ComboBox comboBox;
		}

		// Token: 0x02000569 RID: 1385
		[ListBindable(false)]
		public class ObjectCollection : IList, ICollection, IEnumerable
		{
			// Token: 0x06005686 RID: 22150 RVA: 0x0016A6A2 File Offset: 0x001688A2
			public ObjectCollection(ComboBox owner)
			{
				this.owner = owner;
			}

			// Token: 0x17001499 RID: 5273
			// (get) Token: 0x06005687 RID: 22151 RVA: 0x0016A6B1 File Offset: 0x001688B1
			private IComparer Comparer
			{
				get
				{
					if (this.comparer == null)
					{
						this.comparer = new ComboBox.ItemComparer(this.owner);
					}
					return this.comparer;
				}
			}

			// Token: 0x1700149A RID: 5274
			// (get) Token: 0x06005688 RID: 22152 RVA: 0x0016A6D2 File Offset: 0x001688D2
			private ArrayList InnerList
			{
				get
				{
					if (this.innerList == null)
					{
						this.innerList = new ArrayList();
					}
					return this.innerList;
				}
			}

			// Token: 0x1700149B RID: 5275
			// (get) Token: 0x06005689 RID: 22153 RVA: 0x0016A6ED File Offset: 0x001688ED
			public int Count
			{
				get
				{
					return this.InnerList.Count;
				}
			}

			// Token: 0x1700149C RID: 5276
			// (get) Token: 0x0600568A RID: 22154 RVA: 0x000069ED File Offset: 0x00004BED
			object ICollection.SyncRoot
			{
				get
				{
					return this;
				}
			}

			// Token: 0x1700149D RID: 5277
			// (get) Token: 0x0600568B RID: 22155 RVA: 0x0000E0D4 File Offset: 0x0000C2D4
			bool ICollection.IsSynchronized
			{
				get
				{
					return false;
				}
			}

			// Token: 0x1700149E RID: 5278
			// (get) Token: 0x0600568C RID: 22156 RVA: 0x0000E0D4 File Offset: 0x0000C2D4
			bool IList.IsFixedSize
			{
				get
				{
					return false;
				}
			}

			// Token: 0x1700149F RID: 5279
			// (get) Token: 0x0600568D RID: 22157 RVA: 0x0000E0D4 File Offset: 0x0000C2D4
			public bool IsReadOnly
			{
				get
				{
					return false;
				}
			}

			// Token: 0x0600568E RID: 22158 RVA: 0x0016A6FC File Offset: 0x001688FC
			public int Add(object item)
			{
				this.owner.CheckNoDataSource();
				int result = this.AddInternal(item);
				if (this.owner.UpdateNeeded() && this.owner.AutoCompleteSource == AutoCompleteSource.ListItems)
				{
					this.owner.SetAutoComplete(false, false);
				}
				return result;
			}

			// Token: 0x0600568F RID: 22159 RVA: 0x0016A74C File Offset: 0x0016894C
			private int AddInternal(object item)
			{
				if (item == null)
				{
					throw new ArgumentNullException("item");
				}
				int num = -1;
				if (!this.owner.sorted)
				{
					this.InnerList.Add(item);
				}
				else
				{
					num = this.InnerList.BinarySearch(item, this.Comparer);
					if (num < 0)
					{
						num = ~num;
					}
					this.InnerList.Insert(num, item);
				}
				bool flag = false;
				try
				{
					if (this.owner.sorted)
					{
						if (this.owner.IsHandleCreated)
						{
							this.owner.NativeInsert(num, item);
						}
					}
					else
					{
						num = this.InnerList.Count - 1;
						if (this.owner.IsHandleCreated)
						{
							this.owner.NativeAdd(item);
						}
					}
					flag = true;
				}
				finally
				{
					if (!flag)
					{
						this.InnerList.Remove(item);
					}
				}
				if (flag && this.owner.IsHandleCreated && this.owner.IsAccessibilityObjectCreated)
				{
					ComboBox.ComboBoxUiaProvider comboBoxUiaProvider = this.owner.AccessibilityObject as ComboBox.ComboBoxUiaProvider;
					if (comboBoxUiaProvider != null)
					{
						comboBoxUiaProvider.InsertToItemsCollection(num, item, this.InnerList.Count);
					}
				}
				return num;
			}

			// Token: 0x06005690 RID: 22160 RVA: 0x0016A86C File Offset: 0x00168A6C
			int IList.Add(object item)
			{
				return this.Add(item);
			}

			// Token: 0x06005691 RID: 22161 RVA: 0x0016A878 File Offset: 0x00168A78
			public void AddRange(object[] items)
			{
				this.owner.CheckNoDataSource();
				this.owner.BeginUpdate();
				try
				{
					this.AddRangeInternal(items);
				}
				finally
				{
					this.owner.EndUpdate();
				}
			}

			// Token: 0x06005692 RID: 22162 RVA: 0x0016A8C0 File Offset: 0x00168AC0
			internal void AddRangeInternal(IList items)
			{
				if (items == null)
				{
					throw new ArgumentNullException("items");
				}
				foreach (object item in items)
				{
					this.AddInternal(item);
				}
				if (this.owner.AutoCompleteSource == AutoCompleteSource.ListItems)
				{
					this.owner.SetAutoComplete(false, false);
				}
			}

			// Token: 0x170014A0 RID: 5280
			[Browsable(false)]
			[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
			public virtual object this[int index]
			{
				get
				{
					if (index < 0 || index >= this.InnerList.Count)
					{
						throw new ArgumentOutOfRangeException("index", SR.GetString("InvalidArgument", new object[]
						{
							"index",
							index.ToString(CultureInfo.CurrentCulture)
						}));
					}
					return this.InnerList[index];
				}
				set
				{
					this.owner.CheckNoDataSource();
					this.SetItemInternal(index, value);
				}
			}

			// Token: 0x06005695 RID: 22165 RVA: 0x0016A9B2 File Offset: 0x00168BB2
			public void Clear()
			{
				this.owner.CheckNoDataSource();
				this.ClearInternal();
			}

			// Token: 0x06005696 RID: 22166 RVA: 0x0016A9C8 File Offset: 0x00168BC8
			internal void ClearInternal()
			{
				if (this.owner.IsHandleCreated)
				{
					this.owner.NativeClear();
				}
				this.InnerList.Clear();
				this.owner.selectedIndex = -1;
				if (this.owner.AutoCompleteSource == AutoCompleteSource.ListItems)
				{
					this.owner.SetAutoComplete(false, true);
				}
				if (this.owner.IsHandleCreated && this.owner.IsAccessibilityObjectCreated)
				{
					ComboBox.ComboBoxUiaProvider comboBoxUiaProvider = this.owner.AccessibilityObject as ComboBox.ComboBoxUiaProvider;
					if (comboBoxUiaProvider == null)
					{
						return;
					}
					comboBoxUiaProvider.ResetListItemAccessibleObjects();
				}
			}

			// Token: 0x06005697 RID: 22167 RVA: 0x0016AA57 File Offset: 0x00168C57
			public bool Contains(object value)
			{
				return this.IndexOf(value) != -1;
			}

			// Token: 0x06005698 RID: 22168 RVA: 0x0016AA66 File Offset: 0x00168C66
			public void CopyTo(object[] destination, int arrayIndex)
			{
				this.InnerList.CopyTo(destination, arrayIndex);
			}

			// Token: 0x06005699 RID: 22169 RVA: 0x0016AA66 File Offset: 0x00168C66
			void ICollection.CopyTo(Array destination, int index)
			{
				this.InnerList.CopyTo(destination, index);
			}

			// Token: 0x0600569A RID: 22170 RVA: 0x0016AA75 File Offset: 0x00168C75
			public IEnumerator GetEnumerator()
			{
				return this.InnerList.GetEnumerator();
			}

			// Token: 0x0600569B RID: 22171 RVA: 0x0016AA82 File Offset: 0x00168C82
			public int IndexOf(object value)
			{
				if (value == null)
				{
					throw new ArgumentNullException("value");
				}
				return this.InnerList.IndexOf(value);
			}

			// Token: 0x0600569C RID: 22172 RVA: 0x0016AAA0 File Offset: 0x00168CA0
			public void Insert(int index, object item)
			{
				this.owner.CheckNoDataSource();
				if (item == null)
				{
					throw new ArgumentNullException("item");
				}
				if (index < 0 || index > this.InnerList.Count)
				{
					throw new ArgumentOutOfRangeException("index", SR.GetString("InvalidArgument", new object[]
					{
						"index",
						index.ToString(CultureInfo.CurrentCulture)
					}));
				}
				if (this.owner.sorted)
				{
					this.Add(item);
					return;
				}
				this.InnerList.Insert(index, item);
				if (this.owner.IsHandleCreated)
				{
					bool flag = false;
					try
					{
						this.owner.NativeInsert(index, item);
						flag = true;
					}
					finally
					{
						if (flag)
						{
							if (this.owner.AutoCompleteSource == AutoCompleteSource.ListItems)
							{
								this.owner.SetAutoComplete(false, false);
							}
							if (this.owner.IsAccessibilityObjectCreated)
							{
								ComboBox.ComboBoxUiaProvider comboBoxUiaProvider = this.owner.AccessibilityObject as ComboBox.ComboBoxUiaProvider;
								if (comboBoxUiaProvider != null)
								{
									comboBoxUiaProvider.InsertToItemsCollection(index, item, this.InnerList.Count);
								}
							}
						}
						else
						{
							this.InnerList.RemoveAt(index);
						}
					}
				}
			}

			// Token: 0x0600569D RID: 22173 RVA: 0x0016ABC4 File Offset: 0x00168DC4
			public void RemoveAt(int index)
			{
				this.owner.CheckNoDataSource();
				if (index < 0 || index >= this.InnerList.Count)
				{
					throw new ArgumentOutOfRangeException("index", SR.GetString("InvalidArgument", new object[]
					{
						"index",
						index.ToString(CultureInfo.CurrentCulture)
					}));
				}
				if (this.owner.IsHandleCreated)
				{
					this.owner.NativeRemoveAt(index);
				}
				this.InnerList.RemoveAt(index);
				if (this.owner.IsHandleCreated && this.owner.IsAccessibilityObjectCreated)
				{
					ComboBox.ComboBoxUiaProvider comboBoxUiaProvider = this.owner.AccessibilityObject as ComboBox.ComboBoxUiaProvider;
					if (comboBoxUiaProvider != null)
					{
						comboBoxUiaProvider.RemoveFromItemsCollection(index, this.InnerList.Count);
					}
				}
				if (!this.owner.IsHandleCreated && index < this.owner.selectedIndex)
				{
					this.owner.selectedIndex--;
				}
				if (this.owner.AutoCompleteSource == AutoCompleteSource.ListItems)
				{
					this.owner.SetAutoComplete(false, false);
				}
			}

			// Token: 0x0600569E RID: 22174 RVA: 0x0016ACD4 File Offset: 0x00168ED4
			public void Remove(object value)
			{
				int num = this.InnerList.IndexOf(value);
				if (num != -1)
				{
					this.RemoveAt(num);
				}
			}

			// Token: 0x0600569F RID: 22175 RVA: 0x0016ACFC File Offset: 0x00168EFC
			internal void SetItemInternal(int index, object value)
			{
				if (value == null)
				{
					throw new ArgumentNullException("value");
				}
				if (index < 0 || index >= this.InnerList.Count)
				{
					throw new ArgumentOutOfRangeException("index", SR.GetString("InvalidArgument", new object[]
					{
						"index",
						index.ToString(CultureInfo.CurrentCulture)
					}));
				}
				this.InnerList[index] = value;
				if (this.owner.IsHandleCreated && this.owner.IsAccessibilityObjectCreated)
				{
					ComboBox.ComboBoxUiaProvider comboBoxUiaProvider = this.owner.AccessibilityObject as ComboBox.ComboBoxUiaProvider;
					if (comboBoxUiaProvider != null)
					{
						comboBoxUiaProvider.SetItemInternal(index, value, this.InnerList.Count);
					}
				}
				if (this.owner.IsHandleCreated)
				{
					bool flag = index == this.owner.SelectedIndex;
					if (string.Compare(this.owner.GetItemText(value), this.owner.NativeGetItemText(index), true, CultureInfo.CurrentCulture) != 0)
					{
						this.owner.NativeRemoveAt(index);
						this.owner.NativeInsert(index, value);
						if (flag)
						{
							this.owner.SelectedIndex = index;
							this.owner.UpdateText();
						}
						if (this.owner.AutoCompleteSource == AutoCompleteSource.ListItems)
						{
							this.owner.SetAutoComplete(false, false);
							return;
						}
					}
					else if (flag)
					{
						this.owner.OnSelectedItemChanged(EventArgs.Empty);
						this.owner.OnSelectedIndexChanged(EventArgs.Empty);
					}
				}
			}

			// Token: 0x040037F6 RID: 14326
			private ComboBox owner;

			// Token: 0x040037F7 RID: 14327
			private ArrayList innerList;

			// Token: 0x040037F8 RID: 14328
			private IComparer comparer;
		}

		// Token: 0x0200056A RID: 1386
		[ComVisible(true)]
		public class ChildAccessibleObject : AccessibleObject
		{
			// Token: 0x060056A0 RID: 22176 RVA: 0x0016AE65 File Offset: 0x00169065
			[SecurityPermission(SecurityAction.Demand, Flags = SecurityPermissionFlag.UnmanagedCode)]
			public ChildAccessibleObject(ComboBox owner, IntPtr handle)
			{
				this.Owner = owner;
				base.UseStdAccessibleObjects(handle);
			}

			// Token: 0x170014A1 RID: 5281
			// (get) Token: 0x060056A1 RID: 22177 RVA: 0x0016AE7B File Offset: 0x0016907B
			// (set) Token: 0x060056A2 RID: 22178 RVA: 0x0016AE83 File Offset: 0x00169083
			internal ComboBox Owner { get; private set; }

			// Token: 0x060056A3 RID: 22179 RVA: 0x0016AE8C File Offset: 0x0016908C
			internal void ClearOwner()
			{
				this.Owner = null;
			}

			// Token: 0x170014A2 RID: 5282
			// (get) Token: 0x060056A4 RID: 22180 RVA: 0x0016AE95 File Offset: 0x00169095
			public override string Name
			{
				get
				{
					ComboBox owner = this.Owner;
					if (owner == null)
					{
						return null;
					}
					return owner.AccessibilityObject.Name;
				}
			}
		}

		// Token: 0x0200056B RID: 1387
		[ComVisible(true)]
		internal class ComboBoxAccessibleObject : Control.ControlAccessibleObject
		{
			// Token: 0x060056A5 RID: 22181 RVA: 0x000937C2 File Offset: 0x000919C2
			public ComboBoxAccessibleObject(Control ownerControl) : base(ownerControl)
			{
			}

			// Token: 0x060056A6 RID: 22182 RVA: 0x0016AEAD File Offset: 0x001690AD
			internal override string get_accNameInternal(object childID)
			{
				base.ValidateChildID(ref childID);
				if (childID != null && (int)childID == 1)
				{
					return this.Name;
				}
				return base.get_accNameInternal(childID);
			}

			// Token: 0x060056A7 RID: 22183 RVA: 0x0016AED1 File Offset: 0x001690D1
			internal override string get_accKeyboardShortcutInternal(object childID)
			{
				base.ValidateChildID(ref childID);
				if (childID != null && (int)childID == 1)
				{
					return this.KeyboardShortcut;
				}
				return base.get_accKeyboardShortcutInternal(childID);
			}

			// Token: 0x040037FA RID: 14330
			private const int COMBOBOX_ACC_ITEM_INDEX = 1;
		}

		// Token: 0x0200056C RID: 1388
		[ComVisible(true)]
		internal class ComboBoxExAccessibleObject : ComboBox.ComboBoxAccessibleObject
		{
			// Token: 0x060056A8 RID: 22184 RVA: 0x0016AEF5 File Offset: 0x001690F5
			private void ComboBoxDefaultAction(bool expand)
			{
				if (this.ownerItem.DroppedDown != expand)
				{
					this.ownerItem.DroppedDown = expand;
				}
			}

			// Token: 0x060056A9 RID: 22185 RVA: 0x0016AF11 File Offset: 0x00169111
			public ComboBoxExAccessibleObject(ComboBox ownerControl) : base(ownerControl)
			{
				this.ownerItem = ownerControl;
			}

			// Token: 0x060056AA RID: 22186 RVA: 0x0016AF21 File Offset: 0x00169121
			internal override bool IsIAccessibleExSupported()
			{
				return this.ownerItem != null || base.IsIAccessibleExSupported();
			}

			// Token: 0x060056AB RID: 22187 RVA: 0x0016AF33 File Offset: 0x00169133
			internal override bool IsPatternSupported(int patternId)
			{
				if (patternId == 10005)
				{
					return this.ownerItem.DropDownStyle != ComboBoxStyle.Simple;
				}
				if (patternId == 10002)
				{
					return this.ownerItem.DropDownStyle != ComboBoxStyle.DropDownList || AccessibilityImprovements.Level3;
				}
				return base.IsPatternSupported(patternId);
			}

			// Token: 0x170014A3 RID: 5283
			// (get) Token: 0x060056AC RID: 22188 RVA: 0x0016AF74 File Offset: 0x00169174
			internal override int[] RuntimeId
			{
				get
				{
					if (this.ownerItem != null)
					{
						return new int[]
						{
							42,
							(int)((long)this.ownerItem.Handle),
							this.ownerItem.GetHashCode()
						};
					}
					return base.RuntimeId;
				}
			}

			// Token: 0x060056AD RID: 22189 RVA: 0x0016AFC0 File Offset: 0x001691C0
			internal override object GetPropertyValue(int propertyID)
			{
				if (propertyID == 30005)
				{
					return this.Name;
				}
				if (propertyID == 30028)
				{
					return this.IsPatternSupported(10005);
				}
				if (propertyID != 30043)
				{
					return base.GetPropertyValue(propertyID);
				}
				return this.IsPatternSupported(10002);
			}

			// Token: 0x060056AE RID: 22190 RVA: 0x0016B017 File Offset: 0x00169217
			internal override void Expand()
			{
				this.ComboBoxDefaultAction(true);
			}

			// Token: 0x060056AF RID: 22191 RVA: 0x0016B020 File Offset: 0x00169220
			internal override void Collapse()
			{
				this.ComboBoxDefaultAction(false);
			}

			// Token: 0x170014A4 RID: 5284
			// (get) Token: 0x060056B0 RID: 22192 RVA: 0x0016B029 File Offset: 0x00169229
			internal override UnsafeNativeMethods.ExpandCollapseState ExpandCollapseState
			{
				get
				{
					if (!this.ownerItem.DroppedDown)
					{
						return UnsafeNativeMethods.ExpandCollapseState.Collapsed;
					}
					return UnsafeNativeMethods.ExpandCollapseState.Expanded;
				}
			}

			// Token: 0x040037FB RID: 14331
			private ComboBox ownerItem;
		}

		// Token: 0x0200056D RID: 1389
		[ComVisible(true)]
		internal class ComboBoxItemAccessibleObject : AccessibleObject
		{
			// Token: 0x060056B1 RID: 22193 RVA: 0x0016B03B File Offset: 0x0016923B
			public ComboBoxItemAccessibleObject(ComboBox owningComboBox, object owningItem)
			{
				this._owningComboBox = owningComboBox;
				this._owningItem = owningItem;
				this._systemIAccessible = this._owningComboBox.ChildListAccessibleObject.GetSystemIAccessibleInternal();
			}

			// Token: 0x170014A5 RID: 5285
			// (get) Token: 0x060056B2 RID: 22194 RVA: 0x0016B068 File Offset: 0x00169268
			public override Rectangle Bounds
			{
				get
				{
					int currentIndex = this.GetCurrentIndex();
					IntPtr listHandle = this._owningComboBox.GetListHandle();
					NativeMethods.RECT rect = default(NativeMethods.RECT);
					if ((int)((long)UnsafeNativeMethods.SendMessage(new HandleRef(this, listHandle), 408, currentIndex, ref rect)) == -1)
					{
						return Rectangle.Empty;
					}
					UnsafeNativeMethods.MapWindowPoints(new HandleRef(this, listHandle), NativeMethods.NullHandleRef, ref rect, 2);
					return Rectangle.FromLTRB(rect.left, rect.top, rect.right, rect.bottom);
				}
			}

			// Token: 0x170014A6 RID: 5286
			// (get) Token: 0x060056B3 RID: 22195 RVA: 0x0016B0E5 File Offset: 0x001692E5
			public override string DefaultAction
			{
				get
				{
					return this._systemIAccessible.get_accDefaultAction(this.GetChildId());
				}
			}

			// Token: 0x060056B4 RID: 22196 RVA: 0x0016B100 File Offset: 0x00169300
			internal override UnsafeNativeMethods.IRawElementProviderFragment FragmentNavigate(UnsafeNativeMethods.NavigateDirection direction)
			{
				switch (direction)
				{
				case UnsafeNativeMethods.NavigateDirection.Parent:
					return this._owningComboBox.ChildListAccessibleObject;
				case UnsafeNativeMethods.NavigateDirection.NextSibling:
				{
					if (!this._owningComboBox.IsHandleCreated)
					{
						return null;
					}
					int currentIndex = this.GetCurrentIndex();
					ComboBox.ComboBoxChildListUiaProvider comboBoxChildListUiaProvider = this._owningComboBox.ChildListAccessibleObject as ComboBox.ComboBoxChildListUiaProvider;
					ComboBox.ComboBoxUiaProvider comboBoxUiaProvider = this._owningComboBox.AccessibilityObject as ComboBox.ComboBoxUiaProvider;
					if (currentIndex >= 0 && comboBoxChildListUiaProvider != null && comboBoxUiaProvider != null)
					{
						int count = comboBoxUiaProvider.ItemsAccessibleObjects.Count;
						int num = currentIndex + 1;
						if (num < count)
						{
							return comboBoxUiaProvider.ItemsAccessibleObjects[num];
						}
					}
					break;
				}
				case UnsafeNativeMethods.NavigateDirection.PreviousSibling:
				{
					if (!this._owningComboBox.IsHandleCreated)
					{
						return null;
					}
					int currentIndex = this.GetCurrentIndex();
					ComboBox.ComboBoxChildListUiaProvider comboBoxChildListUiaProvider = this._owningComboBox.ChildListAccessibleObject as ComboBox.ComboBoxChildListUiaProvider;
					ComboBox.ComboBoxUiaProvider comboBoxUiaProvider = this._owningComboBox.AccessibilityObject as ComboBox.ComboBoxUiaProvider;
					if (currentIndex > 0 && comboBoxChildListUiaProvider != null && comboBoxUiaProvider != null)
					{
						int count2 = comboBoxUiaProvider.ItemsAccessibleObjects.Count;
						int num2 = currentIndex - 1;
						if (num2 < count2)
						{
							return comboBoxUiaProvider.ItemsAccessibleObjects[num2];
						}
					}
					break;
				}
				}
				return base.FragmentNavigate(direction);
			}

			// Token: 0x170014A7 RID: 5287
			// (get) Token: 0x060056B5 RID: 22197 RVA: 0x0016B20E File Offset: 0x0016940E
			internal override UnsafeNativeMethods.IRawElementProviderFragmentRoot FragmentRoot
			{
				get
				{
					return this._owningComboBox.AccessibilityObject;
				}
			}

			// Token: 0x060056B6 RID: 22198 RVA: 0x0016B21C File Offset: 0x0016941C
			private int GetCurrentIndex()
			{
				if (!this._owningComboBox.IsHandleCreated)
				{
					return -1;
				}
				ComboBox.ComboBoxUiaProvider comboBoxUiaProvider = this._owningComboBox.AccessibilityObject as ComboBox.ComboBoxUiaProvider;
				if (comboBoxUiaProvider != null)
				{
					return comboBoxUiaProvider.ItemsAccessibleObjects.IndexOf(this);
				}
				return -1;
			}

			// Token: 0x060056B7 RID: 22199 RVA: 0x0016B25A File Offset: 0x0016945A
			internal override int GetChildId()
			{
				return this.GetCurrentIndex() + 1;
			}

			// Token: 0x060056B8 RID: 22200 RVA: 0x0016B264 File Offset: 0x00169464
			internal override object GetPropertyValue(int propertyID)
			{
				if (propertyID <= 30035)
				{
					switch (propertyID)
					{
					case 30000:
						return this.RuntimeId;
					case 30001:
						return this.BoundingRectangle;
					case 30002:
					case 30004:
					case 30006:
					case 30011:
					case 30012:
					case 30014:
					case 30015:
					case 30018:
					case 30020:
					case 30021:
						break;
					case 30003:
						return 50007;
					case 30005:
						return this.Name;
					case 30007:
						return this.KeyboardShortcut ?? string.Empty;
					case 30008:
						return this._owningComboBox.Focused && this._owningComboBox.SelectedIndex == this.GetCurrentIndex();
					case 30009:
						return (this.State & AccessibleStates.Focusable) == AccessibleStates.Focusable;
					case 30010:
						return this._owningComboBox.Enabled;
					case 30013:
						return this.Help ?? string.Empty;
					case 30016:
						return true;
					case 30017:
						return true;
					case 30019:
						return false;
					case 30022:
						return (this.State & AccessibleStates.Offscreen) == AccessibleStates.Offscreen;
					default:
						if (propertyID == 30035)
						{
							return true;
						}
						break;
					}
				}
				else
				{
					if (propertyID == 30036)
					{
						return true;
					}
					if (propertyID == 30079)
					{
						return (this.State & AccessibleStates.Selected) > AccessibleStates.None;
					}
					if (propertyID == 30080)
					{
						return this._owningComboBox.ChildListAccessibleObject;
					}
				}
				return base.GetPropertyValue(propertyID);
			}

			// Token: 0x170014A8 RID: 5288
			// (get) Token: 0x060056B9 RID: 22201 RVA: 0x0016B40F File Offset: 0x0016960F
			public override string Help
			{
				get
				{
					return this._systemIAccessible.get_accHelp(this.GetChildId());
				}
			}

			// Token: 0x060056BA RID: 22202 RVA: 0x0016B427 File Offset: 0x00169627
			internal override bool IsPatternSupported(int patternId)
			{
				return patternId == 10018 || patternId == 10000 || patternId == 10017 || patternId == 10010 || base.IsPatternSupported(patternId);
			}

			// Token: 0x170014A9 RID: 5289
			// (get) Token: 0x060056BB RID: 22203 RVA: 0x0016B452 File Offset: 0x00169652
			// (set) Token: 0x060056BC RID: 22204 RVA: 0x0016B474 File Offset: 0x00169674
			public override string Name
			{
				get
				{
					if (this._owningComboBox != null)
					{
						return this._owningComboBox.GetItemText(this._owningItem);
					}
					return base.Name;
				}
				set
				{
					base.Name = value;
				}
			}

			// Token: 0x170014AA RID: 5290
			// (get) Token: 0x060056BD RID: 22205 RVA: 0x0016B47D File Offset: 0x0016967D
			public override AccessibleRole Role
			{
				get
				{
					return (AccessibleRole)this._systemIAccessible.get_accRole(this.GetChildId());
				}
			}

			// Token: 0x170014AB RID: 5291
			// (get) Token: 0x060056BE RID: 22206 RVA: 0x0016B49C File Offset: 0x0016969C
			internal override int[] RuntimeId
			{
				get
				{
					return new int[]
					{
						42,
						(int)((long)this._owningComboBox.Handle),
						this._owningComboBox.GetListNativeWindowRuntimeIdPart(),
						this._owningItem.GetHashCode(),
						this.GetCurrentIndex()
					};
				}
			}

			// Token: 0x060056BF RID: 22207 RVA: 0x0016B4EF File Offset: 0x001696EF
			internal void SetItemInternal(object newValue)
			{
				this._owningItem = newValue;
			}

			// Token: 0x060056C0 RID: 22208 RVA: 0x0016B4F8 File Offset: 0x001696F8
			internal override void ScrollIntoView()
			{
				if (!this._owningComboBox.IsHandleCreated || !this._owningComboBox.Enabled)
				{
					return;
				}
				if (this._owningComboBox.ChildListAccessibleObject.BoundingRectangle.IntersectsWith(this.Bounds))
				{
					return;
				}
				this._owningComboBox.SendMessage(348, this.GetCurrentIndex(), 0);
			}

			// Token: 0x170014AC RID: 5292
			// (get) Token: 0x060056C1 RID: 22209 RVA: 0x0016B559 File Offset: 0x00169759
			public override AccessibleStates State
			{
				get
				{
					return (AccessibleStates)this._systemIAccessible.get_accState(this.GetChildId());
				}
			}

			// Token: 0x060056C2 RID: 22210 RVA: 0x0013D999 File Offset: 0x0013BB99
			internal override void SetFocus()
			{
				base.RaiseAutomationEvent(20005);
				base.SetFocus();
			}

			// Token: 0x060056C3 RID: 22211 RVA: 0x0016B576 File Offset: 0x00169776
			internal override void SelectItem()
			{
				this._owningComboBox.SelectedIndex = this.GetCurrentIndex();
				SafeNativeMethods.InvalidateRect(new HandleRef(this, this._owningComboBox.GetListHandle()), null, false);
			}

			// Token: 0x060056C4 RID: 22212 RVA: 0x0000F3F2 File Offset: 0x0000D5F2
			internal override void AddToSelection()
			{
				this.SelectItem();
			}

			// Token: 0x060056C5 RID: 22213 RVA: 0x0000704A File Offset: 0x0000524A
			internal override void RemoveFromSelection()
			{
			}

			// Token: 0x170014AD RID: 5293
			// (get) Token: 0x060056C6 RID: 22214 RVA: 0x0016B5A2 File Offset: 0x001697A2
			internal override bool IsItemSelected
			{
				get
				{
					return (this.State & AccessibleStates.Selected) > AccessibleStates.None;
				}
			}

			// Token: 0x170014AE RID: 5294
			// (get) Token: 0x060056C7 RID: 22215 RVA: 0x0016B5AF File Offset: 0x001697AF
			internal override UnsafeNativeMethods.IRawElementProviderSimple ItemSelectionContainer
			{
				get
				{
					return this._owningComboBox.ChildListAccessibleObject;
				}
			}

			// Token: 0x040037FC RID: 14332
			private ComboBox _owningComboBox;

			// Token: 0x040037FD RID: 14333
			private object _owningItem;

			// Token: 0x040037FE RID: 14334
			private IAccessible _systemIAccessible;
		}

		// Token: 0x0200056E RID: 1390
		[ComVisible(true)]
		internal class ComboBoxUiaProvider : ComboBox.ComboBoxExAccessibleObject
		{
			// Token: 0x060056C8 RID: 22216 RVA: 0x0016B5BC File Offset: 0x001697BC
			public ComboBoxUiaProvider(ComboBox owningComboBox) : base(owningComboBox)
			{
				this._owningComboBox = owningComboBox;
			}

			// Token: 0x170014AF RID: 5295
			// (get) Token: 0x060056C9 RID: 22217 RVA: 0x0016B5CC File Offset: 0x001697CC
			internal List<ComboBox.ComboBoxItemAccessibleObject> ItemsAccessibleObjects
			{
				get
				{
					if (this.IsItemsCollectionCreated)
					{
						return this._itemAccessibleObjects;
					}
					this._itemAccessibleObjects = new List<ComboBox.ComboBoxItemAccessibleObject>();
					foreach (object owningItem in this._owningComboBox.Items)
					{
						this._itemAccessibleObjects.Add(new ComboBox.ComboBoxItemAccessibleObject(this._owningComboBox, owningItem));
					}
					return this._itemAccessibleObjects;
				}
			}

			// Token: 0x170014B0 RID: 5296
			// (get) Token: 0x060056CA RID: 22218 RVA: 0x0016B658 File Offset: 0x00169858
			private bool IsItemsCollectionCreated
			{
				get
				{
					return this._itemAccessibleObjects != null;
				}
			}

			// Token: 0x060056CB RID: 22219 RVA: 0x0016B663 File Offset: 0x00169863
			internal void InsertToItemsCollection(int index, object item, int total)
			{
				if (this.IsItemsCollectionCreated && this._itemAccessibleObjects.Count == total - 1)
				{
					this._itemAccessibleObjects.Insert(index, new ComboBox.ComboBoxItemAccessibleObject(this._owningComboBox, item));
				}
			}

			// Token: 0x060056CC RID: 22220 RVA: 0x0016B695 File Offset: 0x00169895
			internal override bool IsPatternSupported(int patternId)
			{
				return patternId == 10018 || base.IsPatternSupported(patternId);
			}

			// Token: 0x170014B1 RID: 5297
			// (get) Token: 0x060056CD RID: 22221 RVA: 0x0016B6A8 File Offset: 0x001698A8
			public ComboBox.ComboBoxChildDropDownButtonUiaProvider DropDownButtonUiaProvider
			{
				get
				{
					if (this._dropDownButtonUiaProvider == null && this._owningComboBox.IsHandleCreated)
					{
						this._dropDownButtonUiaProvider = new ComboBox.ComboBoxChildDropDownButtonUiaProvider(this._owningComboBox, this._owningComboBox.Handle);
					}
					return this._dropDownButtonUiaProvider;
				}
			}

			// Token: 0x060056CE RID: 22222 RVA: 0x0016B6E4 File Offset: 0x001698E4
			internal override UnsafeNativeMethods.IRawElementProviderFragment FragmentNavigate(UnsafeNativeMethods.NavigateDirection direction)
			{
				if (direction == UnsafeNativeMethods.NavigateDirection.FirstChild)
				{
					return this.GetChildFragment(0);
				}
				if (direction == UnsafeNativeMethods.NavigateDirection.LastChild)
				{
					int childFragmentCount = this.GetChildFragmentCount();
					if (childFragmentCount > 0)
					{
						return this.GetChildFragment(childFragmentCount - 1);
					}
				}
				return base.FragmentNavigate(direction);
			}

			// Token: 0x170014B2 RID: 5298
			// (get) Token: 0x060056CF RID: 22223 RVA: 0x0016B720 File Offset: 0x00169920
			internal override UnsafeNativeMethods.IRawElementProviderFragmentRoot FragmentRoot
			{
				get
				{
					ToolStripControlHost toolStripControlHost = base.Owner.ToolStripControlHost;
					ToolStrip toolStrip = (toolStripControlHost != null) ? toolStripControlHost.Owner : null;
					if (toolStrip != null && toolStrip.IsHandleCreated)
					{
						return toolStrip.AccessibilityObject;
					}
					return this;
				}
			}

			// Token: 0x060056D0 RID: 22224 RVA: 0x0016B758 File Offset: 0x00169958
			internal override UnsafeNativeMethods.IRawElementProviderSimple GetOverrideProviderForHwnd(IntPtr hwnd)
			{
				if (hwnd == this._owningComboBox.childEdit.Handle)
				{
					return this._owningComboBox.ChildEditAccessibleObject;
				}
				if (hwnd == this._owningComboBox.childListBox.Handle || hwnd == this._owningComboBox.dropDownHandle)
				{
					return this._owningComboBox.ChildListAccessibleObject;
				}
				return null;
			}

			// Token: 0x060056D1 RID: 22225 RVA: 0x0016B7C1 File Offset: 0x001699C1
			internal AccessibleObject GetChildFragment(int index)
			{
				if (this._owningComboBox.DropDownStyle == ComboBoxStyle.DropDownList)
				{
					if (index == 0)
					{
						return this._owningComboBox.ChildTextAccessibleObject;
					}
					index--;
				}
				if (index == 0 && this._owningComboBox.DropDownStyle != ComboBoxStyle.Simple)
				{
					return this.DropDownButtonUiaProvider;
				}
				return null;
			}

			// Token: 0x060056D2 RID: 22226 RVA: 0x0016B800 File Offset: 0x00169A00
			internal int GetChildFragmentCount()
			{
				int num = 0;
				if (this._owningComboBox.DropDownStyle == ComboBoxStyle.DropDownList)
				{
					num++;
				}
				if (this._owningComboBox.DropDownStyle != ComboBoxStyle.Simple)
				{
					num++;
				}
				return num;
			}

			// Token: 0x060056D3 RID: 22227 RVA: 0x0016B834 File Offset: 0x00169A34
			internal override object GetPropertyValue(int propertyID)
			{
				if (propertyID == 30003)
				{
					return 50003;
				}
				if (propertyID == 30008)
				{
					return this._owningComboBox.Focused;
				}
				if (propertyID != 30020)
				{
					return base.GetPropertyValue(propertyID);
				}
				return this._owningComboBox.Handle;
			}

			// Token: 0x060056D4 RID: 22228 RVA: 0x0016B88F File Offset: 0x00169A8F
			internal void RemoveFromItemsCollection(int index, int total)
			{
				if (this.IsItemsCollectionCreated && this._itemAccessibleObjects.Count == total + 1)
				{
					this._itemAccessibleObjects.RemoveAt(index);
				}
			}

			// Token: 0x060056D5 RID: 22229 RVA: 0x0016B8B5 File Offset: 0x00169AB5
			internal void ResetListItemAccessibleObjects()
			{
				List<ComboBox.ComboBoxItemAccessibleObject> itemAccessibleObjects = this._itemAccessibleObjects;
				if (itemAccessibleObjects != null)
				{
					itemAccessibleObjects.Clear();
				}
				this._itemAccessibleObjects = null;
			}

			// Token: 0x060056D6 RID: 22230 RVA: 0x0016B8D0 File Offset: 0x00169AD0
			internal void SetComboBoxItemFocus()
			{
				int selectedIndex = this._owningComboBox.SelectedIndex;
				if (selectedIndex < 0 || selectedIndex >= this.ItemsAccessibleObjects.Count)
				{
					return;
				}
				this.ItemsAccessibleObjects[selectedIndex].SetFocus();
			}

			// Token: 0x060056D7 RID: 22231 RVA: 0x0016B910 File Offset: 0x00169B10
			internal void SetComboBoxItemSelection()
			{
				int selectedIndex = this._owningComboBox.SelectedIndex;
				if (selectedIndex < 0 || selectedIndex >= this.ItemsAccessibleObjects.Count)
				{
					return;
				}
				this.ItemsAccessibleObjects[selectedIndex].RaiseAutomationEvent(20012);
			}

			// Token: 0x060056D8 RID: 22232 RVA: 0x0016B953 File Offset: 0x00169B53
			internal void SetItemInternal(int index, object value, int total)
			{
				if (this.IsItemsCollectionCreated && this._itemAccessibleObjects.Count == total)
				{
					this._itemAccessibleObjects[index].SetItemInternal(value);
				}
			}

			// Token: 0x060056D9 RID: 22233 RVA: 0x0016B97D File Offset: 0x00169B7D
			internal override void SetFocus()
			{
				base.SetFocus();
				base.RaiseAutomationEvent(20005);
			}

			// Token: 0x040037FF RID: 14335
			private ComboBox.ComboBoxChildDropDownButtonUiaProvider _dropDownButtonUiaProvider;

			// Token: 0x04003800 RID: 14336
			private List<ComboBox.ComboBoxItemAccessibleObject> _itemAccessibleObjects;

			// Token: 0x04003801 RID: 14337
			private ComboBox _owningComboBox;
		}

		// Token: 0x0200056F RID: 1391
		[ComVisible(true)]
		internal class ComboBoxChildEditUiaProvider : ComboBox.ChildAccessibleObject
		{
			// Token: 0x060056DA RID: 22234 RVA: 0x0016B991 File Offset: 0x00169B91
			public ComboBoxChildEditUiaProvider(ComboBox owner, IntPtr childEditControlhandle) : base(owner, childEditControlhandle)
			{
				this._handle = childEditControlhandle;
			}

			// Token: 0x060056DB RID: 22235 RVA: 0x0016B9A4 File Offset: 0x00169BA4
			internal override UnsafeNativeMethods.IRawElementProviderFragment FragmentNavigate(UnsafeNativeMethods.NavigateDirection direction)
			{
				if (base.Owner == null)
				{
					return null;
				}
				switch (direction)
				{
				case UnsafeNativeMethods.NavigateDirection.Parent:
					return base.Owner.AccessibilityObject;
				case UnsafeNativeMethods.NavigateDirection.NextSibling:
				{
					if (base.Owner.DropDownStyle == ComboBoxStyle.Simple)
					{
						return null;
					}
					ComboBox.ComboBoxUiaProvider comboBoxUiaProvider = base.Owner.AccessibilityObject as ComboBox.ComboBoxUiaProvider;
					if (comboBoxUiaProvider != null)
					{
						int childFragmentCount = comboBoxUiaProvider.GetChildFragmentCount();
						if (childFragmentCount > 1)
						{
							return comboBoxUiaProvider.GetChildFragment(childFragmentCount - 1);
						}
					}
					return null;
				}
				case UnsafeNativeMethods.NavigateDirection.PreviousSibling:
				{
					ComboBox.ComboBoxUiaProvider comboBoxUiaProvider = base.Owner.AccessibilityObject as ComboBox.ComboBoxUiaProvider;
					if (comboBoxUiaProvider != null)
					{
						AccessibleObject childFragment = comboBoxUiaProvider.GetChildFragment(0);
						if (this.RuntimeId != childFragment.RuntimeId)
						{
							return childFragment;
						}
					}
					return null;
				}
				default:
					return base.FragmentNavigate(direction);
				}
			}

			// Token: 0x170014B3 RID: 5299
			// (get) Token: 0x060056DC RID: 22236 RVA: 0x0016BA4A File Offset: 0x00169C4A
			internal override UnsafeNativeMethods.IRawElementProviderFragmentRoot FragmentRoot
			{
				get
				{
					ComboBox owner = base.Owner;
					if (owner == null)
					{
						return null;
					}
					return owner.AccessibilityObject;
				}
			}

			// Token: 0x060056DD RID: 22237 RVA: 0x0016BA60 File Offset: 0x00169C60
			internal override object GetPropertyValue(int propertyID)
			{
				switch (propertyID)
				{
				case 30000:
					return this.RuntimeId;
				case 30001:
					return this.Bounds;
				case 30003:
					return 50004;
				case 30005:
					return this.Name;
				case 30007:
					return string.Empty;
				case 30008:
				{
					ComboBox owner = base.Owner;
					return (owner != null) ? new bool?(owner.Focused) : null;
				}
				case 30009:
					return (this.State & AccessibleStates.Focusable) == AccessibleStates.Focusable;
				case 30010:
				{
					ComboBox owner2 = base.Owner;
					return (owner2 != null) ? new bool?(owner2.Enabled) : null;
				}
				case 30011:
					return "1001";
				case 30013:
					return this.Help ?? string.Empty;
				case 30019:
					return false;
				case 30020:
					return this._handle;
				case 30022:
					return false;
				}
				return base.GetPropertyValue(propertyID);
			}

			// Token: 0x170014B4 RID: 5300
			// (get) Token: 0x060056DE RID: 22238 RVA: 0x0016BBA0 File Offset: 0x00169DA0
			internal override UnsafeNativeMethods.IRawElementProviderSimple HostRawElementProvider
			{
				get
				{
					if (AccessibilityImprovements.Level3)
					{
						UnsafeNativeMethods.IRawElementProviderSimple result;
						UnsafeNativeMethods.UiaHostProviderFromHwnd(new HandleRef(this, this._handle), out result);
						return result;
					}
					return base.HostRawElementProvider;
				}
			}

			// Token: 0x060056DF RID: 22239 RVA: 0x0000E244 File Offset: 0x0000C444
			internal override bool IsIAccessibleExSupported()
			{
				return true;
			}

			// Token: 0x170014B5 RID: 5301
			// (get) Token: 0x060056E0 RID: 22240 RVA: 0x0000E244 File Offset: 0x0000C444
			internal override int ProviderOptions
			{
				get
				{
					return 1;
				}
			}

			// Token: 0x170014B6 RID: 5302
			// (get) Token: 0x060056E1 RID: 22241 RVA: 0x0016BBD0 File Offset: 0x00169DD0
			internal override int[] RuntimeId
			{
				get
				{
					return new int[]
					{
						42,
						this.GetHashCode()
					};
				}
			}

			// Token: 0x04003802 RID: 14338
			private const string COMBO_BOX_EDIT_AUTOMATION_ID = "1001";

			// Token: 0x04003803 RID: 14339
			private IntPtr _handle;
		}

		// Token: 0x02000570 RID: 1392
		[ComVisible(true)]
		internal class ComboBoxChildListUiaProvider : ComboBox.ChildAccessibleObject
		{
			// Token: 0x060056E2 RID: 22242 RVA: 0x0016BBF3 File Offset: 0x00169DF3
			public ComboBoxChildListUiaProvider(ComboBox owner, IntPtr childListControlhandle) : base(owner, childListControlhandle)
			{
				this._childListControlhandle = childListControlhandle;
			}

			// Token: 0x060056E3 RID: 22243 RVA: 0x0016BC04 File Offset: 0x00169E04
			internal override UnsafeNativeMethods.IRawElementProviderFragment ElementProviderFromPoint(double x, double y)
			{
				if (AccessibilityImprovements.Level3)
				{
					IAccessible systemIAccessibleInternal = base.GetSystemIAccessibleInternal();
					if (systemIAccessibleInternal != null)
					{
						object obj = systemIAccessibleInternal.accHitTest((int)x, (int)y);
						if (obj is int)
						{
							int num = (int)obj;
							return this.GetChildFragment(num - 1);
						}
						return null;
					}
				}
				return base.ElementProviderFromPoint(x, y);
			}

			// Token: 0x060056E4 RID: 22244 RVA: 0x0016BC50 File Offset: 0x00169E50
			internal override UnsafeNativeMethods.IRawElementProviderFragment FragmentNavigate(UnsafeNativeMethods.NavigateDirection direction)
			{
				if (direction == UnsafeNativeMethods.NavigateDirection.FirstChild)
				{
					return this.GetChildFragment(0);
				}
				if (direction != UnsafeNativeMethods.NavigateDirection.LastChild)
				{
					return base.FragmentNavigate(direction);
				}
				int childFragmentCount = this.GetChildFragmentCount();
				if (childFragmentCount > 0)
				{
					return this.GetChildFragment(childFragmentCount - 1);
				}
				return null;
			}

			// Token: 0x170014B7 RID: 5303
			// (get) Token: 0x060056E5 RID: 22245 RVA: 0x0016BA4A File Offset: 0x00169C4A
			internal override UnsafeNativeMethods.IRawElementProviderFragmentRoot FragmentRoot
			{
				get
				{
					ComboBox owner = base.Owner;
					if (owner == null)
					{
						return null;
					}
					return owner.AccessibilityObject;
				}
			}

			// Token: 0x060056E6 RID: 22246 RVA: 0x0016BC90 File Offset: 0x00169E90
			public AccessibleObject GetChildFragment(int index)
			{
				if (base.Owner == null || !base.Owner.IsHandleCreated)
				{
					return null;
				}
				ComboBox.ComboBoxUiaProvider comboBoxUiaProvider = base.Owner.AccessibilityObject as ComboBox.ComboBoxUiaProvider;
				if (index < 0 || index >= base.Owner.Items.Count || comboBoxUiaProvider == null || index >= comboBoxUiaProvider.ItemsAccessibleObjects.Count)
				{
					return null;
				}
				return comboBoxUiaProvider.ItemsAccessibleObjects[index];
			}

			// Token: 0x060056E7 RID: 22247 RVA: 0x0016BCFB File Offset: 0x00169EFB
			public int GetChildFragmentCount()
			{
				if (base.Owner == null)
				{
					return 0;
				}
				return base.Owner.Items.Count;
			}

			// Token: 0x060056E8 RID: 22248 RVA: 0x0016BD18 File Offset: 0x00169F18
			internal override object GetPropertyValue(int propertyID)
			{
				if (propertyID <= 30037)
				{
					switch (propertyID)
					{
					case 30000:
						return this.RuntimeId;
					case 30001:
						return this.Bounds;
					case 30002:
					case 30004:
					case 30006:
					case 30012:
					case 30014:
					case 30015:
					case 30016:
					case 30017:
					case 30018:
					case 30021:
						break;
					case 30003:
						return 50008;
					case 30005:
						return this.Name;
					case 30007:
						return string.Empty;
					case 30008:
						return false;
					case 30009:
						return (this.State & AccessibleStates.Focusable) == AccessibleStates.Focusable;
					case 30010:
					{
						ComboBox owner = base.Owner;
						return (owner != null) ? new bool?(owner.Enabled) : null;
					}
					case 30011:
						return "1000";
					case 30013:
						return this.Help ?? string.Empty;
					case 30019:
						return false;
					case 30020:
						return this._childListControlhandle;
					case 30022:
						return false;
					default:
						if (propertyID == 30037)
						{
							return true;
						}
						break;
					}
				}
				else
				{
					if (propertyID == 30060)
					{
						return this.CanSelectMultiple;
					}
					if (propertyID == 30061)
					{
						return this.IsSelectionRequired;
					}
				}
				return base.GetPropertyValue(propertyID);
			}

			// Token: 0x060056E9 RID: 22249 RVA: 0x000E90F0 File Offset: 0x000E72F0
			internal override UnsafeNativeMethods.IRawElementProviderFragment GetFocus()
			{
				return this.GetFocused();
			}

			// Token: 0x060056EA RID: 22250 RVA: 0x0016BE88 File Offset: 0x0016A088
			public override AccessibleObject GetFocused()
			{
				if (base.Owner == null)
				{
					return null;
				}
				int selectedIndex = base.Owner.SelectedIndex;
				return this.GetChildFragment(selectedIndex);
			}

			// Token: 0x060056EB RID: 22251 RVA: 0x0016BEB4 File Offset: 0x0016A0B4
			internal override UnsafeNativeMethods.IRawElementProviderSimple[] GetSelection()
			{
				if (base.Owner == null)
				{
					return null;
				}
				int selectedIndex = base.Owner.SelectedIndex;
				AccessibleObject childFragment = this.GetChildFragment(selectedIndex);
				if (childFragment != null)
				{
					return new UnsafeNativeMethods.IRawElementProviderSimple[]
					{
						childFragment
					};
				}
				return new UnsafeNativeMethods.IRawElementProviderSimple[0];
			}

			// Token: 0x170014B8 RID: 5304
			// (get) Token: 0x060056EC RID: 22252 RVA: 0x0000E0D4 File Offset: 0x0000C2D4
			internal override bool CanSelectMultiple
			{
				get
				{
					return false;
				}
			}

			// Token: 0x170014B9 RID: 5305
			// (get) Token: 0x060056ED RID: 22253 RVA: 0x0000E244 File Offset: 0x0000C444
			internal override bool IsSelectionRequired
			{
				get
				{
					return true;
				}
			}

			// Token: 0x060056EE RID: 22254 RVA: 0x0016BEF3 File Offset: 0x0016A0F3
			internal override bool IsPatternSupported(int patternId)
			{
				return patternId == 10018 || patternId == 10001 || base.IsPatternSupported(patternId);
			}

			// Token: 0x170014BA RID: 5306
			// (get) Token: 0x060056EF RID: 22255 RVA: 0x0016BF10 File Offset: 0x0016A110
			internal override UnsafeNativeMethods.IRawElementProviderSimple HostRawElementProvider
			{
				get
				{
					if (AccessibilityImprovements.Level3)
					{
						UnsafeNativeMethods.IRawElementProviderSimple result;
						UnsafeNativeMethods.UiaHostProviderFromHwnd(new HandleRef(this, this._childListControlhandle), out result);
						return result;
					}
					return base.HostRawElementProvider;
				}
			}

			// Token: 0x170014BB RID: 5307
			// (get) Token: 0x060056F0 RID: 22256 RVA: 0x0016BF40 File Offset: 0x0016A140
			internal override int[] RuntimeId
			{
				get
				{
					if (base.Owner == null)
					{
						return new int[0];
					}
					return new int[]
					{
						42,
						(int)((long)base.Owner.Handle),
						base.Owner.GetListNativeWindowRuntimeIdPart()
					};
				}
			}

			// Token: 0x170014BC RID: 5308
			// (get) Token: 0x060056F1 RID: 22257 RVA: 0x0016BF8C File Offset: 0x0016A18C
			public override AccessibleStates State
			{
				get
				{
					if (base.Owner == null)
					{
						return AccessibleStates.None;
					}
					AccessibleStates accessibleStates = AccessibleStates.Focusable;
					if (base.Owner.Focused)
					{
						accessibleStates |= AccessibleStates.Focused;
					}
					return accessibleStates;
				}
			}

			// Token: 0x04003804 RID: 14340
			private const string COMBO_BOX_LIST_AUTOMATION_ID = "1000";

			// Token: 0x04003805 RID: 14341
			private IntPtr _childListControlhandle;
		}

		// Token: 0x02000571 RID: 1393
		[ComVisible(true)]
		internal class ComboBoxChildTextUiaProvider : AccessibleObject
		{
			// Token: 0x060056F2 RID: 22258 RVA: 0x0016BFBB File Offset: 0x0016A1BB
			public ComboBoxChildTextUiaProvider(ComboBox owner)
			{
				this._owner = owner;
			}

			// Token: 0x170014BD RID: 5309
			// (get) Token: 0x060056F3 RID: 22259 RVA: 0x0016BFCA File Offset: 0x0016A1CA
			public override Rectangle Bounds
			{
				get
				{
					return this._owner.AccessibilityObject.Bounds;
				}
			}

			// Token: 0x060056F4 RID: 22260 RVA: 0x0000E244 File Offset: 0x0000C444
			internal override int GetChildId()
			{
				return 1;
			}

			// Token: 0x170014BE RID: 5310
			// (get) Token: 0x060056F5 RID: 22261 RVA: 0x0016BFDC File Offset: 0x0016A1DC
			// (set) Token: 0x060056F6 RID: 22262 RVA: 0x0000704A File Offset: 0x0000524A
			public override string Name
			{
				get
				{
					return this._owner.AccessibilityObject.Name ?? string.Empty;
				}
				set
				{
				}
			}

			// Token: 0x060056F7 RID: 22263 RVA: 0x0016BFF8 File Offset: 0x0016A1F8
			internal override UnsafeNativeMethods.IRawElementProviderFragment FragmentNavigate(UnsafeNativeMethods.NavigateDirection direction)
			{
				switch (direction)
				{
				case UnsafeNativeMethods.NavigateDirection.Parent:
					return this._owner.AccessibilityObject;
				case UnsafeNativeMethods.NavigateDirection.NextSibling:
				{
					ComboBox.ComboBoxUiaProvider comboBoxUiaProvider = this._owner.AccessibilityObject as ComboBox.ComboBoxUiaProvider;
					if (comboBoxUiaProvider != null)
					{
						int childFragmentCount = comboBoxUiaProvider.GetChildFragmentCount();
						if (childFragmentCount > 1)
						{
							return comboBoxUiaProvider.GetChildFragment(childFragmentCount - 1);
						}
					}
					return null;
				}
				case UnsafeNativeMethods.NavigateDirection.PreviousSibling:
				{
					ComboBox.ComboBoxUiaProvider comboBoxUiaProvider = this._owner.AccessibilityObject as ComboBox.ComboBoxUiaProvider;
					if (comboBoxUiaProvider != null)
					{
						AccessibleObject childFragment = comboBoxUiaProvider.GetChildFragment(0);
						if (this.RuntimeId != childFragment.RuntimeId)
						{
							return childFragment;
						}
					}
					return null;
				}
				default:
					return base.FragmentNavigate(direction);
				}
			}

			// Token: 0x170014BF RID: 5311
			// (get) Token: 0x060056F8 RID: 22264 RVA: 0x0016C085 File Offset: 0x0016A285
			internal override UnsafeNativeMethods.IRawElementProviderFragmentRoot FragmentRoot
			{
				get
				{
					return this._owner.AccessibilityObject;
				}
			}

			// Token: 0x060056F9 RID: 22265 RVA: 0x0016C094 File Offset: 0x0016A294
			internal override object GetPropertyValue(int propertyID)
			{
				switch (propertyID)
				{
				case 30000:
					return this.RuntimeId;
				case 30001:
					return this.Bounds;
				case 30002:
				case 30004:
				case 30006:
				case 30011:
				case 30012:
					break;
				case 30003:
					return 50020;
				case 30005:
					return this.Name;
				case 30007:
					return string.Empty;
				case 30008:
					return this._owner.Focused;
				case 30009:
					return (this.State & AccessibleStates.Focusable) == AccessibleStates.Focusable;
				case 30010:
					return this._owner.Enabled;
				case 30013:
					return this.Help ?? string.Empty;
				default:
					if (propertyID == 30019 || propertyID == 30022)
					{
						return false;
					}
					break;
				}
				return base.GetPropertyValue(propertyID);
			}

			// Token: 0x170014C0 RID: 5312
			// (get) Token: 0x060056FA RID: 22266 RVA: 0x0016C180 File Offset: 0x0016A380
			internal override int[] RuntimeId
			{
				get
				{
					return new int[]
					{
						42,
						(int)((long)this._owner.Handle),
						this._owner.GetHashCode(),
						this.GetHashCode(),
						this.GetChildId()
					};
				}
			}

			// Token: 0x170014C1 RID: 5313
			// (get) Token: 0x060056FB RID: 22267 RVA: 0x0016C1D0 File Offset: 0x0016A3D0
			public override AccessibleStates State
			{
				get
				{
					AccessibleStates accessibleStates = AccessibleStates.Focusable;
					if (this._owner.Focused)
					{
						accessibleStates |= AccessibleStates.Focused;
					}
					return accessibleStates;
				}
			}

			// Token: 0x04003806 RID: 14342
			private const int COMBOBOX_TEXT_ACC_ITEM_INDEX = 1;

			// Token: 0x04003807 RID: 14343
			private ComboBox _owner;
		}

		// Token: 0x02000572 RID: 1394
		[ComVisible(true)]
		internal class ComboBoxChildDropDownButtonUiaProvider : AccessibleObject
		{
			// Token: 0x060056FC RID: 22268 RVA: 0x0016C1F5 File Offset: 0x0016A3F5
			public ComboBoxChildDropDownButtonUiaProvider(ComboBox owner, IntPtr comboBoxControlhandle)
			{
				this._owner = owner;
				base.UseStdAccessibleObjects(comboBoxControlhandle);
			}

			// Token: 0x170014C2 RID: 5314
			// (get) Token: 0x060056FD RID: 22269 RVA: 0x0016C20B File Offset: 0x0016A40B
			// (set) Token: 0x060056FE RID: 22270 RVA: 0x0016C22C File Offset: 0x0016A42C
			public override string Name
			{
				get
				{
					return SR.GetString(this._owner.DroppedDown ? "CloseCaption" : "PropertyGridDropDownButtonComboBoxAccessibleName");
				}
				set
				{
					IAccessible systemIAccessibleInternal = base.GetSystemIAccessibleInternal();
					systemIAccessibleInternal.set_accName(2, value);
				}
			}

			// Token: 0x170014C3 RID: 5315
			// (get) Token: 0x060056FF RID: 22271 RVA: 0x0016C250 File Offset: 0x0016A450
			public override Rectangle Bounds
			{
				get
				{
					IAccessible systemIAccessibleInternal = base.GetSystemIAccessibleInternal();
					int x;
					int y;
					int width;
					int height;
					systemIAccessibleInternal.accLocation(out x, out y, out width, out height, 2);
					return new Rectangle(x, y, width, height);
				}
			}

			// Token: 0x170014C4 RID: 5316
			// (get) Token: 0x06005700 RID: 22272 RVA: 0x0016C284 File Offset: 0x0016A484
			public override string DefaultAction
			{
				get
				{
					IAccessible systemIAccessibleInternal = base.GetSystemIAccessibleInternal();
					return systemIAccessibleInternal.get_accDefaultAction(2);
				}
			}

			// Token: 0x06005701 RID: 22273 RVA: 0x0016C2A4 File Offset: 0x0016A4A4
			internal override UnsafeNativeMethods.IRawElementProviderFragment FragmentNavigate(UnsafeNativeMethods.NavigateDirection direction)
			{
				if (direction == UnsafeNativeMethods.NavigateDirection.Parent)
				{
					return this._owner.AccessibilityObject;
				}
				if (direction == UnsafeNativeMethods.NavigateDirection.PreviousSibling)
				{
					ComboBox.ComboBoxUiaProvider comboBoxUiaProvider = this._owner.AccessibilityObject as ComboBox.ComboBoxUiaProvider;
					if (comboBoxUiaProvider != null)
					{
						int childFragmentCount = comboBoxUiaProvider.GetChildFragmentCount();
						if (childFragmentCount > 1)
						{
							return comboBoxUiaProvider.GetChildFragment(childFragmentCount - 1);
						}
					}
					return null;
				}
				return base.FragmentNavigate(direction);
			}

			// Token: 0x170014C5 RID: 5317
			// (get) Token: 0x06005702 RID: 22274 RVA: 0x0016C2F6 File Offset: 0x0016A4F6
			internal override UnsafeNativeMethods.IRawElementProviderFragmentRoot FragmentRoot
			{
				get
				{
					return this._owner.AccessibilityObject;
				}
			}

			// Token: 0x06005703 RID: 22275 RVA: 0x0000E241 File Offset: 0x0000C441
			internal override int GetChildId()
			{
				return 2;
			}

			// Token: 0x06005704 RID: 22276 RVA: 0x0016C304 File Offset: 0x0016A504
			internal override object GetPropertyValue(int propertyID)
			{
				switch (propertyID)
				{
				case 30000:
					return this.RuntimeId;
				case 30001:
					return this.BoundingRectangle;
				case 30002:
				case 30004:
				case 30006:
				case 30011:
				case 30012:
					break;
				case 30003:
					return 50000;
				case 30005:
					return this.Name;
				case 30007:
					return this.KeyboardShortcut;
				case 30008:
					return this._owner.Focused;
				case 30009:
					return (this.State & AccessibleStates.Focusable) == AccessibleStates.Focusable;
				case 30010:
					return this._owner.Enabled;
				case 30013:
					return this.Help ?? string.Empty;
				default:
					if (propertyID == 30019)
					{
						return false;
					}
					if (propertyID == 30022)
					{
						return (this.State & AccessibleStates.Offscreen) == AccessibleStates.Offscreen;
					}
					break;
				}
				return base.GetPropertyValue(propertyID);
			}

			// Token: 0x170014C6 RID: 5318
			// (get) Token: 0x06005705 RID: 22277 RVA: 0x0016C410 File Offset: 0x0016A610
			public override string Help
			{
				get
				{
					IAccessible systemIAccessibleInternal = base.GetSystemIAccessibleInternal();
					return systemIAccessibleInternal.get_accHelp(2);
				}
			}

			// Token: 0x170014C7 RID: 5319
			// (get) Token: 0x06005706 RID: 22278 RVA: 0x0016C430 File Offset: 0x0016A630
			public override string KeyboardShortcut
			{
				get
				{
					IAccessible systemIAccessibleInternal = base.GetSystemIAccessibleInternal();
					return systemIAccessibleInternal.get_accKeyboardShortcut(2);
				}
			}

			// Token: 0x06005707 RID: 22279 RVA: 0x0016C450 File Offset: 0x0016A650
			internal override bool IsPatternSupported(int patternId)
			{
				return patternId == 10018 || patternId == 10000 || base.IsPatternSupported(patternId);
			}

			// Token: 0x170014C8 RID: 5320
			// (get) Token: 0x06005708 RID: 22280 RVA: 0x0016C46C File Offset: 0x0016A66C
			public override AccessibleRole Role
			{
				get
				{
					IAccessible systemIAccessibleInternal = base.GetSystemIAccessibleInternal();
					return (AccessibleRole)systemIAccessibleInternal.get_accRole(2);
				}
			}

			// Token: 0x170014C9 RID: 5321
			// (get) Token: 0x06005709 RID: 22281 RVA: 0x0016C494 File Offset: 0x0016A694
			internal override int[] RuntimeId
			{
				get
				{
					return new int[]
					{
						42,
						(int)((long)this._owner.Handle),
						this._owner.GetHashCode(),
						61453,
						2
					};
				}
			}

			// Token: 0x170014CA RID: 5322
			// (get) Token: 0x0600570A RID: 22282 RVA: 0x0016C4DC File Offset: 0x0016A6DC
			public override AccessibleStates State
			{
				get
				{
					IAccessible systemIAccessibleInternal = base.GetSystemIAccessibleInternal();
					return (AccessibleStates)systemIAccessibleInternal.get_accState(2);
				}
			}

			// Token: 0x04003808 RID: 14344
			private const int COMBOBOX_DROPDOWN_BUTTON_ACC_ITEM_INDEX = 2;

			// Token: 0x04003809 RID: 14345
			private ComboBox _owner;
		}

		// Token: 0x02000573 RID: 1395
		private sealed class ACNativeWindow : NativeWindow
		{
			// Token: 0x0600570B RID: 22283 RVA: 0x0016C501 File Offset: 0x0016A701
			internal ACNativeWindow(IntPtr acHandle)
			{
				base.AssignHandle(acHandle);
				ComboBox.ACNativeWindow.ACWindows.Add(acHandle, this);
				UnsafeNativeMethods.EnumChildWindows(new HandleRef(this, acHandle), new NativeMethods.EnumChildrenCallback(ComboBox.ACNativeWindow.RegisterACWindowRecursive), NativeMethods.NullHandleRef);
			}

			// Token: 0x0600570C RID: 22284 RVA: 0x0016C540 File Offset: 0x0016A740
			private static bool RegisterACWindowRecursive(IntPtr handle, IntPtr lparam)
			{
				if (!ComboBox.ACNativeWindow.ACWindows.ContainsKey(handle))
				{
					ComboBox.ACNativeWindow acnativeWindow = new ComboBox.ACNativeWindow(handle);
				}
				return true;
			}

			// Token: 0x170014CB RID: 5323
			// (get) Token: 0x0600570D RID: 22285 RVA: 0x0016C567 File Offset: 0x0016A767
			internal bool Visible
			{
				get
				{
					return SafeNativeMethods.IsWindowVisible(new HandleRef(this, base.Handle));
				}
			}

			// Token: 0x170014CC RID: 5324
			// (get) Token: 0x0600570E RID: 22286 RVA: 0x0016C57C File Offset: 0x0016A77C
			internal static bool AutoCompleteActive
			{
				get
				{
					if (ComboBox.ACNativeWindow.inWndProcCnt > 0)
					{
						return true;
					}
					foreach (object obj in ComboBox.ACNativeWindow.ACWindows.Values)
					{
						ComboBox.ACNativeWindow acnativeWindow = obj as ComboBox.ACNativeWindow;
						if (acnativeWindow != null && acnativeWindow.Visible)
						{
							return true;
						}
					}
					return false;
				}
			}

			// Token: 0x0600570F RID: 22287 RVA: 0x0016C5F4 File Offset: 0x0016A7F4
			protected override void WndProc(ref Message m)
			{
				ComboBox.ACNativeWindow.inWndProcCnt++;
				try
				{
					base.WndProc(ref m);
				}
				finally
				{
					ComboBox.ACNativeWindow.inWndProcCnt--;
				}
				if (m.Msg == 130)
				{
					ComboBox.ACNativeWindow.ACWindows.Remove(base.Handle);
				}
			}

			// Token: 0x06005710 RID: 22288 RVA: 0x0016C658 File Offset: 0x0016A858
			internal static void RegisterACWindow(IntPtr acHandle, bool subclass)
			{
				if (subclass && ComboBox.ACNativeWindow.ACWindows.ContainsKey(acHandle) && ComboBox.ACNativeWindow.ACWindows[acHandle] == null)
				{
					ComboBox.ACNativeWindow.ACWindows.Remove(acHandle);
				}
				if (!ComboBox.ACNativeWindow.ACWindows.ContainsKey(acHandle))
				{
					if (subclass)
					{
						ComboBox.ACNativeWindow acnativeWindow = new ComboBox.ACNativeWindow(acHandle);
						return;
					}
					ComboBox.ACNativeWindow.ACWindows.Add(acHandle, null);
				}
			}

			// Token: 0x06005711 RID: 22289 RVA: 0x0016C6CC File Offset: 0x0016A8CC
			internal static void ClearNullACWindows()
			{
				ArrayList arrayList = new ArrayList();
				foreach (object obj in ComboBox.ACNativeWindow.ACWindows)
				{
					DictionaryEntry dictionaryEntry = (DictionaryEntry)obj;
					if (dictionaryEntry.Value == null)
					{
						arrayList.Add(dictionaryEntry.Key);
					}
				}
				foreach (object obj2 in arrayList)
				{
					IntPtr intPtr = (IntPtr)obj2;
					ComboBox.ACNativeWindow.ACWindows.Remove(intPtr);
				}
			}

			// Token: 0x0400380A RID: 14346
			internal static int inWndProcCnt;

			// Token: 0x0400380B RID: 14347
			private static Hashtable ACWindows = new Hashtable();
		}

		// Token: 0x02000574 RID: 1396
		private class AutoCompleteDropDownFinder
		{
			// Token: 0x06005713 RID: 22291 RVA: 0x0016C798 File Offset: 0x0016A998
			internal void FindDropDowns()
			{
				this.FindDropDowns(true);
			}

			// Token: 0x06005714 RID: 22292 RVA: 0x0016C7A1 File Offset: 0x0016A9A1
			internal void FindDropDowns(bool subclass)
			{
				if (!subclass)
				{
					ComboBox.ACNativeWindow.ClearNullACWindows();
				}
				this.shouldSubClass = subclass;
				UnsafeNativeMethods.EnumThreadWindows(SafeNativeMethods.GetCurrentThreadId(), new NativeMethods.EnumThreadWindowsCallback(this.Callback), new HandleRef(null, IntPtr.Zero));
			}

			// Token: 0x06005715 RID: 22293 RVA: 0x0016C7D4 File Offset: 0x0016A9D4
			private bool Callback(IntPtr hWnd, IntPtr lParam)
			{
				HandleRef hRef = new HandleRef(null, hWnd);
				if (ComboBox.AutoCompleteDropDownFinder.GetClassName(hRef) == "Auto-Suggest Dropdown")
				{
					ComboBox.ACNativeWindow.RegisterACWindow(hRef.Handle, this.shouldSubClass);
				}
				return true;
			}

			// Token: 0x06005716 RID: 22294 RVA: 0x0016C810 File Offset: 0x0016AA10
			private static string GetClassName(HandleRef hRef)
			{
				StringBuilder stringBuilder = new StringBuilder(256);
				UnsafeNativeMethods.GetClassName(hRef, stringBuilder, 256);
				return stringBuilder.ToString();
			}

			// Token: 0x0400380C RID: 14348
			private const int MaxClassName = 256;

			// Token: 0x0400380D RID: 14349
			private const string AutoCompleteClassName = "Auto-Suggest Dropdown";

			// Token: 0x0400380E RID: 14350
			private bool shouldSubClass;
		}

		// Token: 0x02000575 RID: 1397
		internal class FlatComboAdapter
		{
			// Token: 0x06005718 RID: 22296 RVA: 0x0016C83C File Offset: 0x0016AA3C
			public FlatComboAdapter(ComboBox comboBox, bool smallButton)
			{
				if ((!ComboBox.FlatComboAdapter.isScalingInitialized && DpiHelper.IsScalingRequired) || DpiHelper.EnableDpiChangedMessageHandling)
				{
					ComboBox.FlatComboAdapter.Offset2Pixels = comboBox.LogicalToDeviceUnits(ComboBox.FlatComboAdapter.OFFSET_2PIXELS);
					ComboBox.FlatComboAdapter.isScalingInitialized = true;
				}
				this.clientRect = comboBox.ClientRectangle;
				int horizontalScrollBarArrowWidthForDpi = SystemInformation.GetHorizontalScrollBarArrowWidthForDpi(comboBox.deviceDpi);
				this.outerBorder = new Rectangle(this.clientRect.Location, new Size(this.clientRect.Width - 1, this.clientRect.Height - 1));
				this.innerBorder = new Rectangle(this.outerBorder.X + 1, this.outerBorder.Y + 1, this.outerBorder.Width - horizontalScrollBarArrowWidthForDpi - 2, this.outerBorder.Height - 2);
				this.innerInnerBorder = new Rectangle(this.innerBorder.X + 1, this.innerBorder.Y + 1, this.innerBorder.Width - 2, this.innerBorder.Height - 2);
				this.dropDownRect = new Rectangle(this.innerBorder.Right + 1, this.innerBorder.Y, horizontalScrollBarArrowWidthForDpi, this.innerBorder.Height + 1);
				if (smallButton)
				{
					this.whiteFillRect = this.dropDownRect;
					this.whiteFillRect.Width = 5;
					this.dropDownRect.X = this.dropDownRect.X + 5;
					this.dropDownRect.Width = this.dropDownRect.Width - 5;
				}
				this.origRightToLeft = comboBox.RightToLeft;
				if (this.origRightToLeft == RightToLeft.Yes)
				{
					this.innerBorder.X = this.clientRect.Width - this.innerBorder.Right;
					this.innerInnerBorder.X = this.clientRect.Width - this.innerInnerBorder.Right;
					this.dropDownRect.X = this.clientRect.Width - this.dropDownRect.Right;
					this.whiteFillRect.X = this.clientRect.Width - this.whiteFillRect.Right + 1;
				}
			}

			// Token: 0x06005719 RID: 22297 RVA: 0x0016CA5B File Offset: 0x0016AC5B
			public bool IsValid(ComboBox combo)
			{
				return combo.ClientRectangle == this.clientRect && combo.RightToLeft == this.origRightToLeft;
			}

			// Token: 0x0600571A RID: 22298 RVA: 0x0016CA80 File Offset: 0x0016AC80
			public virtual void DrawFlatCombo(ComboBox comboBox, Graphics g)
			{
				if (comboBox.DropDownStyle == ComboBoxStyle.Simple)
				{
					return;
				}
				Color outerBorderColor = this.GetOuterBorderColor(comboBox);
				Color innerBorderColor = this.GetInnerBorderColor(comboBox);
				bool flag = comboBox.RightToLeft == RightToLeft.Yes;
				this.DrawFlatComboDropDown(comboBox, g, this.dropDownRect);
				if (!LayoutUtils.IsZeroWidthOrHeight(this.whiteFillRect))
				{
					using (Brush brush = new SolidBrush(innerBorderColor))
					{
						g.FillRectangle(brush, this.whiteFillRect);
					}
				}
				if (outerBorderColor.IsSystemColor)
				{
					Pen pen = SystemPens.FromSystemColor(outerBorderColor);
					g.DrawRectangle(pen, this.outerBorder);
					if (flag)
					{
						g.DrawRectangle(pen, new Rectangle(this.outerBorder.X, this.outerBorder.Y, this.dropDownRect.Width + 1, this.outerBorder.Height));
					}
					else
					{
						g.DrawRectangle(pen, new Rectangle(this.dropDownRect.X, this.outerBorder.Y, this.outerBorder.Right - this.dropDownRect.X, this.outerBorder.Height));
					}
				}
				else
				{
					using (Pen pen2 = new Pen(outerBorderColor))
					{
						g.DrawRectangle(pen2, this.outerBorder);
						if (flag)
						{
							g.DrawRectangle(pen2, new Rectangle(this.outerBorder.X, this.outerBorder.Y, this.dropDownRect.Width + 1, this.outerBorder.Height));
						}
						else
						{
							g.DrawRectangle(pen2, new Rectangle(this.dropDownRect.X, this.outerBorder.Y, this.outerBorder.Right - this.dropDownRect.X, this.outerBorder.Height));
						}
					}
				}
				if (innerBorderColor.IsSystemColor)
				{
					Pen pen3 = SystemPens.FromSystemColor(innerBorderColor);
					g.DrawRectangle(pen3, this.innerBorder);
					g.DrawRectangle(pen3, this.innerInnerBorder);
				}
				else
				{
					using (Pen pen4 = new Pen(innerBorderColor))
					{
						g.DrawRectangle(pen4, this.innerBorder);
						g.DrawRectangle(pen4, this.innerInnerBorder);
					}
				}
				if (!comboBox.Enabled || comboBox.FlatStyle == FlatStyle.Popup)
				{
					bool focused = comboBox.ContainsFocus || comboBox.MouseIsOver;
					Color popupOuterBorderColor = this.GetPopupOuterBorderColor(comboBox, focused);
					using (Pen pen5 = new Pen(popupOuterBorderColor))
					{
						Pen pen6 = comboBox.Enabled ? pen5 : SystemPens.Control;
						if (flag)
						{
							g.DrawRectangle(pen6, new Rectangle(this.outerBorder.X, this.outerBorder.Y, this.dropDownRect.Width + 1, this.outerBorder.Height));
						}
						else
						{
							g.DrawRectangle(pen6, new Rectangle(this.dropDownRect.X, this.outerBorder.Y, this.outerBorder.Right - this.dropDownRect.X, this.outerBorder.Height));
						}
						g.DrawRectangle(pen5, this.outerBorder);
					}
				}
			}

			// Token: 0x0600571B RID: 22299 RVA: 0x0016CDC8 File Offset: 0x0016AFC8
			protected virtual void DrawFlatComboDropDown(ComboBox comboBox, Graphics g, Rectangle dropDownRect)
			{
				g.FillRectangle(SystemBrushes.Control, dropDownRect);
				Brush brush = comboBox.Enabled ? SystemBrushes.ControlText : SystemBrushes.ControlDark;
				Point point = new Point(dropDownRect.Left + dropDownRect.Width / 2, dropDownRect.Top + dropDownRect.Height / 2);
				if (this.origRightToLeft == RightToLeft.Yes)
				{
					point.X -= dropDownRect.Width % 2;
				}
				else
				{
					point.X += dropDownRect.Width % 2;
				}
				g.FillPolygon(brush, new Point[]
				{
					new Point(point.X - ComboBox.FlatComboAdapter.Offset2Pixels, point.Y - 1),
					new Point(point.X + ComboBox.FlatComboAdapter.Offset2Pixels + 1, point.Y - 1),
					new Point(point.X, point.Y + ComboBox.FlatComboAdapter.Offset2Pixels)
				});
			}

			// Token: 0x0600571C RID: 22300 RVA: 0x0016CECB File Offset: 0x0016B0CB
			protected virtual Color GetOuterBorderColor(ComboBox comboBox)
			{
				if (!comboBox.Enabled)
				{
					return SystemColors.ControlDark;
				}
				return SystemColors.Window;
			}

			// Token: 0x0600571D RID: 22301 RVA: 0x0016CEE0 File Offset: 0x0016B0E0
			protected virtual Color GetPopupOuterBorderColor(ComboBox comboBox, bool focused)
			{
				if (!comboBox.Enabled)
				{
					return SystemColors.ControlDark;
				}
				if (!focused)
				{
					return SystemColors.Window;
				}
				return SystemColors.ControlDark;
			}

			// Token: 0x0600571E RID: 22302 RVA: 0x0016CEFE File Offset: 0x0016B0FE
			protected virtual Color GetInnerBorderColor(ComboBox comboBox)
			{
				if (!comboBox.Enabled)
				{
					return SystemColors.Control;
				}
				return comboBox.BackColor;
			}

			// Token: 0x0600571F RID: 22303 RVA: 0x0016CF14 File Offset: 0x0016B114
			public void ValidateOwnerDrawRegions(ComboBox comboBox, Rectangle updateRegionBox)
			{
				if (comboBox != null)
				{
					return;
				}
				Rectangle r = new Rectangle(0, 0, comboBox.Width, this.innerBorder.Top);
				Rectangle r2 = new Rectangle(0, this.innerBorder.Bottom, comboBox.Width, comboBox.Height - this.innerBorder.Bottom);
				Rectangle r3 = new Rectangle(0, 0, this.innerBorder.Left, comboBox.Height);
				Rectangle r4 = new Rectangle(this.innerBorder.Right, 0, comboBox.Width - this.innerBorder.Right, comboBox.Height);
				if (r.IntersectsWith(updateRegionBox))
				{
					NativeMethods.RECT rect = new NativeMethods.RECT(r);
					SafeNativeMethods.ValidateRect(new HandleRef(comboBox, comboBox.Handle), ref rect);
				}
				if (r2.IntersectsWith(updateRegionBox))
				{
					NativeMethods.RECT rect = new NativeMethods.RECT(r2);
					SafeNativeMethods.ValidateRect(new HandleRef(comboBox, comboBox.Handle), ref rect);
				}
				if (r3.IntersectsWith(updateRegionBox))
				{
					NativeMethods.RECT rect = new NativeMethods.RECT(r3);
					SafeNativeMethods.ValidateRect(new HandleRef(comboBox, comboBox.Handle), ref rect);
				}
				if (r4.IntersectsWith(updateRegionBox))
				{
					NativeMethods.RECT rect = new NativeMethods.RECT(r4);
					SafeNativeMethods.ValidateRect(new HandleRef(comboBox, comboBox.Handle), ref rect);
				}
			}

			// Token: 0x0400380F RID: 14351
			private Rectangle outerBorder;

			// Token: 0x04003810 RID: 14352
			private Rectangle innerBorder;

			// Token: 0x04003811 RID: 14353
			private Rectangle innerInnerBorder;

			// Token: 0x04003812 RID: 14354
			internal Rectangle dropDownRect;

			// Token: 0x04003813 RID: 14355
			private Rectangle whiteFillRect;

			// Token: 0x04003814 RID: 14356
			private Rectangle clientRect;

			// Token: 0x04003815 RID: 14357
			private RightToLeft origRightToLeft;

			// Token: 0x04003816 RID: 14358
			private const int WhiteFillRectWidth = 5;

			// Token: 0x04003817 RID: 14359
			private static bool isScalingInitialized = false;

			// Token: 0x04003818 RID: 14360
			private static int OFFSET_2PIXELS = 2;

			// Token: 0x04003819 RID: 14361
			protected static int Offset2Pixels = ComboBox.FlatComboAdapter.OFFSET_2PIXELS;
		}

		// Token: 0x02000576 RID: 1398
		internal enum ChildWindowType
		{
			// Token: 0x0400381B RID: 14363
			ListBox,
			// Token: 0x0400381C RID: 14364
			Edit,
			// Token: 0x0400381D RID: 14365
			DropDownList
		}
	}
}
