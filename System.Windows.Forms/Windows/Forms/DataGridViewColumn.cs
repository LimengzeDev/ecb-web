using System;
using System.ComponentModel;
using System.Drawing.Design;
using System.Globalization;
using System.Text;

namespace System.Windows.Forms
{
	// Token: 0x020001AE RID: 430
	[Designer("System.Windows.Forms.Design.DataGridViewColumnDesigner, System.Design, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a")]
	[TypeConverter(typeof(DataGridViewColumnConverter))]
	[ToolboxItem(false)]
	[DesignTimeVisible(false)]
	public class DataGridViewColumn : DataGridViewBand, IComponent, IDisposable
	{
		// Token: 0x06001BC8 RID: 7112 RVA: 0x0008B32A File Offset: 0x0008952A
		public DataGridViewColumn() : this(null)
		{
		}

		// Token: 0x06001BC9 RID: 7113 RVA: 0x0008B334 File Offset: 0x00089534
		public DataGridViewColumn(DataGridViewCell cellTemplate)
		{
			this.fillWeight = 100f;
			this.usedFillWeight = 100f;
			base.Thickness = this.ScaleToCurrentDpi(100);
			base.MinimumThickness = this.ScaleToCurrentDpi(5);
			this.name = string.Empty;
			this.bandIsRow = false;
			this.displayIndex = -1;
			this.cellTemplate = cellTemplate;
			this.autoSizeMode = DataGridViewAutoSizeColumnMode.NotSet;
		}

		// Token: 0x06001BCA RID: 7114 RVA: 0x0008B3B1 File Offset: 0x000895B1
		private int ScaleToCurrentDpi(int value)
		{
			if (!DpiHelper.EnableDataGridViewControlHighDpiImprovements)
			{
				return value;
			}
			return DpiHelper.LogicalToDeviceUnits(value, 0);
		}

		// Token: 0x17000673 RID: 1651
		// (get) Token: 0x06001BCB RID: 7115 RVA: 0x0008B3C3 File Offset: 0x000895C3
		// (set) Token: 0x06001BCC RID: 7116 RVA: 0x0008B3CC File Offset: 0x000895CC
		[SRCategory("CatLayout")]
		[DefaultValue(DataGridViewAutoSizeColumnMode.NotSet)]
		[SRDescription("DataGridViewColumn_AutoSizeModeDescr")]
		[RefreshProperties(RefreshProperties.Repaint)]
		public DataGridViewAutoSizeColumnMode AutoSizeMode
		{
			get
			{
				return this.autoSizeMode;
			}
			set
			{
				switch (value)
				{
				case DataGridViewAutoSizeColumnMode.NotSet:
				case DataGridViewAutoSizeColumnMode.None:
				case DataGridViewAutoSizeColumnMode.ColumnHeader:
				case DataGridViewAutoSizeColumnMode.AllCellsExceptHeader:
				case DataGridViewAutoSizeColumnMode.AllCells:
				case DataGridViewAutoSizeColumnMode.DisplayedCellsExceptHeader:
				case DataGridViewAutoSizeColumnMode.DisplayedCells:
					goto IL_4D;
				case (DataGridViewAutoSizeColumnMode)3:
				case (DataGridViewAutoSizeColumnMode)5:
				case (DataGridViewAutoSizeColumnMode)7:
				case (DataGridViewAutoSizeColumnMode)9:
					break;
				default:
					if (value == DataGridViewAutoSizeColumnMode.Fill)
					{
						goto IL_4D;
					}
					break;
				}
				throw new InvalidEnumArgumentException("value", (int)value, typeof(DataGridViewAutoSizeColumnMode));
				IL_4D:
				if (this.autoSizeMode != value)
				{
					if (this.Visible && base.DataGridView != null)
					{
						if (!base.DataGridView.ColumnHeadersVisible && (value == DataGridViewAutoSizeColumnMode.ColumnHeader || (value == DataGridViewAutoSizeColumnMode.NotSet && base.DataGridView.AutoSizeColumnsMode == DataGridViewAutoSizeColumnsMode.ColumnHeader)))
						{
							throw new InvalidOperationException(SR.GetString("DataGridViewColumn_AutoSizeCriteriaCannotUseInvisibleHeaders"));
						}
						if (this.Frozen && (value == DataGridViewAutoSizeColumnMode.Fill || (value == DataGridViewAutoSizeColumnMode.NotSet && base.DataGridView.AutoSizeColumnsMode == DataGridViewAutoSizeColumnsMode.Fill)))
						{
							throw new InvalidOperationException(SR.GetString("DataGridViewColumn_FrozenColumnCannotAutoFill"));
						}
					}
					DataGridViewAutoSizeColumnMode inheritedAutoSizeMode = this.InheritedAutoSizeMode;
					bool flag = inheritedAutoSizeMode != DataGridViewAutoSizeColumnMode.Fill && inheritedAutoSizeMode != DataGridViewAutoSizeColumnMode.None && inheritedAutoSizeMode > DataGridViewAutoSizeColumnMode.NotSet;
					this.autoSizeMode = value;
					if (base.DataGridView == null)
					{
						if (this.InheritedAutoSizeMode != DataGridViewAutoSizeColumnMode.Fill && this.InheritedAutoSizeMode != DataGridViewAutoSizeColumnMode.None && this.InheritedAutoSizeMode != DataGridViewAutoSizeColumnMode.NotSet)
						{
							if (!flag)
							{
								base.CachedThickness = base.Thickness;
								return;
							}
						}
						else if (base.Thickness != base.CachedThickness && flag)
						{
							base.ThicknessInternal = base.CachedThickness;
							return;
						}
					}
					else
					{
						base.DataGridView.OnAutoSizeColumnModeChanged(this, inheritedAutoSizeMode);
					}
				}
			}
		}

