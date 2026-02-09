using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.Design.Serialization;
using System.Globalization;
using System.Runtime.Serialization;
using System.Security.Permissions;
using System.Windows.Forms.Layout;

namespace System.Windows.Forms
{
	// Token: 0x02000382 RID: 898
	[TypeConverter(typeof(TableLayoutSettingsTypeConverter))]
	[Serializable]
	public sealed class TableLayoutSettings : LayoutSettings, ISerializable
	{
		// Token: 0x06003893 RID: 14483 RVA: 0x000FDD36 File Offset: 0x000FBF36
		internal TableLayoutSettings() : base(null)
		{
			this._stub = new TableLayoutSettings.TableLayoutSettingsStub();
		}

		// Token: 0x06003894 RID: 14484 RVA: 0x000A79C3 File Offset: 0x000A5BC3
		internal TableLayoutSettings(IArrangedElement owner) : base(owner)
		{
		}

		// Token: 0x06003895 RID: 14485 RVA: 0x000FDD4C File Offset: 0x000FBF4C
		internal TableLayoutSettings(SerializationInfo serializationInfo, StreamingContext context) : this()
		{
			TypeConverter converter = TypeDescriptor.GetConverter(this);
			string @string = serializationInfo.GetString("SerializedString");
			if (!string.IsNullOrEmpty(@string) && converter != null)
			{
				TableLayoutSettings tableLayoutSettings = converter.ConvertFromInvariantString(@string) as TableLayoutSettings;
				if (tableLayoutSettings != null)
				{
					this.ApplySettings(tableLayoutSettings);
				}
			}
		}

		// Token: 0x17000E1E RID: 3614
		// (get) Token: 0x06003896 RID: 14486 RVA: 0x000FD0F9 File Offset: 0x000FB2F9
		public override LayoutEngine LayoutEngine
		{
			get
			{
				return TableLayout.Instance;
			}
		}

		// Token: 0x17000E1F RID: 3615
		// (get) Token: 0x06003897 RID: 14487 RVA: 0x000FDD94 File Offset: 0x000FBF94
		private TableLayout TableLayout
		{
			get
			{
				return (TableLayout)this.LayoutEngine;
			}
		}

		// Token: 0x17000E20 RID: 3616
		// (get) Token: 0x06003898 RID: 14488 RVA: 0x000FDDA1 File Offset: 0x000FBFA1
		// (set) Token: 0x06003899 RID: 14489 RVA: 0x000FDDAC File Offset: 0x000FBFAC
		[DefaultValue(TableLayoutPanelCellBorderStyle.None)]
		[SRCategory("CatAppearance")]
		[SRDescription("TableLayoutPanelCellBorderStyleDescr")]
		internal TableLayoutPanelCellBorderStyle CellBorderStyle
		{
			get
			{
				return this._borderStyle;
			}
			set
			{
				if (!ClientUtils.IsEnumValid(value, (int)value, 0, 6))
				{
					throw new ArgumentException(SR.GetString("InvalidArgument", new object[]
					{
						"CellBorderStyle",
						value.ToString()
					}));
				}
				this._borderStyle = value;
				TableLayout.ContainerInfo containerInfo = TableLayout.GetContainerInfo(base.Owner);
				containerInfo.CellBorderWidth = TableLayoutSettings.borderStyleToOffset[(int)value];
				LayoutTransaction.DoLayout(base.Owner, base.Owner, PropertyNames.CellBorderStyle);
			}
		}

		// Token: 0x17000E21 RID: 3617
		// (get) Token: 0x0600389A RID: 14490 RVA: 0x000FDE2D File Offset: 0x000FC02D
		[DefaultValue(0)]
		internal int CellBorderWidth
		{
			get
			{
				return TableLayout.GetContainerInfo(base.Owner).CellBorderWidth;
			}
		}

