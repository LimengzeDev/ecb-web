using System;
using System.Collections;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Design;
using System.Globalization;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using System.Text;
using System.Windows.Forms.Layout;

namespace System.Windows.Forms
{
	// Token: 0x02000391 RID: 913
	[ComVisible(true)]
	[ClassInterface(ClassInterfaceType.AutoDispatch)]
	[DefaultEvent("TextChanged")]
	[DefaultBindingProperty("Text")]
	[Designer("System.Windows.Forms.Design.TextBoxBaseDesigner, System.Design, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a")]
	public abstract class TextBoxBase : Control
	{
		// Token: 0x06003980 RID: 14720 RVA: 0x000FFE08 File Offset: 0x000FE008
		internal TextBoxBase()
		{
			base.SetState2(2048, true);
			this.textBoxFlags[TextBoxBase.autoSize | TextBoxBase.hideSelection | TextBoxBase.wordWrap | TextBoxBase.shortcutsEnabled] = true;
			base.SetStyle(ControlStyles.FixedHeight, this.textBoxFlags[TextBoxBase.autoSize]);
			base.SetStyle(ControlStyles.UserPaint | ControlStyles.StandardClick | ControlStyles.StandardDoubleClick | ControlStyles.UseTextForAccessibility, false);
			this.requestedHeight = base.Height;
		}

		// Token: 0x17000E5F RID: 3679
		// (get) Token: 0x06003981 RID: 14721 RVA: 0x000FFE8C File Offset: 0x000FE08C
		// (set) Token: 0x06003982 RID: 14722 RVA: 0x000FFE9E File Offset: 0x000FE09E
		[SRCategory("CatBehavior")]
		[DefaultValue(false)]
		[SRDescription("TextBoxAcceptsTabDescr")]
		public bool AcceptsTab
		{
			get
			{
				return this.textBoxFlags[TextBoxBase.acceptsTab];
			}
			set
			{
				if (this.textBoxFlags[TextBoxBase.acceptsTab] != value)
				{
					this.textBoxFlags[TextBoxBase.acceptsTab] = value;
					this.OnAcceptsTabChanged(EventArgs.Empty);
				}
			}
		}

		// Token: 0x140002CB RID: 715
		// (add) Token: 0x06003983 RID: 14723 RVA: 0x000FFECF File Offset: 0x000FE0CF
		// (remove) Token: 0x06003984 RID: 14724 RVA: 0x000FFEE2 File Offset: 0x000FE0E2
		[SRCategory("CatPropertyChanged")]
		[SRDescription("TextBoxBaseOnAcceptsTabChangedDescr")]
		public event EventHandler AcceptsTabChanged
		{
			add
			{
				base.Events.AddHandler(TextBoxBase.EVENT_ACCEPTSTABCHANGED, value);
			}
			remove
			{
				base.Events.RemoveHandler(TextBoxBase.EVENT_ACCEPTSTABCHANGED, value);
			}
		}

		// Token: 0x17000E60 RID: 3680
		// (get) Token: 0x06003985 RID: 14725 RVA: 0x000FFEF5 File Offset: 0x000FE0F5
		// (set) Token: 0x06003986 RID: 14726 RVA: 0x000FFF07 File Offset: 0x000FE107
		[SRCategory("CatBehavior")]
		[DefaultValue(true)]
		[SRDescription("TextBoxShortcutsEnabledDescr")]
		public virtual bool ShortcutsEnabled
		{
			get
			{
				return this.textBoxFlags[TextBoxBase.shortcutsEnabled];
			}
			set
			{
				if (TextBoxBase.shortcutsToDisable == null)
				{
					TextBoxBase.shortcutsToDisable = new int[]
					{
						131162,
						131139,
						131160,
						131158,
						131137,
						131148,
						131154,
						131141,
						131161,
						131080,
						131118,
						65582,
						65581,
						131146
					};
				}
				this.textBoxFlags[TextBoxBase.shortcutsEnabled] = value;
			}
		}

		// Token: 0x06003987 RID: 14727 RVA: 0x000FFF38 File Offset: 0x000FE138
		[SecurityPermission(SecurityAction.LinkDemand, Flags = SecurityPermissionFlag.UnmanagedCode)]
		protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
		{
			bool flag = base.ProcessCmdKey(ref msg, keyData);
			if (!this.ShortcutsEnabled)
			{
				foreach (int num in TextBoxBase.shortcutsToDisable)
				{
					if (keyData == (Keys)num || keyData == (Keys)(num | 65536))
					{
						return true;
					}
				}
			}
			return (this.textBoxFlags[TextBoxBase.readOnly] && (keyData == (Keys)131148 || keyData == (Keys)131154 || keyData == (Keys)131141 || keyData == (Keys)131146)) || flag;
		}

		// Token: 0x17000E61 RID: 3681
		// (get) Token: 0x06003988 RID: 14728 RVA: 0x000FFFBA File Offset: 0x000FE1BA
		// (set) Token: 0x06003989 RID: 14729 RVA: 0x000FFFCC File Offset: 0x000FE1CC
		[SRCategory("CatBehavior")]
		[DefaultValue(true)]
		[Localizable(true)]
		[SRDescription("TextBoxAutoSizeDescr")]
		[RefreshProperties(RefreshProperties.Repaint)]
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		public override bool AutoSize
		{
			get
			{
				return this.textBoxFlags[TextBoxBase.autoSize];
			}
			set
			{
				if (this.textBoxFlags[TextBoxBase.autoSize] != value)
				{
					this.textBoxFlags[TextBoxBase.autoSize] = value;
					if (!this.Multiline)
					{
						base.SetStyle(ControlStyles.FixedHeight, value);
						this.AdjustHeight(false);
					}
					this.OnAutoSizeChanged(EventArgs.Empty);
				}
			}
		}

		// Token: 0x17000E62 RID: 3682
		// (get) Token: 0x0600398A RID: 14730 RVA: 0x00100020 File Offset: 0x000FE220
		// (set) Token: 0x0600398B RID: 14731 RVA: 0x00012099 File Offset: 0x00010299
		[SRCategory("CatAppearance")]
		[DispId(-501)]
		[SRDescription("ControlBackColorDescr")]
		public override Color BackColor
		{
			get
			{
				if (this.ShouldSerializeBackColor())
				{
					return base.BackColor;
				}
				if (this.ReadOnly)
				{
					return SystemColors.Control;
				}
				return SystemColors.Window;
			}
			set
			{
				base.BackColor = value;
			}
		}

		// Token: 0x17000E63 RID: 3683
		// (get) Token: 0x0600398C RID: 14732 RVA: 0x000120A2 File Offset: 0x000102A2
		// (set) Token: 0x0600398D RID: 14733 RVA: 0x000120AA File Offset: 0x000102AA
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

		// Token: 0x140002CC RID: 716
		// (add) Token: 0x0600398E RID: 14734 RVA: 0x0001BB0E File Offset: 0x00019D0E
		// (remove) Token: 0x0600398F RID: 14735 RVA: 0x0001BB17 File Offset: 0x00019D17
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

		// Token: 0x140002CD RID: 717
		// (add) Token: 0x06003990 RID: 14736 RVA: 0x0001FE61 File Offset: 0x0001E061
		// (remove) Token: 0x06003991 RID: 14737 RVA: 0x0001FE6A File Offset: 0x0001E06A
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

		// Token: 0x17000E64 RID: 3684
		// (get) Token: 0x06003992 RID: 14738 RVA: 0x000120B3 File Offset: 0x000102B3
		// (set) Token: 0x06003993 RID: 14739 RVA: 0x000120BB File Offset: 0x000102BB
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

		// Token: 0x140002CE RID: 718
		// (add) Token: 0x06003994 RID: 14740 RVA: 0x0001FE73 File Offset: 0x0001E073
		// (remove) Token: 0x06003995 RID: 14741 RVA: 0x0001FE7C File Offset: 0x0001E07C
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

