using System;
using System.ComponentModel;
using System.ComponentModel.Design.Serialization;
using System.Globalization;
using System.Reflection;

namespace System.Data.Common
{
	// Token: 0x020002DB RID: 731
	[TypeConverter(typeof(DataTableMapping.DataTableMappingConverter))]
	public sealed class DataTableMapping : MarshalByRefObject, ITableMapping, ICloneable
	{
		// Token: 0x06002D96 RID: 11670 RVA: 0x001259E0 File Offset: 0x00124DE0
		public DataTableMapping()
		{
		}

		// Token: 0x06002D97 RID: 11671 RVA: 0x001259F4 File Offset: 0x00124DF4
		public DataTableMapping(string sourceTable, string dataSetTable)
		{
			this.SourceTable = sourceTable;
			this.DataSetTable = dataSetTable;
		}

		// Token: 0x06002D98 RID: 11672 RVA: 0x00125A18 File Offset: 0x00124E18
		public DataTableMapping(string sourceTable, string dataSetTable, DataColumnMapping[] columnMappings)
		{
			this.SourceTable = sourceTable;
			this.DataSetTable = dataSetTable;
			if (columnMappings != null && columnMappings.Length != 0)
			{
				this.ColumnMappings.AddRange(columnMappings);
			}
		}

		// Token: 0x17000740 RID: 1856
		// (get) Token: 0x06002D99 RID: 11673 RVA: 0x00125A4C File Offset: 0x00124E4C
		IColumnMappingCollection ITableMapping.ColumnMappings
		{
			get
			{
				return this.ColumnMappings;
			}
		}

		// Token: 0x17000741 RID: 1857
		// (get) Token: 0x06002D9A RID: 11674 RVA: 0x00125A60 File Offset: 0x00124E60
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		[ResDescription("DataTableMapping_ColumnMappings")]
		[ResCategory("DataCategory_Mapping")]
		public DataColumnMappingCollection ColumnMappings
		{
			get
			{
				DataColumnMappingCollection dataColumnMappingCollection = this._columnMappings;
				if (dataColumnMappingCollection == null)
				{
					dataColumnMappingCollection = new DataColumnMappingCollection();
					this._columnMappings = dataColumnMappingCollection;
				}
				return dataColumnMappingCollection;
			}
		}

		// Token: 0x17000742 RID: 1858
		// (get) Token: 0x06002D9B RID: 11675 RVA: 0x00125A88 File Offset: 0x00124E88
		// (set) Token: 0x06002D9C RID: 11676 RVA: 0x00125AA8 File Offset: 0x00124EA8
		[ResDescription("DataTableMapping_DataSetTable")]
		[DefaultValue("")]
		[ResCategory("DataCategory_Mapping")]
		public string DataSetTable
		{
			get
			{
				string dataSetTableName = this._dataSetTableName;
				if (dataSetTableName == null)
				{
					return ADP.StrEmpty;
				}
				return dataSetTableName;
			}
			set
			{
				this._dataSetTableName = value;
			}
		}

		// Token: 0x17000743 RID: 1859
		// (get) Token: 0x06002D9D RID: 11677 RVA: 0x00125ABC File Offset: 0x00124EBC
		// (set) Token: 0x06002D9E RID: 11678 RVA: 0x00125AD0 File Offset: 0x00124ED0
		internal DataTableMappingCollection Parent
		{
			get
			{
				return this.parent;
			}
			set
			{
				this.parent = value;
			}
		}

		// Token: 0x17000744 RID: 1860
		// (get) Token: 0x06002D9F RID: 11679 RVA: 0x00125AE4 File Offset: 0x00124EE4
		// (set) Token: 0x06002DA0 RID: 11680 RVA: 0x00125B04 File Offset: 0x00124F04
		[ResCategory("DataCategory_Mapping")]
		[DefaultValue("")]
		[ResDescription("DataTableMapping_SourceTable")]
		public string SourceTable
		{
			get
			{
				string sourceTableName = this._sourceTableName;
				if (sourceTableName == null)
				{
					return ADP.StrEmpty;
				}
				return sourceTableName;
			}
			set
			{
				if (this.Parent != null && ADP.SrcCompare(this._sourceTableName, value) != 0)
				{
					this.Parent.ValidateSourceTable(-1, value);
				}
				this._sourceTableName = value;
			}
		}

