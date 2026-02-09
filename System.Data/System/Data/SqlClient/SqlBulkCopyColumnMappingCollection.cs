using System;
using System.Collections;
using System.Data.Common;

namespace System.Data.SqlClient
{
	// Token: 0x020001AB RID: 427
	public sealed class SqlBulkCopyColumnMappingCollection : CollectionBase
	{
		// Token: 0x06001911 RID: 6417 RVA: 0x000B2D44 File Offset: 0x000B2144
		internal SqlBulkCopyColumnMappingCollection()
		{
		}

		// Token: 0x17000386 RID: 902
		public SqlBulkCopyColumnMapping this[int index]
		{
			get
			{
				return (SqlBulkCopyColumnMapping)base.List[index];
			}
		}

		// Token: 0x17000387 RID: 903
		// (get) Token: 0x06001913 RID: 6419 RVA: 0x000B2D78 File Offset: 0x000B2178
		// (set) Token: 0x06001914 RID: 6420 RVA: 0x000B2D8C File Offset: 0x000B218C
		internal bool ReadOnly
		{
			get
			{
				return this._readOnly;
			}
			set
			{
				this._readOnly = value;
			}
		}

		// Token: 0x06001915 RID: 6421 RVA: 0x000B2DA0 File Offset: 0x000B21A0
		public SqlBulkCopyColumnMapping Add(SqlBulkCopyColumnMapping bulkCopyColumnMapping)
		{
			this.AssertWriteAccess();
			if ((ADP.IsEmpty(bulkCopyColumnMapping.SourceColumn) && bulkCopyColumnMapping.SourceOrdinal == -1) || (ADP.IsEmpty(bulkCopyColumnMapping.DestinationColumn) && bulkCopyColumnMapping.DestinationOrdinal == -1))
			{
				throw SQL.BulkLoadNonMatchingColumnMapping();
			}
			base.InnerList.Add(bulkCopyColumnMapping);
			return bulkCopyColumnMapping;
		}

		// Token: 0x06001916 RID: 6422 RVA: 0x000B2DF4 File Offset: 0x000B21F4
		public SqlBulkCopyColumnMapping Add(string sourceColumn, string destinationColumn)
		{
			this.AssertWriteAccess();
			SqlBulkCopyColumnMapping bulkCopyColumnMapping = new SqlBulkCopyColumnMapping(sourceColumn, destinationColumn);
			return this.Add(bulkCopyColumnMapping);
		}

		// Token: 0x06001917 RID: 6423 RVA: 0x000B2E18 File Offset: 0x000B2218
		public SqlBulkCopyColumnMapping Add(int sourceColumnIndex, string destinationColumn)
		{
			this.AssertWriteAccess();
			SqlBulkCopyColumnMapping bulkCopyColumnMapping = new SqlBulkCopyColumnMapping(sourceColumnIndex, destinationColumn);
			return this.Add(bulkCopyColumnMapping);
		}

		// Token: 0x06001918 RID: 6424 RVA: 0x000B2E3C File Offset: 0x000B223C
		public SqlBulkCopyColumnMapping Add(string sourceColumn, int destinationColumnIndex)
		{
			this.AssertWriteAccess();
			SqlBulkCopyColumnMapping bulkCopyColumnMapping = new SqlBulkCopyColumnMapping(sourceColumn, destinationColumnIndex);
			return this.Add(bulkCopyColumnMapping);
		}

		// Token: 0x06001919 RID: 6425 RVA: 0x000B2E60 File Offset: 0x000B2260
		public SqlBulkCopyColumnMapping Add(int sourceColumnIndex, int destinationColumnIndex)
		{
			this.AssertWriteAccess();
			SqlBulkCopyColumnMapping bulkCopyColumnMapping = new SqlBulkCopyColumnMapping(sourceColumnIndex, destinationColumnIndex);
			return this.Add(bulkCopyColumnMapping);
		}

		// Token: 0x0600191A RID: 6426 RVA: 0x000B2E84 File Offset: 0x000B2284
		private void AssertWriteAccess()
		{
			if (this.ReadOnly)
			{
				throw SQL.BulkLoadMappingInaccessible();
			}
		}

