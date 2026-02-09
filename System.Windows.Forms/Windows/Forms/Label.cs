using System;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Design;
using System.Globalization;
using System.Runtime.InteropServices;
using System.Security;
using System.Security.Permissions;
using System.Windows.Forms.Automation;
using System.Windows.Forms.Internal;
using System.Windows.Forms.Layout;

namespace System.Windows.Forms
{
	// Token: 0x020002A9 RID: 681
	[ComVisible(true)]
	[ClassInterface(ClassInterfaceType.AutoDispatch)]
	[DefaultProperty("Text")]
	[DefaultBindingProperty("Text")]
	[Designer("System.Windows.Forms.Design.LabelDesigner, System.Design, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a")]
	[ToolboxItem("System.Windows.Forms.Design.AutoSizeToolboxItem,System.Design, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a")]
	[SRDescription("DescriptionLabel")]
	public class Label : Control, IAutomationLiveRegion
	{
		// Token: 0x06002751 RID: 10065 RVA: 0x000B87D0 File Offset: 0x000B69D0
		public Label()
		{
			base.SetState2(2048, true);
			base.SetStyle(ControlStyles.UserPaint | ControlStyles.SupportsTransparentBackColor | ControlStyles.OptimizedDoubleBuffer, this.IsOwnerDraw());
			base.SetStyle(ControlStyles.FixedHeight | ControlStyles.Selectable, false);
			base.SetStyle(ControlStyles.ResizeRedraw, true);
			CommonProperties.SetSelfAutoSizeInDefaultLayout(this, true);
			this.labelState[Label.StateFlatStyle] = 2;
			this.labelState[Label.StateUseMnemonic] = 1;
			this.labelState[Label.StateBorderStyle] = 0;
			this.TabStop = false;
			this.requestedHeight = base.Height;
			this.requestedWidth = base.Width;
		}

