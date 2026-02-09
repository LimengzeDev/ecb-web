using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Design;
using System.Runtime.InteropServices;
using System.Windows.Forms.Design;
using System.Windows.Forms.Layout;
using Microsoft.Win32;

namespace System.Windows.Forms
{
	// Token: 0x020003F8 RID: 1016
	[ToolStripItemDesignerAvailability(ToolStripItemDesignerAvailability.ToolStrip | ToolStripItemDesignerAvailability.MenuStrip | ToolStripItemDesignerAvailability.ContextMenuStrip)]
	public class ToolStripTextBox : ToolStripControlHost
	{
		// Token: 0x06004490 RID: 17552 RVA: 0x001257B8 File Offset: 0x001239B8
		public ToolStripTextBox() : base(ToolStripTextBox.CreateControlInstance())
		{
			ToolStripTextBox.ToolStripTextBoxControl toolStripTextBoxControl = base.Control as ToolStripTextBox.ToolStripTextBoxControl;
			toolStripTextBoxControl.Owner = this;
			if (DpiHelper.EnableToolStripHighDpiImprovements)
			{
				this.scaledDefaultMargin = DpiHelper.LogicalToDeviceUnits(ToolStripTextBox.defaultMargin, 0);
				this.scaledDefaultDropDownMargin = DpiHelper.LogicalToDeviceUnits(ToolStripTextBox.defaultDropDownMargin, 0);
			}
		}

		// Token: 0x06004491 RID: 17553 RVA: 0x00125822 File Offset: 0x00123A22
		public ToolStripTextBox(string name) : this()
		{
			base.Name = name;
		}

		// Token: 0x06004492 RID: 17554 RVA: 0x00125831 File Offset: 0x00123A31
		[EditorBrowsable(EditorBrowsableState.Never)]
		public ToolStripTextBox(Control c) : base(c)
		{
			throw new NotSupportedException(SR.GetString("ToolStripMustSupplyItsOwnTextBox"));
		}

		// Token: 0x17001130 RID: 4400
		// (get) Token: 0x06004493 RID: 17555 RVA: 0x0010AB23 File Offset: 0x00108D23
		// (set) Token: 0x06004494 RID: 17556 RVA: 0x0010AB2B File Offset: 0x00108D2B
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

		// Token: 0x17001131 RID: 4401
		// (get) Token: 0x06004495 RID: 17557 RVA: 0x0010AB34 File Offset: 0x00108D34
		// (set) Token: 0x06004496 RID: 17558 RVA: 0x0010AB3C File Offset: 0x00108D3C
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

		// Token: 0x17001132 RID: 4402
		// (get) Token: 0x06004497 RID: 17559 RVA: 0x0012585F File Offset: 0x00123A5F
		protected internal override Padding DefaultMargin
		{
			get
			{
				if (base.IsOnDropDown)
				{
					return this.scaledDefaultDropDownMargin;
				}
				return this.scaledDefaultMargin;
			}
		}

		// Token: 0x17001133 RID: 4403
		// (get) Token: 0x06004498 RID: 17560 RVA: 0x000F7AD5 File Offset: 0x000F5CD5
		protected override Size DefaultSize
		{
			get
			{
				return new Size(100, 22);
			}
		}

		// Token: 0x17001134 RID: 4404
		// (get) Token: 0x06004499 RID: 17561 RVA: 0x00125876 File Offset: 0x00123A76
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public TextBox TextBox
		{
			get
			{
				return base.Control as TextBox;
			}
		}

		// Token: 0x0600449A RID: 17562 RVA: 0x00125883 File Offset: 0x00123A83
		[EditorBrowsable(EditorBrowsableState.Advanced)]
		protected override AccessibleObject CreateAccessibilityInstance()
		{
			if (AccessibilityImprovements.Level3)
			{
				return new ToolStripTextBox.ToolStripTextBoxAccessibleObject(this);
			}
			return base.CreateAccessibilityInstance();
		}

		// Token: 0x0600449B RID: 17563 RVA: 0x0012589C File Offset: 0x00123A9C
		private static Control CreateControlInstance()
		{
			return new ToolStripTextBox.ToolStripTextBoxControl
			{
				BorderStyle = BorderStyle.Fixed3D,
				AutoSize = true
			};
		}

		// Token: 0x0600449C RID: 17564 RVA: 0x001258C0 File Offset: 0x00123AC0
		public override Size GetPreferredSize(Size constrainingSize)
		{
			return new Size(CommonProperties.GetSpecifiedBounds(this.TextBox).Width, this.TextBox.PreferredHeight);
		}

		// Token: 0x0600449D RID: 17565 RVA: 0x001258F0 File Offset: 0x00123AF0
		private void HandleAcceptsTabChanged(object sender, EventArgs e)
		{
			this.OnAcceptsTabChanged(e);
		}

		// Token: 0x0600449E RID: 17566 RVA: 0x001258F9 File Offset: 0x00123AF9
		private void HandleBorderStyleChanged(object sender, EventArgs e)
		{
			this.OnBorderStyleChanged(e);
		}

		// Token: 0x0600449F RID: 17567 RVA: 0x00125902 File Offset: 0x00123B02
		private void HandleHideSelectionChanged(object sender, EventArgs e)
		{
			this.OnHideSelectionChanged(e);
		}

		// Token: 0x060044A0 RID: 17568 RVA: 0x0012590B File Offset: 0x00123B0B
		private void HandleModifiedChanged(object sender, EventArgs e)
		{
			this.OnModifiedChanged(e);
		}

		// Token: 0x060044A1 RID: 17569 RVA: 0x00125914 File Offset: 0x00123B14
		private void HandleMultilineChanged(object sender, EventArgs e)
		{
			this.OnMultilineChanged(e);
		}

		// Token: 0x060044A2 RID: 17570 RVA: 0x0012591D File Offset: 0x00123B1D
		private void HandleReadOnlyChanged(object sender, EventArgs e)
		{
			this.OnReadOnlyChanged(e);
		}