		// Token: 0x17000E65 RID: 3685
		// (get) Token: 0x06003996 RID: 14742 RVA: 0x00100044 File Offset: 0x000FE244
		// (set) Token: 0x06003997 RID: 14743 RVA: 0x0010004C File Offset: 0x000FE24C
		[SRCategory("CatAppearance")]
		[DefaultValue(BorderStyle.Fixed3D)]
		[DispId(-504)]
		[SRDescription("TextBoxBorderDescr")]
		public BorderStyle BorderStyle
		{
			get
			{
				return this.borderStyle;
			}
			set
			{
				if (this.borderStyle != value)
				{
					if (!ClientUtils.IsEnumValid(value, (int)value, 0, 2))
					{
						throw new InvalidEnumArgumentException("value", (int)value, typeof(BorderStyle));
					}
					this.borderStyle = value;
					base.UpdateStyles();
					base.RecreateHandle();
					using (LayoutTransaction.CreateTransactionIf(this.AutoSize, this.ParentInternal, this, PropertyNames.BorderStyle))
					{
						this.OnBorderStyleChanged(EventArgs.Empty);
					}
				}
			}
		}

		// Token: 0x140002CF RID: 719
		// (add) Token: 0x06003998 RID: 14744 RVA: 0x001000DC File Offset: 0x000FE2DC
		// (remove) Token: 0x06003999 RID: 14745 RVA: 0x001000EF File Offset: 0x000FE2EF
		[SRCategory("CatPropertyChanged")]
		[SRDescription("TextBoxBaseOnBorderStyleChangedDescr")]
		public event EventHandler BorderStyleChanged
		{
			add
			{
				base.Events.AddHandler(TextBoxBase.EVENT_BORDERSTYLECHANGED, value);
			}
			remove
			{
				base.Events.RemoveHandler(TextBoxBase.EVENT_BORDERSTYLECHANGED, value);
			}
		}

		// Token: 0x17000E66 RID: 3686
		// (get) Token: 0x0600399A RID: 14746 RVA: 0x0000E244 File Offset: 0x0000C444
		internal virtual bool CanRaiseTextChangedEvent
		{
			get
			{
				return true;
			}
		}

		// Token: 0x17000E67 RID: 3687
		// (get) Token: 0x0600399B RID: 14747 RVA: 0x00100104 File Offset: 0x000FE304
		protected override bool CanEnableIme
		{
			get
			{
				return !this.ReadOnly && !this.PasswordProtect && base.CanEnableIme;
			}
		}

		// Token: 0x17000E68 RID: 3688
		// (get) Token: 0x0600399C RID: 14748 RVA: 0x0010012C File Offset: 0x000FE32C
		[SRCategory("CatBehavior")]
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[SRDescription("TextBoxCanUndoDescr")]
		public bool CanUndo
		{
			get
			{
				return base.IsHandleCreated && (int)((long)base.SendMessage(198, 0, 0)) != 0;
			}
		}

