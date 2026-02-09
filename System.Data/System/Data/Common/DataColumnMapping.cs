using System;
using System.ComponentModel;
using System.ComponentModel.Design.Serialization;
using System.Globalization;
using System.Reflection;

namespace System.Data.Common
{
	// Token: 0x020002D7 RID: 727
	[TypeConverter(typeof(DataColumnMapping.DataColumnMappingConverter))]
	public sealed class DataColumnMapping : MarshalByRefObject, IColumnMapping, ICloneable
	{
		// Token: 0x06002D26 RID: 11558 RVA: 0x001243F8 File Offset: 0x001237F8
		public DataColumnMapping()
		{
		}

		// Token: 0x06002D27 RID: 11559 RVA: 0x0012440C File Offset: 0x0012380C
		public DataColumnMapping(string sourceColumn, string dataSetColumn)
		{
			this.SourceColumn = sourceColumn;
			this.DataSetColumn = dataSetColumn;
		}

		// Token: 0x17000731 RID: 1841
		// (get) Token: 0x06002D28 RID: 11560 RVA: 0x00124430 File Offset: 0x00123830
		// (set) Token: 0x06002D29 RID: 11561 RVA: 0x00124450 File Offset: 0x00123850
		[ResCategory("DataCategory_Mapping")]
		[DefaultValue("")]
		[ResDescription("DataColumnMapping_DataSetColumn")]
		public string DataSetColumn
		{
			get
			{
				string dataSetColumnName = this._dataSetColumnName;
				if (dataSetColumnName == null)
				{
					return ADP.StrEmpty;
				}
				return dataSetColumnName;
			}
			set
			{
				this._dataSetColumnName = value;
			}
		}

		// Token: 0x17000732 RID: 1842
		// (get) Token: 0x06002D2A RID: 11562 RVA: 0x00124464 File Offset: 0x00123864
		// (set) Token: 0x06002D2B RID: 11563 RVA: 0x00124478 File Offset: 0x00123878
		internal DataColumnMappingCollection Parent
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

		// Token: 0x17000733 RID: 1843
		// (get) Token: 0x06002D2C RID: 11564 RVA: 0x0012448C File Offset: 0x0012388C
		// (set) Token: 0x06002D2D RID: 11565 RVA: 0x001244AC File Offset: 0x001238AC
		[DefaultValue("")]
		[ResCategory("DataCategory_Mapping")]
		[ResDescription("DataColumnMapping_SourceColumn")]
		public string SourceColumn
		{
			get
			{
				string sourceColumnName = this._sourceColumnName;
				if (sourceColumnName == null)
				{
					return ADP.StrEmpty;
				}
				return sourceColumnName;
			}
			set
			{
				if (this.Parent != null && ADP.SrcCompare(this._sourceColumnName, value) != 0)
				{
					this.Parent.ValidateSourceColumn(-1, value);
				}
				this._sourceColumnName = value;
			}
		}

		// Token: 0x06002D2E RID: 11566 RVA: 0x001244E4 File Offset: 0x001238E4
		object ICloneable.Clone()
		{
			return new DataColumnMapping
			{
				_sourceColumnName = this._sourceColumnName,
				_dataSetColumnName = this._dataSetColumnName
			};
		}

		// Token: 0x06002D2F RID: 11567 RVA: 0x00124510 File Offset: 0x00123910
		[EditorBrowsable(EditorBrowsableState.Advanced)]
		public DataColumn GetDataColumnBySchemaAction(DataTable dataTable, Type dataType, MissingSchemaAction schemaAction)
		{
			return DataColumnMapping.GetDataColumnBySchemaAction(this.SourceColumn, this.DataSetColumn, dataTable, dataType, schemaAction);
		}