		// Token: 0x17000674 RID: 1652
		// (get) Token: 0x06001BCD RID: 7117 RVA: 0x0008B524 File Offset: 0x00089724
		// (set) Token: 0x06001BCE RID: 7118 RVA: 0x0008B52C File Offset: 0x0008972C
		internal TypeConverter BoundColumnConverter
		{
			get
			{
				return this.boundColumnConverter;
			}
			set
			{
				this.boundColumnConverter = value;
			}
		}

		// Token: 0x17000675 RID: 1653
		// (get) Token: 0x06001BCF RID: 7119 RVA: 0x0008B535 File Offset: 0x00089735
		// (set) Token: 0x06001BD0 RID: 7120 RVA: 0x0008B53D File Offset: 0x0008973D
		internal int BoundColumnIndex
		{
			get
			{
				return this.boundColumnIndex;
			}
			set
			{
				this.boundColumnIndex = value;
			}
		}

		// Token: 0x17000676 RID: 1654
		// (get) Token: 0x06001BD1 RID: 7121 RVA: 0x0008B546 File Offset: 0x00089746
		// (set) Token: 0x06001BD2 RID: 7122 RVA: 0x0008B54E File Offset: 0x0008974E
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Advanced)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public virtual DataGridViewCell CellTemplate
		{
			get
			{
				return this.cellTemplate;
			}
			set
			{
				this.cellTemplate = value;
			}
		}

