using System;
using System.Collections;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Drawing;
using System.Globalization;
using System.Runtime.InteropServices;
using System.Security.Permissions;

namespace System.Windows.Forms
{
	// Token: 0x02000398 RID: 920
	[ComVisible(true)]
	[ClassInterface(ClassInterfaceType.AutoDispatch)]
	[DefaultEvent("ButtonClick")]
	[Designer("System.Windows.Forms.Design.ToolBarDesigner, System.Design, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a")]
	[DefaultProperty("Buttons")]
	public class ToolBar : Control
	{
		// Token: 0x06003A2C RID: 14892 RVA: 0x00102BE8 File Offset: 0x00100DE8
		public ToolBar()
		{
			this.toolBarState = new BitVector32(31);
			base.SetStyle(ControlStyles.UserPaint, false);
			base.SetStyle(ControlStyles.FixedHeight, this.AutoSize);
			base.SetStyle(ControlStyles.FixedWidth, false);
			this.TabStop = false;
			this.Dock = DockStyle.Top;
			this.buttonsCollection = new ToolBar.ToolBarButtonCollection(this);
		}

		// Token: 0x17000E86 RID: 3718
		// (get) Token: 0x06003A2D RID: 14893 RVA: 0x00102C70 File Offset: 0x00100E70
		// (set) Token: 0x06003A2E RID: 14894 RVA: 0x00102C78 File Offset: 0x00100E78
		[SRCategory("CatBehavior")]
		[DefaultValue(ToolBarAppearance.Normal)]
		[Localizable(true)]
		[SRDescription("ToolBarAppearanceDescr")]
		public ToolBarAppearance Appearance
		{
			get
			{
				return this.appearance;
			}
			set
			{
				if (!ClientUtils.IsEnumValid(value, (int)value, 0, 1))
				{
					throw new InvalidEnumArgumentException("value", (int)value, typeof(ToolBarAppearance));
				}
				if (value != this.appearance)
				{
					this.appearance = value;
					base.RecreateHandle();
				}
			}
		}

		// Token: 0x17000E87 RID: 3719
		// (get) Token: 0x06003A2F RID: 14895 RVA: 0x00102CB6 File Offset: 0x00100EB6
		// (set) Token: 0x06003A30 RID: 14896 RVA: 0x00102CC8 File Offset: 0x00100EC8
		[SRCategory("CatBehavior")]
		[DefaultValue(true)]
		[Localizable(true)]
		[SRDescription("ToolBarAutoSizeDescr")]
		[Browsable(true)]
		[EditorBrowsable(EditorBrowsableState.Always)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
		public override bool AutoSize
		{
			get
			{
				return this.toolBarState[16];
			}
			set
			{
				if (this.AutoSize != value)
				{
					this.toolBarState[16] = value;
					if (this.Dock == DockStyle.Left || this.Dock == DockStyle.Right)
					{
						base.SetStyle(ControlStyles.FixedWidth, this.AutoSize);
						base.SetStyle(ControlStyles.FixedHeight, false);
					}
					else
					{
						base.SetStyle(ControlStyles.FixedHeight, this.AutoSize);
						base.SetStyle(ControlStyles.FixedWidth, false);
					}
					this.AdjustSize(this.Dock);
					this.OnAutoSizeChanged(EventArgs.Empty);
				}
			}
		}

		// Token: 0x140002DA RID: 730
		// (add) Token: 0x06003A31 RID: 14897 RVA: 0x0001BB0E File Offset: 0x00019D0E
		// (remove) Token: 0x06003A32 RID: 14898 RVA: 0x0001BB17 File Offset: 0x00019D17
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

		// Token: 0x17000E88 RID: 3720
		// (get) Token: 0x06003A33 RID: 14899 RVA: 0x00012091 File Offset: 0x00010291
		// (set) Token: 0x06003A34 RID: 14900 RVA: 0x00012099 File Offset: 0x00010299
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		public override Color BackColor
		{
			get
			{
				return base.BackColor;
			}
			set
			{
				base.BackColor = value;
			}
		}

		// Token: 0x140002DB RID: 731
		// (add) Token: 0x06003A35 RID: 14901 RVA: 0x00050CCA File Offset: 0x0004EECA
		// (remove) Token: 0x06003A36 RID: 14902 RVA: 0x00050CD3 File Offset: 0x0004EED3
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

		// Token: 0x17000E89 RID: 3721
		// (get) Token: 0x06003A37 RID: 14903 RVA: 0x000120A2 File Offset: 0x000102A2
		// (set) Token: 0x06003A38 RID: 14904 RVA: 0x000120AA File Offset: 0x000102AA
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

		// Token: 0x140002DC RID: 732
		// (add) Token: 0x06003A39 RID: 14905 RVA: 0x0001FE61 File Offset: 0x0001E061
		// (remove) Token: 0x06003A3A RID: 14906 RVA: 0x0001FE6A File Offset: 0x0001E06A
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

		// Token: 0x17000E8A RID: 3722
		// (get) Token: 0x06003A3B RID: 14907 RVA: 0x000120B3 File Offset: 0x000102B3
		// (set) Token: 0x06003A3C RID: 14908 RVA: 0x000120BB File Offset: 0x000102BB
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

		// Token: 0x140002DD RID: 733
		// (add) Token: 0x06003A3D RID: 14909 RVA: 0x0001FE73 File Offset: 0x0001E073
		// (remove) Token: 0x06003A3E RID: 14910 RVA: 0x0001FE7C File Offset: 0x0001E07C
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

		// Token: 0x17000E8B RID: 3723
		// (get) Token: 0x06003A3F RID: 14911 RVA: 0x00102D45 File Offset: 0x00100F45
		// (set) Token: 0x06003A40 RID: 14912 RVA: 0x00102D4D File Offset: 0x00100F4D
		[SRCategory("CatAppearance")]
		[DefaultValue(BorderStyle.None)]
		[DispId(-504)]
		[SRDescription("ToolBarBorderStyleDescr")]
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
				if (this.borderStyle != value)
				{
					this.borderStyle = value;
					base.RecreateHandle();
				}
			}
		}

		// Token: 0x17000E8C RID: 3724
		// (get) Token: 0x06003A41 RID: 14913 RVA: 0x00102D8B File Offset: 0x00100F8B
		[SRCategory("CatBehavior")]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		[Localizable(true)]
		[SRDescription("ToolBarButtonsDescr")]
		[MergableProperty(false)]
		public ToolBar.ToolBarButtonCollection Buttons
		{
			get
			{
				return this.buttonsCollection;
			}
		}

		// Token: 0x17000E8D RID: 3725
		// (get) Token: 0x06003A42 RID: 14914 RVA: 0x00102D94 File Offset: 0x00100F94
		// (set) Token: 0x06003A43 RID: 14915 RVA: 0x00102E14 File Offset: 0x00101014
		[SRCategory("CatAppearance")]
		[RefreshProperties(RefreshProperties.All)]
		[Localizable(true)]
		[SRDescription("ToolBarButtonSizeDescr")]
		public Size ButtonSize
		{
			get
			{
				if (!this.buttonSize.IsEmpty)
				{
					return this.buttonSize;
				}
				if (base.IsHandleCreated && this.buttons != null && this.buttonCount > 0)
				{
					int num = (int)((long)base.SendMessage(1082, 0, 0));
					if (num > 0)
					{
						return new Size(NativeMethods.Util.LOWORD(num), NativeMethods.Util.HIWORD(num));
					}
				}
				if (this.TextAlign == ToolBarTextAlign.Underneath)
				{
					return new Size(39, 36);
				}
				return new Size(23, 22);
			}
			set
			{
				if (value.Width < 0 || value.Height < 0)
				{
					throw new ArgumentOutOfRangeException("ButtonSize", SR.GetString("InvalidArgument", new object[]
					{
						"ButtonSize",
						value.ToString()
					}));
				}
				if (this.buttonSize != value)
				{
					this.buttonSize = value;
					this.maxWidth = -1;
					base.RecreateHandle();
					this.AdjustSize(this.Dock);
				}
			}
		}