		// Token: 0x060044A3 RID: 17571 RVA: 0x00125926 File Offset: 0x00123B26
		private void HandleTextBoxTextAlignChanged(object sender, EventArgs e)
		{
			base.RaiseEvent(ToolStripTextBox.EventTextBoxTextAlignChanged, e);
		}

		// Token: 0x060044A4 RID: 17572 RVA: 0x00125934 File Offset: 0x00123B34
		protected virtual void OnAcceptsTabChanged(EventArgs e)
		{
			base.RaiseEvent(ToolStripTextBox.EventAcceptsTabChanged, e);
		}

		// Token: 0x060044A5 RID: 17573 RVA: 0x00125942 File Offset: 0x00123B42
		protected virtual void OnBorderStyleChanged(EventArgs e)
		{
			base.RaiseEvent(ToolStripTextBox.EventBorderStyleChanged, e);
		}

		// Token: 0x060044A6 RID: 17574 RVA: 0x00125950 File Offset: 0x00123B50
		protected virtual void OnHideSelectionChanged(EventArgs e)
		{
			base.RaiseEvent(ToolStripTextBox.EventHideSelectionChanged, e);
		}

		// Token: 0x060044A7 RID: 17575 RVA: 0x0012595E File Offset: 0x00123B5E
		protected virtual void OnModifiedChanged(EventArgs e)
		{
			base.RaiseEvent(ToolStripTextBox.EventModifiedChanged, e);
		}

		// Token: 0x060044A8 RID: 17576 RVA: 0x0012596C File Offset: 0x00123B6C
		protected virtual void OnMultilineChanged(EventArgs e)
		{
			base.RaiseEvent(ToolStripTextBox.EventMultilineChanged, e);
		}

		// Token: 0x060044A9 RID: 17577 RVA: 0x0012597A File Offset: 0x00123B7A
		protected virtual void OnReadOnlyChanged(EventArgs e)
		{
			base.RaiseEvent(ToolStripTextBox.EventReadOnlyChanged, e);
		}

		// Token: 0x060044AA RID: 17578 RVA: 0x00125988 File Offset: 0x00123B88
		protected override void OnSubscribeControlEvents(Control control)
		{
			TextBox textBox = control as TextBox;
			if (textBox != null)
			{
				textBox.AcceptsTabChanged += this.HandleAcceptsTabChanged;
				textBox.BorderStyleChanged += this.HandleBorderStyleChanged;
				textBox.HideSelectionChanged += this.HandleHideSelectionChanged;
				textBox.ModifiedChanged += this.HandleModifiedChanged;
				textBox.MultilineChanged += this.HandleMultilineChanged;
				textBox.ReadOnlyChanged += this.HandleReadOnlyChanged;
				textBox.TextAlignChanged += this.HandleTextBoxTextAlignChanged;
			}
			base.OnSubscribeControlEvents(control);
		}

		// Token: 0x060044AB RID: 17579 RVA: 0x00125A24 File Offset: 0x00123C24
		protected override void OnUnsubscribeControlEvents(Control control)
		{
			TextBox textBox = control as TextBox;
			if (textBox != null)
			{
				textBox.AcceptsTabChanged -= this.HandleAcceptsTabChanged;
				textBox.BorderStyleChanged -= this.HandleBorderStyleChanged;
				textBox.HideSelectionChanged -= this.HandleHideSelectionChanged;
				textBox.ModifiedChanged -= this.HandleModifiedChanged;
				textBox.MultilineChanged -= this.HandleMultilineChanged;
				textBox.ReadOnlyChanged -= this.HandleReadOnlyChanged;
				textBox.TextAlignChanged -= this.HandleTextBoxTextAlignChanged;
			}
			base.OnUnsubscribeControlEvents(control);
		}

		// Token: 0x060044AC RID: 17580 RVA: 0x00125AC0 File Offset: 0x00123CC0
		internal override bool ShouldSerializeFont()
		{
			return this.Font != ToolStripManager.DefaultFont;
		}

		// Token: 0x17001135 RID: 4405
		// (get) Token: 0x060044AD RID: 17581 RVA: 0x00125AD2 File Offset: 0x00123CD2
		// (set) Token: 0x060044AE RID: 17582 RVA: 0x00125ADF File Offset: 0x00123CDF
		[SRCategory("CatBehavior")]
		[DefaultValue(false)]
		[SRDescription("TextBoxAcceptsTabDescr")]
		public bool AcceptsTab
		{
			get
			{
				return this.TextBox.AcceptsTab;
			}
			set
			{
				this.TextBox.AcceptsTab = value;
			}
		}

		// Token: 0x17001136 RID: 4406
		// (get) Token: 0x060044AF RID: 17583 RVA: 0x00125AED File Offset: 0x00123CED
		// (set) Token: 0x060044B0 RID: 17584 RVA: 0x00125AFA File Offset: 0x00123CFA
		[SRCategory("CatBehavior")]
		[DefaultValue(false)]
		[SRDescription("TextBoxAcceptsReturnDescr")]
		public bool AcceptsReturn
		{
			get
			{
				return this.TextBox.AcceptsReturn;
			}
			set
			{
				this.TextBox.AcceptsReturn = value;
			}
		}

		// Token: 0x17001137 RID: 4407
		// (get) Token: 0x060044B1 RID: 17585 RVA: 0x00125B08 File Offset: 0x00123D08
		// (set) Token: 0x060044B2 RID: 17586 RVA: 0x00125B15 File Offset: 0x00123D15
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		[Localizable(true)]
		[SRDescription("TextBoxAutoCompleteCustomSourceDescr")]
		[Editor("System.Windows.Forms.Design.ListControlStringCollectionEditor, System.Design, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a", typeof(UITypeEditor))]
		[Browsable(true)]
		[EditorBrowsable(EditorBrowsableState.Always)]
		public AutoCompleteStringCollection AutoCompleteCustomSource
		{
			get
			{
				return this.TextBox.AutoCompleteCustomSource;
			}
			set
			{
				this.TextBox.AutoCompleteCustomSource = value;
			}
		}