		// Token: 0x17000984 RID: 2436
		// (get) Token: 0x06002752 RID: 10066 RVA: 0x0001BAF3 File Offset: 0x00019CF3
		// (set) Token: 0x06002753 RID: 10067 RVA: 0x000B886E File Offset: 0x000B6A6E
		[SRCategory("CatLayout")]
		[DefaultValue(false)]
		[RefreshProperties(RefreshProperties.All)]
		[Localizable(true)]
		[SRDescription("LabelAutoSizeDescr")]
		[Browsable(true)]
		[EditorBrowsable(EditorBrowsableState.Always)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
		public override bool AutoSize
		{
			get
			{
				return base.AutoSize;
			}
			set
			{
				if (this.AutoSize != value)
				{
					base.AutoSize = value;
					this.AdjustSize();
				}
			}
		}

		// Token: 0x140001D0 RID: 464
		// (add) Token: 0x06002754 RID: 10068 RVA: 0x0001BB0E File Offset: 0x00019D0E
		// (remove) Token: 0x06002755 RID: 10069 RVA: 0x0001BB17 File Offset: 0x00019D17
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

		// Token: 0x17000985 RID: 2437
		// (get) Token: 0x06002756 RID: 10070 RVA: 0x000B8886 File Offset: 0x000B6A86
		// (set) Token: 0x06002757 RID: 10071 RVA: 0x000B889C File Offset: 0x000B6A9C
		[SRCategory("CatBehavior")]
		[DefaultValue(false)]
		[Browsable(true)]
		[EditorBrowsable(EditorBrowsableState.Always)]
		[SRDescription("LabelAutoEllipsisDescr")]
		public bool AutoEllipsis
		{
			get
			{
				return this.labelState[Label.StateAutoEllipsis] != 0;
			}
			set
			{
				if (this.AutoEllipsis != value)
				{
					this.labelState[Label.StateAutoEllipsis] = (value ? 1 : 0);
					this.MeasureTextCache.InvalidateCache();
					this.OnAutoEllipsisChanged();
					if (value && this.textToolTip == null)
					{
						this.textToolTip = new ToolTip();
					}
					if (this.ParentInternal != null)
					{
						LayoutTransaction.DoLayoutIf(this.AutoSize, this.ParentInternal, this, PropertyNames.AutoEllipsis);
					}
					base.Invalidate();
				}
			}
		}

		// Token: 0x17000986 RID: 2438
		// (get) Token: 0x06002758 RID: 10072 RVA: 0x000120A2 File Offset: 0x000102A2
		// (set) Token: 0x06002759 RID: 10073 RVA: 0x000120AA File Offset: 0x000102AA
		[SRCategory("CatAppearance")]
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[SRDescription("LabelBackgroundImageDescr")]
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

		// Token: 0x140001D1 RID: 465
		// (add) Token: 0x0600275A RID: 10074 RVA: 0x0001FE61 File Offset: 0x0001E061
		// (remove) Token: 0x0600275B RID: 10075 RVA: 0x0001FE6A File Offset: 0x0001E06A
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

		// Token: 0x17000987 RID: 2439
		// (get) Token: 0x0600275C RID: 10076 RVA: 0x000120B3 File Offset: 0x000102B3
		// (set) Token: 0x0600275D RID: 10077 RVA: 0x000120BB File Offset: 0x000102BB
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

		// Token: 0x140001D2 RID: 466
		// (add) Token: 0x0600275E RID: 10078 RVA: 0x0001FE73 File Offset: 0x0001E073
		// (remove) Token: 0x0600275F RID: 10079 RVA: 0x0001FE7C File Offset: 0x0001E07C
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

		// Token: 0x17000988 RID: 2440
		// (get) Token: 0x06002760 RID: 10080 RVA: 0x000B8915 File Offset: 0x000B6B15
		// (set) Token: 0x06002761 RID: 10081 RVA: 0x000B8928 File Offset: 0x000B6B28
		[SRCategory("CatAppearance")]
		[DefaultValue(BorderStyle.None)]
		[DispId(-504)]
		[SRDescription("LabelBorderDescr")]
		public virtual BorderStyle BorderStyle
		{
			get
			{
				return (BorderStyle)this.labelState[Label.StateBorderStyle];
			}
			set
			{
				if (!ClientUtils.IsEnumValid(value, (int)value, 0, 2))
				{
					throw new InvalidEnumArgumentException("value", (int)value, typeof(BorderStyle));
				}
				if (this.BorderStyle != value)
				{
					this.labelState[Label.StateBorderStyle] = (int)value;
					if (this.ParentInternal != null)
					{
						LayoutTransaction.DoLayoutIf(this.AutoSize, this.ParentInternal, this, PropertyNames.BorderStyle);
					}
					if (this.AutoSize)
					{
						this.AdjustSize();
					}
					base.RecreateHandle();
				}
			}
		}

		// Token: 0x17000989 RID: 2441
		// (get) Token: 0x06002762 RID: 10082 RVA: 0x0000E244 File Offset: 0x0000C444
		internal virtual bool CanUseTextRenderer
		{
			get
			{
				return true;
			}
		}

		// Token: 0x1700098A RID: 2442
		// (get) Token: 0x06002763 RID: 10083 RVA: 0x000B89A8 File Offset: 0x000B6BA8
		protected override CreateParams CreateParams
		{
			[SecurityPermission(SecurityAction.LinkDemand, Flags = SecurityPermissionFlag.UnmanagedCode)]
			get
			{
				CreateParams createParams = base.CreateParams;
				createParams.ClassName = "STATIC";
				if (this.OwnerDraw)
				{
					createParams.Style |= 13;
					createParams.ExStyle &= -4097;
				}
				if (!this.OwnerDraw)
				{
					ContentAlignment textAlign = this.TextAlign;
					if (textAlign <= ContentAlignment.MiddleCenter)
					{
						switch (textAlign)
						{
						case ContentAlignment.TopLeft:
							break;
						case ContentAlignment.TopCenter:
							goto IL_BF;
						case (ContentAlignment)3:
							goto IL_DD;
						case ContentAlignment.TopRight:
							goto IL_AF;
						default:
							if (textAlign != ContentAlignment.MiddleLeft)
							{
								if (textAlign != ContentAlignment.MiddleCenter)
								{
									goto IL_DD;
								}
								goto IL_BF;
							}
							break;
						}
					}
					else if (textAlign <= ContentAlignment.BottomLeft)
					{
						if (textAlign == ContentAlignment.MiddleRight)
						{
							goto IL_AF;
						}
						if (textAlign != ContentAlignment.BottomLeft)
						{
							goto IL_DD;
						}
					}
					else
					{
						if (textAlign == ContentAlignment.BottomCenter)
						{
							goto IL_BF;
						}
						if (textAlign != ContentAlignment.BottomRight)
						{
							goto IL_DD;
						}
						goto IL_AF;
					}
					createParams.Style |= 0;
					goto IL_DD;
					IL_AF:
					createParams.Style |= 2;
					goto IL_DD;
					IL_BF:
					createParams.Style |= 1;
				}
				else
				{
					createParams.Style |= 0;
				}
				IL_DD:
				BorderStyle borderStyle = this.BorderStyle;
				if (borderStyle != BorderStyle.FixedSingle)
				{
					if (borderStyle == BorderStyle.Fixed3D)
					{
						createParams.Style |= 4096;
					}
				}
				else
				{
					createParams.Style |= 8388608;
				}
				if (!this.UseMnemonic)
				{
					createParams.Style |= 128;
				}
				return createParams;
			}
		}

		// Token: 0x1700098B RID: 2443
		// (get) Token: 0x06002764 RID: 10084 RVA: 0x0001BC73 File Offset: 0x00019E73
		protected override ImeMode DefaultImeMode
		{
			get
			{
				return ImeMode.Disable;
			}
		}

		// Token: 0x1700098C RID: 2444
		// (get) Token: 0x06002765 RID: 10085 RVA: 0x000B8AE4 File Offset: 0x000B6CE4
		protected override Padding DefaultMargin
		{
			get
			{
				return new Padding(3, 0, 3, 0);
			}
		}

		// Token: 0x1700098D RID: 2445
		// (get) Token: 0x06002766 RID: 10086 RVA: 0x000B8AEF File Offset: 0x000B6CEF
		protected override Size DefaultSize
		{
			get
			{
				return new Size(100, this.AutoSize ? this.PreferredHeight : 23);
			}
		}

		// Token: 0x1700098E RID: 2446
		// (get) Token: 0x06002767 RID: 10087 RVA: 0x000B8B0A File Offset: 0x000B6D0A
		// (set) Token: 0x06002768 RID: 10088 RVA: 0x000B8B1C File Offset: 0x000B6D1C
		[SRCategory("CatAppearance")]
		[DefaultValue(FlatStyle.Standard)]
		[SRDescription("ButtonFlatStyleDescr")]
		public FlatStyle FlatStyle
		{
			get
			{
				return (FlatStyle)this.labelState[Label.StateFlatStyle];
			}
			set
			{
				if (!ClientUtils.IsEnumValid(value, (int)value, 0, 3))
				{
					throw new InvalidEnumArgumentException("value", (int)value, typeof(FlatStyle));
				}
				if (this.labelState[Label.StateFlatStyle] != (int)value)
				{
					bool flag = this.labelState[Label.StateFlatStyle] == 3 || value == FlatStyle.System;
					this.labelState[Label.StateFlatStyle] = (int)value;
					base.SetStyle(ControlStyles.UserPaint | ControlStyles.SupportsTransparentBackColor | ControlStyles.OptimizedDoubleBuffer, this.OwnerDraw);
					if (flag)
					{
						LayoutTransaction.DoLayoutIf(this.AutoSize, this.ParentInternal, this, PropertyNames.BorderStyle);
						if (this.AutoSize)
						{
							this.AdjustSize();
						}
						base.RecreateHandle();
						return;
					}
					this.Refresh();
				}
			}
		}

		// Token: 0x1700098F RID: 2447
		// (get) Token: 0x06002769 RID: 10089 RVA: 0x000B8BD4 File Offset: 0x000B6DD4
		// (set) Token: 0x0600276A RID: 10090 RVA: 0x000B8C2D File Offset: 0x000B6E2D
		[Localizable(true)]
		[SRDescription("ButtonImageDescr")]
		[SRCategory("CatAppearance")]
		public Image Image
		{
			get
			{
				Image image = (Image)base.Properties.GetObject(Label.PropImage);
				if (image == null && this.ImageList != null && this.ImageIndexer.ActualIndex >= 0)
				{
					return this.ImageList.Images[this.ImageIndexer.ActualIndex];
				}
				return image;
			}
			set
			{
				if (this.Image != value)
				{
					this.StopAnimate();
					base.Properties.SetObject(Label.PropImage, value);
					if (value != null)
					{
						this.ImageIndex = -1;
						this.ImageList = null;
					}
					this.Animate();
					base.Invalidate();
				}
			}
		}

		// Token: 0x17000990 RID: 2448
		// (get) Token: 0x0600276B RID: 10091 RVA: 0x000B8C6C File Offset: 0x000B6E6C
		// (set) Token: 0x0600276C RID: 10092 RVA: 0x000B8CC0 File Offset: 0x000B6EC0
		[TypeConverter(typeof(ImageIndexConverter))]
		[Editor("System.Windows.Forms.Design.ImageIndexEditor, System.Design, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a", typeof(UITypeEditor))]
		[DefaultValue(-1)]
		[Localizable(true)]
		[RefreshProperties(RefreshProperties.Repaint)]
		[SRDescription("ButtonImageIndexDescr")]
		[SRCategory("CatAppearance")]
		public int ImageIndex
		{
			get
			{
				if (this.ImageIndexer == null)
				{
					return -1;
				}
				int index = this.ImageIndexer.Index;
				if (this.ImageList != null && index >= this.ImageList.Images.Count)
				{
					return this.ImageList.Images.Count - 1;
				}
				return index;
			}
			set
			{
				if (value < -1)
				{
					throw new ArgumentOutOfRangeException("ImageIndex", SR.GetString("InvalidLowBoundArgumentEx", new object[]
					{
						"ImageIndex",
						value.ToString(CultureInfo.CurrentCulture),
						-1.ToString(CultureInfo.CurrentCulture)
					}));
				}
				if (this.ImageIndex != value)
				{
					if (value != -1)
					{
						base.Properties.SetObject(Label.PropImage, null);
					}
					this.ImageIndexer.Index = value;
					base.Invalidate();
				}
			}
		}

		// Token: 0x17000991 RID: 2449
		// (get) Token: 0x0600276D RID: 10093 RVA: 0x000B8D44 File Offset: 0x000B6F44
		// (set) Token: 0x0600276E RID: 10094 RVA: 0x000B8D5B File Offset: 0x000B6F5B
		[TypeConverter(typeof(ImageKeyConverter))]
		[Editor("System.Windows.Forms.Design.ImageIndexEditor, System.Design, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a", typeof(UITypeEditor))]
		[DefaultValue("")]
		[Localizable(true)]
		[RefreshProperties(RefreshProperties.Repaint)]
		[SRDescription("ButtonImageIndexDescr")]
		[SRCategory("CatAppearance")]
		public string ImageKey
		{
			get
			{
				if (this.ImageIndexer != null)
				{
					return this.ImageIndexer.Key;
				}
				return null;
			}
			set
			{
				if (this.ImageKey != value)
				{
					base.Properties.SetObject(Label.PropImage, null);
					this.ImageIndexer.Key = value;
					base.Invalidate();
				}
			}
		}

		// Token: 0x17000992 RID: 2450
		// (get) Token: 0x0600276F RID: 10095 RVA: 0x000B8D90 File Offset: 0x000B6F90
		// (set) Token: 0x06002770 RID: 10096 RVA: 0x000B8DCA File Offset: 0x000B6FCA
		internal LabelImageIndexer ImageIndexer
		{
			get
			{
				bool flag;
				LabelImageIndexer labelImageIndexer = base.Properties.GetObject(Label.PropImageIndex, out flag) as LabelImageIndexer;
				if (labelImageIndexer == null || !flag)
				{
					labelImageIndexer = new LabelImageIndexer(this);
					this.ImageIndexer = labelImageIndexer;
				}
				return labelImageIndexer;
			}
			set
			{
				base.Properties.SetObject(Label.PropImageIndex, value);
			}
		}

		// Token: 0x17000993 RID: 2451
		// (get) Token: 0x06002771 RID: 10097 RVA: 0x000B8DDD File Offset: 0x000B6FDD
		// (set) Token: 0x06002772 RID: 10098 RVA: 0x000B8DF4 File Offset: 0x000B6FF4
		[DefaultValue(null)]
		[SRDescription("ButtonImageListDescr")]
		[RefreshProperties(RefreshProperties.Repaint)]
		[SRCategory("CatAppearance")]
		public ImageList ImageList
		{
			get
			{
				return (ImageList)base.Properties.GetObject(Label.PropImageList);
			}
			set
			{
				if (this.ImageList != value)
				{
					EventHandler value2 = new EventHandler(this.ImageListRecreateHandle);
					EventHandler value3 = new EventHandler(this.DetachImageList);
					ImageList imageList = this.ImageList;
					if (imageList != null)
					{
						imageList.RecreateHandle -= value2;
						imageList.Disposed -= value3;
					}
					if (value != null)
					{
						base.Properties.SetObject(Label.PropImage, null);
					}
					base.Properties.SetObject(Label.PropImageList, value);
					if (value != null)
					{
						value.RecreateHandle += value2;
						value.Disposed += value3;
					}
					base.Invalidate();
				}
			}
		}

		// Token: 0x17000994 RID: 2452
		// (get) Token: 0x06002773 RID: 10099 RVA: 0x000B8E78 File Offset: 0x000B7078
		// (set) Token: 0x06002774 RID: 10100 RVA: 0x000B8EA0 File Offset: 0x000B70A0
		[DefaultValue(ContentAlignment.MiddleCenter)]
		[Localizable(true)]
		[SRDescription("ButtonImageAlignDescr")]
		[SRCategory("CatAppearance")]
		public ContentAlignment ImageAlign
		{
			get
			{
				bool flag;
				int integer = base.Properties.GetInteger(Label.PropImageAlign, out flag);
				if (flag)
				{
					return (ContentAlignment)integer;
				}
				return ContentAlignment.MiddleCenter;
			}
			set
			{
				if (!WindowsFormsUtils.EnumValidator.IsValidContentAlignment(value))
				{
					throw new InvalidEnumArgumentException("value", (int)value, typeof(ContentAlignment));
				}
				if (value != this.ImageAlign)
				{
					base.Properties.SetInteger(Label.PropImageAlign, (int)value);
					LayoutTransaction.DoLayoutIf(this.AutoSize, this.ParentInternal, this, PropertyNames.ImageAlign);
					base.Invalidate();
				}
			}
		}

		// Token: 0x17000995 RID: 2453
		// (get) Token: 0x06002775 RID: 10101 RVA: 0x000B8F02 File Offset: 0x000B7102
		// (set) Token: 0x06002776 RID: 10102 RVA: 0x000B8F0A File Offset: 0x000B710A
		[SRCategory("CatAccessibility")]
		[DefaultValue(AutomationLiveSetting.Off)]
		[SRDescription("LiveRegionAutomationLiveSettingDescr")]
		[Browsable(true)]
		[EditorBrowsable(EditorBrowsableState.Always)]
		public AutomationLiveSetting LiveSetting
		{
			get
			{
				return this.liveSetting;
			}
			set
			{
				if (!ClientUtils.IsEnumValid(value, (int)value, 0, 2))
				{
					throw new InvalidEnumArgumentException("value", (int)value, typeof(AutomationLiveSetting));
				}
				this.liveSetting = value;
			}
		}

		// Token: 0x17000996 RID: 2454
		// (get) Token: 0x06002777 RID: 10103 RVA: 0x000120C4 File Offset: 0x000102C4
		// (set) Token: 0x06002778 RID: 10104 RVA: 0x000120CC File Offset: 0x000102CC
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

		// Token: 0x140001D3 RID: 467
		// (add) Token: 0x06002779 RID: 10105 RVA: 0x0001C00C File Offset: 0x0001A20C
		// (remove) Token: 0x0600277A RID: 10106 RVA: 0x0001C015 File Offset: 0x0001A215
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

		// Token: 0x140001D4 RID: 468
		// (add) Token: 0x0600277B RID: 10107 RVA: 0x000B10DC File Offset: 0x000AF2DC
		// (remove) Token: 0x0600277C RID: 10108 RVA: 0x000B10E5 File Offset: 0x000AF2E5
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

		// Token: 0x140001D5 RID: 469
		// (add) Token: 0x0600277D RID: 10109 RVA: 0x000B10EE File Offset: 0x000AF2EE
		// (remove) Token: 0x0600277E RID: 10110 RVA: 0x000B10F7 File Offset: 0x000AF2F7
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

		// Token: 0x140001D6 RID: 470
		// (add) Token: 0x0600277F RID: 10111 RVA: 0x000B1100 File Offset: 0x000AF300
		// (remove) Token: 0x06002780 RID: 10112 RVA: 0x000B1109 File Offset: 0x000AF309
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

		// Token: 0x17000997 RID: 2455
		// (get) Token: 0x06002781 RID: 10113 RVA: 0x000B8F39 File Offset: 0x000B7139
		internal LayoutUtils.MeasureTextCache MeasureTextCache
		{
			get
			{
				if (this.textMeasurementCache == null)
				{
					this.textMeasurementCache = new LayoutUtils.MeasureTextCache();
				}
				return this.textMeasurementCache;
			}
		}

		// Token: 0x17000998 RID: 2456
		// (get) Token: 0x06002782 RID: 10114 RVA: 0x000B8F54 File Offset: 0x000B7154
		internal virtual bool OwnerDraw
		{
			get
			{
				return this.IsOwnerDraw();
			}
		}

		// Token: 0x17000999 RID: 2457
		// (get) Token: 0x06002783 RID: 10115 RVA: 0x000B8F5C File Offset: 0x000B715C
		[SRCategory("CatLayout")]
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Advanced)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[SRDescription("LabelPreferredHeightDescr")]
		public virtual int PreferredHeight
		{
			get
			{
				return base.PreferredSize.Height;
			}
		}