		// Token: 0x06002D30 RID: 11568 RVA: 0x00124534 File Offset: 0x00123934
		[EditorBrowsable(EditorBrowsableState.Advanced)]
		public static DataColumn GetDataColumnBySchemaAction(string sourceColumn, string dataSetColumn, DataTable dataTable, Type dataType, MissingSchemaAction schemaAction)
		{
			if (dataTable == null)
			{
				throw ADP.ArgumentNull("dataTable");
			}
			if (ADP.IsEmpty(dataSetColumn))
			{
				return null;
			}
			DataColumnCollection columns = dataTable.Columns;
			int num = columns.IndexOf(dataSetColumn);
			if (0 > num || num >= columns.Count)
			{
				return DataColumnMapping.CreateDataColumnBySchemaAction(sourceColumn, dataSetColumn, dataTable, dataType, schemaAction);
			}
			DataColumn dataColumn = columns[num];
			if (!ADP.IsEmpty(dataColumn.Expression))
			{
				throw ADP.ColumnSchemaExpression(sourceColumn, dataSetColumn);
			}
			if (null == dataType || dataType.IsArray == dataColumn.DataType.IsArray)
			{
				return dataColumn;
			}
			throw ADP.ColumnSchemaMismatch(sourceColumn, dataType, dataColumn);
		}

		// Token: 0x06002D31 RID: 11569 RVA: 0x001245C4 File Offset: 0x001239C4
		internal static DataColumn CreateDataColumnBySchemaAction(string sourceColumn, string dataSetColumn, DataTable dataTable, Type dataType, MissingSchemaAction schemaAction)
		{
			if (ADP.IsEmpty(dataSetColumn))
			{
				return null;
			}
			switch (schemaAction)
			{
			case MissingSchemaAction.Add:
			case MissingSchemaAction.AddWithKey:
				return new DataColumn(dataSetColumn, dataType);
			case MissingSchemaAction.Ignore:
				return null;
			case MissingSchemaAction.Error:
				throw ADP.ColumnSchemaMissing(dataSetColumn, dataTable.TableName, sourceColumn);
			default:
				throw ADP.InvalidMissingSchemaAction(schemaAction);
			}
		}

		// Token: 0x06002D32 RID: 11570 RVA: 0x00124618 File Offset: 0x00123A18
		public override string ToString()
		{
			return this.SourceColumn;
		}

		// Token: 0x04001C34 RID: 7220
		private DataColumnMappingCollection parent;

		// Token: 0x04001C35 RID: 7221
		private string _dataSetColumnName;

		// Token: 0x04001C36 RID: 7222
		private string _sourceColumnName;

		// Token: 0x0200043C RID: 1084
		internal sealed class DataColumnMappingConverter : ExpandableObjectConverter
		{
			// Token: 0x0600362E RID: 13870 RVA: 0x0014A23C File Offset: 0x0014963C
			public override bool CanConvertTo(ITypeDescriptorContext context, Type destinationType)
			{
				return typeof(InstanceDescriptor) == destinationType || base.CanConvertTo(context, destinationType);
			}

			// Token: 0x0600362F RID: 13871 RVA: 0x0014A268 File Offset: 0x00149668
			public override object ConvertTo(ITypeDescriptorContext context, CultureInfo culture, object value, Type destinationType)
			{
				if (null == destinationType)
				{
					throw ADP.ArgumentNull("destinationType");
				}
				if (typeof(InstanceDescriptor) == destinationType && value is DataColumnMapping)
				{
					DataColumnMapping dataColumnMapping = (DataColumnMapping)value;
					object[] arguments = new object[]
					{
						dataColumnMapping.SourceColumn,
						dataColumnMapping.DataSetColumn
					};
					Type[] types = new Type[]
					{
						typeof(string),
						typeof(string)
					};
					ConstructorInfo constructor = typeof(DataColumnMapping).GetConstructor(types);
					return new InstanceDescriptor(constructor, arguments);
				}
				return base.ConvertTo(context, culture, value, destinationType);
			}
		}
	}
}