		// Token: 0x17001138 RID: 4408
		// (get) Token: 0x060044B3 RID: 17587 RVA: 0x00125B23 File Offset: 0x00123D23
		// (set) Token: 0x060044B4 RID: 17588 RVA: 0x00125B30 File Offset: 0x00123D30
		[DefaultValue(AutoCompleteMode.None)]
		[SRDescription("TextBoxAutoCompleteModeDescr")]
		[Browsable(true)]
		[EditorBrowsable(EditorBrowsableState.Always)]
		public AutoCompleteMode AutoCompleteMode
		{
			get
			{
				return this.TextBox.AutoCompleteMode;
			}
			set
			{
				this.TextBox.AutoCompleteMode = value;
			}
		}

		// Token: 0x17001139 RID: 4409
		// (get) Token: 0x060044B5 RID: 17589 RVA: 0x00125B3E File Offset: 0x00123D3E
		// (set) Token: 0x060044B6 RID: 17590 RVA: 0x00125B4B File Offset: 0x00123D4B
		[DefaultValue(AutoCompleteSource.None)]
		[SRDescription("TextBoxAutoCompleteSourceDescr")]
		[Browsable(true)]
		[EditorBrowsable(EditorBrowsableState.Always)]
		public AutoCompleteSource AutoCompleteSource
		{
			get
			{
				return this.TextBox.AutoCompleteSource;
			}
			set
			{
				this.TextBox.AutoCompleteSource = value;
			}
		}

		// Token: 0x1700113A RID: 4410
		// (get) Token: 0x060044B7 RID: 17591 RVA: 0x00125B59 File Offset: 0x00123D59
		// (set) Token: 0x060044B8 RID: 17592 RVA: 0x00125B66 File Offset: 0x00123D66
		[SRCategory("CatAppearance")]
		[DefaultValue(BorderStyle.Fixed3D)]
		[DispId(-504)]
		[SRDescription("TextBoxBorderDescr")]
		public BorderStyle BorderStyle
		{
			get
			{
				return this.TextBox.BorderStyle;
			}
			set
			{
				this.TextBox.BorderStyle = value;
			}
		}

		// Token: 0x1700113B RID: 4411
		// (get) Token: 0x060044B9 RID: 17593 RVA: 0x00125B74 File Offset: 0x00123D74
		[SRCategory("CatBehavior")]
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[SRDescription("TextBoxCanUndoDescr")]
		public bool CanUndo
		{
			get
			{
				return this.TextBox.CanUndo;
			}
		}

		// Token: 0x1700113C RID: 4412
		// (get) Token: 0x060044BA RID: 17594 RVA: 0x00125B81 File Offset: 0x00123D81
		// (set) Token: 0x060044BB RID: 17595 RVA: 0x00125B8E File Offset: 0x00123D8E
		[SRCategory("CatBehavior")]
		[DefaultValue(CharacterCasing.Normal)]
		[SRDescription("TextBoxCharacterCasingDescr")]
		public CharacterCasing CharacterCasing
		{
			get
			{
				return this.TextBox.CharacterCasing;
			}
			set
			{
				this.TextBox.CharacterCasing = value;
			}
		}

		// Token: 0x1700113D RID: 4413
		// (get) Token: 0x060044BC RID: 17596 RVA: 0x00125B9C File Offset: 0x00123D9C
		// (set) Token: 0x060044BD RID: 17597 RVA: 0x00125BA9 File Offset: 0x00123DA9
		[SRCategory("CatBehavior")]
		[DefaultValue(true)]
		[SRDescription("TextBoxHideSelectionDescr")]
		public bool HideSelection
		{
			get
			{
				return this.TextBox.HideSelection;
			}
			set
			{
				this.TextBox.HideSelection = value;
			}
		}

		// Token: 0x1700113E RID: 4414
		// (get) Token: 0x060044BE RID: 17598 RVA: 0x00125BB7 File Offset: 0x00123DB7
		// (set) Token: 0x060044BF RID: 17599 RVA: 0x00125BC4 File Offset: 0x00123DC4
		[SRCategory("CatAppearance")]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Localizable(true)]
		[SRDescription("TextBoxLinesDescr")]
		[Editor("System.Windows.Forms.Design.StringArrayEditor, System.Design, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a", typeof(UITypeEditor))]
		public string[] Lines
		{
			get
			{
				return this.TextBox.Lines;
			}
			set
			{
				this.TextBox.Lines = value;
			}
		}

		// Token: 0x1700113F RID: 4415
		// (get) Token: 0x060044C0 RID: 17600 RVA: 0x00125BD2 File Offset: 0x00123DD2
		// (set) Token: 0x060044C1 RID: 17601 RVA: 0x00125BDF File Offset: 0x00123DDF
		[SRCategory("CatBehavior")]
		[DefaultValue(32767)]
		[Localizable(true)]
		[SRDescription("TextBoxMaxLengthDescr")]
		public int MaxLength
		{
			get
			{
				return this.TextBox.MaxLength;
			}
			set
			{
				this.TextBox.MaxLength = value;
			}
		}

		// Token: 0x17001140 RID: 4416
		// (get) Token: 0x060044C2 RID: 17602 RVA: 0x00125BED File Offset: 0x00123DED
		// (set) Token: 0x060044C3 RID: 17603 RVA: 0x00125BFA File Offset: 0x00123DFA
		[SRCategory("CatBehavior")]
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[SRDescription("TextBoxModifiedDescr")]
		public bool Modified
		{
			get
			{
				return this.TextBox.Modified;
			}
			set
			{
				this.TextBox.Modified = value;
			}
		}

		// Token: 0x17001141 RID: 4417
		// (get) Token: 0x060044C4 RID: 17604 RVA: 0x00125C08 File Offset: 0x00123E08
		// (set) Token: 0x060044C5 RID: 17605 RVA: 0x00125C15 File Offset: 0x00123E15
		[SRCategory("CatBehavior")]
		[DefaultValue(false)]
		[Localizable(true)]
		[SRDescription("TextBoxMultilineDescr")]
		[RefreshProperties(RefreshProperties.All)]
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool Multiline
		{
			get
			{
				return this.TextBox.Multiline;
			}
			set
			{
				this.TextBox.Multiline = value;
			}
		}

