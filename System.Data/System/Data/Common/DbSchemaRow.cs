using System;
using System.Globalization;

namespace System.Data.Common
{
	// Token: 0x020002FC RID: 764
	internal sealed class DbSchemaRow
	{
		// Token: 0x06003098 RID: 12440 RVA: 0x00130238 File Offset: 0x0012F638
		internal static DbSchemaRow[] GetSortedSchemaRows(DataTable dataTable, bool returnProviderSpecificTypes)
		{
			DataColumn dataColumn = dataTable.Columns["SchemaMapping Unsorted Index"];
			if (dataColumn == null)
			{
				dataColumn = new DataColumn("SchemaMapping Unsorted Index", typeof(int));
				dataTable.Columns.Add(dataColumn);
			}
			int count = dataTable.Rows.Count;
			for (int i = 0; i < count; i++)
			{
				dataTable.Rows[i][dataColumn] = i;
			}
			DbSchemaTable dbSchemaTable = new DbSchemaTable(dataTable, returnProviderSpecificTypes);
			DataRow[] array = dataTable.Select(null, "ColumnOrdinal ASC", DataViewRowState.CurrentRows);
			DbSchemaRow[] array2 = new DbSchemaRow[array.Length];
			for (int j = 0; j < array.Length; j++)
			{
				array2[j] = new DbSchemaRow(dbSchemaTable, array[j]);
			}
			return array2;
		}

		// Token: 0x06003099 RID: 12441 RVA: 0x001302EC File Offset: 0x0012F6EC
		internal DbSchemaRow(DbSchemaTable schemaTable, DataRow dataRow)
		{
			this.schemaTable = schemaTable;
			this.dataRow = dataRow;
		}

		// Token: 0x170007EA RID: 2026
		// (get) Token: 0x0600309A RID: 12442 RVA: 0x00130310 File Offset: 0x0012F710
		internal DataRow DataRow
		{
			get
			{
				return this.dataRow;
			}
		}

		// Token: 0x170007EB RID: 2027
		// (get) Token: 0x0600309B RID: 12443 RVA: 0x00130324 File Offset: 0x0012F724
		internal string ColumnName
		{
			get
			{
				object value = this.dataRow[this.schemaTable.ColumnName, DataRowVersion.Default];
				if (!Convert.IsDBNull(value))
				{
					return Convert.ToString(value, CultureInfo.InvariantCulture);
				}
				return "";
			}
		}

		// Token: 0x170007EC RID: 2028
		// (get) Token: 0x0600309C RID: 12444 RVA: 0x00130368 File Offset: 0x0012F768
		internal int Size
		{
			get
			{
				object value = this.dataRow[this.schemaTable.Size, DataRowVersion.Default];
				if (!Convert.IsDBNull(value))
				{
					return Convert.ToInt32(value, CultureInfo.InvariantCulture);
				}
				return 0;
			}
		}

		// Token: 0x170007ED RID: 2029
		// (get) Token: 0x0600309D RID: 12445 RVA: 0x001303A8 File Offset: 0x0012F7A8
		internal string BaseColumnName
		{
			get
			{
				if (this.schemaTable.BaseColumnName != null)
				{
					object value = this.dataRow[this.schemaTable.BaseColumnName, DataRowVersion.Default];
					if (!Convert.IsDBNull(value))
					{
						return Convert.ToString(value, CultureInfo.InvariantCulture);
					}
				}
				return "";
			}
		}

		// Token: 0x170007EE RID: 2030
		// (get) Token: 0x0600309E RID: 12446 RVA: 0x001303F8 File Offset: 0x0012F7F8
		internal string BaseServerName
		{
			get
			{
				if (this.schemaTable.BaseServerName != null)
				{
					object value = this.dataRow[this.schemaTable.BaseServerName, DataRowVersion.Default];
					if (!Convert.IsDBNull(value))
					{
						return Convert.ToString(value, CultureInfo.InvariantCulture);
					}
				}
				return "";
			}
		}

