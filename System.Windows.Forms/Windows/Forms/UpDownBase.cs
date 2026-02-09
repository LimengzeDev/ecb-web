using System;
using System.ComponentModel;
using System.Drawing;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using System.Windows.Forms.VisualStyles;
using Microsoft.Win32;

namespace System.Windows.Forms
{
	// Token: 0x0200041B RID: 1051
	[ComVisible(true)]
	[ClassInterface(ClassInterfaceType.AutoDispatch)]
	[Designer("System.Windows.Forms.Design.UpDownBaseDesigner, System.Design, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a")]
	public abstract class UpDownBase : ContainerControl
	{
		// Token: 0x060048E4 RID: 18660 RVA: 0x00131870 File Offset: 0x0012FA70
		public UpDownBase()
		{
			if (DpiHelper.IsScalingRequired)
			{
				this.defaultButtonsWidth = base.LogicalToDeviceUnits(16);
			}
			this.upDownButtons = new UpDownBase.UpDownButtons(this);
			this.upDownEdit = new UpDownBase.UpDownEdit(this);
			this.upDownEdit.BorderStyle = BorderStyle.None;
			this.upDownEdit.AutoSize = false;
			this.upDownEdit.KeyDown += this.OnTextBoxKeyDown;
			this.upDownEdit.KeyPress += this.OnTextBoxKeyPress;
			this.upDownEdit.TextChanged += this.OnTextBoxTextChanged;
			this.upDownEdit.LostFocus += this.OnTextBoxLostFocus;
			this.upDownEdit.Resize += this.OnTextBoxResize;
			this.upDownButtons.TabStop = false;
			this.upDownButtons.Size = new Size(this.defaultButtonsWidth, this.PreferredHeight);
			this.upDownButtons.UpDown += this.OnUpDown;
			base.Controls.AddRange(new Control[]
			{
				this.upDownButtons,
				this.upDownEdit
			});
			base.SetStyle(ControlStyles.Opaque | ControlStyles.ResizeRedraw | ControlStyles.FixedHeight, true);
			base.SetStyle(ControlStyles.StandardClick, false);
			base.SetStyle(ControlStyles.UseTextForAccessibility, false);
		}

		// Token: 0x170011E6 RID: 4582
		// (get) Token: 0x060048E5 RID: 18661 RVA: 0x0000E0D4 File Offset: 0x0000C2D4
		// (set) Token: 0x060048E6 RID: 18662 RVA: 0x0000704A File Offset: 0x0000524A
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public override bool AutoScroll
		{
			get
			{
				return false;
			}
			set
			{
			}
		}

		// Token: 0x170011E7 RID: 4583
		// (get) Token: 0x060048E7 RID: 18663 RVA: 0x000F3EF0 File Offset: 0x000F20F0
		// (set) Token: 0x060048E8 RID: 18664 RVA: 0x000F3EF8 File Offset: 0x000F20F8
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public new Size AutoScrollMargin
		{
			get
			{
				return base.AutoScrollMargin;
			}
			set
			{
				base.AutoScrollMargin = value;
			}
		}

		// Token: 0x170011E8 RID: 4584
		// (get) Token: 0x060048E9 RID: 18665 RVA: 0x000F3EDF File Offset: 0x000F20DF
		// (set) Token: 0x060048EA RID: 18666 RVA: 0x000F3EE7 File Offset: 0x000F20E7
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public new Size AutoScrollMinSize
		{
			get
			{
				return base.AutoScrollMinSize;
			}
			set
			{
				base.AutoScrollMinSize = value;
			}
		}