		// Token: 0x17000E22 RID: 3618
		// (get) Token: 0x0600389B RID: 14491 RVA: 0x000FDE40 File Offset: 0x000FC040
		// (set) Token: 0x0600389C RID: 14492 RVA: 0x000FDE60 File Offset: 0x000FC060
		[SRDescription("GridPanelColumnsDescr")]
		[SRCategory("CatLayout")]
		[DefaultValue(0)]
		public int ColumnCount
		{
			get
			{
				TableLayout.ContainerInfo containerInfo = TableLayout.GetContainerInfo(base.Owner);
				return containerInfo.MaxColumns;
			}
			set
			{
				if (value < 0)
				{
					throw new ArgumentOutOfRangeException("ColumnCount", value, SR.GetString("InvalidLowBoundArgumentEx", new object[]
					{
						"ColumnCount",
						value.ToString(CultureInfo.CurrentCulture),
						0.ToString(CultureInfo.CurrentCulture)
					}));
				}
				TableLayout.ContainerInfo containerInfo = TableLayout.GetContainerInfo(base.Owner);
				containerInfo.MaxColumns = value;
				LayoutTransaction.DoLayout(base.Owner, base.Owner, PropertyNames.Columns);
			}
		}

		// Token: 0x17000E23 RID: 3619
		// (get) Token: 0x0600389D RID: 14493 RVA: 0x000FDEE4 File Offset: 0x000FC0E4
		// (set) Token: 0x0600389E RID: 14494 RVA: 0x000FDF04 File Offset: 0x000FC104
		[SRDescription("GridPanelRowsDescr")]
		[SRCategory("CatLayout")]
		[DefaultValue(0)]
		public int RowCount
		{
			get
			{
				TableLayout.ContainerInfo containerInfo = TableLayout.GetContainerInfo(base.Owner);
				return containerInfo.MaxRows;
			}
			set
			{
				if (value < 0)
				{
					throw new ArgumentOutOfRangeException("RowCount", value, SR.GetString("InvalidLowBoundArgumentEx", new object[]
					{
						"RowCount",
						value.ToString(CultureInfo.CurrentCulture),
						0.ToString(CultureInfo.CurrentCulture)
					}));
				}
				TableLayout.ContainerInfo containerInfo = TableLayout.GetContainerInfo(base.Owner);
				containerInfo.MaxRows = value;
				LayoutTransaction.DoLayout(base.Owner, base.Owner, PropertyNames.Rows);
			}
		}

		// Token: 0x17000E24 RID: 3620
		// (get) Token: 0x0600389F RID: 14495 RVA: 0x000FDF88 File Offset: 0x000FC188
		[SRDescription("GridPanelRowStylesDescr")]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		[SRCategory("CatLayout")]
		public TableLayoutRowStyleCollection RowStyles
		{
			get
			{
				if (this.IsStub)
				{
					return this._stub.RowStyles;
				}
				TableLayout.ContainerInfo containerInfo = TableLayout.GetContainerInfo(base.Owner);
				return containerInfo.RowStyles;
			}
		}

		// Token: 0x17000E25 RID: 3621
		// (get) Token: 0x060038A0 RID: 14496 RVA: 0x000FDFBC File Offset: 0x000FC1BC
		[SRDescription("GridPanelColumnStylesDescr")]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		[SRCategory("CatLayout")]
		public TableLayoutColumnStyleCollection ColumnStyles
		{
			get
			{
				if (this.IsStub)
				{
					return this._stub.ColumnStyles;
				}
				TableLayout.ContainerInfo containerInfo = TableLayout.GetContainerInfo(base.Owner);
				return containerInfo.ColumnStyles;
			}
		}

		// Token: 0x17000E26 RID: 3622
		// (get) Token: 0x060038A1 RID: 14497 RVA: 0x000FDFEF File Offset: 0x000FC1EF
		// (set) Token: 0x060038A2 RID: 14498 RVA: 0x000FE004 File Offset: 0x000FC204
		[SRDescription("TableLayoutPanelGrowStyleDescr")]
		[SRCategory("CatLayout")]
		[DefaultValue(TableLayoutPanelGrowStyle.AddRows)]
		public TableLayoutPanelGrowStyle GrowStyle
		{
			get
			{
				return TableLayout.GetContainerInfo(base.Owner).GrowStyle;
			}
			set
			{
				if (!ClientUtils.IsEnumValid(value, (int)value, 0, 2))
				{
					throw new ArgumentException(SR.GetString("InvalidArgument", new object[]
					{
						"GrowStyle",
						value.ToString()
					}));
				}
				TableLayout.ContainerInfo containerInfo = TableLayout.GetContainerInfo(base.Owner);
				if (containerInfo.GrowStyle != value)
				{
					containerInfo.GrowStyle = value;
					LayoutTransaction.DoLayout(base.Owner, base.Owner, PropertyNames.GrowStyle);
				}
			}
		}