		// Token: 0x17001142 RID: 4418
		// (get) Token: 0x060044C6 RID: 17606 RVA: 0x00125C23 File Offset: 0x00123E23
		// (set) Token: 0x060044C7 RID: 17607 RVA: 0x00125C30 File Offset: 0x00123E30
		[SRCategory("CatBehavior")]
		[DefaultValue(false)]
		[SRDescription("TextBoxReadOnlyDescr")]
		public bool ReadOnly
		{
			get
			{
				return this.TextBox.ReadOnly;
			}
			set
			{
				this.TextBox.ReadOnly = value;
			}
		}

		// Token: 0x17001143 RID: 4419
		// (get) Token: 0x060044C8 RID: 17608 RVA: 0x00125C3E File Offset: 0x00123E3E
		// (set) Token: 0x060044C9 RID: 17609 RVA: 0x00125C4B File Offset: 0x00123E4B
		[SRCategory("CatAppearance")]
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[SRDescription("TextBoxSelectedTextDescr")]
		public string SelectedText
		{
			get
			{
				return this.TextBox.SelectedText;
			}
			set
			{
				this.TextBox.SelectedText = value;
			}
		}

		// Token: 0x17001144 RID: 4420
		// (get) Token: 0x060044CA RID: 17610 RVA: 0x00125C59 File Offset: 0x00123E59
		// (set) Token: 0x060044CB RID: 17611 RVA: 0x00125C66 File Offset: 0x00123E66
		[SRCategory("CatAppearance")]
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[SRDescription("TextBoxSelectionLengthDescr")]
		public int SelectionLength
		{
			get
			{
				return this.TextBox.SelectionLength;
			}
			set
			{
				this.TextBox.SelectionLength = value;
			}
		}

		// Token: 0x17001145 RID: 4421
		// (get) Token: 0x060044CC RID: 17612 RVA: 0x00125C74 File Offset: 0x00123E74
		// (set) Token: 0x060044CD RID: 17613 RVA: 0x00125C81 File Offset: 0x00123E81
		[SRCategory("CatAppearance")]
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[SRDescription("TextBoxSelectionStartDescr")]
		public int SelectionStart
		{
			get
			{
				return this.TextBox.SelectionStart;
			}
			set
			{
				this.TextBox.SelectionStart = value;
			}
		}

		// Token: 0x17001146 RID: 4422
		// (get) Token: 0x060044CE RID: 17614 RVA: 0x00125C8F File Offset: 0x00123E8F
		// (set) Token: 0x060044CF RID: 17615 RVA: 0x00125C9C File Offset: 0x00123E9C
		[SRCategory("CatBehavior")]
		[DefaultValue(true)]
		[SRDescription("TextBoxShortcutsEnabledDescr")]
		public bool ShortcutsEnabled
		{
			get
			{
				return this.TextBox.ShortcutsEnabled;
			}
			set
			{
				this.TextBox.ShortcutsEnabled = value;
			}
		}

		// Token: 0x17001147 RID: 4423
		// (get) Token: 0x060044D0 RID: 17616 RVA: 0x00125CAA File Offset: 0x00123EAA
		[Browsable(false)]
		public int TextLength
		{
			get
			{
				return this.TextBox.TextLength;
			}
		}

		// Token: 0x17001148 RID: 4424
		// (get) Token: 0x060044D1 RID: 17617 RVA: 0x00125CB7 File Offset: 0x00123EB7
		// (set) Token: 0x060044D2 RID: 17618 RVA: 0x00125CC4 File Offset: 0x00123EC4
		[Localizable(true)]
		[SRCategory("CatAppearance")]
		[DefaultValue(HorizontalAlignment.Left)]
		[SRDescription("TextBoxTextAlignDescr")]
		public HorizontalAlignment TextBoxTextAlign
		{
			get
			{
				return this.TextBox.TextAlign;
			}
			set
			{
				this.TextBox.TextAlign = value;
			}
		}

		// Token: 0x17001149 RID: 4425
		// (get) Token: 0x060044D3 RID: 17619 RVA: 0x00125CD2 File Offset: 0x00123ED2
		// (set) Token: 0x060044D4 RID: 17620 RVA: 0x00125CDF File Offset: 0x00123EDF
		[SRCategory("CatBehavior")]
		[Localizable(true)]
		[DefaultValue(true)]
		[SRDescription("TextBoxWordWrapDescr")]
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool WordWrap
		{
			get
			{
				return this.TextBox.WordWrap;
			}
			set
			{
				this.TextBox.WordWrap = value;
			}
		}

		// Token: 0x1400037E RID: 894
		// (add) Token: 0x060044D5 RID: 17621 RVA: 0x00125CED File Offset: 0x00123EED
		// (remove) Token: 0x060044D6 RID: 17622 RVA: 0x00125D00 File Offset: 0x00123F00
		[SRCategory("CatPropertyChanged")]
		[SRDescription("TextBoxBaseOnAcceptsTabChangedDescr")]
		public event EventHandler AcceptsTabChanged
		{
			add
			{
				base.Events.AddHandler(ToolStripTextBox.EventAcceptsTabChanged, value);
			}
			remove
			{
				base.Events.RemoveHandler(ToolStripTextBox.EventAcceptsTabChanged, value);
			}
		}

		// Token: 0x1400037F RID: 895
		// (add) Token: 0x060044D7 RID: 17623 RVA: 0x00125D13 File Offset: 0x00123F13
		// (remove) Token: 0x060044D8 RID: 17624 RVA: 0x00125D26 File Offset: 0x00123F26
		[SRCategory("CatPropertyChanged")]
		[SRDescription("TextBoxBaseOnBorderStyleChangedDescr")]
		public event EventHandler BorderStyleChanged
		{
			add
			{
				base.Events.AddHandler(ToolStripTextBox.EventBorderStyleChanged, value);
			}
			remove
			{
				base.Events.RemoveHandler(ToolStripTextBox.EventBorderStyleChanged, value);
			}
		}