		// Token: 0x1700099A RID: 2458
		// (get) Token: 0x06002784 RID: 10116 RVA: 0x000B8F78 File Offset: 0x000B7178
		[SRCategory("CatLayout")]
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Advanced)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[SRDescription("LabelPreferredWidthDescr")]
		public virtual int PreferredWidth
		{
			get
			{
				return base.PreferredSize.Width;
			}
		}

		// Token: 0x1700099B RID: 2459
		// (get) Token: 0x06002785 RID: 10117 RVA: 0x000B8F93 File Offset: 0x000B7193
		// (set) Token: 0x06002786 RID: 10118 RVA: 0x0000704A File Offset: 0x0000524A
		[Obsolete("This property has been deprecated. Use BackColor instead.  http://go.microsoft.com/fwlink/?linkid=14202")]
		protected new virtual bool RenderTransparent
		{
			get
			{
				return base.RenderTransparent;
			}
			set
			{
			}
		}

		// Token: 0x1700099C RID: 2460
		// (get) Token: 0x06002787 RID: 10119 RVA: 0x000B8F9B File Offset: 0x000B719B
		private bool SelfSizing
		{
			get
			{
				return CommonProperties.ShouldSelfSize(this);
			}
		}

		// Token: 0x1700099D RID: 2461
		// (get) Token: 0x06002788 RID: 10120 RVA: 0x000AA365 File Offset: 0x000A8565
		// (set) Token: 0x06002789 RID: 10121 RVA: 0x000AA36D File Offset: 0x000A856D
		[DefaultValue(false)]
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