		// Token: 0x17000E69 RID: 3689
		// (get) Token: 0x0600399D RID: 14749 RVA: 0x0010015C File Offset: 0x000FE35C
		protected override CreateParams CreateParams
		{
			[SecurityPermission(SecurityAction.LinkDemand, Flags = SecurityPermissionFlag.UnmanagedCode)]
			get
			{
				CreateParams createParams = base.CreateParams;
				createParams.ClassName = "EDIT";
				createParams.Style |= 192;
				if (!this.textBoxFlags[TextBoxBase.hideSelection])
				{
					createParams.Style |= 256;
				}
				if (this.textBoxFlags[TextBoxBase.readOnly])
				{
					createParams.Style |= 2048;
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
				if (this.textBoxFlags[TextBoxBase.multiline])
				{
					createParams.Style |= 4;
					if (this.textBoxFlags[TextBoxBase.wordWrap])
					{
						createParams.Style &= -129;
					}
				}
				return createParams;
			}
		}

		// Token: 0x17000E6A RID: 3690
		// (get) Token: 0x0600399E RID: 14750 RVA: 0x000A2F02 File Offset: 0x000A1102
		// (set) Token: 0x0600399F RID: 14751 RVA: 0x000A2F0A File Offset: 0x000A110A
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

		// Token: 0x140002D0 RID: 720
		// (add) Token: 0x060039A0 RID: 14752 RVA: 0x000A2DC2 File Offset: 0x000A0FC2
		// (remove) Token: 0x060039A1 RID: 14753 RVA: 0x000A2DCB File Offset: 0x000A0FCB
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

		// Token: 0x140002D1 RID: 721
		// (add) Token: 0x060039A2 RID: 14754 RVA: 0x000A3239 File Offset: 0x000A1439
		// (remove) Token: 0x060039A3 RID: 14755 RVA: 0x000A3242 File Offset: 0x000A1442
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

		// Token: 0x17000E6B RID: 3691
		// (get) Token: 0x060039A4 RID: 14756 RVA: 0x00100273 File Offset: 0x000FE473
		protected override Cursor DefaultCursor
		{
			get
			{
				return Cursors.IBeam;
			}
		}

		// Token: 0x17000E6C RID: 3692
		// (get) Token: 0x060039A5 RID: 14757 RVA: 0x0010027A File Offset: 0x000FE47A
		protected override Size DefaultSize
		{
			get
			{
				return new Size(100, this.PreferredHeight);
			}
		}

		// Token: 0x17000E6D RID: 3693
		// (get) Token: 0x060039A6 RID: 14758 RVA: 0x000202B0 File Offset: 0x0001E4B0
		// (set) Token: 0x060039A7 RID: 14759 RVA: 0x0001216A File Offset: 0x0001036A
		[SRCategory("CatAppearance")]
		[DispId(-513)]
		[SRDescription("ControlForeColorDescr")]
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

		// Token: 0x17000E6E RID: 3694
		// (get) Token: 0x060039A8 RID: 14760 RVA: 0x00100289 File Offset: 0x000FE489
		// (set) Token: 0x060039A9 RID: 14761 RVA: 0x0010029B File Offset: 0x000FE49B
		[SRCategory("CatBehavior")]
		[DefaultValue(true)]
		[SRDescription("TextBoxHideSelectionDescr")]
		public bool HideSelection
		{
			get
			{
				return this.textBoxFlags[TextBoxBase.hideSelection];
			}
			set
			{
				if (this.textBoxFlags[TextBoxBase.hideSelection] != value)
				{
					this.textBoxFlags[TextBoxBase.hideSelection] = value;
					base.RecreateHandle();
					this.OnHideSelectionChanged(EventArgs.Empty);
				}
			}
		}

		// Token: 0x140002D2 RID: 722
		// (add) Token: 0x060039AA RID: 14762 RVA: 0x001002D2 File Offset: 0x000FE4D2
		// (remove) Token: 0x060039AB RID: 14763 RVA: 0x001002E5 File Offset: 0x000FE4E5
		[SRCategory("CatPropertyChanged")]
		[SRDescription("TextBoxBaseOnHideSelectionChangedDescr")]
		public event EventHandler HideSelectionChanged
		{
			add
			{
				base.Events.AddHandler(TextBoxBase.EVENT_HIDESELECTIONCHANGED, value);
			}
			remove
			{
				base.Events.RemoveHandler(TextBoxBase.EVENT_HIDESELECTIONCHANGED, value);
			}
		}

		// Token: 0x17000E6F RID: 3695
		// (get) Token: 0x060039AC RID: 14764 RVA: 0x001002F8 File Offset: 0x000FE4F8
		// (set) Token: 0x060039AD RID: 14765 RVA: 0x00100327 File Offset: 0x000FE527
		protected override ImeMode ImeModeBase
		{
			get
			{
				if (base.DesignMode)
				{
					return base.ImeModeBase;
				}
				return this.CanEnableIme ? base.ImeModeBase : ImeMode.Disable;
			}
			set
			{
				base.ImeModeBase = value;
			}
		}

		// Token: 0x17000E70 RID: 3696
		// (get) Token: 0x060039AE RID: 14766 RVA: 0x00100330 File Offset: 0x000FE530
		// (set) Token: 0x060039AF RID: 14767 RVA: 0x00100414 File Offset: 0x000FE614
		[SRCategory("CatAppearance")]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[MergableProperty(false)]
		[Localizable(true)]
		[SRDescription("TextBoxLinesDescr")]
		[Editor("System.Windows.Forms.Design.StringArrayEditor, System.Design, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a", typeof(UITypeEditor))]
		public string[] Lines
		{
			get
			{
				string text = this.Text;
				ArrayList arrayList = new ArrayList();
				int j;
				for (int i = 0; i < text.Length; i = j)
				{
					for (j = i; j < text.Length; j++)
					{
						char c = text[j];
						if (c == '\r' || c == '\n')
						{
							break;
						}
					}
					string value = text.Substring(i, j - i);
					arrayList.Add(value);
					if (j < text.Length && text[j] == '\r')
					{
						j++;
					}
					if (j < text.Length && text[j] == '\n')
					{
						j++;
					}
				}
				if (text.Length > 0 && (text[text.Length - 1] == '\r' || text[text.Length - 1] == '\n'))
				{
					arrayList.Add("");
				}
				return (string[])arrayList.ToArray(typeof(string));
			}
			set
			{
				if (value != null && value.Length != 0)
				{
					StringBuilder stringBuilder = new StringBuilder(value[0]);
					for (int i = 1; i < value.Length; i++)
					{
						stringBuilder.Append("\r\n");
						stringBuilder.Append(value[i]);
					}
					this.Text = stringBuilder.ToString();
					return;
				}
				this.Text = "";
			}
		}

		// Token: 0x17000E71 RID: 3697
		// (get) Token: 0x060039B0 RID: 14768 RVA: 0x0010046D File Offset: 0x000FE66D
		// (set) Token: 0x060039B1 RID: 14769 RVA: 0x00100478 File Offset: 0x000FE678
		[SRCategory("CatBehavior")]
		[DefaultValue(32767)]
		[Localizable(true)]
		[SRDescription("TextBoxMaxLengthDescr")]
		public virtual int MaxLength
		{
			get
			{
				return this.maxLength;
			}
			set
			{
				if (value < 0)
				{
					throw new ArgumentOutOfRangeException("MaxLength", SR.GetString("InvalidLowBoundArgumentEx", new object[]
					{
						"MaxLength",
						value.ToString(CultureInfo.CurrentCulture),
						0.ToString(CultureInfo.CurrentCulture)
					}));
				}
				if (this.maxLength != value)
				{
					this.maxLength = value;
					this.UpdateMaxLength();
				}
			}
		}

		// Token: 0x17000E72 RID: 3698
		// (get) Token: 0x060039B2 RID: 14770 RVA: 0x001004E4 File Offset: 0x000FE6E4
		// (set) Token: 0x060039B3 RID: 14771 RVA: 0x00100554 File Offset: 0x000FE754
		[SRCategory("CatBehavior")]
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[SRDescription("TextBoxModifiedDescr")]
		public bool Modified
		{
			get
			{
				if (base.IsHandleCreated)
				{
					bool flag = (int)((long)base.SendMessage(184, 0, 0)) != 0;
					if (this.textBoxFlags[TextBoxBase.modified] != flag)
					{
						this.textBoxFlags[TextBoxBase.modified] = flag;
						this.OnModifiedChanged(EventArgs.Empty);
					}
					return flag;
				}
				return this.textBoxFlags[TextBoxBase.modified];
			}
			set
			{
				if (this.Modified != value)
				{
					if (base.IsHandleCreated)
					{
						base.SendMessage(185, value ? 1 : 0, 0);
					}
					this.textBoxFlags[TextBoxBase.modified] = value;
					this.OnModifiedChanged(EventArgs.Empty);
				}
			}
		}

		// Token: 0x140002D3 RID: 723
		// (add) Token: 0x060039B4 RID: 14772 RVA: 0x001005A2 File Offset: 0x000FE7A2
		// (remove) Token: 0x060039B5 RID: 14773 RVA: 0x001005B5 File Offset: 0x000FE7B5
		[SRCategory("CatPropertyChanged")]
		[SRDescription("TextBoxBaseOnModifiedChangedDescr")]
		public event EventHandler ModifiedChanged
		{
			add
			{
				base.Events.AddHandler(TextBoxBase.EVENT_MODIFIEDCHANGED, value);
			}
			remove
			{
				base.Events.RemoveHandler(TextBoxBase.EVENT_MODIFIEDCHANGED, value);
			}
		}

		// Token: 0x17000E73 RID: 3699
		// (get) Token: 0x060039B6 RID: 14774 RVA: 0x001005C8 File Offset: 0x000FE7C8
		// (set) Token: 0x060039B7 RID: 14775 RVA: 0x001005DC File Offset: 0x000FE7DC
		[SRCategory("CatBehavior")]
		[DefaultValue(false)]
		[Localizable(true)]
		[SRDescription("TextBoxMultilineDescr")]
		[RefreshProperties(RefreshProperties.All)]
		public virtual bool Multiline
		{
			get
			{
				return this.textBoxFlags[TextBoxBase.multiline];
			}
			set
			{
				if (this.textBoxFlags[TextBoxBase.multiline] != value)
				{
					using (LayoutTransaction.CreateTransactionIf(this.AutoSize, this.ParentInternal, this, PropertyNames.Multiline))
					{
						this.textBoxFlags[TextBoxBase.multiline] = value;
						if (value)
						{
							base.SetStyle(ControlStyles.FixedHeight, false);
						}
						else
						{
							base.SetStyle(ControlStyles.FixedHeight, this.AutoSize);
						}
						base.RecreateHandle();
						this.AdjustHeight(false);
						this.OnMultilineChanged(EventArgs.Empty);
					}
				}
			}
		}

		// Token: 0x140002D4 RID: 724
		// (add) Token: 0x060039B8 RID: 14776 RVA: 0x00100678 File Offset: 0x000FE878
		// (remove) Token: 0x060039B9 RID: 14777 RVA: 0x0010068B File Offset: 0x000FE88B
		[SRCategory("CatPropertyChanged")]
		[SRDescription("TextBoxBaseOnMultilineChangedDescr")]
		public event EventHandler MultilineChanged
		{
			add
			{
				base.Events.AddHandler(TextBoxBase.EVENT_MULTILINECHANGED, value);
			}
			remove
			{
				base.Events.RemoveHandler(TextBoxBase.EVENT_MULTILINECHANGED, value);
			}
		}

		// Token: 0x17000E74 RID: 3700
		// (get) Token: 0x060039BA RID: 14778 RVA: 0x0002057A File Offset: 0x0001E77A
		// (set) Token: 0x060039BB RID: 14779 RVA: 0x00020582 File Offset: 0x0001E782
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

		// Token: 0x140002D5 RID: 725
		// (add) Token: 0x060039BC RID: 14780 RVA: 0x0002058B File Offset: 0x0001E78B
		// (remove) Token: 0x060039BD RID: 14781 RVA: 0x00020594 File Offset: 0x0001E794
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[SRCategory("CatLayout")]
		[SRDescription("ControlOnPaddingChangedDescr")]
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

		// Token: 0x17000E75 RID: 3701
		// (get) Token: 0x060039BE RID: 14782 RVA: 0x0000E0D4 File Offset: 0x0000C2D4
		internal virtual bool PasswordProtect
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17000E76 RID: 3702
		// (get) Token: 0x060039BF RID: 14783 RVA: 0x001006A0 File Offset: 0x000FE8A0
		[SRCategory("CatLayout")]
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Advanced)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[SRDescription("TextBoxPreferredHeightDescr")]
		public int PreferredHeight
		{
			get
			{
				int num = base.FontHeight;
				if (this.borderStyle != BorderStyle.None)
				{
					num += SystemInformation.GetBorderSizeForDpi(this.deviceDpi).Height * 4 + 3;
				}
				return num;
			}
		}

