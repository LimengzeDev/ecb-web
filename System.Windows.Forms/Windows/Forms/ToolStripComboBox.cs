using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Design;
using System.Drawing.Drawing2D;
using System.Globalization;
using System.Runtime.InteropServices;
using System.Windows.Forms.Design;

namespace System.Windows.Forms
{
	// Token: 0x020003A6 RID: 934
	[ToolStripItemDesignerAvailability(ToolStripItemDesignerAvailability.ToolStrip | ToolStripItemDesignerAvailability.MenuStrip | ToolStripItemDesignerAvailability.ContextMenuStrip)]
	[DefaultProperty("Items")]
	public class ToolStripComboBox : ToolStripControlHost
	{
		// Token: 0x06003C34 RID: 15412 RVA: 0x0010A9EC File Offset: 0x00108BEC
		public ToolStripComboBox() : base(ToolStripComboBox.CreateControlInstance())
		{
			ToolStripComboBox.ToolStripComboBoxControl toolStripComboBoxControl = base.Control as ToolStripComboBox.ToolStripComboBoxControl;
			toolStripComboBoxControl.Owner = this;
			if (DpiHelper.EnableToolStripHighDpiImprovements)
			{
				this.scaledPadding = DpiHelper.LogicalToDeviceUnits(ToolStripComboBox.padding, 0);
				this.scaledDropDownPadding = DpiHelper.LogicalToDeviceUnits(ToolStripComboBox.dropDownPadding, 0);
			}
		}

		// Token: 0x06003C35 RID: 15413 RVA: 0x0010AA56 File Offset: 0x00108C56
		public ToolStripComboBox(string name) : this()
		{
			base.Name = name;
		}

		// Token: 0x06003C36 RID: 15414 RVA: 0x0010AA65 File Offset: 0x00108C65
		[EditorBrowsable(EditorBrowsableState.Never)]
		public ToolStripComboBox(Control c) : base(c)
		{
			throw new NotSupportedException(SR.GetString("ToolStripMustSupplyItsOwnComboBox"));
		}

		// Token: 0x06003C37 RID: 15415 RVA: 0x0010AA93 File Offset: 0x00108C93
		protected override AccessibleObject CreateAccessibilityInstance()
		{
			if (AccessibilityImprovements.Level3)
			{
				return new ToolStripComboBox.ToolStripComboBoxAccessibleObject(this);
			}
			return base.CreateAccessibilityInstance();
		}

		// Token: 0x06003C38 RID: 15416 RVA: 0x0010AAAC File Offset: 0x00108CAC
		private static Control CreateControlInstance()
		{
			return new ToolStripComboBox.ToolStripComboBoxControl
			{
				FlatStyle = FlatStyle.Popup,
				Font = ToolStripManager.DefaultFont
			};
		}