		// Token: 0x140001D7 RID: 471
		// (add) Token: 0x0600278A RID: 10122 RVA: 0x000AA376 File Offset: 0x000A8576
		// (remove) Token: 0x0600278B RID: 10123 RVA: 0x000AA37F File Offset: 0x000A857F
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

		// Token: 0x1700099E RID: 2462
		// (get) Token: 0x0600278C RID: 10124 RVA: 0x000B8FA4 File Offset: 0x000B71A4
		// (set) Token: 0x0600278D RID: 10125 RVA: 0x000B8FCC File Offset: 0x000B71CC
		[SRDescription("LabelTextAlignDescr")]
		[Localizable(true)]
		[DefaultValue(ContentAlignment.TopLeft)]
		[SRCategory("CatAppearance")]
		public virtual ContentAlignment TextAlign
		{
			get
			{
				bool flag;
				int integer = base.Properties.GetInteger(Label.PropTextAlign, out flag);
				if (flag)
				{
					return (ContentAlignment)integer;
				}
				return ContentAlignment.TopLeft;
			}
			set
			{
				if (!WindowsFormsUtils.EnumValidator.IsValidContentAlignment(value))
				{
					throw new InvalidEnumArgumentException("value", (int)value, typeof(ContentAlignment));
				}
				if (this.TextAlign != value)
				{
					base.Properties.SetInteger(Label.PropTextAlign, (int)value);
					base.Invalidate();
					if (!this.OwnerDraw)
					{
						base.RecreateHandle();
					}
					this.OnTextAlignChanged(EventArgs.Empty);
				}
			}
		}

		// Token: 0x1700099F RID: 2463
		// (get) Token: 0x0600278E RID: 10126 RVA: 0x0001C085 File Offset: 0x0001A285
		// (set) Token: 0x0600278F RID: 10127 RVA: 0x0001C08D File Offset: 0x0001A28D
		[Editor("System.ComponentModel.Design.MultilineStringEditor, System.Design, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a", typeof(UITypeEditor))]
		[SettingsBindable(true)]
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

		// Token: 0x140001D8 RID: 472
		// (add) Token: 0x06002790 RID: 10128 RVA: 0x000B9030 File Offset: 0x000B7230
		// (remove) Token: 0x06002791 RID: 10129 RVA: 0x000B9043 File Offset: 0x000B7243
		[SRCategory("CatPropertyChanged")]
		[SRDescription("LabelOnTextAlignChangedDescr")]
		public event EventHandler TextAlignChanged
		{
			add
			{
				base.Events.AddHandler(Label.EVENT_TEXTALIGNCHANGED, value);
			}
			remove
			{
				base.Events.RemoveHandler(Label.EVENT_TEXTALIGNCHANGED, value);
			}
		}

		// Token: 0x170009A0 RID: 2464
		// (get) Token: 0x06002792 RID: 10130 RVA: 0x000B9056 File Offset: 0x000B7256
		// (set) Token: 0x06002793 RID: 10131 RVA: 0x000B9068 File Offset: 0x000B7268
		[DefaultValue(false)]
		[SRCategory("CatBehavior")]
		[SRDescription("UseCompatibleTextRenderingDescr")]
		public bool UseCompatibleTextRendering
		{
			get
			{
				return !this.CanUseTextRenderer || base.UseCompatibleTextRenderingInt;
			}
			set
			{
				if (base.UseCompatibleTextRenderingInt != value)
				{
					base.UseCompatibleTextRenderingInt = value;
					this.AdjustSize();
				}
			}
		}

		// Token: 0x170009A1 RID: 2465
		// (get) Token: 0x06002794 RID: 10132 RVA: 0x0000E244 File Offset: 0x0000C444
		internal override bool SupportsUseCompatibleTextRendering
		{
			get
			{
				return true;
			}
		}