		// Token: 0x06002DA1 RID: 11681 RVA: 0x00125B3C File Offset: 0x00124F3C
		object ICloneable.Clone()
		{
			DataTableMapping dataTableMapping = new DataTableMapping();
			dataTableMapping._dataSetTableName = this._dataSetTableName;
			dataTableMapping._sourceTableName = this._sourceTableName;
			if (this._columnMappings != null && 0 < this.ColumnMappings.Count)
			{
				DataColumnMappingCollection columnMappings = dataTableMapping.ColumnMappings;
				foreach (object obj in this.ColumnMappings)
				{
					ICloneable cloneable = (ICloneable)obj;
					columnMappings.Add(cloneable.Clone());
				}
			}
			return dataTableMapping;
		}

		// Token: 0x06002DA2 RID: 11682 RVA: 0x00125BE8 File Offset: 0x00124FE8
		[EditorBrowsable(EditorBrowsableState.Advanced)]
		public DataColumn GetDataColumn(string sourceColumn, Type dataType, DataTable dataTable, MissingMappingAction mappingAction, MissingSchemaAction schemaAction)
		{
			return DataColumnMappingCollection.GetDataColumn(this._columnMappings, sourceColumn, dataType, dataTable, mappingAction, schemaAction);
		}

		// Token: 0x06002DA3 RID: 11683 RVA: 0x00125C08 File Offset: 0x00125008
		[EditorBrowsable(EditorBrowsableState.Advanced)]
		public DataColumnMapping GetColumnMappingBySchemaAction(string sourceColumn, MissingMappingAction mappingAction)
		{
			return DataColumnMappingCollection.GetColumnMappingBySchemaAction(this._columnMappings, sourceColumn, mappingAction);
		}

		// Token: 0x06002DA4 RID: 11684 RVA: 0x00125C24 File Offset: 0x00125024
		[EditorBrowsable(EditorBrowsableState.Advanced)]
		public DataTable GetDataTableBySchemaAction(DataSet dataSet, MissingSchemaAction schemaAction)
		{
			if (dataSet == null)
			{
				throw ADP.ArgumentNull("dataSet");
			}
			string dataSetTable = this.DataSetTable;
			if (ADP.IsEmpty(dataSetTable))
			{
				return null;
			}
			DataTableCollection tables = dataSet.Tables;
			int num = tables.IndexOf(dataSetTable);
			if (0 <= num && num < tables.Count)
			{
				return tables[num];
			}
			switch (schemaAction)
			{
			case MissingSchemaAction.Add:
			case MissingSchemaAction.AddWithKey:
				return new DataTable(dataSetTable);
			case MissingSchemaAction.Ignore:
				return null;
			case MissingSchemaAction.Error:
				throw ADP.MissingTableSchema(dataSetTable, this.SourceTable);
			default:
				throw ADP.InvalidMissingSchemaAction(schemaAction);
			}
		}

		// Token: 0x06002DA5 RID: 11685 RVA: 0x00125CAC File Offset: 0x001250AC
		public override string ToString()
		{
			return this.SourceTable;
		}

		// Token: 0x04001C70 RID: 7280
		private DataTableMappingCollection parent;

		// Token: 0x04001C71 RID: 7281
		private DataColumnMappingCollection _columnMappings;

		// Token: 0x04001C72 RID: 7282
		private string _dataSetTableName;

		// Token: 0x04001C73 RID: 7283
		private string _sourceTableName;

		// Token: 0x0200043D RID: 1085
		internal sealed class DataTableMappingConverter : ExpandableObjectConverter
		{
			// Token: 0x06003631 RID: 13873 RVA: 0x0014A320 File Offset: 0x00149720
			public override bool CanConvertTo(ITypeDescriptorContext context, Type destinationType)
			{
				return typeof(InstanceDescriptor) == destinationType || base.CanConvertTo(context, destinationType);
			}

			// Token: 0x06003632 RID: 13874 RVA: 0x0014A34C File Offset: 0x0014974C
			public override object ConvertTo(ITypeDescriptorContext context, CultureInfo culture, object value, Type destinationType)
			{
				if (null == destinationType)
				{
					throw ADP.ArgumentNull("destinationType");
				}
				if (typeof(InstanceDescriptor) == destinationType && value is DataTableMapping)
				{
					DataTableMapping dataTableMapping = (DataTableMapping)value;
					DataColumnMapping[] array = new DataColumnMapping[dataTableMapping.ColumnMappings.Count];
					dataTableMapping.ColumnMappings.CopyTo(array, 0);
					object[] arguments = new object[]
					{
						dataTableMapping.SourceTable,
						dataTableMapping.DataSetTable,
						array
					};
					Type[] types = new Type[]
					{
						typeof(string),
						typeof(string),
						typeof(DataColumnMapping[])
					};
					ConstructorInfo constructor = typeof(DataTableMapping).GetConstructor(types);
					return new InstanceDescriptor(constructor, arguments);
				}
				return base.ConvertTo(context, culture, value, destinationType);
			}
		}
	}
}