		// Token: 0x060039C0 RID: 14784 RVA: 0x001006D8 File Offset: 0x000FE8D8
		internal override Size GetPreferredSizeCore(Size proposedConstraints)
		{
			Size size = this.SizeFromClientSize(Size.Empty) + this.Padding.Size;
			if (this.BorderStyle != BorderStyle.None)
			{
				size += new Size(0, 3);
			}
			if (this.BorderStyle == BorderStyle.FixedSingle)
			{
				size.Width += 2;
				size.Height += 2;
			}
			proposedConstraints -= size;
			TextFormatFlags textFormatFlags = TextFormatFlags.NoPrefix;
			if (!this.Multiline)
			{
				textFormatFlags |= TextFormatFlags.SingleLine;
			}
			else if (this.WordWrap)
			{
				textFormatFlags |= TextFormatFlags.WordBreak;
			}
			Size sz = TextRenderer.MeasureText(this.Text, this.Font, proposedConstraints, textFormatFlags);
			sz.Height = Math.Max(sz.Height, base.FontHeight);
			return sz + size;
		}

		// Token: 0x060039C1 RID: 14785 RVA: 0x001007A4 File Offset: 0x000FE9A4
		internal void GetSelectionStartAndLength(out int start, out int length)
		{
			int num = 0;
			if (!base.IsHandleCreated)
			{
				this.AdjustSelectionStartAndEnd(this.selectionStart, this.selectionLength, out start, out num, -1);
				length = num - start;
				return;
			}
			start = 0;
			UnsafeNativeMethods.SendMessage(new HandleRef(this, base.Handle), 176, ref start, ref num);
			start = Math.Max(0, start);
			num = Math.Max(0, num);
			if (this.SelectionUsesDbcsOffsetsInWin9x && Marshal.SystemDefaultCharSize == 1)
			{
				TextBoxBase.ToUnicodeOffsets(this.WindowText, ref start, ref num);
			}
			length = num - start;
		}

		// Token: 0x17000E77 RID: 3703
		// (get) Token: 0x060039C2 RID: 14786 RVA: 0x0010082B File Offset: 0x000FEA2B
		// (set) Token: 0x060039C3 RID: 14787 RVA: 0x00100840 File Offset: 0x000FEA40
		[SRCategory("CatBehavior")]
		[DefaultValue(false)]
		[RefreshProperties(RefreshProperties.Repaint)]
		[SRDescription("TextBoxReadOnlyDescr")]
		public bool ReadOnly
		{
			get
			{
				return this.textBoxFlags[TextBoxBase.readOnly];
			}
			set
			{
				if (this.textBoxFlags[TextBoxBase.readOnly] != value)
				{
					this.textBoxFlags[TextBoxBase.readOnly] = value;
					if (base.IsHandleCreated)
					{
						base.SendMessage(207, value ? -1 : 0, 0);
					}
					this.OnReadOnlyChanged(EventArgs.Empty);
					base.VerifyImeRestrictedModeChanged();
				}
			}
		}

		// Token: 0x140002D6 RID: 726
		// (add) Token: 0x060039C4 RID: 14788 RVA: 0x0010089E File Offset: 0x000FEA9E
		// (remove) Token: 0x060039C5 RID: 14789 RVA: 0x001008B1 File Offset: 0x000FEAB1
		[SRCategory("CatPropertyChanged")]
		[SRDescription("TextBoxBaseOnReadOnlyChangedDescr")]
		public event EventHandler ReadOnlyChanged
		{
			add
			{
				base.Events.AddHandler(TextBoxBase.EVENT_READONLYCHANGED, value);
			}
			remove
			{
				base.Events.RemoveHandler(TextBoxBase.EVENT_READONLYCHANGED, value);
			}
		}

		// Token: 0x17000E78 RID: 3704
		// (get) Token: 0x060039C6 RID: 14790 RVA: 0x001008C4 File Offset: 0x000FEAC4
		// (set) Token: 0x060039C7 RID: 14791 RVA: 0x000CBE80 File Offset: 0x000CA080
		[SRCategory("CatAppearance")]
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[SRDescription("TextBoxSelectedTextDescr")]
		public virtual string SelectedText
		{
			get
			{
				int startIndex;
				int length;
				this.GetSelectionStartAndLength(out startIndex, out length);
				return this.Text.Substring(startIndex, length);
			}
			set
			{
				this.SetSelectedTextInternal(value, true);
			}
		}

		// Token: 0x060039C8 RID: 14792 RVA: 0x001008E8 File Offset: 0x000FEAE8
		internal virtual void SetSelectedTextInternal(string text, bool clearUndo)
		{
			if (!base.IsHandleCreated)
			{
				this.CreateHandle();
			}
			if (text == null)
			{
				text = "";
			}
			base.SendMessage(197, 0, 0);
			if (clearUndo)
			{
				base.SendMessage(194, 0, text);
				base.SendMessage(185, 0, 0);
				this.ClearUndo();
			}
			else
			{
				base.SendMessage(194, -1, text);
			}
			base.SendMessage(197, this.maxLength, 0);
		}

		// Token: 0x17000E79 RID: 3705
		// (get) Token: 0x060039C9 RID: 14793 RVA: 0x00100964 File Offset: 0x000FEB64
		// (set) Token: 0x060039CA RID: 14794 RVA: 0x0010097C File Offset: 0x000FEB7C
		[SRCategory("CatAppearance")]
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[SRDescription("TextBoxSelectionLengthDescr")]
		public virtual int SelectionLength
		{
			get
			{
				int num;
				int result;
				this.GetSelectionStartAndLength(out num, out result);
				return result;
			}
			set
			{
				if (value < 0)
				{
					throw new ArgumentOutOfRangeException("SelectionLength", SR.GetString("InvalidArgument", new object[]
					{
						"SelectionLength",
						value.ToString(CultureInfo.CurrentCulture)
					}));
				}
				int start;
				int num;
				this.GetSelectionStartAndLength(out start, out num);
				if (value != num)
				{
					this.Select(start, value);
				}
			}
		}