		// Token: 0x14000380 RID: 896
		// (add) Token: 0x060044D9 RID: 17625 RVA: 0x00125D39 File Offset: 0x00123F39
		// (remove) Token: 0x060044DA RID: 17626 RVA: 0x00125D4C File Offset: 0x00123F4C
		[SRCategory("CatPropertyChanged")]
		[SRDescription("TextBoxBaseOnHideSelectionChangedDescr")]
		public event EventHandler HideSelectionChanged
		{
			add
			{
				base.Events.AddHandler(ToolStripTextBox.EventHideSelectionChanged, value);
			}
			remove
			{
				base.Events.RemoveHandler(ToolStripTextBox.EventHideSelectionChanged, value);
			}
		}

		// Token: 0x14000381 RID: 897
		// (add) Token: 0x060044DB RID: 17627 RVA: 0x00125D5F File Offset: 0x00123F5F
		// (remove) Token: 0x060044DC RID: 17628 RVA: 0x00125D72 File Offset: 0x00123F72
		[SRCategory("CatPropertyChanged")]
		[SRDescription("TextBoxBaseOnModifiedChangedDescr")]
		public event EventHandler ModifiedChanged
		{
			add
			{
				base.Events.AddHandler(ToolStripTextBox.EventModifiedChanged, value);
			}
			remove
			{
				base.Events.RemoveHandler(ToolStripTextBox.EventModifiedChanged, value);
			}
		}

		// Token: 0x14000382 RID: 898
		// (add) Token: 0x060044DD RID: 17629 RVA: 0x00125D85 File Offset: 0x00123F85
		// (remove) Token: 0x060044DE RID: 17630 RVA: 0x00125D98 File Offset: 0x00123F98
		[SRCategory("CatPropertyChanged")]
		[SRDescription("TextBoxBaseOnMultilineChangedDescr")]
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		public event EventHandler MultilineChanged
		{
			add
			{
				base.Events.AddHandler(ToolStripTextBox.EventMultilineChanged, value);
			}
			remove
			{
				base.Events.RemoveHandler(ToolStripTextBox.EventMultilineChanged, value);
			}
		}

		// Token: 0x14000383 RID: 899
		// (add) Token: 0x060044DF RID: 17631 RVA: 0x00125DAB File Offset: 0x00123FAB
		// (remove) Token: 0x060044E0 RID: 17632 RVA: 0x00125DBE File Offset: 0x00123FBE
		[SRCategory("CatPropertyChanged")]
		[SRDescription("TextBoxBaseOnReadOnlyChangedDescr")]
		public event EventHandler ReadOnlyChanged
		{
			add
			{
				base.Events.AddHandler(ToolStripTextBox.EventReadOnlyChanged, value);
			}
			remove
			{
				base.Events.RemoveHandler(ToolStripTextBox.EventReadOnlyChanged, value);
			}
		}

		// Token: 0x14000384 RID: 900
		// (add) Token: 0x060044E1 RID: 17633 RVA: 0x00125DD1 File Offset: 0x00123FD1
		// (remove) Token: 0x060044E2 RID: 17634 RVA: 0x00125DE4 File Offset: 0x00123FE4
		[SRCategory("CatPropertyChanged")]
		[SRDescription("ToolStripTextBoxTextBoxTextAlignChangedDescr")]
		public event EventHandler TextBoxTextAlignChanged
		{
			add
			{
				base.Events.AddHandler(ToolStripTextBox.EventTextBoxTextAlignChanged, value);
			}
			remove
			{
				base.Events.RemoveHandler(ToolStripTextBox.EventTextBoxTextAlignChanged, value);
			}
		}

		// Token: 0x060044E3 RID: 17635 RVA: 0x00125DF7 File Offset: 0x00123FF7
		public void AppendText(string text)
		{
			this.TextBox.AppendText(text);
		}

		// Token: 0x060044E4 RID: 17636 RVA: 0x00125E05 File Offset: 0x00124005
		public void Clear()
		{
			this.TextBox.Clear();
		}

		// Token: 0x060044E5 RID: 17637 RVA: 0x00125E12 File Offset: 0x00124012
		public void ClearUndo()
		{
			this.TextBox.ClearUndo();
		}

		// Token: 0x060044E6 RID: 17638 RVA: 0x00125E1F File Offset: 0x0012401F
		public void Copy()
		{
			this.TextBox.Copy();
		}

		// Token: 0x060044E7 RID: 17639 RVA: 0x00125E1F File Offset: 0x0012401F
		public void Cut()
		{
			this.TextBox.Copy();
		}

		// Token: 0x060044E8 RID: 17640 RVA: 0x00125E2C File Offset: 0x0012402C
		public void DeselectAll()
		{
			this.TextBox.DeselectAll();
		}

		// Token: 0x060044E9 RID: 17641 RVA: 0x00125E39 File Offset: 0x00124039
		public char GetCharFromPosition(Point pt)
		{
			return this.TextBox.GetCharFromPosition(pt);
		}

		// Token: 0x060044EA RID: 17642 RVA: 0x00125E47 File Offset: 0x00124047
		public int GetCharIndexFromPosition(Point pt)
		{
			return this.TextBox.GetCharIndexFromPosition(pt);
		}

		// Token: 0x060044EB RID: 17643 RVA: 0x00125E55 File Offset: 0x00124055
		public int GetFirstCharIndexFromLine(int lineNumber)
		{
			return this.TextBox.GetFirstCharIndexFromLine(lineNumber);
		}

		// Token: 0x060044EC RID: 17644 RVA: 0x00125E63 File Offset: 0x00124063
		public int GetFirstCharIndexOfCurrentLine()
		{
			return this.TextBox.GetFirstCharIndexOfCurrentLine();
		}

		// Token: 0x060044ED RID: 17645 RVA: 0x00125E70 File Offset: 0x00124070
		public int GetLineFromCharIndex(int index)
		{
			return this.TextBox.GetLineFromCharIndex(index);
		}

		// Token: 0x060044EE RID: 17646 RVA: 0x00125E7E File Offset: 0x0012407E
		public Point GetPositionFromCharIndex(int index)
		{
			return this.TextBox.GetPositionFromCharIndex(index);
		}