		// Token: 0x170007EF RID: 2031
		// (get) Token: 0x0600309F RID: 12447 RVA: 0x00130448 File Offset: 0x0012F848
		internal string BaseCatalogName
		{
			get
			{
				if (this.schemaTable.BaseCatalogName != null)
				{
					object value = this.dataRow[this.schemaTable.BaseCatalogName, DataRowVersion.Default];
					if (!Convert.IsDBNull(value))
					{
						return Convert.ToString(value, CultureInfo.InvariantCulture);
					}
				}
				return "";
			}
		}

		// Token: 0x170007F0 RID: 2032
		// (get) Token: 0x060030A0 RID: 12448 RVA: 0x00130498 File Offset: 0x0012F898
		internal string BaseSchemaName
		{
			get
			{
				if (this.schemaTable.BaseSchemaName != null)
				{
					object value = this.dataRow[this.schemaTable.BaseSchemaName, DataRowVersion.Default];
					if (!Convert.IsDBNull(value))
					{
						return Convert.ToString(value, CultureInfo.InvariantCulture);
					}
				}
				return "";
			}
		}

		// Token: 0x170007F1 RID: 2033
		// (get) Token: 0x060030A1 RID: 12449 RVA: 0x001304E8 File Offset: 0x0012F8E8
		internal string BaseTableName
		{
			get
			{
				if (this.schemaTable.BaseTableName != null)
				{
					object value = this.dataRow[this.schemaTable.BaseTableName, DataRowVersion.Default];
					if (!Convert.IsDBNull(value))
					{
						return Convert.ToString(value, CultureInfo.InvariantCulture);
					}
				}
				return "";
			}
		}

		// Token: 0x170007F2 RID: 2034
		// (get) Token: 0x060030A2 RID: 12450 RVA: 0x00130538 File Offset: 0x0012F938
		internal bool IsAutoIncrement
		{
			get
			{
				if (this.schemaTable.IsAutoIncrement != null)
				{
					object value = this.dataRow[this.schemaTable.IsAutoIncrement, DataRowVersion.Default];
					if (!Convert.IsDBNull(value))
					{
						return Convert.ToBoolean(value, CultureInfo.InvariantCulture);
					}
				}
				return false;
			}
		}

		// Token: 0x170007F3 RID: 2035
		// (get) Token: 0x060030A3 RID: 12451 RVA: 0x00130584 File Offset: 0x0012F984
		internal bool IsUnique
		{
			get
			{
				if (this.schemaTable.IsUnique != null)
				{
					object value = this.dataRow[this.schemaTable.IsUnique, DataRowVersion.Default];
					if (!Convert.IsDBNull(value))
					{
						return Convert.ToBoolean(value, CultureInfo.InvariantCulture);
					}
				}
				return false;
			}
		}

		// Token: 0x170007F4 RID: 2036
		// (get) Token: 0x060030A4 RID: 12452 RVA: 0x001305D0 File Offset: 0x0012F9D0
		internal bool IsRowVersion
		{
			get
			{
				if (this.schemaTable.IsRowVersion != null)
				{
					object value = this.dataRow[this.schemaTable.IsRowVersion, DataRowVersion.Default];
					if (!Convert.IsDBNull(value))
					{
						return Convert.ToBoolean(value, CultureInfo.InvariantCulture);
					}
				}
				return false;
			}
		}

		// Token: 0x170007F5 RID: 2037
		// (get) Token: 0x060030A5 RID: 12453 RVA: 0x0013061C File Offset: 0x0012FA1C
		internal bool IsKey
		{
			get
			{
				if (this.schemaTable.IsKey != null)
				{
					object value = this.dataRow[this.schemaTable.IsKey, DataRowVersion.Default];
					if (!Convert.IsDBNull(value))
					{
						return Convert.ToBoolean(value, CultureInfo.InvariantCulture);
					}
				}
				return false;
			}
		}