		// Token: 0x170009A2 RID: 2466
		// (get) Token: 0x06002795 RID: 10133 RVA: 0x000B9080 File Offset: 0x000B7280
		// (set) Token: 0x06002796 RID: 10134 RVA: 0x000B9098 File Offset: 0x000B7298
		[SRDescription("LabelUseMnemonicDescr")]
		[DefaultValue(true)]
		[SRCategory("CatAppearance")]
		public bool UseMnemonic
		{
			get
			{
				return this.labelState[Label.StateUseMnemonic] != 0;
			}
			set
			{
				if (this.UseMnemonic != value)
				{
					this.labelState[Label.StateUseMnemonic] = (value ? 1 : 0);
					this.MeasureTextCache.InvalidateCache();
					using (LayoutTransaction.CreateTransactionIf(this.AutoSize, this.ParentInternal, this, PropertyNames.Text))
					{
						this.AdjustSize();
						base.Invalidate();
					}
					if (base.IsHandleCreated)
					{
						int num = base.WindowStyle;
						if (!this.UseMnemonic)
						{
							num |= 128;
						}
						else
						{
							num &= -129;
						}
						base.WindowStyle = num;
					}
				}
			}
		}

		// Token: 0x06002797 RID: 10135 RVA: 0x000B9144 File Offset: 0x000B7344
		internal void AdjustSize()
		{
			if (!this.SelfSizing)
			{
				return;
			}
			if (!this.AutoSize && ((this.Anchor & (AnchorStyles.Left | AnchorStyles.Right)) == (AnchorStyles.Left | AnchorStyles.Right) || (this.Anchor & (AnchorStyles.Top | AnchorStyles.Bottom)) == (AnchorStyles.Top | AnchorStyles.Bottom)))
			{
				return;
			}
			int height = this.requestedHeight;
			int width = this.requestedWidth;
			try
			{
				Size size = this.AutoSize ? base.PreferredSize : new Size(width, height);
				base.Size = size;
			}
			finally
			{
				this.requestedHeight = height;
				this.requestedWidth = width;
			}
		}

		// Token: 0x06002798 RID: 10136 RVA: 0x000B91CC File Offset: 0x000B73CC
		internal void Animate()
		{
			this.Animate(!base.DesignMode && base.Visible && base.Enabled && this.ParentInternal != null);
		}

		// Token: 0x06002799 RID: 10137 RVA: 0x000B91F8 File Offset: 0x000B73F8
		internal void StopAnimate()
		{
			this.Animate(false);
		}

		// Token: 0x0600279A RID: 10138 RVA: 0x000B9204 File Offset: 0x000B7404
		private void Animate(bool animate)
		{
			bool flag = this.labelState[Label.StateAnimating] != 0;
			if (animate != flag)
			{
				Image image = (Image)base.Properties.GetObject(Label.PropImage);
				if (animate)
				{
					if (image != null)
					{
						ImageAnimator.Animate(image, new EventHandler(this.OnFrameChanged));
						this.labelState[Label.StateAnimating] = (animate ? 1 : 0);
						return;
					}
				}
				else if (image != null)
				{
					ImageAnimator.StopAnimate(image, new EventHandler(this.OnFrameChanged));
					this.labelState[Label.StateAnimating] = (animate ? 1 : 0);
				}
			}
		}

		// Token: 0x0600279B RID: 10139 RVA: 0x000B929C File Offset: 0x000B749C
		protected Rectangle CalcImageRenderBounds(Image image, Rectangle r, ContentAlignment align)
		{
			Size size = image.Size;
			int x = r.X + 2;
			int y = r.Y + 2;
			if ((align & WindowsFormsUtils.AnyRightAlign) != (ContentAlignment)0)
			{
				x = r.X + r.Width - 4 - size.Width;
			}
			else if ((align & WindowsFormsUtils.AnyCenterAlign) != (ContentAlignment)0)
			{
				x = r.X + (r.Width - size.Width) / 2;
			}
			if ((align & WindowsFormsUtils.AnyBottomAlign) != (ContentAlignment)0)
			{
				y = r.Y + r.Height - 4 - size.Height;
			}
			else if ((align & WindowsFormsUtils.AnyTopAlign) != (ContentAlignment)0)
			{
				y = r.Y + 2;
			}
			else
			{
				y = r.Y + (r.Height - size.Height) / 2;
			}
			return new Rectangle(x, y, size.Width, size.Height);
		}

		// Token: 0x0600279C RID: 10140 RVA: 0x000B9375 File Offset: 0x000B7575
		protected override AccessibleObject CreateAccessibilityInstance()
		{
			return new Label.LabelAccessibleObject(this);
		}

		// Token: 0x0600279D RID: 10141 RVA: 0x000B937D File Offset: 0x000B757D
		internal virtual StringFormat CreateStringFormat()
		{
			return ControlPaint.CreateStringFormat(this, this.TextAlign, this.AutoEllipsis, this.UseMnemonic);
		}

		// Token: 0x0600279E RID: 10142 RVA: 0x000B9397 File Offset: 0x000B7597
		private TextFormatFlags CreateTextFormatFlags()
		{
			return this.CreateTextFormatFlags(base.Size - this.GetBordersAndPadding());
		}

		// Token: 0x0600279F RID: 10143 RVA: 0x000B93B0 File Offset: 0x000B75B0
		internal virtual TextFormatFlags CreateTextFormatFlags(Size constrainingSize)
		{
			TextFormatFlags textFormatFlags = ControlPaint.CreateTextFormatFlags(this, this.TextAlign, this.AutoEllipsis, this.UseMnemonic);
			if (!this.MeasureTextCache.TextRequiresWordBreak(this.Text, this.Font, constrainingSize, textFormatFlags))
			{
				textFormatFlags &= ~(TextFormatFlags.TextBoxControl | TextFormatFlags.WordBreak);
			}
			return textFormatFlags;
		}

		// Token: 0x060027A0 RID: 10144 RVA: 0x000B93FA File Offset: 0x000B75FA
		private void DetachImageList(object sender, EventArgs e)
		{
			this.ImageList = null;
		}

		// Token: 0x060027A1 RID: 10145 RVA: 0x000B9404 File Offset: 0x000B7604
		protected override void Dispose(bool disposing)
		{
			if (disposing)
			{
				this.StopAnimate();
				if (this.ImageList != null)
				{
					this.ImageList.Disposed -= this.DetachImageList;
					this.ImageList.RecreateHandle -= this.ImageListRecreateHandle;
					base.Properties.SetObject(Label.PropImageList, null);
				}
				if (this.Image != null)
				{
					base.Properties.SetObject(Label.PropImage, null);
				}
				if (this.textToolTip != null)
				{
					this.textToolTip.Dispose();
					this.textToolTip = null;
				}
				this.controlToolTip = false;
			}
			base.Dispose(disposing);
		}

		// Token: 0x060027A2 RID: 10146 RVA: 0x000B94A8 File Offset: 0x000B76A8
		protected void DrawImage(Graphics g, Image image, Rectangle r, ContentAlignment align)
		{
			Rectangle rectangle = this.CalcImageRenderBounds(image, r, align);
			if (!base.Enabled)
			{
				ControlPaint.DrawImageDisabled(g, image, rectangle.X, rectangle.Y, this.BackColor);
				return;
			}
			g.DrawImage(image, rectangle.X, rectangle.Y, image.Width, image.Height);
		}