		// Token: 0x17000E7A RID: 3706
		// (get) Token: 0x060039CB RID: 14795 RVA: 0x001009D8 File Offset: 0x000FEBD8
		// (set) Token: 0x060039CC RID: 14796 RVA: 0x001009F0 File Offset: 0x000FEBF0
		[SRCategory("CatAppearance")]
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[SRDescription("TextBoxSelectionStartDescr")]
		public int SelectionStart
		{
			get
			{
				int result;
				int num;
				this.GetSelectionStartAndLength(out result, out num);
				return result;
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

		// Token: 0x17000E7B RID: 3707
		// (get) Token: 0x060039CD RID: 14797 RVA: 0x0000E244 File Offset: 0x0000C444
		internal virtual bool SetSelectionInCreateHandle
		{
			get
			{
				return true;
			}
		}

		// Token: 0x17000E7C RID: 3708
		// (get) Token: 0x060039CE RID: 14798 RVA: 0x0001C085 File Offset: 0x0001A285
		// (set) Token: 0x060039CF RID: 14799 RVA: 0x00100A40 File Offset: 0x000FEC40
		[Localizable(true)]
		[Editor("System.ComponentModel.Design.MultilineStringEditor, System.Design, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a", typeof(UITypeEditor))]
		public override string Text
		{
			get
			{
				return base.Text;
			}
			set
			{
				if (value != base.Text)
				{
					base.Text = value;
					if (base.IsHandleCreated)
					{
						base.SendMessage(185, 0, 0);
					}
				}
			}
		}

		// Token: 0x17000E7D RID: 3709
		// (get) Token: 0x060039D0 RID: 14800 RVA: 0x00100A6D File Offset: 0x000FEC6D
		[Browsable(false)]
		public virtual int TextLength
		{
			get
			{
				if (base.IsHandleCreated && Marshal.SystemDefaultCharSize == 2)
				{
					return SafeNativeMethods.GetWindowTextLength(new HandleRef(this, base.Handle));
				}
				return this.Text.Length;
			}
		}

		// Token: 0x17000E7E RID: 3710
		// (get) Token: 0x060039D1 RID: 14801 RVA: 0x0000E244 File Offset: 0x0000C444
		internal virtual bool SelectionUsesDbcsOffsetsInWin9x
		{
			get
			{
				return true;
			}
		}

		// Token: 0x17000E7F RID: 3711
		// (get) Token: 0x060039D2 RID: 14802 RVA: 0x00100A9C File Offset: 0x000FEC9C
		// (set) Token: 0x060039D3 RID: 14803 RVA: 0x00100AA4 File Offset: 0x000FECA4
		internal override string WindowText
		{
			get
			{
				return base.WindowText;
			}
			set
			{
				if (value == null)
				{
					value = "";
				}
				if (!this.WindowText.Equals(value))
				{
					this.textBoxFlags[TextBoxBase.codeUpdateText] = true;
					try
					{
						base.WindowText = value;
					}
					finally
					{
						this.textBoxFlags[TextBoxBase.codeUpdateText] = false;
					}
				}
			}
		}

		// Token: 0x060039D4 RID: 14804 RVA: 0x00100B08 File Offset: 0x000FED08
		internal void ForceWindowText(string value)
		{
			if (value == null)
			{
				value = "";
			}
			this.textBoxFlags[TextBoxBase.codeUpdateText] = true;
			try
			{
				if (base.IsHandleCreated)
				{
					UnsafeNativeMethods.SetWindowText(new HandleRef(this, base.Handle), value);
				}
				else if (value.Length == 0)
				{
					this.Text = null;
				}
				else
				{
					this.Text = value;
				}
			}
			finally
			{
				this.textBoxFlags[TextBoxBase.codeUpdateText] = false;
			}
		}

		// Token: 0x17000E80 RID: 3712
		// (get) Token: 0x060039D5 RID: 14805 RVA: 0x00100B8C File Offset: 0x000FED8C
		// (set) Token: 0x060039D6 RID: 14806 RVA: 0x00100BA0 File Offset: 0x000FEDA0
		[SRCategory("CatBehavior")]
		[Localizable(true)]
		[DefaultValue(true)]
		[SRDescription("TextBoxWordWrapDescr")]
		public bool WordWrap
		{
			get
			{
				return this.textBoxFlags[TextBoxBase.wordWrap];
			}
			set
			{
				using (LayoutTransaction.CreateTransactionIf(this.AutoSize, this.ParentInternal, this, PropertyNames.WordWrap))
				{
					if (this.textBoxFlags[TextBoxBase.wordWrap] != value)
					{
						this.textBoxFlags[TextBoxBase.wordWrap] = value;
						base.RecreateHandle();
					}
				}
			}
		}

		// Token: 0x060039D7 RID: 14807 RVA: 0x00100C0C File Offset: 0x000FEE0C
		private void AdjustHeight(bool returnIfAnchored)
		{
			if (returnIfAnchored && (this.Anchor & (AnchorStyles.Top | AnchorStyles.Bottom)) == (AnchorStyles.Top | AnchorStyles.Bottom))
			{
				return;
			}
			int num = this.requestedHeight;
			try
			{
				if (this.textBoxFlags[TextBoxBase.autoSize] && !this.textBoxFlags[TextBoxBase.multiline])
				{
					base.Height = this.PreferredHeight;
				}
				else
				{
					int height = base.Height;
					if (this.textBoxFlags[TextBoxBase.multiline])
					{
						base.Height = Math.Max(num, this.PreferredHeight + 2);
					}
					this.integralHeightAdjust = true;
					try
					{
						base.Height = num;
					}
					finally
					{
						this.integralHeightAdjust = false;
					}
				}
			}
			finally
			{
				this.requestedHeight = num;
			}
		}

		// Token: 0x060039D8 RID: 14808 RVA: 0x00100CCC File Offset: 0x000FEECC
		public void AppendText(string text)
		{
			if (text.Length > 0)
			{
				int start;
				int length;
				this.GetSelectionStartAndLength(out start, out length);
				try
				{
					int endPosition = this.GetEndPosition();
					this.SelectInternal(endPosition, endPosition, endPosition);
					this.SelectedText = text;
				}
				finally
				{
					if (base.Width == 0 || base.Height == 0)
					{
						this.Select(start, length);
					}
				}
			}
		}

		// Token: 0x060039D9 RID: 14809 RVA: 0x00100D30 File Offset: 0x000FEF30
		public void Clear()
		{
			this.Text = null;
		}

		// Token: 0x060039DA RID: 14810 RVA: 0x00100D39 File Offset: 0x000FEF39
		public void ClearUndo()
		{
			if (base.IsHandleCreated)
			{
				base.SendMessage(205, 0, 0);
			}
		}

		// Token: 0x060039DB RID: 14811 RVA: 0x00100D51 File Offset: 0x000FEF51
		[UIPermission(SecurityAction.Demand, Clipboard = UIPermissionClipboard.OwnClipboard)]
		public void Copy()
		{
			base.SendMessage(769, 0, 0);
		}

		// Token: 0x060039DC RID: 14812 RVA: 0x00100D64 File Offset: 0x000FEF64
		protected override void CreateHandle()
		{
			this.textBoxFlags[TextBoxBase.creatingHandle] = true;
			try
			{
				base.CreateHandle();
				if (this.SetSelectionInCreateHandle)
				{
					this.SetSelectionOnHandle();
				}
			}
			finally
			{
				this.textBoxFlags[TextBoxBase.creatingHandle] = false;
			}
		}

		// Token: 0x060039DD RID: 14813 RVA: 0x00100DBC File Offset: 0x000FEFBC
		public void Cut()
		{
			base.SendMessage(768, 0, 0);
		}

		// Token: 0x060039DE RID: 14814 RVA: 0x00100DCC File Offset: 0x000FEFCC
		internal virtual int GetEndPosition()
		{
			if (!base.IsHandleCreated)
			{
				return this.TextLength;
			}
			return this.TextLength + 1;
		}

		// Token: 0x060039DF RID: 14815 RVA: 0x00100DE8 File Offset: 0x000FEFE8
		protected override bool IsInputKey(Keys keyData)
		{
			if ((keyData & Keys.Alt) != Keys.Alt)
			{
				Keys keys = keyData & Keys.KeyCode;
				if (keys <= Keys.Tab)
				{
					if (keys != Keys.Back)
					{
						if (keys == Keys.Tab)
						{
							return this.Multiline && this.textBoxFlags[TextBoxBase.acceptsTab] && (keyData & Keys.Control) == Keys.None;
						}
					}
					else if (!this.ReadOnly)
					{
						return true;
					}
				}
				else if (keys != Keys.Escape)
				{
					if (keys - Keys.Prior <= 3)
					{
						return true;
					}
				}
				else if (this.Multiline)
				{
					return false;
				}
			}
			return base.IsInputKey(keyData);
		}

		// Token: 0x060039E0 RID: 14816 RVA: 0x00100E70 File Offset: 0x000FF070
		protected override void OnHandleCreated(EventArgs e)
		{
			base.OnHandleCreated(e);
			CommonProperties.xClearPreferredSizeCache(this);
			this.AdjustHeight(true);
			this.UpdateMaxLength();
			if (this.textBoxFlags[TextBoxBase.modified])
			{
				base.SendMessage(185, 1, 0);
			}
			if (this.textBoxFlags[TextBoxBase.scrollToCaretOnHandleCreated])
			{
				this.ScrollToCaret();
				this.textBoxFlags[TextBoxBase.scrollToCaretOnHandleCreated] = false;
			}
		}

		// Token: 0x060039E1 RID: 14817 RVA: 0x00100EE0 File Offset: 0x000FF0E0
		protected override void OnHandleDestroyed(EventArgs e)
		{
			this.textBoxFlags[TextBoxBase.modified] = this.Modified;
			this.textBoxFlags[TextBoxBase.setSelectionOnHandleCreated] = true;
			this.GetSelectionStartAndLength(out this.selectionStart, out this.selectionLength);
			base.OnHandleDestroyed(e);
		}

		// Token: 0x060039E2 RID: 14818 RVA: 0x00100F2D File Offset: 0x000FF12D
		[UIPermission(SecurityAction.Demand, Clipboard = UIPermissionClipboard.OwnClipboard)]
		public void Paste()
		{
			IntSecurity.ClipboardRead.Demand();
			base.SendMessage(770, 0, 0);
		}

		// Token: 0x060039E3 RID: 14819 RVA: 0x00100F48 File Offset: 0x000FF148
		[UIPermission(SecurityAction.LinkDemand, Window = UIPermissionWindow.AllWindows)]
		protected override bool ProcessDialogKey(Keys keyData)
		{
			Keys keys = keyData & Keys.KeyCode;
			if (keys == Keys.Tab && this.AcceptsTab && (keyData & Keys.Control) != Keys.None)
			{
				keyData &= ~Keys.Control;
			}
			return base.ProcessDialogKey(keyData);
		}

		// Token: 0x140002D7 RID: 727
		// (add) Token: 0x060039E4 RID: 14820 RVA: 0x00020E17 File Offset: 0x0001F017
		// (remove) Token: 0x060039E5 RID: 14821 RVA: 0x00020E20 File Offset: 0x0001F020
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

		// Token: 0x060039E6 RID: 14822 RVA: 0x00100F84 File Offset: 0x000FF184
		protected virtual void OnAcceptsTabChanged(EventArgs e)
		{
			EventHandler eventHandler = base.Events[TextBoxBase.EVENT_ACCEPTSTABCHANGED] as EventHandler;
			if (eventHandler != null)
			{
				eventHandler(this, e);
			}
		}

		// Token: 0x060039E7 RID: 14823 RVA: 0x00100FB4 File Offset: 0x000FF1B4
		protected virtual void OnBorderStyleChanged(EventArgs e)
		{
			EventHandler eventHandler = base.Events[TextBoxBase.EVENT_BORDERSTYLECHANGED] as EventHandler;
			if (eventHandler != null)
			{
				eventHandler(this, e);
			}
		}

		// Token: 0x060039E8 RID: 14824 RVA: 0x00100FE2 File Offset: 0x000FF1E2
		protected override void OnFontChanged(EventArgs e)
		{
			base.OnFontChanged(e);
			this.AdjustHeight(false);
		}

		// Token: 0x060039E9 RID: 14825 RVA: 0x00100FF4 File Offset: 0x000FF1F4
		protected virtual void OnHideSelectionChanged(EventArgs e)
		{
			EventHandler eventHandler = base.Events[TextBoxBase.EVENT_HIDESELECTIONCHANGED] as EventHandler;
			if (eventHandler != null)
			{
				eventHandler(this, e);
			}
		}

		// Token: 0x060039EA RID: 14826 RVA: 0x00101024 File Offset: 0x000FF224
		protected virtual void OnModifiedChanged(EventArgs e)
		{
			EventHandler eventHandler = base.Events[TextBoxBase.EVENT_MODIFIEDCHANGED] as EventHandler;
			if (eventHandler != null)
			{
				eventHandler(this, e);
			}
		}

		// Token: 0x060039EB RID: 14827 RVA: 0x00101054 File Offset: 0x000FF254
		protected override void OnMouseUp(MouseEventArgs mevent)
		{
			Point point = base.PointToScreen(mevent.Location);
			if (mevent.Button == MouseButtons.Left)
			{
				if (!base.ValidationCancelled && UnsafeNativeMethods.WindowFromPoint(point.X, point.Y) == base.Handle)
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

		// Token: 0x060039EC RID: 14828 RVA: 0x001010E0 File Offset: 0x000FF2E0
		protected virtual void OnMultilineChanged(EventArgs e)
		{
			EventHandler eventHandler = base.Events[TextBoxBase.EVENT_MULTILINECHANGED] as EventHandler;
			if (eventHandler != null)
			{
				eventHandler(this, e);
			}
		}

		// Token: 0x060039ED RID: 14829 RVA: 0x0010110E File Offset: 0x000FF30E
		protected override void OnPaddingChanged(EventArgs e)
		{
			base.OnPaddingChanged(e);
			this.AdjustHeight(false);
		}

		// Token: 0x060039EE RID: 14830 RVA: 0x00101120 File Offset: 0x000FF320
		protected virtual void OnReadOnlyChanged(EventArgs e)
		{
			EventHandler eventHandler = base.Events[TextBoxBase.EVENT_READONLYCHANGED] as EventHandler;
			if (eventHandler != null)
			{
				eventHandler(this, e);
			}
		}

		// Token: 0x060039EF RID: 14831 RVA: 0x0010114E File Offset: 0x000FF34E
		protected override void OnTextChanged(EventArgs e)
		{
			CommonProperties.xClearPreferredSizeCache(this);
			base.OnTextChanged(e);
		}

		// Token: 0x060039F0 RID: 14832 RVA: 0x00101160 File Offset: 0x000FF360
		public virtual char GetCharFromPosition(Point pt)
		{
			string text = this.Text;
			int charIndexFromPosition = this.GetCharIndexFromPosition(pt);
			if (charIndexFromPosition >= 0 && charIndexFromPosition < text.Length)
			{
				return text[charIndexFromPosition];
			}
			return '\0';
		}

		// Token: 0x060039F1 RID: 14833 RVA: 0x00101194 File Offset: 0x000FF394
		public virtual int GetCharIndexFromPosition(Point pt)
		{
			int lParam = NativeMethods.Util.MAKELONG(pt.X, pt.Y);
			int num = (int)UnsafeNativeMethods.SendMessage(new HandleRef(this, base.Handle), 215, 0, lParam);
			num = NativeMethods.Util.LOWORD(num);
			if (num < 0)
			{
				num = 0;
			}
			else
			{
				string text = this.Text;
				if (num >= text.Length)
				{
					num = Math.Max(text.Length - 1, 0);
				}
			}
			return num;
		}

		// Token: 0x060039F2 RID: 14834 RVA: 0x00101202 File Offset: 0x000FF402
		public virtual int GetLineFromCharIndex(int index)
		{
			return (int)((long)base.SendMessage(201, index, 0));
		}

		// Token: 0x060039F3 RID: 14835 RVA: 0x00101218 File Offset: 0x000FF418
		public virtual Point GetPositionFromCharIndex(int index)
		{
			if (index < 0 || index >= this.Text.Length)
			{
				return Point.Empty;
			}
			int n = (int)UnsafeNativeMethods.SendMessage(new HandleRef(this, base.Handle), 214, index, 0);
			return new Point(NativeMethods.Util.SignedLOWORD(n), NativeMethods.Util.SignedHIWORD(n));
		}

		// Token: 0x060039F4 RID: 14836 RVA: 0x0010126C File Offset: 0x000FF46C
		public int GetFirstCharIndexFromLine(int lineNumber)
		{
			if (lineNumber < 0)
			{
				throw new ArgumentOutOfRangeException("lineNumber", SR.GetString("InvalidArgument", new object[]
				{
					"lineNumber",
					lineNumber.ToString(CultureInfo.CurrentCulture)
				}));
			}
			return (int)((long)base.SendMessage(187, lineNumber, 0));
		}

		// Token: 0x060039F5 RID: 14837 RVA: 0x001012C2 File Offset: 0x000FF4C2
		public int GetFirstCharIndexOfCurrentLine()
		{
			return (int)((long)base.SendMessage(187, -1, 0));
		}

		// Token: 0x060039F6 RID: 14838 RVA: 0x001012D8 File Offset: 0x000FF4D8
		public void ScrollToCaret()
		{
			if (base.IsHandleCreated)
			{
				if (string.IsNullOrEmpty(this.WindowText))
				{
					return;
				}
				bool flag = false;
				object o = null;
				IntPtr intPtr = IntPtr.Zero;
				try
				{
					if (UnsafeNativeMethods.SendMessage(new HandleRef(this, base.Handle), 1084, 0, out o) != 0)
					{
						intPtr = Marshal.GetIUnknownForObject(o);
						if (intPtr != IntPtr.Zero)
						{
							IntPtr zero = IntPtr.Zero;
							Guid guid = typeof(UnsafeNativeMethods.ITextDocument).GUID;
							try
							{
								Marshal.QueryInterface(intPtr, ref guid, out zero);
								UnsafeNativeMethods.ITextDocument textDocument = Marshal.GetObjectForIUnknown(zero) as UnsafeNativeMethods.ITextDocument;
								if (textDocument != null)
								{
									int num;
									int num2;
									this.GetSelectionStartAndLength(out num, out num2);
									int lineFromCharIndex = this.GetLineFromCharIndex(num);
									UnsafeNativeMethods.ITextRange textRange = textDocument.Range(this.WindowText.Length - 1, this.WindowText.Length - 1);
									textRange.ScrollIntoView(0);
									int num3 = (int)((long)base.SendMessage(206, 0, 0));
									if (num3 > lineFromCharIndex)
									{
										textRange = textDocument.Range(num, num + num2);
										textRange.ScrollIntoView(32);
									}
									flag = true;
								}
							}
							finally
							{
								if (zero != IntPtr.Zero)
								{
									Marshal.Release(zero);
								}
							}
						}
					}
				}
				finally
				{
					if (intPtr != IntPtr.Zero)
					{
						Marshal.Release(intPtr);
					}
				}
				if (!flag)
				{
					base.SendMessage(183, 0, 0);
					return;
				}
			}
			else
			{
				this.textBoxFlags[TextBoxBase.scrollToCaretOnHandleCreated] = true;
			}
		}

		// Token: 0x060039F7 RID: 14839 RVA: 0x00101454 File Offset: 0x000FF654
		public void DeselectAll()
		{
			this.SelectionLength = 0;
		}

		// Token: 0x060039F8 RID: 14840 RVA: 0x00101460 File Offset: 0x000FF660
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
			int textLength = this.TextLength;
			if (start > textLength)
			{
				long num = Math.Min(0L, (long)length + (long)start - (long)textLength);
				if (num < -2147483648L)
				{
					length = int.MinValue;
				}
				else
				{
					length = (int)num;
				}
				start = textLength;
			}
			this.SelectInternal(start, length, textLength);
		}

		// Token: 0x060039F9 RID: 14841 RVA: 0x001014E0 File Offset: 0x000FF6E0
		internal virtual void SelectInternal(int start, int length, int textLen)
		{
			if (base.IsHandleCreated)
			{
				int wparam;
				int lparam;
				this.AdjustSelectionStartAndEnd(start, length, out wparam, out lparam, textLen);
				base.SendMessage(177, wparam, lparam);
				return;
			}
			this.selectionStart = start;
			this.selectionLength = length;
			this.textBoxFlags[TextBoxBase.setSelectionOnHandleCreated] = true;
		}

		// Token: 0x060039FA RID: 14842 RVA: 0x00101530 File Offset: 0x000FF730
		public void SelectAll()
		{
			int textLength = this.TextLength;
			this.SelectInternal(0, textLength, textLength);
		}

		// Token: 0x060039FB RID: 14843 RVA: 0x00101550 File Offset: 0x000FF750
		protected override void SetBoundsCore(int x, int y, int width, int height, BoundsSpecified specified)
		{
			if (!this.integralHeightAdjust && height != base.Height)
			{
				this.requestedHeight = height;
			}
			if (this.textBoxFlags[TextBoxBase.autoSize] && !this.textBoxFlags[TextBoxBase.multiline])
			{
				height = this.PreferredHeight;
			}
			base.SetBoundsCore(x, y, width, height, specified);
		}

		// Token: 0x060039FC RID: 14844 RVA: 0x001015B0 File Offset: 0x000FF7B0
		private static void Swap(ref int n1, ref int n2)
		{
			int num = n2;
			n2 = n1;
			n1 = num;
		}

		// Token: 0x060039FD RID: 14845 RVA: 0x001015C8 File Offset: 0x000FF7C8
		internal void AdjustSelectionStartAndEnd(int selStart, int selLength, out int start, out int end, int textLen)
		{
			start = selStart;
			end = 0;
			if (start <= -1)
			{
				start = -1;
				return;
			}
			int num;
			if (textLen >= 0)
			{
				num = textLen;
			}
			else
			{
				num = this.TextLength;
			}
			if (start > num)
			{
				start = num;
			}
			try
			{
				end = checked(start + selLength);
			}
			catch (OverflowException)
			{
				end = ((start > 0) ? int.MaxValue : int.MinValue);
			}
			if (end < 0)
			{
				end = 0;
			}
			else if (end > num)
			{
				end = num;
			}
			if (this.SelectionUsesDbcsOffsetsInWin9x && Marshal.SystemDefaultCharSize == 1)
			{
				TextBoxBase.ToDbcsOffsets(this.WindowText, ref start, ref end);
			}
		}

		// Token: 0x060039FE RID: 14846 RVA: 0x00101664 File Offset: 0x000FF864
		internal void SetSelectionOnHandle()
		{
			if (this.textBoxFlags[TextBoxBase.setSelectionOnHandleCreated])
			{
				this.textBoxFlags[TextBoxBase.setSelectionOnHandleCreated] = false;
				int wparam;
				int lparam;
				this.AdjustSelectionStartAndEnd(this.selectionStart, this.selectionLength, out wparam, out lparam, -1);
				base.SendMessage(177, wparam, lparam);
			}
		}

		// Token: 0x060039FF RID: 14847 RVA: 0x001016BC File Offset: 0x000FF8BC
		private static void ToUnicodeOffsets(string str, ref int start, ref int end)
		{
			Encoding @default = Encoding.Default;
			byte[] bytes = @default.GetBytes(str);
			bool flag = start > end;
			if (flag)
			{
				TextBoxBase.Swap(ref start, ref end);
			}
			if (start < 0)
			{
				start = 0;
			}
			if (start > bytes.Length)
			{
				start = bytes.Length;
			}
			if (end > bytes.Length)
			{
				end = bytes.Length;
			}
			int num = (start == 0) ? 0 : @default.GetCharCount(bytes, 0, start);
			end = num + @default.GetCharCount(bytes, start, end - start);
			start = num;
			if (flag)
			{
				TextBoxBase.Swap(ref start, ref end);
			}
		}

		// Token: 0x06003A00 RID: 14848 RVA: 0x0010173C File Offset: 0x000FF93C
		internal static void ToDbcsOffsets(string str, ref int start, ref int end)
		{
			Encoding @default = Encoding.Default;
			bool flag = start > end;
			if (flag)
			{
				TextBoxBase.Swap(ref start, ref end);
			}
			if (start < 0)
			{
				start = 0;
			}
			if (start > str.Length)
			{
				start = str.Length;
			}
			if (end < start)
			{
				end = start;
			}
			if (end > str.Length)
			{
				end = str.Length;
			}
			int num = (start == 0) ? 0 : @default.GetByteCount(str.Substring(0, start));
			end = num + @default.GetByteCount(str.Substring(start, end - start));
			start = num;
			if (flag)
			{
				TextBoxBase.Swap(ref start, ref end);
			}
		}

		// Token: 0x06003A01 RID: 14849 RVA: 0x001017D4 File Offset: 0x000FF9D4
		public override string ToString()
		{
			string str = base.ToString();
			string text = this.Text;
			if (text.Length > 40)
			{
				text = text.Substring(0, 40) + "...";
			}
			return str + ", Text: " + text.ToString();
		}

		// Token: 0x06003A02 RID: 14850 RVA: 0x0010181E File Offset: 0x000FFA1E
		public void Undo()
		{
			base.SendMessage(199, 0, 0);
		}

		// Token: 0x06003A03 RID: 14851 RVA: 0x0010182E File Offset: 0x000FFA2E
		internal virtual void UpdateMaxLength()
		{
			if (base.IsHandleCreated)
			{
				base.SendMessage(197, this.maxLength, 0);
			}
		}

		// Token: 0x06003A04 RID: 14852 RVA: 0x0010184B File Offset: 0x000FFA4B
		internal override IntPtr InitializeDCForWmCtlColor(IntPtr dc, int msg)
		{
			if (msg == 312 && !this.ShouldSerializeBackColor())
			{
				return IntPtr.Zero;
			}
			return base.InitializeDCForWmCtlColor(dc, msg);
		}

		// Token: 0x06003A05 RID: 14853 RVA: 0x0010186C File Offset: 0x000FFA6C
		private void WmReflectCommand(ref Message m)
		{
			if (!this.textBoxFlags[TextBoxBase.codeUpdateText] && !this.textBoxFlags[TextBoxBase.creatingHandle])
			{
				if (NativeMethods.Util.HIWORD(m.WParam) == 768 && this.CanRaiseTextChangedEvent)
				{
					this.OnTextChanged(EventArgs.Empty);
					return;
				}
				if (NativeMethods.Util.HIWORD(m.WParam) == 1024)
				{
					bool flag = this.Modified;
				}
			}
		}

		// Token: 0x06003A06 RID: 14854 RVA: 0x001018DC File Offset: 0x000FFADC
		private void WmSetFont(ref Message m)
		{
			base.WndProc(ref m);
			if (!this.textBoxFlags[TextBoxBase.multiline])
			{
				base.SendMessage(211, 3, 0);
			}
		}

		// Token: 0x06003A07 RID: 14855 RVA: 0x00101908 File Offset: 0x000FFB08
		private void WmGetDlgCode(ref Message m)
		{
			base.WndProc(ref m);
			if (this.AcceptsTab)
			{
				m.Result = (IntPtr)((int)((long)m.Result) | 2);
				return;
			}
			m.Result = (IntPtr)((int)((long)m.Result) & -7);
		}

		// Token: 0x06003A08 RID: 14856 RVA: 0x00101958 File Offset: 0x000FFB58
		private void WmTextBoxContextMenu(ref Message m)
		{
			if (this.ContextMenu != null || this.ContextMenuStrip != null)
			{
				int x = NativeMethods.Util.SignedLOWORD(m.LParam);
				int y = NativeMethods.Util.SignedHIWORD(m.LParam);
				bool isKeyboardActivated = false;
				Point point;
				if ((int)((long)m.LParam) == -1)
				{
					isKeyboardActivated = true;
					point = new Point(base.Width / 2, base.Height / 2);
				}
				else
				{
					point = base.PointToClientInternal(new Point(x, y));
				}
				if (base.ClientRectangle.Contains(point))
				{
					if (this.ContextMenu != null)
					{
						this.ContextMenu.Show(this, point);
						return;
					}
					if (this.ContextMenuStrip != null)
					{
						this.ContextMenuStrip.ShowInternal(this, point, isKeyboardActivated);
						return;
					}
					this.DefWndProc(ref m);
				}
			}
		}

		// Token: 0x06003A09 RID: 14857 RVA: 0x00101A10 File Offset: 0x000FFC10
		[SecurityPermission(SecurityAction.LinkDemand, Flags = SecurityPermissionFlag.UnmanagedCode)]
		protected override void WndProc(ref Message m)
		{
			int msg = m.Msg;
			if (msg <= 123)
			{
				if (msg == 48)
				{
					this.WmSetFont(ref m);
					return;
				}
				if (msg == 123)
				{
					if (this.ShortcutsEnabled)
					{
						base.WndProc(ref m);
						return;
					}
					this.WmTextBoxContextMenu(ref m);
					return;
				}
			}
			else
			{
				if (msg == 135)
				{
					this.WmGetDlgCode(ref m);
					return;
				}
				if (msg == 515)
				{
					this.doubleClickFired = true;
					base.WndProc(ref m);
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

		// Token: 0x04002297 RID: 8855
		private static readonly int autoSize = BitVector32.CreateMask();

		// Token: 0x04002298 RID: 8856
		private static readonly int hideSelection = BitVector32.CreateMask(TextBoxBase.autoSize);

		// Token: 0x04002299 RID: 8857
		private static readonly int multiline = BitVector32.CreateMask(TextBoxBase.hideSelection);

		// Token: 0x0400229A RID: 8858
		private static readonly int modified = BitVector32.CreateMask(TextBoxBase.multiline);

		// Token: 0x0400229B RID: 8859
		private static readonly int readOnly = BitVector32.CreateMask(TextBoxBase.modified);

		// Token: 0x0400229C RID: 8860
		private static readonly int acceptsTab = BitVector32.CreateMask(TextBoxBase.readOnly);

		// Token: 0x0400229D RID: 8861
		private static readonly int wordWrap = BitVector32.CreateMask(TextBoxBase.acceptsTab);

		// Token: 0x0400229E RID: 8862
		private static readonly int creatingHandle = BitVector32.CreateMask(TextBoxBase.wordWrap);

		// Token: 0x0400229F RID: 8863
		private static readonly int codeUpdateText = BitVector32.CreateMask(TextBoxBase.creatingHandle);

		// Token: 0x040022A0 RID: 8864
		private static readonly int shortcutsEnabled = BitVector32.CreateMask(TextBoxBase.codeUpdateText);

		// Token: 0x040022A1 RID: 8865
		private static readonly int scrollToCaretOnHandleCreated = BitVector32.CreateMask(TextBoxBase.shortcutsEnabled);

		// Token: 0x040022A2 RID: 8866
		private static readonly int setSelectionOnHandleCreated = BitVector32.CreateMask(TextBoxBase.scrollToCaretOnHandleCreated);

		// Token: 0x040022A3 RID: 8867
		private static readonly object EVENT_ACCEPTSTABCHANGED = new object();

		// Token: 0x040022A4 RID: 8868
		private static readonly object EVENT_BORDERSTYLECHANGED = new object();

		// Token: 0x040022A5 RID: 8869
		private static readonly object EVENT_HIDESELECTIONCHANGED = new object();

		// Token: 0x040022A6 RID: 8870
		private static readonly object EVENT_MODIFIEDCHANGED = new object();

		// Token: 0x040022A7 RID: 8871
		private static readonly object EVENT_MULTILINECHANGED = new object();

		// Token: 0x040022A8 RID: 8872
		private static readonly object EVENT_READONLYCHANGED = new object();

		// Token: 0x040022A9 RID: 8873
		private BorderStyle borderStyle = BorderStyle.Fixed3D;

		// Token: 0x040022AA RID: 8874
		private int maxLength = 32767;

		// Token: 0x040022AB RID: 8875
		private int requestedHeight;

		// Token: 0x040022AC RID: 8876
		private bool integralHeightAdjust;

		// Token: 0x040022AD RID: 8877
		private int selectionStart;

		// Token: 0x040022AE RID: 8878
		private int selectionLength;

		// Token: 0x040022AF RID: 8879
		private bool doubleClickFired;

		// Token: 0x040022B0 RID: 8880
		private static int[] shortcutsToDisable;

		// Token: 0x040022B1 RID: 8881
		private BitVector32 textBoxFlags;
	}
}