		// Token: 0x060044EF RID: 17647 RVA: 0x00125E8C File Offset: 0x0012408C
		public void Paste()
		{
			this.TextBox.Paste();
		}

		// Token: 0x060044F0 RID: 17648 RVA: 0x00125E99 File Offset: 0x00124099
		public void ScrollToCaret()
		{
			this.TextBox.ScrollToCaret();
		}

		// Token: 0x060044F1 RID: 17649 RVA: 0x00125EA6 File Offset: 0x001240A6
		public void Select(int start, int length)
		{
			this.TextBox.Select(start, length);
		}

		// Token: 0x060044F2 RID: 17650 RVA: 0x00125EB5 File Offset: 0x001240B5
		public void SelectAll()
		{
			this.TextBox.SelectAll();
		}

		// Token: 0x060044F3 RID: 17651 RVA: 0x00125EC2 File Offset: 0x001240C2
		public void Undo()
		{
			this.TextBox.Undo();
		}

		// Token: 0x040025DF RID: 9695
		internal static readonly object EventTextBoxTextAlignChanged = new object();

		// Token: 0x040025E0 RID: 9696
		internal static readonly object EventAcceptsTabChanged = new object();

		// Token: 0x040025E1 RID: 9697
		internal static readonly object EventBorderStyleChanged = new object();

		// Token: 0x040025E2 RID: 9698
		internal static readonly object EventHideSelectionChanged = new object();

		// Token: 0x040025E3 RID: 9699
		internal static readonly object EventReadOnlyChanged = new object();

		// Token: 0x040025E4 RID: 9700
		internal static readonly object EventMultilineChanged = new object();

		// Token: 0x040025E5 RID: 9701
		internal static readonly object EventModifiedChanged = new object();

		// Token: 0x040025E6 RID: 9702
		private static readonly Padding defaultMargin = new Padding(1, 0, 1, 0);

		// Token: 0x040025E7 RID: 9703
		private static readonly Padding defaultDropDownMargin = new Padding(1);

		// Token: 0x040025E8 RID: 9704
		private Padding scaledDefaultMargin = ToolStripTextBox.defaultMargin;

		// Token: 0x040025E9 RID: 9705
		private Padding scaledDefaultDropDownMargin = ToolStripTextBox.defaultDropDownMargin;

		// Token: 0x02000756 RID: 1878
		[ComVisible(true)]
		internal class ToolStripTextBoxAccessibleObject : ToolStripItem.ToolStripItemAccessibleObject
		{
			// Token: 0x06006232 RID: 25138 RVA: 0x001921A8 File Offset: 0x001903A8
			public ToolStripTextBoxAccessibleObject(ToolStripTextBox ownerItem) : base(ownerItem)
			{
				this.ownerItem = ownerItem;
			}

			// Token: 0x17001775 RID: 6005
			// (get) Token: 0x06006233 RID: 25139 RVA: 0x001921B8 File Offset: 0x001903B8
			public override AccessibleRole Role
			{
				get
				{
					AccessibleRole accessibleRole = base.Owner.AccessibleRole;
					if (accessibleRole != AccessibleRole.Default)
					{
						return accessibleRole;
					}
					return AccessibleRole.Text;
				}
			}

			// Token: 0x06006234 RID: 25140 RVA: 0x001921D9 File Offset: 0x001903D9
			internal override UnsafeNativeMethods.IRawElementProviderFragment FragmentNavigate(UnsafeNativeMethods.NavigateDirection direction)
			{
				if (direction == UnsafeNativeMethods.NavigateDirection.FirstChild || direction == UnsafeNativeMethods.NavigateDirection.LastChild)
				{
					return this.ownerItem.TextBox.AccessibilityObject;
				}
				return base.FragmentNavigate(direction);
			}

			// Token: 0x040041B7 RID: 16823
			private ToolStripTextBox ownerItem;
		}

		// Token: 0x02000757 RID: 1879
		private class ToolStripTextBoxControl : TextBox
		{
			// Token: 0x06006235 RID: 25141 RVA: 0x001921FB File Offset: 0x001903FB
			public ToolStripTextBoxControl()
			{
				this.Font = ToolStripManager.DefaultFont;
				this.isFontSet = false;
			}

			// Token: 0x17001776 RID: 6006
			// (get) Token: 0x06006236 RID: 25142 RVA: 0x0019221C File Offset: 0x0019041C
			private NativeMethods.RECT AbsoluteClientRECT
			{
				get
				{
					NativeMethods.RECT rect = default(NativeMethods.RECT);
					CreateParams createParams = this.CreateParams;
					base.AdjustWindowRectEx(ref rect, createParams.Style, this.HasMenu, createParams.ExStyle);
					int num = -rect.left;
					int num2 = -rect.top;
					UnsafeNativeMethods.GetClientRect(new HandleRef(this, base.Handle), ref rect);
					rect.left += num;
					rect.right += num;
					rect.top += num2;
					rect.bottom += num2;
					return rect;
				}
			}

			// Token: 0x17001777 RID: 6007
			// (get) Token: 0x06006237 RID: 25143 RVA: 0x001922A8 File Offset: 0x001904A8
			private Rectangle AbsoluteClientRectangle
			{
				get
				{
					NativeMethods.RECT absoluteClientRECT = this.AbsoluteClientRECT;
					return Rectangle.FromLTRB(absoluteClientRECT.top, absoluteClientRECT.top, absoluteClientRECT.right, absoluteClientRECT.bottom);
				}
			}

			// Token: 0x17001778 RID: 6008
			// (get) Token: 0x06006238 RID: 25144 RVA: 0x001922DC File Offset: 0x001904DC
			private ProfessionalColorTable ColorTable
			{
				get
				{
					if (this.Owner != null)
					{
						ToolStripProfessionalRenderer toolStripProfessionalRenderer = this.Owner.Renderer as ToolStripProfessionalRenderer;
						if (toolStripProfessionalRenderer != null)
						{
							return toolStripProfessionalRenderer.ColorTable;
						}
					}
					return ProfessionalColors.ColorTable;
				}
			}

