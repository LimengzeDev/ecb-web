using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Design;
using System.Globalization;
using System.Runtime.InteropServices;
using System.Security;
using System.Security.Permissions;
using System.Windows.Forms.ButtonInternal;
using System.Windows.Forms.Layout;

namespace System.Windows.Forms
{
	// Token: 0x02000133 RID: 307
	[ComVisible(true)]
	[ClassInterface(ClassInterfaceType.AutoDispatch)]
	[Designer("System.Windows.Forms.Design.ButtonBaseDesigner, System.Design, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a")]
	public abstract class ButtonBase : Control
	{
		// Token: 0x0600091A RID: 2330 RVA: 0x0001BA3C File Offset: 0x00019C3C
		protected ButtonBase()
		{
			base.SetStyle(ControlStyles.Opaque | ControlStyles.ResizeRedraw | ControlStyles.StandardClick | ControlStyles.SupportsTransparentBackColor | ControlStyles.CacheText | ControlStyles.OptimizedDoubleBuffer, true);
			base.SetState2(2048, true);
			base.SetStyle(ControlStyles.UserPaint | ControlStyles.UserMouse, this.OwnerDraw);
			this.SetFlag(128, true);
			this.SetFlag(256, false);
		}

		// Token: 0x17000296 RID: 662
		// (get) Token: 0x0600091B RID: 2331 RVA: 0x0001BAB9 File Offset: 0x00019CB9
		// (set) Token: 0x0600091C RID: 2332 RVA: 0x0001BAC3 File Offset: 0x00019CC3
		[SRCategory("CatBehavior")]
		[DefaultValue(false)]
		[Browsable(true)]
		[EditorBrowsable(EditorBrowsableState.Always)]
		[SRDescription("ButtonAutoEllipsisDescr")]
		public bool AutoEllipsis
		{
			get
			{
				return this.GetFlag(32);
			}
			set
			{
				if (this.AutoEllipsis != value)
				{
					this.SetFlag(32, value);
					if (value && this.textToolTip == null)
					{
						this.textToolTip = new ToolTip();
					}
					base.Invalidate();
				}
			}
		}