		// Token: 0x17000E8E RID: 3726
		// (get) Token: 0x06003A44 RID: 14916 RVA: 0x00102E98 File Offset: 0x00101098
		protected override CreateParams CreateParams
		{
			[SecurityPermission(SecurityAction.LinkDemand, Flags = SecurityPermissionFlag.UnmanagedCode)]
			get
			{
				CreateParams createParams = base.CreateParams;
				createParams.ClassName = "ToolbarWindow32";
				createParams.Style |= 12;
				if (!this.Divider)
				{
					createParams.Style |= 64;
				}
				if (this.Wrappable)
				{
					createParams.Style |= 512;
				}
				if (this.ShowToolTips && !base.DesignMode)
				{
					createParams.Style |= 256;
				}
				createParams.ExStyle &= -513;
				createParams.Style &= -8388609;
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
				ToolBarAppearance toolBarAppearance = this.appearance;
				if (toolBarAppearance != ToolBarAppearance.Normal && toolBarAppearance == ToolBarAppearance.Flat)
				{
					createParams.Style |= 2048;
				}
				ToolBarTextAlign toolBarTextAlign = this.textAlign;
				if (toolBarTextAlign != ToolBarTextAlign.Underneath && toolBarTextAlign == ToolBarTextAlign.Right)
				{
					createParams.Style |= 4096;
				}
				return createParams;
			}
		}

		// Token: 0x17000E8F RID: 3727
		// (get) Token: 0x06003A45 RID: 14917 RVA: 0x0001BC73 File Offset: 0x00019E73
		protected override ImeMode DefaultImeMode
		{
			get
			{
				return ImeMode.Disable;
			}
		}

		// Token: 0x17000E90 RID: 3728
		// (get) Token: 0x06003A46 RID: 14918 RVA: 0x000F7AD5 File Offset: 0x000F5CD5
		protected override Size DefaultSize
		{
			get
			{
				return new Size(100, 22);
			}
		}

		// Token: 0x17000E91 RID: 3729
		// (get) Token: 0x06003A47 RID: 14919 RVA: 0x00102FB3 File Offset: 0x001011B3
		// (set) Token: 0x06003A48 RID: 14920 RVA: 0x00102FC1 File Offset: 0x001011C1
		[SRCategory("CatAppearance")]
		[DefaultValue(true)]
		[SRDescription("ToolBarDividerDescr")]
		public bool Divider
		{
			get
			{
				return this.toolBarState[4];
			}
			set
			{
				if (this.Divider != value)
				{
					this.toolBarState[4] = value;
					base.RecreateHandle();
				}
			}
		}

		// Token: 0x17000E92 RID: 3730
		// (get) Token: 0x06003A49 RID: 14921 RVA: 0x000F3FEE File Offset: 0x000F21EE
		// (set) Token: 0x06003A4A RID: 14922 RVA: 0x00102FE0 File Offset: 0x001011E0
		[Localizable(true)]
		[DefaultValue(DockStyle.Top)]
		public override DockStyle Dock
		{
			get
			{
				return base.Dock;
			}
			set
			{
				if (!ClientUtils.IsEnumValid(value, (int)value, 0, 5))
				{
					throw new InvalidEnumArgumentException("value", (int)value, typeof(DockStyle));
				}
				if (this.Dock != value)
				{
					if (value == DockStyle.Left || value == DockStyle.Right)
					{
						base.SetStyle(ControlStyles.FixedWidth, this.AutoSize);
						base.SetStyle(ControlStyles.FixedHeight, false);
					}
					else
					{
						base.SetStyle(ControlStyles.FixedHeight, this.AutoSize);
						base.SetStyle(ControlStyles.FixedWidth, false);
					}
					this.AdjustSize(value);
					base.Dock = value;
				}
			}
		}

		// Token: 0x17000E93 RID: 3731
		// (get) Token: 0x06003A4B RID: 14923 RVA: 0x000A2F02 File Offset: 0x000A1102
		// (set) Token: 0x06003A4C RID: 14924 RVA: 0x000A2F0A File Offset: 0x000A110A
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

		// Token: 0x17000E94 RID: 3732
		// (get) Token: 0x06003A4D RID: 14925 RVA: 0x00103062 File Offset: 0x00101262
		// (set) Token: 0x06003A4E RID: 14926 RVA: 0x00103070 File Offset: 0x00101270
		[DefaultValue(false)]
		[SRCategory("CatAppearance")]
		[Localizable(true)]
		[SRDescription("ToolBarDropDownArrowsDescr")]
		public bool DropDownArrows
		{
			get
			{
				return this.toolBarState[2];
			}
			set
			{
				if (this.DropDownArrows != value)
				{
					this.toolBarState[2] = value;
					base.RecreateHandle();
				}
			}
		}

		// Token: 0x17000E95 RID: 3733
		// (get) Token: 0x06003A4F RID: 14927 RVA: 0x00012162 File Offset: 0x00010362
		// (set) Token: 0x06003A50 RID: 14928 RVA: 0x0001216A File Offset: 0x0001036A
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

		// Token: 0x140002DE RID: 734
		// (add) Token: 0x06003A51 RID: 14929 RVA: 0x000529B6 File Offset: 0x00050BB6
		// (remove) Token: 0x06003A52 RID: 14930 RVA: 0x000529BF File Offset: 0x00050BBF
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

		// Token: 0x17000E96 RID: 3734
		// (get) Token: 0x06003A53 RID: 14931 RVA: 0x0010308E File Offset: 0x0010128E
		// (set) Token: 0x06003A54 RID: 14932 RVA: 0x00103098 File Offset: 0x00101298
		[SRCategory("CatBehavior")]
		[DefaultValue(null)]
		[SRDescription("ToolBarImageListDescr")]
		public ImageList ImageList
		{
			get
			{
				return this.imageList;
			}
			set
			{
				if (value != this.imageList)
				{
					EventHandler value2 = new EventHandler(this.ImageListRecreateHandle);
					EventHandler value3 = new EventHandler(this.DetachImageList);
					if (this.imageList != null)
					{
						this.imageList.Disposed -= value3;
						this.imageList.RecreateHandle -= value2;
					}
					this.imageList = value;
					if (value != null)
					{
						value.Disposed += value3;
						value.RecreateHandle += value2;
					}
					if (base.IsHandleCreated)
					{
						base.RecreateHandle();
					}
				}
			}
		}