		// Token: 0x17000F17 RID: 3863
		// (get) Token: 0x06003C39 RID: 15417 RVA: 0x0010AAD2 File Offset: 0x00108CD2
		// (set) Token: 0x06003C3A RID: 15418 RVA: 0x0010AADF File Offset: 0x00108CDF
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
				return this.ComboBox.AutoCompleteCustomSource;
			}
			set
			{
				this.ComboBox.AutoCompleteCustomSource = value;
			}
		}

		// Token: 0x17000F18 RID: 3864
		// (get) Token: 0x06003C3B RID: 15419 RVA: 0x0010AAED File Offset: 0x00108CED
		// (set) Token: 0x06003C3C RID: 15420 RVA: 0x0010AAFA File Offset: 0x00108CFA
		[DefaultValue(AutoCompleteMode.None)]
		[SRDescription("ComboBoxAutoCompleteModeDescr")]
		[Browsable(true)]
		[EditorBrowsable(EditorBrowsableState.Always)]
		public AutoCompleteMode AutoCompleteMode
		{
			get
			{
				return this.ComboBox.AutoCompleteMode;
			}
			set
			{
				this.ComboBox.AutoCompleteMode = value;
			}
		}

		// Token: 0x17000F19 RID: 3865
		// (get) Token: 0x06003C3D RID: 15421 RVA: 0x0010AB08 File Offset: 0x00108D08
		// (set) Token: 0x06003C3E RID: 15422 RVA: 0x0010AB15 File Offset: 0x00108D15
		[DefaultValue(AutoCompleteSource.None)]
		[SRDescription("ComboBoxAutoCompleteSourceDescr")]
		[Browsable(true)]
		[EditorBrowsable(EditorBrowsableState.Always)]
		public AutoCompleteSource AutoCompleteSource
		{
			get
			{
				return this.ComboBox.AutoCompleteSource;
			}
			set
			{
				this.ComboBox.AutoCompleteSource = value;
			}
		}

		// Token: 0x17000F1A RID: 3866
		// (get) Token: 0x06003C3F RID: 15423 RVA: 0x0010AB23 File Offset: 0x00108D23
		// (set) Token: 0x06003C40 RID: 15424 RVA: 0x0010AB2B File Offset: 0x00108D2B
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

		// Token: 0x17000F1B RID: 3867
		// (get) Token: 0x06003C41 RID: 15425 RVA: 0x0010AB34 File Offset: 0x00108D34
		// (set) Token: 0x06003C42 RID: 15426 RVA: 0x0010AB3C File Offset: 0x00108D3C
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

		// Token: 0x17000F1C RID: 3868
		// (get) Token: 0x06003C43 RID: 15427 RVA: 0x0010AB45 File Offset: 0x00108D45
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public ComboBox ComboBox
		{
			get
			{
				return base.Control as ComboBox;
			}
		}

		// Token: 0x17000F1D RID: 3869
		// (get) Token: 0x06003C44 RID: 15428 RVA: 0x000F7AD5 File Offset: 0x000F5CD5
		protected override Size DefaultSize
		{
			get
			{
				return new Size(100, 22);
			}
		}

		// Token: 0x17000F1E RID: 3870
		// (get) Token: 0x06003C45 RID: 15429 RVA: 0x0010AB52 File Offset: 0x00108D52
		protected internal override Padding DefaultMargin
		{
			get
			{
				if (base.IsOnDropDown)
				{
					return this.scaledDropDownPadding;
				}
				return this.scaledPadding;
			}
		}

		// Token: 0x140002F7 RID: 759
		// (add) Token: 0x06003C46 RID: 15430 RVA: 0x0010AB69 File Offset: 0x00108D69
		// (remove) Token: 0x06003C47 RID: 15431 RVA: 0x0010AB72 File Offset: 0x00108D72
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

		// Token: 0x140002F8 RID: 760
		// (add) Token: 0x06003C48 RID: 15432 RVA: 0x0010AB7B File Offset: 0x00108D7B
		// (remove) Token: 0x06003C49 RID: 15433 RVA: 0x0010AB8E File Offset: 0x00108D8E
		[SRCategory("CatBehavior")]
		[SRDescription("ComboBoxOnDropDownDescr")]
		public event EventHandler DropDown
		{
			add
			{
				base.Events.AddHandler(ToolStripComboBox.EventDropDown, value);
			}
			remove
			{
				base.Events.RemoveHandler(ToolStripComboBox.EventDropDown, value);
			}
		}

		// Token: 0x140002F9 RID: 761
		// (add) Token: 0x06003C4A RID: 15434 RVA: 0x0010ABA1 File Offset: 0x00108DA1
		// (remove) Token: 0x06003C4B RID: 15435 RVA: 0x0010ABB4 File Offset: 0x00108DB4
		[SRCategory("CatBehavior")]
		[SRDescription("ComboBoxOnDropDownClosedDescr")]
		public event EventHandler DropDownClosed
		{
			add
			{
				base.Events.AddHandler(ToolStripComboBox.EventDropDownClosed, value);
			}
			remove
			{
				base.Events.RemoveHandler(ToolStripComboBox.EventDropDownClosed, value);
			}
		}

		// Token: 0x140002FA RID: 762
		// (add) Token: 0x06003C4C RID: 15436 RVA: 0x0010ABC7 File Offset: 0x00108DC7
		// (remove) Token: 0x06003C4D RID: 15437 RVA: 0x0010ABDA File Offset: 0x00108DDA
		[SRCategory("CatBehavior")]
		[SRDescription("ComboBoxDropDownStyleChangedDescr")]
		public event EventHandler DropDownStyleChanged
		{
			add
			{
				base.Events.AddHandler(ToolStripComboBox.EventDropDownStyleChanged, value);
			}
			remove
			{
				base.Events.RemoveHandler(ToolStripComboBox.EventDropDownStyleChanged, value);
			}
		}

		// Token: 0x17000F1F RID: 3871
		// (get) Token: 0x06003C4E RID: 15438 RVA: 0x0010ABED File Offset: 0x00108DED
		// (set) Token: 0x06003C4F RID: 15439 RVA: 0x0010ABFA File Offset: 0x00108DFA
		[SRCategory("CatBehavior")]
		[SRDescription("ComboBoxDropDownHeightDescr")]
		[Browsable(true)]
		[EditorBrowsable(EditorBrowsableState.Always)]
		[DefaultValue(106)]
		public int DropDownHeight
		{
			get
			{
				return this.ComboBox.DropDownHeight;
			}
			set
			{
				this.ComboBox.DropDownHeight = value;
			}
		}

		// Token: 0x17000F20 RID: 3872
		// (get) Token: 0x06003C50 RID: 15440 RVA: 0x0010AC08 File Offset: 0x00108E08
		// (set) Token: 0x06003C51 RID: 15441 RVA: 0x0010AC15 File Offset: 0x00108E15
		[SRCategory("CatAppearance")]
		[DefaultValue(ComboBoxStyle.DropDown)]
		[SRDescription("ComboBoxStyleDescr")]
		[RefreshProperties(RefreshProperties.Repaint)]
		public ComboBoxStyle DropDownStyle
		{
			get
			{
				return this.ComboBox.DropDownStyle;
			}
			set
			{
				this.ComboBox.DropDownStyle = value;
			}
		}

		// Token: 0x17000F21 RID: 3873
		// (get) Token: 0x06003C52 RID: 15442 RVA: 0x0010AC23 File Offset: 0x00108E23
		// (set) Token: 0x06003C53 RID: 15443 RVA: 0x0010AC30 File Offset: 0x00108E30
		[SRCategory("CatBehavior")]
		[SRDescription("ComboBoxDropDownWidthDescr")]
		public int DropDownWidth
		{
			get
			{
				return this.ComboBox.DropDownWidth;
			}
			set
			{
				this.ComboBox.DropDownWidth = value;
			}
		}

		// Token: 0x17000F22 RID: 3874
		// (get) Token: 0x06003C54 RID: 15444 RVA: 0x0010AC3E File Offset: 0x00108E3E
		// (set) Token: 0x06003C55 RID: 15445 RVA: 0x0010AC4B File Offset: 0x00108E4B
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[SRDescription("ComboBoxDroppedDownDescr")]
		public bool DroppedDown
		{
			get
			{
				return this.ComboBox.DroppedDown;
			}
			set
			{
				this.ComboBox.DroppedDown = value;
			}
		}

		// Token: 0x17000F23 RID: 3875
		// (get) Token: 0x06003C56 RID: 15446 RVA: 0x0010AC59 File Offset: 0x00108E59
		// (set) Token: 0x06003C57 RID: 15447 RVA: 0x0010AC66 File Offset: 0x00108E66
		[SRCategory("CatAppearance")]
		[DefaultValue(FlatStyle.Popup)]
		[Localizable(true)]
		[SRDescription("ComboBoxFlatStyleDescr")]
		public FlatStyle FlatStyle
		{
			get
			{
				return this.ComboBox.FlatStyle;
			}
			set
			{
				this.ComboBox.FlatStyle = value;
			}
		}

		// Token: 0x17000F24 RID: 3876
		// (get) Token: 0x06003C58 RID: 15448 RVA: 0x0010AC74 File Offset: 0x00108E74
		// (set) Token: 0x06003C59 RID: 15449 RVA: 0x0010AC81 File Offset: 0x00108E81
		[SRCategory("CatBehavior")]
		[DefaultValue(true)]
		[Localizable(true)]
		[SRDescription("ComboBoxIntegralHeightDescr")]
		public bool IntegralHeight
		{
			get
			{
				return this.ComboBox.IntegralHeight;
			}
			set
			{
				this.ComboBox.IntegralHeight = value;
			}
		}

		// Token: 0x17000F25 RID: 3877
		// (get) Token: 0x06003C5A RID: 15450 RVA: 0x0010AC8F File Offset: 0x00108E8F
		[SRCategory("CatData")]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		[Localizable(true)]
		[SRDescription("ComboBoxItemsDescr")]
		[Editor("System.Windows.Forms.Design.ListControlStringCollectionEditor, System.Design, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a", typeof(UITypeEditor))]
		public ComboBox.ObjectCollection Items
		{
			get
			{
				return this.ComboBox.Items;
			}
		}

		// Token: 0x17000F26 RID: 3878
		// (get) Token: 0x06003C5B RID: 15451 RVA: 0x0010AC9C File Offset: 0x00108E9C
		// (set) Token: 0x06003C5C RID: 15452 RVA: 0x0010ACA9 File Offset: 0x00108EA9
		[SRCategory("CatBehavior")]
		[DefaultValue(8)]
		[Localizable(true)]
		[SRDescription("ComboBoxMaxDropDownItemsDescr")]
		public int MaxDropDownItems
		{
			get
			{
				return this.ComboBox.MaxDropDownItems;
			}
			set
			{
				this.ComboBox.MaxDropDownItems = value;
			}
		}

		// Token: 0x17000F27 RID: 3879
		// (get) Token: 0x06003C5D RID: 15453 RVA: 0x0010ACB7 File Offset: 0x00108EB7
		// (set) Token: 0x06003C5E RID: 15454 RVA: 0x0010ACC4 File Offset: 0x00108EC4
		[SRCategory("CatBehavior")]
		[DefaultValue(0)]
		[Localizable(true)]
		[SRDescription("ComboBoxMaxLengthDescr")]
		public int MaxLength
		{
			get
			{
				return this.ComboBox.MaxLength;
			}
			set
			{
				this.ComboBox.MaxLength = value;
			}
		}

		// Token: 0x17000F28 RID: 3880
		// (get) Token: 0x06003C5F RID: 15455 RVA: 0x0010ACD2 File Offset: 0x00108ED2
		// (set) Token: 0x06003C60 RID: 15456 RVA: 0x0010ACDF File Offset: 0x00108EDF
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[SRDescription("ComboBoxSelectedIndexDescr")]
		public int SelectedIndex
		{
			get
			{
				return this.ComboBox.SelectedIndex;
			}
			set
			{
				this.ComboBox.SelectedIndex = value;
			}
		}

		// Token: 0x140002FB RID: 763
		// (add) Token: 0x06003C61 RID: 15457 RVA: 0x0010ACED File Offset: 0x00108EED
		// (remove) Token: 0x06003C62 RID: 15458 RVA: 0x0010AD00 File Offset: 0x00108F00
		[SRCategory("CatBehavior")]
		[SRDescription("selectedIndexChangedEventDescr")]
		public event EventHandler SelectedIndexChanged
		{
			add
			{
				base.Events.AddHandler(ToolStripComboBox.EventSelectedIndexChanged, value);
			}
			remove
			{
				base.Events.RemoveHandler(ToolStripComboBox.EventSelectedIndexChanged, value);
			}
		}

		// Token: 0x17000F29 RID: 3881
		// (get) Token: 0x06003C63 RID: 15459 RVA: 0x0010AD13 File Offset: 0x00108F13
		// (set) Token: 0x06003C64 RID: 15460 RVA: 0x0010AD20 File Offset: 0x00108F20
		[Browsable(false)]
		[Bindable(true)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[SRDescription("ComboBoxSelectedItemDescr")]
		public object SelectedItem
		{
			get
			{
				return this.ComboBox.SelectedItem;
			}
			set
			{
				this.ComboBox.SelectedItem = value;
			}
		}

		// Token: 0x17000F2A RID: 3882
		// (get) Token: 0x06003C65 RID: 15461 RVA: 0x0010AD2E File Offset: 0x00108F2E
		// (set) Token: 0x06003C66 RID: 15462 RVA: 0x0010AD3B File Offset: 0x00108F3B
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[SRDescription("ComboBoxSelectedTextDescr")]
		public string SelectedText
		{
			get
			{
				return this.ComboBox.SelectedText;
			}
			set
			{
				this.ComboBox.SelectedText = value;
			}
		}

		// Token: 0x17000F2B RID: 3883
		// (get) Token: 0x06003C67 RID: 15463 RVA: 0x0010AD49 File Offset: 0x00108F49
		// (set) Token: 0x06003C68 RID: 15464 RVA: 0x0010AD56 File Offset: 0x00108F56
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[SRDescription("ComboBoxSelectionLengthDescr")]
		public int SelectionLength
		{
			get
			{
				return this.ComboBox.SelectionLength;
			}
			set
			{
				this.ComboBox.SelectionLength = value;
			}
		}

		// Token: 0x17000F2C RID: 3884
		// (get) Token: 0x06003C69 RID: 15465 RVA: 0x0010AD64 File Offset: 0x00108F64
		// (set) Token: 0x06003C6A RID: 15466 RVA: 0x0010AD71 File Offset: 0x00108F71
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[SRDescription("ComboBoxSelectionStartDescr")]
		public int SelectionStart
		{
			get
			{
				return this.ComboBox.SelectionStart;
			}
			set
			{
				this.ComboBox.SelectionStart = value;
			}
		}

		// Token: 0x17000F2D RID: 3885
		// (get) Token: 0x06003C6B RID: 15467 RVA: 0x0010AD7F File Offset: 0x00108F7F
		// (set) Token: 0x06003C6C RID: 15468 RVA: 0x0010AD8C File Offset: 0x00108F8C
		[SRCategory("CatBehavior")]
		[DefaultValue(false)]
		[SRDescription("ComboBoxSortedDescr")]
		public bool Sorted
		{
			get
			{
				return this.ComboBox.Sorted;
			}
			set
			{
				this.ComboBox.Sorted = value;
			}
		}

		// Token: 0x140002FC RID: 764
		// (add) Token: 0x06003C6D RID: 15469 RVA: 0x0010AD9A File Offset: 0x00108F9A
		// (remove) Token: 0x06003C6E RID: 15470 RVA: 0x0010ADAD File Offset: 0x00108FAD
		[SRCategory("CatBehavior")]
		[SRDescription("ComboBoxOnTextUpdateDescr")]
		public event EventHandler TextUpdate
		{
			add
			{
				base.Events.AddHandler(ToolStripComboBox.EventTextUpdate, value);
			}
			remove
			{
				base.Events.RemoveHandler(ToolStripComboBox.EventTextUpdate, value);
			}
		}

		// Token: 0x06003C6F RID: 15471 RVA: 0x0010ADC0 File Offset: 0x00108FC0
		public void BeginUpdate()
		{
			this.ComboBox.BeginUpdate();
		}

		// Token: 0x06003C70 RID: 15472 RVA: 0x0010ADCD File Offset: 0x00108FCD
		public void EndUpdate()
		{
			this.ComboBox.EndUpdate();
		}

		// Token: 0x06003C71 RID: 15473 RVA: 0x0010ADDA File Offset: 0x00108FDA
		public int FindString(string s)
		{
			return this.ComboBox.FindString(s);
		}

		// Token: 0x06003C72 RID: 15474 RVA: 0x0010ADE8 File Offset: 0x00108FE8
		public int FindString(string s, int startIndex)
		{
			return this.ComboBox.FindString(s, startIndex);
		}

		// Token: 0x06003C73 RID: 15475 RVA: 0x0010ADF7 File Offset: 0x00108FF7
		public int FindStringExact(string s)
		{
			return this.ComboBox.FindStringExact(s);
		}

		// Token: 0x06003C74 RID: 15476 RVA: 0x0010AE05 File Offset: 0x00109005
		public int FindStringExact(string s, int startIndex)
		{
			return this.ComboBox.FindStringExact(s, startIndex);
		}

		// Token: 0x06003C75 RID: 15477 RVA: 0x0010AE14 File Offset: 0x00109014
		public int GetItemHeight(int index)
		{
			return this.ComboBox.GetItemHeight(index);
		}

		// Token: 0x06003C76 RID: 15478 RVA: 0x0010AE22 File Offset: 0x00109022
		public void Select(int start, int length)
		{
			this.ComboBox.Select(start, length);
		}

		// Token: 0x06003C77 RID: 15479 RVA: 0x0010AE31 File Offset: 0x00109031
		public void SelectAll()
		{
			this.ComboBox.SelectAll();
		}

		// Token: 0x06003C78 RID: 15480 RVA: 0x0010AE40 File Offset: 0x00109040
		public override Size GetPreferredSize(Size constrainingSize)
		{
			Size preferredSize = base.GetPreferredSize(constrainingSize);
			preferredSize.Width = Math.Max(preferredSize.Width, 75);
			return preferredSize;
		}

		// Token: 0x06003C79 RID: 15481 RVA: 0x0010AE6B File Offset: 0x0010906B
		private void HandleDropDown(object sender, EventArgs e)
		{
			this.OnDropDown(e);
		}

		// Token: 0x06003C7A RID: 15482 RVA: 0x0010AE74 File Offset: 0x00109074
		private void HandleDropDownClosed(object sender, EventArgs e)
		{
			this.OnDropDownClosed(e);
		}

		// Token: 0x06003C7B RID: 15483 RVA: 0x0010AE7D File Offset: 0x0010907D
		private void HandleDropDownStyleChanged(object sender, EventArgs e)
		{
			this.OnDropDownStyleChanged(e);
		}

		// Token: 0x06003C7C RID: 15484 RVA: 0x0010AE86 File Offset: 0x00109086
		private void HandleSelectedIndexChanged(object sender, EventArgs e)
		{
			this.OnSelectedIndexChanged(e);
		}

		// Token: 0x06003C7D RID: 15485 RVA: 0x0010AE8F File Offset: 0x0010908F
		private void HandleSelectionChangeCommitted(object sender, EventArgs e)
		{
			this.OnSelectionChangeCommitted(e);
		}

		// Token: 0x06003C7E RID: 15486 RVA: 0x0010AE98 File Offset: 0x00109098
		private void HandleTextUpdate(object sender, EventArgs e)
		{
			this.OnTextUpdate(e);
		}

		// Token: 0x06003C7F RID: 15487 RVA: 0x0010AEA1 File Offset: 0x001090A1
		protected virtual void OnDropDown(EventArgs e)
		{
			if (base.ParentInternal != null)
			{
				Application.ThreadContext.FromCurrent().RemoveMessageFilter(base.ParentInternal.RestoreFocusFilter);
				ToolStripManager.ModalMenuFilter.SuspendMenuMode();
			}
			base.RaiseEvent(ToolStripComboBox.EventDropDown, e);
		}

		// Token: 0x06003C80 RID: 15488 RVA: 0x0010AED1 File Offset: 0x001090D1
		protected virtual void OnDropDownClosed(EventArgs e)
		{
			if (base.ParentInternal != null)
			{
				Application.ThreadContext.FromCurrent().RemoveMessageFilter(base.ParentInternal.RestoreFocusFilter);
				ToolStripManager.ModalMenuFilter.ResumeMenuMode();
			}
			base.RaiseEvent(ToolStripComboBox.EventDropDownClosed, e);
		}

		// Token: 0x06003C81 RID: 15489 RVA: 0x0010AF01 File Offset: 0x00109101
		protected virtual void OnDropDownStyleChanged(EventArgs e)
		{
			base.RaiseEvent(ToolStripComboBox.EventDropDownStyleChanged, e);
		}

		// Token: 0x06003C82 RID: 15490 RVA: 0x0010AF0F File Offset: 0x0010910F
		protected virtual void OnSelectedIndexChanged(EventArgs e)
		{
			base.RaiseEvent(ToolStripComboBox.EventSelectedIndexChanged, e);
		}

		// Token: 0x06003C83 RID: 15491 RVA: 0x0010AF1D File Offset: 0x0010911D
		protected virtual void OnSelectionChangeCommitted(EventArgs e)
		{
			base.RaiseEvent(ToolStripComboBox.EventSelectionChangeCommitted, e);
		}

		// Token: 0x06003C84 RID: 15492 RVA: 0x0010AF2B File Offset: 0x0010912B
		protected virtual void OnTextUpdate(EventArgs e)
		{
			base.RaiseEvent(ToolStripComboBox.EventTextUpdate, e);
		}

		// Token: 0x06003C85 RID: 15493 RVA: 0x0010AF3C File Offset: 0x0010913C
		protected override void OnSubscribeControlEvents(Control control)
		{
			ComboBox comboBox = control as ComboBox;
			if (comboBox != null)
			{
				comboBox.DropDown += this.HandleDropDown;
				comboBox.DropDownClosed += this.HandleDropDownClosed;
				comboBox.DropDownStyleChanged += this.HandleDropDownStyleChanged;
				comboBox.SelectedIndexChanged += this.HandleSelectedIndexChanged;
				comboBox.SelectionChangeCommitted += this.HandleSelectionChangeCommitted;
				comboBox.TextUpdate += this.HandleTextUpdate;
			}
			base.OnSubscribeControlEvents(control);
		}

		// Token: 0x06003C86 RID: 15494 RVA: 0x0010AFC8 File Offset: 0x001091C8
		protected override void OnUnsubscribeControlEvents(Control control)
		{
			ComboBox comboBox = control as ComboBox;
			if (comboBox != null)
			{
				comboBox.DropDown -= this.HandleDropDown;
				comboBox.DropDownClosed -= this.HandleDropDownClosed;
				comboBox.DropDownStyleChanged -= this.HandleDropDownStyleChanged;
				comboBox.SelectedIndexChanged -= this.HandleSelectedIndexChanged;
				comboBox.SelectionChangeCommitted -= this.HandleSelectionChangeCommitted;
				comboBox.TextUpdate -= this.HandleTextUpdate;
			}
			base.OnUnsubscribeControlEvents(control);
		}

		// Token: 0x06003C87 RID: 15495 RVA: 0x0010B052 File Offset: 0x00109252
		private bool ShouldSerializeDropDownWidth()
		{
			return this.ComboBox.ShouldSerializeDropDownWidth();
		}

		// Token: 0x06003C88 RID: 15496 RVA: 0x0010B05F File Offset: 0x0010925F
		internal override bool ShouldSerializeFont()
		{
			return !object.Equals(this.Font, ToolStripManager.DefaultFont);
		}

		// Token: 0x06003C89 RID: 15497 RVA: 0x0010B074 File Offset: 0x00109274
		public override string ToString()
		{
			return base.ToString() + ", Items.Count: " + this.Items.Count.ToString(CultureInfo.CurrentCulture);
		}

		// Token: 0x0400239D RID: 9117
		internal static readonly object EventDropDown = new object();

		// Token: 0x0400239E RID: 9118
		internal static readonly object EventDropDownClosed = new object();

		// Token: 0x0400239F RID: 9119
		internal static readonly object EventDropDownStyleChanged = new object();

		// Token: 0x040023A0 RID: 9120
		internal static readonly object EventSelectedIndexChanged = new object();

		// Token: 0x040023A1 RID: 9121
		internal static readonly object EventSelectionChangeCommitted = new object();

		// Token: 0x040023A2 RID: 9122
		internal static readonly object EventTextUpdate = new object();

		// Token: 0x040023A3 RID: 9123
		private static readonly Padding dropDownPadding = new Padding(2);

		// Token: 0x040023A4 RID: 9124
		private static readonly Padding padding = new Padding(1, 0, 1, 0);

		// Token: 0x040023A5 RID: 9125
		private Padding scaledDropDownPadding = ToolStripComboBox.dropDownPadding;

		// Token: 0x040023A6 RID: 9126
		private Padding scaledPadding = ToolStripComboBox.padding;

		// Token: 0x02000730 RID: 1840
		[ComVisible(true)]
		internal class ToolStripComboBoxAccessibleObject : ToolStripItem.ToolStripItemAccessibleObject
		{
			// Token: 0x06006102 RID: 24834 RVA: 0x0018D7CD File Offset: 0x0018B9CD
			public ToolStripComboBoxAccessibleObject(ToolStripComboBox ownerItem) : base(ownerItem)
			{
				this.ownerItem = ownerItem;
			}

			// Token: 0x17001727 RID: 5927
			// (get) Token: 0x06006103 RID: 24835 RVA: 0x00179701 File Offset: 0x00177901
			public override string DefaultAction
			{
				get
				{
					return string.Empty;
				}
			}

			// Token: 0x06006104 RID: 24836 RVA: 0x0000704A File Offset: 0x0000524A
			public override void DoDefaultAction()
			{
			}

			// Token: 0x17001728 RID: 5928
			// (get) Token: 0x06006105 RID: 24837 RVA: 0x0018D7E0 File Offset: 0x0018B9E0
			public override AccessibleRole Role
			{
				get
				{
					AccessibleRole accessibleRole = base.Owner.AccessibleRole;
					if (accessibleRole != AccessibleRole.Default)
					{
						return accessibleRole;
					}
					return AccessibleRole.ComboBox;
				}
			}

			// Token: 0x06006106 RID: 24838 RVA: 0x0018D801 File Offset: 0x0018BA01
			internal override UnsafeNativeMethods.IRawElementProviderFragment FragmentNavigate(UnsafeNativeMethods.NavigateDirection direction)
			{
				if (direction == UnsafeNativeMethods.NavigateDirection.FirstChild || direction == UnsafeNativeMethods.NavigateDirection.LastChild)
				{
					return this.ownerItem.ComboBox.AccessibilityObject;
				}
				return base.FragmentNavigate(direction);
			}

			// Token: 0x17001729 RID: 5929
			// (get) Token: 0x06006107 RID: 24839 RVA: 0x0018D823 File Offset: 0x0018BA23
			internal override UnsafeNativeMethods.IRawElementProviderFragmentRoot FragmentRoot
			{
				get
				{
					return this.ownerItem.RootToolStrip.AccessibilityObject;
				}
			}

			// Token: 0x0400416F RID: 16751
			private ToolStripComboBox ownerItem;
		}

		// Token: 0x02000731 RID: 1841
		internal class ToolStripComboBoxControl : ComboBox
		{
			// Token: 0x06006108 RID: 24840 RVA: 0x0018D835 File Offset: 0x0018BA35
			public ToolStripComboBoxControl()
			{
				base.FlatStyle = FlatStyle.Popup;
				base.SetStyle(ControlStyles.ResizeRedraw | ControlStyles.OptimizedDoubleBuffer, true);
			}

			// Token: 0x1700172A RID: 5930
			// (get) Token: 0x06006109 RID: 24841 RVA: 0x0018D850 File Offset: 0x0018BA50
			// (set) Token: 0x0600610A RID: 24842 RVA: 0x0018D858 File Offset: 0x0018BA58
			public ToolStripComboBox Owner
			{
				get
				{
					return this.owner;
				}
				set
				{
					this.owner = value;
				}
			}

			// Token: 0x1700172B RID: 5931
			// (get) Token: 0x0600610B RID: 24843 RVA: 0x0018D864 File Offset: 0x0018BA64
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

			// Token: 0x0600610C RID: 24844 RVA: 0x0018D899 File Offset: 0x0018BA99
			protected override AccessibleObject CreateAccessibilityInstance()
			{
				if (AccessibilityImprovements.Level3)
				{
					return new ToolStripComboBox.ToolStripComboBoxControl.ToolStripComboBoxControlAccessibleObject(this);
				}
				return base.CreateAccessibilityInstance();
			}

			// Token: 0x0600610D RID: 24845 RVA: 0x0018D8AF File Offset: 0x0018BAAF
			internal override ComboBox.FlatComboAdapter CreateFlatComboAdapterInstance()
			{
				return new ToolStripComboBox.ToolStripComboBoxControl.ToolStripComboBoxFlatComboAdapter(this);
			}

			// Token: 0x0600610E RID: 24846 RVA: 0x0018D8B7 File Offset: 0x0018BAB7
			protected override bool IsInputKey(Keys keyData)
			{
				return ((keyData & Keys.Alt) == Keys.Alt && ((keyData & Keys.Down) == Keys.Down || (keyData & Keys.Up) == Keys.Up)) || base.IsInputKey(keyData);
			}

			// Token: 0x0600610F RID: 24847 RVA: 0x0018D8E0 File Offset: 0x0018BAE0
			protected override void OnDropDownClosed(EventArgs e)
			{
				base.OnDropDownClosed(e);
				base.Invalidate();
				base.Update();
			}

			// Token: 0x1700172C RID: 5932
			// (get) Token: 0x06006110 RID: 24848 RVA: 0x000A035F File Offset: 0x0009E55F
			internal override bool SupportsUiaProviders
			{
				get
				{
					return AccessibilityImprovements.Level3;
				}
			}

			// Token: 0x04004170 RID: 16752
			private ToolStripComboBox owner;

			// Token: 0x0200089D RID: 2205
			internal class ToolStripComboBoxFlatComboAdapter : ComboBox.FlatComboAdapter
			{
				// Token: 0x060070EB RID: 28907 RVA: 0x0019CC61 File Offset: 0x0019AE61
				public ToolStripComboBoxFlatComboAdapter(ComboBox comboBox) : base(comboBox, true)
				{
				}

				// Token: 0x060070EC RID: 28908 RVA: 0x0019CC6C File Offset: 0x0019AE6C
				private static bool UseBaseAdapter(ComboBox comboBox)
				{
					ToolStripComboBox.ToolStripComboBoxControl toolStripComboBoxControl = comboBox as ToolStripComboBox.ToolStripComboBoxControl;
					return toolStripComboBoxControl == null || !(toolStripComboBoxControl.Owner.Renderer is ToolStripProfessionalRenderer);
				}

				// Token: 0x060070ED RID: 28909 RVA: 0x0019CC98 File Offset: 0x0019AE98
				private static ProfessionalColorTable GetColorTable(ToolStripComboBox.ToolStripComboBoxControl toolStripComboBoxControl)
				{
					if (toolStripComboBoxControl != null)
					{
						return toolStripComboBoxControl.ColorTable;
					}
					return ProfessionalColors.ColorTable;
				}

				// Token: 0x060070EE RID: 28910 RVA: 0x0019CCA9 File Offset: 0x0019AEA9
				protected override Color GetOuterBorderColor(ComboBox comboBox)
				{
					if (ToolStripComboBox.ToolStripComboBoxControl.ToolStripComboBoxFlatComboAdapter.UseBaseAdapter(comboBox))
					{
						return base.GetOuterBorderColor(comboBox);
					}
					if (!comboBox.Enabled)
					{
						return ToolStripComboBox.ToolStripComboBoxControl.ToolStripComboBoxFlatComboAdapter.GetColorTable(comboBox as ToolStripComboBox.ToolStripComboBoxControl).ComboBoxBorder;
					}
					return SystemColors.Window;
				}

				// Token: 0x060070EF RID: 28911 RVA: 0x0019CCD9 File Offset: 0x0019AED9
				protected override Color GetPopupOuterBorderColor(ComboBox comboBox, bool focused)
				{
					if (ToolStripComboBox.ToolStripComboBoxControl.ToolStripComboBoxFlatComboAdapter.UseBaseAdapter(comboBox))
					{
						return base.GetPopupOuterBorderColor(comboBox, focused);
					}
					if (!comboBox.Enabled)
					{
						return SystemColors.ControlDark;
					}
					if (!focused)
					{
						return SystemColors.Window;
					}
					return ToolStripComboBox.ToolStripComboBoxControl.ToolStripComboBoxFlatComboAdapter.GetColorTable(comboBox as ToolStripComboBox.ToolStripComboBoxControl).ComboBoxBorder;
				}

				// Token: 0x060070F0 RID: 28912 RVA: 0x0019CD14 File Offset: 0x0019AF14
				protected override void DrawFlatComboDropDown(ComboBox comboBox, Graphics g, Rectangle dropDownRect)
				{
					if (ToolStripComboBox.ToolStripComboBoxControl.ToolStripComboBoxFlatComboAdapter.UseBaseAdapter(comboBox))
					{
						base.DrawFlatComboDropDown(comboBox, g, dropDownRect);
						return;
					}
					if (!comboBox.Enabled || !ToolStripManager.VisualStylesEnabled)
					{
						g.FillRectangle(SystemBrushes.Control, dropDownRect);
					}
					else
					{
						ToolStripComboBox.ToolStripComboBoxControl toolStripComboBoxControl = comboBox as ToolStripComboBox.ToolStripComboBoxControl;
						ProfessionalColorTable colorTable = ToolStripComboBox.ToolStripComboBoxControl.ToolStripComboBoxFlatComboAdapter.GetColorTable(toolStripComboBoxControl);
						if (!comboBox.DroppedDown)
						{
							bool flag = comboBox.ContainsFocus || comboBox.MouseIsOver;
							if (flag)
							{
								using (Brush brush = new LinearGradientBrush(dropDownRect, colorTable.ComboBoxButtonSelectedGradientBegin, colorTable.ComboBoxButtonSelectedGradientEnd, LinearGradientMode.Vertical))
								{
									g.FillRectangle(brush, dropDownRect);
									goto IL_11A;
								}
							}
							if (toolStripComboBoxControl.Owner.IsOnOverflow)
							{
								using (Brush brush2 = new SolidBrush(colorTable.ComboBoxButtonOnOverflow))
								{
									g.FillRectangle(brush2, dropDownRect);
									goto IL_11A;
								}
							}
							using (Brush brush3 = new LinearGradientBrush(dropDownRect, colorTable.ComboBoxButtonGradientBegin, colorTable.ComboBoxButtonGradientEnd, LinearGradientMode.Vertical))
							{
								g.FillRectangle(brush3, dropDownRect);
								goto IL_11A;
							}
						}
						using (Brush brush4 = new LinearGradientBrush(dropDownRect, colorTable.ComboBoxButtonPressedGradientBegin, colorTable.ComboBoxButtonPressedGradientEnd, LinearGradientMode.Vertical))
						{
							g.FillRectangle(brush4, dropDownRect);
						}
					}
					IL_11A:
					Brush brush5;
					if (comboBox.Enabled)
					{
						if (AccessibilityImprovements.Level2 && SystemInformation.HighContrast && (comboBox.ContainsFocus || comboBox.MouseIsOver) && ToolStripManager.VisualStylesEnabled)
						{
							brush5 = SystemBrushes.HighlightText;
						}
						else
						{
							brush5 = SystemBrushes.ControlText;
						}
					}
					else
					{
						brush5 = SystemBrushes.GrayText;
					}
					Point point = new Point(dropDownRect.Left + dropDownRect.Width / 2, dropDownRect.Top + dropDownRect.Height / 2);
					point.X += dropDownRect.Width % 2;
					g.FillPolygon(brush5, new Point[]
					{
						new Point(point.X - ComboBox.FlatComboAdapter.Offset2Pixels, point.Y - 1),
						new Point(point.X + ComboBox.FlatComboAdapter.Offset2Pixels + 1, point.Y - 1),
						new Point(point.X, point.Y + ComboBox.FlatComboAdapter.Offset2Pixels)
					});
				}
			}

			// Token: 0x0200089E RID: 2206
			internal class ToolStripComboBoxControlAccessibleObject : ComboBox.ComboBoxUiaProvider
			{
				// Token: 0x060070F1 RID: 28913 RVA: 0x0019CF68 File Offset: 0x0019B168
				public ToolStripComboBoxControlAccessibleObject(ToolStripComboBox.ToolStripComboBoxControl toolStripComboBoxControl) : base(toolStripComboBoxControl)
				{
					this.childAccessibleObject = new ComboBox.ChildAccessibleObject(toolStripComboBoxControl, toolStripComboBoxControl.Handle);
				}

				// Token: 0x060070F2 RID: 28914 RVA: 0x0019CF84 File Offset: 0x0019B184
				internal override UnsafeNativeMethods.IRawElementProviderFragment FragmentNavigate(UnsafeNativeMethods.NavigateDirection direction)
				{
					if (direction <= UnsafeNativeMethods.NavigateDirection.PreviousSibling)
					{
						ToolStripComboBox.ToolStripComboBoxControl toolStripComboBoxControl = base.Owner as ToolStripComboBox.ToolStripComboBoxControl;
						if (toolStripComboBoxControl != null)
						{
							return toolStripComboBoxControl.Owner.AccessibilityObject.FragmentNavigate(direction);
						}
					}
					return base.FragmentNavigate(direction);
				}

				// Token: 0x17001889 RID: 6281
				// (get) Token: 0x060070F3 RID: 28915 RVA: 0x0019CFC0 File Offset: 0x0019B1C0
				internal override UnsafeNativeMethods.IRawElementProviderFragmentRoot FragmentRoot
				{
					get
					{
						ToolStripComboBox.ToolStripComboBoxControl toolStripComboBoxControl = base.Owner as ToolStripComboBox.ToolStripComboBoxControl;
						if (toolStripComboBoxControl != null)
						{
							return toolStripComboBoxControl.Owner.Owner.AccessibilityObject;
						}
						return base.FragmentRoot;
					}
				}

				// Token: 0x060070F4 RID: 28916 RVA: 0x0019CFF3 File Offset: 0x0019B1F3
				internal override object GetPropertyValue(int propertyID)
				{
					if (propertyID == 30003)
					{
						return 50003;
					}
					if (propertyID != 30022)
					{
						return base.GetPropertyValue(propertyID);
					}
					return (this.State & AccessibleStates.Offscreen) == AccessibleStates.Offscreen;
				}

				// Token: 0x060070F5 RID: 28917 RVA: 0x0019D032 File Offset: 0x0019B232
				internal override bool IsPatternSupported(int patternId)
				{
					return patternId == 10005 || patternId == 10002 || base.IsPatternSupported(patternId);
				}

				// Token: 0x04004406 RID: 17414
				private ComboBox.ChildAccessibleObject childAccessibleObject;
			}
		}
	}
}
