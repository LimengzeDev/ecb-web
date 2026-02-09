using System;

namespace System.Data.Common
{
	// Token: 0x020002FD RID: 765
	internal sealed class DbSchemaTable
	{
		// Token: 0x060030AD RID: 12461 RVA: 0x0013085C File Offset: 0x0012FC5C
		internal DbSchemaTable(DataTable dataTable, bool returnProviderSpecificTypes)
		{
			this.dataTable = dataTable;
			this.columns = dataTable.Columns;
			this._returnProviderSpecificTypes = returnProviderSpecificTypes;
		}

		// Token: 0x170007FD RID: 2045
		// (get) Token: 0x060030AE RID: 12462 RVA: 0x0013089C File Offset: 0x0012FC9C
		internal DataColumn ColumnName
		{
			get
			{
				return this.CachedDataColumn(DbSchemaTable.ColumnEnum.ColumnName);
			}
		}

		// Token: 0x170007FE RID: 2046
		// (get) Token: 0x060030AF RID: 12463 RVA: 0x001308B0 File Offset: 0x0012FCB0
		internal DataColumn Size
		{
			get
			{
				return this.CachedDataColumn(DbSchemaTable.ColumnEnum.ColumnSize);
			}
		}

		// Token: 0x170007FF RID: 2047
		// (get) Token: 0x060030B0 RID: 12464 RVA: 0x001308C4 File Offset: 0x0012FCC4
		internal DataColumn BaseServerName
		{
			get
			{
				return this.CachedDataColumn(DbSchemaTable.ColumnEnum.BaseServerName);
			}
		}

		// Token: 0x17000800 RID: 2048
		// (get) Token: 0x060030B1 RID: 12465 RVA: 0x001308D8 File Offset: 0x0012FCD8
		internal DataColumn BaseColumnName
		{
			get
			{
				return this.CachedDataColumn(DbSchemaTable.ColumnEnum.BaseColumnName);
			}
		}

		// Token: 0x17000801 RID: 2049
		// (get) Token: 0x060030B2 RID: 12466 RVA: 0x001308EC File Offset: 0x0012FCEC
		internal DataColumn BaseTableName
		{
			get
			{
				return this.CachedDataColumn(DbSchemaTable.ColumnEnum.BaseTableName);
			}
		}

		// Token: 0x17000802 RID: 2050
		// (get) Token: 0x060030B3 RID: 12467 RVA: 0x00130900 File Offset: 0x0012FD00
		internal DataColumn BaseCatalogName
		{
			get
			{
				return this.CachedDataColumn(DbSchemaTable.ColumnEnum.BaseCatalogName);
			}
		}

		// Token: 0x17000803 RID: 2051
		// (get) Token: 0x060030B4 RID: 12468 RVA: 0x00130914 File Offset: 0x0012FD14
		internal DataColumn BaseSchemaName
		{
			get
			{
				return this.CachedDataColumn(DbSchemaTable.ColumnEnum.BaseSchemaName);
			}
		}

		// Token: 0x17000804 RID: 2052
		// (get) Token: 0x060030B5 RID: 12469 RVA: 0x00130928 File Offset: 0x0012FD28
		internal DataColumn IsAutoIncrement
		{
			get
			{
				return this.CachedDataColumn(DbSchemaTable.ColumnEnum.IsAutoIncrement);
			}
		}

		// Token: 0x17000805 RID: 2053
		// (get) Token: 0x060030B6 RID: 12470 RVA: 0x0013093C File Offset: 0x0012FD3C
		internal DataColumn IsUnique
		{
			get
			{
				return this.CachedDataColumn(DbSchemaTable.ColumnEnum.IsUnique);
			}
		}

		// Token: 0x17000806 RID: 2054
		// (get) Token: 0x060030B7 RID: 12471 RVA: 0x00130954 File Offset: 0x0012FD54
		internal DataColumn IsKey
		{
			get
			{
				return this.CachedDataColumn(DbSchemaTable.ColumnEnum.IsKey);
			}
		}

		// Token: 0x17000807 RID: 2055
		// (get) Token: 0x060030B8 RID: 12472 RVA: 0x0013096C File Offset: 0x0012FD6C
		internal DataColumn IsRowVersion
		{
			get
			{
				return this.CachedDataColumn(DbSchemaTable.ColumnEnum.IsRowVersion);
			}
		}

		// Token: 0x17000808 RID: 2056
		// (get) Token: 0x060030B9 RID: 12473 RVA: 0x00130984 File Offset: 0x0012FD84
		internal DataColumn AllowDBNull
		{
			get
			{
				return this.CachedDataColumn(DbSchemaTable.ColumnEnum.AllowDBNull);
			}
		}

		// Token: 0x17000809 RID: 2057
		// (get) Token: 0x060030BA RID: 12474 RVA: 0x0013099C File Offset: 0x0012FD9C
		internal DataColumn IsExpression
		{
			get
			{
				return this.CachedDataColumn(DbSchemaTable.ColumnEnum.IsExpression);
			}
		}

		// Token: 0x1700080A RID: 2058
		// (get) Token: 0x060030BB RID: 12475 RVA: 0x001309B4 File Offset: 0x0012FDB4
		internal DataColumn IsHidden
		{
			get
			{
				return this.CachedDataColumn(DbSchemaTable.ColumnEnum.IsHidden);
			}
		}

		// Token: 0x1700080B RID: 2059
		// (get) Token: 0x060030BC RID: 12476 RVA: 0x001309CC File Offset: 0x0012FDCC
		internal DataColumn IsLong
		{
			get
			{
				return this.CachedDataColumn(DbSchemaTable.ColumnEnum.IsLong);
			}
		}