		// Token: 0x17000E27 RID: 3623
		// (get) Token: 0x060038A3 RID: 14499 RVA: 0x000FE081 File Offset: 0x000FC281
		internal bool IsStub
		{
			get
			{
				return this._stub != null;
			}
		}

		// Token: 0x060038A4 RID: 14500 RVA: 0x000FE08E File Offset: 0x000FC28E
		internal void ApplySettings(TableLayoutSettings settings)
		{
			if (settings.IsStub)
			{
				if (!this.IsStub)
				{
					settings._stub.ApplySettings(this);
					return;
				}
				this._stub = settings._stub;
			}
		}

		// Token: 0x060038A5 RID: 14501 RVA: 0x000FE0BC File Offset: 0x000FC2BC
		public int GetColumnSpan(object control)
		{
			if (control == null)
			{
				throw new ArgumentNullException("control");
			}
			if (this.IsStub)
			{
				return this._stub.GetColumnSpan(control);
			}
			IArrangedElement element = this.LayoutEngine.CastToArrangedElement(control);
			return TableLayout.GetLayoutInfo(element).ColumnSpan;
		}

		// Token: 0x060038A6 RID: 14502 RVA: 0x000FE104 File Offset: 0x000FC304
		public void SetColumnSpan(object control, int value)
		{
			if (value < 1)
			{
				throw new ArgumentOutOfRangeException("ColumnSpan", SR.GetString("InvalidArgument", new object[]
				{
					"ColumnSpan",
					value.ToString(CultureInfo.CurrentCulture)
				}));
			}
			if (this.IsStub)
			{
				this._stub.SetColumnSpan(control, value);
				return;
			}
			IArrangedElement arrangedElement = this.LayoutEngine.CastToArrangedElement(control);
			if (arrangedElement.Container != null)
			{
				TableLayout.ClearCachedAssignments(TableLayout.GetContainerInfo(arrangedElement.Container));
			}
			TableLayout.GetLayoutInfo(arrangedElement).ColumnSpan = value;
			LayoutTransaction.DoLayout(arrangedElement.Container, arrangedElement, PropertyNames.ColumnSpan);
		}

		// Token: 0x060038A7 RID: 14503 RVA: 0x000FE1A0 File Offset: 0x000FC3A0
		public int GetRowSpan(object control)
		{
			if (this.IsStub)
			{
				return this._stub.GetRowSpan(control);
			}
			IArrangedElement element = this.LayoutEngine.CastToArrangedElement(control);
			return TableLayout.GetLayoutInfo(element).RowSpan;
		}

		// Token: 0x060038A8 RID: 14504 RVA: 0x000FE1DC File Offset: 0x000FC3DC
		public void SetRowSpan(object control, int value)
		{
			if (value < 1)
			{
				throw new ArgumentOutOfRangeException("RowSpan", SR.GetString("InvalidArgument", new object[]
				{
					"RowSpan",
					value.ToString(CultureInfo.CurrentCulture)
				}));
			}
			if (control == null)
			{
				throw new ArgumentNullException("control");
			}
			if (this.IsStub)
			{
				this._stub.SetRowSpan(control, value);
				return;
			}
			IArrangedElement arrangedElement = this.LayoutEngine.CastToArrangedElement(control);
			if (arrangedElement.Container != null)
			{
				TableLayout.ClearCachedAssignments(TableLayout.GetContainerInfo(arrangedElement.Container));
			}
			TableLayout.GetLayoutInfo(arrangedElement).RowSpan = value;
			LayoutTransaction.DoLayout(arrangedElement.Container, arrangedElement, PropertyNames.RowSpan);
		}

		// Token: 0x060038A9 RID: 14505 RVA: 0x000FE288 File Offset: 0x000FC488
		[SRDescription("GridPanelRowDescr")]
		[SRCategory("CatLayout")]
		[DefaultValue(-1)]
		public int GetRow(object control)
		{
			if (control == null)
			{
				throw new ArgumentNullException("control");
			}
			if (this.IsStub)
			{
				return this._stub.GetRow(control);
			}
			IArrangedElement element = this.LayoutEngine.CastToArrangedElement(control);
			TableLayout.LayoutInfo layoutInfo = TableLayout.GetLayoutInfo(element);
			return layoutInfo.RowPosition;
		}