			// Token: 0x17001779 RID: 6009
			// (get) Token: 0x06006239 RID: 25145 RVA: 0x00192311 File Offset: 0x00190511
			private bool IsPopupTextBox
			{
				get
				{
					return base.BorderStyle == BorderStyle.Fixed3D && this.Owner != null && this.Owner.Renderer is ToolStripProfessionalRenderer;
				}
			}

			// Token: 0x1700177A RID: 6010
			// (get) Token: 0x0600623A RID: 25146 RVA: 0x0019233B File Offset: 0x0019053B
			// (set) Token: 0x0600623B RID: 25147 RVA: 0x00192343 File Offset: 0x00190543
			internal bool MouseIsOver
			{
				get
				{
					return this.mouseIsOver;
				}
				set
				{
					if (this.mouseIsOver != value)
					{
						this.mouseIsOver = value;
						if (!this.Focused)
						{
							this.InvalidateNonClient();
						}
					}
				}
			}

			// Token: 0x1700177B RID: 6011
			// (get) Token: 0x0600623C RID: 25148 RVA: 0x00012151 File Offset: 0x00010351
			// (set) Token: 0x0600623D RID: 25149 RVA: 0x00192363 File Offset: 0x00190563
			public override Font Font
			{
				get
				{
					return base.Font;
				}
				set
				{
					base.Font = value;
					this.isFontSet = this.ShouldSerializeFont();
				}
			}

			// Token: 0x1700177C RID: 6012
			// (get) Token: 0x0600623E RID: 25150 RVA: 0x00192378 File Offset: 0x00190578
			// (set) Token: 0x0600623F RID: 25151 RVA: 0x00192380 File Offset: 0x00190580
			public ToolStripTextBox Owner
			{
				get
				{
					return this.ownerItem;
				}
				set
				{
					this.ownerItem = value;
				}
			}

			// Token: 0x1700177D RID: 6013
			// (get) Token: 0x06006240 RID: 25152 RVA: 0x000A035F File Offset: 0x0009E55F
			internal override bool SupportsUiaProviders
			{
				get
				{
					return AccessibilityImprovements.Level3;
				}
			}

			// Token: 0x06006241 RID: 25153 RVA: 0x0019238C File Offset: 0x0019058C
			private void InvalidateNonClient()
			{
				if (!this.IsPopupTextBox)
				{
					return;
				}
				NativeMethods.RECT absoluteClientRECT = this.AbsoluteClientRECT;
				HandleRef handleRef = NativeMethods.NullHandleRef;
				HandleRef handleRef2 = NativeMethods.NullHandleRef;
				HandleRef handleRef3 = NativeMethods.NullHandleRef;
				try
				{
					handleRef3 = new HandleRef(this, SafeNativeMethods.CreateRectRgn(0, 0, base.Width, base.Height));
					handleRef2 = new HandleRef(this, SafeNativeMethods.CreateRectRgn(absoluteClientRECT.left, absoluteClientRECT.top, absoluteClientRECT.right, absoluteClientRECT.bottom));
					handleRef = new HandleRef(this, SafeNativeMethods.CreateRectRgn(0, 0, 0, 0));
					SafeNativeMethods.CombineRgn(handleRef, handleRef3, handleRef2, 3);
					NativeMethods.RECT rect = default(NativeMethods.RECT);
					SafeNativeMethods.RedrawWindow(new HandleRef(this, base.Handle), ref rect, handleRef, 1797);
				}
				finally
				{
					try
					{
						if (handleRef.Handle != IntPtr.Zero)
						{
							SafeNativeMethods.DeleteObject(handleRef);
						}
					}
					finally
					{
						try
						{
							if (handleRef2.Handle != IntPtr.Zero)
							{
								SafeNativeMethods.DeleteObject(handleRef2);
							}
						}
						finally
						{
							if (handleRef3.Handle != IntPtr.Zero)
							{
								SafeNativeMethods.DeleteObject(handleRef3);
							}
						}
					}
				}
			}

			// Token: 0x06006242 RID: 25154 RVA: 0x001924B8 File Offset: 0x001906B8
			protected override void OnGotFocus(EventArgs e)
			{
				base.OnGotFocus(e);
				this.InvalidateNonClient();
			}

			// Token: 0x06006243 RID: 25155 RVA: 0x001924C7 File Offset: 0x001906C7
			protected override void OnLostFocus(EventArgs e)
			{
				base.OnLostFocus(e);
				this.InvalidateNonClient();
			}

			// Token: 0x06006244 RID: 25156 RVA: 0x001924D6 File Offset: 0x001906D6
			protected override void OnMouseEnter(EventArgs e)
			{
				base.OnMouseEnter(e);
				this.MouseIsOver = true;
			}

			// Token: 0x06006245 RID: 25157 RVA: 0x001924E6 File Offset: 0x001906E6
			protected override void OnMouseLeave(EventArgs e)
			{
				base.OnMouseLeave(e);
				this.MouseIsOver = false;
			}

			// Token: 0x06006246 RID: 25158 RVA: 0x001924F8 File Offset: 0x001906F8
			private void HookStaticEvents(bool hook)
			{
				if (hook)
				{
					if (this.alreadyHooked)
					{
						return;
					}
					try
					{
						SystemEvents.UserPreferenceChanged += this.OnUserPreferenceChanged;
						return;
					}
					finally
					{
						this.alreadyHooked = true;
					}
				}
				if (this.alreadyHooked)
				{
					try
					{
						SystemEvents.UserPreferenceChanged -= this.OnUserPreferenceChanged;
					}
					finally
					{
						this.alreadyHooked = false;
					}
				}
			}

			// Token: 0x06006247 RID: 25159 RVA: 0x0019256C File Offset: 0x0019076C
			private void OnUserPreferenceChanged(object sender, UserPreferenceChangedEventArgs e)
			{
				if (e.Category == UserPreferenceCategory.Window && !this.isFontSet)
				{
					this.Font = ToolStripManager.DefaultFont;
				}
			}

