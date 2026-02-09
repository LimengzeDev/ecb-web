using System;
using System.Collections;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Design;
using System.Globalization;
using System.Runtime.InteropServices;
using System.Security;
using System.Security.Permissions;
using System.Windows.Forms.Layout;

namespace System.Windows.Forms
{
	// Token: 0x02000375 RID: 885
	[ComVisible(true)]
	[ClassInterface(ClassInterfaceType.AutoDispatch)]
	[DefaultProperty("TabPages")]
	[DefaultEvent("SelectedIndexChanged")]
	[Designer("System.Windows.Forms.Design.TabControlDesigner, System.Design, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a")]
	[SRDescription("DescriptionTabControl")]
	public class TabControl : Control
	{
		// Token: 0x060037B1 RID: 14257 RVA: 0x000FAF94 File Offset: 0x000F9194
		public TabControl()
		{
			this.tabControlState = new BitVector32(0);
			this.tabCollection = new TabControl.TabPageCollection(this);
			base.SetStyle(ControlStyles.UserPaint, false);
		}

		// Token: 0x17000DEF RID: 3567
		// (get) Token: 0x060037B2 RID: 14258 RVA: 0x000FB01F File Offset: 0x000F921F
		// (set) Token: 0x060037B3 RID: 14259 RVA: 0x000FB028 File Offset: 0x000F9228
		[SRCategory("CatBehavior")]
		[Localizable(true)]
		[DefaultValue(TabAlignment.Top)]
		[RefreshProperties(RefreshProperties.All)]
		[SRDescription("TabBaseAlignmentDescr")]
		public TabAlignment Alignment
		{
			get
			{
				return this.alignment;
			}
			set
			{
				if (this.alignment != value)
				{
					if (!ClientUtils.IsEnumValid(value, (int)value, 0, 3))
					{
						throw new InvalidEnumArgumentException("value", (int)value, typeof(TabAlignment));
					}
					this.alignment = value;
					if (this.alignment == TabAlignment.Left || this.alignment == TabAlignment.Right)
					{
						this.Multiline = true;
					}
					base.RecreateHandle();
				}
			}
		}

		// Token: 0x17000DF0 RID: 3568
		// (get) Token: 0x060037B4 RID: 14260 RVA: 0x000FB08A File Offset: 0x000F928A
		// (set) Token: 0x060037B5 RID: 14261 RVA: 0x000FB0A8 File Offset: 0x000F92A8
		[SRCategory("CatBehavior")]
		[Localizable(true)]
		[DefaultValue(TabAppearance.Normal)]
		[SRDescription("TabBaseAppearanceDescr")]
		public TabAppearance Appearance
		{
			get
			{
				if (this.appearance == TabAppearance.FlatButtons && this.alignment != TabAlignment.Top)
				{
					return TabAppearance.Buttons;
				}
				return this.appearance;
			}
			set
			{
				if (this.appearance != value)
				{
					if (!ClientUtils.IsEnumValid(value, (int)value, 0, 2))
					{
						throw new InvalidEnumArgumentException("value", (int)value, typeof(TabAppearance));
					}
					this.appearance = value;
					base.RecreateHandle();
					this.OnStyleChanged(EventArgs.Empty);
				}
			}
		}

		// Token: 0x17000DF1 RID: 3569
		// (get) Token: 0x060037B6 RID: 14262 RVA: 0x000286A7 File Offset: 0x000268A7
		// (set) Token: 0x060037B7 RID: 14263 RVA: 0x0000704A File Offset: 0x0000524A
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		public override Color BackColor
		{
			get
			{
				return SystemColors.Control;
			}
			set
			{
			}
		}

		// Token: 0x140002B4 RID: 692
		// (add) Token: 0x060037B8 RID: 14264 RVA: 0x00050CCA File Offset: 0x0004EECA
		// (remove) Token: 0x060037B9 RID: 14265 RVA: 0x00050CD3 File Offset: 0x0004EED3
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		public new event EventHandler BackColorChanged
		{
			add
			{
				base.BackColorChanged += value;
			}
			remove
			{
				base.BackColorChanged -= value;
			}
		}

		// Token: 0x17000DF2 RID: 3570
		// (get) Token: 0x060037BA RID: 14266 RVA: 0x000120A2 File Offset: 0x000102A2
		// (set) Token: 0x060037BB RID: 14267 RVA: 0x000120AA File Offset: 0x000102AA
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

		// Token: 0x140002B5 RID: 693
		// (add) Token: 0x060037BC RID: 14268 RVA: 0x0001FE61 File Offset: 0x0001E061
		// (remove) Token: 0x060037BD RID: 14269 RVA: 0x0001FE6A File Offset: 0x0001E06A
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

		// Token: 0x17000DF3 RID: 3571
		// (get) Token: 0x060037BE RID: 14270 RVA: 0x000120B3 File Offset: 0x000102B3
		// (set) Token: 0x060037BF RID: 14271 RVA: 0x000120BB File Offset: 0x000102BB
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

		// Token: 0x140002B6 RID: 694
		// (add) Token: 0x060037C0 RID: 14272 RVA: 0x0001FE73 File Offset: 0x0001E073
		// (remove) Token: 0x060037C1 RID: 14273 RVA: 0x0001FE7C File Offset: 0x0001E07C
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

		// Token: 0x17000DF4 RID: 3572
		// (get) Token: 0x060037C2 RID: 14274 RVA: 0x000B0F14 File Offset: 0x000AF114
		protected override Size DefaultSize
		{
			get
			{
				return new Size(200, 100);
			}
		}

		// Token: 0x17000DF5 RID: 3573
		// (get) Token: 0x060037C3 RID: 14275 RVA: 0x000A2F02 File Offset: 0x000A1102
		// (set) Token: 0x060037C4 RID: 14276 RVA: 0x000A2F0A File Offset: 0x000A110A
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

		// Token: 0x17000DF6 RID: 3574
		// (get) Token: 0x060037C5 RID: 14277 RVA: 0x00012162 File Offset: 0x00010362
		// (set) Token: 0x060037C6 RID: 14278 RVA: 0x0001216A File Offset: 0x0001036A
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

		// Token: 0x140002B7 RID: 695
		// (add) Token: 0x060037C7 RID: 14279 RVA: 0x000529B6 File Offset: 0x00050BB6
		// (remove) Token: 0x060037C8 RID: 14280 RVA: 0x000529BF File Offset: 0x00050BBF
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

		// Token: 0x17000DF7 RID: 3575
		// (get) Token: 0x060037C9 RID: 14281 RVA: 0x000FB0FC File Offset: 0x000F92FC
		protected override CreateParams CreateParams
		{
			[SecurityPermission(SecurityAction.LinkDemand, Flags = SecurityPermissionFlag.UnmanagedCode)]
			get
			{
				CreateParams createParams = base.CreateParams;
				createParams.ClassName = "SysTabControl32";
				if (this.Multiline)
				{
					createParams.Style |= 512;
				}
				if (this.drawMode == TabDrawMode.OwnerDrawFixed)
				{
					createParams.Style |= 8192;
				}
				if (this.ShowToolTips && !base.DesignMode)
				{
					createParams.Style |= 16384;
				}
				if (this.alignment == TabAlignment.Bottom || this.alignment == TabAlignment.Right)
				{
					createParams.Style |= 2;
				}
				if (this.alignment == TabAlignment.Left || this.alignment == TabAlignment.Right)
				{
					createParams.Style |= 640;
				}
				if (this.tabControlState[1])
				{
					createParams.Style |= 64;
				}
				if (this.appearance == TabAppearance.Normal)
				{
					createParams.Style |= 0;
				}
				else
				{
					createParams.Style |= 256;
					if (this.appearance == TabAppearance.FlatButtons && this.alignment == TabAlignment.Top)
					{
						createParams.Style |= 8;
					}
				}
				switch (this.sizeMode)
				{
				case TabSizeMode.Normal:
					createParams.Style |= 2048;
					break;
				case TabSizeMode.FillToRight:
					createParams.Style |= 0;
					break;
				case TabSizeMode.Fixed:
					createParams.Style |= 1024;
					break;
				}
				if (this.RightToLeft == RightToLeft.Yes && this.RightToLeftLayout)
				{
					createParams.ExStyle |= 5242880;
					createParams.ExStyle &= -28673;
				}
				return createParams;
			}
		}

		// Token: 0x17000DF8 RID: 3576
		// (get) Token: 0x060037CA RID: 14282 RVA: 0x000FB2A4 File Offset: 0x000F94A4
		public override Rectangle DisplayRectangle
		{
			get
			{
				if (!this.cachedDisplayRect.IsEmpty)
				{
					return this.cachedDisplayRect;
				}
				Rectangle bounds = base.Bounds;
				NativeMethods.RECT rect = NativeMethods.RECT.FromXYWH(bounds.X, bounds.Y, bounds.Width, bounds.Height);
				if (!base.IsDisposed)
				{
					if (!base.IsActiveX && !base.IsHandleCreated)
					{
						this.CreateHandle();
					}
					if (base.IsHandleCreated)
					{
						base.SendMessage(4904, 0, ref rect);
					}
				}
				Rectangle result = Rectangle.FromLTRB(rect.left, rect.top, rect.right, rect.bottom);
				Point location = base.Location;
				result.X -= location.X;
				result.Y -= location.Y;
				this.cachedDisplayRect = result;
				return result;
			}
		}

		// Token: 0x17000DF9 RID: 3577
		// (get) Token: 0x060037CB RID: 14283 RVA: 0x000FB37A File Offset: 0x000F957A
		// (set) Token: 0x060037CC RID: 14284 RVA: 0x000FB382 File Offset: 0x000F9582
		[SRCategory("CatBehavior")]
		[DefaultValue(TabDrawMode.Normal)]
		[SRDescription("TabBaseDrawModeDescr")]
		public TabDrawMode DrawMode
		{
			get
			{
				return this.drawMode;
			}
			set
			{
				if (!ClientUtils.IsEnumValid(value, (int)value, 0, 1))
				{
					throw new InvalidEnumArgumentException("value", (int)value, typeof(TabDrawMode));
				}
				if (this.drawMode != value)
				{
					this.drawMode = value;
					base.RecreateHandle();
				}
			}
		}