		// Token: 0x060038AA RID: 14506 RVA: 0x000FE2D4 File Offset: 0x000FC4D4
		public void SetRow(object control, int row)
		{
			if (control == null)
			{
				throw new ArgumentNullException("control");
			}
			if (row < -1)
			{
				throw new ArgumentOutOfRangeException("Row", SR.GetString("InvalidArgument", new object[]
				{
					"Row",
					row.ToString(CultureInfo.CurrentCulture)
				}));
			}
			this.SetCellPosition(control, row, -1, true, false);
		}

		// Token: 0x060038AB RID: 14507 RVA: 0x000FE330 File Offset: 0x000FC530
		[SRDescription("TableLayoutSettingsGetCellPositionDescr")]
		[SRCategory("CatLayout")]
		[DefaultValue(-1)]
		public TableLayoutPanelCellPosition GetCellPosition(object control)
		{
			if (control == null)
			{
				throw new ArgumentNullException("control");
			}
			return new TableLayoutPanelCellPosition(this.GetColumn(control), this.GetRow(control));
		}

		// Token: 0x060038AC RID: 14508 RVA: 0x000FE353 File Offset: 0x000FC553
		[SRDescription("TableLayoutSettingsSetCellPositionDescr")]
		[SRCategory("CatLayout")]
		[DefaultValue(-1)]
		public void SetCellPosition(object control, TableLayoutPanelCellPosition cellPosition)
		{
			if (control == null)
			{
				throw new ArgumentNullException("control");
			}
			this.SetCellPosition(control, cellPosition.Row, cellPosition.Column, true, true);
		}

		// Token: 0x060038AD RID: 14509 RVA: 0x000FE37C File Offset: 0x000FC57C
		[SRDescription("GridPanelColumnDescr")]
		[SRCategory("CatLayout")]
		[DefaultValue(-1)]
		public int GetColumn(object control)
		{
			if (control == null)
			{
				throw new ArgumentNullException("control");
			}
			if (this.IsStub)
			{
				return this._stub.GetColumn(control);
			}
			IArrangedElement element = this.LayoutEngine.CastToArrangedElement(control);
			TableLayout.LayoutInfo layoutInfo = TableLayout.GetLayoutInfo(element);
			return layoutInfo.ColumnPosition;
		}

		// Token: 0x060038AE RID: 14510 RVA: 0x000FE3C8 File Offset: 0x000FC5C8
		public void SetColumn(object control, int column)
		{
			if (column < -1)
			{
				throw new ArgumentException(SR.GetString("InvalidArgument", new object[]
				{
					"Column",
					column.ToString(CultureInfo.CurrentCulture)
				}));
			}
			if (this.IsStub)
			{
				this._stub.SetColumn(control, column);
				return;
			}
			this.SetCellPosition(control, -1, column, false, true);
		}

		// Token: 0x060038AF RID: 14511 RVA: 0x000FE428 File Offset: 0x000FC628
		private void SetCellPosition(object control, int row, int column, bool rowSpecified, bool colSpecified)
		{
			if (this.IsStub)
			{
				if (colSpecified)
				{
					this._stub.SetColumn(control, column);
				}
				if (rowSpecified)
				{
					this._stub.SetRow(control, row);
					return;
				}
			}
			else
			{
				IArrangedElement arrangedElement = this.LayoutEngine.CastToArrangedElement(control);
				if (arrangedElement.Container != null)
				{
					TableLayout.ClearCachedAssignments(TableLayout.GetContainerInfo(arrangedElement.Container));
				}
				TableLayout.LayoutInfo layoutInfo = TableLayout.GetLayoutInfo(arrangedElement);
				if (colSpecified)
				{
					layoutInfo.ColumnPosition = column;
				}
				if (rowSpecified)
				{
					layoutInfo.RowPosition = row;
				}
				LayoutTransaction.DoLayout(arrangedElement.Container, arrangedElement, PropertyNames.TableIndex);
			}
		}

		// Token: 0x060038B0 RID: 14512 RVA: 0x000FE4B3 File Offset: 0x000FC6B3
		internal IArrangedElement GetControlFromPosition(int column, int row)
		{
			return this.TableLayout.GetControlFromPosition(base.Owner, column, row);
		}