			// Token: 0x06006248 RID: 25160 RVA: 0x0019258B File Offset: 0x0019078B
			protected override void OnVisibleChanged(EventArgs e)
			{
				base.OnVisibleChanged(e);
				if (!base.Disposing && !base.IsDisposed)
				{
					this.HookStaticEvents(base.Visible);
				}
			}

			// Token: 0x06006249 RID: 25161 RVA: 0x001925B0 File Offset: 0x001907B0
			protected override AccessibleObject CreateAccessibilityInstance()
			{
				if (AccessibilityImprovements.Level3)
				{
					return new ToolStripTextBox.ToolStripTextBoxControlAccessibleObject(this);
				}
				return base.CreateAccessibilityInstance();
			}

			// Token: 0x0600624A RID: 25162 RVA: 0x001925C6 File Offset: 0x001907C6
			protected override void Dispose(bool disposing)
			{
				if (disposing)
				{
					this.HookStaticEvents(false);
				}
				base.Dispose(disposing);
			}

			// Token: 0x0600624B RID: 25163 RVA: 0x001925DC File Offset: 0x001907DC
			private void WmNCPaint(ref Message m)
			{
				if (!this.IsPopupTextBox)
				{
					base.WndProc(ref m);
					return;
				}
				HandleRef hDC = new HandleRef(this, UnsafeNativeMethods.GetWindowDC(new HandleRef(this, m.HWnd)));
				if (hDC.Handle == IntPtr.Zero)
				{
					throw new Win32Exception();
				}
				try
				{
					Color color = (this.MouseIsOver || this.Focused) ? this.ColorTable.TextBoxBorder : this.BackColor;
					Color color2 = this.BackColor;
					if (!base.Enabled)
					{
						color = SystemColors.ControlDark;
						color2 = SystemColors.Control;
					}
					using (Graphics graphics = Graphics.FromHdcInternal(hDC.Handle))
					{
						Rectangle absoluteClientRectangle = this.AbsoluteClientRectangle;
						using (Brush brush = new SolidBrush(color2))
						{
							graphics.FillRectangle(brush, 0, 0, base.Width, absoluteClientRectangle.Top);
							graphics.FillRectangle(brush, 0, 0, absoluteClientRectangle.Left, base.Height);
							graphics.FillRectangle(brush, 0, absoluteClientRectangle.Bottom, base.Width, base.Height - absoluteClientRectangle.Height);
							graphics.FillRectangle(brush, absoluteClientRectangle.Right, 0, base.Width - absoluteClientRectangle.Right, base.Height);
						}
						using (Pen pen = new Pen(color))
						{
							graphics.DrawRectangle(pen, 0, 0, base.Width - 1, base.Height - 1);
						}
					}
				}
				finally
				{
					UnsafeNativeMethods.ReleaseDC(new HandleRef(this, base.Handle), hDC);
				}
				m.Result = IntPtr.Zero;
			}

			// Token: 0x0600624C RID: 25164 RVA: 0x001927CC File Offset: 0x001909CC
			protected override void WndProc(ref Message m)
			{
				if (m.Msg == 133)
				{
					this.WmNCPaint(ref m);
					return;
				}
				base.WndProc(ref m);
			}

			// Token: 0x040041B8 RID: 16824
			private bool mouseIsOver;

			// Token: 0x040041B9 RID: 16825
			private ToolStripTextBox ownerItem;

			// Token: 0x040041BA RID: 16826
			private bool isFontSet = true;

			// Token: 0x040041BB RID: 16827
			private bool alreadyHooked;
		}

		// Token: 0x02000758 RID: 1880
		private class ToolStripTextBoxControlAccessibleObject : Control.ControlAccessibleObject
		{
			// Token: 0x0600624D RID: 25165 RVA: 0x000937C2 File Offset: 0x000919C2
			public ToolStripTextBoxControlAccessibleObject(ToolStripTextBox.ToolStripTextBoxControl toolStripTextBoxControl) : base(toolStripTextBoxControl)
			{
			}

			// Token: 0x1700177E RID: 6014
			// (get) Token: 0x0600624E RID: 25166 RVA: 0x001927EC File Offset: 0x001909EC
			internal override UnsafeNativeMethods.IRawElementProviderFragmentRoot FragmentRoot
			{
				get
				{
					ToolStripTextBox.ToolStripTextBoxControl toolStripTextBoxControl = base.Owner as ToolStripTextBox.ToolStripTextBoxControl;
					if (toolStripTextBoxControl != null)
					{
						return toolStripTextBoxControl.Owner.Owner.AccessibilityObject;
					}
					return base.FragmentRoot;
				}
			}

			// Token: 0x0600624F RID: 25167 RVA: 0x00192820 File Offset: 0x00190A20
			internal override UnsafeNativeMethods.IRawElementProviderFragment FragmentNavigate(UnsafeNativeMethods.NavigateDirection direction)
			{
				if (direction <= UnsafeNativeMethods.NavigateDirection.PreviousSibling)
				{
					ToolStripTextBox.ToolStripTextBoxControl toolStripTextBoxControl = base.Owner as ToolStripTextBox.ToolStripTextBoxControl;
					if (toolStripTextBoxControl != null)
					{
						return toolStripTextBoxControl.Owner.AccessibilityObject.FragmentNavigate(direction);
					}
				}
				return base.FragmentNavigate(direction);
			}

			// Token: 0x06006250 RID: 25168 RVA: 0x0019285C File Offset: 0x00190A5C
			internal override object GetPropertyValue(int propertyID)
			{
				if (propertyID == 30003)
				{
					return 50004;
				}
				if (propertyID == 30005)
				{
					return this.Name;
				}
				if (propertyID != 30008)
				{
					return base.GetPropertyValue(propertyID);
				}
				return (this.State & AccessibleStates.Focused) == AccessibleStates.Focused;
			}

			// Token: 0x06006251 RID: 25169 RVA: 0x001928AD File Offset: 0x00190AAD
			internal override bool IsPatternSupported(int patternId)
			{
				return patternId == 10002 || patternId == 10018 || base.IsPatternSupported(patternId);
			}
		}
	}
}