		// Token: 0x1700080C RID: 2060
		// (get) Token: 0x060030BD RID: 12477 RVA: 0x001309E4 File Offset: 0x0012FDE4
		internal DataColumn IsReadOnly
		{
			get
			{
				return this.CachedDataColumn(DbSchemaTable.ColumnEnum.IsReadOnly);
			}
		}

		// Token: 0x1700080D RID: 2061
		// (get) Token: 0x060030BE RID: 12478 RVA: 0x001309FC File Offset: 0x0012FDFC
		internal DataColumn UnsortedIndex
		{
			get
			{
				return this.CachedDataColumn(DbSchemaTable.ColumnEnum.SchemaMappingUnsortedIndex);
			}
		}

		// Token: 0x1700080E RID: 2062
		// (get) Token: 0x060030BF RID: 12479 RVA: 0x00130A14 File Offset: 0x0012FE14
		internal DataColumn DataType
		{
			get
			{
				if (this._returnProviderSpecificTypes)
				{
					return this.CachedDataColumn(DbSchemaTable.ColumnEnum.ProviderSpecificDataType, DbSchemaTable.ColumnEnum.DataType);
				}
				return this.CachedDataColumn(DbSchemaTable.ColumnEnum.DataType);
			}
		}

		// Token: 0x060030C0 RID: 12480 RVA: 0x00130A3C File Offset: 0x0012FE3C
		private DataColumn CachedDataColumn(DbSchemaTable.ColumnEnum column)
		{
			return this.CachedDataColumn(column, column);
		}

		// Token: 0x060030C1 RID: 12481 RVA: 0x00130A54 File Offset: 0x0012FE54
		private DataColumn CachedDataColumn(DbSchemaTable.ColumnEnum column, DbSchemaTable.ColumnEnum column2)
		{
			DataColumn dataColumn = this.columnCache[(int)column];
			if (dataColumn == null)
			{
				int num = this.columns.IndexOf(DbSchemaTable.DBCOLUMN_NAME[(int)column]);
				if (-1 == num && column != column2)
				{
					num = this.columns.IndexOf(DbSchemaTable.DBCOLUMN_NAME[(int)column2]);
				}
				if (-1 != num)
				{
					dataColumn = this.columns[num];
					this.columnCache[(int)column] = dataColumn;
				}
			}
			return dataColumn;
		}

		// Token: 0x04001D4A RID: 7498
		private static readonly string[] DBCOLUMN_NAME = new string[]
		{
			SchemaTableColumn.ColumnName,
			SchemaTableColumn.ColumnOrdinal,
			SchemaTableColumn.ColumnSize,
			SchemaTableOptionalColumn.BaseServerName,
			SchemaTableOptionalColumn.BaseCatalogName,
			SchemaTableColumn.BaseColumnName,
			SchemaTableColumn.BaseSchemaName,
			SchemaTableColumn.BaseTableName,
			SchemaTableOptionalColumn.IsAutoIncrement,
			SchemaTableColumn.IsUnique,
			SchemaTableColumn.IsKey,
			SchemaTableOptionalColumn.IsRowVersion,
			SchemaTableColumn.DataType,
			SchemaTableOptionalColumn.ProviderSpecificDataType,
			SchemaTableColumn.AllowDBNull,
			SchemaTableColumn.ProviderType,
			SchemaTableColumn.IsExpression,
			SchemaTableOptionalColumn.IsHidden,
			SchemaTableColumn.IsLong,
			SchemaTableOptionalColumn.IsReadOnly,
			"SchemaMapping Unsorted Index"
		};

		// Token: 0x04001D4B RID: 7499
		internal DataTable dataTable;

		// Token: 0x04001D4C RID: 7500
		private DataColumnCollection columns;

		// Token: 0x04001D4D RID: 7501
		private DataColumn[] columnCache = new DataColumn[DbSchemaTable.DBCOLUMN_NAME.Length];

		// Token: 0x04001D4E RID: 7502
		private bool _returnProviderSpecificTypes;

		// Token: 0x02000445 RID: 1093
		private enum ColumnEnum
		{
			// Token: 0x04002353 RID: 9043
			ColumnName,
			// Token: 0x04002354 RID: 9044
			ColumnOrdinal,
			// Token: 0x04002355 RID: 9045
			ColumnSize,
			// Token: 0x04002356 RID: 9046
			BaseServerName,
			// Token: 0x04002357 RID: 9047
			BaseCatalogName,
			// Token: 0x04002358 RID: 9048
			BaseColumnName,
			// Token: 0x04002359 RID: 9049
			BaseSchemaName,
			// Token: 0x0400235A RID: 9050
			BaseTableName,
			// Token: 0x0400235B RID: 9051
			IsAutoIncrement,
			// Token: 0x0400235C RID: 9052
			IsUnique,
			// Token: 0x0400235D RID: 9053
			IsKey,
			// Token: 0x0400235E RID: 9054
			IsRowVersion,
			// Token: 0x0400235F RID: 9055
			DataType,
			// Token: 0x04002360 RID: 9056
			ProviderSpecificDataType,
			// Token: 0x04002361 RID: 9057
			AllowDBNull,
			// Token: 0x04002362 RID: 9058
			ProviderType,
			// Token: 0x04002363 RID: 9059
			IsExpression,
			// Token: 0x04002364 RID: 9060
			IsHidden,
			// Token: 0x04002365 RID: 9061
			IsLong,
			// Token: 0x04002366 RID: 9062
			IsReadOnly,
			// Token: 0x04002367 RID: 9063
			SchemaMappingUnsortedIndex
		}
	}
}