		// Token: 0x060038B1 RID: 14513 RVA: 0x000FE4C8 File Offset: 0x000FC6C8
		internal TableLayoutPanelCellPosition GetPositionFromControl(IArrangedElement element)
		{
			return this.TableLayout.GetPositionFromControl(base.Owner, element);
		}

		// Token: 0x060038B2 RID: 14514 RVA: 0x000FE4DC File Offset: 0x000FC6DC
		[SecurityPermission(SecurityAction.LinkDemand, Flags = SecurityPermissionFlag.SerializationFormatter)]
		void ISerializable.GetObjectData(SerializationInfo si, StreamingContext context)
		{
			TypeConverter converter = TypeDescriptor.GetConverter(this);
			string value = (converter != null) ? converter.ConvertToInvariantString(this) : null;
			if (!string.IsNullOrEmpty(value))
			{
				si.AddValue("SerializedString", value);
			}
		}

		// Token: 0x060038B3 RID: 14515 RVA: 0x000FE514 File Offset: 0x000FC714
		internal List<TableLayoutSettings.ControlInformation> GetControlsInformation()
		{
			if (this.IsStub)
			{
				return this._stub.GetControlsInformation();
			}
			List<TableLayoutSettings.ControlInformation> list = new List<TableLayoutSettings.ControlInformation>(base.Owner.Children.Count);
			foreach (object obj in base.Owner.Children)
			{
				IArrangedElement arrangedElement = (IArrangedElement)obj;
				Control control = arrangedElement as Control;
				if (control != null)
				{
					TableLayoutSettings.ControlInformation item = default(TableLayoutSettings.ControlInformation);
					PropertyDescriptor propertyDescriptor = TypeDescriptor.GetProperties(control)["Name"];
					if (propertyDescriptor != null && propertyDescriptor.PropertyType == typeof(string))
					{
						item.Name = propertyDescriptor.GetValue(control);
					}
					item.Row = this.GetRow(control);
					item.RowSpan = this.GetRowSpan(control);
					item.Column = this.GetColumn(control);
					item.ColumnSpan = this.GetColumnSpan(control);
					list.Add(item);
				}
			}
			return list;
		}

		// Token: 0x04002271 RID: 8817
		private static int[] borderStyleToOffset = new int[]
		{
			0,
			1,
			2,
			3,
			2,
			3,
			3
		};

		// Token: 0x04002272 RID: 8818
		private TableLayoutPanelCellBorderStyle _borderStyle;

		// Token: 0x04002273 RID: 8819
		private TableLayoutSettings.TableLayoutSettingsStub _stub;

		// Token: 0x02000723 RID: 1827
		internal struct ControlInformation
		{
			// Token: 0x0600609C RID: 24732 RVA: 0x0018BE9B File Offset: 0x0018A09B
			internal ControlInformation(object name, int row, int column, int rowSpan, int columnSpan)
			{
				this.Name = name;
				this.Row = row;
				this.Column = column;
				this.RowSpan = rowSpan;
				this.ColumnSpan = columnSpan;
			}

			// Token: 0x04004155 RID: 16725
			internal object Name;

			// Token: 0x04004156 RID: 16726
			internal int Row;

			// Token: 0x04004157 RID: 16727
			internal int Column;

			// Token: 0x04004158 RID: 16728
			internal int RowSpan;

			// Token: 0x04004159 RID: 16729
			internal int ColumnSpan;
		}

