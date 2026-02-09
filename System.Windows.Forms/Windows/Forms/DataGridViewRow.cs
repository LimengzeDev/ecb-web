using System;
using System.ComponentModel;
using System.Drawing;
using System.Globalization;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using System.Text;

namespace System.Windows.Forms
{
	// Token: 0x020001F7 RID: 503
	[TypeConverter(typeof(DataGridViewRowConverter))]
	public class DataGridViewRow : DataGridViewBand
	{
		// Token: 0x06001E80 RID: 7808 RVA: 0x00097C1F File Offset: 0x00095E1F
		public DataGridViewRow()
		{
			this.bandIsRow = true;
			base.MinimumThickness = 3;
			base.Thickness = Control.DefaultFont.Height + 9;
		}

		// Token: 0x1700072F RID: 1839
		// (get) Token: 0x06001E81 RID: 7809 RVA: 0x00097C48 File Offset: 0x00095E48
		[Browsable(false)]
		public AccessibleObject AccessibilityObject
		{
			get
			{
				AccessibleObject accessibleObject = (AccessibleObject)base.Properties.GetObject(DataGridViewRow.PropRowAccessibilityObject);
				if (accessibleObject == null)
				{
					accessibleObject = this.CreateAccessibilityInstance();
					base.Properties.SetObject(DataGridViewRow.PropRowAccessibilityObject, accessibleObject);
				}
				return accessibleObject;
			}
		}

		// Token: 0x17000730 RID: 1840
		// (get) Token: 0x06001E82 RID: 7810 RVA: 0x00097C87 File Offset: 0x00095E87
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		public DataGridViewCellCollection Cells
		{
			get
			{
				if (this.rowCells == null)
				{
					this.rowCells = this.CreateCellsInstance();
				}
				return this.rowCells;
			}
		}

		// Token: 0x17000731 RID: 1841
		// (get) Token: 0x06001E83 RID: 7811 RVA: 0x0008B56E File Offset: 0x0008976E
		// (set) Token: 0x06001E84 RID: 7812 RVA: 0x0008B576 File Offset: 0x00089776
		[DefaultValue(null)]
		[SRCategory("CatBehavior")]
		[SRDescription("DataGridView_RowContextMenuStripDescr")]
		public override ContextMenuStrip ContextMenuStrip
		{
			get
			{
				return base.ContextMenuStrip;
			}
			set
			{
				base.ContextMenuStrip = value;
			}
		}