		// Token: 0x170007F6 RID: 2038
		// (get) Token: 0x060030A6 RID: 12454 RVA: 0x00130668 File Offset: 0x0012FA68
		internal bool IsExpression
		{
			get
			{
				if (this.schemaTable.IsExpression != null)
				{
					object value = this.dataRow[this.schemaTable.IsExpression, DataRowVersion.Default];
					if (!Convert.IsDBNull(value))
					{
						return Convert.ToBoolean(value, CultureInfo.InvariantCulture);
					}
				}
				return false;
			}
		}

		// Token: 0x170007F7 RID: 2039
		// (get) Token: 0x060030A7 RID: 12455 RVA: 0x001306B4 File Offset: 0x0012FAB4
		internal bool IsHidden
		{
			get
			{
				if (this.schemaTable.IsHidden != null)
				{
					object value = this.dataRow[this.schemaTable.IsHidden, DataRowVersion.Default];
					if (!Convert.IsDBNull(value))
					{
						return Convert.ToBoolean(value, CultureInfo.InvariantCulture);
					}
				}
				return false;
			}
		}

		// Token: 0x170007F8 RID: 2040
		// (get) Token: 0x060030A8 RID: 12456 RVA: 0x00130700 File Offset: 0x0012FB00
		internal bool IsLong
		{
			get
			{
				if (this.schemaTable.IsLong != null)
				{
					object value = this.dataRow[this.schemaTable.IsLong, DataRowVersion.Default];
					if (!Convert.IsDBNull(value))
					{
						return Convert.ToBoolean(value, CultureInfo.InvariantCulture);
					}
				}
				return false;
			}
		}

		// Token: 0x170007F9 RID: 2041
		// (get) Token: 0x060030A9 RID: 12457 RVA: 0x0013074C File Offset: 0x0012FB4C
		internal bool IsReadOnly
		{
			get
			{
				if (this.schemaTable.IsReadOnly != null)
				{
					object value = this.dataRow[this.schemaTable.IsReadOnly, DataRowVersion.Default];
					if (!Convert.IsDBNull(value))
					{
						return Convert.ToBoolean(value, CultureInfo.InvariantCulture);
					}
				}
				return false;
			}
		}

		// Token: 0x170007FA RID: 2042
		// (get) Token: 0x060030AA RID: 12458 RVA: 0x00130798 File Offset: 0x0012FB98
		internal Type DataType
		{
			get
			{
				if (this.schemaTable.DataType != null)
				{
					object obj = this.dataRow[this.schemaTable.DataType, DataRowVersion.Default];
					if (!Convert.IsDBNull(obj))
					{
						return (Type)obj;
					}
				}
				return null;
			}
		}

		// Token: 0x170007FB RID: 2043
		// (get) Token: 0x060030AB RID: 12459 RVA: 0x001307E0 File Offset: 0x0012FBE0
		internal bool AllowDBNull
		{
			get
			{
				if (this.schemaTable.AllowDBNull != null)
				{
					object value = this.dataRow[this.schemaTable.AllowDBNull, DataRowVersion.Default];
					if (!Convert.IsDBNull(value))
					{
						return Convert.ToBoolean(value, CultureInfo.InvariantCulture);
					}
				}
				return true;
			}
		}

		// Token: 0x170007FC RID: 2044
		// (get) Token: 0x060030AC RID: 12460 RVA: 0x0013082C File Offset: 0x0012FC2C
		internal int UnsortedIndex
		{
			get
			{
				return (int)this.dataRow[this.schemaTable.UnsortedIndex, DataRowVersion.Default];
			}
		}

		// Token: 0x04001D47 RID: 7495
		internal const string SchemaMappingUnsortedIndex = "SchemaMapping Unsorted Index";

		// Token: 0x04001D48 RID: 7496
		private DbSchemaTable schemaTable;

		// Token: 0x04001D49 RID: 7497
		private DataRow dataRow;
	}
}