		// Token: 0x02000724 RID: 1828
		private class TableLayoutSettingsStub
		{
			// Token: 0x0600609E RID: 24734 RVA: 0x0018BED4 File Offset: 0x0018A0D4
			internal void ApplySettings(TableLayoutSettings settings)
			{
				TableLayout.ContainerInfo containerInfo = TableLayout.GetContainerInfo(settings.Owner);
				Control control = containerInfo.Container as Control;
				if (control != null && this.controlsInfo != null)
				{
					foreach (object obj in this.controlsInfo.Keys)
					{
						TableLayoutSettings.ControlInformation controlInformation = this.controlsInfo[obj];
						foreach (object obj2 in control.Controls)
						{
							Control control2 = (Control)obj2;
							if (control2 != null)
							{
								string @string = null;
								PropertyDescriptor propertyDescriptor = TypeDescriptor.GetProperties(control2)["Name"];
								if (propertyDescriptor != null && propertyDescriptor.PropertyType == typeof(string))
								{
									@string = (propertyDescriptor.GetValue(control2) as string);
								}
								if (WindowsFormsUtils.SafeCompareStrings(@string, obj as string, false))
								{
									settings.SetRow(control2, controlInformation.Row);
									settings.SetColumn(control2, controlInformation.Column);
									settings.SetRowSpan(control2, controlInformation.RowSpan);
									settings.SetColumnSpan(control2, controlInformation.ColumnSpan);
									break;
								}
							}
						}
					}
				}
				containerInfo.RowStyles = this.rowStyles;
				containerInfo.ColumnStyles = this.columnStyles;
				this.columnStyles = null;
				this.rowStyles = null;
				this.isValid = false;
			}

			// Token: 0x17001715 RID: 5909
			// (get) Token: 0x0600609F RID: 24735 RVA: 0x0018C090 File Offset: 0x0018A290
			public TableLayoutColumnStyleCollection ColumnStyles
			{
				get
				{
					if (this.columnStyles == null)
					{
						this.columnStyles = new TableLayoutColumnStyleCollection();
					}
					return this.columnStyles;
				}
			}

			// Token: 0x17001716 RID: 5910
			// (get) Token: 0x060060A0 RID: 24736 RVA: 0x0018C0AB File Offset: 0x0018A2AB
			public bool IsValid
			{
				get
				{
					return this.isValid;
				}
			}

			// Token: 0x17001717 RID: 5911
			// (get) Token: 0x060060A1 RID: 24737 RVA: 0x0018C0B3 File Offset: 0x0018A2B3
			public TableLayoutRowStyleCollection RowStyles
			{
				get
				{
					if (this.rowStyles == null)
					{
						this.rowStyles = new TableLayoutRowStyleCollection();
					}
					return this.rowStyles;
				}
			}

			// Token: 0x060060A2 RID: 24738 RVA: 0x0018C0D0 File Offset: 0x0018A2D0
			internal List<TableLayoutSettings.ControlInformation> GetControlsInformation()
			{
				if (this.controlsInfo == null)
				{
					return new List<TableLayoutSettings.ControlInformation>();
				}
				List<TableLayoutSettings.ControlInformation> list = new List<TableLayoutSettings.ControlInformation>(this.controlsInfo.Count);
				foreach (object obj in this.controlsInfo.Keys)
				{
					TableLayoutSettings.ControlInformation item = this.controlsInfo[obj];
					item.Name = obj;
					list.Add(item);
				}
				return list;
			}

			// Token: 0x060060A3 RID: 24739 RVA: 0x0018C160 File Offset: 0x0018A360
			private TableLayoutSettings.ControlInformation GetControlInformation(object controlName)
			{
				if (this.controlsInfo == null)
				{
					return TableLayoutSettings.TableLayoutSettingsStub.DefaultControlInfo;
				}
				if (!this.controlsInfo.ContainsKey(controlName))
				{
					return TableLayoutSettings.TableLayoutSettingsStub.DefaultControlInfo;
				}
				return this.controlsInfo[controlName];
			}

			// Token: 0x060060A4 RID: 24740 RVA: 0x0018C190 File Offset: 0x0018A390
			public int GetColumn(object controlName)
			{
				return this.GetControlInformation(controlName).Column;
			}

			// Token: 0x060060A5 RID: 24741 RVA: 0x0018C19E File Offset: 0x0018A39E
			public int GetColumnSpan(object controlName)
			{
				return this.GetControlInformation(controlName).ColumnSpan;
			}

			// Token: 0x060060A6 RID: 24742 RVA: 0x0018C1AC File Offset: 0x0018A3AC
			public int GetRow(object controlName)
			{
				return this.GetControlInformation(controlName).Row;
			}

			// Token: 0x060060A7 RID: 24743 RVA: 0x0018C1BA File Offset: 0x0018A3BA
			public int GetRowSpan(object controlName)
			{
				return this.GetControlInformation(controlName).RowSpan;
			}