		// Token: 0x170011E9 RID: 4585
		// (get) Token: 0x060048EB RID: 18667 RVA: 0x0001BAF3 File Offset: 0x00019CF3
		// (set) Token: 0x060048EC RID: 18668 RVA: 0x000B0E1E File Offset: 0x000AF01E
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
			}
		}

		// Token: 0x140003AC RID: 940
		// (add) Token: 0x060048ED RID: 18669 RVA: 0x0001BB0E File Offset: 0x00019D0E
		// (remove) Token: 0x060048EE RID: 18670 RVA: 0x0001BB17 File Offset: 0x00019D17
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

		// Token: 0x170011EA RID: 4586
		// (get) Token: 0x060048EF RID: 18671 RVA: 0x001319E4 File Offset: 0x0012FBE4
		// (set) Token: 0x060048F0 RID: 18672 RVA: 0x001319F1 File Offset: 0x0012FBF1
		public override Color BackColor
		{
			get
			{
				return this.upDownEdit.BackColor;
			}
			set
			{
				base.BackColor = value;
				this.upDownEdit.BackColor = value;
				base.Invalidate();
			}
		}

		// Token: 0x170011EB RID: 4587
		// (get) Token: 0x060048F1 RID: 18673 RVA: 0x000120A2 File Offset: 0x000102A2
		// (set) Token: 0x060048F2 RID: 18674 RVA: 0x000120AA File Offset: 0x000102AA
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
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

		// Token: 0x140003AD RID: 941
		// (add) Token: 0x060048F3 RID: 18675 RVA: 0x0001FE61 File Offset: 0x0001E061
		// (remove) Token: 0x060048F4 RID: 18676 RVA: 0x0001FE6A File Offset: 0x0001E06A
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

		// Token: 0x170011EC RID: 4588
		// (get) Token: 0x060048F5 RID: 18677 RVA: 0x000120B3 File Offset: 0x000102B3
		// (set) Token: 0x060048F6 RID: 18678 RVA: 0x000120BB File Offset: 0x000102BB
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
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

		// Token: 0x140003AE RID: 942
		// (add) Token: 0x060048F7 RID: 18679 RVA: 0x0001FE73 File Offset: 0x0001E073
		// (remove) Token: 0x060048F8 RID: 18680 RVA: 0x0001FE7C File Offset: 0x0001E07C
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

		// Token: 0x170011ED RID: 4589
		// (get) Token: 0x060048F9 RID: 18681 RVA: 0x00131A0C File Offset: 0x0012FC0C
		// (set) Token: 0x060048FA RID: 18682 RVA: 0x00131A14 File Offset: 0x0012FC14
		[SRCategory("CatAppearance")]
		[DefaultValue(BorderStyle.Fixed3D)]
		[DispId(-504)]
		[SRDescription("UpDownBaseBorderStyleDescr")]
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

		// Token: 0x170011EE RID: 4590
		// (get) Token: 0x060048FB RID: 18683 RVA: 0x00131A52 File Offset: 0x0012FC52
		// (set) Token: 0x060048FC RID: 18684 RVA: 0x00131A5A File Offset: 0x0012FC5A
		protected bool ChangingText
		{
			get
			{
				return this.changingText;
			}
			set
			{
				this.changingText = value;
			}
		}

		// Token: 0x170011EF RID: 4591
		// (get) Token: 0x060048FD RID: 18685 RVA: 0x00012124 File Offset: 0x00010324
		// (set) Token: 0x060048FE RID: 18686 RVA: 0x00131A63 File Offset: 0x0012FC63
		public override ContextMenu ContextMenu
		{
			get
			{
				return base.ContextMenu;
			}
			set
			{
				base.ContextMenu = value;
				this.upDownEdit.ContextMenu = value;
			}
		}

		// Token: 0x170011F0 RID: 4592
		// (get) Token: 0x060048FF RID: 18687 RVA: 0x0010C3B2 File Offset: 0x0010A5B2
		// (set) Token: 0x06004900 RID: 18688 RVA: 0x00131A78 File Offset: 0x0012FC78
		public override ContextMenuStrip ContextMenuStrip
		{
			get
			{
				return base.ContextMenuStrip;
			}
			set
			{
				base.ContextMenuStrip = value;
				this.upDownEdit.ContextMenuStrip = value;
			}
		}

		// Token: 0x170011F1 RID: 4593
		// (get) Token: 0x06004901 RID: 18689 RVA: 0x00131A90 File Offset: 0x0012FC90
		protected override CreateParams CreateParams
		{
			[SecurityPermission(SecurityAction.LinkDemand, Flags = SecurityPermissionFlag.UnmanagedCode)]
			get
			{
				CreateParams createParams = base.CreateParams;
				createParams.Style &= -8388609;
				if (!Application.RenderWithVisualStyles)
				{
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
				}
				return createParams;
			}
		}

		// Token: 0x170011F2 RID: 4594
		// (get) Token: 0x06004902 RID: 18690 RVA: 0x00131AF3 File Offset: 0x0012FCF3
		protected override Size DefaultSize
		{
			get
			{
				return new Size(120, this.PreferredHeight);
			}
		}

		// Token: 0x170011F3 RID: 4595
		// (get) Token: 0x06004903 RID: 18691 RVA: 0x000F7827 File Offset: 0x000F5A27
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public new ScrollableControl.DockPaddingEdges DockPadding
		{
			get
			{
				return base.DockPadding;
			}
		}

		// Token: 0x170011F4 RID: 4596
		// (get) Token: 0x06004904 RID: 18692 RVA: 0x00131B02 File Offset: 0x0012FD02
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[SRDescription("ControlFocusedDescr")]
		public override bool Focused
		{
			get
			{
				return this.upDownEdit.Focused;
			}
		}

		// Token: 0x170011F5 RID: 4597
		// (get) Token: 0x06004905 RID: 18693 RVA: 0x00131B0F File Offset: 0x0012FD0F
		// (set) Token: 0x06004906 RID: 18694 RVA: 0x00131B1C File Offset: 0x0012FD1C
		public override Color ForeColor
		{
			get
			{
				return this.upDownEdit.ForeColor;
			}
			set
			{
				base.ForeColor = value;
				this.upDownEdit.ForeColor = value;
			}
		}

		// Token: 0x170011F6 RID: 4598
		// (get) Token: 0x06004907 RID: 18695 RVA: 0x00131B31 File Offset: 0x0012FD31
		// (set) Token: 0x06004908 RID: 18696 RVA: 0x00131B39 File Offset: 0x0012FD39
		[SRCategory("CatBehavior")]
		[DefaultValue(true)]
		[SRDescription("UpDownBaseInterceptArrowKeysDescr")]
		public bool InterceptArrowKeys
		{
			get
			{
				return this.interceptArrowKeys;
			}
			set
			{
				this.interceptArrowKeys = value;
			}
		}

		// Token: 0x170011F7 RID: 4599
		// (get) Token: 0x06004909 RID: 18697 RVA: 0x000204B7 File Offset: 0x0001E6B7
		// (set) Token: 0x0600490A RID: 18698 RVA: 0x000204BF File Offset: 0x0001E6BF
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

		// Token: 0x170011F8 RID: 4600
		// (get) Token: 0x0600490B RID: 18699 RVA: 0x000204D4 File Offset: 0x0001E6D4
		// (set) Token: 0x0600490C RID: 18700 RVA: 0x000204DC File Offset: 0x0001E6DC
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

		// Token: 0x140003AF RID: 943
		// (add) Token: 0x0600490D RID: 18701 RVA: 0x000B1148 File Offset: 0x000AF348
		// (remove) Token: 0x0600490E RID: 18702 RVA: 0x000B1151 File Offset: 0x000AF351
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		public new event EventHandler MouseEnter
		{
			add
			{
				base.MouseEnter += value;
			}
			remove
			{
				base.MouseEnter -= value;
			}
		}

		// Token: 0x140003B0 RID: 944
		// (add) Token: 0x0600490F RID: 18703 RVA: 0x000B115A File Offset: 0x000AF35A
		// (remove) Token: 0x06004910 RID: 18704 RVA: 0x000B1163 File Offset: 0x000AF363
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		public new event EventHandler MouseLeave
		{
			add
			{
				base.MouseLeave += value;
			}
			remove
			{
				base.MouseLeave -= value;
			}
		}

		// Token: 0x140003B1 RID: 945
		// (add) Token: 0x06004911 RID: 18705 RVA: 0x00131B42 File Offset: 0x0012FD42
		// (remove) Token: 0x06004912 RID: 18706 RVA: 0x00131B4B File Offset: 0x0012FD4B
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		public new event EventHandler MouseHover
		{
			add
			{
				base.MouseHover += value;
			}
			remove
			{
				base.MouseHover -= value;
			}
		}

		// Token: 0x140003B2 RID: 946
		// (add) Token: 0x06004913 RID: 18707 RVA: 0x000B1136 File Offset: 0x000AF336
		// (remove) Token: 0x06004914 RID: 18708 RVA: 0x000B113F File Offset: 0x000AF33F
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		public new event MouseEventHandler MouseMove
		{
			add
			{
				base.MouseMove += value;
			}
			remove
			{
				base.MouseMove -= value;
			}
		}

		// Token: 0x170011F9 RID: 4601
		// (get) Token: 0x06004915 RID: 18709 RVA: 0x00131B54 File Offset: 0x0012FD54
		[SRCategory("CatLayout")]
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Advanced)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[SRDescription("UpDownBasePreferredHeightDescr")]
		public int PreferredHeight
		{
			get
			{
				int num = base.FontHeight;
				if (this.borderStyle != BorderStyle.None)
				{
					num += SystemInformation.BorderSize.Height * 4 + 3;
				}
				else
				{
					num += 3;
				}
				return num;
			}
		}

		// Token: 0x170011FA RID: 4602
		// (get) Token: 0x06004916 RID: 18710 RVA: 0x00131B8B File Offset: 0x0012FD8B
		// (set) Token: 0x06004917 RID: 18711 RVA: 0x00131B98 File Offset: 0x0012FD98
		[SRCategory("CatBehavior")]
		[DefaultValue(false)]
		[SRDescription("UpDownBaseReadOnlyDescr")]
		public bool ReadOnly
		{
			get
			{
				return this.upDownEdit.ReadOnly;
			}
			set
			{
				this.upDownEdit.ReadOnly = value;
			}
		}

		// Token: 0x170011FB RID: 4603
		// (get) Token: 0x06004918 RID: 18712 RVA: 0x00131BA6 File Offset: 0x0012FDA6
		// (set) Token: 0x06004919 RID: 18713 RVA: 0x00131BB3 File Offset: 0x0012FDB3
		[Localizable(true)]
		public override string Text
		{
			get
			{
				return this.upDownEdit.Text;
			}
			set
			{
				this.upDownEdit.Text = value;
				this.ChangingText = false;
				if (this.UserEdit)
				{
					this.ValidateEditText();
				}
			}
		}

		// Token: 0x170011FC RID: 4604
		// (get) Token: 0x0600491A RID: 18714 RVA: 0x00131BD6 File Offset: 0x0012FDD6
		// (set) Token: 0x0600491B RID: 18715 RVA: 0x00131BE3 File Offset: 0x0012FDE3
		[Localizable(true)]
		[SRCategory("CatAppearance")]
		[DefaultValue(HorizontalAlignment.Left)]
		[SRDescription("UpDownBaseTextAlignDescr")]
		public HorizontalAlignment TextAlign
		{
			get
			{
				return this.upDownEdit.TextAlign;
			}
			set
			{
				if (!ClientUtils.IsEnumValid(value, (int)value, 0, 2))
				{
					throw new InvalidEnumArgumentException("value", (int)value, typeof(HorizontalAlignment));
				}
				this.upDownEdit.TextAlign = value;
			}
		}

		// Token: 0x170011FD RID: 4605
		// (get) Token: 0x0600491C RID: 18716 RVA: 0x00131C17 File Offset: 0x0012FE17
		internal TextBox TextBox
		{
			get
			{
				return this.upDownEdit;
			}
		}

		// Token: 0x170011FE RID: 4606
		// (get) Token: 0x0600491D RID: 18717 RVA: 0x00131C1F File Offset: 0x0012FE1F
		// (set) Token: 0x0600491E RID: 18718 RVA: 0x00131C28 File Offset: 0x0012FE28
		[Localizable(true)]
		[SRCategory("CatAppearance")]
		[DefaultValue(LeftRightAlignment.Right)]
		[SRDescription("UpDownBaseAlignmentDescr")]
		public LeftRightAlignment UpDownAlign
		{
			get
			{
				return this.upDownAlign;
			}
			set
			{
				if (!ClientUtils.IsEnumValid(value, (int)value, 0, 1))
				{
					throw new InvalidEnumArgumentException("value", (int)value, typeof(LeftRightAlignment));
				}
				if (this.upDownAlign != value)
				{
					this.upDownAlign = value;
					this.PositionControls();
					base.Invalidate();
				}
			}
		}

		// Token: 0x170011FF RID: 4607
		// (get) Token: 0x0600491F RID: 18719 RVA: 0x00131C77 File Offset: 0x0012FE77
		internal UpDownBase.UpDownButtons UpDownButtonsInternal
		{
			get
			{
				return this.upDownButtons;
			}
		}

		// Token: 0x17001200 RID: 4608
		// (get) Token: 0x06004920 RID: 18720 RVA: 0x00131C7F File Offset: 0x0012FE7F
		// (set) Token: 0x06004921 RID: 18721 RVA: 0x00131C87 File Offset: 0x0012FE87
		protected bool UserEdit
		{
			get
			{
				return this.userEdit;
			}
			set
			{
				this.userEdit = value;
			}
		}

		// Token: 0x06004922 RID: 18722
		public abstract void DownButton();

		// Token: 0x06004923 RID: 18723 RVA: 0x00131C90 File Offset: 0x0012FE90
		internal override Rectangle ApplyBoundsConstraints(int suggestedX, int suggestedY, int proposedWidth, int proposedHeight)
		{
			return base.ApplyBoundsConstraints(suggestedX, suggestedY, proposedWidth, this.PreferredHeight);
		}

		// Token: 0x06004924 RID: 18724 RVA: 0x00131CA1 File Offset: 0x0012FEA1
		internal string GetAccessibleName(string baseName)
		{
			if (baseName == null)
			{
				if (AccessibilityImprovements.Level3)
				{
					return SR.GetString("SpinnerAccessibleName");
				}
				if (AccessibilityImprovements.Level1)
				{
					return base.GetType().Name;
				}
			}
			return baseName;
		}

		// Token: 0x06004925 RID: 18725 RVA: 0x00131CCC File Offset: 0x0012FECC
		protected override void RescaleConstantsForDpi(int deviceDpiOld, int deviceDpiNew)
		{
			base.RescaleConstantsForDpi(deviceDpiOld, deviceDpiNew);
			this.defaultButtonsWidth = base.LogicalToDeviceUnits(16);
			this.upDownButtons.Width = this.defaultButtonsWidth;
		}

		// Token: 0x06004926 RID: 18726 RVA: 0x0000704A File Offset: 0x0000524A
		protected virtual void OnChanged(object source, EventArgs e)
		{
		}

		// Token: 0x06004927 RID: 18727 RVA: 0x00131CF5 File Offset: 0x0012FEF5
		protected override void OnHandleCreated(EventArgs e)
		{
			base.OnHandleCreated(e);
			this.PositionControls();
			SystemEvents.UserPreferenceChanged += this.UserPreferenceChanged;
		}

		// Token: 0x06004928 RID: 18728 RVA: 0x00131D15 File Offset: 0x0012FF15
		protected override void OnHandleDestroyed(EventArgs e)
		{
			SystemEvents.UserPreferenceChanged -= this.UserPreferenceChanged;
			base.OnHandleDestroyed(e);
		}

		// Token: 0x06004929 RID: 18729 RVA: 0x00131D30 File Offset: 0x0012FF30
		protected override void OnPaint(PaintEventArgs e)
		{
			base.OnPaint(e);
			Rectangle bounds = this.upDownEdit.Bounds;
			if (Application.RenderWithVisualStyles)
			{
				if (this.borderStyle == BorderStyle.None)
				{
					goto IL_249;
				}
				Rectangle clientRectangle = base.ClientRectangle;
				Rectangle clipRectangle = e.ClipRectangle;
				VisualStyleRenderer visualStyleRenderer = new VisualStyleRenderer(VisualStyleElement.TextBox.TextEdit.Normal);
				int num = 1;
				Rectangle clipRectangle2 = new Rectangle(clientRectangle.Left, clientRectangle.Top, num, clientRectangle.Height);
				Rectangle clipRectangle3 = new Rectangle(clientRectangle.Left, clientRectangle.Top, clientRectangle.Width, num);
				Rectangle clipRectangle4 = new Rectangle(clientRectangle.Right - num, clientRectangle.Top, num, clientRectangle.Height);
				Rectangle clipRectangle5 = new Rectangle(clientRectangle.Left, clientRectangle.Bottom - num, clientRectangle.Width, num);
				clipRectangle2.Intersect(clipRectangle);
				clipRectangle3.Intersect(clipRectangle);
				clipRectangle4.Intersect(clipRectangle);
				clipRectangle5.Intersect(clipRectangle);
				visualStyleRenderer.DrawBackground(e.Graphics, clientRectangle, clipRectangle2, base.HandleInternal);
				visualStyleRenderer.DrawBackground(e.Graphics, clientRectangle, clipRectangle3, base.HandleInternal);
				visualStyleRenderer.DrawBackground(e.Graphics, clientRectangle, clipRectangle4, base.HandleInternal);
				visualStyleRenderer.DrawBackground(e.Graphics, clientRectangle, clipRectangle5, base.HandleInternal);
				using (Pen pen = new Pen(this.BackColor))
				{
					Rectangle rect = bounds;
					int num2 = rect.X;
					rect.X = num2 - 1;
					num2 = rect.Y;
					rect.Y = num2 - 1;
					num2 = rect.Width;
					rect.Width = num2 + 1;
					num2 = rect.Height;
					rect.Height = num2 + 1;
					e.Graphics.DrawRectangle(pen, rect);
					goto IL_249;
				}
			}
			using (Pen pen2 = new Pen(this.BackColor, (float)(base.Enabled ? 2 : 1)))
			{
				Rectangle rect2 = bounds;
				rect2.Inflate(1, 1);
				if (!base.Enabled)
				{
					int num2 = rect2.X;
					rect2.X = num2 - 1;
					num2 = rect2.Y;
					rect2.Y = num2 - 1;
					num2 = rect2.Width;
					rect2.Width = num2 + 1;
					num2 = rect2.Height;
					rect2.Height = num2 + 1;
				}
				e.Graphics.DrawRectangle(pen2, rect2);
			}
			IL_249:
			if (!base.Enabled && this.BorderStyle != BorderStyle.None && !this.upDownEdit.ShouldSerializeBackColor())
			{
				bounds.Inflate(1, 1);
				ControlPaint.DrawBorder(e.Graphics, bounds, SystemColors.Control, ButtonBorderStyle.Solid);
			}
		}

		// Token: 0x0600492A RID: 18730 RVA: 0x00131FDC File Offset: 0x001301DC
		protected virtual void OnTextBoxKeyDown(object source, KeyEventArgs e)
		{
			this.OnKeyDown(e);
			if (this.interceptArrowKeys)
			{
				if (e.KeyData == Keys.Up)
				{
					this.UpButton();
					e.Handled = true;
				}
				else if (e.KeyData == Keys.Down)
				{
					this.DownButton();
					e.Handled = true;
				}
			}
			if (e.KeyCode == Keys.Return && this.UserEdit)
			{
				this.ValidateEditText();
			}
		}

		// Token: 0x0600492B RID: 18731 RVA: 0x00132040 File Offset: 0x00130240
		protected virtual void OnTextBoxKeyPress(object source, KeyPressEventArgs e)
		{
			this.OnKeyPress(e);
		}

		// Token: 0x0600492C RID: 18732 RVA: 0x00132049 File Offset: 0x00130249
		protected virtual void OnTextBoxLostFocus(object source, EventArgs e)
		{
			if (this.UserEdit)
			{
				this.ValidateEditText();
			}
		}

		// Token: 0x0600492D RID: 18733 RVA: 0x00132059 File Offset: 0x00130259
		protected virtual void OnTextBoxResize(object source, EventArgs e)
		{
			base.Height = this.PreferredHeight;
			this.PositionControls();
		}

		// Token: 0x0600492E RID: 18734 RVA: 0x0013206D File Offset: 0x0013026D
		protected virtual void OnTextBoxTextChanged(object source, EventArgs e)
		{
			if (this.changingText)
			{
				this.ChangingText = false;
			}
			else
			{
				this.UserEdit = true;
			}
			this.OnTextChanged(e);
			this.OnChanged(source, new EventArgs());
		}

		// Token: 0x0600492F RID: 18735 RVA: 0x0000704A File Offset: 0x0000524A
		internal virtual void OnStartTimer()
		{
		}

		// Token: 0x06004930 RID: 18736 RVA: 0x0000704A File Offset: 0x0000524A
		internal virtual void OnStopTimer()
		{
		}

		// Token: 0x06004931 RID: 18737 RVA: 0x0013209A File Offset: 0x0013029A
		protected override void OnMouseDown(MouseEventArgs e)
		{
			if (e.Clicks == 2 && e.Button == MouseButtons.Left)
			{
				this.doubleClickFired = true;
			}
			base.OnMouseDown(e);
		}

		// Token: 0x06004932 RID: 18738 RVA: 0x001320C0 File Offset: 0x001302C0
		protected override void OnMouseUp(MouseEventArgs mevent)
		{
			if (mevent.Button == MouseButtons.Left)
			{
				Point point = base.PointToScreen(new Point(mevent.X, mevent.Y));
				if (UnsafeNativeMethods.WindowFromPoint(point.X, point.Y) == base.Handle && !base.ValidationCancelled)
				{
					if (!this.doubleClickFired)
					{
						this.OnClick(mevent);
						this.OnMouseClick(mevent);
					}
					else
					{
						this.doubleClickFired = false;
						this.OnDoubleClick(mevent);
						this.OnMouseDoubleClick(mevent);
					}
				}
				this.doubleClickFired = false;
			}
			base.OnMouseUp(mevent);
		}

		// Token: 0x06004933 RID: 18739 RVA: 0x00132158 File Offset: 0x00130358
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
			int num = SystemInformation.MouseWheelScrollLines;
			if (num == 0)
			{
				return;
			}
			this.wheelDelta += e.Delta;
			float num2 = (float)this.wheelDelta / 120f;
			if (num == -1)
			{
				num = 1;
			}
			int num3 = (int)((float)num * num2);
			if (num3 != 0)
			{
				if (num3 > 0)
				{
					for (int i = num3; i > 0; i--)
					{
						this.UpButton();
					}
					this.wheelDelta -= (int)((float)num3 * (120f / (float)num));
					return;
				}
				for (int i = -num3; i > 0; i--)
				{
					this.DownButton();
				}
				this.wheelDelta -= (int)((float)num3 * (120f / (float)num));
			}
		}

		// Token: 0x06004934 RID: 18740 RVA: 0x00132239 File Offset: 0x00130439
		protected override void OnLayout(LayoutEventArgs e)
		{
			this.PositionControls();
			base.OnLayout(e);
		}

		// Token: 0x06004935 RID: 18741 RVA: 0x00132248 File Offset: 0x00130448
		protected override void OnFontChanged(EventArgs e)
		{
			base.FontHeight = -1;
			base.Height = this.PreferredHeight;
			this.PositionControls();
			base.OnFontChanged(e);
		}

		// Token: 0x06004936 RID: 18742 RVA: 0x0013226A File Offset: 0x0013046A
		private void OnUpDown(object source, UpDownEventArgs e)
		{
			if (e.ButtonID == 1)
			{
				this.UpButton();
				return;
			}
			if (e.ButtonID == 2)
			{
				this.DownButton();
			}
		}

		// Token: 0x06004937 RID: 18743 RVA: 0x0013228C File Offset: 0x0013048C
		private void PositionControls()
		{
			Rectangle bounds = Rectangle.Empty;
			Rectangle empty = Rectangle.Empty;
			Rectangle rectangle = new Rectangle(Point.Empty, base.ClientSize);
			int width = rectangle.Width;
			bool renderWithVisualStyles = Application.RenderWithVisualStyles;
			BorderStyle borderStyle = this.BorderStyle;
			int num = (borderStyle == BorderStyle.None) ? 0 : 2;
			rectangle.Inflate(-num, -num);
			if (this.upDownEdit != null)
			{
				bounds = rectangle;
				bounds.Size = new Size(rectangle.Width - this.defaultButtonsWidth, rectangle.Height);
			}
			if (this.upDownButtons != null)
			{
				int num2 = renderWithVisualStyles ? 1 : 2;
				if (borderStyle == BorderStyle.None)
				{
					num2 = 0;
				}
				empty = new Rectangle(rectangle.Right - this.defaultButtonsWidth + num2, rectangle.Top - num2, this.defaultButtonsWidth, rectangle.Height + num2 * 2);
			}
			LeftRightAlignment align = this.UpDownAlign;
			if (base.RtlTranslateLeftRight(align) == LeftRightAlignment.Left)
			{
				empty.X = width - empty.Right;
				bounds.X = width - bounds.Right;
			}
			if (this.upDownEdit != null)
			{
				this.upDownEdit.Bounds = bounds;
			}
			if (this.upDownButtons != null)
			{
				this.upDownButtons.Bounds = empty;
				this.upDownButtons.Invalidate();
			}
		}

		// Token: 0x06004938 RID: 18744 RVA: 0x001323C6 File Offset: 0x001305C6
		public void Select(int start, int length)
		{
			this.upDownEdit.Select(start, length);
		}

		// Token: 0x06004939 RID: 18745 RVA: 0x001323D8 File Offset: 0x001305D8
		private MouseEventArgs TranslateMouseEvent(Control child, MouseEventArgs e)
		{
			if (child != null && base.IsHandleCreated)
			{
				NativeMethods.POINT point = new NativeMethods.POINT(e.X, e.Y);
				UnsafeNativeMethods.MapWindowPoints(new HandleRef(child, child.Handle), new HandleRef(this, base.Handle), point, 1);
				return new MouseEventArgs(e.Button, e.Clicks, point.x, point.y, e.Delta);
			}
			return e;
		}

		// Token: 0x0600493A RID: 18746
		public abstract void UpButton();

		// Token: 0x0600493B RID: 18747
		protected abstract void UpdateEditText();

		// Token: 0x0600493C RID: 18748 RVA: 0x00132447 File Offset: 0x00130647
		private void UserPreferenceChanged(object sender, UserPreferenceChangedEventArgs pref)
		{
			if (pref.Category == UserPreferenceCategory.Locale)
			{
				this.UpdateEditText();
			}
		}

		// Token: 0x0600493D RID: 18749 RVA: 0x0000704A File Offset: 0x0000524A
		protected virtual void ValidateEditText()
		{
		}

		// Token: 0x0600493E RID: 18750 RVA: 0x0013245C File Offset: 0x0013065C
		[EditorBrowsable(EditorBrowsableState.Advanced)]
		[SecurityPermission(SecurityAction.LinkDemand, Flags = SecurityPermissionFlag.UnmanagedCode)]
		protected override void WndProc(ref Message m)
		{
			int msg = m.Msg;
			if (msg != 7)
			{
				if (msg != 8)
				{
					base.WndProc(ref m);
					return;
				}
				this.DefWndProc(ref m);
				return;
			}
			else
			{
				if (base.HostedInWin32DialogManager)
				{
					if (this.TextBox.CanFocus)
					{
						UnsafeNativeMethods.SetFocus(new HandleRef(this.TextBox, this.TextBox.Handle));
					}
					base.WndProc(ref m);
					return;
				}
				if (base.ActiveControl == null)
				{
					base.SetActiveControlInternal(this.TextBox);
					return;
				}
				base.FocusActiveControlInternal();
				return;
			}
		}

		// Token: 0x0600493F RID: 18751 RVA: 0x001324DE File Offset: 0x001306DE
		internal void SetToolTip(ToolTip toolTip, string caption)
		{
			toolTip.SetToolTip(this.upDownEdit, caption);
			toolTip.SetToolTip(this.upDownButtons, caption);
		}

		// Token: 0x040026CE RID: 9934
		private const int DefaultWheelScrollLinesPerPage = 1;

		// Token: 0x040026CF RID: 9935
		private const int DefaultButtonsWidth = 16;

		// Token: 0x040026D0 RID: 9936
		private const int DefaultControlWidth = 120;

		// Token: 0x040026D1 RID: 9937
		private const int ThemedBorderWidth = 1;

		// Token: 0x040026D2 RID: 9938
		private const BorderStyle DefaultBorderStyle = BorderStyle.Fixed3D;

		// Token: 0x040026D3 RID: 9939
		private static readonly bool DefaultInterceptArrowKeys = true;

		// Token: 0x040026D4 RID: 9940
		private const LeftRightAlignment DefaultUpDownAlign = LeftRightAlignment.Right;

		// Token: 0x040026D5 RID: 9941
		private const int DefaultTimerInterval = 500;

		// Token: 0x040026D6 RID: 9942
		internal UpDownBase.UpDownEdit upDownEdit;

		// Token: 0x040026D7 RID: 9943
		internal UpDownBase.UpDownButtons upDownButtons;

		// Token: 0x040026D8 RID: 9944
		private bool interceptArrowKeys = UpDownBase.DefaultInterceptArrowKeys;

		// Token: 0x040026D9 RID: 9945
		private LeftRightAlignment upDownAlign = LeftRightAlignment.Right;

		// Token: 0x040026DA RID: 9946
		private bool userEdit;

		// Token: 0x040026DB RID: 9947
		private BorderStyle borderStyle = BorderStyle.Fixed3D;

		// Token: 0x040026DC RID: 9948
		private int wheelDelta;

		// Token: 0x040026DD RID: 9949
		private bool changingText;

		// Token: 0x040026DE RID: 9950
		private bool doubleClickFired;

		// Token: 0x040026DF RID: 9951
		internal int defaultButtonsWidth = 16;

		// Token: 0x020007F9 RID: 2041
		internal class UpDownEdit : TextBox
		{
			// Token: 0x06006DFB RID: 28155 RVA: 0x00193300 File Offset: 0x00191500
			internal UpDownEdit(UpDownBase parent)
			{
				base.SetStyle(ControlStyles.FixedWidth | ControlStyles.FixedHeight, true);
				base.SetStyle(ControlStyles.Selectable, false);
				this.parent = parent;
			}

			// Token: 0x170017D5 RID: 6101
			// (get) Token: 0x06006DFC RID: 28156 RVA: 0x00193324 File Offset: 0x00191524
			// (set) Token: 0x06006DFD RID: 28157 RVA: 0x0019332C File Offset: 0x0019152C
			public override string Text
			{
				get
				{
					return base.Text;
				}
				set
				{
					bool flag = value != base.Text;
					base.Text = value;
					if (flag && AccessibilityImprovements.Level1)
					{
						base.AccessibilityNotifyClients(AccessibleEvents.NameChange, -1);
					}
				}
			}

			// Token: 0x06006DFE RID: 28158 RVA: 0x00193363 File Offset: 0x00191563
			protected override AccessibleObject CreateAccessibilityInstance()
			{
				return new UpDownBase.UpDownEdit.UpDownEditAccessibleObject(this, this.parent);
			}

			// Token: 0x06006DFF RID: 28159 RVA: 0x00193371 File Offset: 0x00191571
			protected override void OnMouseDown(MouseEventArgs e)
			{
				if (e.Clicks == 2 && e.Button == MouseButtons.Left)
				{
					this.doubleClickFired = true;
				}
				this.parent.OnMouseDown(this.parent.TranslateMouseEvent(this, e));
			}

			// Token: 0x06006E00 RID: 28160 RVA: 0x001933A8 File Offset: 0x001915A8
			protected override void OnMouseUp(MouseEventArgs e)
			{
				Point p = new Point(e.X, e.Y);
				p = base.PointToScreen(p);
				MouseEventArgs e2 = this.parent.TranslateMouseEvent(this, e);
				if (e.Button == MouseButtons.Left)
				{
					if (!this.parent.ValidationCancelled && UnsafeNativeMethods.WindowFromPoint(p.X, p.Y) == base.Handle)
					{
						if (!this.doubleClickFired)
						{
							this.parent.OnClick(e2);
							this.parent.OnMouseClick(e2);
						}
						else
						{
							this.doubleClickFired = false;
							this.parent.OnDoubleClick(e2);
							this.parent.OnMouseDoubleClick(e2);
						}
					}
					this.doubleClickFired = false;
				}
				this.parent.OnMouseUp(e2);
			}

			// Token: 0x06006E01 RID: 28161 RVA: 0x0019346C File Offset: 0x0019166C
			internal override void WmContextMenu(ref Message m)
			{
				if (this.ContextMenu == null && this.ContextMenuStrip != null)
				{
					base.WmContextMenu(ref m, this.parent);
					return;
				}
				base.WmContextMenu(ref m, this);
			}

			// Token: 0x06006E02 RID: 28162 RVA: 0x00193494 File Offset: 0x00191694
			protected override void OnKeyUp(KeyEventArgs e)
			{
				this.parent.OnKeyUp(e);
			}

			// Token: 0x06006E03 RID: 28163 RVA: 0x001934A2 File Offset: 0x001916A2
			protected override void OnGotFocus(EventArgs e)
			{
				this.parent.SetActiveControlInternal(this);
				this.parent.InvokeGotFocus(this.parent, e);
			}

			// Token: 0x06006E04 RID: 28164 RVA: 0x001934C2 File Offset: 0x001916C2
			protected override void OnLostFocus(EventArgs e)
			{
				this.parent.InvokeLostFocus(this.parent, e);
			}

			// Token: 0x0400421B RID: 16923
			private UpDownBase parent;

			// Token: 0x0400421C RID: 16924
			private bool doubleClickFired;

			// Token: 0x020008A7 RID: 2215
			internal class UpDownEditAccessibleObject : Control.ControlAccessibleObject
			{
				// Token: 0x0600710C RID: 28940 RVA: 0x0019D4B7 File Offset: 0x0019B6B7
				public UpDownEditAccessibleObject(UpDownBase.UpDownEdit owner, UpDownBase parent) : base(owner)
				{
					this.parent = parent;
				}

				// Token: 0x1700188C RID: 6284
				// (get) Token: 0x0600710D RID: 28941 RVA: 0x0019D4C7 File Offset: 0x0019B6C7
				// (set) Token: 0x0600710E RID: 28942 RVA: 0x0019D4D9 File Offset: 0x0019B6D9
				public override string Name
				{
					get
					{
						return this.parent.AccessibilityObject.Name;
					}
					set
					{
						this.parent.AccessibilityObject.Name = value;
					}
				}

				// Token: 0x1700188D RID: 6285
				// (get) Token: 0x0600710F RID: 28943 RVA: 0x0019D4EC File Offset: 0x0019B6EC
				public override string KeyboardShortcut
				{
					get
					{
						return this.parent.AccessibilityObject.KeyboardShortcut;
					}
				}

				// Token: 0x0400441D RID: 17437
				private UpDownBase parent;
			}
		}

		// Token: 0x020007FA RID: 2042
		internal class UpDownButtons : Control
		{
			// Token: 0x06006E05 RID: 28165 RVA: 0x001934D6 File Offset: 0x001916D6
			internal UpDownButtons(UpDownBase parent)
			{
				base.SetStyle(ControlStyles.Opaque | ControlStyles.FixedWidth | ControlStyles.FixedHeight, true);
				base.SetStyle(ControlStyles.Selectable, false);
				this.parent = parent;
			}

			// Token: 0x14000415 RID: 1045
			// (add) Token: 0x06006E06 RID: 28166 RVA: 0x001934FA File Offset: 0x001916FA
			// (remove) Token: 0x06006E07 RID: 28167 RVA: 0x00193513 File Offset: 0x00191713
			public event UpDownEventHandler UpDown
			{
				add
				{
					this.upDownEventHandler = (UpDownEventHandler)Delegate.Combine(this.upDownEventHandler, value);
				}
				remove
				{
					this.upDownEventHandler = (UpDownEventHandler)Delegate.Remove(this.upDownEventHandler, value);
				}
			}

			// Token: 0x06006E08 RID: 28168 RVA: 0x0019352C File Offset: 0x0019172C
			private void BeginButtonPress(MouseEventArgs e)
			{
				int num = base.Size.Height / 2;
				if (e.Y < num)
				{
					this.pushed = (this.captured = UpDownBase.ButtonID.Up);
					base.Invalidate();
				}
				else
				{
					this.pushed = (this.captured = UpDownBase.ButtonID.Down);
					base.Invalidate();
				}
				base.CaptureInternal = true;
				this.OnUpDown(new UpDownEventArgs((int)this.pushed));
				this.StartTimer();
			}

			// Token: 0x06006E09 RID: 28169 RVA: 0x0019359F File Offset: 0x0019179F
			protected override AccessibleObject CreateAccessibilityInstance()
			{
				return new UpDownBase.UpDownButtons.UpDownButtonsAccessibleObject(this);
			}

			// Token: 0x06006E0A RID: 28170 RVA: 0x001935A7 File Offset: 0x001917A7
			private void EndButtonPress()
			{
				this.pushed = UpDownBase.ButtonID.None;
				this.captured = UpDownBase.ButtonID.None;
				this.StopTimer();
				base.CaptureInternal = false;
				base.Invalidate();
			}

			// Token: 0x06006E0B RID: 28171 RVA: 0x001935CC File Offset: 0x001917CC
			protected override void OnMouseDown(MouseEventArgs e)
			{
				this.parent.FocusInternal();
				if (!this.parent.ValidationCancelled && e.Button == MouseButtons.Left)
				{
					this.BeginButtonPress(e);
				}
				if (e.Clicks == 2 && e.Button == MouseButtons.Left)
				{
					this.doubleClickFired = true;
				}
				this.parent.OnMouseDown(this.parent.TranslateMouseEvent(this, e));
			}

			// Token: 0x06006E0C RID: 28172 RVA: 0x0019363C File Offset: 0x0019183C
			protected override void OnMouseMove(MouseEventArgs e)
			{
				if (base.Capture)
				{
					Rectangle clientRectangle = base.ClientRectangle;
					clientRectangle.Height /= 2;
					if (this.captured == UpDownBase.ButtonID.Down)
					{
						clientRectangle.Y += clientRectangle.Height;
					}
					if (clientRectangle.Contains(e.X, e.Y))
					{
						if (this.pushed != this.captured)
						{
							this.StartTimer();
							this.pushed = this.captured;
							base.Invalidate();
						}
					}
					else if (this.pushed != UpDownBase.ButtonID.None)
					{
						this.StopTimer();
						this.pushed = UpDownBase.ButtonID.None;
						base.Invalidate();
					}
				}
				Rectangle clientRectangle2 = base.ClientRectangle;
				Rectangle clientRectangle3 = base.ClientRectangle;
				clientRectangle2.Height /= 2;
				clientRectangle3.Y += clientRectangle3.Height / 2;
				if (clientRectangle2.Contains(e.X, e.Y))
				{
					this.mouseOver = UpDownBase.ButtonID.Up;
					base.Invalidate();
				}
				else if (clientRectangle3.Contains(e.X, e.Y))
				{
					this.mouseOver = UpDownBase.ButtonID.Down;
					base.Invalidate();
				}
				this.parent.OnMouseMove(this.parent.TranslateMouseEvent(this, e));
			}

			// Token: 0x06006E0D RID: 28173 RVA: 0x00193774 File Offset: 0x00191974
			protected override void OnMouseUp(MouseEventArgs e)
			{
				if (!this.parent.ValidationCancelled && e.Button == MouseButtons.Left)
				{
					this.EndButtonPress();
				}
				Point p = new Point(e.X, e.Y);
				p = base.PointToScreen(p);
				MouseEventArgs e2 = this.parent.TranslateMouseEvent(this, e);
				if (e.Button == MouseButtons.Left)
				{
					if (!this.parent.ValidationCancelled && UnsafeNativeMethods.WindowFromPoint(p.X, p.Y) == base.Handle)
					{
						if (!this.doubleClickFired)
						{
							this.parent.OnClick(e2);
						}
						else
						{
							this.doubleClickFired = false;
							this.parent.OnDoubleClick(e2);
							this.parent.OnMouseDoubleClick(e2);
						}
					}
					this.doubleClickFired = false;
				}
				this.parent.OnMouseUp(e2);
			}

			// Token: 0x06006E0E RID: 28174 RVA: 0x0019384C File Offset: 0x00191A4C
			protected override void OnMouseLeave(EventArgs e)
			{
				this.mouseOver = UpDownBase.ButtonID.None;
				base.Invalidate();
				this.parent.OnMouseLeave(e);
			}

			// Token: 0x06006E0F RID: 28175 RVA: 0x00193868 File Offset: 0x00191A68
			protected override void OnPaint(PaintEventArgs e)
			{
				int num = base.ClientSize.Height / 2;
				if (Application.RenderWithVisualStyles)
				{
					VisualStyleRenderer visualStyleRenderer = new VisualStyleRenderer((this.mouseOver == UpDownBase.ButtonID.Up) ? VisualStyleElement.Spin.Up.Hot : VisualStyleElement.Spin.Up.Normal);
					if (!base.Enabled)
					{
						visualStyleRenderer.SetParameters(VisualStyleElement.Spin.Up.Disabled);
					}
					else if (this.pushed == UpDownBase.ButtonID.Up)
					{
						visualStyleRenderer.SetParameters(VisualStyleElement.Spin.Up.Pressed);
					}
					visualStyleRenderer.DrawBackground(e.Graphics, new Rectangle(0, 0, this.parent.defaultButtonsWidth, num), base.HandleInternal);
					if (!base.Enabled)
					{
						visualStyleRenderer.SetParameters(VisualStyleElement.Spin.Down.Disabled);
					}
					else if (this.pushed == UpDownBase.ButtonID.Down)
					{
						visualStyleRenderer.SetParameters(VisualStyleElement.Spin.Down.Pressed);
					}
					else
					{
						visualStyleRenderer.SetParameters((this.mouseOver == UpDownBase.ButtonID.Down) ? VisualStyleElement.Spin.Down.Hot : VisualStyleElement.Spin.Down.Normal);
					}
					visualStyleRenderer.DrawBackground(e.Graphics, new Rectangle(0, num, this.parent.defaultButtonsWidth, num), base.HandleInternal);
				}
				else
				{
					ControlPaint.DrawScrollButton(e.Graphics, new Rectangle(0, 0, this.parent.defaultButtonsWidth, num), ScrollButton.Up, (this.pushed == UpDownBase.ButtonID.Up) ? ButtonState.Pushed : (base.Enabled ? ButtonState.Normal : ButtonState.Inactive));
					ControlPaint.DrawScrollButton(e.Graphics, new Rectangle(0, num, this.parent.defaultButtonsWidth, num), ScrollButton.Down, (this.pushed == UpDownBase.ButtonID.Down) ? ButtonState.Pushed : (base.Enabled ? ButtonState.Normal : ButtonState.Inactive));
				}
				if (num != (base.ClientSize.Height + 1) / 2)
				{
					using (Pen pen = new Pen(this.parent.BackColor))
					{
						Rectangle clientRectangle = base.ClientRectangle;
						e.Graphics.DrawLine(pen, clientRectangle.Left, clientRectangle.Bottom - 1, clientRectangle.Right - 1, clientRectangle.Bottom - 1);
					}
				}
				base.OnPaint(e);
			}

			// Token: 0x06006E10 RID: 28176 RVA: 0x00193A64 File Offset: 0x00191C64
			protected virtual void OnUpDown(UpDownEventArgs upevent)
			{
				if (this.upDownEventHandler != null)
				{
					this.upDownEventHandler(this, upevent);
				}
			}

			// Token: 0x06006E11 RID: 28177 RVA: 0x00193A7C File Offset: 0x00191C7C
			protected void StartTimer()
			{
				this.parent.OnStartTimer();
				if (this.timer == null)
				{
					this.timer = new Timer();
					this.timer.Tick += this.TimerHandler;
				}
				this.timerInterval = 500;
				this.timer.Interval = this.timerInterval;
				this.timer.Start();
			}

			// Token: 0x06006E12 RID: 28178 RVA: 0x00193AE5 File Offset: 0x00191CE5
			protected void StopTimer()
			{
				if (this.timer != null)
				{
					this.timer.Stop();
					this.timer.Dispose();
					this.timer = null;
				}
				this.parent.OnStopTimer();
			}

			// Token: 0x06006E13 RID: 28179 RVA: 0x00193B18 File Offset: 0x00191D18
			private void TimerHandler(object source, EventArgs args)
			{
				if (!base.Capture)
				{
					this.EndButtonPress();
					return;
				}
				this.OnUpDown(new UpDownEventArgs((int)this.pushed));
				if (this.timer != null)
				{
					this.timerInterval *= 7;
					this.timerInterval /= 10;
					if (this.timerInterval < 1)
					{
						this.timerInterval = 1;
					}
					this.timer.Interval = this.timerInterval;
				}
			}

			// Token: 0x0400421D RID: 16925
			private UpDownBase parent;

			// Token: 0x0400421E RID: 16926
			private UpDownBase.ButtonID pushed;

			// Token: 0x0400421F RID: 16927
			private UpDownBase.ButtonID captured;

			// Token: 0x04004220 RID: 16928
			private UpDownBase.ButtonID mouseOver;

			// Token: 0x04004221 RID: 16929
			private UpDownEventHandler upDownEventHandler;

			// Token: 0x04004222 RID: 16930
			private Timer timer;

			// Token: 0x04004223 RID: 16931
			private int timerInterval;

			// Token: 0x04004224 RID: 16932
			private bool doubleClickFired;

			// Token: 0x020008A8 RID: 2216
			internal class UpDownButtonsAccessibleObject : Control.ControlAccessibleObject
			{
				// Token: 0x06007110 RID: 28944 RVA: 0x000937C2 File Offset: 0x000919C2
				public UpDownButtonsAccessibleObject(UpDownBase.UpDownButtons owner) : base(owner)
				{
				}

				// Token: 0x1700188E RID: 6286
				// (get) Token: 0x06007111 RID: 28945 RVA: 0x0019D500 File Offset: 0x0019B700
				// (set) Token: 0x06007112 RID: 28946 RVA: 0x000A0754 File Offset: 0x0009E954
				public override string Name
				{
					get
					{
						string name = base.Name;
						if (name != null && name.Length != 0)
						{
							return name;
						}
						if (AccessibilityImprovements.Level3)
						{
							return base.Owner.ParentInternal.GetType().Name;
						}
						return SR.GetString("SpinnerAccessibleName");
					}
					set
					{
						base.Name = value;
					}
				}

				// Token: 0x1700188F RID: 6287
				// (get) Token: 0x06007113 RID: 28947 RVA: 0x0019D548 File Offset: 0x0019B748
				public override AccessibleRole Role
				{
					get
					{
						AccessibleRole accessibleRole = base.Owner.AccessibleRole;
						if (accessibleRole != AccessibleRole.Default)
						{
							return accessibleRole;
						}
						return AccessibleRole.SpinButton;
					}
				}

				// Token: 0x17001890 RID: 6288
				// (get) Token: 0x06007114 RID: 28948 RVA: 0x0019D569 File Offset: 0x0019B769
				private UpDownBase.UpDownButtons.UpDownButtonsAccessibleObject.DirectionButtonAccessibleObject UpButton
				{
					get
					{
						if (this.upButton == null)
						{
							this.upButton = new UpDownBase.UpDownButtons.UpDownButtonsAccessibleObject.DirectionButtonAccessibleObject(this, true);
						}
						return this.upButton;
					}
				}

				// Token: 0x17001891 RID: 6289
				// (get) Token: 0x06007115 RID: 28949 RVA: 0x0019D586 File Offset: 0x0019B786
				private UpDownBase.UpDownButtons.UpDownButtonsAccessibleObject.DirectionButtonAccessibleObject DownButton
				{
					get
					{
						if (this.downButton == null)
						{
							this.downButton = new UpDownBase.UpDownButtons.UpDownButtonsAccessibleObject.DirectionButtonAccessibleObject(this, false);
						}
						return this.downButton;
					}
				}

				// Token: 0x06007116 RID: 28950 RVA: 0x0019D5A3 File Offset: 0x0019B7A3
				public override AccessibleObject GetChild(int index)
				{
					if (index == 0)
					{
						return this.UpButton;
					}
					if (index == 1)
					{
						return this.DownButton;
					}
					return null;
				}

				// Token: 0x06007117 RID: 28951 RVA: 0x0000E241 File Offset: 0x0000C441
				public override int GetChildCount()
				{
					return 2;
				}

				// Token: 0x0400441E RID: 17438
				private UpDownBase.UpDownButtons.UpDownButtonsAccessibleObject.DirectionButtonAccessibleObject upButton;

				// Token: 0x0400441F RID: 17439
				private UpDownBase.UpDownButtons.UpDownButtonsAccessibleObject.DirectionButtonAccessibleObject downButton;

				// Token: 0x0200095C RID: 2396
				internal class DirectionButtonAccessibleObject : AccessibleObject
				{
					// Token: 0x06007398 RID: 29592 RVA: 0x001A1E0C File Offset: 0x001A000C
					public DirectionButtonAccessibleObject(UpDownBase.UpDownButtons.UpDownButtonsAccessibleObject parent, bool up)
					{
						this.parent = parent;
						this.up = up;
					}

					// Token: 0x17001A50 RID: 6736
					// (get) Token: 0x06007399 RID: 29593 RVA: 0x001A1E24 File Offset: 0x001A0024
					public override Rectangle Bounds
					{
						get
						{
							Rectangle bounds = ((UpDownBase.UpDownButtons)this.parent.Owner).Bounds;
							bounds.Height /= 2;
							if (!this.up)
							{
								bounds.Y += bounds.Height;
							}
							return ((UpDownBase.UpDownButtons)this.parent.Owner).ParentInternal.RectangleToScreen(bounds);
						}
					}

					// Token: 0x17001A51 RID: 6737
					// (get) Token: 0x0600739A RID: 29594 RVA: 0x001A1E8E File Offset: 0x001A008E
					// (set) Token: 0x0600739B RID: 29595 RVA: 0x0000704A File Offset: 0x0000524A
					public override string Name
					{
						get
						{
							if (this.up)
							{
								return SR.GetString("UpDownBaseUpButtonAccName");
							}
							return SR.GetString("UpDownBaseDownButtonAccName");
						}
						set
						{
						}
					}

					// Token: 0x17001A52 RID: 6738
					// (get) Token: 0x0600739C RID: 29596 RVA: 0x001A1EAD File Offset: 0x001A00AD
					public override AccessibleObject Parent
					{
						[SecurityPermission(SecurityAction.Demand, Flags = SecurityPermissionFlag.UnmanagedCode)]
						get
						{
							return this.parent;
						}
					}

					// Token: 0x17001A53 RID: 6739
					// (get) Token: 0x0600739D RID: 29597 RVA: 0x0013D995 File Offset: 0x0013BB95
					public override AccessibleRole Role
					{
						get
						{
							return AccessibleRole.PushButton;
						}
					}

					// Token: 0x04004695 RID: 18069
					private bool up;

					// Token: 0x04004696 RID: 18070
					private UpDownBase.UpDownButtons.UpDownButtonsAccessibleObject parent;
				}
			}
		}

		// Token: 0x020007FB RID: 2043
		internal enum ButtonID
		{
			// Token: 0x04004226 RID: 16934
			None,
			// Token: 0x04004227 RID: 16935
			Up,
			// Token: 0x04004228 RID: 16936
			Down
		}
	}
}