		// Token: 0x060027A3 RID: 10147 RVA: 0x000B9508 File Offset: 0x000B7708
		private Size GetBordersAndPadding()
		{
			Size size = base.Padding.Size;
			if (this.UseCompatibleTextRendering)
			{
				if (this.BorderStyle != BorderStyle.None)
				{
					size.Height += 6;
					size.Width += 2;
				}
				else
				{
					size.Height += 3;
				}
			}
			else
			{
				size += this.SizeFromClientSize(Size.Empty);
				if (this.BorderStyle == BorderStyle.Fixed3D)
				{
					size += new Size(2, 2);
				}
			}
			return size;
		}

		// Token: 0x060027A4 RID: 10148 RVA: 0x0001C4B6 File Offset: 0x0001A6B6
		public override Size GetPreferredSize(Size proposedSize)
		{
			if (proposedSize.Width == 1)
			{
				proposedSize.Width = 0;
			}
			if (proposedSize.Height == 1)
			{
				proposedSize.Height = 0;
			}
			return base.GetPreferredSize(proposedSize);
		}

		// Token: 0x060027A5 RID: 10149 RVA: 0x000B958F File Offset: 0x000B778F
		internal virtual bool UseGDIMeasuring()
		{
			return this.FlatStyle == FlatStyle.System || !this.UseCompatibleTextRendering;
		}

		// Token: 0x060027A6 RID: 10150 RVA: 0x000B95A8 File Offset: 0x000B77A8
		internal override Size GetPreferredSizeCore(Size proposedConstraints)
		{
			Size bordersAndPadding = this.GetBordersAndPadding();
			proposedConstraints -= bordersAndPadding;
			proposedConstraints = LayoutUtils.UnionSizes(proposedConstraints, Size.Empty);
			Size size;
			if (string.IsNullOrEmpty(this.Text))
			{
				using (WindowsFont windowsFont = WindowsFont.FromFont(this.Font))
				{
					size = WindowsGraphicsCacheManager.MeasurementGraphics.GetTextExtent("0", windowsFont);
					size.Width = 0;
					goto IL_111;
				}
			}
			if (this.UseGDIMeasuring())
			{
				TextFormatFlags flags = (this.FlatStyle == FlatStyle.System) ? TextFormatFlags.Default : this.CreateTextFormatFlags(proposedConstraints);
				size = this.MeasureTextCache.GetTextSize(this.Text, this.Font, proposedConstraints, flags);
			}
			else
			{
				using (Graphics graphics = WindowsFormsUtils.CreateMeasurementGraphics())
				{
					using (StringFormat stringFormat = this.CreateStringFormat())
					{
						SizeF layoutArea = (proposedConstraints.Width == 1) ? new SizeF(0f, (float)proposedConstraints.Height) : new SizeF((float)proposedConstraints.Width, (float)proposedConstraints.Height);
						size = Size.Ceiling(graphics.MeasureString(this.Text, this.Font, layoutArea, stringFormat));
					}
				}
			}
			IL_111:
			size += bordersAndPadding;
			return size;
		}

		// Token: 0x060027A7 RID: 10151 RVA: 0x000B96F8 File Offset: 0x000B78F8
		private int GetLeadingTextPaddingFromTextFormatFlags()
		{
			if (!base.IsHandleCreated)
			{
				return 0;
			}
			if (this.UseCompatibleTextRendering && this.FlatStyle != FlatStyle.System)
			{
				return 0;
			}
			int iLeftMargin;
			using (WindowsGraphics windowsGraphics = WindowsGraphics.FromHwnd(base.Handle))
			{
				TextFormatFlags textFormatFlags = this.CreateTextFormatFlags();
				if ((textFormatFlags & TextFormatFlags.NoPadding) == TextFormatFlags.NoPadding)
				{
					windowsGraphics.TextPadding = TextPaddingOptions.NoPadding;
				}
				else if ((textFormatFlags & TextFormatFlags.LeftAndRightPadding) == TextFormatFlags.LeftAndRightPadding)
				{
					windowsGraphics.TextPadding = TextPaddingOptions.LeftAndRightPadding;
				}
				using (WindowsFont windowsFont = WindowsGraphicsCacheManager.GetWindowsFont(this.Font))
				{
					IntNativeMethods.DRAWTEXTPARAMS textMargins = windowsGraphics.GetTextMargins(windowsFont);
					iLeftMargin = textMargins.iLeftMargin;
				}
			}
			return iLeftMargin;
		}

		// Token: 0x060027A8 RID: 10152 RVA: 0x0001C2BB File Offset: 0x0001A4BB
		private void ImageListRecreateHandle(object sender, EventArgs e)
		{
			if (base.IsHandleCreated)
			{
				base.Invalidate();
			}
		}

		// Token: 0x170009A3 RID: 2467
		// (get) Token: 0x060027A9 RID: 10153 RVA: 0x0000E244 File Offset: 0x0000C444
		internal override bool IsMnemonicsListenerAxSourced
		{
			get
			{
				return true;
			}
		}

		// Token: 0x060027AA RID: 10154 RVA: 0x000B97B4 File Offset: 0x000B79B4
		internal bool IsOwnerDraw()
		{
			return this.FlatStyle != FlatStyle.System;
		}

		// Token: 0x060027AB RID: 10155 RVA: 0x000B97C4 File Offset: 0x000B79C4
		protected override void OnMouseEnter(EventArgs e)
		{
			if (!this.controlToolTip && !base.DesignMode && this.AutoEllipsis && this.showToolTip && this.textToolTip != null)
			{
				IntSecurity.AllWindows.Assert();
				try
				{
					this.controlToolTip = true;
					this.textToolTip.Show(WindowsFormsUtils.TextWithoutMnemonics(this.Text), this);
				}
				finally
				{
					CodeAccessPermission.RevertAssert();
					this.controlToolTip = false;
				}
			}
			base.OnMouseEnter(e);
		}

		// Token: 0x060027AC RID: 10156 RVA: 0x000B9848 File Offset: 0x000B7A48
		protected override void OnMouseLeave(EventArgs e)
		{
			if (!this.controlToolTip && this.textToolTip != null && this.textToolTip.GetHandleCreated())
			{
				this.textToolTip.RemoveAll();
				IntSecurity.AllWindows.Assert();
				try
				{
					this.textToolTip.Hide(this);
				}
				finally
				{
					CodeAccessPermission.RevertAssert();
				}
			}
			base.OnMouseLeave(e);
		}

		// Token: 0x060027AD RID: 10157 RVA: 0x000B98B4 File Offset: 0x000B7AB4
		private void OnFrameChanged(object o, EventArgs e)
		{
			if (base.Disposing || base.IsDisposed)
			{
				return;
			}
			if (base.IsHandleCreated && base.InvokeRequired)
			{
				base.BeginInvoke(new EventHandler(this.OnFrameChanged), new object[]
				{
					o,
					e
				});
				return;
			}
			base.Invalidate();
		}

		// Token: 0x060027AE RID: 10158 RVA: 0x000B990A File Offset: 0x000B7B0A
		protected override void OnFontChanged(EventArgs e)
		{
			this.MeasureTextCache.InvalidateCache();
			base.OnFontChanged(e);
			this.AdjustSize();
			base.Invalidate();
		}