			// Token: 0x060060A8 RID: 24744 RVA: 0x0018C1C8 File Offset: 0x0018A3C8
			private void SetControlInformation(object controlName, TableLayoutSettings.ControlInformation info)
			{
				if (this.controlsInfo == null)
				{
					this.controlsInfo = new Dictionary<object, TableLayoutSettings.ControlInformation>();
				}
				this.controlsInfo[controlName] = info;
			}

			// Token: 0x060060A9 RID: 24745 RVA: 0x0018C1EC File Offset: 0x0018A3EC
			public void SetColumn(object controlName, int column)
			{
				if (this.GetColumn(controlName) != column)
				{
					TableLayoutSettings.ControlInformation controlInformation = this.GetControlInformation(controlName);
					controlInformation.Column = column;
					this.SetControlInformation(controlName, controlInformation);
				}
			}

			// Token: 0x060060AA RID: 24746 RVA: 0x0018C21C File Offset: 0x0018A41C
			public void SetColumnSpan(object controlName, int value)
			{
				if (this.GetColumnSpan(controlName) != value)
				{
					TableLayoutSettings.ControlInformation controlInformation = this.GetControlInformation(controlName);
					controlInformation.ColumnSpan = value;
					this.SetControlInformation(controlName, controlInformation);
				}
			}

			// Token: 0x060060AB RID: 24747 RVA: 0x0018C24C File Offset: 0x0018A44C
			public void SetRow(object controlName, int row)
			{
				if (this.GetRow(controlName) != row)
				{
					TableLayoutSettings.ControlInformation controlInformation = this.GetControlInformation(controlName);
					controlInformation.Row = row;
					this.SetControlInformation(controlName, controlInformation);
				}
			}

			// Token: 0x060060AC RID: 24748 RVA: 0x0018C27C File Offset: 0x0018A47C
			public void SetRowSpan(object controlName, int value)
			{
				if (this.GetRowSpan(controlName) != value)
				{
					TableLayoutSettings.ControlInformation controlInformation = this.GetControlInformation(controlName);
					controlInformation.RowSpan = value;
					this.SetControlInformation(controlName, controlInformation);
				}
			}

			// Token: 0x0400415A RID: 16730
			private static TableLayoutSettings.ControlInformation DefaultControlInfo = new TableLayoutSettings.ControlInformation(null, -1, -1, 1, 1);

			// Token: 0x0400415B RID: 16731
			private TableLayoutColumnStyleCollection columnStyles;

			// Token: 0x0400415C RID: 16732
			private TableLayoutRowStyleCollection rowStyles;

			// Token: 0x0400415D RID: 16733
			private Dictionary<object, TableLayoutSettings.ControlInformation> controlsInfo;

			// Token: 0x0400415E RID: 16734
			private bool isValid = true;
		}

		// Token: 0x02000725 RID: 1829
		internal class StyleConverter : TypeConverter
		{
			// Token: 0x060060AE RID: 24750 RVA: 0x0001F9D0 File Offset: 0x0001DBD0
			public override bool CanConvertTo(ITypeDescriptorContext context, Type destinationType)
			{
				return destinationType == typeof(InstanceDescriptor) || base.CanConvertTo(context, destinationType);
			}

			// Token: 0x060060AF RID: 24751 RVA: 0x0018C2BC File Offset: 0x0018A4BC
			public override object ConvertTo(ITypeDescriptorContext context, CultureInfo culture, object value, Type destinationType)
			{
				if (destinationType == null)
				{
					throw new ArgumentNullException("destinationType");
				}
				if (destinationType == typeof(InstanceDescriptor) && value is TableLayoutStyle)
				{
					TableLayoutStyle tableLayoutStyle = (TableLayoutStyle)value;
					SizeType sizeType = tableLayoutStyle.SizeType;
					if (sizeType == SizeType.AutoSize)
					{
						return new InstanceDescriptor(tableLayoutStyle.GetType().GetConstructor(new Type[0]), new object[0]);
					}
					if (sizeType - SizeType.Absolute <= 1)
					{
						return new InstanceDescriptor(tableLayoutStyle.GetType().GetConstructor(new Type[]
						{
							typeof(SizeType),
							typeof(int)
						}), new object[]
						{
							tableLayoutStyle.SizeType,
							tableLayoutStyle.Size
						});
					}
				}
				return base.ConvertTo(context, culture, value, destinationType);
			}
		}
	}
}