		// Token: 0x17000297 RID: 663
		// (get) Token: 0x0600091D RID: 2333 RVA: 0x0001BAF3 File Offset: 0x00019CF3
		// (set) Token: 0x0600091E RID: 2334 RVA: 0x0001BAFB File Offset: 0x00019CFB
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
				base.AutoSize = value;
				if (value)
				{
					this.AutoEllipsis = false;
				}
			}
		}

		// Token: 0x14000049 RID: 73
		// (add) Token: 0x0600091F RID: 2335 RVA: 0x0001BB0E File Offset: 0x00019D0E
		// (remove) Token: 0x06000920 RID: 2336 RVA: 0x0001BB17 File Offset: 0x00019D17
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

		// Token: 0x17000298 RID: 664
		// (get) Token: 0x06000921 RID: 2337 RVA: 0x00012091 File Offset: 0x00010291
		// (set) Token: 0x06000922 RID: 2338 RVA: 0x0001BB20 File Offset: 0x00019D20
		[SRCategory("CatAppearance")]
		[SRDescription("ControlBackColorDescr")]
		public override Color BackColor
		{
			get
			{
				return base.BackColor;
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

		// Token: 0x17000299 RID: 665
		// (get) Token: 0x06000923 RID: 2339 RVA: 0x00012135 File Offset: 0x00010335
		protected override Size DefaultSize
		{
			get
			{
				return new Size(75, 23);
			}
		}

		// Token: 0x1700029A RID: 666
		// (get) Token: 0x06000924 RID: 2340 RVA: 0x0001BB74 File Offset: 0x00019D74
		protected override CreateParams CreateParams
		{
			[SecurityPermission(SecurityAction.LinkDemand, Flags = SecurityPermissionFlag.UnmanagedCode)]
			get
			{
				CreateParams createParams = base.CreateParams;
				if (!this.OwnerDraw)
				{
					createParams.ExStyle &= -4097;
					createParams.Style |= 8192;
					if (this.IsDefault)
					{
						createParams.Style |= 1;
					}
					ContentAlignment contentAlignment = base.RtlTranslateContent(this.TextAlign);
					if ((contentAlignment & WindowsFormsUtils.AnyLeftAlign) != (ContentAlignment)0)
					{
						createParams.Style |= 256;
					}
					else if ((contentAlignment & WindowsFormsUtils.AnyRightAlign) != (ContentAlignment)0)
					{
						createParams.Style |= 512;
					}
					else
					{
						createParams.Style |= 768;
					}
					if ((contentAlignment & WindowsFormsUtils.AnyTopAlign) != (ContentAlignment)0)
					{
						createParams.Style |= 1024;
					}
					else if ((contentAlignment & WindowsFormsUtils.AnyBottomAlign) != (ContentAlignment)0)
					{
						createParams.Style |= 2048;
					}
					else
					{
						createParams.Style |= 3072;
					}
				}
				return createParams;
			}
		}

		// Token: 0x1700029B RID: 667
		// (get) Token: 0x06000925 RID: 2341 RVA: 0x0001BC73 File Offset: 0x00019E73
		protected override ImeMode DefaultImeMode
		{
			get
			{
				return ImeMode.Disable;
			}
		}

		// Token: 0x1700029C RID: 668
		// (get) Token: 0x06000926 RID: 2342 RVA: 0x0001BC76 File Offset: 0x00019E76
		// (set) Token: 0x06000927 RID: 2343 RVA: 0x0001BC80 File Offset: 0x00019E80
		protected internal bool IsDefault
		{
			get
			{
				return this.GetFlag(64);
			}
			set
			{
				if (this.GetFlag(64) != value)
				{
					this.SetFlag(64, value);
					if (base.IsHandleCreated)
					{
						if (this.OwnerDraw)
						{
							base.Invalidate();
							return;
						}
						base.UpdateStyles();
					}
				}
			}
		}

		// Token: 0x1700029D RID: 669
		// (get) Token: 0x06000928 RID: 2344 RVA: 0x0001BCB3 File Offset: 0x00019EB3
		// (set) Token: 0x06000929 RID: 2345 RVA: 0x0001BCBC File Offset: 0x00019EBC
		[SRCategory("CatAppearance")]
		[DefaultValue(FlatStyle.Standard)]
		[Localizable(true)]
		[SRDescription("ButtonFlatStyleDescr")]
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
				LayoutTransaction.DoLayoutIf(this.AutoSize, this.ParentInternal, this, PropertyNames.FlatStyle);
				base.Invalidate();
				this.UpdateOwnerDraw();
			}
		}

		// Token: 0x1700029E RID: 670
		// (get) Token: 0x0600092A RID: 2346 RVA: 0x0001BD19 File Offset: 0x00019F19
		[Browsable(true)]
		[SRCategory("CatAppearance")]
		[SRDescription("ButtonFlatAppearance")]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		public FlatButtonAppearance FlatAppearance
		{
			get
			{
				if (this.flatAppearance == null)
				{
					this.flatAppearance = new FlatButtonAppearance(this);
				}
				return this.flatAppearance;
			}
		}

		// Token: 0x1700029F RID: 671
		// (get) Token: 0x0600092B RID: 2347 RVA: 0x0001BD38 File Offset: 0x00019F38
		// (set) Token: 0x0600092C RID: 2348 RVA: 0x0001BDA4 File Offset: 0x00019FA4
		[SRDescription("ButtonImageDescr")]
		[Localizable(true)]
		[SRCategory("CatAppearance")]
		public Image Image
		{
			get
			{
				if (this.image == null && this.imageList != null)
				{
					int num = this.imageIndex.ActualIndex;
					if (num >= this.imageList.Images.Count)
					{
						num = this.imageList.Images.Count - 1;
					}
					if (num >= 0)
					{
						return this.imageList.Images[num];
					}
				}
				return this.image;
			}
			set
			{
				if (this.Image != value)
				{
					this.StopAnimate();
					this.image = value;
					if (this.image != null)
					{
						this.ImageIndex = -1;
						this.ImageList = null;
					}
					LayoutTransaction.DoLayoutIf(this.AutoSize, this.ParentInternal, this, PropertyNames.Image);
					this.Animate();
					base.Invalidate();
				}
			}
		}

		// Token: 0x170002A0 RID: 672
		// (get) Token: 0x0600092D RID: 2349 RVA: 0x0001BE00 File Offset: 0x0001A000
		// (set) Token: 0x0600092E RID: 2350 RVA: 0x0001BE08 File Offset: 0x0001A008
		[DefaultValue(ContentAlignment.MiddleCenter)]
		[Localizable(true)]
		[SRDescription("ButtonImageAlignDescr")]
		[SRCategory("CatAppearance")]
		public ContentAlignment ImageAlign
		{
			get
			{
				return this.imageAlign;
			}
			set
			{
				if (!WindowsFormsUtils.EnumValidator.IsValidContentAlignment(value))
				{
					throw new InvalidEnumArgumentException("value", (int)value, typeof(ContentAlignment));
				}
				if (value != this.imageAlign)
				{
					this.imageAlign = value;
					LayoutTransaction.DoLayoutIf(this.AutoSize, this.ParentInternal, this, PropertyNames.ImageAlign);
					base.Invalidate();
				}
			}
		}

		// Token: 0x170002A1 RID: 673
		// (get) Token: 0x0600092F RID: 2351 RVA: 0x0001BE60 File Offset: 0x0001A060
		// (set) Token: 0x06000930 RID: 2352 RVA: 0x0001BEC0 File Offset: 0x0001A0C0
		[TypeConverter(typeof(ImageIndexConverter))]
		[Editor("System.Windows.Forms.Design.ImageIndexEditor, System.Design, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a", typeof(UITypeEditor))]
		[Localizable(true)]
		[DefaultValue(-1)]
		[RefreshProperties(RefreshProperties.Repaint)]
		[SRDescription("ButtonImageIndexDescr")]
		[SRCategory("CatAppearance")]
		public int ImageIndex
		{
			get
			{
				if (this.imageIndex.Index != -1 && this.imageList != null && this.imageIndex.Index >= this.imageList.Images.Count)
				{
					return this.imageList.Images.Count - 1;
				}
				return this.imageIndex.Index;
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
				if (this.imageIndex.Index != value)
				{
					if (value != -1)
					{
						this.image = null;
					}
					this.imageIndex.Index = value;
					base.Invalidate();
				}
			}
		}

		// Token: 0x170002A2 RID: 674
		// (get) Token: 0x06000931 RID: 2353 RVA: 0x0001BF3F File Offset: 0x0001A13F
		// (set) Token: 0x06000932 RID: 2354 RVA: 0x0001BF4C File Offset: 0x0001A14C
		[TypeConverter(typeof(ImageKeyConverter))]
		[Editor("System.Windows.Forms.Design.ImageIndexEditor, System.Design, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a", typeof(UITypeEditor))]
		[Localizable(true)]
		[DefaultValue("")]
		[RefreshProperties(RefreshProperties.Repaint)]
		[SRDescription("ButtonImageIndexDescr")]
		[SRCategory("CatAppearance")]
		public string ImageKey
		{
			get
			{
				return this.imageIndex.Key;
			}
			set
			{
				if (this.imageIndex.Key != value)
				{
					if (value != null)
					{
						this.image = null;
					}
					this.imageIndex.Key = value;
					base.Invalidate();
				}
			}
		}

		// Token: 0x170002A3 RID: 675
		// (get) Token: 0x06000933 RID: 2355 RVA: 0x0001BF7D File Offset: 0x0001A17D
		// (set) Token: 0x06000934 RID: 2356 RVA: 0x0001BF88 File Offset: 0x0001A188
		[DefaultValue(null)]
		[SRDescription("ButtonImageListDescr")]
		[RefreshProperties(RefreshProperties.Repaint)]
		[SRCategory("CatAppearance")]
		public ImageList ImageList
		{
			get
			{
				return this.imageList;
			}
			set
			{
				if (this.imageList != value)
				{
					EventHandler value2 = new EventHandler(this.ImageListRecreateHandle);
					EventHandler value3 = new EventHandler(this.DetachImageList);
					if (this.imageList != null)
					{
						this.imageList.RecreateHandle -= value2;
						this.imageList.Disposed -= value3;
					}
					if (value != null)
					{
						this.image = null;
					}
					this.imageList = value;
					this.imageIndex.ImageList = value;
					if (value != null)
					{
						value.RecreateHandle += value2;
						value.Disposed += value3;
					}
					base.Invalidate();
				}
			}
		}

		// Token: 0x170002A4 RID: 676
		// (get) Token: 0x06000935 RID: 2357 RVA: 0x000120C4 File Offset: 0x000102C4
		// (set) Token: 0x06000936 RID: 2358 RVA: 0x000120CC File Offset: 0x000102CC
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

		// Token: 0x1400004A RID: 74
		// (add) Token: 0x06000937 RID: 2359 RVA: 0x0001C00C File Offset: 0x0001A20C
		// (remove) Token: 0x06000938 RID: 2360 RVA: 0x0001C015 File Offset: 0x0001A215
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

		// Token: 0x170002A5 RID: 677
		// (get) Token: 0x06000939 RID: 2361 RVA: 0x0000E244 File Offset: 0x0000C444
		internal override bool IsMnemonicsListenerAxSourced
		{
			get
			{
				return true;
			}
		}

		// Token: 0x170002A6 RID: 678
		// (get) Token: 0x0600093A RID: 2362 RVA: 0x0001C01E File Offset: 0x0001A21E
		internal virtual Rectangle OverChangeRectangle
		{
			get
			{
				if (this.FlatStyle == FlatStyle.Standard)
				{
					return new Rectangle(-1, -1, 1, 1);
				}
				return base.ClientRectangle;
			}
		}

		// Token: 0x170002A7 RID: 679
		// (get) Token: 0x0600093B RID: 2363 RVA: 0x0001C039 File Offset: 0x0001A239
		internal bool OwnerDraw
		{
			get
			{
				return this.FlatStyle != FlatStyle.System;
			}
		}

		// Token: 0x170002A8 RID: 680
		// (get) Token: 0x0600093C RID: 2364 RVA: 0x0001C047 File Offset: 0x0001A247
		internal virtual Rectangle DownChangeRectangle
		{
			get
			{
				return base.ClientRectangle;
			}
		}

		// Token: 0x170002A9 RID: 681
		// (get) Token: 0x0600093D RID: 2365 RVA: 0x0001C04F File Offset: 0x0001A24F
		internal bool MouseIsPressed
		{
			get
			{
				return this.GetFlag(4);
			}
		}

		// Token: 0x170002AA RID: 682
		// (get) Token: 0x0600093E RID: 2366 RVA: 0x0001C058 File Offset: 0x0001A258
		internal bool MouseIsDown
		{
			get
			{
				return this.GetFlag(2);
			}
		}

		// Token: 0x170002AB RID: 683
		// (get) Token: 0x0600093F RID: 2367 RVA: 0x0001C061 File Offset: 0x0001A261
		internal bool MouseIsOver
		{
			get
			{
				return this.GetFlag(1);
			}
		}

		// Token: 0x170002AC RID: 684
		// (get) Token: 0x06000940 RID: 2368 RVA: 0x0001C06A File Offset: 0x0001A26A
		// (set) Token: 0x06000941 RID: 2369 RVA: 0x0001C077 File Offset: 0x0001A277
		internal bool ShowToolTip
		{
			get
			{
				return this.GetFlag(256);
			}
			set
			{
				this.SetFlag(256, value);
			}
		}

		// Token: 0x170002AD RID: 685
		// (get) Token: 0x06000942 RID: 2370 RVA: 0x0001C085 File Offset: 0x0001A285
		// (set) Token: 0x06000943 RID: 2371 RVA: 0x0001C08D File Offset: 0x0001A28D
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

		// Token: 0x170002AE RID: 686
		// (get) Token: 0x06000944 RID: 2372 RVA: 0x0001C096 File Offset: 0x0001A296
		// (set) Token: 0x06000945 RID: 2373 RVA: 0x0001C0A0 File Offset: 0x0001A2A0
		[DefaultValue(ContentAlignment.MiddleCenter)]
		[Localizable(true)]
		[SRDescription("ButtonTextAlignDescr")]
		[SRCategory("CatAppearance")]
		public virtual ContentAlignment TextAlign
		{
			get
			{
				return this.textAlign;
			}
			set
			{
				if (!WindowsFormsUtils.EnumValidator.IsValidContentAlignment(value))
				{
					throw new InvalidEnumArgumentException("value", (int)value, typeof(ContentAlignment));
				}
				if (value != this.textAlign)
				{
					this.textAlign = value;
					LayoutTransaction.DoLayoutIf(this.AutoSize, this.ParentInternal, this, PropertyNames.TextAlign);
					if (this.OwnerDraw)
					{
						base.Invalidate();
						return;
					}
					base.UpdateStyles();
				}
			}
		}

		// Token: 0x170002AF RID: 687
		// (get) Token: 0x06000946 RID: 2374 RVA: 0x0001C107 File Offset: 0x0001A307
		// (set) Token: 0x06000947 RID: 2375 RVA: 0x0001C110 File Offset: 0x0001A310
		[DefaultValue(TextImageRelation.Overlay)]
		[Localizable(true)]
		[SRDescription("ButtonTextImageRelationDescr")]
		[SRCategory("CatAppearance")]
		public TextImageRelation TextImageRelation
		{
			get
			{
				return this.textImageRelation;
			}
			set
			{
				if (!WindowsFormsUtils.EnumValidator.IsValidTextImageRelation(value))
				{
					throw new InvalidEnumArgumentException("value", (int)value, typeof(TextImageRelation));
				}
				if (value != this.TextImageRelation)
				{
					this.textImageRelation = value;
					LayoutTransaction.DoLayoutIf(this.AutoSize, this.ParentInternal, this, PropertyNames.TextImageRelation);
					base.Invalidate();
				}
			}
		}

		// Token: 0x170002B0 RID: 688
		// (get) Token: 0x06000948 RID: 2376 RVA: 0x0001C168 File Offset: 0x0001A368
		// (set) Token: 0x06000949 RID: 2377 RVA: 0x0001C175 File Offset: 0x0001A375
		[SRDescription("ButtonUseMnemonicDescr")]
		[DefaultValue(true)]
		[SRCategory("CatAppearance")]
		public bool UseMnemonic
		{
			get
			{
				return this.GetFlag(128);
			}
			set
			{
				this.SetFlag(128, value);
				LayoutTransaction.DoLayoutIf(this.AutoSize, this.ParentInternal, this, PropertyNames.Text);
				base.Invalidate();
			}
		}

		// Token: 0x0600094A RID: 2378 RVA: 0x0001C1A0 File Offset: 0x0001A3A0
		private void Animate()
		{
			this.Animate(!base.DesignMode && base.Visible && base.Enabled && this.ParentInternal != null);
		}

		// Token: 0x0600094B RID: 2379 RVA: 0x0001C1CC File Offset: 0x0001A3CC
		private void StopAnimate()
		{
			this.Animate(false);
		}

		// Token: 0x0600094C RID: 2380 RVA: 0x0001C1D8 File Offset: 0x0001A3D8
		private void Animate(bool animate)
		{
			if (animate != this.GetFlag(16))
			{
				if (animate)
				{
					if (this.image != null)
					{
						ImageAnimator.Animate(this.image, new EventHandler(this.OnFrameChanged));
						this.SetFlag(16, animate);
						return;
					}
				}
				else if (this.image != null)
				{
					ImageAnimator.StopAnimate(this.image, new EventHandler(this.OnFrameChanged));
					this.SetFlag(16, animate);
				}
			}
		}

		// Token: 0x0600094D RID: 2381 RVA: 0x0001C244 File Offset: 0x0001A444
		protected override AccessibleObject CreateAccessibilityInstance()
		{
			return new ButtonBase.ButtonBaseAccessibleObject(this);
		}

		// Token: 0x0600094E RID: 2382 RVA: 0x0001C24C File Offset: 0x0001A44C
		private void DetachImageList(object sender, EventArgs e)
		{
			this.ImageList = null;
		}

		// Token: 0x0600094F RID: 2383 RVA: 0x0001C258 File Offset: 0x0001A458
		protected override void Dispose(bool disposing)
		{
			if (disposing)
			{
				this.StopAnimate();
				if (this.imageList != null)
				{
					this.imageList.Disposed -= this.DetachImageList;
				}
				if (this.textToolTip != null)
				{
					this.textToolTip.Dispose();
					this.textToolTip = null;
				}
			}
			base.Dispose(disposing);
		}

		// Token: 0x06000950 RID: 2384 RVA: 0x0001C2AE File Offset: 0x0001A4AE
		private bool GetFlag(int flag)
		{
			return (this.state & flag) == flag;
		}

		// Token: 0x06000951 RID: 2385 RVA: 0x0001C2BB File Offset: 0x0001A4BB
		private void ImageListRecreateHandle(object sender, EventArgs e)
		{
			if (base.IsHandleCreated)
			{
				base.Invalidate();
			}
		}

		// Token: 0x06000952 RID: 2386 RVA: 0x0001C2CB File Offset: 0x0001A4CB
		protected override void OnGotFocus(EventArgs e)
		{
			base.OnGotFocus(e);
			base.Invalidate();
		}

		// Token: 0x06000953 RID: 2387 RVA: 0x0001C2DA File Offset: 0x0001A4DA
		protected override void OnLostFocus(EventArgs e)
		{
			base.OnLostFocus(e);
			this.SetFlag(2, false);
			base.CaptureInternal = false;
			base.Invalidate();
		}

		// Token: 0x06000954 RID: 2388 RVA: 0x0001C2F8 File Offset: 0x0001A4F8
		protected override void OnMouseEnter(EventArgs eventargs)
		{
			this.SetFlag(1, true);
			base.Invalidate();
			if (!base.DesignMode && this.AutoEllipsis && this.ShowToolTip && this.textToolTip != null)
			{
				IntSecurity.AllWindows.Assert();
				try
				{
					this.textToolTip.Show(WindowsFormsUtils.TextWithoutMnemonics(this.Text), this);
				}
				finally
				{
					CodeAccessPermission.RevertAssert();
				}
			}
			base.OnMouseEnter(eventargs);
		}

		// Token: 0x06000955 RID: 2389 RVA: 0x0001C374 File Offset: 0x0001A574
		protected override void OnMouseLeave(EventArgs eventargs)
		{
			this.SetFlag(1, false);
			if (this.textToolTip != null)
			{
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
			base.Invalidate();
			base.OnMouseLeave(eventargs);
		}

		// Token: 0x06000956 RID: 2390 RVA: 0x0001C3CC File Offset: 0x0001A5CC
		protected override void OnMouseMove(MouseEventArgs mevent)
		{
			if (mevent.Button != MouseButtons.None && this.GetFlag(4))
			{
				if (!base.ClientRectangle.Contains(mevent.X, mevent.Y))
				{
					if (this.GetFlag(2))
					{
						this.SetFlag(2, false);
						base.Invalidate(this.DownChangeRectangle);
					}
				}
				else if (!this.GetFlag(2))
				{
					this.SetFlag(2, true);
					base.Invalidate(this.DownChangeRectangle);
				}
			}
			base.OnMouseMove(mevent);
		}

		// Token: 0x06000957 RID: 2391 RVA: 0x0001C449 File Offset: 0x0001A649
		protected override void OnMouseDown(MouseEventArgs mevent)
		{
			if (mevent.Button == MouseButtons.Left)
			{
				this.SetFlag(2, true);
				this.SetFlag(4, true);
				base.Invalidate(this.DownChangeRectangle);
			}
			base.OnMouseDown(mevent);
		}

		// Token: 0x06000958 RID: 2392 RVA: 0x0001C47B File Offset: 0x0001A67B
		protected override void OnMouseUp(MouseEventArgs mevent)
		{
			base.OnMouseUp(mevent);
		}

		// Token: 0x06000959 RID: 2393 RVA: 0x0001C484 File Offset: 0x0001A684
		protected void ResetFlagsandPaint()
		{
			this.SetFlag(4, false);
			this.SetFlag(2, false);
			base.Invalidate(this.DownChangeRectangle);
			base.Update();
		}

		// Token: 0x0600095A RID: 2394 RVA: 0x0001C4A8 File Offset: 0x0001A6A8
		private void PaintControl(PaintEventArgs pevent)
		{
			this.Adapter.Paint(pevent);
		}

		// Token: 0x0600095B RID: 2395 RVA: 0x0001C4B6 File Offset: 0x0001A6B6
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

		// Token: 0x0600095C RID: 2396 RVA: 0x0001C4E4 File Offset: 0x0001A6E4
		internal override Size GetPreferredSizeCore(Size proposedConstraints)
		{
			Size preferredSizeCore = this.Adapter.GetPreferredSizeCore(proposedConstraints);
			return LayoutUtils.UnionSizes(preferredSizeCore + base.Padding.Size, this.MinimumSize);
		}

		// Token: 0x170002B1 RID: 689
		// (get) Token: 0x0600095D RID: 2397 RVA: 0x0001C520 File Offset: 0x0001A720
		internal ButtonBaseAdapter Adapter
		{
			get
			{
				if (this._adapter == null || this.FlatStyle != this._cachedAdapterType)
				{
					switch (this.FlatStyle)
					{
					case FlatStyle.Flat:
						this._adapter = this.CreateFlatAdapter();
						break;
					case FlatStyle.Popup:
						this._adapter = this.CreatePopupAdapter();
						break;
					case FlatStyle.Standard:
						this._adapter = this.CreateStandardAdapter();
						break;
					}
					this._cachedAdapterType = this.FlatStyle;
				}
				return this._adapter;
			}
		}

		// Token: 0x0600095E RID: 2398 RVA: 0x0000DE8C File Offset: 0x0000C08C
		internal virtual ButtonBaseAdapter CreateFlatAdapter()
		{
			return null;
		}

		// Token: 0x0600095F RID: 2399 RVA: 0x0000DE8C File Offset: 0x0000C08C
		internal virtual ButtonBaseAdapter CreatePopupAdapter()
		{
			return null;
		}

		// Token: 0x06000960 RID: 2400 RVA: 0x0000DE8C File Offset: 0x0000C08C
		internal virtual ButtonBaseAdapter CreateStandardAdapter()
		{
			return null;
		}

		// Token: 0x06000961 RID: 2401 RVA: 0x0001C598 File Offset: 0x0001A798
		internal virtual StringFormat CreateStringFormat()
		{
			if (this.Adapter == null)
			{
				return new StringFormat();
			}
			return this.Adapter.CreateStringFormat();
		}

		// Token: 0x06000962 RID: 2402 RVA: 0x0001C5B3 File Offset: 0x0001A7B3
		internal virtual TextFormatFlags CreateTextFormatFlags()
		{
			if (this.Adapter == null)
			{
				return TextFormatFlags.Default;
			}
			return this.Adapter.CreateTextFormatFlags();
		}

		// Token: 0x06000963 RID: 2403 RVA: 0x0001C5CC File Offset: 0x0001A7CC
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

		// Token: 0x06000964 RID: 2404 RVA: 0x0001C622 File Offset: 0x0001A822
		protected override void OnEnabledChanged(EventArgs e)
		{
			base.OnEnabledChanged(e);
			this.Animate();
			if (!base.Enabled)
			{
				this.SetFlag(2, false);
				this.SetFlag(1, false);
				base.Invalidate();
			}
		}

		// Token: 0x06000965 RID: 2405 RVA: 0x0001C650 File Offset: 0x0001A850
		protected override void OnTextChanged(EventArgs e)
		{
			using (LayoutTransaction.CreateTransactionIf(this.AutoSize, this.ParentInternal, this, PropertyNames.Text))
			{
				base.OnTextChanged(e);
				base.Invalidate();
			}
		}

		// Token: 0x06000966 RID: 2406 RVA: 0x0001C6A0 File Offset: 0x0001A8A0
		protected override void OnKeyDown(KeyEventArgs kevent)
		{
			if (kevent.KeyData == Keys.Space)
			{
				if (!this.GetFlag(2))
				{
					this.SetFlag(2, true);
					if (!this.OwnerDraw)
					{
						base.SendMessage(243, 1, 0);
					}
					base.Invalidate(this.DownChangeRectangle);
				}
				kevent.Handled = true;
			}
			base.OnKeyDown(kevent);
		}

		// Token: 0x06000967 RID: 2407 RVA: 0x0001C6F8 File Offset: 0x0001A8F8
		protected override void OnKeyUp(KeyEventArgs kevent)
		{
			if (this.GetFlag(2) && !base.ValidationCancelled)
			{
				if (this.OwnerDraw)
				{
					this.ResetFlagsandPaint();
				}
				else
				{
					this.SetFlag(4, false);
					this.SetFlag(2, false);
					base.SendMessage(243, 0, 0);
				}
				if (kevent.KeyCode == Keys.Return || kevent.KeyCode == Keys.Space)
				{
					this.OnClick(EventArgs.Empty);
				}
				kevent.Handled = true;
			}
			base.OnKeyUp(kevent);
		}

		// Token: 0x06000968 RID: 2408 RVA: 0x0001C774 File Offset: 0x0001A974
		protected override void OnPaint(PaintEventArgs pevent)
		{
			if (this.AutoEllipsis)
			{
				Size preferredSize = base.PreferredSize;
				this.ShowToolTip = (base.ClientRectangle.Width < preferredSize.Width || base.ClientRectangle.Height < preferredSize.Height);
			}
			else
			{
				this.ShowToolTip = false;
			}
			if (base.GetStyle(ControlStyles.UserPaint))
			{
				this.Animate();
				ImageAnimator.UpdateFrames(this.Image);
				this.PaintControl(pevent);
			}
			base.OnPaint(pevent);
		}

		// Token: 0x06000969 RID: 2409 RVA: 0x0001C7F8 File Offset: 0x0001A9F8
		protected override void OnParentChanged(EventArgs e)
		{
			base.OnParentChanged(e);
			this.Animate();
		}

		// Token: 0x0600096A RID: 2410 RVA: 0x0001C807 File Offset: 0x0001AA07
		protected override void OnVisibleChanged(EventArgs e)
		{
			base.OnVisibleChanged(e);
			this.Animate();
		}

		// Token: 0x0600096B RID: 2411 RVA: 0x0001C816 File Offset: 0x0001AA16
		private void ResetImage()
		{
			this.Image = null;
		}

		// Token: 0x0600096C RID: 2412 RVA: 0x0001C820 File Offset: 0x0001AA20
		private void SetFlag(int flag, bool value)
		{
			bool flag2 = (this.state & flag) != 0;
			if (value)
			{
				this.state |= flag;
			}
			else
			{
				this.state &= ~flag;
			}
			if (this.OwnerDraw && (flag & 2) != 0 && value != flag2)
			{
				base.AccessibilityNotifyClients(AccessibleEvents.StateChange, -1);
			}
		}

		// Token: 0x0600096D RID: 2413 RVA: 0x0001C878 File Offset: 0x0001AA78
		private bool ShouldSerializeImage()
		{
			return this.image != null;
		}

		// Token: 0x0600096E RID: 2414 RVA: 0x0001C883 File Offset: 0x0001AA83
		private void UpdateOwnerDraw()
		{
			if (this.OwnerDraw != base.GetStyle(ControlStyles.UserPaint))
			{
				base.SetStyle(ControlStyles.UserPaint | ControlStyles.UserMouse, this.OwnerDraw);
				base.RecreateHandle();
			}
		}

		// Token: 0x170002B2 RID: 690
		// (get) Token: 0x0600096F RID: 2415 RVA: 0x0001C8AB File Offset: 0x0001AAAB
		// (set) Token: 0x06000970 RID: 2416 RVA: 0x0001C8B3 File Offset: 0x0001AAB3
		[DefaultValue(false)]
		[SRCategory("CatBehavior")]
		[SRDescription("UseCompatibleTextRenderingDescr")]
		public bool UseCompatibleTextRendering
		{
			get
			{
				return base.UseCompatibleTextRenderingInt;
			}
			set
			{
				base.UseCompatibleTextRenderingInt = value;
			}
		}

		// Token: 0x170002B3 RID: 691
		// (get) Token: 0x06000971 RID: 2417 RVA: 0x0000E244 File Offset: 0x0000C444
		internal override bool SupportsUseCompatibleTextRendering
		{
			get
			{
				return true;
			}
		}

		// Token: 0x170002B4 RID: 692
		// (get) Token: 0x06000972 RID: 2418 RVA: 0x0001C8BC File Offset: 0x0001AABC
		// (set) Token: 0x06000973 RID: 2419 RVA: 0x0001C8FB File Offset: 0x0001AAFB
		[SRCategory("CatAppearance")]
		[SRDescription("ButtonUseVisualStyleBackColorDescr")]
		public bool UseVisualStyleBackColor
		{
			get
			{
				return (this.isEnableVisualStyleBackgroundSet || (base.RawBackColor.IsEmpty && this.BackColor == SystemColors.Control)) && this.enableVisualStyleBackground;
			}
			set
			{
				this.isEnableVisualStyleBackgroundSet = true;
				this.enableVisualStyleBackground = value;
				base.Invalidate();
			}
		}

		// Token: 0x06000974 RID: 2420 RVA: 0x0001C911 File Offset: 0x0001AB11
		private void ResetUseVisualStyleBackColor()
		{
			this.isEnableVisualStyleBackgroundSet = false;
			this.enableVisualStyleBackground = true;
			base.Invalidate();
		}

		// Token: 0x06000975 RID: 2421 RVA: 0x0001C927 File Offset: 0x0001AB27
		private bool ShouldSerializeUseVisualStyleBackColor()
		{
			return this.isEnableVisualStyleBackgroundSet;
		}

		// Token: 0x06000976 RID: 2422 RVA: 0x0001C930 File Offset: 0x0001AB30
		[SecurityPermission(SecurityAction.LinkDemand, Flags = SecurityPermissionFlag.UnmanagedCode)]
		protected override void WndProc(ref Message m)
		{
			int msg = m.Msg;
			if (msg != 245)
			{
				if (this.OwnerDraw)
				{
					msg = m.Msg;
					if (msg > 243)
					{
						if (msg <= 517)
						{
							if (msg != 514 && msg != 517)
							{
								goto IL_E6;
							}
						}
						else if (msg != 520)
						{
							if (msg == 533)
							{
								goto IL_8C;
							}
							goto IL_E6;
						}
						try
						{
							this.SetFlag(8, true);
							base.WndProc(ref m);
							return;
						}
						finally
						{
							this.SetFlag(8, false);
						}
						goto IL_E6;
					}
					if (msg != 8 && msg != 31)
					{
						if (msg != 243)
						{
							goto IL_E6;
						}
						return;
					}
					IL_8C:
					if (!this.GetFlag(8) && this.GetFlag(4))
					{
						this.SetFlag(4, false);
						if (this.GetFlag(2))
						{
							this.SetFlag(2, false);
							base.Invalidate(this.DownChangeRectangle);
						}
					}
					base.WndProc(ref m);
					return;
					IL_E6:
					base.WndProc(ref m);
					return;
				}
				msg = m.Msg;
				if (msg == 8465)
				{
					if (NativeMethods.Util.HIWORD(m.WParam) == 0 && !base.ValidationCancelled)
					{
						this.OnClick(EventArgs.Empty);
						return;
					}
				}
				else
				{
					base.WndProc(ref m);
				}
				return;
			}
			if (this is IButtonControl)
			{
				((IButtonControl)this).PerformClick();
				return;
			}
			this.OnClick(EventArgs.Empty);
		}

		// Token: 0x04000677 RID: 1655
		private FlatStyle flatStyle = FlatStyle.Standard;

		// Token: 0x04000678 RID: 1656
		private ContentAlignment imageAlign = ContentAlignment.MiddleCenter;

		// Token: 0x04000679 RID: 1657
		private ContentAlignment textAlign = ContentAlignment.MiddleCenter;

		// Token: 0x0400067A RID: 1658
		private TextImageRelation textImageRelation;

		// Token: 0x0400067B RID: 1659
		private ImageList.Indexer imageIndex = new ImageList.Indexer();

		// Token: 0x0400067C RID: 1660
		private FlatButtonAppearance flatAppearance;

		// Token: 0x0400067D RID: 1661
		private ImageList imageList;

		// Token: 0x0400067E RID: 1662
		private Image image;

		// Token: 0x0400067F RID: 1663
		private const int FlagMouseOver = 1;

		// Token: 0x04000680 RID: 1664
		private const int FlagMouseDown = 2;

		// Token: 0x04000681 RID: 1665
		private const int FlagMousePressed = 4;

		// Token: 0x04000682 RID: 1666
		private const int FlagInButtonUp = 8;

		// Token: 0x04000683 RID: 1667
		private const int FlagCurrentlyAnimating = 16;

		// Token: 0x04000684 RID: 1668
		private const int FlagAutoEllipsis = 32;

		// Token: 0x04000685 RID: 1669
		private const int FlagIsDefault = 64;

		// Token: 0x04000686 RID: 1670
		private const int FlagUseMnemonic = 128;

		// Token: 0x04000687 RID: 1671
		private const int FlagShowToolTip = 256;

		// Token: 0x04000688 RID: 1672
		private int state;

		// Token: 0x04000689 RID: 1673
		private ToolTip textToolTip;

		// Token: 0x0400068A RID: 1674
		private bool enableVisualStyleBackground = true;

		// Token: 0x0400068B RID: 1675
		private bool isEnableVisualStyleBackgroundSet;

		// Token: 0x0400068C RID: 1676
		private ButtonBaseAdapter _adapter;

		// Token: 0x0400068D RID: 1677
		private FlatStyle _cachedAdapterType;

		// Token: 0x0200055F RID: 1375
		[ComVisible(true)]
		public class ButtonBaseAccessibleObject : Control.ControlAccessibleObject
		{
			// Token: 0x06005632 RID: 22066 RVA: 0x000937C2 File Offset: 0x000919C2
			public ButtonBaseAccessibleObject(Control owner) : base(owner)
			{
			}

			// Token: 0x06005633 RID: 22067 RVA: 0x00169AA1 File Offset: 0x00167CA1
			[SecurityPermission(SecurityAction.Demand, Flags = SecurityPermissionFlag.UnmanagedCode)]
			public override void DoDefaultAction()
			{
				((ButtonBase)base.Owner).OnClick(EventArgs.Empty);
			}

			// Token: 0x1700147C RID: 5244
			// (get) Token: 0x06005634 RID: 22068 RVA: 0x00169AB8 File Offset: 0x00167CB8
			public override AccessibleStates State
			{
				get
				{
					AccessibleStates accessibleStates = base.State;
					ButtonBase buttonBase = (ButtonBase)base.Owner;
					if (buttonBase.OwnerDraw && buttonBase.MouseIsDown)
					{
						accessibleStates |= AccessibleStates.Pressed;
					}
					return accessibleStates;
				}
			}
		}
	}
}