		// Token: 0x060027AF RID: 10159 RVA: 0x000B992A File Offset: 0x000B7B2A
		protected override void OnHandleDestroyed(EventArgs e)
		{
			base.OnHandleDestroyed(e);
			if (this.textToolTip != null && this.textToolTip.GetHandleCreated())
			{
				this.textToolTip.DestroyHandle();
			}
		}

		// Token: 0x060027B0 RID: 10160 RVA: 0x000B9954 File Offset: 0x000B7B54
		protected override void OnTextChanged(EventArgs e)
		{
			using (LayoutTransaction.CreateTransactionIf(this.AutoSize, this.ParentInternal, this, PropertyNames.Text))
			{
				this.MeasureTextCache.InvalidateCache();
				base.OnTextChanged(e);
				this.AdjustSize();
				base.Invalidate();
			}
			if (AccessibilityImprovements.Level3 && this.LiveSetting != AutomationLiveSetting.Off)
			{
				base.AccessibilityObject.RaiseLiveRegionChanged();
			}
		}

		// Token: 0x060027B1 RID: 10161 RVA: 0x000B99D0 File Offset: 0x000B7BD0
		protected virtual void OnTextAlignChanged(EventArgs e)
		{
			EventHandler eventHandler = base.Events[Label.EVENT_TEXTALIGNCHANGED] as EventHandler;
			if (eventHandler != null)
			{
				eventHandler(this, e);
			}
		}

		// Token: 0x060027B2 RID: 10162 RVA: 0x000B99FE File Offset: 0x000B7BFE
		protected override void OnPaddingChanged(EventArgs e)
		{
			base.OnPaddingChanged(e);
			this.AdjustSize();
		}

		// Token: 0x060027B3 RID: 10163 RVA: 0x000B9A10 File Offset: 0x000B7C10
		protected override void OnPaint(PaintEventArgs e)
		{
			this.Animate();
			ImageAnimator.UpdateFrames(this.Image);
			Rectangle rectangle = LayoutUtils.DeflateRect(base.ClientRectangle, base.Padding);
			Image image = this.Image;
			if (image != null)
			{
				this.DrawImage(e.Graphics, image, rectangle, base.RtlTranslateAlignment(this.ImageAlign));
			}
			IntPtr hdc = e.Graphics.GetHdc();
			Color nearestColor;
			try
			{
				using (WindowsGraphics windowsGraphics = WindowsGraphics.FromHdc(hdc))
				{
					nearestColor = windowsGraphics.GetNearestColor(base.Enabled ? this.ForeColor : base.DisabledColor);
				}
			}
			finally
			{
				e.Graphics.ReleaseHdc();
			}
			if (this.AutoEllipsis)
			{
				Rectangle clientRectangle = base.ClientRectangle;
				Size preferredSize = this.GetPreferredSize(new Size(clientRectangle.Width, clientRectangle.Height));
				this.showToolTip = (clientRectangle.Width < preferredSize.Width || clientRectangle.Height < preferredSize.Height);
			}
			else
			{
				this.showToolTip = false;
			}
			if (this.UseCompatibleTextRendering)
			{
				using (StringFormat stringFormat = this.CreateStringFormat())
				{
					if (base.Enabled)
					{
						using (Brush brush = new SolidBrush(nearestColor))
						{
							e.Graphics.DrawString(this.Text, this.Font, brush, rectangle, stringFormat);
							goto IL_1C6;
						}
					}
					ControlPaint.DrawStringDisabled(e.Graphics, this.Text, this.Font, nearestColor, rectangle, stringFormat);
					goto IL_1C6;
				}
			}
			TextFormatFlags flags = this.CreateTextFormatFlags();
			if (base.Enabled)
			{
				TextRenderer.DrawText(e.Graphics, this.Text, this.Font, rectangle, nearestColor, flags);
			}
			else
			{
				Color foreColor = TextRenderer.DisabledTextColor(this.BackColor);
				TextRenderer.DrawText(e.Graphics, this.Text, this.Font, rectangle, foreColor, flags);
			}
			IL_1C6:
			base.OnPaint(e);
		}

		// Token: 0x060027B4 RID: 10164 RVA: 0x0000704A File Offset: 0x0000524A
		internal virtual void OnAutoEllipsisChanged()
		{
		}

		// Token: 0x060027B5 RID: 10165 RVA: 0x000B9C20 File Offset: 0x000B7E20
		protected override void OnEnabledChanged(EventArgs e)
		{
			base.OnEnabledChanged(e);
			this.Animate();
		}

		// Token: 0x060027B6 RID: 10166 RVA: 0x000B9C2F File Offset: 0x000B7E2F
		protected override void OnParentChanged(EventArgs e)
		{
			base.OnParentChanged(e);
			if (this.SelfSizing)
			{
				this.AdjustSize();
			}
			this.Animate();
		}

		// Token: 0x060027B7 RID: 10167 RVA: 0x000B9C4C File Offset: 0x000B7E4C
		protected override void OnRightToLeftChanged(EventArgs e)
		{
			this.MeasureTextCache.InvalidateCache();
			base.OnRightToLeftChanged(e);
		}

		// Token: 0x060027B8 RID: 10168 RVA: 0x000B9C60 File Offset: 0x000B7E60
		protected override void OnVisibleChanged(EventArgs e)
		{
			base.OnVisibleChanged(e);
			this.Animate();
		}

		// Token: 0x060027B9 RID: 10169 RVA: 0x000B9C70 File Offset: 0x000B7E70
		internal override void PrintToMetaFileRecursive(HandleRef hDC, IntPtr lParam, Rectangle bounds)
		{
			base.PrintToMetaFileRecursive(hDC, lParam, bounds);
			using (new WindowsFormsUtils.DCMapping(hDC, bounds))
			{
				using (Graphics graphics = Graphics.FromHdcInternal(hDC.Handle))
				{
					ControlPaint.PrintBorder(graphics, new Rectangle(Point.Empty, base.Size), this.BorderStyle, Border3DStyle.SunkenOuter);
				}
			}
		}

		// Token: 0x060027BA RID: 10170 RVA: 0x000B9CF0 File Offset: 0x000B7EF0
		[UIPermission(SecurityAction.LinkDemand, Window = UIPermissionWindow.AllWindows)]
		protected internal override bool ProcessMnemonic(char charCode)
		{
			if (this.UseMnemonic && Control.IsMnemonic(charCode, this.Text) && this.CanProcessMnemonic())
			{
				Control parentInternal = this.ParentInternal;
				if (parentInternal != null)
				{
					IntSecurity.ModifyFocus.Assert();
					try
					{
						if (parentInternal.SelectNextControl(this, true, false, true, false) && !parentInternal.ContainsFocus)
						{
							parentInternal.Focus();
						}
					}
					finally
					{
						CodeAccessPermission.RevertAssert();
					}
				}
				return true;
			}
			return false;
		}