		// Token: 0x0600191B RID: 6427 RVA: 0x000B2EA0 File Offset: 0x000B22A0
		public new void Clear()
		{
			this.AssertWriteAccess();
			base.Clear();
		}

		// Token: 0x0600191C RID: 6428 RVA: 0x000B2EBC File Offset: 0x000B22BC
		public bool Contains(SqlBulkCopyColumnMapping value)
		{
			return -1 != base.InnerList.IndexOf(value);
		}

		// Token: 0x0600191D RID: 6429 RVA: 0x000B2EDC File Offset: 0x000B22DC
		public void CopyTo(SqlBulkCopyColumnMapping[] array, int index)
		{
			base.InnerList.CopyTo(array, index);
		}

		// Token: 0x0600191E RID: 6430 RVA: 0x000B2EF8 File Offset: 0x000B22F8
		internal void CreateDefaultMapping(int columnCount)
		{
			for (int i = 0; i < columnCount; i++)
			{
				base.InnerList.Add(new SqlBulkCopyColumnMapping(i, i));
			}
		}

		// Token: 0x0600191F RID: 6431 RVA: 0x000B2F24 File Offset: 0x000B2324
		public int IndexOf(SqlBulkCopyColumnMapping value)
		{
			return base.InnerList.IndexOf(value);
		}

		// Token: 0x06001920 RID: 6432 RVA: 0x000B2F40 File Offset: 0x000B2340
		public void Insert(int index, SqlBulkCopyColumnMapping value)
		{
			this.AssertWriteAccess();
			base.InnerList.Insert(index, value);
		}

		// Token: 0x06001921 RID: 6433 RVA: 0x000B2F60 File Offset: 0x000B2360
		public void Remove(SqlBulkCopyColumnMapping value)
		{
			this.AssertWriteAccess();
			base.InnerList.Remove(value);
		}

		// Token: 0x06001922 RID: 6434 RVA: 0x000B2F80 File Offset: 0x000B2380
		public new void RemoveAt(int index)
		{
			this.AssertWriteAccess();
			base.RemoveAt(index);
		}

		// Token: 0x06001923 RID: 6435 RVA: 0x000B2F9C File Offset: 0x000B239C
		internal void ValidateCollection()
		{
			foreach (object obj in this)
			{
				SqlBulkCopyColumnMapping sqlBulkCopyColumnMapping = (SqlBulkCopyColumnMapping)obj;
				SqlBulkCopyColumnMappingCollection.MappingSchema mappingSchema;
				if (sqlBulkCopyColumnMapping.SourceOrdinal != -1)
				{
					if (sqlBulkCopyColumnMapping.DestinationOrdinal != -1)
					{
						mappingSchema = SqlBulkCopyColumnMappingCollection.MappingSchema.OrdinalsOrdinals;
					}
					else
					{
						mappingSchema = SqlBulkCopyColumnMappingCollection.MappingSchema.OrdinalsNames;
					}
				}
				else if (sqlBulkCopyColumnMapping.DestinationOrdinal != -1)
				{
					mappingSchema = SqlBulkCopyColumnMappingCollection.MappingSchema.NemesOrdinals;
				}
				else
				{
					mappingSchema = SqlBulkCopyColumnMappingCollection.MappingSchema.NamesNames;
				}
				if (this._mappingSchema == SqlBulkCopyColumnMappingCollection.MappingSchema.Undefined)
				{
					this._mappingSchema = mappingSchema;
				}
				else if (this._mappingSchema != mappingSchema)
				{
					throw SQL.BulkLoadMappingsNamesOrOrdinalsOnly();
				}
			}
		}

		// Token: 0x04000EEE RID: 3822
		private bool _readOnly;

		// Token: 0x04000EEF RID: 3823
		private SqlBulkCopyColumnMappingCollection.MappingSchema _mappingSchema;

		// Token: 0x0200038C RID: 908
		private enum MappingSchema
		{
			// Token: 0x04001FA5 RID: 8101
			Undefined,
			// Token: 0x04001FA6 RID: 8102
			NamesNames,
			// Token: 0x04001FA7 RID: 8103
			NemesOrdinals,
			// Token: 0x04001FA8 RID: 8104
			OrdinalsNames,
			// Token: 0x04001FA9 RID: 8105
			OrdinalsOrdinals
		}
	}
}