		// Token: 0x17000E97 RID: 3735
		// (get) Token: 0x06003A55 RID: 14933 RVA: 0x0010310E File Offset: 0x0010130E
		[SRCategory("CatBehavior")]
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Advanced)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[SRDescription("ToolBarImageSizeDescr")]
		public Size ImageSize
		{
			get
			{
				if (this.imageList != null)
				{
					return this.imageList.ImageSize;
				}
				return new Size(0, 0);
			}
		}

		// Token: 0x17000E98 RID: 3736
		// (get) Token: 0x06003A56 RID: 14934 RVA: 0x000120C4 File Offset: 0x000102C4
		// (set) Token: 0x06003A57 RID: 14935 RVA: 0x000120CC File Offset: 0x000102CC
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

		// Token: 0x140002DF RID: 735
		// (add) Token: 0x06003A58 RID: 14936 RVA: 0x0001C00C File Offset: 0x0001A20C
		// (remove) Token: 0x06003A59 RID: 14937 RVA: 0x0001C015 File Offset: 0x0001A215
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

		// Token: 0x17000E99 RID: 3737
		// (get) Token: 0x06003A5A RID: 14938 RVA: 0x0010312C File Offset: 0x0010132C
		internal int PreferredHeight
		{
			get
			{
				int num;
				if (this.buttons == null || this.buttonCount == 0 || !base.IsHandleCreated)
				{
					num = this.ButtonSize.Height;
				}
				else
				{
					NativeMethods.RECT rect = default(NativeMethods.RECT);
					int num2 = 0;
					while (num2 < this.buttons.Length && (this.buttons[num2] == null || !this.buttons[num2].Visible))
					{
						num2++;
					}
					if (num2 == this.buttons.Length)
					{
						num2 = 0;
					}
					base.SendMessage(1075, num2, ref rect);
					num = rect.bottom - rect.top;
				}
				if (this.Wrappable && base.IsHandleCreated)
				{
					num *= (int)((long)base.SendMessage(1064, 0, 0));
				}
				num = ((num > 0) ? num : 1);
				BorderStyle borderStyle = this.borderStyle;
				if (borderStyle != BorderStyle.FixedSingle)
				{
					if (borderStyle == BorderStyle.Fixed3D)
					{
						num += SystemInformation.Border3DSize.Height;
					}
				}
				else
				{
					num += SystemInformation.BorderSize.Height;
				}
				if (this.Divider)
				{
					num += 2;
				}
				return num + 4;
			}
		}

		// Token: 0x17000E9A RID: 3738
		// (get) Token: 0x06003A5B RID: 14939 RVA: 0x00103238 File Offset: 0x00101438
		internal int PreferredWidth
		{
			get
			{
				if (this.maxWidth == -1)
				{
					if (!base.IsHandleCreated || this.buttons == null)
					{
						this.maxWidth = this.ButtonSize.Width;
					}
					else
					{
						NativeMethods.RECT rect = default(NativeMethods.RECT);
						for (int i = 0; i < this.buttonCount; i++)
						{
							base.SendMessage(1075, 0, ref rect);
							if (rect.right - rect.left > this.maxWidth)
							{
								this.maxWidth = rect.right - rect.left;
							}
						}
					}
				}
				int num = this.maxWidth;
				if (this.borderStyle != BorderStyle.None)
				{
					num += SystemInformation.BorderSize.Height * 4 + 3;
				}
				return num;
			}
		}

		// Token: 0x17000E9B RID: 3739
		// (get) Token: 0x06003A5C RID: 14940 RVA: 0x000DADFF File Offset: 0x000D8FFF
		// (set) Token: 0x06003A5D RID: 14941 RVA: 0x000BDE89 File Offset: 0x000BC089
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		public override RightToLeft RightToLeft
		{
			get
			{
				return base.RightToLeft;
			}
			set
			{
				base.RightToLeft = value;
			}
		}

		// Token: 0x140002E0 RID: 736
		// (add) Token: 0x06003A5E RID: 14942 RVA: 0x000DAE07 File Offset: 0x000D9007
		// (remove) Token: 0x06003A5F RID: 14943 RVA: 0x000DAE10 File Offset: 0x000D9010
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		public new event EventHandler RightToLeftChanged
		{
			add
			{
				base.RightToLeftChanged += value;
			}
			remove
			{
				base.RightToLeftChanged -= value;
			}
		}

		// Token: 0x06003A60 RID: 14944 RVA: 0x001032E8 File Offset: 0x001014E8
		[EditorBrowsable(EditorBrowsableState.Never)]
		protected override void ScaleCore(float dx, float dy)
		{
			this.currentScaleDX = dx;
			this.currentScaleDY = dy;
			base.ScaleCore(dx, dy);
			this.UpdateButtons();
		}

		// Token: 0x06003A61 RID: 14945 RVA: 0x00103306 File Offset: 0x00101506
		protected override void ScaleControl(SizeF factor, BoundsSpecified specified)
		{
			this.currentScaleDX = factor.Width;
			this.currentScaleDY = factor.Height;
			base.ScaleControl(factor, specified);
		}

		// Token: 0x17000E9C RID: 3740
		// (get) Token: 0x06003A62 RID: 14946 RVA: 0x0010332A File Offset: 0x0010152A
		// (set) Token: 0x06003A63 RID: 14947 RVA: 0x00103338 File Offset: 0x00101538
		[SRCategory("CatBehavior")]
		[DefaultValue(false)]
		[Localizable(true)]
		[SRDescription("ToolBarShowToolTipsDescr")]
		public bool ShowToolTips
		{
			get
			{
				return this.toolBarState[8];
			}
			set
			{
				if (this.ShowToolTips != value)
				{
					this.toolBarState[8] = value;
					base.RecreateHandle();
				}
			}
		}

		// Token: 0x17000E9D RID: 3741
		// (get) Token: 0x06003A64 RID: 14948 RVA: 0x000AA365 File Offset: 0x000A8565
		// (set) Token: 0x06003A65 RID: 14949 RVA: 0x000AA36D File Offset: 0x000A856D
		[DefaultValue(false)]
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

		// Token: 0x17000E9E RID: 3742
		// (get) Token: 0x06003A66 RID: 14950 RVA: 0x0001C085 File Offset: 0x0001A285
		// (set) Token: 0x06003A67 RID: 14951 RVA: 0x0001C08D File Offset: 0x0001A28D
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		[Bindable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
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

		// Token: 0x140002E1 RID: 737
		// (add) Token: 0x06003A68 RID: 14952 RVA: 0x0003E685 File Offset: 0x0003C885
		// (remove) Token: 0x06003A69 RID: 14953 RVA: 0x0003E68E File Offset: 0x0003C88E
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

		// Token: 0x17000E9F RID: 3743
		// (get) Token: 0x06003A6A RID: 14954 RVA: 0x00103356 File Offset: 0x00101556
		// (set) Token: 0x06003A6B RID: 14955 RVA: 0x0010335E File Offset: 0x0010155E
		[SRCategory("CatAppearance")]
		[DefaultValue(ToolBarTextAlign.Underneath)]
		[Localizable(true)]
		[SRDescription("ToolBarTextAlignDescr")]
		public ToolBarTextAlign TextAlign
		{
			get
			{
				return this.textAlign;
			}
			set
			{
				if (!ClientUtils.IsEnumValid(value, (int)value, 0, 1))
				{
					throw new InvalidEnumArgumentException("value", (int)value, typeof(ToolBarTextAlign));
				}
				if (this.textAlign == value)
				{
					return;
				}
				this.textAlign = value;
				base.RecreateHandle();
			}
		}

		// Token: 0x17000EA0 RID: 3744
		// (get) Token: 0x06003A6C RID: 14956 RVA: 0x0010339D File Offset: 0x0010159D
		// (set) Token: 0x06003A6D RID: 14957 RVA: 0x001033AB File Offset: 0x001015AB
		[SRCategory("CatBehavior")]
		[DefaultValue(true)]
		[Localizable(true)]
		[SRDescription("ToolBarWrappableDescr")]
		public bool Wrappable
		{
			get
			{
				return this.toolBarState[1];
			}
			set
			{
				if (this.Wrappable != value)
				{
					this.toolBarState[1] = value;
					base.RecreateHandle();
				}
			}
		}

		// Token: 0x140002E2 RID: 738
		// (add) Token: 0x06003A6E RID: 14958 RVA: 0x001033C9 File Offset: 0x001015C9
		// (remove) Token: 0x06003A6F RID: 14959 RVA: 0x001033E2 File Offset: 0x001015E2
		[SRCategory("CatBehavior")]
		[SRDescription("ToolBarButtonClickDescr")]
		public event ToolBarButtonClickEventHandler ButtonClick
		{
			add
			{
				this.onButtonClick = (ToolBarButtonClickEventHandler)Delegate.Combine(this.onButtonClick, value);
			}
			remove
			{
				this.onButtonClick = (ToolBarButtonClickEventHandler)Delegate.Remove(this.onButtonClick, value);
			}
		}

		// Token: 0x140002E3 RID: 739
		// (add) Token: 0x06003A70 RID: 14960 RVA: 0x001033FB File Offset: 0x001015FB
		// (remove) Token: 0x06003A71 RID: 14961 RVA: 0x00103414 File Offset: 0x00101614
		[SRCategory("CatBehavior")]
		[SRDescription("ToolBarButtonDropDownDescr")]
		public event ToolBarButtonClickEventHandler ButtonDropDown
		{
			add
			{
				this.onButtonDropDown = (ToolBarButtonClickEventHandler)Delegate.Combine(this.onButtonDropDown, value);
			}
			remove
			{
				this.onButtonDropDown = (ToolBarButtonClickEventHandler)Delegate.Remove(this.onButtonDropDown, value);
			}
		}

		// Token: 0x140002E4 RID: 740
		// (add) Token: 0x06003A72 RID: 14962 RVA: 0x00020E17 File Offset: 0x0001F017
		// (remove) Token: 0x06003A73 RID: 14963 RVA: 0x00020E20 File Offset: 0x0001F020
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

		// Token: 0x06003A74 RID: 14964 RVA: 0x00103430 File Offset: 0x00101630
		private void AdjustSize(DockStyle dock)
		{
			int num = this.requestedSize;
			try
			{
				if (dock == DockStyle.Left || dock == DockStyle.Right)
				{
					base.Width = (this.AutoSize ? this.PreferredWidth : num);
				}
				else
				{
					base.Height = (this.AutoSize ? this.PreferredHeight : num);
				}
			}
			finally
			{
				this.requestedSize = num;
			}
		}

		// Token: 0x06003A75 RID: 14965 RVA: 0x000FBB4D File Offset: 0x000F9D4D
		internal void BeginUpdate()
		{
			base.BeginUpdateInternal();
		}

		// Token: 0x06003A76 RID: 14966 RVA: 0x00103498 File Offset: 0x00101698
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

		// Token: 0x06003A77 RID: 14967 RVA: 0x001034E8 File Offset: 0x001016E8
		private void DetachImageList(object sender, EventArgs e)
		{
			this.ImageList = null;
		}

		// Token: 0x06003A78 RID: 14968 RVA: 0x001034F4 File Offset: 0x001016F4
		protected override void Dispose(bool disposing)
		{
			if (disposing)
			{
				lock (this)
				{
					bool state = base.GetState(4096);
					try
					{
						base.SetState(4096, true);
						if (this.imageList != null)
						{
							this.imageList.Disposed -= this.DetachImageList;
							this.imageList = null;
						}
						if (this.buttonsCollection != null)
						{
							ToolBarButton[] array = new ToolBarButton[this.buttonsCollection.Count];
							((ICollection)this.buttonsCollection).CopyTo(array, 0);
							this.buttonsCollection.Clear();
							foreach (ToolBarButton toolBarButton in array)
							{
								toolBarButton.Dispose();
							}
						}
					}
					finally
					{
						base.SetState(4096, state);
					}
				}
			}
			base.Dispose(disposing);
		}

		// Token: 0x06003A79 RID: 14969 RVA: 0x001035E4 File Offset: 0x001017E4
		internal void EndUpdate()
		{
			base.EndUpdateInternal();
		}

		// Token: 0x06003A7A RID: 14970 RVA: 0x001035F0 File Offset: 0x001017F0
		private void ForceButtonWidths()
		{
			if (this.buttons != null && this.buttonSize.IsEmpty && base.IsHandleCreated)
			{
				this.maxWidth = -1;
				for (int i = 0; i < this.buttonCount; i++)
				{
					NativeMethods.TBBUTTONINFO tbbuttoninfo = new NativeMethods.TBBUTTONINFO
					{
						cbSize = Marshal.SizeOf(typeof(NativeMethods.TBBUTTONINFO)),
						cx = this.buttons[i].Width
					};
					if ((int)tbbuttoninfo.cx > this.maxWidth)
					{
						this.maxWidth = (int)tbbuttoninfo.cx;
					}
					tbbuttoninfo.dwMask = 64;
					UnsafeNativeMethods.SendMessage(new HandleRef(this, base.Handle), NativeMethods.TB_SETBUTTONINFO, i, ref tbbuttoninfo);
				}
			}
		}

		// Token: 0x06003A7B RID: 14971 RVA: 0x001036AA File Offset: 0x001018AA
		private void ImageListRecreateHandle(object sender, EventArgs e)
		{
			if (base.IsHandleCreated)
			{
				base.RecreateHandle();
			}
		}

		// Token: 0x06003A7C RID: 14972 RVA: 0x001036BC File Offset: 0x001018BC
		private void Insert(int index, ToolBarButton button)
		{
			button.parent = this;
			if (this.buttons == null)
			{
				this.buttons = new ToolBarButton[4];
			}
			else if (this.buttons.Length == this.buttonCount)
			{
				ToolBarButton[] destinationArray = new ToolBarButton[this.buttonCount + 4];
				Array.Copy(this.buttons, 0, destinationArray, 0, this.buttonCount);
				this.buttons = destinationArray;
			}
			if (index < this.buttonCount)
			{
				Array.Copy(this.buttons, index, this.buttons, index + 1, this.buttonCount - index);
			}
			this.buttons[index] = button;
			this.buttonCount++;
		}

		// Token: 0x06003A7D RID: 14973 RVA: 0x0010375C File Offset: 0x0010195C
		private void InsertButton(int index, ToolBarButton value)
		{
			if (value == null)
			{
				throw new ArgumentNullException("value");
			}
			if (index < 0 || (this.buttons != null && index > this.buttonCount))
			{
				throw new ArgumentOutOfRangeException("index", SR.GetString("InvalidArgument", new object[]
				{
					"index",
					index.ToString(CultureInfo.CurrentCulture)
				}));
			}
			this.Insert(index, value);
			if (base.IsHandleCreated)
			{
				NativeMethods.TBBUTTON tbbutton = value.GetTBBUTTON(index);
				UnsafeNativeMethods.SendMessage(new HandleRef(this, base.Handle), NativeMethods.TB_INSERTBUTTON, index, ref tbbutton);
			}
			this.UpdateButtons();
		}

		// Token: 0x06003A7E RID: 14974 RVA: 0x001037F8 File Offset: 0x001019F8
		private int InternalAddButton(ToolBarButton button)
		{
			if (button == null)
			{
				throw new ArgumentNullException("button");
			}
			int num = this.buttonCount;
			this.Insert(num, button);
			return num;
		}

		// Token: 0x06003A7F RID: 14975 RVA: 0x00103824 File Offset: 0x00101A24
		internal void InternalSetButton(int index, ToolBarButton value, bool recreate, bool updateText)
		{
			this.buttons[index].parent = null;
			this.buttons[index].stringIndex = (IntPtr)(-1);
			this.buttons[index] = value;
			this.buttons[index].parent = this;
			if (base.IsHandleCreated)
			{
				NativeMethods.TBBUTTONINFO tbbuttoninfo = value.GetTBBUTTONINFO(updateText, index);
				UnsafeNativeMethods.SendMessage(new HandleRef(this, base.Handle), NativeMethods.TB_SETBUTTONINFO, index, ref tbbuttoninfo);
				if (tbbuttoninfo.pszText != IntPtr.Zero)
				{
					Marshal.FreeHGlobal(tbbuttoninfo.pszText);
				}
				if (recreate)
				{
					this.UpdateButtons();
					return;
				}
				base.SendMessage(1057, 0, 0);
				this.ForceButtonWidths();
				base.Invalidate();
			}
		}

		// Token: 0x06003A80 RID: 14976 RVA: 0x001038D6 File Offset: 0x00101AD6
		protected virtual void OnButtonClick(ToolBarButtonClickEventArgs e)
		{
			if (this.onButtonClick != null)
			{
				this.onButtonClick(this, e);
			}
		}

		// Token: 0x06003A81 RID: 14977 RVA: 0x001038ED File Offset: 0x00101AED
		protected virtual void OnButtonDropDown(ToolBarButtonClickEventArgs e)
		{
			if (this.onButtonDropDown != null)
			{
				this.onButtonDropDown(this, e);
			}
		}

		// Token: 0x06003A82 RID: 14978 RVA: 0x00103904 File Offset: 0x00101B04
		protected override void OnHandleCreated(EventArgs e)
		{
			base.OnHandleCreated(e);
			base.SendMessage(1054, Marshal.SizeOf(typeof(NativeMethods.TBBUTTON)), 0);
			if (this.DropDownArrows)
			{
				base.SendMessage(1108, 0, 1);
			}
			if (this.imageList != null)
			{
				base.SendMessage(1072, 0, this.imageList.Handle);
			}
			this.RealizeButtons();
			this.BeginUpdate();
			try
			{
				Size size = base.Size;
				base.Size = new Size(size.Width + 1, size.Height);
				base.Size = size;
			}
			finally
			{
				this.EndUpdate();
			}
		}

		// Token: 0x06003A83 RID: 14979 RVA: 0x001039B8 File Offset: 0x00101BB8
		protected override void OnResize(EventArgs e)
		{
			base.OnResize(e);
			if (this.Wrappable)
			{
				this.AdjustSize(this.Dock);
			}
		}

		// Token: 0x06003A84 RID: 14980 RVA: 0x001039D5 File Offset: 0x00101BD5
		protected override void OnFontChanged(EventArgs e)
		{
			base.OnFontChanged(e);
			if (base.IsHandleCreated)
			{
				if (!this.buttonSize.IsEmpty)
				{
					this.SendToolbarButtonSizeMessage();
					return;
				}
				this.AdjustSize(this.Dock);
				this.ForceButtonWidths();
			}
		}

		// Token: 0x06003A85 RID: 14981 RVA: 0x00103A0C File Offset: 0x00101C0C
		private void RealizeButtons()
		{
			if (this.buttons != null)
			{
				IntPtr intPtr = IntPtr.Zero;
				try
				{
					this.BeginUpdate();
					for (int i = 0; i < this.buttonCount; i++)
					{
						if (this.buttons[i].Text.Length > 0)
						{
							string lparam = this.buttons[i].Text + '\0'.ToString();
							this.buttons[i].stringIndex = base.SendMessage(NativeMethods.TB_ADDSTRING, 0, lparam);
						}
						else
						{
							this.buttons[i].stringIndex = (IntPtr)(-1);
						}
					}
					int num = Marshal.SizeOf(typeof(NativeMethods.TBBUTTON));
					int num2 = this.buttonCount;
					intPtr = Marshal.AllocHGlobal(checked(num * num2));
					for (int j = 0; j < num2; j++)
					{
						NativeMethods.TBBUTTON tbbutton = this.buttons[j].GetTBBUTTON(j);
						Marshal.StructureToPtr(tbbutton, (IntPtr)(checked((long)intPtr + unchecked((long)(checked(num * j))))), true);
						this.buttons[j].parent = this;
					}
					base.SendMessage(NativeMethods.TB_ADDBUTTONS, num2, intPtr);
					base.SendMessage(1057, 0, 0);
					if (!this.buttonSize.IsEmpty)
					{
						this.SendToolbarButtonSizeMessage();
					}
					else
					{
						this.ForceButtonWidths();
					}
					this.AdjustSize(this.Dock);
				}
				finally
				{
					Marshal.FreeHGlobal(intPtr);
					this.EndUpdate();
				}
			}
		}

		// Token: 0x06003A86 RID: 14982 RVA: 0x00103B84 File Offset: 0x00101D84
		private void RemoveAt(int index)
		{
			this.buttons[index].parent = null;
			this.buttons[index].stringIndex = (IntPtr)(-1);
			this.buttonCount--;
			if (index < this.buttonCount)
			{
				Array.Copy(this.buttons, index + 1, this.buttons, index, this.buttonCount - index);
			}
			this.buttons[this.buttonCount] = null;
		}

		// Token: 0x06003A87 RID: 14983 RVA: 0x00103BF4 File Offset: 0x00101DF4
		private void ResetButtonSize()
		{
			this.buttonSize = Size.Empty;
			base.RecreateHandle();
		}

		// Token: 0x06003A88 RID: 14984 RVA: 0x00103C07 File Offset: 0x00101E07
		private void SendToolbarButtonSizeMessage()
		{
			base.SendMessage(1055, 0, NativeMethods.Util.MAKELPARAM((int)((float)this.buttonSize.Width * this.currentScaleDX), (int)((float)this.buttonSize.Height * this.currentScaleDY)));
		}

		// Token: 0x06003A89 RID: 14985 RVA: 0x00103C44 File Offset: 0x00101E44
		protected override void SetBoundsCore(int x, int y, int width, int height, BoundsSpecified specified)
		{
			int num = height;
			int num2 = width;
			base.SetBoundsCore(x, y, width, height, specified);
			Rectangle bounds = base.Bounds;
			if (this.Dock == DockStyle.Left || this.Dock == DockStyle.Right)
			{
				if ((specified & BoundsSpecified.Width) != BoundsSpecified.None)
				{
					this.requestedSize = width;
				}
				if (this.AutoSize)
				{
					width = this.PreferredWidth;
				}
				if (width != num2 && this.Dock == DockStyle.Right)
				{
					int num3 = num2 - width;
					x += num3;
				}
			}
			else
			{
				if ((specified & BoundsSpecified.Height) != BoundsSpecified.None)
				{
					this.requestedSize = height;
				}
				if (this.AutoSize)
				{
					height = this.PreferredHeight;
				}
				if (height != num && this.Dock == DockStyle.Bottom)
				{
					int num4 = num - height;
					y += num4;
				}
			}
			base.SetBoundsCore(x, y, width, height, specified);
		}

		// Token: 0x06003A8A RID: 14986 RVA: 0x00103CF6 File Offset: 0x00101EF6
		private bool ShouldSerializeButtonSize()
		{
			return !this.buttonSize.IsEmpty;
		}

		// Token: 0x06003A8B RID: 14987 RVA: 0x00103D06 File Offset: 0x00101F06
		internal void SetToolTip(ToolTip toolTip)
		{
			UnsafeNativeMethods.SendMessage(new HandleRef(this, base.Handle), 1060, new HandleRef(toolTip, toolTip.Handle), 0);
		}

		// Token: 0x06003A8C RID: 14988 RVA: 0x00103D2C File Offset: 0x00101F2C
		public override string ToString()
		{
			string text = base.ToString();
			text = text + ", Buttons.Count: " + this.buttonCount.ToString(CultureInfo.CurrentCulture);
			if (this.buttonCount > 0)
			{
				text = text + ", Buttons[0]: " + this.buttons[0].ToString();
			}
			return text;
		}

		// Token: 0x06003A8D RID: 14989 RVA: 0x001036AA File Offset: 0x001018AA
		internal void UpdateButtons()
		{
			if (base.IsHandleCreated)
			{
				base.RecreateHandle();
			}
		}

		// Token: 0x06003A8E RID: 14990 RVA: 0x00103D80 File Offset: 0x00101F80
		private void WmNotifyDropDown(ref Message m)
		{
			NativeMethods.NMTOOLBAR nmtoolbar = (NativeMethods.NMTOOLBAR)m.GetLParam(typeof(NativeMethods.NMTOOLBAR));
			ToolBarButton toolBarButton = this.buttons[nmtoolbar.iItem];
			if (toolBarButton == null)
			{
				throw new InvalidOperationException(SR.GetString("ToolBarButtonNotFound"));
			}
			this.OnButtonDropDown(new ToolBarButtonClickEventArgs(toolBarButton));
			Menu dropDownMenu = toolBarButton.DropDownMenu;
			if (dropDownMenu != null)
			{
				NativeMethods.RECT rect = default(NativeMethods.RECT);
				NativeMethods.TPMPARAMS tpmparams = new NativeMethods.TPMPARAMS();
				base.SendMessage(1075, nmtoolbar.iItem, ref rect);
				if (dropDownMenu.GetType().IsAssignableFrom(typeof(ContextMenu)))
				{
					((ContextMenu)dropDownMenu).Show(this, new Point(rect.left, rect.bottom));
					return;
				}
				Menu mainMenu = dropDownMenu.GetMainMenu();
				if (mainMenu != null)
				{
					mainMenu.ProcessInitMenuPopup(dropDownMenu.Handle);
				}
				UnsafeNativeMethods.MapWindowPoints(new HandleRef(nmtoolbar.hdr, nmtoolbar.hdr.hwndFrom), NativeMethods.NullHandleRef, ref rect, 2);
				tpmparams.rcExclude_left = rect.left;
				tpmparams.rcExclude_top = rect.top;
				tpmparams.rcExclude_right = rect.right;
				tpmparams.rcExclude_bottom = rect.bottom;
				SafeNativeMethods.TrackPopupMenuEx(new HandleRef(dropDownMenu, dropDownMenu.Handle), 64, rect.left, rect.bottom, new HandleRef(this, base.Handle), tpmparams);
			}
		}

		// Token: 0x06003A8F RID: 14991 RVA: 0x00103EDC File Offset: 0x001020DC
		private void WmNotifyNeedText(ref Message m)
		{
			NativeMethods.TOOLTIPTEXT tooltiptext = (NativeMethods.TOOLTIPTEXT)m.GetLParam(typeof(NativeMethods.TOOLTIPTEXT));
			int num = (int)tooltiptext.hdr.idFrom;
			ToolBarButton toolBarButton = this.buttons[num];
			if (toolBarButton != null && toolBarButton.ToolTipText != null)
			{
				tooltiptext.lpszText = toolBarButton.ToolTipText;
			}
			else
			{
				tooltiptext.lpszText = null;
			}
			tooltiptext.hinst = IntPtr.Zero;
			if (this.RightToLeft == RightToLeft.Yes)
			{
				tooltiptext.uFlags |= 4;
			}
			Marshal.StructureToPtr(tooltiptext, m.LParam, false);
		}

		// Token: 0x06003A90 RID: 14992 RVA: 0x00103F68 File Offset: 0x00102168
		private void WmNotifyNeedTextA(ref Message m)
		{
			NativeMethods.TOOLTIPTEXTA tooltiptexta = (NativeMethods.TOOLTIPTEXTA)m.GetLParam(typeof(NativeMethods.TOOLTIPTEXTA));
			int num = (int)tooltiptexta.hdr.idFrom;
			ToolBarButton toolBarButton = this.buttons[num];
			if (toolBarButton != null && toolBarButton.ToolTipText != null)
			{
				tooltiptexta.lpszText = toolBarButton.ToolTipText;
			}
			else
			{
				tooltiptexta.lpszText = null;
			}
			tooltiptexta.hinst = IntPtr.Zero;
			if (this.RightToLeft == RightToLeft.Yes)
			{
				tooltiptexta.uFlags |= 4;
			}
			Marshal.StructureToPtr(tooltiptexta, m.LParam, false);
		}

		// Token: 0x06003A91 RID: 14993 RVA: 0x00103FF4 File Offset: 0x001021F4
		private void WmNotifyHotItemChange(ref Message m)
		{
			NativeMethods.NMTBHOTITEM nmtbhotitem = (NativeMethods.NMTBHOTITEM)m.GetLParam(typeof(NativeMethods.NMTBHOTITEM));
			if (16 == (nmtbhotitem.dwFlags & 16))
			{
				this.hotItem = nmtbhotitem.idNew;
				return;
			}
			if (32 == (nmtbhotitem.dwFlags & 32))
			{
				this.hotItem = -1;
				return;
			}
			if (1 == (nmtbhotitem.dwFlags & 1))
			{
				this.hotItem = nmtbhotitem.idNew;
				return;
			}
			if (2 == (nmtbhotitem.dwFlags & 2))
			{
				this.hotItem = nmtbhotitem.idNew;
				return;
			}
			if (4 == (nmtbhotitem.dwFlags & 4))
			{
				this.hotItem = nmtbhotitem.idNew;
				return;
			}
			if (8 == (nmtbhotitem.dwFlags & 8))
			{
				this.hotItem = nmtbhotitem.idNew;
				return;
			}
			if (64 == (nmtbhotitem.dwFlags & 64))
			{
				this.hotItem = nmtbhotitem.idNew;
				return;
			}
			if (128 == (nmtbhotitem.dwFlags & 128))
			{
				this.hotItem = nmtbhotitem.idNew;
				return;
			}
			if (256 == (nmtbhotitem.dwFlags & 256))
			{
				this.hotItem = nmtbhotitem.idNew;
			}
		}

		// Token: 0x06003A92 RID: 14994 RVA: 0x00104100 File Offset: 0x00102300
		private void WmReflectCommand(ref Message m)
		{
			int num = NativeMethods.Util.LOWORD(m.WParam);
			ToolBarButton toolBarButton = this.buttons[num];
			if (toolBarButton != null)
			{
				ToolBarButtonClickEventArgs e = new ToolBarButtonClickEventArgs(toolBarButton);
				this.OnButtonClick(e);
			}
			base.WndProc(ref m);
			base.ResetMouseEventArgs();
		}

		// Token: 0x06003A93 RID: 14995 RVA: 0x00104140 File Offset: 0x00102340
		[SecurityPermission(SecurityAction.LinkDemand, Flags = SecurityPermissionFlag.UnmanagedCode)]
		protected override void WndProc(ref Message m)
		{
			int num = m.Msg;
			if (num != 78 && num != 8270)
			{
				if (num == 8465)
				{
					this.WmReflectCommand(ref m);
				}
			}
			else
			{
				NativeMethods.NMHDR nmhdr = (NativeMethods.NMHDR)m.GetLParam(typeof(NativeMethods.NMHDR));
				num = nmhdr.code;
				if (num <= -706)
				{
					if (num != -713)
					{
						if (num != -710)
						{
							if (num == -706)
							{
								m.Result = (IntPtr)1;
							}
						}
						else
						{
							this.WmNotifyDropDown(ref m);
						}
					}
					else
					{
						this.WmNotifyHotItemChange(ref m);
					}
				}
				else if (num != -530)
				{
					if (num != -521)
					{
						if (num == -520)
						{
							this.WmNotifyNeedTextA(ref m);
							m.Result = (IntPtr)1;
							return;
						}
					}
					else
					{
						NativeMethods.WINDOWPLACEMENT windowplacement = default(NativeMethods.WINDOWPLACEMENT);
						int windowPlacement = UnsafeNativeMethods.GetWindowPlacement(new HandleRef(null, nmhdr.hwndFrom), ref windowplacement);
						if (windowplacement.rcNormalPosition_left == 0 && windowplacement.rcNormalPosition_top == 0 && this.hotItem != -1)
						{
							int num2 = 0;
							for (int i = 0; i <= this.hotItem; i++)
							{
								num2 += this.buttonsCollection[i].GetButtonWidth();
							}
							int num3 = windowplacement.rcNormalPosition_right - windowplacement.rcNormalPosition_left;
							int num4 = windowplacement.rcNormalPosition_bottom - windowplacement.rcNormalPosition_top;
							int x = base.Location.X + num2 + 1;
							int y = base.Location.Y + this.ButtonSize.Height / 2;
							NativeMethods.POINT point = new NativeMethods.POINT(x, y);
							UnsafeNativeMethods.ClientToScreen(new HandleRef(this, base.Handle), point);
							if (point.y < SystemInformation.WorkingArea.Y)
							{
								point.y += this.ButtonSize.Height / 2 + 1;
							}
							if (point.y + num4 > SystemInformation.WorkingArea.Height)
							{
								point.y -= this.ButtonSize.Height / 2 + num4 + 1;
							}
							if (point.x + num3 > SystemInformation.WorkingArea.Right)
							{
								point.x -= this.ButtonSize.Width + num3 + 2;
							}
							SafeNativeMethods.SetWindowPos(new HandleRef(null, nmhdr.hwndFrom), NativeMethods.NullHandleRef, point.x, point.y, 0, 0, 21);
							m.Result = (IntPtr)1;
							return;
						}
					}
				}
				else if (Marshal.SystemDefaultCharSize == 2)
				{
					this.WmNotifyNeedText(ref m);
					m.Result = (IntPtr)1;
					return;
				}
			}
			base.WndProc(ref m);
		}

		// Token: 0x040022FE RID: 8958
		private ToolBar.ToolBarButtonCollection buttonsCollection;

		// Token: 0x040022FF RID: 8959
		internal Size buttonSize = Size.Empty;

		// Token: 0x04002300 RID: 8960
		private int requestedSize;

		// Token: 0x04002301 RID: 8961
		internal const int DDARROW_WIDTH = 15;

		// Token: 0x04002302 RID: 8962
		private ToolBarAppearance appearance;

		// Token: 0x04002303 RID: 8963
		private BorderStyle borderStyle;

		// Token: 0x04002304 RID: 8964
		private ToolBarButton[] buttons;

		// Token: 0x04002305 RID: 8965
		private int buttonCount;

		// Token: 0x04002306 RID: 8966
		private ToolBarTextAlign textAlign;

		// Token: 0x04002307 RID: 8967
		private ImageList imageList;

		// Token: 0x04002308 RID: 8968
		private int maxWidth = -1;

		// Token: 0x04002309 RID: 8969
		private int hotItem = -1;

		// Token: 0x0400230A RID: 8970
		private float currentScaleDX = 1f;

		// Token: 0x0400230B RID: 8971
		private float currentScaleDY = 1f;

		// Token: 0x0400230C RID: 8972
		private const int TOOLBARSTATE_wrappable = 1;

		// Token: 0x0400230D RID: 8973
		private const int TOOLBARSTATE_dropDownArrows = 2;

		// Token: 0x0400230E RID: 8974
		private const int TOOLBARSTATE_divider = 4;

		// Token: 0x0400230F RID: 8975
		private const int TOOLBARSTATE_showToolTips = 8;

		// Token: 0x04002310 RID: 8976
		private const int TOOLBARSTATE_autoSize = 16;

		// Token: 0x04002311 RID: 8977
		private BitVector32 toolBarState;

		// Token: 0x04002312 RID: 8978
		private ToolBarButtonClickEventHandler onButtonClick;

		// Token: 0x04002313 RID: 8979
		private ToolBarButtonClickEventHandler onButtonDropDown;

		// Token: 0x02000728 RID: 1832
		public class ToolBarButtonCollection : IList, ICollection, IEnumerable
		{
			// Token: 0x060060C1 RID: 24769 RVA: 0x0018C6AA File Offset: 0x0018A8AA
			public ToolBarButtonCollection(ToolBar owner)
			{
				this.owner = owner;
			}

			// Token: 0x17001719 RID: 5913
			public virtual ToolBarButton this[int index]
			{
				get
				{
					if (index < 0 || (this.owner.buttons != null && index >= this.owner.buttonCount))
					{
						throw new ArgumentOutOfRangeException("index", SR.GetString("InvalidArgument", new object[]
						{
							"index",
							index.ToString(CultureInfo.CurrentCulture)
						}));
					}
					return this.owner.buttons[index];
				}
				set
				{
					if (index < 0 || (this.owner.buttons != null && index >= this.owner.buttonCount))
					{
						throw new ArgumentOutOfRangeException("index", SR.GetString("InvalidArgument", new object[]
						{
							"index",
							index.ToString(CultureInfo.CurrentCulture)
						}));
					}
					if (value == null)
					{
						throw new ArgumentNullException("value");
					}
					this.owner.InternalSetButton(index, value, true, true);
				}
			}

			// Token: 0x1700171A RID: 5914
			object IList.this[int index]
			{
				get
				{
					return this[index];
				}
				set
				{
					if (value is ToolBarButton)
					{
						this[index] = (ToolBarButton)value;
						return;
					}
					throw new ArgumentException(SR.GetString("ToolBarBadToolBarButton"), "value");
				}
			}

			// Token: 0x1700171B RID: 5915
			public virtual ToolBarButton this[string key]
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

			// Token: 0x1700171C RID: 5916
			// (get) Token: 0x060060C7 RID: 24775 RVA: 0x0018C80D File Offset: 0x0018AA0D
			[Browsable(false)]
			public int Count
			{
				get
				{
					return this.owner.buttonCount;
				}
			}

			// Token: 0x1700171D RID: 5917
			// (get) Token: 0x060060C8 RID: 24776 RVA: 0x000069ED File Offset: 0x00004BED
			object ICollection.SyncRoot
			{
				get
				{
					return this;
				}
			}

			// Token: 0x1700171E RID: 5918
			// (get) Token: 0x060060C9 RID: 24777 RVA: 0x0000E0D4 File Offset: 0x0000C2D4
			bool ICollection.IsSynchronized
			{
				get
				{
					return false;
				}
			}

			// Token: 0x1700171F RID: 5919
			// (get) Token: 0x060060CA RID: 24778 RVA: 0x0000E0D4 File Offset: 0x0000C2D4
			bool IList.IsFixedSize
			{
				get
				{
					return false;
				}
			}

			// Token: 0x17001720 RID: 5920
			// (get) Token: 0x060060CB RID: 24779 RVA: 0x0000E0D4 File Offset: 0x0000C2D4
			public bool IsReadOnly
			{
				get
				{
					return false;
				}
			}

			// Token: 0x060060CC RID: 24780 RVA: 0x0018C81C File Offset: 0x0018AA1C
			public int Add(ToolBarButton button)
			{
				int result = this.owner.InternalAddButton(button);
				if (!this.suspendUpdate)
				{
					this.owner.UpdateButtons();
				}
				return result;
			}

			// Token: 0x060060CD RID: 24781 RVA: 0x0018C84C File Offset: 0x0018AA4C
			public int Add(string text)
			{
				ToolBarButton button = new ToolBarButton(text);
				return this.Add(button);
			}

			// Token: 0x060060CE RID: 24782 RVA: 0x0018C867 File Offset: 0x0018AA67
			int IList.Add(object button)
			{
				if (button is ToolBarButton)
				{
					return this.Add((ToolBarButton)button);
				}
				throw new ArgumentException(SR.GetString("ToolBarBadToolBarButton"), "button");
			}

			// Token: 0x060060CF RID: 24783 RVA: 0x0018C894 File Offset: 0x0018AA94
			public void AddRange(ToolBarButton[] buttons)
			{
				if (buttons == null)
				{
					throw new ArgumentNullException("buttons");
				}
				try
				{
					this.suspendUpdate = true;
					foreach (ToolBarButton button in buttons)
					{
						this.Add(button);
					}
				}
				finally
				{
					this.suspendUpdate = false;
					this.owner.UpdateButtons();
				}
			}

			// Token: 0x060060D0 RID: 24784 RVA: 0x0018C8F8 File Offset: 0x0018AAF8
			public void Clear()
			{
				if (this.owner.buttons == null)
				{
					return;
				}
				for (int i = this.owner.buttonCount; i > 0; i--)
				{
					if (this.owner.IsHandleCreated)
					{
						this.owner.SendMessage(1046, i - 1, 0);
					}
					this.owner.RemoveAt(i - 1);
				}
				this.owner.buttons = null;
				this.owner.buttonCount = 0;
				if (!this.owner.Disposing)
				{
					this.owner.UpdateButtons();
				}
			}

			// Token: 0x060060D1 RID: 24785 RVA: 0x0018C989 File Offset: 0x0018AB89
			public bool Contains(ToolBarButton button)
			{
				return this.IndexOf(button) != -1;
			}

			// Token: 0x060060D2 RID: 24786 RVA: 0x0018C998 File Offset: 0x0018AB98
			bool IList.Contains(object button)
			{
				return button is ToolBarButton && this.Contains((ToolBarButton)button);
			}

			// Token: 0x060060D3 RID: 24787 RVA: 0x0018C9B0 File Offset: 0x0018ABB0
			public virtual bool ContainsKey(string key)
			{
				return this.IsValidIndex(this.IndexOfKey(key));
			}

			// Token: 0x060060D4 RID: 24788 RVA: 0x0018C9BF File Offset: 0x0018ABBF
			void ICollection.CopyTo(Array dest, int index)
			{
				if (this.owner.buttonCount > 0)
				{
					Array.Copy(this.owner.buttons, 0, dest, index, this.owner.buttonCount);
				}
			}

			// Token: 0x060060D5 RID: 24789 RVA: 0x0018C9F0 File Offset: 0x0018ABF0
			public int IndexOf(ToolBarButton button)
			{
				for (int i = 0; i < this.Count; i++)
				{
					if (this[i] == button)
					{
						return i;
					}
				}
				return -1;
			}

			// Token: 0x060060D6 RID: 24790 RVA: 0x0018CA1B File Offset: 0x0018AC1B
			int IList.IndexOf(object button)
			{
				if (button is ToolBarButton)
				{
					return this.IndexOf((ToolBarButton)button);
				}
				return -1;
			}

			// Token: 0x060060D7 RID: 24791 RVA: 0x0018CA34 File Offset: 0x0018AC34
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

			// Token: 0x060060D8 RID: 24792 RVA: 0x0018CAB1 File Offset: 0x0018ACB1
			public void Insert(int index, ToolBarButton button)
			{
				this.owner.InsertButton(index, button);
			}

			// Token: 0x060060D9 RID: 24793 RVA: 0x0018CAC0 File Offset: 0x0018ACC0
			void IList.Insert(int index, object button)
			{
				if (button is ToolBarButton)
				{
					this.Insert(index, (ToolBarButton)button);
					return;
				}
				throw new ArgumentException(SR.GetString("ToolBarBadToolBarButton"), "button");
			}

			// Token: 0x060060DA RID: 24794 RVA: 0x0018CAEC File Offset: 0x0018ACEC
			private bool IsValidIndex(int index)
			{
				return index >= 0 && index < this.Count;
			}

			// Token: 0x060060DB RID: 24795 RVA: 0x0018CB00 File Offset: 0x0018AD00
			public void RemoveAt(int index)
			{
				int num = (this.owner.buttons == null) ? 0 : this.owner.buttonCount;
				if (index < 0 || index >= num)
				{
					throw new ArgumentOutOfRangeException("index", SR.GetString("InvalidArgument", new object[]
					{
						"index",
						index.ToString(CultureInfo.CurrentCulture)
					}));
				}
				if (this.owner.IsHandleCreated)
				{
					this.owner.SendMessage(1046, index, 0);
				}
				this.owner.RemoveAt(index);
				this.owner.UpdateButtons();
			}

			// Token: 0x060060DC RID: 24796 RVA: 0x0018CB9C File Offset: 0x0018AD9C
			public virtual void RemoveByKey(string key)
			{
				int index = this.IndexOfKey(key);
				if (this.IsValidIndex(index))
				{
					this.RemoveAt(index);
				}
			}

			// Token: 0x060060DD RID: 24797 RVA: 0x0018CBC4 File Offset: 0x0018ADC4
			public void Remove(ToolBarButton button)
			{
				int num = this.IndexOf(button);
				if (num != -1)
				{
					this.RemoveAt(num);
				}
			}

			// Token: 0x060060DE RID: 24798 RVA: 0x0018CBE4 File Offset: 0x0018ADE4
			void IList.Remove(object button)
			{
				if (button is ToolBarButton)
				{
					this.Remove((ToolBarButton)button);
				}
			}

			// Token: 0x060060DF RID: 24799 RVA: 0x0018CBFA File Offset: 0x0018ADFA
			public IEnumerator GetEnumerator()
			{
				return new WindowsFormsUtils.ArraySubsetEnumerator(this.owner.buttons, this.owner.buttonCount);
			}

			// Token: 0x04004163 RID: 16739
			private ToolBar owner;

			// Token: 0x04004164 RID: 16740
			private bool suspendUpdate;

			// Token: 0x04004165 RID: 16741
			private int lastAccessedIndex = -1;
		}
	}
}