		// Token: 0x060027BB RID: 10171 RVA: 0x000B9D68 File Offset: 0x000B7F68
		protected override void SetBoundsCore(int x, int y, int width, int height, BoundsSpecified specified)
		{
			if ((specified & BoundsSpecified.Height) != BoundsSpecified.None)
			{
				this.requestedHeight = height;
			}
			if ((specified & BoundsSpecified.Width) != BoundsSpecified.None)
			{
				this.requestedWidth = width;
			}
			if (this.AutoSize && this.SelfSizing)
			{
				Size preferredSize = base.PreferredSize;
				width = preferredSize.Width;
				height = preferredSize.Height;
			}
			base.SetBoundsCore(x, y, width, height, specified);
		}

		// Token: 0x060027BC RID: 10172 RVA: 0x000B9DC6 File Offset: 0x000B7FC6
		private void ResetImage()
		{
			this.Image = null;
		}

		// Token: 0x060027BD RID: 10173 RVA: 0x000B9DCF File Offset: 0x000B7FCF
		private bool ShouldSerializeImage()
		{
			return base.Properties.GetObject(Label.PropImage) != null;
		}

		// Token: 0x060027BE RID: 10174 RVA: 0x000B9DE4 File Offset: 0x000B7FE4
		internal void SetToolTip(ToolTip toolTip)
		{
			if (toolTip != null && !this.controlToolTip)
			{
				this.controlToolTip = true;
			}
		}

		// Token: 0x170009A4 RID: 2468
		// (get) Token: 0x060027BF RID: 10175 RVA: 0x00020CFB File Offset: 0x0001EEFB
		internal override bool SupportsUiaProviders
		{
			get
			{
				return AccessibilityImprovements.Level3 && !base.DesignMode;
			}
		}

		// Token: 0x060027C0 RID: 10176 RVA: 0x000B9DF8 File Offset: 0x000B7FF8
		public override string ToString()
		{
			string str = base.ToString();
			return str + ", Text: " + this.Text;
		}

		// Token: 0x060027C1 RID: 10177 RVA: 0x000B9E20 File Offset: 0x000B8020
		[SecurityPermission(SecurityAction.LinkDemand, Flags = SecurityPermissionFlag.UnmanagedCode)]
		protected override void WndProc(ref Message m)
		{
			int msg = m.Msg;
			if (msg == 132)
			{
				Rectangle rectangle = base.RectangleToScreen(new Rectangle(0, 0, base.Width, base.Height));
				Point pt = new Point((int)((long)m.LParam));
				m.Result = (IntPtr)(rectangle.Contains(pt) ? 1 : 0);
				return;
			}
			base.WndProc(ref m);
		}

		// Token: 0x060027C2 RID: 10178 RVA: 0x000B9E8A File Offset: 0x000B808A
		protected override void RescaleConstantsForDpi(int deviceDpiOld, int deviceDpiNew)
		{
			base.RescaleConstantsForDpi(deviceDpiOld, deviceDpiNew);
			if (!DpiHelper.EnableDpiChangedHighDpiImprovements)
			{
				return;
			}
			this.MeasureTextCache.InvalidateCache();
		}

		// Token: 0x04001157 RID: 4439
		private static readonly object EVENT_TEXTALIGNCHANGED = new object();

		// Token: 0x04001158 RID: 4440
		private static readonly BitVector32.Section StateUseMnemonic = BitVector32.CreateSection(1);

		// Token: 0x04001159 RID: 4441
		private static readonly BitVector32.Section StateAutoSize = BitVector32.CreateSection(1, Label.StateUseMnemonic);

		// Token: 0x0400115A RID: 4442
		private static readonly BitVector32.Section StateAnimating = BitVector32.CreateSection(1, Label.StateAutoSize);

		// Token: 0x0400115B RID: 4443
		private static readonly BitVector32.Section StateFlatStyle = BitVector32.CreateSection(3, Label.StateAnimating);

		// Token: 0x0400115C RID: 4444
		private static readonly BitVector32.Section StateBorderStyle = BitVector32.CreateSection(2, Label.StateFlatStyle);

		// Token: 0x0400115D RID: 4445
		private static readonly BitVector32.Section StateAutoEllipsis = BitVector32.CreateSection(1, Label.StateBorderStyle);

		// Token: 0x0400115E RID: 4446
		private static readonly int PropImageList = PropertyStore.CreateKey();

		// Token: 0x0400115F RID: 4447
		private static readonly int PropImage = PropertyStore.CreateKey();

		// Token: 0x04001160 RID: 4448
		private static readonly int PropTextAlign = PropertyStore.CreateKey();

		// Token: 0x04001161 RID: 4449
		private static readonly int PropImageAlign = PropertyStore.CreateKey();

		// Token: 0x04001162 RID: 4450
		private static readonly int PropImageIndex = PropertyStore.CreateKey();

		// Token: 0x04001163 RID: 4451
		private BitVector32 labelState;

		// Token: 0x04001164 RID: 4452
		private int requestedHeight;

		// Token: 0x04001165 RID: 4453
		private int requestedWidth;

		// Token: 0x04001166 RID: 4454
		private LayoutUtils.MeasureTextCache textMeasurementCache;

		// Token: 0x04001167 RID: 4455
		internal bool showToolTip;

		// Token: 0x04001168 RID: 4456
		private ToolTip textToolTip;

		// Token: 0x04001169 RID: 4457
		private bool controlToolTip;

		// Token: 0x0400116A RID: 4458
		private AutomationLiveSetting liveSetting;

		// Token: 0x020005FC RID: 1532
		[ComVisible(true)]
		internal class LabelAccessibleObject : Control.ControlAccessibleObject
		{
			// Token: 0x06005BEF RID: 23535 RVA: 0x000937C2 File Offset: 0x000919C2
			public LabelAccessibleObject(Label owner) : base(owner)
			{
			}

			// Token: 0x17001605 RID: 5637
			// (get) Token: 0x06005BF0 RID: 23536 RVA: 0x0018044C File Offset: 0x0017E64C
			public override AccessibleRole Role
			{
				get
				{
					AccessibleRole accessibleRole = base.Owner.AccessibleRole;
					if (accessibleRole != AccessibleRole.Default)
					{
						return accessibleRole;
					}
					return AccessibleRole.StaticText;
				}
			}

			// Token: 0x06005BF1 RID: 23537 RVA: 0x000937CB File Offset: 0x000919CB
			internal override bool IsIAccessibleExSupported()
			{
				return AccessibilityImprovements.Level3 || base.IsIAccessibleExSupported();
			}

			// Token: 0x06005BF2 RID: 23538 RVA: 0x0017E3D5 File Offset: 0x0017C5D5
			internal override bool IsPatternSupported(int patternId)
			{
				return (AccessibilityImprovements.Level3 && patternId == 10018) || base.IsPatternSupported(patternId);
			}

			// Token: 0x06005BF3 RID: 23539 RVA: 0x0018046D File Offset: 0x0017E66D
			internal override object GetPropertyValue(int propertyID)
			{
				if (AccessibilityImprovements.Level3 && propertyID == 30005)
				{
					return this.Name;
				}
				if (propertyID == 30003)
				{
					return 50020;
				}
				return base.GetPropertyValue(propertyID);
			}
		}
	}
}