		// Token: 0x17000732 RID: 1842
		// (get) Token: 0x06001E85 RID: 7813 RVA: 0x00097CA4 File Offset: 0x00095EA4
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Advanced)]
		public object DataBoundItem
		{
			get
			{
				if (base.DataGridView != null && base.DataGridView.DataConnection != null && base.Index > -1 && base.Index != base.DataGridView.NewRowIndex)
				{
					return base.DataGridView.DataConnection.CurrencyManager[base.Index];
				}
				return null;
			}
		}

		// Token: 0x17000733 RID: 1843
		// (get) Token: 0x06001E86 RID: 7814 RVA: 0x0008B5BC File Offset: 0x000897BC
		// (set) Token: 0x06001E87 RID: 7815 RVA: 0x00097CFF File Offset: 0x00095EFF
		[Browsable(true)]
		[NotifyParentProperty(true)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		[SRCategory("CatAppearance")]
		[SRDescription("DataGridView_RowDefaultCellStyleDescr")]
		public override DataGridViewCellStyle DefaultCellStyle
		{
			get
			{
				return base.DefaultCellStyle;
			}
			set
			{
				if (base.DataGridView != null && base.Index == -1)
				{
					throw new InvalidOperationException(SR.GetString("DataGridView_InvalidPropertySetOnSharedRow", new object[]
					{
						"DefaultCellStyle"
					}));
				}
				base.DefaultCellStyle = value;
			}
		}

		// Token: 0x17000734 RID: 1844
		// (get) Token: 0x06001E88 RID: 7816 RVA: 0x00097D37 File Offset: 0x00095F37
		[Browsable(false)]
		public override bool Displayed
		{
			get
			{
				if (base.DataGridView != null && base.Index == -1)
				{
					throw new InvalidOperationException(SR.GetString("DataGridView_InvalidPropertyGetOnSharedRow", new object[]
					{
						"Displayed"
					}));
				}
				return this.GetDisplayed(base.Index);
			}
		}

		// Token: 0x17000735 RID: 1845
		// (get) Token: 0x06001E89 RID: 7817 RVA: 0x0008B87B File Offset: 0x00089A7B
		// (set) Token: 0x06001E8A RID: 7818 RVA: 0x00097D74 File Offset: 0x00095F74
		[DefaultValue(0)]
		[NotifyParentProperty(true)]
		[SRCategory("CatAppearance")]
		[SRDescription("DataGridView_RowDividerHeightDescr")]
		public int DividerHeight
		{
			get
			{
				return base.DividerThickness;
			}
			set
			{
				if (base.DataGridView != null && base.Index == -1)
				{
					throw new InvalidOperationException(SR.GetString("DataGridView_InvalidPropertySetOnSharedRow", new object[]
					{
						"DividerHeight"
					}));
				}
				base.DividerThickness = value;
			}
		}

		// Token: 0x17000736 RID: 1846
		// (get) Token: 0x06001E8B RID: 7819 RVA: 0x00097DAC File Offset: 0x00095FAC
		// (set) Token: 0x06001E8C RID: 7820 RVA: 0x00097DBA File Offset: 0x00095FBA
		[DefaultValue("")]
		[NotifyParentProperty(true)]
		[SRCategory("CatAppearance")]
		[SRDescription("DataGridView_RowErrorTextDescr")]
		public string ErrorText
		{
			get
			{
				return this.GetErrorText(base.Index);
			}
			set
			{
				this.ErrorTextInternal = value;
			}
		}

		// Token: 0x17000737 RID: 1847
		// (get) Token: 0x06001E8D RID: 7821 RVA: 0x00097DC4 File Offset: 0x00095FC4
		// (set) Token: 0x06001E8E RID: 7822 RVA: 0x00097DF4 File Offset: 0x00095FF4
		private string ErrorTextInternal
		{
			get
			{
				object @object = base.Properties.GetObject(DataGridViewRow.PropRowErrorText);
				if (@object != null)
				{
					return (string)@object;
				}
				return string.Empty;
			}
			set
			{
				string errorTextInternal = this.ErrorTextInternal;
				if (!string.IsNullOrEmpty(value) || base.Properties.ContainsObject(DataGridViewRow.PropRowErrorText))
				{
					base.Properties.SetObject(DataGridViewRow.PropRowErrorText, value);
				}
				if (base.DataGridView != null && !errorTextInternal.Equals(this.ErrorTextInternal))
				{
					base.DataGridView.OnRowErrorTextChanged(this);
				}
			}
		}

		// Token: 0x17000738 RID: 1848
		// (get) Token: 0x06001E8F RID: 7823 RVA: 0x00097E55 File Offset: 0x00096055
		// (set) Token: 0x06001E90 RID: 7824 RVA: 0x00097E92 File Offset: 0x00096092
		[Browsable(false)]
		public override bool Frozen
		{
			get
			{
				if (base.DataGridView != null && base.Index == -1)
				{
					throw new InvalidOperationException(SR.GetString("DataGridView_InvalidPropertyGetOnSharedRow", new object[]
					{
						"Frozen"
					}));
				}
				return this.GetFrozen(base.Index);
			}
			set
			{
				if (base.DataGridView != null && base.Index == -1)
				{
					throw new InvalidOperationException(SR.GetString("DataGridView_InvalidPropertySetOnSharedRow", new object[]
					{
						"Frozen"
					}));
				}
				base.Frozen = value;
			}
		}

		// Token: 0x17000739 RID: 1849
		// (get) Token: 0x06001E91 RID: 7825 RVA: 0x00097ECA File Offset: 0x000960CA
		internal bool HasErrorText
		{
			get
			{
				return base.Properties.ContainsObject(DataGridViewRow.PropRowErrorText) && base.Properties.GetObject(DataGridViewRow.PropRowErrorText) != null;
			}
		}

		// Token: 0x1700073A RID: 1850
		// (get) Token: 0x06001E92 RID: 7826 RVA: 0x00097EF3 File Offset: 0x000960F3
		// (set) Token: 0x06001E93 RID: 7827 RVA: 0x0008B992 File Offset: 0x00089B92
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public DataGridViewRowHeaderCell HeaderCell
		{
			get
			{
				return (DataGridViewRowHeaderCell)base.HeaderCellCore;
			}
			set
			{
				base.HeaderCellCore = value;
			}
		}

		// Token: 0x1700073B RID: 1851
		// (get) Token: 0x06001E94 RID: 7828 RVA: 0x0008BFE7 File Offset: 0x0008A1E7
		// (set) Token: 0x06001E95 RID: 7829 RVA: 0x00097F00 File Offset: 0x00096100
		[DefaultValue(22)]
		[NotifyParentProperty(true)]
		[SRCategory("CatAppearance")]
		[SRDescription("DataGridView_RowHeightDescr")]
		public int Height
		{
			get
			{
				return base.Thickness;
			}
			set
			{
				if (base.DataGridView != null && base.Index == -1)
				{
					throw new InvalidOperationException(SR.GetString("DataGridView_InvalidPropertySetOnSharedRow", new object[]
					{
						"Height"
					}));
				}
				base.Thickness = value;
			}
		}

		// Token: 0x1700073C RID: 1852
		// (get) Token: 0x06001E96 RID: 7830 RVA: 0x00097F38 File Offset: 0x00096138
		public override DataGridViewCellStyle InheritedStyle
		{
			get
			{
				if (base.Index == -1)
				{
					throw new InvalidOperationException(SR.GetString("DataGridView_InvalidPropertyGetOnSharedRow", new object[]
					{
						"InheritedStyle"
					}));
				}
				DataGridViewCellStyle dataGridViewCellStyle = new DataGridViewCellStyle();
				this.BuildInheritedRowStyle(base.Index, dataGridViewCellStyle);
				return dataGridViewCellStyle;
			}
		}

		// Token: 0x1700073D RID: 1853
		// (get) Token: 0x06001E97 RID: 7831 RVA: 0x00097F80 File Offset: 0x00096180
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public bool IsNewRow
		{
			get
			{
				return base.DataGridView != null && base.DataGridView.NewRowIndex == base.Index;
			}
		}

		// Token: 0x1700073E RID: 1854
		// (get) Token: 0x06001E98 RID: 7832 RVA: 0x0008BD03 File Offset: 0x00089F03
		// (set) Token: 0x06001E99 RID: 7833 RVA: 0x00097F9F File Offset: 0x0009619F
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public int MinimumHeight
		{
			get
			{
				return base.MinimumThickness;
			}
			set
			{
				if (base.DataGridView != null && base.Index == -1)
				{
					throw new InvalidOperationException(SR.GetString("DataGridView_InvalidPropertySetOnSharedRow", new object[]
					{
						"MinimumHeight"
					}));
				}
				base.MinimumThickness = value;
			}
		}

		// Token: 0x1700073F RID: 1855
		// (get) Token: 0x06001E9A RID: 7834 RVA: 0x00097FD7 File Offset: 0x000961D7
		// (set) Token: 0x06001E9B RID: 7835 RVA: 0x00098014 File Offset: 0x00096214
		[Browsable(true)]
		[DefaultValue(false)]
		[NotifyParentProperty(true)]
		[SRCategory("CatBehavior")]
		[SRDescription("DataGridView_RowReadOnlyDescr")]
		public override bool ReadOnly
		{
			get
			{
				if (base.DataGridView != null && base.Index == -1)
				{
					throw new InvalidOperationException(SR.GetString("DataGridView_InvalidPropertyGetOnSharedRow", new object[]
					{
						"ReadOnly"
					}));
				}
				return this.GetReadOnly(base.Index);
			}
			set
			{
				base.ReadOnly = value;
			}
		}

		// Token: 0x17000740 RID: 1856
		// (get) Token: 0x06001E9C RID: 7836 RVA: 0x0009801D File Offset: 0x0009621D
		// (set) Token: 0x06001E9D RID: 7837 RVA: 0x0008BE11 File Offset: 0x0008A011
		[NotifyParentProperty(true)]
		[SRCategory("CatBehavior")]
		[SRDescription("DataGridView_RowResizableDescr")]
		public override DataGridViewTriState Resizable
		{
			get
			{
				if (base.DataGridView != null && base.Index == -1)
				{
					throw new InvalidOperationException(SR.GetString("DataGridView_InvalidPropertyGetOnSharedRow", new object[]
					{
						"Resizable"
					}));
				}
				return this.GetResizable(base.Index);
			}
			set
			{
				base.Resizable = value;
			}
		}

		// Token: 0x17000741 RID: 1857
		// (get) Token: 0x06001E9E RID: 7838 RVA: 0x0009805A File Offset: 0x0009625A
		// (set) Token: 0x06001E9F RID: 7839 RVA: 0x00098097 File Offset: 0x00096297
		public override bool Selected
		{
			get
			{
				if (base.DataGridView != null && base.Index == -1)
				{
					throw new InvalidOperationException(SR.GetString("DataGridView_InvalidPropertyGetOnSharedRow", new object[]
					{
						"Selected"
					}));
				}
				return this.GetSelected(base.Index);
			}
			set
			{
				base.Selected = value;
			}
		}

		// Token: 0x17000742 RID: 1858
		// (get) Token: 0x06001EA0 RID: 7840 RVA: 0x000980A0 File Offset: 0x000962A0
		public override DataGridViewElementStates State
		{
			get
			{
				if (base.DataGridView != null && base.Index == -1)
				{
					throw new InvalidOperationException(SR.GetString("DataGridView_InvalidPropertyGetOnSharedRow", new object[]
					{
						"State"
					}));
				}
				return this.GetState(base.Index);
			}
		}

		// Token: 0x17000743 RID: 1859
		// (get) Token: 0x06001EA1 RID: 7841 RVA: 0x000980DD File Offset: 0x000962DD
		// (set) Token: 0x06001EA2 RID: 7842 RVA: 0x0009811A File Offset: 0x0009631A
		[Browsable(false)]
		public override bool Visible
		{
			get
			{
				if (base.DataGridView != null && base.Index == -1)
				{
					throw new InvalidOperationException(SR.GetString("DataGridView_InvalidPropertyGetOnSharedRow", new object[]
					{
						"Visible"
					}));
				}
				return this.GetVisible(base.Index);
			}
			set
			{
				if (base.DataGridView != null && base.Index == -1)
				{
					throw new InvalidOperationException(SR.GetString("DataGridView_InvalidPropertySetOnSharedRow", new object[]
					{
						"Visible"
					}));
				}
				base.Visible = value;
			}
		}

		// Token: 0x06001EA3 RID: 7843 RVA: 0x00098154 File Offset: 0x00096354
		[EditorBrowsable(EditorBrowsableState.Advanced)]
		public virtual DataGridViewAdvancedBorderStyle AdjustRowHeaderBorderStyle(DataGridViewAdvancedBorderStyle dataGridViewAdvancedBorderStyleInput, DataGridViewAdvancedBorderStyle dataGridViewAdvancedBorderStylePlaceholder, bool singleVerticalBorderAdded, bool singleHorizontalBorderAdded, bool isFirstDisplayedRow, bool isLastVisibleRow)
		{
			if (base.DataGridView != null && base.DataGridView.ApplyVisualStylesToHeaderCells)
			{
				switch (dataGridViewAdvancedBorderStyleInput.All)
				{
				case DataGridViewAdvancedCellBorderStyle.Single:
					if (isFirstDisplayedRow && !base.DataGridView.ColumnHeadersVisible)
					{
						dataGridViewAdvancedBorderStylePlaceholder.TopInternal = DataGridViewAdvancedCellBorderStyle.Single;
					}
					else
					{
						dataGridViewAdvancedBorderStylePlaceholder.TopInternal = DataGridViewAdvancedCellBorderStyle.None;
					}
					dataGridViewAdvancedBorderStylePlaceholder.LeftInternal = DataGridViewAdvancedCellBorderStyle.Single;
					dataGridViewAdvancedBorderStylePlaceholder.RightInternal = DataGridViewAdvancedCellBorderStyle.Single;
					dataGridViewAdvancedBorderStylePlaceholder.BottomInternal = DataGridViewAdvancedCellBorderStyle.None;
					return dataGridViewAdvancedBorderStylePlaceholder;
				case DataGridViewAdvancedCellBorderStyle.Inset:
					if (isFirstDisplayedRow && !base.DataGridView.ColumnHeadersVisible)
					{
						dataGridViewAdvancedBorderStylePlaceholder.TopInternal = DataGridViewAdvancedCellBorderStyle.Inset;
					}
					else
					{
						dataGridViewAdvancedBorderStylePlaceholder.TopInternal = DataGridViewAdvancedCellBorderStyle.None;
					}
					dataGridViewAdvancedBorderStylePlaceholder.LeftInternal = DataGridViewAdvancedCellBorderStyle.Inset;
					dataGridViewAdvancedBorderStylePlaceholder.RightInternal = DataGridViewAdvancedCellBorderStyle.Inset;
					dataGridViewAdvancedBorderStylePlaceholder.BottomInternal = DataGridViewAdvancedCellBorderStyle.None;
					return dataGridViewAdvancedBorderStylePlaceholder;
				case DataGridViewAdvancedCellBorderStyle.InsetDouble:
					if (isFirstDisplayedRow && !base.DataGridView.ColumnHeadersVisible)
					{
						dataGridViewAdvancedBorderStylePlaceholder.TopInternal = DataGridViewAdvancedCellBorderStyle.InsetDouble;
					}
					else
					{
						dataGridViewAdvancedBorderStylePlaceholder.TopInternal = DataGridViewAdvancedCellBorderStyle.None;
					}
					if (base.DataGridView != null && base.DataGridView.RightToLeftInternal)
					{
						dataGridViewAdvancedBorderStylePlaceholder.LeftInternal = DataGridViewAdvancedCellBorderStyle.Inset;
					}
					else
					{
						dataGridViewAdvancedBorderStylePlaceholder.LeftInternal = DataGridViewAdvancedCellBorderStyle.InsetDouble;
					}
					dataGridViewAdvancedBorderStylePlaceholder.RightInternal = DataGridViewAdvancedCellBorderStyle.Inset;
					dataGridViewAdvancedBorderStylePlaceholder.BottomInternal = DataGridViewAdvancedCellBorderStyle.None;
					return dataGridViewAdvancedBorderStylePlaceholder;
				case DataGridViewAdvancedCellBorderStyle.Outset:
					if (isFirstDisplayedRow && !base.DataGridView.ColumnHeadersVisible)
					{
						dataGridViewAdvancedBorderStylePlaceholder.TopInternal = DataGridViewAdvancedCellBorderStyle.Outset;
					}
					else
					{
						dataGridViewAdvancedBorderStylePlaceholder.TopInternal = DataGridViewAdvancedCellBorderStyle.None;
					}
					dataGridViewAdvancedBorderStylePlaceholder.LeftInternal = DataGridViewAdvancedCellBorderStyle.Outset;
					dataGridViewAdvancedBorderStylePlaceholder.RightInternal = DataGridViewAdvancedCellBorderStyle.Outset;
					dataGridViewAdvancedBorderStylePlaceholder.BottomInternal = DataGridViewAdvancedCellBorderStyle.None;
					return dataGridViewAdvancedBorderStylePlaceholder;
				case DataGridViewAdvancedCellBorderStyle.OutsetDouble:
					if (isFirstDisplayedRow && !base.DataGridView.ColumnHeadersVisible)
					{
						dataGridViewAdvancedBorderStylePlaceholder.TopInternal = DataGridViewAdvancedCellBorderStyle.OutsetDouble;
					}
					else
					{
						dataGridViewAdvancedBorderStylePlaceholder.TopInternal = DataGridViewAdvancedCellBorderStyle.None;
					}
					if (base.DataGridView != null && base.DataGridView.RightToLeftInternal)
					{
						dataGridViewAdvancedBorderStylePlaceholder.LeftInternal = DataGridViewAdvancedCellBorderStyle.Outset;
					}
					else
					{
						dataGridViewAdvancedBorderStylePlaceholder.LeftInternal = DataGridViewAdvancedCellBorderStyle.OutsetDouble;
					}
					dataGridViewAdvancedBorderStylePlaceholder.RightInternal = DataGridViewAdvancedCellBorderStyle.Outset;
					dataGridViewAdvancedBorderStylePlaceholder.BottomInternal = DataGridViewAdvancedCellBorderStyle.None;
					return dataGridViewAdvancedBorderStylePlaceholder;
				case DataGridViewAdvancedCellBorderStyle.OutsetPartial:
					if (isFirstDisplayedRow && !base.DataGridView.ColumnHeadersVisible)
					{
						dataGridViewAdvancedBorderStylePlaceholder.TopInternal = DataGridViewAdvancedCellBorderStyle.OutsetDouble;
					}
					else
					{
						dataGridViewAdvancedBorderStylePlaceholder.TopInternal = DataGridViewAdvancedCellBorderStyle.None;
					}
					if (base.DataGridView != null && base.DataGridView.RightToLeftInternal)
					{
						dataGridViewAdvancedBorderStylePlaceholder.LeftInternal = DataGridViewAdvancedCellBorderStyle.Outset;
					}
					else
					{
						dataGridViewAdvancedBorderStylePlaceholder.LeftInternal = DataGridViewAdvancedCellBorderStyle.OutsetDouble;
					}
					dataGridViewAdvancedBorderStylePlaceholder.RightInternal = DataGridViewAdvancedCellBorderStyle.Outset;
					dataGridViewAdvancedBorderStylePlaceholder.BottomInternal = DataGridViewAdvancedCellBorderStyle.None;
					return dataGridViewAdvancedBorderStylePlaceholder;
				}
			}
			else
			{
				switch (dataGridViewAdvancedBorderStyleInput.All)
				{
				case DataGridViewAdvancedCellBorderStyle.Single:
					if (!isFirstDisplayedRow || base.DataGridView.ColumnHeadersVisible)
					{
						dataGridViewAdvancedBorderStylePlaceholder.LeftInternal = DataGridViewAdvancedCellBorderStyle.Single;
						dataGridViewAdvancedBorderStylePlaceholder.TopInternal = DataGridViewAdvancedCellBorderStyle.None;
						dataGridViewAdvancedBorderStylePlaceholder.BottomInternal = DataGridViewAdvancedCellBorderStyle.Single;
						dataGridViewAdvancedBorderStylePlaceholder.RightInternal = DataGridViewAdvancedCellBorderStyle.Single;
						return dataGridViewAdvancedBorderStylePlaceholder;
					}
					break;
				case DataGridViewAdvancedCellBorderStyle.Inset:
					if (isFirstDisplayedRow && singleHorizontalBorderAdded)
					{
						dataGridViewAdvancedBorderStylePlaceholder.LeftInternal = DataGridViewAdvancedCellBorderStyle.Inset;
						dataGridViewAdvancedBorderStylePlaceholder.TopInternal = DataGridViewAdvancedCellBorderStyle.InsetDouble;
						dataGridViewAdvancedBorderStylePlaceholder.BottomInternal = DataGridViewAdvancedCellBorderStyle.Inset;
						dataGridViewAdvancedBorderStylePlaceholder.RightInternal = DataGridViewAdvancedCellBorderStyle.Inset;
						return dataGridViewAdvancedBorderStylePlaceholder;
					}
					break;
				case DataGridViewAdvancedCellBorderStyle.InsetDouble:
					if (base.DataGridView != null && base.DataGridView.RightToLeftInternal)
					{
						dataGridViewAdvancedBorderStylePlaceholder.LeftInternal = DataGridViewAdvancedCellBorderStyle.Inset;
						dataGridViewAdvancedBorderStylePlaceholder.RightInternal = DataGridViewAdvancedCellBorderStyle.InsetDouble;
					}
					else
					{
						dataGridViewAdvancedBorderStylePlaceholder.LeftInternal = DataGridViewAdvancedCellBorderStyle.InsetDouble;
						dataGridViewAdvancedBorderStylePlaceholder.RightInternal = DataGridViewAdvancedCellBorderStyle.Inset;
					}
					if (isFirstDisplayedRow)
					{
						dataGridViewAdvancedBorderStylePlaceholder.TopInternal = (base.DataGridView.ColumnHeadersVisible ? DataGridViewAdvancedCellBorderStyle.Inset : DataGridViewAdvancedCellBorderStyle.InsetDouble);
					}
					else
					{
						dataGridViewAdvancedBorderStylePlaceholder.TopInternal = DataGridViewAdvancedCellBorderStyle.Inset;
					}
					dataGridViewAdvancedBorderStylePlaceholder.BottomInternal = DataGridViewAdvancedCellBorderStyle.Inset;
					return dataGridViewAdvancedBorderStylePlaceholder;
				case DataGridViewAdvancedCellBorderStyle.Outset:
					if (isFirstDisplayedRow && singleHorizontalBorderAdded)
					{
						dataGridViewAdvancedBorderStylePlaceholder.LeftInternal = DataGridViewAdvancedCellBorderStyle.Outset;
						dataGridViewAdvancedBorderStylePlaceholder.TopInternal = DataGridViewAdvancedCellBorderStyle.OutsetDouble;
						dataGridViewAdvancedBorderStylePlaceholder.BottomInternal = DataGridViewAdvancedCellBorderStyle.Outset;
						dataGridViewAdvancedBorderStylePlaceholder.RightInternal = DataGridViewAdvancedCellBorderStyle.Outset;
						return dataGridViewAdvancedBorderStylePlaceholder;
					}
					break;
				case DataGridViewAdvancedCellBorderStyle.OutsetDouble:
					if (base.DataGridView != null && base.DataGridView.RightToLeftInternal)
					{
						dataGridViewAdvancedBorderStylePlaceholder.LeftInternal = DataGridViewAdvancedCellBorderStyle.Outset;
						dataGridViewAdvancedBorderStylePlaceholder.RightInternal = DataGridViewAdvancedCellBorderStyle.OutsetDouble;
					}
					else
					{
						dataGridViewAdvancedBorderStylePlaceholder.LeftInternal = DataGridViewAdvancedCellBorderStyle.OutsetDouble;
						dataGridViewAdvancedBorderStylePlaceholder.RightInternal = DataGridViewAdvancedCellBorderStyle.Outset;
					}
					if (isFirstDisplayedRow)
					{
						dataGridViewAdvancedBorderStylePlaceholder.TopInternal = (base.DataGridView.ColumnHeadersVisible ? DataGridViewAdvancedCellBorderStyle.Outset : DataGridViewAdvancedCellBorderStyle.OutsetDouble);
					}
					else
					{
						dataGridViewAdvancedBorderStylePlaceholder.TopInternal = DataGridViewAdvancedCellBorderStyle.Outset;
					}
					dataGridViewAdvancedBorderStylePlaceholder.BottomInternal = DataGridViewAdvancedCellBorderStyle.Outset;
					return dataGridViewAdvancedBorderStylePlaceholder;
				case DataGridViewAdvancedCellBorderStyle.OutsetPartial:
					if (base.DataGridView != null && base.DataGridView.RightToLeftInternal)
					{
						dataGridViewAdvancedBorderStylePlaceholder.LeftInternal = DataGridViewAdvancedCellBorderStyle.Outset;
						dataGridViewAdvancedBorderStylePlaceholder.RightInternal = DataGridViewAdvancedCellBorderStyle.OutsetDouble;
					}
					else
					{
						dataGridViewAdvancedBorderStylePlaceholder.LeftInternal = DataGridViewAdvancedCellBorderStyle.OutsetDouble;
						dataGridViewAdvancedBorderStylePlaceholder.RightInternal = DataGridViewAdvancedCellBorderStyle.Outset;
					}
					if (isFirstDisplayedRow)
					{
						dataGridViewAdvancedBorderStylePlaceholder.TopInternal = (base.DataGridView.ColumnHeadersVisible ? DataGridViewAdvancedCellBorderStyle.Outset : DataGridViewAdvancedCellBorderStyle.OutsetDouble);
					}
					else
					{
						dataGridViewAdvancedBorderStylePlaceholder.TopInternal = DataGridViewAdvancedCellBorderStyle.OutsetPartial;
					}
					dataGridViewAdvancedBorderStylePlaceholder.BottomInternal = (isLastVisibleRow ? DataGridViewAdvancedCellBorderStyle.Outset : DataGridViewAdvancedCellBorderStyle.OutsetPartial);
					return dataGridViewAdvancedBorderStylePlaceholder;
				}
			}
			return dataGridViewAdvancedBorderStyleInput;
		}

		// Token: 0x06001EA4 RID: 7844 RVA: 0x00098528 File Offset: 0x00096728
		private void BuildInheritedRowHeaderCellStyle(DataGridViewCellStyle inheritedCellStyle)
		{
			DataGridViewCellStyle dataGridViewCellStyle = null;
			if (this.HeaderCell.HasStyle)
			{
				dataGridViewCellStyle = this.HeaderCell.Style;
			}
			DataGridViewCellStyle rowHeadersDefaultCellStyle = base.DataGridView.RowHeadersDefaultCellStyle;
			DataGridViewCellStyle defaultCellStyle = base.DataGridView.DefaultCellStyle;
			if (dataGridViewCellStyle != null && !dataGridViewCellStyle.BackColor.IsEmpty)
			{
				inheritedCellStyle.BackColor = dataGridViewCellStyle.BackColor;
			}
			else if (!rowHeadersDefaultCellStyle.BackColor.IsEmpty)
			{
				inheritedCellStyle.BackColor = rowHeadersDefaultCellStyle.BackColor;
			}
			else
			{
				inheritedCellStyle.BackColor = defaultCellStyle.BackColor;
			}
			if (dataGridViewCellStyle != null && !dataGridViewCellStyle.ForeColor.IsEmpty)
			{
				inheritedCellStyle.ForeColor = dataGridViewCellStyle.ForeColor;
			}
			else if (!rowHeadersDefaultCellStyle.ForeColor.IsEmpty)
			{
				inheritedCellStyle.ForeColor = rowHeadersDefaultCellStyle.ForeColor;
			}
			else
			{
				inheritedCellStyle.ForeColor = defaultCellStyle.ForeColor;
			}
			if (dataGridViewCellStyle != null && !dataGridViewCellStyle.SelectionBackColor.IsEmpty)
			{
				inheritedCellStyle.SelectionBackColor = dataGridViewCellStyle.SelectionBackColor;
			}
			else if (!rowHeadersDefaultCellStyle.SelectionBackColor.IsEmpty)
			{
				inheritedCellStyle.SelectionBackColor = rowHeadersDefaultCellStyle.SelectionBackColor;
			}
			else
			{
				inheritedCellStyle.SelectionBackColor = defaultCellStyle.SelectionBackColor;
			}
			if (dataGridViewCellStyle != null && !dataGridViewCellStyle.SelectionForeColor.IsEmpty)
			{
				inheritedCellStyle.SelectionForeColor = dataGridViewCellStyle.SelectionForeColor;
			}
			else if (!rowHeadersDefaultCellStyle.SelectionForeColor.IsEmpty)
			{
				inheritedCellStyle.SelectionForeColor = rowHeadersDefaultCellStyle.SelectionForeColor;
			}
			else
			{
				inheritedCellStyle.SelectionForeColor = defaultCellStyle.SelectionForeColor;
			}
			if (dataGridViewCellStyle != null && dataGridViewCellStyle.Font != null)
			{
				inheritedCellStyle.Font = dataGridViewCellStyle.Font;
			}
			else if (rowHeadersDefaultCellStyle.Font != null)
			{
				inheritedCellStyle.Font = rowHeadersDefaultCellStyle.Font;
			}
			else
			{
				inheritedCellStyle.Font = defaultCellStyle.Font;
			}
			if (dataGridViewCellStyle != null && !dataGridViewCellStyle.IsNullValueDefault)
			{
				inheritedCellStyle.NullValue = dataGridViewCellStyle.NullValue;
			}
			else if (!rowHeadersDefaultCellStyle.IsNullValueDefault)
			{
				inheritedCellStyle.NullValue = rowHeadersDefaultCellStyle.NullValue;
			}
			else
			{
				inheritedCellStyle.NullValue = defaultCellStyle.NullValue;
			}
			if (dataGridViewCellStyle != null && !dataGridViewCellStyle.IsDataSourceNullValueDefault)
			{
				inheritedCellStyle.DataSourceNullValue = dataGridViewCellStyle.DataSourceNullValue;
			}
			else if (!rowHeadersDefaultCellStyle.IsDataSourceNullValueDefault)
			{
				inheritedCellStyle.DataSourceNullValue = rowHeadersDefaultCellStyle.DataSourceNullValue;
			}
			else
			{
				inheritedCellStyle.DataSourceNullValue = defaultCellStyle.DataSourceNullValue;
			}
			if (dataGridViewCellStyle != null && dataGridViewCellStyle.Format.Length != 0)
			{
				inheritedCellStyle.Format = dataGridViewCellStyle.Format;
			}
			else if (rowHeadersDefaultCellStyle.Format.Length != 0)
			{
				inheritedCellStyle.Format = rowHeadersDefaultCellStyle.Format;
			}
			else
			{
				inheritedCellStyle.Format = defaultCellStyle.Format;
			}
			if (dataGridViewCellStyle != null && !dataGridViewCellStyle.IsFormatProviderDefault)
			{
				inheritedCellStyle.FormatProvider = dataGridViewCellStyle.FormatProvider;
			}
			else if (!rowHeadersDefaultCellStyle.IsFormatProviderDefault)
			{
				inheritedCellStyle.FormatProvider = rowHeadersDefaultCellStyle.FormatProvider;
			}
			else
			{
				inheritedCellStyle.FormatProvider = defaultCellStyle.FormatProvider;
			}
			if (dataGridViewCellStyle != null && dataGridViewCellStyle.Alignment != DataGridViewContentAlignment.NotSet)
			{
				inheritedCellStyle.AlignmentInternal = dataGridViewCellStyle.Alignment;
			}
			else if (rowHeadersDefaultCellStyle != null && rowHeadersDefaultCellStyle.Alignment != DataGridViewContentAlignment.NotSet)
			{
				inheritedCellStyle.AlignmentInternal = rowHeadersDefaultCellStyle.Alignment;
			}
			else
			{
				inheritedCellStyle.AlignmentInternal = defaultCellStyle.Alignment;
			}
			if (dataGridViewCellStyle != null && dataGridViewCellStyle.WrapMode != DataGridViewTriState.NotSet)
			{
				inheritedCellStyle.WrapModeInternal = dataGridViewCellStyle.WrapMode;
			}
			else if (rowHeadersDefaultCellStyle != null && rowHeadersDefaultCellStyle.WrapMode != DataGridViewTriState.NotSet)
			{
				inheritedCellStyle.WrapModeInternal = rowHeadersDefaultCellStyle.WrapMode;
			}
			else
			{
				inheritedCellStyle.WrapModeInternal = defaultCellStyle.WrapMode;
			}
			if (dataGridViewCellStyle != null && dataGridViewCellStyle.Tag != null)
			{
				inheritedCellStyle.Tag = dataGridViewCellStyle.Tag;
			}
			else if (rowHeadersDefaultCellStyle.Tag != null)
			{
				inheritedCellStyle.Tag = rowHeadersDefaultCellStyle.Tag;
			}
			else
			{
				inheritedCellStyle.Tag = defaultCellStyle.Tag;
			}
			if (dataGridViewCellStyle != null && dataGridViewCellStyle.Padding != Padding.Empty)
			{
				inheritedCellStyle.PaddingInternal = dataGridViewCellStyle.Padding;
				return;
			}
			if (rowHeadersDefaultCellStyle.Padding != Padding.Empty)
			{
				inheritedCellStyle.PaddingInternal = rowHeadersDefaultCellStyle.Padding;
				return;
			}
			inheritedCellStyle.PaddingInternal = defaultCellStyle.Padding;
		}

		// Token: 0x06001EA5 RID: 7845 RVA: 0x000988CC File Offset: 0x00096ACC
		private void BuildInheritedRowStyle(int rowIndex, DataGridViewCellStyle inheritedRowStyle)
		{
			DataGridViewCellStyle dataGridViewCellStyle = null;
			if (base.HasDefaultCellStyle)
			{
				dataGridViewCellStyle = this.DefaultCellStyle;
			}
			DataGridViewCellStyle defaultCellStyle = base.DataGridView.DefaultCellStyle;
			DataGridViewCellStyle rowsDefaultCellStyle = base.DataGridView.RowsDefaultCellStyle;
			DataGridViewCellStyle alternatingRowsDefaultCellStyle = base.DataGridView.AlternatingRowsDefaultCellStyle;
			if (dataGridViewCellStyle != null && !dataGridViewCellStyle.BackColor.IsEmpty)
			{
				inheritedRowStyle.BackColor = dataGridViewCellStyle.BackColor;
			}
			else if (!rowsDefaultCellStyle.BackColor.IsEmpty && (rowIndex % 2 == 0 || alternatingRowsDefaultCellStyle.BackColor.IsEmpty))
			{
				inheritedRowStyle.BackColor = rowsDefaultCellStyle.BackColor;
			}
			else if (rowIndex % 2 == 1 && !alternatingRowsDefaultCellStyle.BackColor.IsEmpty)
			{
				inheritedRowStyle.BackColor = alternatingRowsDefaultCellStyle.BackColor;
			}
			else
			{
				inheritedRowStyle.BackColor = defaultCellStyle.BackColor;
			}
			if (dataGridViewCellStyle != null && !dataGridViewCellStyle.ForeColor.IsEmpty)
			{
				inheritedRowStyle.ForeColor = dataGridViewCellStyle.ForeColor;
			}
			else if (!rowsDefaultCellStyle.ForeColor.IsEmpty && (rowIndex % 2 == 0 || alternatingRowsDefaultCellStyle.ForeColor.IsEmpty))
			{
				inheritedRowStyle.ForeColor = rowsDefaultCellStyle.ForeColor;
			}
			else if (rowIndex % 2 == 1 && !alternatingRowsDefaultCellStyle.ForeColor.IsEmpty)
			{
				inheritedRowStyle.ForeColor = alternatingRowsDefaultCellStyle.ForeColor;
			}
			else
			{
				inheritedRowStyle.ForeColor = defaultCellStyle.ForeColor;
			}
			if (dataGridViewCellStyle != null && !dataGridViewCellStyle.SelectionBackColor.IsEmpty)
			{
				inheritedRowStyle.SelectionBackColor = dataGridViewCellStyle.SelectionBackColor;
			}
			else if (!rowsDefaultCellStyle.SelectionBackColor.IsEmpty && (rowIndex % 2 == 0 || alternatingRowsDefaultCellStyle.SelectionBackColor.IsEmpty))
			{
				inheritedRowStyle.SelectionBackColor = rowsDefaultCellStyle.SelectionBackColor;
			}
			else if (rowIndex % 2 == 1 && !alternatingRowsDefaultCellStyle.SelectionBackColor.IsEmpty)
			{
				inheritedRowStyle.SelectionBackColor = alternatingRowsDefaultCellStyle.SelectionBackColor;
			}
			else
			{
				inheritedRowStyle.SelectionBackColor = defaultCellStyle.SelectionBackColor;
			}
			if (dataGridViewCellStyle != null && !dataGridViewCellStyle.SelectionForeColor.IsEmpty)
			{
				inheritedRowStyle.SelectionForeColor = dataGridViewCellStyle.SelectionForeColor;
			}
			else if (!rowsDefaultCellStyle.SelectionForeColor.IsEmpty && (rowIndex % 2 == 0 || alternatingRowsDefaultCellStyle.SelectionForeColor.IsEmpty))
			{
				inheritedRowStyle.SelectionForeColor = rowsDefaultCellStyle.SelectionForeColor;
			}
			else if (rowIndex % 2 == 1 && !alternatingRowsDefaultCellStyle.SelectionForeColor.IsEmpty)
			{
				inheritedRowStyle.SelectionForeColor = alternatingRowsDefaultCellStyle.SelectionForeColor;
			}
			else
			{
				inheritedRowStyle.SelectionForeColor = defaultCellStyle.SelectionForeColor;
			}
			if (dataGridViewCellStyle != null && dataGridViewCellStyle.Font != null)
			{
				inheritedRowStyle.Font = dataGridViewCellStyle.Font;
			}
			else if (rowsDefaultCellStyle.Font != null && (rowIndex % 2 == 0 || alternatingRowsDefaultCellStyle.Font == null))
			{
				inheritedRowStyle.Font = rowsDefaultCellStyle.Font;
			}
			else if (rowIndex % 2 == 1 && alternatingRowsDefaultCellStyle.Font != null)
			{
				inheritedRowStyle.Font = alternatingRowsDefaultCellStyle.Font;
			}
			else
			{
				inheritedRowStyle.Font = defaultCellStyle.Font;
			}
			if (dataGridViewCellStyle != null && !dataGridViewCellStyle.IsNullValueDefault)
			{
				inheritedRowStyle.NullValue = dataGridViewCellStyle.NullValue;
			}
			else if (!rowsDefaultCellStyle.IsNullValueDefault && (rowIndex % 2 == 0 || alternatingRowsDefaultCellStyle.IsNullValueDefault))
			{
				inheritedRowStyle.NullValue = rowsDefaultCellStyle.NullValue;
			}
			else if (rowIndex % 2 == 1 && !alternatingRowsDefaultCellStyle.IsNullValueDefault)
			{
				inheritedRowStyle.NullValue = alternatingRowsDefaultCellStyle.NullValue;
			}
			else
			{
				inheritedRowStyle.NullValue = defaultCellStyle.NullValue;
			}
			if (dataGridViewCellStyle != null && !dataGridViewCellStyle.IsDataSourceNullValueDefault)
			{
				inheritedRowStyle.DataSourceNullValue = dataGridViewCellStyle.DataSourceNullValue;
			}
			else if (!rowsDefaultCellStyle.IsDataSourceNullValueDefault && (rowIndex % 2 == 0 || alternatingRowsDefaultCellStyle.IsDataSourceNullValueDefault))
			{
				inheritedRowStyle.DataSourceNullValue = rowsDefaultCellStyle.DataSourceNullValue;
			}
			else if (rowIndex % 2 == 1 && !alternatingRowsDefaultCellStyle.IsDataSourceNullValueDefault)
			{
				inheritedRowStyle.DataSourceNullValue = alternatingRowsDefaultCellStyle.DataSourceNullValue;
			}
			else
			{
				inheritedRowStyle.DataSourceNullValue = defaultCellStyle.DataSourceNullValue;
			}
			if (dataGridViewCellStyle != null && dataGridViewCellStyle.Format.Length != 0)
			{
				inheritedRowStyle.Format = dataGridViewCellStyle.Format;
			}
			else if (rowsDefaultCellStyle.Format.Length != 0 && (rowIndex % 2 == 0 || alternatingRowsDefaultCellStyle.Format.Length == 0))
			{
				inheritedRowStyle.Format = rowsDefaultCellStyle.Format;
			}
			else if (rowIndex % 2 == 1 && alternatingRowsDefaultCellStyle.Format.Length != 0)
			{
				inheritedRowStyle.Format = alternatingRowsDefaultCellStyle.Format;
			}
			else
			{
				inheritedRowStyle.Format = defaultCellStyle.Format;
			}
			if (dataGridViewCellStyle != null && !dataGridViewCellStyle.IsFormatProviderDefault)
			{
				inheritedRowStyle.FormatProvider = dataGridViewCellStyle.FormatProvider;
			}
			else if (!rowsDefaultCellStyle.IsFormatProviderDefault && (rowIndex % 2 == 0 || alternatingRowsDefaultCellStyle.IsFormatProviderDefault))
			{
				inheritedRowStyle.FormatProvider = rowsDefaultCellStyle.FormatProvider;
			}
			else if (rowIndex % 2 == 1 && !alternatingRowsDefaultCellStyle.IsFormatProviderDefault)
			{
				inheritedRowStyle.FormatProvider = alternatingRowsDefaultCellStyle.FormatProvider;
			}
			else
			{
				inheritedRowStyle.FormatProvider = defaultCellStyle.FormatProvider;
			}
			if (dataGridViewCellStyle != null && dataGridViewCellStyle.Alignment != DataGridViewContentAlignment.NotSet)
			{
				inheritedRowStyle.AlignmentInternal = dataGridViewCellStyle.Alignment;
			}
			else if (rowsDefaultCellStyle.Alignment != DataGridViewContentAlignment.NotSet && (rowIndex % 2 == 0 || alternatingRowsDefaultCellStyle.Alignment == DataGridViewContentAlignment.NotSet))
			{
				inheritedRowStyle.AlignmentInternal = rowsDefaultCellStyle.Alignment;
			}
			else if (rowIndex % 2 == 1 && alternatingRowsDefaultCellStyle.Alignment != DataGridViewContentAlignment.NotSet)
			{
				inheritedRowStyle.AlignmentInternal = alternatingRowsDefaultCellStyle.Alignment;
			}
			else
			{
				inheritedRowStyle.AlignmentInternal = defaultCellStyle.Alignment;
			}
			if (dataGridViewCellStyle != null && dataGridViewCellStyle.WrapMode != DataGridViewTriState.NotSet)
			{
				inheritedRowStyle.WrapModeInternal = dataGridViewCellStyle.WrapMode;
			}
			else if (rowsDefaultCellStyle.WrapMode != DataGridViewTriState.NotSet && (rowIndex % 2 == 0 || alternatingRowsDefaultCellStyle.WrapMode == DataGridViewTriState.NotSet))
			{
				inheritedRowStyle.WrapModeInternal = rowsDefaultCellStyle.WrapMode;
			}
			else if (rowIndex % 2 == 1 && alternatingRowsDefaultCellStyle.WrapMode != DataGridViewTriState.NotSet)
			{
				inheritedRowStyle.WrapModeInternal = alternatingRowsDefaultCellStyle.WrapMode;
			}
			else
			{
				inheritedRowStyle.WrapModeInternal = defaultCellStyle.WrapMode;
			}
			if (dataGridViewCellStyle != null && dataGridViewCellStyle.Tag != null)
			{
				inheritedRowStyle.Tag = dataGridViewCellStyle.Tag;
			}
			else if (rowsDefaultCellStyle.Tag != null && (rowIndex % 2 == 0 || alternatingRowsDefaultCellStyle.Tag == null))
			{
				inheritedRowStyle.Tag = rowsDefaultCellStyle.Tag;
			}
			else if (rowIndex % 2 == 1 && alternatingRowsDefaultCellStyle.Tag != null)
			{
				inheritedRowStyle.Tag = alternatingRowsDefaultCellStyle.Tag;
			}
			else
			{
				inheritedRowStyle.Tag = defaultCellStyle.Tag;
			}
			if (dataGridViewCellStyle != null && dataGridViewCellStyle.Padding != Padding.Empty)
			{
				inheritedRowStyle.PaddingInternal = dataGridViewCellStyle.Padding;
				return;
			}
			if (rowsDefaultCellStyle.Padding != Padding.Empty && (rowIndex % 2 == 0 || alternatingRowsDefaultCellStyle.Padding == Padding.Empty))
			{
				inheritedRowStyle.PaddingInternal = rowsDefaultCellStyle.Padding;
				return;
			}
			if (rowIndex % 2 == 1 && alternatingRowsDefaultCellStyle.Padding != Padding.Empty)
			{
				inheritedRowStyle.PaddingInternal = alternatingRowsDefaultCellStyle.Padding;
				return;
			}
			inheritedRowStyle.PaddingInternal = defaultCellStyle.Padding;
		}

		// Token: 0x06001EA6 RID: 7846 RVA: 0x00098EEC File Offset: 0x000970EC
		public override object Clone()
		{
			Type type = base.GetType();
			DataGridViewRow dataGridViewRow;
			if (type == DataGridViewRow.rowType)
			{
				dataGridViewRow = new DataGridViewRow();
			}
			else
			{
				dataGridViewRow = (DataGridViewRow)Activator.CreateInstance(type);
			}
			if (dataGridViewRow != null)
			{
				base.CloneInternal(dataGridViewRow);
				if (this.HasErrorText)
				{
					dataGridViewRow.ErrorText = this.ErrorTextInternal;
				}
				if (base.HasHeaderCell)
				{
					dataGridViewRow.HeaderCell = (DataGridViewRowHeaderCell)this.HeaderCell.Clone();
				}
				dataGridViewRow.CloneCells(this);
			}
			return dataGridViewRow;
		}

		// Token: 0x06001EA7 RID: 7847 RVA: 0x00098F68 File Offset: 0x00097168
		private void CloneCells(DataGridViewRow rowTemplate)
		{
			int count = rowTemplate.Cells.Count;
			if (count > 0)
			{
				DataGridViewCell[] array = new DataGridViewCell[count];
				for (int i = 0; i < count; i++)
				{
					DataGridViewCell dataGridViewCell = rowTemplate.Cells[i];
					DataGridViewCell dataGridViewCell2 = (DataGridViewCell)dataGridViewCell.Clone();
					array[i] = dataGridViewCell2;
				}
				this.Cells.AddRange(array);
			}
		}

		// Token: 0x06001EA8 RID: 7848 RVA: 0x00098FC3 File Offset: 0x000971C3
		protected virtual AccessibleObject CreateAccessibilityInstance()
		{
			return new DataGridViewRow.DataGridViewRowAccessibleObject(this);
		}

		// Token: 0x06001EA9 RID: 7849 RVA: 0x00098FCC File Offset: 0x000971CC
		public void CreateCells(DataGridView dataGridView)
		{
			if (dataGridView == null)
			{
				throw new ArgumentNullException("dataGridView");
			}
			if (base.DataGridView != null)
			{
				throw new InvalidOperationException(SR.GetString("DataGridView_RowAlreadyBelongsToDataGridView"));
			}
			DataGridViewCellCollection cells = this.Cells;
			cells.Clear();
			DataGridViewColumnCollection columns = dataGridView.Columns;
			foreach (object obj in columns)
			{
				DataGridViewColumn dataGridViewColumn = (DataGridViewColumn)obj;
				if (dataGridViewColumn.CellTemplate == null)
				{
					throw new InvalidOperationException(SR.GetString("DataGridView_AColumnHasNoCellTemplate"));
				}
				DataGridViewCell dataGridViewCell = (DataGridViewCell)dataGridViewColumn.CellTemplate.Clone();
				cells.Add(dataGridViewCell);
			}
		}

		// Token: 0x06001EAA RID: 7850 RVA: 0x0009908C File Offset: 0x0009728C
		public void CreateCells(DataGridView dataGridView, params object[] values)
		{
			if (values == null)
			{
				throw new ArgumentNullException("values");
			}
			this.CreateCells(dataGridView);
			this.SetValuesInternal(values);
		}

		// Token: 0x06001EAB RID: 7851 RVA: 0x000990AB File Offset: 0x000972AB
		[EditorBrowsable(EditorBrowsableState.Advanced)]
		protected virtual DataGridViewCellCollection CreateCellsInstance()
		{
			return new DataGridViewCellCollection(this);
		}

		// Token: 0x06001EAC RID: 7852 RVA: 0x000990B4 File Offset: 0x000972B4
		internal void DetachFromDataGridView()
		{
			if (base.DataGridView != null)
			{
				base.DataGridViewInternal = null;
				base.IndexInternal = -1;
				if (base.HasHeaderCell)
				{
					this.HeaderCell.DataGridViewInternal = null;
				}
				foreach (object obj in this.Cells)
				{
					DataGridViewCell dataGridViewCell = (DataGridViewCell)obj;
					dataGridViewCell.DataGridViewInternal = null;
					if (dataGridViewCell.Selected)
					{
						dataGridViewCell.SelectedInternal = false;
					}
				}
				if (this.Selected)
				{
					base.SelectedInternal = false;
				}
			}
		}

		// Token: 0x06001EAD RID: 7853 RVA: 0x00099158 File Offset: 0x00097358
		[EditorBrowsable(EditorBrowsableState.Advanced)]
		protected internal virtual void DrawFocus(Graphics graphics, Rectangle clipBounds, Rectangle bounds, int rowIndex, DataGridViewElementStates rowState, DataGridViewCellStyle cellStyle, bool cellsPaintSelectionBackground)
		{
			if (base.DataGridView == null)
			{
				throw new InvalidOperationException(SR.GetString("DataGridView_RowDoesNotYetBelongToDataGridView"));
			}
			if (graphics == null)
			{
				throw new ArgumentNullException("graphics");
			}
			if (cellStyle == null)
			{
				throw new ArgumentNullException("cellStyle");
			}
			Color backColor;
			if (cellsPaintSelectionBackground && (rowState & DataGridViewElementStates.Selected) != DataGridViewElementStates.None)
			{
				backColor = cellStyle.SelectionBackColor;
			}
			else
			{
				backColor = cellStyle.BackColor;
			}
			ControlPaint.DrawFocusRectangle(graphics, bounds, Color.Empty, backColor);
		}

		// Token: 0x06001EAE RID: 7854 RVA: 0x000991C4 File Offset: 0x000973C4
		public ContextMenuStrip GetContextMenuStrip(int rowIndex)
		{
			ContextMenuStrip contextMenuStrip = base.ContextMenuStripInternal;
			if (base.DataGridView != null)
			{
				if (rowIndex == -1)
				{
					throw new InvalidOperationException(SR.GetString("DataGridView_InvalidOperationOnSharedRow"));
				}
				if (rowIndex < 0 || rowIndex >= base.DataGridView.Rows.Count)
				{
					throw new ArgumentOutOfRangeException("rowIndex");
				}
				if (base.DataGridView.VirtualMode || base.DataGridView.DataSource != null)
				{
					contextMenuStrip = base.DataGridView.OnRowContextMenuStripNeeded(rowIndex, contextMenuStrip);
				}
			}
			return contextMenuStrip;
		}

		// Token: 0x06001EAF RID: 7855 RVA: 0x0009923F File Offset: 0x0009743F
		internal bool GetDisplayed(int rowIndex)
		{
			return (this.GetState(rowIndex) & DataGridViewElementStates.Displayed) > DataGridViewElementStates.None;
		}

		// Token: 0x06001EB0 RID: 7856 RVA: 0x00099250 File Offset: 0x00097450
		public string GetErrorText(int rowIndex)
		{
			string text = this.ErrorTextInternal;
			if (base.DataGridView != null)
			{
				if (rowIndex == -1)
				{
					throw new InvalidOperationException(SR.GetString("DataGridView_InvalidOperationOnSharedRow"));
				}
				if (rowIndex < 0 || rowIndex >= base.DataGridView.Rows.Count)
				{
					throw new ArgumentOutOfRangeException("rowIndex");
				}
				if (string.IsNullOrEmpty(text) && base.DataGridView.DataSource != null && rowIndex != base.DataGridView.NewRowIndex)
				{
					text = base.DataGridView.DataConnection.GetError(rowIndex);
				}
				if (base.DataGridView.DataSource != null || base.DataGridView.VirtualMode)
				{
					text = base.DataGridView.OnRowErrorTextNeeded(rowIndex, text);
				}
			}
			return text;
		}

		// Token: 0x06001EB1 RID: 7857 RVA: 0x00099303 File Offset: 0x00097503
		internal bool GetFrozen(int rowIndex)
		{
			return (this.GetState(rowIndex) & DataGridViewElementStates.Frozen) > DataGridViewElementStates.None;
		}

		// Token: 0x06001EB2 RID: 7858 RVA: 0x00099314 File Offset: 0x00097514
		internal int GetHeight(int rowIndex)
		{
			int result;
			int num;
			base.GetHeightInfo(rowIndex, out result, out num);
			return result;
		}

		// Token: 0x06001EB3 RID: 7859 RVA: 0x00099330 File Offset: 0x00097530
		internal int GetMinimumHeight(int rowIndex)
		{
			int num;
			int result;
			base.GetHeightInfo(rowIndex, out num, out result);
			return result;
		}

		// Token: 0x06001EB4 RID: 7860 RVA: 0x0009934C File Offset: 0x0009754C
		public virtual int GetPreferredHeight(int rowIndex, DataGridViewAutoSizeRowMode autoSizeRowMode, bool fixedWidth)
		{
			if ((autoSizeRowMode & (DataGridViewAutoSizeRowMode)(-4)) != (DataGridViewAutoSizeRowMode)0)
			{
				throw new InvalidEnumArgumentException("autoSizeRowMode", (int)autoSizeRowMode, typeof(DataGridViewAutoSizeRowMode));
			}
			if (base.DataGridView != null && (rowIndex < 0 || rowIndex >= base.DataGridView.Rows.Count))
			{
				throw new ArgumentOutOfRangeException("rowIndex");
			}
			if (base.DataGridView == null)
			{
				return -1;
			}
			int num = 0;
			if (base.DataGridView.RowHeadersVisible && (autoSizeRowMode & DataGridViewAutoSizeRowMode.RowHeader) != (DataGridViewAutoSizeRowMode)0)
			{
				if (fixedWidth || base.DataGridView.RowHeadersWidthSizeMode == DataGridViewRowHeadersWidthSizeMode.EnableResizing || base.DataGridView.RowHeadersWidthSizeMode == DataGridViewRowHeadersWidthSizeMode.DisableResizing)
				{
					num = Math.Max(num, this.HeaderCell.GetPreferredHeight(rowIndex, base.DataGridView.RowHeadersWidth));
				}
				else
				{
					num = Math.Max(num, this.HeaderCell.GetPreferredSize(rowIndex).Height);
				}
			}
			if ((autoSizeRowMode & DataGridViewAutoSizeRowMode.AllCellsExceptHeader) != (DataGridViewAutoSizeRowMode)0)
			{
				foreach (object obj in this.Cells)
				{
					DataGridViewCell dataGridViewCell = (DataGridViewCell)obj;
					DataGridViewColumn dataGridViewColumn = base.DataGridView.Columns[dataGridViewCell.ColumnIndex];
					if (dataGridViewColumn.Visible)
					{
						int num2;
						if (fixedWidth || (dataGridViewColumn.InheritedAutoSizeMode & (DataGridViewAutoSizeColumnMode)12) == DataGridViewAutoSizeColumnMode.NotSet)
						{
							num2 = dataGridViewCell.GetPreferredHeight(rowIndex, dataGridViewColumn.Width);
						}
						else
						{
							num2 = dataGridViewCell.GetPreferredSize(rowIndex).Height;
						}
						if (num < num2)
						{
							num = num2;
						}
					}
				}
			}
			return num;
		}

		// Token: 0x06001EB5 RID: 7861 RVA: 0x000994C4 File Offset: 0x000976C4
		internal bool GetReadOnly(int rowIndex)
		{
			return (this.GetState(rowIndex) & DataGridViewElementStates.ReadOnly) != DataGridViewElementStates.None || (base.DataGridView != null && base.DataGridView.ReadOnly);
		}

		// Token: 0x06001EB6 RID: 7862 RVA: 0x000994E8 File Offset: 0x000976E8
		internal DataGridViewTriState GetResizable(int rowIndex)
		{
			if ((this.GetState(rowIndex) & DataGridViewElementStates.ResizableSet) != DataGridViewElementStates.None)
			{
				if ((this.GetState(rowIndex) & DataGridViewElementStates.Resizable) == DataGridViewElementStates.None)
				{
					return DataGridViewTriState.False;
				}
				return DataGridViewTriState.True;
			}
			else
			{
				if (base.DataGridView == null)
				{
					return DataGridViewTriState.NotSet;
				}
				if (!base.DataGridView.AllowUserToResizeRows)
				{
					return DataGridViewTriState.False;
				}
				return DataGridViewTriState.True;
			}
		}

		// Token: 0x06001EB7 RID: 7863 RVA: 0x0009951F File Offset: 0x0009771F
		internal bool GetSelected(int rowIndex)
		{
			return (this.GetState(rowIndex) & DataGridViewElementStates.Selected) > DataGridViewElementStates.None;
		}

		// Token: 0x06001EB8 RID: 7864 RVA: 0x00099530 File Offset: 0x00097730
		[EditorBrowsable(EditorBrowsableState.Advanced)]
		public virtual DataGridViewElementStates GetState(int rowIndex)
		{
			if (base.DataGridView != null && (rowIndex < 0 || rowIndex >= base.DataGridView.Rows.Count))
			{
				throw new ArgumentOutOfRangeException("rowIndex");
			}
			if (base.DataGridView != null && base.DataGridView.Rows.SharedRow(rowIndex).Index == -1)
			{
				return base.DataGridView.Rows.GetRowState(rowIndex);
			}
			if (rowIndex != base.Index)
			{
				throw new ArgumentException(SR.GetString("InvalidArgument", new object[]
				{
					"rowIndex",
					rowIndex.ToString(CultureInfo.CurrentCulture)
				}));
			}
			return base.State;
		}

		// Token: 0x06001EB9 RID: 7865 RVA: 0x000995D6 File Offset: 0x000977D6
		internal bool GetVisible(int rowIndex)
		{
			return (this.GetState(rowIndex) & DataGridViewElementStates.Visible) > DataGridViewElementStates.None;
		}

		// Token: 0x06001EBA RID: 7866 RVA: 0x000995E5 File Offset: 0x000977E5
		internal void OnSharedStateChanged(int sharedRowIndex, DataGridViewElementStates elementState)
		{
			base.DataGridView.Rows.InvalidateCachedRowCount(elementState);
			base.DataGridView.Rows.InvalidateCachedRowsHeight(elementState);
			base.DataGridView.OnDataGridViewElementStateChanged(this, sharedRowIndex, elementState);
		}

		// Token: 0x06001EBB RID: 7867 RVA: 0x00099617 File Offset: 0x00097817
		internal void OnSharedStateChanging(int sharedRowIndex, DataGridViewElementStates elementState)
		{
			base.DataGridView.OnDataGridViewElementStateChanging(this, sharedRowIndex, elementState);
		}

		// Token: 0x06001EBC RID: 7868 RVA: 0x00099628 File Offset: 0x00097828
		protected internal virtual void Paint(Graphics graphics, Rectangle clipBounds, Rectangle rowBounds, int rowIndex, DataGridViewElementStates rowState, bool isFirstDisplayedRow, bool isLastVisibleRow)
		{
			if (base.DataGridView == null)
			{
				throw new InvalidOperationException(SR.GetString("DataGridView_RowDoesNotYetBelongToDataGridView"));
			}
			DataGridView dataGridView = base.DataGridView;
			DataGridViewRow dataGridViewRow = dataGridView.Rows.SharedRow(rowIndex);
			DataGridViewCellStyle inheritedRowStyle = new DataGridViewCellStyle();
			this.BuildInheritedRowStyle(rowIndex, inheritedRowStyle);
			DataGridViewRowPrePaintEventArgs rowPrePaintEventArgs = dataGridView.RowPrePaintEventArgs;
			rowPrePaintEventArgs.SetProperties(graphics, clipBounds, rowBounds, rowIndex, rowState, dataGridViewRow.GetErrorText(rowIndex), inheritedRowStyle, isFirstDisplayedRow, isLastVisibleRow);
			dataGridView.OnRowPrePaint(rowPrePaintEventArgs);
			if (rowPrePaintEventArgs.Handled)
			{
				return;
			}
			DataGridViewPaintParts paintParts = rowPrePaintEventArgs.PaintParts;
			Rectangle clipBounds2 = rowPrePaintEventArgs.ClipBounds;
			this.PaintHeader(graphics, clipBounds2, rowBounds, rowIndex, rowState, isFirstDisplayedRow, isLastVisibleRow, paintParts);
			this.PaintCells(graphics, clipBounds2, rowBounds, rowIndex, rowState, isFirstDisplayedRow, isLastVisibleRow, paintParts);
			dataGridViewRow = dataGridView.Rows.SharedRow(rowIndex);
			this.BuildInheritedRowStyle(rowIndex, inheritedRowStyle);
			DataGridViewRowPostPaintEventArgs rowPostPaintEventArgs = dataGridView.RowPostPaintEventArgs;
			rowPostPaintEventArgs.SetProperties(graphics, clipBounds2, rowBounds, rowIndex, rowState, dataGridViewRow.GetErrorText(rowIndex), inheritedRowStyle, isFirstDisplayedRow, isLastVisibleRow);
			dataGridView.OnRowPostPaint(rowPostPaintEventArgs);
		}

		// Token: 0x06001EBD RID: 7869 RVA: 0x00099724 File Offset: 0x00097924
		[EditorBrowsable(EditorBrowsableState.Advanced)]
		protected internal virtual void PaintCells(Graphics graphics, Rectangle clipBounds, Rectangle rowBounds, int rowIndex, DataGridViewElementStates rowState, bool isFirstDisplayedRow, bool isLastVisibleRow, DataGridViewPaintParts paintParts)
		{
			if (base.DataGridView == null)
			{
				throw new InvalidOperationException(SR.GetString("DataGridView_RowDoesNotYetBelongToDataGridView"));
			}
			if (paintParts < DataGridViewPaintParts.None || paintParts > DataGridViewPaintParts.All)
			{
				throw new ArgumentException(SR.GetString("DataGridView_InvalidDataGridViewPaintPartsCombination", new object[]
				{
					"paintParts"
				}));
			}
			DataGridView dataGridView = base.DataGridView;
			Rectangle rectangle = rowBounds;
			int num = dataGridView.RowHeadersVisible ? dataGridView.RowHeadersWidth : 0;
			bool flag = true;
			DataGridViewCellStyle dataGridViewCellStyle = new DataGridViewCellStyle();
			DataGridViewAdvancedBorderStyle dataGridViewAdvancedBorderStylePlaceholder = new DataGridViewAdvancedBorderStyle();
			DataGridViewColumn dataGridViewColumn = dataGridView.Columns.GetFirstColumn(DataGridViewElementStates.Frozen | DataGridViewElementStates.Visible);
			while (dataGridViewColumn != null)
			{
				DataGridViewCell dataGridViewCell = this.Cells[dataGridViewColumn.Index];
				rectangle.Width = dataGridViewColumn.Thickness;
				if (dataGridView.SingleVerticalBorderAdded && flag)
				{
					int width = rectangle.Width;
					rectangle.Width = width + 1;
				}
				if (dataGridView.RightToLeftInternal)
				{
					rectangle.X = rowBounds.Right - num - rectangle.Width;
				}
				else
				{
					rectangle.X = rowBounds.X + num;
				}
				DataGridViewColumn nextColumn = dataGridView.Columns.GetNextColumn(dataGridViewColumn, DataGridViewElementStates.Frozen | DataGridViewElementStates.Visible, DataGridViewElementStates.None);
				if (clipBounds.IntersectsWith(rectangle))
				{
					DataGridViewElementStates dataGridViewElementStates = dataGridViewCell.CellStateFromColumnRowStates(rowState);
					if (base.Index != -1)
					{
						dataGridViewElementStates |= dataGridViewCell.State;
					}
					dataGridViewCell.GetInheritedStyle(dataGridViewCellStyle, rowIndex, true);
					DataGridViewAdvancedBorderStyle advancedBorderStyle = dataGridViewCell.AdjustCellBorderStyle(dataGridView.AdvancedCellBorderStyle, dataGridViewAdvancedBorderStylePlaceholder, dataGridView.SingleVerticalBorderAdded, dataGridView.SingleHorizontalBorderAdded, flag, isFirstDisplayedRow);
					dataGridViewCell.PaintWork(graphics, clipBounds, rectangle, rowIndex, dataGridViewElementStates, dataGridViewCellStyle, advancedBorderStyle, paintParts);
				}
				num += rectangle.Width;
				if (num >= rowBounds.Width)
				{
					break;
				}
				dataGridViewColumn = nextColumn;
				flag = false;
			}
			Rectangle rectangle2 = rowBounds;
			if (num < rectangle2.Width && dataGridView.FirstDisplayedScrollingColumnIndex >= 0)
			{
				if (!dataGridView.RightToLeftInternal)
				{
					rectangle2.X -= dataGridView.FirstDisplayedScrollingColumnHiddenWidth;
				}
				rectangle2.Width += dataGridView.FirstDisplayedScrollingColumnHiddenWidth;
				Region region = null;
				if (dataGridView.FirstDisplayedScrollingColumnHiddenWidth > 0)
				{
					region = graphics.Clip;
					Rectangle clip = rowBounds;
					if (!dataGridView.RightToLeftInternal)
					{
						clip.X += num;
					}
					clip.Width -= num;
					graphics.SetClip(clip);
				}
				dataGridViewColumn = dataGridView.Columns[dataGridView.FirstDisplayedScrollingColumnIndex];
				while (dataGridViewColumn != null)
				{
					DataGridViewCell dataGridViewCell = this.Cells[dataGridViewColumn.Index];
					rectangle.Width = dataGridViewColumn.Thickness;
					if (dataGridView.SingleVerticalBorderAdded && flag)
					{
						int width = rectangle.Width;
						rectangle.Width = width + 1;
					}
					if (dataGridView.RightToLeftInternal)
					{
						rectangle.X = rectangle2.Right - num - rectangle.Width;
					}
					else
					{
						rectangle.X = rectangle2.X + num;
					}
					DataGridViewColumn nextColumn = dataGridView.Columns.GetNextColumn(dataGridViewColumn, DataGridViewElementStates.Visible, DataGridViewElementStates.None);
					if (clipBounds.IntersectsWith(rectangle))
					{
						DataGridViewElementStates dataGridViewElementStates = dataGridViewCell.CellStateFromColumnRowStates(rowState);
						if (base.Index != -1)
						{
							dataGridViewElementStates |= dataGridViewCell.State;
						}
						dataGridViewCell.GetInheritedStyle(dataGridViewCellStyle, rowIndex, true);
						DataGridViewAdvancedBorderStyle advancedBorderStyle = dataGridViewCell.AdjustCellBorderStyle(dataGridView.AdvancedCellBorderStyle, dataGridViewAdvancedBorderStylePlaceholder, dataGridView.SingleVerticalBorderAdded, dataGridView.SingleHorizontalBorderAdded, flag, isFirstDisplayedRow);
						dataGridViewCell.PaintWork(graphics, clipBounds, rectangle, rowIndex, dataGridViewElementStates, dataGridViewCellStyle, advancedBorderStyle, paintParts);
					}
					num += rectangle.Width;
					if (num >= rectangle2.Width)
					{
						break;
					}
					dataGridViewColumn = nextColumn;
					flag = false;
				}
				if (region != null)
				{
					graphics.Clip = region;
					region.Dispose();
				}
			}
		}

		// Token: 0x06001EBE RID: 7870 RVA: 0x00099A94 File Offset: 0x00097C94
		[EditorBrowsable(EditorBrowsableState.Advanced)]
		protected internal virtual void PaintHeader(Graphics graphics, Rectangle clipBounds, Rectangle rowBounds, int rowIndex, DataGridViewElementStates rowState, bool isFirstDisplayedRow, bool isLastVisibleRow, DataGridViewPaintParts paintParts)
		{
			if (base.DataGridView == null)
			{
				throw new InvalidOperationException(SR.GetString("DataGridView_RowDoesNotYetBelongToDataGridView"));
			}
			if (paintParts < DataGridViewPaintParts.None || paintParts > DataGridViewPaintParts.All)
			{
				throw new InvalidEnumArgumentException("paintParts", (int)paintParts, typeof(DataGridViewPaintParts));
			}
			DataGridView dataGridView = base.DataGridView;
			if (dataGridView.RowHeadersVisible)
			{
				Rectangle rectangle = rowBounds;
				rectangle.Width = dataGridView.RowHeadersWidth;
				if (dataGridView.RightToLeftInternal)
				{
					rectangle.X = rowBounds.Right - rectangle.Width;
				}
				if (clipBounds.IntersectsWith(rectangle))
				{
					DataGridViewCellStyle dataGridViewCellStyle = new DataGridViewCellStyle();
					DataGridViewAdvancedBorderStyle dataGridViewAdvancedBorderStylePlaceholder = new DataGridViewAdvancedBorderStyle();
					this.BuildInheritedRowHeaderCellStyle(dataGridViewCellStyle);
					DataGridViewAdvancedBorderStyle advancedBorderStyle = this.AdjustRowHeaderBorderStyle(dataGridView.AdvancedRowHeadersBorderStyle, dataGridViewAdvancedBorderStylePlaceholder, dataGridView.SingleVerticalBorderAdded, dataGridView.SingleHorizontalBorderAdded, isFirstDisplayedRow, isLastVisibleRow);
					this.HeaderCell.PaintWork(graphics, clipBounds, rectangle, rowIndex, rowState, dataGridViewCellStyle, advancedBorderStyle, paintParts);
				}
			}
		}

		// Token: 0x06001EBF RID: 7871 RVA: 0x00099B70 File Offset: 0x00097D70
		internal void SetReadOnlyCellCore(DataGridViewCell dataGridViewCell, bool readOnly)
		{
			if (this.ReadOnly && !readOnly)
			{
				foreach (object obj in this.Cells)
				{
					DataGridViewCell dataGridViewCell2 = (DataGridViewCell)obj;
					dataGridViewCell2.ReadOnlyInternal = true;
				}
				dataGridViewCell.ReadOnlyInternal = false;
				this.ReadOnly = false;
				return;
			}
			if (!this.ReadOnly && readOnly)
			{
				dataGridViewCell.ReadOnlyInternal = true;
			}
		}

		// Token: 0x06001EC0 RID: 7872 RVA: 0x00099BF8 File Offset: 0x00097DF8
		public bool SetValues(params object[] values)
		{
			if (values == null)
			{
				throw new ArgumentNullException("values");
			}
			if (base.DataGridView != null)
			{
				if (base.DataGridView.VirtualMode)
				{
					throw new InvalidOperationException(SR.GetString("DataGridView_InvalidOperationInVirtualMode"));
				}
				if (base.Index == -1)
				{
					throw new InvalidOperationException(SR.GetString("DataGridView_InvalidOperationOnSharedRow"));
				}
			}
			return this.SetValuesInternal(values);
		}

		// Token: 0x06001EC1 RID: 7873 RVA: 0x00099C58 File Offset: 0x00097E58
		internal bool SetValuesInternal(params object[] values)
		{
			bool flag = true;
			DataGridViewCellCollection cells = this.Cells;
			int count = cells.Count;
			int num = 0;
			while (num < cells.Count && num != values.Length)
			{
				if (!cells[num].SetValueInternal(base.Index, values[num]))
				{
					flag = false;
				}
				num++;
			}
			return flag && values.Length <= count;
		}

		// Token: 0x06001EC2 RID: 7874 RVA: 0x00099CB4 File Offset: 0x00097EB4
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder(36);
			stringBuilder.Append("DataGridViewRow { Index=");
			stringBuilder.Append(base.Index.ToString(CultureInfo.CurrentCulture));
			stringBuilder.Append(" }");
			return stringBuilder.ToString();
		}

		// Token: 0x04000D6A RID: 3434
		private static Type rowType = typeof(DataGridViewRow);

		// Token: 0x04000D6B RID: 3435
		private static readonly int PropRowErrorText = PropertyStore.CreateKey();

		// Token: 0x04000D6C RID: 3436
		private static readonly int PropRowAccessibilityObject = PropertyStore.CreateKey();

		// Token: 0x04000D6D RID: 3437
		private const DataGridViewAutoSizeRowCriteriaInternal invalidDataGridViewAutoSizeRowCriteriaInternalMask = ~(DataGridViewAutoSizeRowCriteriaInternal.Header | DataGridViewAutoSizeRowCriteriaInternal.AllColumns);

		// Token: 0x04000D6E RID: 3438
		internal const int defaultMinRowThickness = 3;

		// Token: 0x04000D6F RID: 3439
		private DataGridViewCellCollection rowCells;

		// Token: 0x020005B8 RID: 1464
		[ComVisible(true)]
		protected class DataGridViewRowAccessibleObject : AccessibleObject
		{
			// Token: 0x060059A8 RID: 22952 RVA: 0x00172B5E File Offset: 0x00170D5E
			public DataGridViewRowAccessibleObject()
			{
			}

			// Token: 0x060059A9 RID: 22953 RVA: 0x00179867 File Offset: 0x00177A67
			public DataGridViewRowAccessibleObject(DataGridViewRow owner)
			{
				this.owner = owner;
			}

			// Token: 0x170015AE RID: 5550
			// (get) Token: 0x060059AA RID: 22954 RVA: 0x00179878 File Offset: 0x00177A78
			public override Rectangle Bounds
			{
				get
				{
					if (this.owner == null)
					{
						throw new InvalidOperationException(SR.GetString("DataGridViewRowAccessibleObject_OwnerNotSet"));
					}
					Rectangle rectangle;
					if (this.owner.Index < this.owner.DataGridView.FirstDisplayedScrollingRowIndex)
					{
						int rowCount = this.owner.DataGridView.Rows.GetRowCount(DataGridViewElementStates.Visible, 0, this.owner.Index);
						rectangle = this.ParentPrivate.GetChild(rowCount + 1 + 1).Bounds;
						rectangle.Y -= this.owner.Height;
						rectangle.Height = this.owner.Height;
					}
					else if (this.owner.Index >= this.owner.DataGridView.FirstDisplayedScrollingRowIndex && this.owner.Index < this.owner.DataGridView.FirstDisplayedScrollingRowIndex + this.owner.DataGridView.DisplayedRowCount(true))
					{
						rectangle = this.owner.DataGridView.GetRowDisplayRectangle(this.owner.Index, false);
						rectangle = this.owner.DataGridView.RectangleToScreen(rectangle);
					}
					else
					{
						int num = this.owner.DataGridView.Rows.GetRowCount(DataGridViewElementStates.Visible, 0, this.owner.Index);
						if (!this.owner.DataGridView.Rows[0].Visible)
						{
							num--;
						}
						if (!this.owner.DataGridView.ColumnHeadersVisible)
						{
							num--;
						}
						rectangle = this.ParentPrivate.GetChild(num).Bounds;
						rectangle.Y += rectangle.Height;
						rectangle.Height = this.owner.Height;
					}
					return rectangle;
				}
			}

			// Token: 0x170015AF RID: 5551
			// (get) Token: 0x060059AB RID: 22955 RVA: 0x00179A3C File Offset: 0x00177C3C
			public override string Name
			{
				get
				{
					if (this.owner == null)
					{
						throw new InvalidOperationException(SR.GetString("DataGridViewRowAccessibleObject_OwnerNotSet"));
					}
					return SR.GetString("DataGridView_AccRowName", new object[]
					{
						this.owner.Index.ToString(CultureInfo.CurrentCulture)
					});
				}
			}

			// Token: 0x170015B0 RID: 5552
			// (get) Token: 0x060059AC RID: 22956 RVA: 0x00179A8C File Offset: 0x00177C8C
			// (set) Token: 0x060059AD RID: 22957 RVA: 0x00179A94 File Offset: 0x00177C94
			public DataGridViewRow Owner
			{
				get
				{
					return this.owner;
				}
				set
				{
					if (this.owner != null)
					{
						throw new InvalidOperationException(SR.GetString("DataGridViewRowAccessibleObject_OwnerAlreadySet"));
					}
					this.owner = value;
				}
			}

			// Token: 0x170015B1 RID: 5553
			// (get) Token: 0x060059AE RID: 22958 RVA: 0x00179AB5 File Offset: 0x00177CB5
			public override AccessibleObject Parent
			{
				[SecurityPermission(SecurityAction.Demand, Flags = SecurityPermissionFlag.UnmanagedCode)]
				get
				{
					return this.ParentPrivate;
				}
			}

			// Token: 0x170015B2 RID: 5554
			// (get) Token: 0x060059AF RID: 22959 RVA: 0x00179ABD File Offset: 0x00177CBD
			private AccessibleObject ParentPrivate
			{
				get
				{
					if (this.owner == null)
					{
						throw new InvalidOperationException(SR.GetString("DataGridViewRowAccessibleObject_OwnerNotSet"));
					}
					return this.owner.DataGridView.AccessibilityObject;
				}
			}

			// Token: 0x170015B3 RID: 5555
			// (get) Token: 0x060059B0 RID: 22960 RVA: 0x0017367E File Offset: 0x0017187E
			public override AccessibleRole Role
			{
				get
				{
					return AccessibleRole.Row;
				}
			}

			// Token: 0x170015B4 RID: 5556
			// (get) Token: 0x060059B1 RID: 22961 RVA: 0x00179AE8 File Offset: 0x00177CE8
			internal override int[] RuntimeId
			{
				get
				{
					if (AccessibilityImprovements.Level3 && this.runtimeId == null)
					{
						this.runtimeId = new int[3];
						this.runtimeId[0] = 42;
						this.runtimeId[1] = this.Parent.GetHashCode();
						this.runtimeId[2] = this.GetHashCode();
					}
					return this.runtimeId;
				}
			}

			// Token: 0x170015B5 RID: 5557
			// (get) Token: 0x060059B2 RID: 22962 RVA: 0x00179B41 File Offset: 0x00177D41
			private AccessibleObject SelectedCellsAccessibilityObject
			{
				get
				{
					if (this.owner == null)
					{
						throw new InvalidOperationException(SR.GetString("DataGridViewRowAccessibleObject_OwnerNotSet"));
					}
					if (this.selectedCellsAccessibilityObject == null)
					{
						this.selectedCellsAccessibilityObject = new DataGridViewRow.DataGridViewSelectedRowCellsAccessibleObject(this.owner);
					}
					return this.selectedCellsAccessibilityObject;
				}
			}

			// Token: 0x170015B6 RID: 5558
			// (get) Token: 0x060059B3 RID: 22963 RVA: 0x00179B7C File Offset: 0x00177D7C
			public override AccessibleStates State
			{
				get
				{
					if (this.owner == null)
					{
						throw new InvalidOperationException(SR.GetString("DataGridViewRowAccessibleObject_OwnerNotSet"));
					}
					AccessibleStates accessibleStates = AccessibleStates.Selectable;
					bool flag = true;
					if (this.owner.Selected)
					{
						flag = true;
					}
					else
					{
						for (int i = 0; i < this.owner.Cells.Count; i++)
						{
							if (!this.owner.Cells[i].Selected)
							{
								flag = false;
								break;
							}
						}
					}
					if (flag)
					{
						accessibleStates |= AccessibleStates.Selected;
					}
					if (!this.owner.DataGridView.GetRowDisplayRectangle(this.owner.Index, true).IntersectsWith(this.owner.DataGridView.ClientRectangle))
					{
						accessibleStates |= AccessibleStates.Offscreen;
					}
					return accessibleStates;
				}
			}

			// Token: 0x170015B7 RID: 5559
			// (get) Token: 0x060059B4 RID: 22964 RVA: 0x00179C38 File Offset: 0x00177E38
			public override string Value
			{
				[SecurityPermission(SecurityAction.Demand, Flags = SecurityPermissionFlag.UnmanagedCode)]
				get
				{
					if (this.owner == null)
					{
						throw new InvalidOperationException(SR.GetString("DataGridViewRowAccessibleObject_OwnerNotSet"));
					}
					if (this.owner.DataGridView.AllowUserToAddRows && this.owner.Index == this.owner.DataGridView.NewRowIndex)
					{
						return SR.GetString("DataGridView_AccRowCreateNew");
					}
					StringBuilder stringBuilder = new StringBuilder(1024);
					int childCount = this.GetChildCount();
					int num = this.owner.DataGridView.RowHeadersVisible ? 1 : 0;
					for (int i = num; i < childCount; i++)
					{
						AccessibleObject child = this.GetChild(i);
						if (child != null)
						{
							stringBuilder.Append(child.Value);
						}
						if (i != childCount - 1)
						{
							stringBuilder.Append(";");
						}
					}
					return stringBuilder.ToString();
				}
			}

			// Token: 0x060059B5 RID: 22965 RVA: 0x00179D00 File Offset: 0x00177F00
			public override AccessibleObject GetChild(int index)
			{
				if (index < 0)
				{
					throw new ArgumentOutOfRangeException("index");
				}
				if (this.owner == null)
				{
					throw new InvalidOperationException(SR.GetString("DataGridViewRowAccessibleObject_OwnerNotSet"));
				}
				if (index == 0 && this.owner.DataGridView.RowHeadersVisible)
				{
					return this.owner.HeaderCell.AccessibilityObject;
				}
				if (this.owner.DataGridView.RowHeadersVisible)
				{
					index--;
				}
				int index2 = this.owner.DataGridView.Columns.ActualDisplayIndexToColumnIndex(index, DataGridViewElementStates.Visible);
				return this.owner.Cells[index2].AccessibilityObject;
			}

			// Token: 0x060059B6 RID: 22966 RVA: 0x00179DA0 File Offset: 0x00177FA0
			public override int GetChildCount()
			{
				if (this.owner == null)
				{
					throw new InvalidOperationException(SR.GetString("DataGridViewRowAccessibleObject_OwnerNotSet"));
				}
				int num = this.owner.DataGridView.Columns.GetColumnCount(DataGridViewElementStates.Visible);
				if (this.owner.DataGridView.RowHeadersVisible)
				{
					num++;
				}
				return num;
			}

			// Token: 0x060059B7 RID: 22967 RVA: 0x00179DF4 File Offset: 0x00177FF4
			public override AccessibleObject GetSelected()
			{
				return this.SelectedCellsAccessibilityObject;
			}

			// Token: 0x060059B8 RID: 22968 RVA: 0x00179DFC File Offset: 0x00177FFC
			public override AccessibleObject GetFocused()
			{
				if (this.owner == null)
				{
					throw new InvalidOperationException(SR.GetString("DataGridViewRowAccessibleObject_OwnerNotSet"));
				}
				if (this.owner.DataGridView.Focused && this.owner.DataGridView.CurrentCell != null && this.owner.DataGridView.CurrentCell.RowIndex == this.owner.Index)
				{
					return this.owner.DataGridView.CurrentCell.AccessibilityObject;
				}
				return null;
			}

			// Token: 0x060059B9 RID: 22969 RVA: 0x00179E80 File Offset: 0x00178080
			[SecurityPermission(SecurityAction.Demand, Flags = SecurityPermissionFlag.UnmanagedCode)]
			public override AccessibleObject Navigate(AccessibleNavigation navigationDirection)
			{
				if (this.owner == null)
				{
					throw new InvalidOperationException(SR.GetString("DataGridViewRowAccessibleObject_OwnerNotSet"));
				}
				switch (navigationDirection)
				{
				case AccessibleNavigation.Up:
				case AccessibleNavigation.Previous:
					if (this.owner.Index != this.owner.DataGridView.Rows.GetFirstRow(DataGridViewElementStates.Visible))
					{
						int previousRow = this.owner.DataGridView.Rows.GetPreviousRow(this.owner.Index, DataGridViewElementStates.Visible);
						int rowCount = this.owner.DataGridView.Rows.GetRowCount(DataGridViewElementStates.Visible, 0, previousRow);
						if (this.owner.DataGridView.ColumnHeadersVisible)
						{
							return this.owner.DataGridView.AccessibilityObject.GetChild(rowCount + 1);
						}
						return this.owner.DataGridView.AccessibilityObject.GetChild(rowCount);
					}
					else
					{
						if (this.owner.DataGridView.ColumnHeadersVisible)
						{
							return this.ParentPrivate.GetChild(0);
						}
						return null;
					}
					break;
				case AccessibleNavigation.Down:
				case AccessibleNavigation.Next:
				{
					if (this.owner.Index == this.owner.DataGridView.Rows.GetLastRow(DataGridViewElementStates.Visible))
					{
						return null;
					}
					int nextRow = this.owner.DataGridView.Rows.GetNextRow(this.owner.Index, DataGridViewElementStates.Visible);
					int rowCount2 = this.owner.DataGridView.Rows.GetRowCount(DataGridViewElementStates.Visible, 0, nextRow);
					if (this.owner.DataGridView.ColumnHeadersVisible)
					{
						return this.owner.DataGridView.AccessibilityObject.GetChild(rowCount2 + 1);
					}
					return this.owner.DataGridView.AccessibilityObject.GetChild(rowCount2);
				}
				case AccessibleNavigation.FirstChild:
					if (this.GetChildCount() == 0)
					{
						return null;
					}
					return this.GetChild(0);
				case AccessibleNavigation.LastChild:
				{
					int childCount = this.GetChildCount();
					if (childCount == 0)
					{
						return null;
					}
					return this.GetChild(childCount - 1);
				}
				}
				return null;
			}

			// Token: 0x060059BA RID: 22970 RVA: 0x0017A06C File Offset: 0x0017826C
			[SecurityPermission(SecurityAction.Demand, Flags = SecurityPermissionFlag.UnmanagedCode)]
			public override void Select(AccessibleSelection flags)
			{
				if (this.owner == null)
				{
					throw new InvalidOperationException(SR.GetString("DataGridViewRowAccessibleObject_OwnerNotSet"));
				}
				DataGridView dataGridView = this.owner.DataGridView;
				if (dataGridView == null)
				{
					return;
				}
				if ((flags & AccessibleSelection.TakeFocus) == AccessibleSelection.TakeFocus)
				{
					dataGridView.FocusInternal();
				}
				if ((flags & AccessibleSelection.TakeSelection) == AccessibleSelection.TakeSelection && this.owner.Cells.Count > 0)
				{
					if (dataGridView.CurrentCell != null && dataGridView.CurrentCell.OwningColumn != null)
					{
						dataGridView.CurrentCell = this.owner.Cells[dataGridView.CurrentCell.OwningColumn.Index];
					}
					else
					{
						int index = dataGridView.Columns.GetFirstColumn(DataGridViewElementStates.Visible).Index;
						if (index > -1)
						{
							dataGridView.CurrentCell = this.owner.Cells[index];
						}
					}
				}
				if ((flags & AccessibleSelection.AddSelection) == AccessibleSelection.AddSelection && (flags & AccessibleSelection.TakeSelection) == AccessibleSelection.None && (dataGridView.SelectionMode == DataGridViewSelectionMode.FullRowSelect || dataGridView.SelectionMode == DataGridViewSelectionMode.RowHeaderSelect))
				{
					this.owner.Selected = true;
				}
				if ((flags & AccessibleSelection.RemoveSelection) == AccessibleSelection.RemoveSelection && (flags & (AccessibleSelection.TakeSelection | AccessibleSelection.AddSelection)) == AccessibleSelection.None)
				{
					this.owner.Selected = false;
				}
			}

			// Token: 0x060059BB RID: 22971 RVA: 0x0017A178 File Offset: 0x00178378
			internal override UnsafeNativeMethods.IRawElementProviderFragment FragmentNavigate(UnsafeNativeMethods.NavigateDirection direction)
			{
				if (this.Owner == null)
				{
					throw new InvalidOperationException(SR.GetString("DataGridViewRowAccessibleObject_OwnerNotSet"));
				}
				DataGridView dataGridView = this.Owner.DataGridView;
				switch (direction)
				{
				case UnsafeNativeMethods.NavigateDirection.Parent:
					return this.Parent;
				case UnsafeNativeMethods.NavigateDirection.NextSibling:
					return this.Navigate(AccessibleNavigation.Next);
				case UnsafeNativeMethods.NavigateDirection.PreviousSibling:
					return this.Navigate(AccessibleNavigation.Previous);
				case UnsafeNativeMethods.NavigateDirection.FirstChild:
					return this.Navigate(AccessibleNavigation.FirstChild);
				case UnsafeNativeMethods.NavigateDirection.LastChild:
					return this.Navigate(AccessibleNavigation.LastChild);
				default:
					return null;
				}
			}

			// Token: 0x170015B8 RID: 5560
			// (get) Token: 0x060059BC RID: 22972 RVA: 0x0017A1ED File Offset: 0x001783ED
			internal override UnsafeNativeMethods.IRawElementProviderFragmentRoot FragmentRoot
			{
				get
				{
					return this.Owner.DataGridView.AccessibilityObject;
				}
			}

			// Token: 0x060059BD RID: 22973 RVA: 0x00174647 File Offset: 0x00172847
			internal override bool IsPatternSupported(int patternId)
			{
				return patternId.Equals(10018);
			}

			// Token: 0x060059BE RID: 22974 RVA: 0x0017A200 File Offset: 0x00178400
			internal override object GetPropertyValue(int propertyId)
			{
				if (AccessibilityImprovements.Level3)
				{
					switch (propertyId)
					{
					case 30005:
						return this.Name;
					case 30006:
					case 30011:
					case 30012:
						goto IL_83;
					case 30007:
						return string.Empty;
					case 30008:
					case 30009:
						break;
					case 30010:
						return this.Owner.DataGridView.Enabled;
					case 30013:
						return this.Help ?? string.Empty;
					default:
						if (propertyId != 30019 && propertyId != 30022)
						{
							goto IL_83;
						}
						break;
					}
					return false;
				}
				IL_83:
				return base.GetPropertyValue(propertyId);
			}

			// Token: 0x0400393B RID: 14651
			private int[] runtimeId;

			// Token: 0x0400393C RID: 14652
			private DataGridViewRow owner;

			// Token: 0x0400393D RID: 14653
			private DataGridViewRow.DataGridViewSelectedRowCellsAccessibleObject selectedCellsAccessibilityObject;
		}

		// Token: 0x020005B9 RID: 1465
		private class DataGridViewSelectedRowCellsAccessibleObject : AccessibleObject
		{
			// Token: 0x060059BF RID: 22975 RVA: 0x0017A297 File Offset: 0x00178497
			internal DataGridViewSelectedRowCellsAccessibleObject(DataGridViewRow owner)
			{
				this.owner = owner;
			}

			// Token: 0x170015B9 RID: 5561
			// (get) Token: 0x060059C0 RID: 22976 RVA: 0x0017A2A6 File Offset: 0x001784A6
			public override string Name
			{
				get
				{
					return SR.GetString("DataGridView_AccSelectedRowCellsName");
				}
			}

			// Token: 0x170015BA RID: 5562
			// (get) Token: 0x060059C1 RID: 22977 RVA: 0x0017A2B2 File Offset: 0x001784B2
			public override AccessibleObject Parent
			{
				[SecurityPermission(SecurityAction.Demand, Flags = SecurityPermissionFlag.UnmanagedCode)]
				get
				{
					return this.owner.AccessibilityObject;
				}
			}

			// Token: 0x170015BB RID: 5563
			// (get) Token: 0x060059C2 RID: 22978 RVA: 0x00176D6C File Offset: 0x00174F6C
			public override AccessibleRole Role
			{
				get
				{
					return AccessibleRole.Grouping;
				}
			}

			// Token: 0x170015BC RID: 5564
			// (get) Token: 0x060059C3 RID: 22979 RVA: 0x00176D70 File Offset: 0x00174F70
			public override AccessibleStates State
			{
				get
				{
					return AccessibleStates.Selected | AccessibleStates.Selectable;
				}
			}

			// Token: 0x170015BD RID: 5565
			// (get) Token: 0x060059C4 RID: 22980 RVA: 0x0000E364 File Offset: 0x0000C564
			public override string Value
			{
				[SecurityPermission(SecurityAction.Demand, Flags = SecurityPermissionFlag.UnmanagedCode)]
				get
				{
					return this.Name;
				}
			}

			// Token: 0x060059C5 RID: 22981 RVA: 0x0017A2C0 File Offset: 0x001784C0
			public override AccessibleObject GetChild(int index)
			{
				if (index < this.GetChildCount())
				{
					int num = -1;
					for (int i = 1; i < this.owner.AccessibilityObject.GetChildCount(); i++)
					{
						if ((this.owner.AccessibilityObject.GetChild(i).State & AccessibleStates.Selected) == AccessibleStates.Selected)
						{
							num++;
						}
						if (num == index)
						{
							return this.owner.AccessibilityObject.GetChild(i);
						}
					}
					return null;
				}
				return null;
			}

			// Token: 0x060059C6 RID: 22982 RVA: 0x0017A32C File Offset: 0x0017852C
			public override int GetChildCount()
			{
				int num = 0;
				for (int i = 1; i < this.owner.AccessibilityObject.GetChildCount(); i++)
				{
					if ((this.owner.AccessibilityObject.GetChild(i).State & AccessibleStates.Selected) == AccessibleStates.Selected)
					{
						num++;
					}
				}
				return num;
			}

			// Token: 0x060059C7 RID: 22983 RVA: 0x000069ED File Offset: 0x00004BED
			public override AccessibleObject GetSelected()
			{
				return this;
			}

			// Token: 0x060059C8 RID: 22984 RVA: 0x0017A378 File Offset: 0x00178578
			public override AccessibleObject GetFocused()
			{
				if (this.owner.DataGridView.CurrentCell != null && this.owner.DataGridView.CurrentCell.Selected)
				{
					return this.owner.DataGridView.CurrentCell.AccessibilityObject;
				}
				return null;
			}

			// Token: 0x060059C9 RID: 22985 RVA: 0x0017A3C5 File Offset: 0x001785C5
			[SecurityPermission(SecurityAction.Demand, Flags = SecurityPermissionFlag.UnmanagedCode)]
			public override AccessibleObject Navigate(AccessibleNavigation navigationDirection)
			{
				if (navigationDirection != AccessibleNavigation.FirstChild)
				{
					if (navigationDirection != AccessibleNavigation.LastChild)
					{
						return null;
					}
					if (this.GetChildCount() > 0)
					{
						return this.GetChild(this.GetChildCount() - 1);
					}
					return null;
				}
				else
				{
					if (this.GetChildCount() > 0)
					{
						return this.GetChild(0);
					}
					return null;
				}
			}

			// Token: 0x0400393E RID: 14654
			private DataGridViewRow owner;
		}
	}
}