		// Token: 0x17000DFA RID: 3578
		// (get) Token: 0x060037CD RID: 14285 RVA: 0x000FB3C0 File Offset: 0x000F95C0
		// (set) Token: 0x060037CE RID: 14286 RVA: 0x000FB3CE File Offset: 0x000F95CE
		[SRCategory("CatBehavior")]
		[DefaultValue(false)]
		[SRDescription("TabBaseHotTrackDescr")]
		public bool HotTrack
		{
			get
			{
				return this.tabControlState[1];
			}
			set
			{
				if (this.HotTrack != value)
				{
					this.tabControlState[1] = value;
					if (base.IsHandleCreated)
					{
						base.RecreateHandle();
					}
				}
			}
		}

		// Token: 0x17000DFB RID: 3579
		// (get) Token: 0x060037CF RID: 14287 RVA: 0x000FB3F4 File Offset: 0x000F95F4
		// (set) Token: 0x060037D0 RID: 14288 RVA: 0x000FB3FC File Offset: 0x000F95FC
		[SRCategory("CatAppearance")]
		[RefreshProperties(RefreshProperties.Repaint)]
		[DefaultValue(null)]
		[SRDescription("TabBaseImageListDescr")]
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
					this.imageList = value;
					IntPtr lparam = (value != null) ? value.Handle : IntPtr.Zero;
					if (base.IsHandleCreated)
					{
						base.SendMessage(4867, IntPtr.Zero, lparam);
					}
					foreach (object obj in this.TabPages)
					{
						TabPage tabPage = (TabPage)obj;
						tabPage.ImageIndexer.ImageList = value;
					}
					if (value != null)
					{
						value.RecreateHandle += value2;
						value.Disposed += value3;
					}
				}
			}
		}

		// Token: 0x17000DFC RID: 3580
		// (get) Token: 0x060037D1 RID: 14289 RVA: 0x000FB4E8 File Offset: 0x000F96E8
		// (set) Token: 0x060037D2 RID: 14290 RVA: 0x000FB534 File Offset: 0x000F9734
		[SRCategory("CatBehavior")]
		[Localizable(true)]
		[SRDescription("TabBaseItemSizeDescr")]
		public Size ItemSize
		{
			get
			{
				if (!this.itemSize.IsEmpty)
				{
					return this.itemSize;
				}
				if (base.IsHandleCreated)
				{
					this.tabControlState[8] = true;
					return this.GetTabRect(0).Size;
				}
				return TabControl.DEFAULT_ITEMSIZE;
			}
			set
			{
				if (value.Width < 0 || value.Height < 0)
				{
					throw new ArgumentOutOfRangeException("ItemSize", SR.GetString("InvalidArgument", new object[]
					{
						"ItemSize",
						value.ToString()
					}));
				}
				this.itemSize = value;
				this.ApplyItemSize();
				this.UpdateSize();
				base.Invalidate();
			}
		}

		// Token: 0x17000DFD RID: 3581
		// (get) Token: 0x060037D3 RID: 14291 RVA: 0x000FB5A1 File Offset: 0x000F97A1
		// (set) Token: 0x060037D4 RID: 14292 RVA: 0x000FB5B3 File Offset: 0x000F97B3
		private bool InsertingItem
		{
			get
			{
				return this.tabControlState[128];
			}
			set
			{
				this.tabControlState[128] = value;
			}
		}

		// Token: 0x17000DFE RID: 3582
		// (get) Token: 0x060037D5 RID: 14293 RVA: 0x000FB5C6 File Offset: 0x000F97C6
		// (set) Token: 0x060037D6 RID: 14294 RVA: 0x000FB5D4 File Offset: 0x000F97D4
		[SRCategory("CatBehavior")]
		[DefaultValue(false)]
		[SRDescription("TabBaseMultilineDescr")]
		public bool Multiline
		{
			get
			{
				return this.tabControlState[2];
			}
			set
			{
				if (this.Multiline != value)
				{
					this.tabControlState[2] = value;
					if (!this.Multiline && (this.alignment == TabAlignment.Left || this.alignment == TabAlignment.Right))
					{
						this.alignment = TabAlignment.Top;
					}
					base.RecreateHandle();
				}
			}
		}

		// Token: 0x17000DFF RID: 3583
		// (get) Token: 0x060037D7 RID: 14295 RVA: 0x000FB613 File Offset: 0x000F9813
		// (set) Token: 0x060037D8 RID: 14296 RVA: 0x000FB61C File Offset: 0x000F981C
		[SRCategory("CatBehavior")]
		[Localizable(true)]
		[SRDescription("TabBasePaddingDescr")]
		public new Point Padding
		{
			get
			{
				return this.padding;
			}
			set
			{
				if (value.X < 0 || value.Y < 0)
				{
					throw new ArgumentOutOfRangeException("Padding", SR.GetString("InvalidArgument", new object[]
					{
						"Padding",
						value.ToString()
					}));
				}
				if (this.padding != value)
				{
					this.padding = value;
					if (base.IsHandleCreated)
					{
						base.RecreateHandle();
					}
				}
			}
		}

		// Token: 0x17000E00 RID: 3584
		// (get) Token: 0x060037D9 RID: 14297 RVA: 0x000FB693 File Offset: 0x000F9893
		// (set) Token: 0x060037DA RID: 14298 RVA: 0x000FB69C File Offset: 0x000F989C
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

		// Token: 0x17000E01 RID: 3585
		// (get) Token: 0x060037DB RID: 14299 RVA: 0x000FB6F0 File Offset: 0x000F98F0
		[SRCategory("CatAppearance")]
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[SRDescription("TabBaseRowCountDescr")]
		public int RowCount
		{
			get
			{
				return (int)((long)base.SendMessage(4908, 0, 0));
			}
		}

		// Token: 0x17000E02 RID: 3586
		// (get) Token: 0x060037DC RID: 14300 RVA: 0x000FB714 File Offset: 0x000F9914
		// (set) Token: 0x060037DD RID: 14301 RVA: 0x000FB748 File Offset: 0x000F9948
		[Browsable(false)]
		[SRCategory("CatBehavior")]
		[DefaultValue(-1)]
		[SRDescription("selectedIndexDescr")]
		public int SelectedIndex
		{
			get
			{
				if (base.IsHandleCreated)
				{
					return (int)((long)base.SendMessage(4875, 0, 0));
				}
				return this.selectedIndex;
			}
			set
			{
				if (value < -1)
				{
					throw new ArgumentOutOfRangeException("SelectedIndex", SR.GetString("InvalidLowBoundArgumentEx", new object[]
					{
						"SelectedIndex",
						value.ToString(CultureInfo.CurrentCulture),
						-1.ToString(CultureInfo.CurrentCulture)
					}));
				}
				if (this.SelectedIndex != value)
				{
					if (base.IsHandleCreated)
					{
						if (!this.tabControlState[16] && !this.tabControlState[64])
						{
							this.tabControlState[32] = true;
							if (this.WmSelChanging())
							{
								this.tabControlState[32] = false;
								return;
							}
							if (base.ValidationCancelled)
							{
								this.tabControlState[32] = false;
								return;
							}
						}
						base.SendMessage(4876, value, 0);
						if (!this.tabControlState[16] && !this.tabControlState[64])
						{
							this.tabControlState[64] = true;
							if (this.WmSelChange())
							{
								this.tabControlState[32] = false;
								this.tabControlState[64] = false;
								return;
							}
							this.tabControlState[64] = false;
							return;
						}
					}
					else
					{
						this.selectedIndex = value;
					}
				}
			}
		}

		// Token: 0x17000E03 RID: 3587
		// (get) Token: 0x060037DE RID: 14302 RVA: 0x000FB882 File Offset: 0x000F9A82
		// (set) Token: 0x060037DF RID: 14303 RVA: 0x000FB88A File Offset: 0x000F9A8A
		[SRCategory("CatAppearance")]
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[SRDescription("TabControlSelectedTabDescr")]
		public TabPage SelectedTab
		{
			get
			{
				return this.SelectedTabInternal;
			}
			set
			{
				this.SelectedTabInternal = value;
			}
		}

		// Token: 0x17000E04 RID: 3588
		// (get) Token: 0x060037E0 RID: 14304 RVA: 0x000FB894 File Offset: 0x000F9A94
		// (set) Token: 0x060037E1 RID: 14305 RVA: 0x000FB8B8 File Offset: 0x000F9AB8
		internal TabPage SelectedTabInternal
		{
			get
			{
				int num = this.SelectedIndex;
				if (num == -1)
				{
					return null;
				}
				return this.tabPages[num];
			}
			set
			{
				int num = this.FindTabPage(value);
				this.SelectedIndex = num;
			}
		}

		// Token: 0x17000E05 RID: 3589
		// (get) Token: 0x060037E2 RID: 14306 RVA: 0x000FB8D4 File Offset: 0x000F9AD4
		// (set) Token: 0x060037E3 RID: 14307 RVA: 0x000FB8DC File Offset: 0x000F9ADC
		[SRCategory("CatBehavior")]
		[DefaultValue(TabSizeMode.Normal)]
		[SRDescription("TabBaseSizeModeDescr")]
		[RefreshProperties(RefreshProperties.Repaint)]
		public TabSizeMode SizeMode
		{
			get
			{
				return this.sizeMode;
			}
			set
			{
				if (this.sizeMode == value)
				{
					return;
				}
				if (!ClientUtils.IsEnumValid(value, (int)value, 0, 2))
				{
					throw new InvalidEnumArgumentException("value", (int)value, typeof(TabSizeMode));
				}
				this.sizeMode = value;
				base.RecreateHandle();
			}
		}

		// Token: 0x17000E06 RID: 3590
		// (get) Token: 0x060037E4 RID: 14308 RVA: 0x000FB91B File Offset: 0x000F9B1B
		// (set) Token: 0x060037E5 RID: 14309 RVA: 0x000FB929 File Offset: 0x000F9B29
		[SRCategory("CatBehavior")]
		[DefaultValue(false)]
		[Localizable(true)]
		[SRDescription("TabBaseShowToolTipsDescr")]
		public bool ShowToolTips
		{
			get
			{
				return this.tabControlState[4];
			}
			set
			{
				if (this.ShowToolTips != value)
				{
					this.tabControlState[4] = value;
					base.RecreateHandle();
				}
			}
		}

		// Token: 0x17000E07 RID: 3591
		// (get) Token: 0x060037E6 RID: 14310 RVA: 0x000FB947 File Offset: 0x000F9B47
		[SRCategory("CatAppearance")]
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[SRDescription("TabBaseTabCountDescr")]
		public int TabCount
		{
			get
			{
				return this.tabPageCount;
			}
		}

		// Token: 0x17000E08 RID: 3592
		// (get) Token: 0x060037E7 RID: 14311 RVA: 0x000FB94F File Offset: 0x000F9B4F
		[SRCategory("CatBehavior")]
		[SRDescription("TabControlTabsDescr")]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Editor("System.Windows.Forms.Design.TabPageCollectionEditor, System.Design, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a", typeof(UITypeEditor))]
		[MergableProperty(false)]
		public TabControl.TabPageCollection TabPages
		{
			get
			{
				return this.tabCollection;
			}
		}

		// Token: 0x17000E09 RID: 3593
		// (get) Token: 0x060037E8 RID: 14312 RVA: 0x0001C085 File Offset: 0x0001A285
		// (set) Token: 0x060037E9 RID: 14313 RVA: 0x0001C08D File Offset: 0x0001A28D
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

		// Token: 0x140002B8 RID: 696
		// (add) Token: 0x060037EA RID: 14314 RVA: 0x0003E685 File Offset: 0x0003C885
		// (remove) Token: 0x060037EB RID: 14315 RVA: 0x0003E68E File Offset: 0x0003C88E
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

		// Token: 0x140002B9 RID: 697
		// (add) Token: 0x060037EC RID: 14316 RVA: 0x000FB957 File Offset: 0x000F9B57
		// (remove) Token: 0x060037ED RID: 14317 RVA: 0x000FB970 File Offset: 0x000F9B70
		[SRCategory("CatBehavior")]
		[SRDescription("drawItemEventDescr")]
		public event DrawItemEventHandler DrawItem
		{
			add
			{
				this.onDrawItem = (DrawItemEventHandler)Delegate.Combine(this.onDrawItem, value);
			}
			remove
			{
				this.onDrawItem = (DrawItemEventHandler)Delegate.Remove(this.onDrawItem, value);
			}
		}

		// Token: 0x140002BA RID: 698
		// (add) Token: 0x060037EE RID: 14318 RVA: 0x000FB989 File Offset: 0x000F9B89
		// (remove) Token: 0x060037EF RID: 14319 RVA: 0x000FB99C File Offset: 0x000F9B9C
		[SRCategory("CatPropertyChanged")]
		[SRDescription("ControlOnRightToLeftLayoutChangedDescr")]
		public event EventHandler RightToLeftLayoutChanged
		{
			add
			{
				base.Events.AddHandler(TabControl.EVENT_RIGHTTOLEFTLAYOUTCHANGED, value);
			}
			remove
			{
				base.Events.RemoveHandler(TabControl.EVENT_RIGHTTOLEFTLAYOUTCHANGED, value);
			}
		}

		// Token: 0x140002BB RID: 699
		// (add) Token: 0x060037F0 RID: 14320 RVA: 0x000FB9AF File Offset: 0x000F9BAF
		// (remove) Token: 0x060037F1 RID: 14321 RVA: 0x000FB9C8 File Offset: 0x000F9BC8
		[SRCategory("CatBehavior")]
		[SRDescription("selectedIndexChangedEventDescr")]
		public event EventHandler SelectedIndexChanged
		{
			add
			{
				this.onSelectedIndexChanged = (EventHandler)Delegate.Combine(this.onSelectedIndexChanged, value);
			}
			remove
			{
				this.onSelectedIndexChanged = (EventHandler)Delegate.Remove(this.onSelectedIndexChanged, value);
			}
		}

		// Token: 0x140002BC RID: 700
		// (add) Token: 0x060037F2 RID: 14322 RVA: 0x000FB9E1 File Offset: 0x000F9BE1
		// (remove) Token: 0x060037F3 RID: 14323 RVA: 0x000FB9F4 File Offset: 0x000F9BF4
		[SRCategory("CatAction")]
		[SRDescription("TabControlSelectingEventDescr")]
		public event TabControlCancelEventHandler Selecting
		{
			add
			{
				base.Events.AddHandler(TabControl.EVENT_SELECTING, value);
			}
			remove
			{
				base.Events.RemoveHandler(TabControl.EVENT_SELECTING, value);
			}
		}

		// Token: 0x140002BD RID: 701
		// (add) Token: 0x060037F4 RID: 14324 RVA: 0x000FBA07 File Offset: 0x000F9C07
		// (remove) Token: 0x060037F5 RID: 14325 RVA: 0x000FBA1A File Offset: 0x000F9C1A
		[SRCategory("CatAction")]
		[SRDescription("TabControlSelectedEventDescr")]
		public event TabControlEventHandler Selected
		{
			add
			{
				base.Events.AddHandler(TabControl.EVENT_SELECTED, value);
			}
			remove
			{
				base.Events.RemoveHandler(TabControl.EVENT_SELECTED, value);
			}
		}

		// Token: 0x140002BE RID: 702
		// (add) Token: 0x060037F6 RID: 14326 RVA: 0x000FBA2D File Offset: 0x000F9C2D
		// (remove) Token: 0x060037F7 RID: 14327 RVA: 0x000FBA40 File Offset: 0x000F9C40
		[SRCategory("CatAction")]
		[SRDescription("TabControlDeselectingEventDescr")]
		public event TabControlCancelEventHandler Deselecting
		{
			add
			{
				base.Events.AddHandler(TabControl.EVENT_DESELECTING, value);
			}
			remove
			{
				base.Events.RemoveHandler(TabControl.EVENT_DESELECTING, value);
			}
		}

		// Token: 0x140002BF RID: 703
		// (add) Token: 0x060037F8 RID: 14328 RVA: 0x000FBA53 File Offset: 0x000F9C53
		// (remove) Token: 0x060037F9 RID: 14329 RVA: 0x000FBA66 File Offset: 0x000F9C66
		[SRCategory("CatAction")]
		[SRDescription("TabControlDeselectedEventDescr")]
		public event TabControlEventHandler Deselected
		{
			add
			{
				base.Events.AddHandler(TabControl.EVENT_DESELECTED, value);
			}
			remove
			{
				base.Events.RemoveHandler(TabControl.EVENT_DESELECTED, value);
			}
		}

		// Token: 0x140002C0 RID: 704
		// (add) Token: 0x060037FA RID: 14330 RVA: 0x00020E17 File Offset: 0x0001F017
		// (remove) Token: 0x060037FB RID: 14331 RVA: 0x00020E20 File Offset: 0x0001F020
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

		// Token: 0x060037FC RID: 14332 RVA: 0x000FBA7C File Offset: 0x000F9C7C
		internal int AddTabPage(TabPage tabPage, NativeMethods.TCITEM_T tcitem)
		{
			int num = this.AddNativeTabPage(tcitem);
			if (num >= 0)
			{
				this.Insert(num, tabPage);
			}
			return num;
		}

		// Token: 0x060037FD RID: 14333 RVA: 0x000FBAA0 File Offset: 0x000F9CA0
		internal int AddNativeTabPage(NativeMethods.TCITEM_T tcitem)
		{
			int result = (int)UnsafeNativeMethods.SendMessage(new HandleRef(this, base.Handle), NativeMethods.TCM_INSERTITEM, this.tabPageCount + 1, tcitem);
			UnsafeNativeMethods.PostMessage(new HandleRef(this, base.Handle), this.tabBaseReLayoutMessage, IntPtr.Zero, IntPtr.Zero);
			return result;
		}

		// Token: 0x060037FE RID: 14334 RVA: 0x000FBAF8 File Offset: 0x000F9CF8
		internal void ApplyItemSize()
		{
			if (base.IsHandleCreated && this.ShouldSerializeItemSize())
			{
				base.SendMessage(4905, 0, (int)NativeMethods.Util.MAKELPARAM(this.itemSize.Width, this.itemSize.Height));
			}
			this.cachedDisplayRect = Rectangle.Empty;
		}

		// Token: 0x060037FF RID: 14335 RVA: 0x000FBB4D File Offset: 0x000F9D4D
		internal void BeginUpdate()
		{
			base.BeginUpdateInternal();
		}

		// Token: 0x06003800 RID: 14336 RVA: 0x000FBB55 File Offset: 0x000F9D55
		protected override Control.ControlCollection CreateControlsInstance()
		{
			return new TabControl.ControlCollection(this);
		}

		// Token: 0x06003801 RID: 14337 RVA: 0x000FBB60 File Offset: 0x000F9D60
		protected override void CreateHandle()
		{
			if (!base.RecreatingHandle)
			{
				IntPtr userCookie = UnsafeNativeMethods.ThemingScope.Activate();
				try
				{
					SafeNativeMethods.InitCommonControlsEx(new NativeMethods.INITCOMMONCONTROLSEX
					{
						dwICC = 8
					});
				}
				finally
				{
					UnsafeNativeMethods.ThemingScope.Deactivate(userCookie);
				}
			}
			base.CreateHandle();
		}

		// Token: 0x06003802 RID: 14338 RVA: 0x000FBBB0 File Offset: 0x000F9DB0
		private void DetachImageList(object sender, EventArgs e)
		{
			this.ImageList = null;
		}

		// Token: 0x06003803 RID: 14339 RVA: 0x000FBBBC File Offset: 0x000F9DBC
		public void DeselectTab(int index)
		{
			TabPage tabPage = this.GetTabPage(index);
			if (this.SelectedTab == tabPage)
			{
				if (0 <= index && index < this.TabPages.Count - 1)
				{
					this.SelectedTab = this.GetTabPage(++index);
					return;
				}
				this.SelectedTab = this.GetTabPage(0);
			}
		}

		// Token: 0x06003804 RID: 14340 RVA: 0x000FBC10 File Offset: 0x000F9E10
		public void DeselectTab(TabPage tabPage)
		{
			if (tabPage == null)
			{
				throw new ArgumentNullException("tabPage");
			}
			int index = this.FindTabPage(tabPage);
			this.DeselectTab(index);
		}

		// Token: 0x06003805 RID: 14341 RVA: 0x000FBC3C File Offset: 0x000F9E3C
		public void DeselectTab(string tabPageName)
		{
			if (tabPageName == null)
			{
				throw new ArgumentNullException("tabPageName");
			}
			TabPage tabPage = this.TabPages[tabPageName];
			this.DeselectTab(tabPage);
		}

		// Token: 0x06003806 RID: 14342 RVA: 0x000FBC6B File Offset: 0x000F9E6B
		protected override void Dispose(bool disposing)
		{
			if (disposing && this.imageList != null)
			{
				this.imageList.Disposed -= this.DetachImageList;
			}
			base.Dispose(disposing);
		}

		// Token: 0x06003807 RID: 14343 RVA: 0x000FBC96 File Offset: 0x000F9E96
		internal void EndUpdate()
		{
			this.EndUpdate(true);
		}

		// Token: 0x06003808 RID: 14344 RVA: 0x000FBC9F File Offset: 0x000F9E9F
		internal void EndUpdate(bool invalidate)
		{
			base.EndUpdateInternal(invalidate);
		}

		// Token: 0x06003809 RID: 14345 RVA: 0x000FBCAC File Offset: 0x000F9EAC
		internal int FindTabPage(TabPage tabPage)
		{
			if (this.tabPages != null)
			{
				for (int i = 0; i < this.tabPageCount; i++)
				{
					if (this.tabPages[i].Equals(tabPage))
					{
						return i;
					}
				}
			}
			return -1;
		}

		// Token: 0x0600380A RID: 14346 RVA: 0x000FBCE5 File Offset: 0x000F9EE5
		public Control GetControl(int index)
		{
			return this.GetTabPage(index);
		}

		// Token: 0x0600380B RID: 14347 RVA: 0x000FBCF0 File Offset: 0x000F9EF0
		internal TabPage GetTabPage(int index)
		{
			if (index < 0 || index >= this.tabPageCount)
			{
				throw new ArgumentOutOfRangeException("index", SR.GetString("InvalidArgument", new object[]
				{
					"index",
					index.ToString(CultureInfo.CurrentCulture)
				}));
			}
			return this.tabPages[index];
		}

		// Token: 0x0600380C RID: 14348 RVA: 0x000FBD44 File Offset: 0x000F9F44
		protected virtual object[] GetItems()
		{
			TabPage[] array = new TabPage[this.tabPageCount];
			if (this.tabPageCount > 0)
			{
				Array.Copy(this.tabPages, 0, array, 0, this.tabPageCount);
			}
			return array;
		}

		// Token: 0x0600380D RID: 14349 RVA: 0x000FBD7C File Offset: 0x000F9F7C
		protected virtual object[] GetItems(Type baseType)
		{
			object[] array = (object[])Array.CreateInstance(baseType, this.tabPageCount);
			if (this.tabPageCount > 0)
			{
				Array.Copy(this.tabPages, 0, array, 0, this.tabPageCount);
			}
			return array;
		}

		// Token: 0x0600380E RID: 14350 RVA: 0x000FBDB9 File Offset: 0x000F9FB9
		internal TabPage[] GetTabPages()
		{
			return (TabPage[])this.GetItems();
		}

		// Token: 0x0600380F RID: 14351 RVA: 0x000FBDC8 File Offset: 0x000F9FC8
		public Rectangle GetTabRect(int index)
		{
			if (index < 0 || (index >= this.tabPageCount && !this.tabControlState[8]))
			{
				throw new ArgumentOutOfRangeException("index", SR.GetString("InvalidArgument", new object[]
				{
					"index",
					index.ToString(CultureInfo.CurrentCulture)
				}));
			}
			this.tabControlState[8] = false;
			NativeMethods.RECT rect = default(NativeMethods.RECT);
			if (!base.IsHandleCreated)
			{
				this.CreateHandle();
			}
			base.SendMessage(4874, index, ref rect);
			return Rectangle.FromLTRB(rect.left, rect.top, rect.right, rect.bottom);
		}

		// Token: 0x06003810 RID: 14352 RVA: 0x000FBE71 File Offset: 0x000FA071
		protected string GetToolTipText(object item)
		{
			return ((TabPage)item).ToolTipText;
		}

		// Token: 0x06003811 RID: 14353 RVA: 0x000FBE7E File Offset: 0x000FA07E
		private void ImageListRecreateHandle(object sender, EventArgs e)
		{
			if (base.IsHandleCreated)
			{
				base.SendMessage(4867, 0, this.ImageList.Handle);
			}
		}

		// Token: 0x06003812 RID: 14354 RVA: 0x000FBEA0 File Offset: 0x000FA0A0
		internal void Insert(int index, TabPage tabPage)
		{
			if (this.tabPages == null)
			{
				this.tabPages = new TabPage[4];
			}
			else if (this.tabPages.Length == this.tabPageCount)
			{
				TabPage[] destinationArray = new TabPage[this.tabPageCount * 2];
				Array.Copy(this.tabPages, 0, destinationArray, 0, this.tabPageCount);
				this.tabPages = destinationArray;
			}
			if (index < this.tabPageCount)
			{
				Array.Copy(this.tabPages, index, this.tabPages, index + 1, this.tabPageCount - index);
			}
			this.tabPages[index] = tabPage;
			this.tabPageCount++;
			this.cachedDisplayRect = Rectangle.Empty;
			this.ApplyItemSize();
			if (this.Appearance == TabAppearance.FlatButtons)
			{
				base.Invalidate();
			}
		}

		// Token: 0x06003813 RID: 14355 RVA: 0x000FBF5C File Offset: 0x000FA15C
		private void InsertItem(int index, TabPage tabPage)
		{
			if (index < 0 || (this.tabPages != null && index > this.tabPageCount))
			{
				throw new ArgumentOutOfRangeException("index", SR.GetString("InvalidArgument", new object[]
				{
					"index",
					index.ToString(CultureInfo.CurrentCulture)
				}));
			}
			if (tabPage == null)
			{
				throw new ArgumentNullException("tabPage");
			}
			if (base.IsHandleCreated)
			{
				NativeMethods.TCITEM_T tcitem = tabPage.GetTCITEM();
				int num = (int)UnsafeNativeMethods.SendMessage(new HandleRef(this, base.Handle), NativeMethods.TCM_INSERTITEM, index, tcitem);
				if (num >= 0)
				{
					this.Insert(num, tabPage);
				}
			}
		}

		// Token: 0x06003814 RID: 14356 RVA: 0x000FBFF8 File Offset: 0x000FA1F8
		protected override bool IsInputKey(Keys keyData)
		{
			if ((keyData & Keys.Alt) == Keys.Alt)
			{
				return false;
			}
			Keys keys = keyData & Keys.KeyCode;
			return keys - Keys.Prior <= 3 || base.IsInputKey(keyData);
		}

		// Token: 0x06003815 RID: 14357 RVA: 0x000FC030 File Offset: 0x000FA230
		protected override void OnHandleCreated(EventArgs e)
		{
			NativeWindow.AddWindowToIDTable(this, base.Handle);
			this.handleInTable = true;
			if (!this.padding.IsEmpty)
			{
				base.SendMessage(4907, 0, NativeMethods.Util.MAKELPARAM(this.padding.X, this.padding.Y));
			}
			base.OnHandleCreated(e);
			this.cachedDisplayRect = Rectangle.Empty;
			this.ApplyItemSize();
			if (this.imageList != null)
			{
				base.SendMessage(4867, 0, this.imageList.Handle);
			}
			if (this.ShowToolTips)
			{
				IntPtr intPtr = base.SendMessage(4909, 0, 0);
				if (intPtr != IntPtr.Zero)
				{
					SafeNativeMethods.SetWindowPos(new HandleRef(this, intPtr), NativeMethods.HWND_TOPMOST, 0, 0, 0, 0, 19);
				}
			}
			foreach (object obj in this.TabPages)
			{
				TabPage tabPage = (TabPage)obj;
				this.AddNativeTabPage(tabPage.GetTCITEM());
			}
			this.ResizePages();
			if (this.selectedIndex != -1)
			{
				try
				{
					this.tabControlState[16] = true;
					this.SelectedIndex = this.selectedIndex;
				}
				finally
				{
					this.tabControlState[16] = false;
				}
				this.selectedIndex = -1;
			}
			this.UpdateTabSelection(false);
		}

		// Token: 0x06003816 RID: 14358 RVA: 0x000FC1A0 File Offset: 0x000FA3A0
		protected override void OnHandleDestroyed(EventArgs e)
		{
			if (!base.Disposing)
			{
				this.selectedIndex = this.SelectedIndex;
			}
			if (this.handleInTable)
			{
				this.handleInTable = false;
				NativeWindow.RemoveWindowFromIDTable(base.Handle);
			}
			base.OnHandleDestroyed(e);
		}

		// Token: 0x06003817 RID: 14359 RVA: 0x000FC1D7 File Offset: 0x000FA3D7
		protected virtual void OnDrawItem(DrawItemEventArgs e)
		{
			if (this.onDrawItem != null)
			{
				this.onDrawItem(this, e);
			}
		}

		// Token: 0x06003818 RID: 14360 RVA: 0x000FC1EE File Offset: 0x000FA3EE
		protected override void OnEnter(EventArgs e)
		{
			base.OnEnter(e);
			if (this.SelectedTab != null)
			{
				this.SelectedTab.FireEnter(e);
			}
		}

		// Token: 0x06003819 RID: 14361 RVA: 0x000FC20B File Offset: 0x000FA40B
		protected override void OnLeave(EventArgs e)
		{
			if (this.SelectedTab != null)
			{
				this.SelectedTab.FireLeave(e);
			}
			base.OnLeave(e);
		}

		// Token: 0x0600381A RID: 14362 RVA: 0x000FC228 File Offset: 0x000FA428
		protected override void OnKeyDown(KeyEventArgs ke)
		{
			if (ke.KeyCode == Keys.Tab && (ke.KeyData & Keys.Control) != Keys.None)
			{
				bool forward = (ke.KeyData & Keys.Shift) == Keys.None;
				this.SelectNextTab(ke, forward);
			}
			if (ke.KeyCode == Keys.Next && (ke.KeyData & Keys.Control) != Keys.None)
			{
				this.SelectNextTab(ke, true);
			}
			if (ke.KeyCode == Keys.Prior && (ke.KeyData & Keys.Control) != Keys.None)
			{
				this.SelectNextTab(ke, false);
			}
			base.OnKeyDown(ke);
		}

		// Token: 0x0600381B RID: 14363 RVA: 0x000FC2AC File Offset: 0x000FA4AC
		internal override void OnParentHandleRecreated()
		{
			this.skipUpdateSize = true;
			try
			{
				base.OnParentHandleRecreated();
			}
			finally
			{
				this.skipUpdateSize = false;
			}
		}

		// Token: 0x0600381C RID: 14364 RVA: 0x000FC2E0 File Offset: 0x000FA4E0
		protected override void OnResize(EventArgs e)
		{
			base.OnResize(e);
			this.cachedDisplayRect = Rectangle.Empty;
			this.UpdateTabSelection(false);
		}

		// Token: 0x0600381D RID: 14365 RVA: 0x000FC2FC File Offset: 0x000FA4FC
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
			EventHandler eventHandler = base.Events[TabControl.EVENT_RIGHTTOLEFTLAYOUTCHANGED] as EventHandler;
			if (eventHandler != null)
			{
				eventHandler(this, e);
			}
		}

		// Token: 0x0600381E RID: 14366 RVA: 0x000FC344 File Offset: 0x000FA544
		protected virtual void OnSelectedIndexChanged(EventArgs e)
		{
			int num = this.SelectedIndex;
			this.cachedDisplayRect = Rectangle.Empty;
			this.UpdateTabSelection(this.tabControlState[32]);
			this.tabControlState[32] = false;
			if (this.onSelectedIndexChanged != null)
			{
				this.onSelectedIndexChanged(this, e);
			}
		}

		// Token: 0x0600381F RID: 14367 RVA: 0x000FC39C File Offset: 0x000FA59C
		protected virtual void OnSelecting(TabControlCancelEventArgs e)
		{
			TabControlCancelEventHandler tabControlCancelEventHandler = (TabControlCancelEventHandler)base.Events[TabControl.EVENT_SELECTING];
			if (tabControlCancelEventHandler != null)
			{
				tabControlCancelEventHandler(this, e);
			}
		}

		// Token: 0x06003820 RID: 14368 RVA: 0x000FC3CC File Offset: 0x000FA5CC
		protected virtual void OnSelected(TabControlEventArgs e)
		{
			TabControlEventHandler tabControlEventHandler = (TabControlEventHandler)base.Events[TabControl.EVENT_SELECTED];
			if (tabControlEventHandler != null)
			{
				tabControlEventHandler(this, e);
			}
			if (this.SelectedTab != null)
			{
				this.SelectedTab.FireEnter(EventArgs.Empty);
			}
		}

		// Token: 0x06003821 RID: 14369 RVA: 0x000FC414 File Offset: 0x000FA614
		protected virtual void OnDeselecting(TabControlCancelEventArgs e)
		{
			TabControlCancelEventHandler tabControlCancelEventHandler = (TabControlCancelEventHandler)base.Events[TabControl.EVENT_DESELECTING];
			if (tabControlCancelEventHandler != null)
			{
				tabControlCancelEventHandler(this, e);
			}
		}

		// Token: 0x06003822 RID: 14370 RVA: 0x000FC444 File Offset: 0x000FA644
		protected virtual void OnDeselected(TabControlEventArgs e)
		{
			TabControlEventHandler tabControlEventHandler = (TabControlEventHandler)base.Events[TabControl.EVENT_DESELECTED];
			if (tabControlEventHandler != null)
			{
				tabControlEventHandler(this, e);
			}
			if (this.SelectedTab != null)
			{
				this.SelectedTab.FireLeave(EventArgs.Empty);
			}
		}

		// Token: 0x06003823 RID: 14371 RVA: 0x000FC48A File Offset: 0x000FA68A
		[SecurityPermission(SecurityAction.LinkDemand, Flags = SecurityPermissionFlag.UnmanagedCode)]
		protected override bool ProcessKeyPreview(ref Message m)
		{
			return this.ProcessKeyEventArgs(ref m) || base.ProcessKeyPreview(ref m);
		}

		// Token: 0x06003824 RID: 14372 RVA: 0x000FC4A0 File Offset: 0x000FA6A0
		internal void UpdateSize()
		{
			if (this.skipUpdateSize)
			{
				return;
			}
			this.BeginUpdate();
			Size size = base.Size;
			base.Size = new Size(size.Width + 1, size.Height);
			base.Size = size;
			this.EndUpdate();
		}

		// Token: 0x06003825 RID: 14373 RVA: 0x000FC4EB File Offset: 0x000FA6EB
		protected override void OnFontChanged(EventArgs e)
		{
			base.OnFontChanged(e);
			this.cachedDisplayRect = Rectangle.Empty;
			this.UpdateSize();
		}

		// Token: 0x06003826 RID: 14374 RVA: 0x000FC508 File Offset: 0x000FA708
		internal override void RecreateHandleCore()
		{
			TabPage[] array = this.GetTabPages();
			int num = (array.Length != 0 && this.SelectedIndex == -1) ? 0 : this.SelectedIndex;
			if (base.IsHandleCreated)
			{
				base.SendMessage(4873, 0, 0);
			}
			this.tabPages = null;
			this.tabPageCount = 0;
			base.RecreateHandleCore();
			for (int i = 0; i < array.Length; i++)
			{
				this.TabPages.Add(array[i]);
			}
			try
			{
				this.tabControlState[16] = true;
				this.SelectedIndex = num;
			}
			finally
			{
				this.tabControlState[16] = false;
			}
			this.UpdateSize();
		}

		// Token: 0x06003827 RID: 14375 RVA: 0x000FC5B8 File Offset: 0x000FA7B8
		protected void RemoveAll()
		{
			base.Controls.Clear();
			base.SendMessage(4873, 0, 0);
			this.tabPages = null;
			this.tabPageCount = 0;
		}

		// Token: 0x06003828 RID: 14376 RVA: 0x000FC5E4 File Offset: 0x000FA7E4
		internal void RemoveTabPage(int index)
		{
			if (index < 0 || index >= this.tabPageCount)
			{
				throw new ArgumentOutOfRangeException("index", SR.GetString("InvalidArgument", new object[]
				{
					"index",
					index.ToString(CultureInfo.CurrentCulture)
				}));
			}
			this.tabPageCount--;
			if (index < this.tabPageCount)
			{
				Array.Copy(this.tabPages, index + 1, this.tabPages, index, this.tabPageCount - index);
			}
			this.tabPages[this.tabPageCount] = null;
			if (base.IsHandleCreated)
			{
				base.SendMessage(4872, index, 0);
			}
			this.cachedDisplayRect = Rectangle.Empty;
		}

		// Token: 0x06003829 RID: 14377 RVA: 0x000FC693 File Offset: 0x000FA893
		private void ResetItemSize()
		{
			this.ItemSize = TabControl.DEFAULT_ITEMSIZE;
		}

		// Token: 0x0600382A RID: 14378 RVA: 0x000FC6A0 File Offset: 0x000FA8A0
		private void ResetPadding()
		{
			this.Padding = TabControl.DEFAULT_PADDING;
		}

		// Token: 0x0600382B RID: 14379 RVA: 0x000FC6B0 File Offset: 0x000FA8B0
		private void ResizePages()
		{
			Rectangle displayRectangle = this.DisplayRectangle;
			TabPage[] array = this.GetTabPages();
			for (int i = 0; i < array.Length; i++)
			{
				array[i].Bounds = displayRectangle;
			}
		}

		// Token: 0x0600382C RID: 14380 RVA: 0x000FC6E2 File Offset: 0x000FA8E2
		internal void SetToolTip(ToolTip toolTip, string controlToolTipText)
		{
			UnsafeNativeMethods.SendMessage(new HandleRef(this, base.Handle), 4910, new HandleRef(toolTip, toolTip.Handle), 0);
			this.controlTipText = controlToolTipText;
		}

		// Token: 0x0600382D RID: 14381 RVA: 0x000FC710 File Offset: 0x000FA910
		internal void SetTabPage(int index, TabPage tabPage, NativeMethods.TCITEM_T tcitem)
		{
			if (index < 0 || index >= this.tabPageCount)
			{
				throw new ArgumentOutOfRangeException("index", SR.GetString("InvalidArgument", new object[]
				{
					"index",
					index.ToString(CultureInfo.CurrentCulture)
				}));
			}
			if (base.IsHandleCreated)
			{
				UnsafeNativeMethods.SendMessage(new HandleRef(this, base.Handle), NativeMethods.TCM_SETITEM, index, tcitem);
			}
			if (base.DesignMode && base.IsHandleCreated)
			{
				UnsafeNativeMethods.SendMessage(new HandleRef(this, base.Handle), 4876, (IntPtr)index, IntPtr.Zero);
			}
			this.tabPages[index] = tabPage;
		}

		// Token: 0x0600382E RID: 14382 RVA: 0x000FC7B8 File Offset: 0x000FA9B8
		public void SelectTab(int index)
		{
			TabPage tabPage = this.GetTabPage(index);
			if (tabPage != null)
			{
				this.SelectedTab = tabPage;
			}
		}

		// Token: 0x0600382F RID: 14383 RVA: 0x000FC7D8 File Offset: 0x000FA9D8
		public void SelectTab(TabPage tabPage)
		{
			if (tabPage == null)
			{
				throw new ArgumentNullException("tabPage");
			}
			int index = this.FindTabPage(tabPage);
			this.SelectTab(index);
		}

		// Token: 0x06003830 RID: 14384 RVA: 0x000FC804 File Offset: 0x000FAA04
		public void SelectTab(string tabPageName)
		{
			if (tabPageName == null)
			{
				throw new ArgumentNullException("tabPageName");
			}
			TabPage tabPage = this.TabPages[tabPageName];
			this.SelectTab(tabPage);
		}

		// Token: 0x06003831 RID: 14385 RVA: 0x000FC834 File Offset: 0x000FAA34
		private void SelectNextTab(KeyEventArgs ke, bool forward)
		{
			bool focused = this.Focused;
			if (this.WmSelChanging())
			{
				this.tabControlState[32] = false;
				return;
			}
			if (base.ValidationCancelled)
			{
				this.tabControlState[32] = false;
				return;
			}
			int num = this.SelectedIndex;
			if (num != -1)
			{
				int tabCount = this.TabCount;
				if (forward)
				{
					num = (num + 1) % tabCount;
				}
				else
				{
					num = (num + tabCount - 1) % tabCount;
				}
				try
				{
					this.tabControlState[32] = true;
					this.tabControlState[64] = true;
					this.SelectedIndex = num;
					this.tabControlState[64] = !focused;
					this.WmSelChange();
				}
				finally
				{
					this.tabControlState[64] = false;
					ke.Handled = true;
				}
			}
		}

		// Token: 0x06003832 RID: 14386 RVA: 0x0000E244 File Offset: 0x0000C444
		internal override bool ShouldPerformContainerValidation()
		{
			return true;
		}

		// Token: 0x06003833 RID: 14387 RVA: 0x000FC900 File Offset: 0x000FAB00
		private bool ShouldSerializeItemSize()
		{
			return !this.itemSize.Equals(TabControl.DEFAULT_ITEMSIZE);
		}

		// Token: 0x06003834 RID: 14388 RVA: 0x000FC920 File Offset: 0x000FAB20
		private new bool ShouldSerializePadding()
		{
			return !this.padding.Equals(TabControl.DEFAULT_PADDING);
		}

		// Token: 0x06003835 RID: 14389 RVA: 0x000FC940 File Offset: 0x000FAB40
		public override string ToString()
		{
			string text = base.ToString();
			if (this.TabPages != null)
			{
				text = text + ", TabPages.Count: " + this.TabPages.Count.ToString(CultureInfo.CurrentCulture);
				if (this.TabPages.Count > 0)
				{
					text = text + ", TabPages[0]: " + this.TabPages[0].ToString();
				}
			}
			return text;
		}

		// Token: 0x06003836 RID: 14390 RVA: 0x000FC9AC File Offset: 0x000FABAC
		[EditorBrowsable(EditorBrowsableState.Never)]
		protected override void ScaleCore(float dx, float dy)
		{
			this.currentlyScaling = true;
			base.ScaleCore(dx, dy);
			this.currentlyScaling = false;
		}

		// Token: 0x06003837 RID: 14391 RVA: 0x000FC9C4 File Offset: 0x000FABC4
		protected void UpdateTabSelection(bool updateFocus)
		{
			if (base.IsHandleCreated)
			{
				int num = this.SelectedIndex;
				TabPage[] array = this.GetTabPages();
				if (num != -1)
				{
					if (this.currentlyScaling)
					{
						array[num].SuspendLayout();
					}
					array[num].Bounds = this.DisplayRectangle;
					array[num].Invalidate();
					if (this.currentlyScaling)
					{
						array[num].ResumeLayout(false);
					}
					array[num].Visible = true;
					if (updateFocus && (!this.Focused || this.tabControlState[64]))
					{
						this.tabControlState[32] = false;
						bool flag = false;
						IntSecurity.ModifyFocus.Assert();
						try
						{
							flag = array[num].SelectNextControl(null, true, true, false, false);
						}
						finally
						{
							CodeAccessPermission.RevertAssert();
						}
						if (flag)
						{
							if (!base.ContainsFocus)
							{
								IContainerControl containerControl = base.GetContainerControlInternal();
								if (containerControl != null)
								{
									while (containerControl.ActiveControl is ContainerControl)
									{
										containerControl = (IContainerControl)containerControl.ActiveControl;
									}
									if (containerControl.ActiveControl != null)
									{
										containerControl.ActiveControl.FocusInternal();
									}
								}
							}
						}
						else
						{
							IContainerControl containerControlInternal = base.GetContainerControlInternal();
							if (containerControlInternal != null && !base.DesignMode)
							{
								if (containerControlInternal is ContainerControl)
								{
									((ContainerControl)containerControlInternal).SetActiveControlInternal(this);
								}
								else
								{
									IntSecurity.ModifyFocus.Assert();
									try
									{
										containerControlInternal.ActiveControl = this;
									}
									finally
									{
										CodeAccessPermission.RevertAssert();
									}
								}
							}
						}
					}
				}
				for (int i = 0; i < array.Length; i++)
				{
					if (i != this.SelectedIndex)
					{
						array[i].Visible = false;
					}
				}
			}
		}

		// Token: 0x06003838 RID: 14392 RVA: 0x000FCB54 File Offset: 0x000FAD54
		protected override void OnStyleChanged(EventArgs e)
		{
			base.OnStyleChanged(e);
			this.cachedDisplayRect = Rectangle.Empty;
			this.UpdateTabSelection(false);
		}

		// Token: 0x06003839 RID: 14393 RVA: 0x000FCB70 File Offset: 0x000FAD70
		internal void UpdateTab(TabPage tabPage)
		{
			int index = this.FindTabPage(tabPage);
			this.SetTabPage(index, tabPage, tabPage.GetTCITEM());
			this.cachedDisplayRect = Rectangle.Empty;
			this.UpdateTabSelection(false);
		}

		// Token: 0x0600383A RID: 14394 RVA: 0x000FCBA8 File Offset: 0x000FADA8
		private void WmNeedText(ref Message m)
		{
			NativeMethods.TOOLTIPTEXT tooltiptext = (NativeMethods.TOOLTIPTEXT)m.GetLParam(typeof(NativeMethods.TOOLTIPTEXT));
			int index = (int)tooltiptext.hdr.idFrom;
			string toolTipText = this.GetToolTipText(this.GetTabPage(index));
			if (!string.IsNullOrEmpty(toolTipText))
			{
				tooltiptext.lpszText = toolTipText;
			}
			else
			{
				tooltiptext.lpszText = this.controlTipText;
			}
			tooltiptext.hinst = IntPtr.Zero;
			if (this.RightToLeft == RightToLeft.Yes)
			{
				tooltiptext.uFlags |= 4;
			}
			Marshal.StructureToPtr(tooltiptext, m.LParam, false);
		}

		// Token: 0x0600383B RID: 14395 RVA: 0x000FCC38 File Offset: 0x000FAE38
		private void WmReflectDrawItem(ref Message m)
		{
			NativeMethods.DRAWITEMSTRUCT drawitemstruct = (NativeMethods.DRAWITEMSTRUCT)m.GetLParam(typeof(NativeMethods.DRAWITEMSTRUCT));
			IntPtr intPtr = Control.SetUpPalette(drawitemstruct.hDC, false, false);
			using (Graphics graphics = Graphics.FromHdcInternal(drawitemstruct.hDC))
			{
				this.OnDrawItem(new DrawItemEventArgs(graphics, this.Font, Rectangle.FromLTRB(drawitemstruct.rcItem.left, drawitemstruct.rcItem.top, drawitemstruct.rcItem.right, drawitemstruct.rcItem.bottom), drawitemstruct.itemID, (DrawItemState)drawitemstruct.itemState));
			}
			if (intPtr != IntPtr.Zero)
			{
				SafeNativeMethods.SelectPalette(new HandleRef(null, drawitemstruct.hDC), new HandleRef(null, intPtr), 0);
			}
			m.Result = (IntPtr)1;
		}

		// Token: 0x0600383C RID: 14396 RVA: 0x000FCD14 File Offset: 0x000FAF14
		private bool WmSelChange()
		{
			TabControlCancelEventArgs tabControlCancelEventArgs = new TabControlCancelEventArgs(this.SelectedTab, this.SelectedIndex, false, TabControlAction.Selecting);
			this.OnSelecting(tabControlCancelEventArgs);
			if (!tabControlCancelEventArgs.Cancel)
			{
				this.OnSelected(new TabControlEventArgs(this.SelectedTab, this.SelectedIndex, TabControlAction.Selected));
				this.OnSelectedIndexChanged(EventArgs.Empty);
			}
			else
			{
				base.SendMessage(4876, this.lastSelection, 0);
				this.UpdateTabSelection(true);
			}
			return tabControlCancelEventArgs.Cancel;
		}

		// Token: 0x0600383D RID: 14397 RVA: 0x000FCD8C File Offset: 0x000FAF8C
		private bool WmSelChanging()
		{
			IContainerControl containerControlInternal = base.GetContainerControlInternal();
			if (containerControlInternal != null && !base.DesignMode)
			{
				if (containerControlInternal is ContainerControl)
				{
					((ContainerControl)containerControlInternal).SetActiveControlInternal(this);
				}
				else
				{
					IntSecurity.ModifyFocus.Assert();
					try
					{
						containerControlInternal.ActiveControl = this;
					}
					finally
					{
						CodeAccessPermission.RevertAssert();
					}
				}
			}
			this.lastSelection = this.SelectedIndex;
			TabControlCancelEventArgs tabControlCancelEventArgs = new TabControlCancelEventArgs(this.SelectedTab, this.SelectedIndex, false, TabControlAction.Deselecting);
			this.OnDeselecting(tabControlCancelEventArgs);
			if (!tabControlCancelEventArgs.Cancel)
			{
				this.OnDeselected(new TabControlEventArgs(this.SelectedTab, this.SelectedIndex, TabControlAction.Deselected));
			}
			return tabControlCancelEventArgs.Cancel;
		}

		// Token: 0x0600383E RID: 14398 RVA: 0x000FCE38 File Offset: 0x000FB038
		private void WmTabBaseReLayout(ref Message m)
		{
			this.BeginUpdate();
			this.cachedDisplayRect = Rectangle.Empty;
			this.UpdateTabSelection(false);
			this.EndUpdate();
			base.Invalidate(true);
			NativeMethods.MSG msg = default(NativeMethods.MSG);
			IntPtr handle = base.Handle;
			while (UnsafeNativeMethods.PeekMessage(ref msg, new HandleRef(this, handle), this.tabBaseReLayoutMessage, this.tabBaseReLayoutMessage, 1))
			{
			}
		}

		// Token: 0x0600383F RID: 14399 RVA: 0x000FCE98 File Offset: 0x000FB098
		[SecurityPermission(SecurityAction.LinkDemand, Flags = SecurityPermissionFlag.UnmanagedCode)]
		protected override void WndProc(ref Message m)
		{
			int num = m.Msg;
			if (num <= 8235)
			{
				if (num != 78)
				{
					if (num != 8235)
					{
						goto IL_161;
					}
					this.WmReflectDrawItem(ref m);
					goto IL_161;
				}
			}
			else
			{
				if (num == 8236)
				{
					goto IL_161;
				}
				if (num != 8270)
				{
					goto IL_161;
				}
			}
			NativeMethods.NMHDR nmhdr = (NativeMethods.NMHDR)m.GetLParam(typeof(NativeMethods.NMHDR));
			num = nmhdr.code;
			if (num <= -551)
			{
				if (num != -552)
				{
					if (num == -551)
					{
						if (this.WmSelChange())
						{
							m.Result = (IntPtr)1;
							this.tabControlState[32] = false;
							return;
						}
						this.tabControlState[32] = true;
					}
				}
				else
				{
					if (this.WmSelChanging())
					{
						m.Result = (IntPtr)1;
						this.tabControlState[32] = false;
						return;
					}
					if (base.ValidationCancelled)
					{
						m.Result = (IntPtr)1;
						this.tabControlState[32] = false;
						return;
					}
					this.tabControlState[32] = true;
				}
			}
			else if (num == -530 || num == -520)
			{
				UnsafeNativeMethods.SendMessage(new HandleRef(nmhdr, nmhdr.hwndFrom), 1048, 0, SystemInformation.MaxWindowTrackSize.Width);
				this.WmNeedText(ref m);
				m.Result = (IntPtr)1;
				return;
			}
			IL_161:
			if (m.Msg == this.tabBaseReLayoutMessage)
			{
				this.WmTabBaseReLayout(ref m);
				return;
			}
			base.WndProc(ref m);
		}

		// Token: 0x0400222B RID: 8747
		private static readonly Size DEFAULT_ITEMSIZE = Size.Empty;

		// Token: 0x0400222C RID: 8748
		private static readonly Point DEFAULT_PADDING = new Point(6, 3);

		// Token: 0x0400222D RID: 8749
		private TabControl.TabPageCollection tabCollection;

		// Token: 0x0400222E RID: 8750
		private TabAlignment alignment;

		// Token: 0x0400222F RID: 8751
		private TabDrawMode drawMode;

		// Token: 0x04002230 RID: 8752
		private ImageList imageList;

		// Token: 0x04002231 RID: 8753
		private Size itemSize = TabControl.DEFAULT_ITEMSIZE;

		// Token: 0x04002232 RID: 8754
		private Point padding = TabControl.DEFAULT_PADDING;

		// Token: 0x04002233 RID: 8755
		private TabSizeMode sizeMode;

		// Token: 0x04002234 RID: 8756
		private TabAppearance appearance;

		// Token: 0x04002235 RID: 8757
		private Rectangle cachedDisplayRect = Rectangle.Empty;

		// Token: 0x04002236 RID: 8758
		private bool currentlyScaling;

		// Token: 0x04002237 RID: 8759
		private int selectedIndex = -1;

		// Token: 0x04002238 RID: 8760
		private Size cachedSize = Size.Empty;

		// Token: 0x04002239 RID: 8761
		private string controlTipText = string.Empty;

		// Token: 0x0400223A RID: 8762
		private bool handleInTable;

		// Token: 0x0400223B RID: 8763
		private EventHandler onSelectedIndexChanged;

		// Token: 0x0400223C RID: 8764
		private DrawItemEventHandler onDrawItem;

		// Token: 0x0400223D RID: 8765
		private static readonly object EVENT_DESELECTING = new object();

		// Token: 0x0400223E RID: 8766
		private static readonly object EVENT_DESELECTED = new object();

		// Token: 0x0400223F RID: 8767
		private static readonly object EVENT_SELECTING = new object();

		// Token: 0x04002240 RID: 8768
		private static readonly object EVENT_SELECTED = new object();

		// Token: 0x04002241 RID: 8769
		private static readonly object EVENT_RIGHTTOLEFTLAYOUTCHANGED = new object();

		// Token: 0x04002242 RID: 8770
		private const int TABCONTROLSTATE_hotTrack = 1;

		// Token: 0x04002243 RID: 8771
		private const int TABCONTROLSTATE_multiline = 2;

		// Token: 0x04002244 RID: 8772
		private const int TABCONTROLSTATE_showToolTips = 4;

		// Token: 0x04002245 RID: 8773
		private const int TABCONTROLSTATE_getTabRectfromItemSize = 8;

		// Token: 0x04002246 RID: 8774
		private const int TABCONTROLSTATE_fromCreateHandles = 16;

		// Token: 0x04002247 RID: 8775
		private const int TABCONTROLSTATE_UISelection = 32;

		// Token: 0x04002248 RID: 8776
		private const int TABCONTROLSTATE_selectFirstControl = 64;

		// Token: 0x04002249 RID: 8777
		private const int TABCONTROLSTATE_insertingItem = 128;

		// Token: 0x0400224A RID: 8778
		private const int TABCONTROLSTATE_autoSize = 256;

		// Token: 0x0400224B RID: 8779
		private BitVector32 tabControlState;

		// Token: 0x0400224C RID: 8780
		private readonly int tabBaseReLayoutMessage = SafeNativeMethods.RegisterWindowMessage(Application.WindowMessagesVersion + "_TabBaseReLayout");

		// Token: 0x0400224D RID: 8781
		private TabPage[] tabPages;

		// Token: 0x0400224E RID: 8782
		private int tabPageCount;

		// Token: 0x0400224F RID: 8783
		private int lastSelection;

		// Token: 0x04002250 RID: 8784
		private bool rightToLeftLayout;

		// Token: 0x04002251 RID: 8785
		private bool skipUpdateSize;

		// Token: 0x02000721 RID: 1825
		public class TabPageCollection : IList, ICollection, IEnumerable
		{
			// Token: 0x06006073 RID: 24691 RVA: 0x0018B812 File Offset: 0x00189A12
			public TabPageCollection(TabControl owner)
			{
				if (owner == null)
				{
					throw new ArgumentNullException("owner");
				}
				this.owner = owner;
			}

			// Token: 0x1700170D RID: 5901
			public virtual TabPage this[int index]
			{
				get
				{
					return this.owner.GetTabPage(index);
				}
				set
				{
					this.owner.SetTabPage(index, value, value.GetTCITEM());
				}
			}

			// Token: 0x1700170E RID: 5902
			object IList.this[int index]
			{
				get
				{
					return this[index];
				}
				set
				{
					if (value is TabPage)
					{
						this[index] = (TabPage)value;
						return;
					}
					throw new ArgumentException("value");
				}
			}

			// Token: 0x1700170F RID: 5903
			public virtual TabPage this[string key]
			{
				get
				{
					if (string.IsNullOrEmpty(key))
					{
						return null;
					}
					int index = this.IndexOfKey(key);
					if (this.IsValidIndex(index))
					{
						return this[index];
					}
					return null;
				}
			}

			// Token: 0x17001710 RID: 5904
			// (get) Token: 0x06006079 RID: 24697 RVA: 0x0018B8B5 File Offset: 0x00189AB5
			[Browsable(false)]
			public int Count
			{
				get
				{
					return this.owner.tabPageCount;
				}
			}

			// Token: 0x17001711 RID: 5905
			// (get) Token: 0x0600607A RID: 24698 RVA: 0x000069ED File Offset: 0x00004BED
			object ICollection.SyncRoot
			{
				get
				{
					return this;
				}
			}

			// Token: 0x17001712 RID: 5906
			// (get) Token: 0x0600607B RID: 24699 RVA: 0x0000E0D4 File Offset: 0x0000C2D4
			bool ICollection.IsSynchronized
			{
				get
				{
					return false;
				}
			}

			// Token: 0x17001713 RID: 5907
			// (get) Token: 0x0600607C RID: 24700 RVA: 0x0000E0D4 File Offset: 0x0000C2D4
			bool IList.IsFixedSize
			{
				get
				{
					return false;
				}
			}

			// Token: 0x17001714 RID: 5908
			// (get) Token: 0x0600607D RID: 24701 RVA: 0x0000E0D4 File Offset: 0x0000C2D4
			public bool IsReadOnly
			{
				get
				{
					return false;
				}
			}

			// Token: 0x0600607E RID: 24702 RVA: 0x0018B8C2 File Offset: 0x00189AC2
			public void Add(TabPage value)
			{
				if (value == null)
				{
					throw new ArgumentNullException("value");
				}
				this.owner.Controls.Add(value);
			}

			// Token: 0x0600607F RID: 24703 RVA: 0x0018B8E3 File Offset: 0x00189AE3
			int IList.Add(object value)
			{
				if (value is TabPage)
				{
					this.Add((TabPage)value);
					return this.IndexOf((TabPage)value);
				}
				throw new ArgumentException("value");
			}

			// Token: 0x06006080 RID: 24704 RVA: 0x0018B910 File Offset: 0x00189B10
			public void Add(string text)
			{
				this.Add(new TabPage
				{
					Text = text
				});
			}

			// Token: 0x06006081 RID: 24705 RVA: 0x0018B934 File Offset: 0x00189B34
			public void Add(string key, string text)
			{
				this.Add(new TabPage
				{
					Name = key,
					Text = text
				});
			}

			// Token: 0x06006082 RID: 24706 RVA: 0x0018B95C File Offset: 0x00189B5C
			public void Add(string key, string text, int imageIndex)
			{
				this.Add(new TabPage
				{
					Name = key,
					Text = text,
					ImageIndex = imageIndex
				});
			}

			// Token: 0x06006083 RID: 24707 RVA: 0x0018B98C File Offset: 0x00189B8C
			public void Add(string key, string text, string imageKey)
			{
				this.Add(new TabPage
				{
					Name = key,
					Text = text,
					ImageKey = imageKey
				});
			}

			// Token: 0x06006084 RID: 24708 RVA: 0x0018B9BC File Offset: 0x00189BBC
			public void AddRange(TabPage[] pages)
			{
				if (pages == null)
				{
					throw new ArgumentNullException("pages");
				}
				foreach (TabPage value in pages)
				{
					this.Add(value);
				}
			}

			// Token: 0x06006085 RID: 24709 RVA: 0x0018B9F2 File Offset: 0x00189BF2
			public bool Contains(TabPage page)
			{
				if (page == null)
				{
					throw new ArgumentNullException("value");
				}
				return this.IndexOf(page) != -1;
			}

			// Token: 0x06006086 RID: 24710 RVA: 0x0018BA0F File Offset: 0x00189C0F
			bool IList.Contains(object page)
			{
				return page is TabPage && this.Contains((TabPage)page);
			}

			// Token: 0x06006087 RID: 24711 RVA: 0x0018BA27 File Offset: 0x00189C27
			public virtual bool ContainsKey(string key)
			{
				return this.IsValidIndex(this.IndexOfKey(key));
			}

			// Token: 0x06006088 RID: 24712 RVA: 0x0018BA38 File Offset: 0x00189C38
			public int IndexOf(TabPage page)
			{
				if (page == null)
				{
					throw new ArgumentNullException("value");
				}
				for (int i = 0; i < this.Count; i++)
				{
					if (this[i] == page)
					{
						return i;
					}
				}
				return -1;
			}

			// Token: 0x06006089 RID: 24713 RVA: 0x0018BA71 File Offset: 0x00189C71
			int IList.IndexOf(object page)
			{
				if (page is TabPage)
				{
					return this.IndexOf((TabPage)page);
				}
				return -1;
			}

			// Token: 0x0600608A RID: 24714 RVA: 0x0018BA8C File Offset: 0x00189C8C
			public virtual int IndexOfKey(string key)
			{
				if (string.IsNullOrEmpty(key))
				{
					return -1;
				}
				if (this.IsValidIndex(this.lastAccessedIndex) && WindowsFormsUtils.SafeCompareStrings(this[this.lastAccessedIndex].Name, key, true))
				{
					return this.lastAccessedIndex;
				}
				for (int i = 0; i < this.Count; i++)
				{
					if (WindowsFormsUtils.SafeCompareStrings(this[i].Name, key, true))
					{
						this.lastAccessedIndex = i;
						return i;
					}
				}
				this.lastAccessedIndex = -1;
				return -1;
			}

			// Token: 0x0600608B RID: 24715 RVA: 0x0018BB0C File Offset: 0x00189D0C
			public void Insert(int index, TabPage tabPage)
			{
				this.owner.InsertItem(index, tabPage);
				try
				{
					this.owner.InsertingItem = true;
					this.owner.Controls.Add(tabPage);
				}
				finally
				{
					this.owner.InsertingItem = false;
				}
				this.owner.Controls.SetChildIndex(tabPage, index);
			}

			// Token: 0x0600608C RID: 24716 RVA: 0x0018BB74 File Offset: 0x00189D74
			void IList.Insert(int index, object tabPage)
			{
				if (tabPage is TabPage)
				{
					this.Insert(index, (TabPage)tabPage);
					return;
				}
				throw new ArgumentException("tabPage");
			}

			// Token: 0x0600608D RID: 24717 RVA: 0x0018BB98 File Offset: 0x00189D98
			public void Insert(int index, string text)
			{
				this.Insert(index, new TabPage
				{
					Text = text
				});
			}

			// Token: 0x0600608E RID: 24718 RVA: 0x0018BBBC File Offset: 0x00189DBC
			public void Insert(int index, string key, string text)
			{
				this.Insert(index, new TabPage
				{
					Name = key,
					Text = text
				});
			}

			// Token: 0x0600608F RID: 24719 RVA: 0x0018BBE8 File Offset: 0x00189DE8
			public void Insert(int index, string key, string text, int imageIndex)
			{
				TabPage tabPage = new TabPage();
				tabPage.Name = key;
				tabPage.Text = text;
				this.Insert(index, tabPage);
				tabPage.ImageIndex = imageIndex;
			}

			// Token: 0x06006090 RID: 24720 RVA: 0x0018BC1C File Offset: 0x00189E1C
			public void Insert(int index, string key, string text, string imageKey)
			{
				TabPage tabPage = new TabPage();
				tabPage.Name = key;
				tabPage.Text = text;
				this.Insert(index, tabPage);
				tabPage.ImageKey = imageKey;
			}

			// Token: 0x06006091 RID: 24721 RVA: 0x0018BC4D File Offset: 0x00189E4D
			private bool IsValidIndex(int index)
			{
				return index >= 0 && index < this.Count;
			}

			// Token: 0x06006092 RID: 24722 RVA: 0x0018BC5E File Offset: 0x00189E5E
			public virtual void Clear()
			{
				this.owner.RemoveAll();
			}

			// Token: 0x06006093 RID: 24723 RVA: 0x0018BC6B File Offset: 0x00189E6B
			void ICollection.CopyTo(Array dest, int index)
			{
				if (this.Count > 0)
				{
					Array.Copy(this.owner.GetTabPages(), 0, dest, index, this.Count);
				}
			}

			// Token: 0x06006094 RID: 24724 RVA: 0x0018BC90 File Offset: 0x00189E90
			public IEnumerator GetEnumerator()
			{
				TabPage[] tabPages = this.owner.GetTabPages();
				if (tabPages != null)
				{
					return tabPages.GetEnumerator();
				}
				return new TabPage[0].GetEnumerator();
			}

			// Token: 0x06006095 RID: 24725 RVA: 0x0018BCBE File Offset: 0x00189EBE
			public void Remove(TabPage value)
			{
				if (value == null)
				{
					throw new ArgumentNullException("value");
				}
				this.owner.Controls.Remove(value);
			}

			// Token: 0x06006096 RID: 24726 RVA: 0x0018BCDF File Offset: 0x00189EDF
			void IList.Remove(object value)
			{
				if (value is TabPage)
				{
					this.Remove((TabPage)value);
				}
			}

			// Token: 0x06006097 RID: 24727 RVA: 0x0018BCF5 File Offset: 0x00189EF5
			public void RemoveAt(int index)
			{
				this.owner.Controls.RemoveAt(index);
			}

			// Token: 0x06006098 RID: 24728 RVA: 0x0018BD08 File Offset: 0x00189F08
			public virtual void RemoveByKey(string key)
			{
				int index = this.IndexOfKey(key);
				if (this.IsValidIndex(index))
				{
					this.RemoveAt(index);
				}
			}

			// Token: 0x04004152 RID: 16722
			private TabControl owner;

			// Token: 0x04004153 RID: 16723
			private int lastAccessedIndex = -1;
		}

		// Token: 0x02000722 RID: 1826
		[ComVisible(false)]
		public new class ControlCollection : Control.ControlCollection
		{
			// Token: 0x06006099 RID: 24729 RVA: 0x0018BD2D File Offset: 0x00189F2D
			public ControlCollection(TabControl owner) : base(owner)
			{
				this.owner = owner;
			}

			// Token: 0x0600609A RID: 24730 RVA: 0x0018BD40 File Offset: 0x00189F40
			public override void Add(Control value)
			{
				if (!(value is TabPage))
				{
					throw new ArgumentException(SR.GetString("TabControlInvalidTabPageType", new object[]
					{
						value.GetType().Name
					}));
				}
				TabPage tabPage = (TabPage)value;
				if (!this.owner.InsertingItem)
				{
					if (this.owner.IsHandleCreated)
					{
						this.owner.AddTabPage(tabPage, tabPage.GetTCITEM());
					}
					else
					{
						this.owner.Insert(this.owner.TabCount, tabPage);
					}
				}
				base.Add(tabPage);
				tabPage.Visible = false;
				if (this.owner.IsHandleCreated)
				{
					tabPage.Bounds = this.owner.DisplayRectangle;
				}
				ISite site = this.owner.Site;
				if (site != null && tabPage.Site == null)
				{
					IContainer container = site.Container;
					if (container != null)
					{
						container.Add(tabPage);
					}
				}
				this.owner.ApplyItemSize();
				this.owner.UpdateTabSelection(false);
			}

			// Token: 0x0600609B RID: 24731 RVA: 0x0018BE34 File Offset: 0x0018A034
			public override void Remove(Control value)
			{
				base.Remove(value);
				if (!(value is TabPage))
				{
					return;
				}
				int num = this.owner.FindTabPage((TabPage)value);
				int selectedIndex = this.owner.SelectedIndex;
				if (num != -1)
				{
					this.owner.RemoveTabPage(num);
					if (num == selectedIndex)
					{
						this.owner.SelectedIndex = 0;
					}
				}
				this.owner.UpdateTabSelection(false);
			}

			// Token: 0x04004154 RID: 16724
			private TabControl owner;
		}
	}
}