		// Token: 0x17000677 RID: 1655
		// (get) Token: 0x06001BD3 RID: 7123 RVA: 0x0008B557 File Offset: 0x00089757
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Advanced)]
		public Type CellType
		{
			get
			{
				if (this.cellTemplate != null)
				{
					return this.cellTemplate.GetType();
				}
				return null;
			}
		}

		// Token: 0x17000678 RID: 1656
		// (get) Token: 0x06001BD4 RID: 7124 RVA: 0x0008B56E File Offset: 0x0008976E
		// (set) Token: 0x06001BD5 RID: 7125 RVA: 0x0008B576 File Offset: 0x00089776
		[DefaultValue(null)]
		[SRCategory("CatBehavior")]
		[SRDescription("DataGridView_ColumnContextMenuStripDescr")]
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

		// Token: 0x17000679 RID: 1657
		// (get) Token: 0x06001BD6 RID: 7126 RVA: 0x0008B57F File Offset: 0x0008977F
		// (set) Token: 0x06001BD7 RID: 7127 RVA: 0x0008B587 File Offset: 0x00089787
		[Browsable(true)]
		[DefaultValue("")]
		[TypeConverter("System.Windows.Forms.Design.DataMemberFieldConverter, System.Design, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a")]
		[Editor("System.Windows.Forms.Design.DataGridViewColumnDataPropertyNameEditor, System.Design, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a", typeof(UITypeEditor))]
		[SRDescription("DataGridView_ColumnDataPropertyNameDescr")]
		[SRCategory("CatData")]
		public string DataPropertyName
		{
			get
			{
				return this.dataPropertyName;
			}
			set
			{
				if (value == null)
				{
					value = string.Empty;
				}
				if (value != this.dataPropertyName)
				{
					this.dataPropertyName = value;
					if (base.DataGridView != null)
					{
						base.DataGridView.OnColumnDataPropertyNameChanged(this);
					}
				}
			}
		}

		// Token: 0x1700067A RID: 1658
		// (get) Token: 0x06001BD8 RID: 7128 RVA: 0x0008B5BC File Offset: 0x000897BC
		// (set) Token: 0x06001BD9 RID: 7129 RVA: 0x0008B5C4 File Offset: 0x000897C4
		[Browsable(true)]
		[SRCategory("CatAppearance")]
		[SRDescription("DataGridView_ColumnDefaultCellStyleDescr")]
		public override DataGridViewCellStyle DefaultCellStyle
		{
			get
			{
				return base.DefaultCellStyle;
			}
			set
			{
				base.DefaultCellStyle = value;
			}
		}

		// Token: 0x06001BDA RID: 7130 RVA: 0x0008B5D0 File Offset: 0x000897D0
		private bool ShouldSerializeDefaultCellStyle()
		{
			if (!base.HasDefaultCellStyle)
			{
				return false;
			}
			DataGridViewCellStyle defaultCellStyle = this.DefaultCellStyle;
			return !defaultCellStyle.BackColor.IsEmpty || !defaultCellStyle.ForeColor.IsEmpty || !defaultCellStyle.SelectionBackColor.IsEmpty || !defaultCellStyle.SelectionForeColor.IsEmpty || defaultCellStyle.Font != null || !defaultCellStyle.IsNullValueDefault || !defaultCellStyle.IsDataSourceNullValueDefault || !string.IsNullOrEmpty(defaultCellStyle.Format) || !defaultCellStyle.FormatProvider.Equals(CultureInfo.CurrentCulture) || defaultCellStyle.Alignment != DataGridViewContentAlignment.NotSet || defaultCellStyle.WrapMode != DataGridViewTriState.NotSet || defaultCellStyle.Tag != null || !defaultCellStyle.Padding.Equals(Padding.Empty);
		}

		// Token: 0x1700067B RID: 1659
		// (get) Token: 0x06001BDB RID: 7131 RVA: 0x0008B6A9 File Offset: 0x000898A9
		// (set) Token: 0x06001BDC RID: 7132 RVA: 0x0008B6B1 File Offset: 0x000898B1
		internal int DesiredFillWidth
		{
			get
			{
				return this.desiredFillWidth;
			}
			set
			{
				this.desiredFillWidth = value;
			}
		}

		// Token: 0x1700067C RID: 1660
		// (get) Token: 0x06001BDD RID: 7133 RVA: 0x0008B6BA File Offset: 0x000898BA
		// (set) Token: 0x06001BDE RID: 7134 RVA: 0x0008B6C2 File Offset: 0x000898C2
		internal int DesiredMinimumWidth
		{
			get
			{
				return this.desiredMinimumWidth;
			}
			set
			{
				this.desiredMinimumWidth = value;
			}
		}

		// Token: 0x1700067D RID: 1661
		// (get) Token: 0x06001BDF RID: 7135 RVA: 0x0008B6CB File Offset: 0x000898CB
		// (set) Token: 0x06001BE0 RID: 7136 RVA: 0x0008B6D4 File Offset: 0x000898D4
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public int DisplayIndex
		{
			get
			{
				return this.displayIndex;
			}
			set
			{
				if (this.displayIndex != value)
				{
					if (value == 2147483647)
					{
						throw new ArgumentOutOfRangeException("DisplayIndex", value, SR.GetString("DataGridViewColumn_DisplayIndexTooLarge", new object[]
						{
							int.MaxValue.ToString(CultureInfo.CurrentCulture)
						}));
					}
					if (base.DataGridView != null)
					{
						if (value < 0)
						{
							throw new ArgumentOutOfRangeException("DisplayIndex", value, SR.GetString("DataGridViewColumn_DisplayIndexNegative"));
						}
						if (value >= base.DataGridView.Columns.Count)
						{
							throw new ArgumentOutOfRangeException("DisplayIndex", value, SR.GetString("DataGridViewColumn_DisplayIndexExceedsColumnCount"));
						}
						base.DataGridView.OnColumnDisplayIndexChanging(this, value);
						this.displayIndex = value;
						try
						{
							base.DataGridView.InDisplayIndexAdjustments = true;
							base.DataGridView.OnColumnDisplayIndexChanged_PreNotification();
							base.DataGridView.OnColumnDisplayIndexChanged(this);
							base.DataGridView.OnColumnDisplayIndexChanged_PostNotification();
							return;
						}
						finally
						{
							base.DataGridView.InDisplayIndexAdjustments = false;
						}
					}
					if (value < -1)
					{
						throw new ArgumentOutOfRangeException("DisplayIndex", value, SR.GetString("DataGridViewColumn_DisplayIndexTooNegative"));
					}
					this.displayIndex = value;
				}
			}
		}

		// Token: 0x1700067E RID: 1662
		// (get) Token: 0x06001BE1 RID: 7137 RVA: 0x0008B80C File Offset: 0x00089A0C
		// (set) Token: 0x06001BE2 RID: 7138 RVA: 0x0008B81A File Offset: 0x00089A1A
		internal bool DisplayIndexHasChanged
		{
			get
			{
				return (this.flags & 16) > 0;
			}
			set
			{
				if (value)
				{
					this.flags |= 16;
					return;
				}
				this.flags = (byte)((int)this.flags & -17);
			}
		}

		// Token: 0x1700067F RID: 1663
		// (set) Token: 0x06001BE3 RID: 7139 RVA: 0x0008B840 File Offset: 0x00089A40
		internal int DisplayIndexInternal
		{
			set
			{
				this.displayIndex = value;
			}
		}

		// Token: 0x14000169 RID: 361
		// (add) Token: 0x06001BE4 RID: 7140 RVA: 0x0008B849 File Offset: 0x00089A49
		// (remove) Token: 0x06001BE5 RID: 7141 RVA: 0x0008B862 File Offset: 0x00089A62
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Advanced)]
		public event EventHandler Disposed
		{
			add
			{
				this.disposed = (EventHandler)Delegate.Combine(this.disposed, value);
			}
			remove
			{
				this.disposed = (EventHandler)Delegate.Remove(this.disposed, value);
			}
		}

		// Token: 0x17000680 RID: 1664
		// (get) Token: 0x06001BE6 RID: 7142 RVA: 0x0008B87B File Offset: 0x00089A7B
		// (set) Token: 0x06001BE7 RID: 7143 RVA: 0x0008B883 File Offset: 0x00089A83
		[DefaultValue(0)]
		[SRCategory("CatLayout")]
		[SRDescription("DataGridView_ColumnDividerWidthDescr")]
		public int DividerWidth
		{
			get
			{
				return base.DividerThickness;
			}
			set
			{
				base.DividerThickness = value;
			}
		}

		// Token: 0x17000681 RID: 1665
		// (get) Token: 0x06001BE8 RID: 7144 RVA: 0x0008B88C File Offset: 0x00089A8C
		// (set) Token: 0x06001BE9 RID: 7145 RVA: 0x0008B894 File Offset: 0x00089A94
		[SRCategory("CatLayout")]
		[DefaultValue(100f)]
		[SRDescription("DataGridViewColumn_FillWeightDescr")]
		public float FillWeight
		{
			get
			{
				return this.fillWeight;
			}
			set
			{
				if (value <= 0f)
				{
					throw new ArgumentOutOfRangeException("FillWeight", SR.GetString("InvalidLowBoundArgument", new object[]
					{
						"FillWeight",
						value.ToString(CultureInfo.CurrentCulture),
						0.ToString(CultureInfo.CurrentCulture)
					}));
				}
				if (value > 65535f)
				{
					throw new ArgumentOutOfRangeException("FillWeight", SR.GetString("InvalidHighBoundArgumentEx", new object[]
					{
						"FillWeight",
						value.ToString(CultureInfo.CurrentCulture),
						ushort.MaxValue.ToString(CultureInfo.CurrentCulture)
					}));
				}
				if (base.DataGridView != null)
				{
					base.DataGridView.OnColumnFillWeightChanging(this, value);
					this.fillWeight = value;
					base.DataGridView.OnColumnFillWeightChanged(this);
					return;
				}
				this.fillWeight = value;
			}
		}

		// Token: 0x17000682 RID: 1666
		// (set) Token: 0x06001BEA RID: 7146 RVA: 0x0008B96B File Offset: 0x00089B6B
		internal float FillWeightInternal
		{
			set
			{
				this.fillWeight = value;
			}
		}

		// Token: 0x17000683 RID: 1667
		// (get) Token: 0x06001BEB RID: 7147 RVA: 0x0008B974 File Offset: 0x00089B74
		// (set) Token: 0x06001BEC RID: 7148 RVA: 0x0008B97C File Offset: 0x00089B7C
		[DefaultValue(false)]
		[RefreshProperties(RefreshProperties.All)]
		[SRCategory("CatLayout")]
		[SRDescription("DataGridView_ColumnFrozenDescr")]
		public override bool Frozen
		{
			get
			{
				return base.Frozen;
			}
			set
			{
				base.Frozen = value;
			}
		}

		// Token: 0x17000684 RID: 1668
		// (get) Token: 0x06001BED RID: 7149 RVA: 0x0008B985 File Offset: 0x00089B85
		// (set) Token: 0x06001BEE RID: 7150 RVA: 0x0008B992 File Offset: 0x00089B92
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public DataGridViewColumnHeaderCell HeaderCell
		{
			get
			{
				return (DataGridViewColumnHeaderCell)base.HeaderCellCore;
			}
			set
			{
				base.HeaderCellCore = value;
			}
		}

		// Token: 0x17000685 RID: 1669
		// (get) Token: 0x06001BEF RID: 7151 RVA: 0x0008B99C File Offset: 0x00089B9C
		// (set) Token: 0x06001BF0 RID: 7152 RVA: 0x0008B9D4 File Offset: 0x00089BD4
		[SRCategory("CatAppearance")]
		[SRDescription("DataGridView_ColumnHeaderTextDescr")]
		[Localizable(true)]
		public string HeaderText
		{
			get
			{
				if (!base.HasHeaderCell)
				{
					return string.Empty;
				}
				string text = this.HeaderCell.Value as string;
				if (text != null)
				{
					return text;
				}
				return string.Empty;
			}
			set
			{
				if ((value != null || base.HasHeaderCell) && this.HeaderCell.ValueType != null && this.HeaderCell.ValueType.IsAssignableFrom(typeof(string)))
				{
					this.HeaderCell.Value = value;
				}
			}
		}

		// Token: 0x06001BF1 RID: 7153 RVA: 0x0008BA27 File Offset: 0x00089C27
		private bool ShouldSerializeHeaderText()
		{
			return base.HasHeaderCell && this.HeaderCell.ContainsLocalValue;
		}

		// Token: 0x17000686 RID: 1670
		// (get) Token: 0x06001BF2 RID: 7154 RVA: 0x0008BA3E File Offset: 0x00089C3E
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Advanced)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public DataGridViewAutoSizeColumnMode InheritedAutoSizeMode
		{
			get
			{
				return this.GetInheritedAutoSizeMode(base.DataGridView);
			}
		}

		// Token: 0x17000687 RID: 1671
		// (get) Token: 0x06001BF3 RID: 7155 RVA: 0x0008BA4C File Offset: 0x00089C4C
		[Browsable(false)]
		public override DataGridViewCellStyle InheritedStyle
		{
			get
			{
				DataGridViewCellStyle dataGridViewCellStyle = null;
				if (base.HasDefaultCellStyle)
				{
					dataGridViewCellStyle = this.DefaultCellStyle;
				}
				if (base.DataGridView == null)
				{
					return dataGridViewCellStyle;
				}
				DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
				DataGridViewCellStyle defaultCellStyle = base.DataGridView.DefaultCellStyle;
				if (dataGridViewCellStyle != null && !dataGridViewCellStyle.BackColor.IsEmpty)
				{
					dataGridViewCellStyle2.BackColor = dataGridViewCellStyle.BackColor;
				}
				else
				{
					dataGridViewCellStyle2.BackColor = defaultCellStyle.BackColor;
				}
				if (dataGridViewCellStyle != null && !dataGridViewCellStyle.ForeColor.IsEmpty)
				{
					dataGridViewCellStyle2.ForeColor = dataGridViewCellStyle.ForeColor;
				}
				else
				{
					dataGridViewCellStyle2.ForeColor = defaultCellStyle.ForeColor;
				}
				if (dataGridViewCellStyle != null && !dataGridViewCellStyle.SelectionBackColor.IsEmpty)
				{
					dataGridViewCellStyle2.SelectionBackColor = dataGridViewCellStyle.SelectionBackColor;
				}
				else
				{
					dataGridViewCellStyle2.SelectionBackColor = defaultCellStyle.SelectionBackColor;
				}
				if (dataGridViewCellStyle != null && !dataGridViewCellStyle.SelectionForeColor.IsEmpty)
				{
					dataGridViewCellStyle2.SelectionForeColor = dataGridViewCellStyle.SelectionForeColor;
				}
				else
				{
					dataGridViewCellStyle2.SelectionForeColor = defaultCellStyle.SelectionForeColor;
				}
				if (dataGridViewCellStyle != null && dataGridViewCellStyle.Font != null)
				{
					dataGridViewCellStyle2.Font = dataGridViewCellStyle.Font;
				}
				else
				{
					dataGridViewCellStyle2.Font = defaultCellStyle.Font;
				}
				if (dataGridViewCellStyle != null && !dataGridViewCellStyle.IsNullValueDefault)
				{
					dataGridViewCellStyle2.NullValue = dataGridViewCellStyle.NullValue;
				}
				else
				{
					dataGridViewCellStyle2.NullValue = defaultCellStyle.NullValue;
				}
				if (dataGridViewCellStyle != null && !dataGridViewCellStyle.IsDataSourceNullValueDefault)
				{
					dataGridViewCellStyle2.DataSourceNullValue = dataGridViewCellStyle.DataSourceNullValue;
				}
				else
				{
					dataGridViewCellStyle2.DataSourceNullValue = defaultCellStyle.DataSourceNullValue;
				}
				if (dataGridViewCellStyle != null && dataGridViewCellStyle.Format.Length != 0)
				{
					dataGridViewCellStyle2.Format = dataGridViewCellStyle.Format;
				}
				else
				{
					dataGridViewCellStyle2.Format = defaultCellStyle.Format;
				}
				if (dataGridViewCellStyle != null && !dataGridViewCellStyle.IsFormatProviderDefault)
				{
					dataGridViewCellStyle2.FormatProvider = dataGridViewCellStyle.FormatProvider;
				}
				else
				{
					dataGridViewCellStyle2.FormatProvider = defaultCellStyle.FormatProvider;
				}
				if (dataGridViewCellStyle != null && dataGridViewCellStyle.Alignment != DataGridViewContentAlignment.NotSet)
				{
					dataGridViewCellStyle2.AlignmentInternal = dataGridViewCellStyle.Alignment;
				}
				else
				{
					dataGridViewCellStyle2.AlignmentInternal = defaultCellStyle.Alignment;
				}
				if (dataGridViewCellStyle != null && dataGridViewCellStyle.WrapMode != DataGridViewTriState.NotSet)
				{
					dataGridViewCellStyle2.WrapModeInternal = dataGridViewCellStyle.WrapMode;
				}
				else
				{
					dataGridViewCellStyle2.WrapModeInternal = defaultCellStyle.WrapMode;
				}
				if (dataGridViewCellStyle != null && dataGridViewCellStyle.Tag != null)
				{
					dataGridViewCellStyle2.Tag = dataGridViewCellStyle.Tag;
				}
				else
				{
					dataGridViewCellStyle2.Tag = defaultCellStyle.Tag;
				}
				if (dataGridViewCellStyle != null && dataGridViewCellStyle.Padding != Padding.Empty)
				{
					dataGridViewCellStyle2.PaddingInternal = dataGridViewCellStyle.Padding;
				}
				else
				{
					dataGridViewCellStyle2.PaddingInternal = defaultCellStyle.Padding;
				}
				return dataGridViewCellStyle2;
			}
		}

		// Token: 0x17000688 RID: 1672
		// (get) Token: 0x06001BF4 RID: 7156 RVA: 0x0008BC97 File Offset: 0x00089E97
		// (set) Token: 0x06001BF5 RID: 7157 RVA: 0x0008BCA4 File Offset: 0x00089EA4
		internal bool IsBrowsableInternal
		{
			get
			{
				return (this.flags & 8) > 0;
			}
			set
			{
				if (value)
				{
					this.flags |= 8;
					return;
				}
				this.flags = (byte)((int)this.flags & -9);
			}
		}

		// Token: 0x17000689 RID: 1673
		// (get) Token: 0x06001BF6 RID: 7158 RVA: 0x0008BCC9 File Offset: 0x00089EC9
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public bool IsDataBound
		{
			get
			{
				return this.IsDataBoundInternal;
			}
		}

		// Token: 0x1700068A RID: 1674
		// (get) Token: 0x06001BF7 RID: 7159 RVA: 0x0008BCD1 File Offset: 0x00089ED1
		// (set) Token: 0x06001BF8 RID: 7160 RVA: 0x0008BCDE File Offset: 0x00089EDE
		internal bool IsDataBoundInternal
		{
			get
			{
				return (this.flags & 4) > 0;
			}
			set
			{
				if (value)
				{
					this.flags |= 4;
					return;
				}
				this.flags = (byte)((int)this.flags & -5);
			}
		}

		// Token: 0x1700068B RID: 1675
		// (get) Token: 0x06001BF9 RID: 7161 RVA: 0x0008BD03 File Offset: 0x00089F03
		// (set) Token: 0x06001BFA RID: 7162 RVA: 0x0008BD0B File Offset: 0x00089F0B
		[DefaultValue(5)]
		[Localizable(true)]
		[SRCategory("CatLayout")]
		[SRDescription("DataGridView_ColumnMinimumWidthDescr")]
		[RefreshProperties(RefreshProperties.Repaint)]
		public int MinimumWidth
		{
			get
			{
				return base.MinimumThickness;
			}
			set
			{
				base.MinimumThickness = value;
			}
		}

		// Token: 0x1700068C RID: 1676
		// (get) Token: 0x06001BFB RID: 7163 RVA: 0x0008BD14 File Offset: 0x00089F14
		// (set) Token: 0x06001BFC RID: 7164 RVA: 0x0008BD48 File Offset: 0x00089F48
		[Browsable(false)]
		public string Name
		{
			get
			{
				if (this.Site != null && !string.IsNullOrEmpty(this.Site.Name))
				{
					this.name = this.Site.Name;
				}
				return this.name;
			}
			set
			{
				string b = this.name;
				if (string.IsNullOrEmpty(value))
				{
					this.name = string.Empty;
				}
				else
				{
					this.name = value;
				}
				if (base.DataGridView != null && !string.Equals(this.name, b, StringComparison.Ordinal))
				{
					base.DataGridView.OnColumnNameChanged(this);
				}
			}
		}

		// Token: 0x1700068D RID: 1677
		// (get) Token: 0x06001BFD RID: 7165 RVA: 0x0008BD9B File Offset: 0x00089F9B
		// (set) Token: 0x06001BFE RID: 7166 RVA: 0x0008BDA4 File Offset: 0x00089FA4
		[SRCategory("CatBehavior")]
		[SRDescription("DataGridView_ColumnReadOnlyDescr")]
		public override bool ReadOnly
		{
			get
			{
				return base.ReadOnly;
			}
			set
			{
				if (this.IsDataBound && base.DataGridView != null && base.DataGridView.DataConnection != null && this.boundColumnIndex != -1 && base.DataGridView.DataConnection.DataFieldIsReadOnly(this.boundColumnIndex) && !value)
				{
					throw new InvalidOperationException(SR.GetString("DataGridView_ColumnBoundToAReadOnlyFieldMustRemainReadOnly"));
				}
				base.ReadOnly = value;
			}
		}

		// Token: 0x1700068E RID: 1678
		// (get) Token: 0x06001BFF RID: 7167 RVA: 0x0008BE09 File Offset: 0x0008A009
		// (set) Token: 0x06001C00 RID: 7168 RVA: 0x0008BE11 File Offset: 0x0008A011
		[SRCategory("CatBehavior")]
		[SRDescription("DataGridView_ColumnResizableDescr")]
		public override DataGridViewTriState Resizable
		{
			get
			{
				return base.Resizable;
			}
			set
			{
				base.Resizable = value;
			}
		}

		// Token: 0x1700068F RID: 1679
		// (get) Token: 0x06001C01 RID: 7169 RVA: 0x0008BE1A File Offset: 0x0008A01A
		// (set) Token: 0x06001C02 RID: 7170 RVA: 0x0008BE22 File Offset: 0x0008A022
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public ISite Site
		{
			get
			{
				return this.site;
			}
			set
			{
				this.site = value;
			}
		}

		// Token: 0x17000690 RID: 1680
		// (get) Token: 0x06001C03 RID: 7171 RVA: 0x0008BE2B File Offset: 0x0008A02B
		// (set) Token: 0x06001C04 RID: 7172 RVA: 0x0008BE48 File Offset: 0x0008A048
		[DefaultValue(DataGridViewColumnSortMode.NotSortable)]
		[SRCategory("CatBehavior")]
		[SRDescription("DataGridView_ColumnSortModeDescr")]
		public DataGridViewColumnSortMode SortMode
		{
			get
			{
				if ((this.flags & 1) != 0)
				{
					return DataGridViewColumnSortMode.Automatic;
				}
				if ((this.flags & 2) != 0)
				{
					return DataGridViewColumnSortMode.Programmatic;
				}
				return DataGridViewColumnSortMode.NotSortable;
			}
			set
			{
				if (value != this.SortMode)
				{
					if (value != DataGridViewColumnSortMode.NotSortable)
					{
						if (base.DataGridView != null && !base.DataGridView.InInitialization && value == DataGridViewColumnSortMode.Automatic && (base.DataGridView.SelectionMode == DataGridViewSelectionMode.FullColumnSelect || base.DataGridView.SelectionMode == DataGridViewSelectionMode.ColumnHeaderSelect))
						{
							throw new InvalidOperationException(SR.GetString("DataGridViewColumn_SortModeAndSelectionModeClash", new object[]
							{
								value.ToString(),
								base.DataGridView.SelectionMode.ToString()
							}));
						}
						if (value == DataGridViewColumnSortMode.Automatic)
						{
							this.flags = (byte)((int)this.flags & -3);
							this.flags |= 1;
						}
						else
						{
							this.flags = (byte)((int)this.flags & -2);
							this.flags |= 2;
						}
					}
					else
					{
						this.flags = (byte)((int)this.flags & -2);
						this.flags = (byte)((int)this.flags & -3);
					}
					if (base.DataGridView != null)
					{
						base.DataGridView.OnColumnSortModeChanged(this);
					}
				}
			}
		}

		// Token: 0x17000691 RID: 1681
		// (get) Token: 0x06001C05 RID: 7173 RVA: 0x0008BF58 File Offset: 0x0008A158
		// (set) Token: 0x06001C06 RID: 7174 RVA: 0x0008BF65 File Offset: 0x0008A165
		[DefaultValue("")]
		[Localizable(true)]
		[SRCategory("CatAppearance")]
		[SRDescription("DataGridView_ColumnToolTipTextDescr")]
		public string ToolTipText
		{
			get
			{
				return this.HeaderCell.ToolTipText;
			}
			set
			{
				if (string.Compare(this.ToolTipText, value, false, CultureInfo.InvariantCulture) != 0)
				{
					this.HeaderCell.ToolTipText = value;
					if (base.DataGridView != null)
					{
						base.DataGridView.OnColumnToolTipTextChanged(this);
					}
				}
			}
		}

		// Token: 0x17000692 RID: 1682
		// (get) Token: 0x06001C07 RID: 7175 RVA: 0x0008BF9B File Offset: 0x0008A19B
		// (set) Token: 0x06001C08 RID: 7176 RVA: 0x0008BFA3 File Offset: 0x0008A1A3
		internal float UsedFillWeight
		{
			get
			{
				return this.usedFillWeight;
			}
			set
			{
				this.usedFillWeight = value;
			}
		}

		// Token: 0x17000693 RID: 1683
		// (get) Token: 0x06001C09 RID: 7177 RVA: 0x0008BFAC File Offset: 0x0008A1AC
		// (set) Token: 0x06001C0A RID: 7178 RVA: 0x0008BFC3 File Offset: 0x0008A1C3
		[Browsable(false)]
		[DefaultValue(null)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public Type ValueType
		{
			get
			{
				return (Type)base.Properties.GetObject(DataGridViewColumn.PropDataGridViewColumnValueType);
			}
			set
			{
				base.Properties.SetObject(DataGridViewColumn.PropDataGridViewColumnValueType, value);
			}
		}

		// Token: 0x17000694 RID: 1684
		// (get) Token: 0x06001C0B RID: 7179 RVA: 0x0008BFD6 File Offset: 0x0008A1D6
		// (set) Token: 0x06001C0C RID: 7180 RVA: 0x0008BFDE File Offset: 0x0008A1DE
		[DefaultValue(true)]
		[Localizable(true)]
		[SRCategory("CatAppearance")]
		[SRDescription("DataGridView_ColumnVisibleDescr")]
		public override bool Visible
		{
			get
			{
				return base.Visible;
			}
			set
			{
				base.Visible = value;
			}
		}

		// Token: 0x17000695 RID: 1685
		// (get) Token: 0x06001C0D RID: 7181 RVA: 0x0008BFE7 File Offset: 0x0008A1E7
		// (set) Token: 0x06001C0E RID: 7182 RVA: 0x0008BFEF File Offset: 0x0008A1EF
		[SRCategory("CatLayout")]
		[Localizable(true)]
		[SRDescription("DataGridView_ColumnWidthDescr")]
		[RefreshProperties(RefreshProperties.Repaint)]
		public int Width
		{
			get
			{
				return base.Thickness;
			}
			set
			{
				base.Thickness = value;
			}
		}

		// Token: 0x06001C0F RID: 7183 RVA: 0x0008BFF8 File Offset: 0x0008A1F8
		public override object Clone()
		{
			DataGridViewColumn dataGridViewColumn = (DataGridViewColumn)Activator.CreateInstance(base.GetType());
			if (dataGridViewColumn != null)
			{
				this.CloneInternal(dataGridViewColumn);
			}
			return dataGridViewColumn;
		}

		// Token: 0x06001C10 RID: 7184 RVA: 0x0008C024 File Offset: 0x0008A224
		internal void CloneInternal(DataGridViewColumn dataGridViewColumn)
		{
			base.CloneInternal(dataGridViewColumn);
			dataGridViewColumn.name = this.Name;
			dataGridViewColumn.displayIndex = -1;
			dataGridViewColumn.HeaderText = this.HeaderText;
			dataGridViewColumn.DataPropertyName = this.DataPropertyName;
			if (dataGridViewColumn.CellTemplate != null)
			{
				dataGridViewColumn.cellTemplate = (DataGridViewCell)this.CellTemplate.Clone();
			}
			else
			{
				dataGridViewColumn.cellTemplate = null;
			}
			if (base.HasHeaderCell)
			{
				dataGridViewColumn.HeaderCell = (DataGridViewColumnHeaderCell)this.HeaderCell.Clone();
			}
			dataGridViewColumn.AutoSizeMode = this.AutoSizeMode;
			dataGridViewColumn.SortMode = this.SortMode;
			dataGridViewColumn.FillWeightInternal = this.FillWeight;
		}

		// Token: 0x06001C11 RID: 7185 RVA: 0x0008C0CC File Offset: 0x0008A2CC
		protected override void Dispose(bool disposing)
		{
			try
			{
				if (disposing)
				{
					lock (this)
					{
						if (this.site != null && this.site.Container != null)
						{
							this.site.Container.Remove(this);
						}
						if (this.disposed != null)
						{
							this.disposed(this, EventArgs.Empty);
						}
					}
				}
			}
			finally
			{
				base.Dispose(disposing);
			}
		}

		// Token: 0x06001C12 RID: 7186 RVA: 0x0008C15C File Offset: 0x0008A35C
		internal DataGridViewAutoSizeColumnMode GetInheritedAutoSizeMode(DataGridView dataGridView)
		{
			if (dataGridView != null && this.autoSizeMode == DataGridViewAutoSizeColumnMode.NotSet)
			{
				DataGridViewAutoSizeColumnsMode autoSizeColumnsMode = dataGridView.AutoSizeColumnsMode;
				switch (autoSizeColumnsMode)
				{
				case DataGridViewAutoSizeColumnsMode.ColumnHeader:
					return DataGridViewAutoSizeColumnMode.ColumnHeader;
				case (DataGridViewAutoSizeColumnsMode)3:
				case (DataGridViewAutoSizeColumnsMode)5:
				case (DataGridViewAutoSizeColumnsMode)7:
				case (DataGridViewAutoSizeColumnsMode)9:
					break;
				case DataGridViewAutoSizeColumnsMode.AllCellsExceptHeader:
					return DataGridViewAutoSizeColumnMode.AllCellsExceptHeader;
				case DataGridViewAutoSizeColumnsMode.AllCells:
					return DataGridViewAutoSizeColumnMode.AllCells;
				case DataGridViewAutoSizeColumnsMode.DisplayedCellsExceptHeader:
					return DataGridViewAutoSizeColumnMode.DisplayedCellsExceptHeader;
				case DataGridViewAutoSizeColumnsMode.DisplayedCells:
					return DataGridViewAutoSizeColumnMode.DisplayedCells;
				default:
					if (autoSizeColumnsMode == DataGridViewAutoSizeColumnsMode.Fill)
					{
						return DataGridViewAutoSizeColumnMode.Fill;
					}
					break;
				}
				return DataGridViewAutoSizeColumnMode.None;
			}
			return this.autoSizeMode;
		}

		// Token: 0x06001C13 RID: 7187 RVA: 0x0008C1C4 File Offset: 0x0008A3C4
		public virtual int GetPreferredWidth(DataGridViewAutoSizeColumnMode autoSizeColumnMode, bool fixedHeight)
		{
			if (autoSizeColumnMode == DataGridViewAutoSizeColumnMode.NotSet || autoSizeColumnMode == DataGridViewAutoSizeColumnMode.None || autoSizeColumnMode == DataGridViewAutoSizeColumnMode.Fill)
			{
				throw new ArgumentException(SR.GetString("DataGridView_NeedColumnAutoSizingCriteria", new object[]
				{
					"autoSizeColumnMode"
				}));
			}
			switch (autoSizeColumnMode)
			{
			case DataGridViewAutoSizeColumnMode.NotSet:
			case DataGridViewAutoSizeColumnMode.None:
			case DataGridViewAutoSizeColumnMode.ColumnHeader:
			case DataGridViewAutoSizeColumnMode.AllCellsExceptHeader:
			case DataGridViewAutoSizeColumnMode.AllCells:
			case DataGridViewAutoSizeColumnMode.DisplayedCellsExceptHeader:
			case DataGridViewAutoSizeColumnMode.DisplayedCells:
				goto IL_77;
			case (DataGridViewAutoSizeColumnMode)3:
			case (DataGridViewAutoSizeColumnMode)5:
			case (DataGridViewAutoSizeColumnMode)7:
			case (DataGridViewAutoSizeColumnMode)9:
				break;
			default:
				if (autoSizeColumnMode == DataGridViewAutoSizeColumnMode.Fill)
				{
					goto IL_77;
				}
				break;
			}
			throw new InvalidEnumArgumentException("value", (int)autoSizeColumnMode, typeof(DataGridViewAutoSizeColumnMode));
			IL_77:
			DataGridView dataGridView = base.DataGridView;
			if (dataGridView == null)
			{
				return -1;
			}
			int num = 0;
			if (dataGridView.ColumnHeadersVisible && (autoSizeColumnMode & DataGridViewAutoSizeColumnMode.ColumnHeader) != DataGridViewAutoSizeColumnMode.NotSet)
			{
				int num2;
				if (fixedHeight)
				{
					num2 = this.HeaderCell.GetPreferredWidth(-1, dataGridView.ColumnHeadersHeight);
				}
				else
				{
					num2 = this.HeaderCell.GetPreferredSize(-1).Width;
				}
				if (num < num2)
				{
					num = num2;
				}
			}
			if ((autoSizeColumnMode & DataGridViewAutoSizeColumnMode.AllCellsExceptHeader) != DataGridViewAutoSizeColumnMode.NotSet)
			{
				for (int num3 = dataGridView.Rows.GetFirstRow(DataGridViewElementStates.Visible); num3 != -1; num3 = dataGridView.Rows.GetNextRow(num3, DataGridViewElementStates.Visible))
				{
					DataGridViewRow dataGridViewRow = dataGridView.Rows.SharedRow(num3);
					int num2;
					if (fixedHeight)
					{
						num2 = dataGridViewRow.Cells[base.Index].GetPreferredWidth(num3, dataGridViewRow.Thickness);
					}
					else
					{
						num2 = dataGridViewRow.Cells[base.Index].GetPreferredSize(num3).Width;
					}
					if (num < num2)
					{
						num = num2;
					}
				}
			}
			else if ((autoSizeColumnMode & DataGridViewAutoSizeColumnMode.DisplayedCellsExceptHeader) != DataGridViewAutoSizeColumnMode.NotSet)
			{
				int height = dataGridView.LayoutInfo.Data.Height;
				int num4 = 0;
				int num3 = dataGridView.Rows.GetFirstRow(DataGridViewElementStates.Frozen | DataGridViewElementStates.Visible);
				while (num3 != -1 && num4 < height)
				{
					DataGridViewRow dataGridViewRow = dataGridView.Rows.SharedRow(num3);
					int num2;
					if (fixedHeight)
					{
						num2 = dataGridViewRow.Cells[base.Index].GetPreferredWidth(num3, dataGridViewRow.Thickness);
					}
					else
					{
						num2 = dataGridViewRow.Cells[base.Index].GetPreferredSize(num3).Width;
					}
					if (num < num2)
					{
						num = num2;
					}
					num4 += dataGridViewRow.Thickness;
					num3 = dataGridView.Rows.GetNextRow(num3, DataGridViewElementStates.Frozen | DataGridViewElementStates.Visible);
				}
				if (num4 < height)
				{
					num3 = dataGridView.DisplayedBandsInfo.FirstDisplayedScrollingRow;
					while (num3 != -1 && num4 < height)
					{
						DataGridViewRow dataGridViewRow = dataGridView.Rows.SharedRow(num3);
						int num2;
						if (fixedHeight)
						{
							num2 = dataGridViewRow.Cells[base.Index].GetPreferredWidth(num3, dataGridViewRow.Thickness);
						}
						else
						{
							num2 = dataGridViewRow.Cells[base.Index].GetPreferredSize(num3).Width;
						}
						if (num < num2)
						{
							num = num2;
						}
						num4 += dataGridViewRow.Thickness;
						num3 = dataGridView.Rows.GetNextRow(num3, DataGridViewElementStates.Visible);
					}
				}
			}
			return num;
		}

		// Token: 0x06001C14 RID: 7188 RVA: 0x0008C484 File Offset: 0x0008A684
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder(64);
			stringBuilder.Append("DataGridViewColumn { Name=");
			stringBuilder.Append(this.Name);
			stringBuilder.Append(", Index=");
			stringBuilder.Append(base.Index.ToString(CultureInfo.CurrentCulture));
			stringBuilder.Append(" }");
			return stringBuilder.ToString();
		}

		// Token: 0x04000C73 RID: 3187
		private const float DATAGRIDVIEWCOLUMN_defaultFillWeight = 100f;

		// Token: 0x04000C74 RID: 3188
		private const int DATAGRIDVIEWCOLUMN_defaultWidth = 100;

		// Token: 0x04000C75 RID: 3189
		private const int DATAGRIDVIEWCOLUMN_defaultMinColumnThickness = 5;

		// Token: 0x04000C76 RID: 3190
		private const byte DATAGRIDVIEWCOLUMN_automaticSort = 1;

		// Token: 0x04000C77 RID: 3191
		private const byte DATAGRIDVIEWCOLUMN_programmaticSort = 2;

		// Token: 0x04000C78 RID: 3192
		private const byte DATAGRIDVIEWCOLUMN_isDataBound = 4;

		// Token: 0x04000C79 RID: 3193
		private const byte DATAGRIDVIEWCOLUMN_isBrowsableInternal = 8;

		// Token: 0x04000C7A RID: 3194
		private const byte DATAGRIDVIEWCOLUMN_displayIndexHasChangedInternal = 16;

		// Token: 0x04000C7B RID: 3195
		private byte flags;

		// Token: 0x04000C7C RID: 3196
		private DataGridViewCell cellTemplate;

		// Token: 0x04000C7D RID: 3197
		private string name;

		// Token: 0x04000C7E RID: 3198
		private int displayIndex;

		// Token: 0x04000C7F RID: 3199
		private int desiredFillWidth;

		// Token: 0x04000C80 RID: 3200
		private int desiredMinimumWidth;

		// Token: 0x04000C81 RID: 3201
		private float fillWeight;

		// Token: 0x04000C82 RID: 3202
		private float usedFillWeight;

		// Token: 0x04000C83 RID: 3203
		private DataGridViewAutoSizeColumnMode autoSizeMode;

		// Token: 0x04000C84 RID: 3204
		private int boundColumnIndex = -1;

		// Token: 0x04000C85 RID: 3205
		private string dataPropertyName = string.Empty;

		// Token: 0x04000C86 RID: 3206
		private TypeConverter boundColumnConverter;

		// Token: 0x04000C87 RID: 3207
		private ISite site;

		// Token: 0x04000C88 RID: 3208
		private EventHandler disposed;

		// Token: 0x04000C89 RID: 3209
		private static readonly int PropDataGridViewColumnValueType = PropertyStore.CreateKey();
	}
}
