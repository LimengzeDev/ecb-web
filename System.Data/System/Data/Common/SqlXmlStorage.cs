using System;
using System.Collections;
using System.Data.SqlTypes;
using System.Xml;

namespace System.Data.Common
{
	// Token: 0x02000324 RID: 804
	internal sealed class SqlXmlStorage : DataStorage
	{
		// Token: 0x060032A8 RID: 12968 RVA: 0x0013BB60 File Offset: 0x0013AF60
		public SqlXmlStorage(DataColumn column) : base(column, typeof(SqlXml), SqlXml.Null, SqlXml.Null, StorageType.Empty)
		{
		}

		// Token: 0x060032A9 RID: 12969 RVA: 0x0013BB8C File Offset: 0x0013AF8C
		public override object Aggregate(int[] records, AggregateType kind)
		{
			try
			{
				if (kind != AggregateType.First)
				{
					if (kind == AggregateType.Count)
					{
						int num = 0;
						for (int i = 0; i < records.Length; i++)
						{
							if (!this.IsNull(records[i]))
							{
								num++;
							}
						}
						return num;
					}
				}
				else
				{
					if (records.Length != 0)
					{
						return this.values[records[0]];
					}
					return null;
				}
			}
			catch (OverflowException)
			{
				throw ExprException.Overflow(typeof(SqlXml));
			}
			throw ExceptionBuilder.AggregateException(kind, this.DataType);
		}

		// Token: 0x060032AA RID: 12970 RVA: 0x0013BC20 File Offset: 0x0013B020
		public override int Compare(int recordNo1, int recordNo2)
		{
			return 0;
		}

		// Token: 0x060032AB RID: 12971 RVA: 0x0013BC30 File Offset: 0x0013B030
		public override int CompareValueTo(int recordNo, object value)
		{
			return 0;
		}

		// Token: 0x060032AC RID: 12972 RVA: 0x0013BC40 File Offset: 0x0013B040
		public override void Copy(int recordNo1, int recordNo2)
		{
			this.values[recordNo2] = this.values[recordNo1];
		}

		// Token: 0x060032AD RID: 12973 RVA: 0x0013BC60 File Offset: 0x0013B060
		public override object Get(int record)
		{
			return this.values[record];
		}

		// Token: 0x060032AE RID: 12974 RVA: 0x0013BC78 File Offset: 0x0013B078
		public override bool IsNull(int record)
		{
			return this.values[record].IsNull;
		}

		// Token: 0x060032AF RID: 12975 RVA: 0x0013BC94 File Offset: 0x0013B094
		public override void Set(int record, object value)
		{
			if (value == DBNull.Value || value == null)
			{
				this.values[record] = SqlXml.Null;
				return;
			}
			this.values[record] = (SqlXml)value;
		}

		// Token: 0x060032B0 RID: 12976 RVA: 0x0013BCC8 File Offset: 0x0013B0C8
		public override void SetCapacity(int capacity)
		{
			SqlXml[] destinationArray = new SqlXml[capacity];
			if (this.values != null)
			{
				Array.Copy(this.values, 0, destinationArray, 0, Math.Min(capacity, this.values.Length));
			}
			this.values = destinationArray;
		}

		// Token: 0x060032B1 RID: 12977 RVA: 0x0013BD08 File Offset: 0x0013B108
		public override object ConvertXmlToObject(string s)
		{
			XmlTextReader value = new XmlTextReader(s, XmlNodeType.Element, null);
			return new SqlXml(value);
		}

		// Token: 0x060032B2 RID: 12978 RVA: 0x0013BD24 File Offset: 0x0013B124
		public override string ConvertObjectToXml(object value)
		{
			SqlXml sqlXml = (SqlXml)value;
			if (sqlXml.IsNull)
			{
				return ADP.StrEmpty;
			}
			return sqlXml.Value;
		}

		// Token: 0x060032B3 RID: 12979 RVA: 0x0013BD4C File Offset: 0x0013B14C
		protected override object GetEmptyStorage(int recordCount)
		{
			return new SqlXml[recordCount];
		}

		// Token: 0x060032B4 RID: 12980 RVA: 0x0013BD60 File Offset: 0x0013B160
		protected override void CopyValue(int record, object store, BitArray nullbits, int storeIndex)
		{
			SqlXml[] array = (SqlXml[])store;
			array[storeIndex] = this.values[record];
			nullbits.Set(storeIndex, this.IsNull(record));
		}

		// Token: 0x060032B5 RID: 12981 RVA: 0x0013BD90 File Offset: 0x0013B190
		protected override void SetStorage(object store, BitArray nullbits)
		{
			this.values = (SqlXml[])store;
		}

		// Token: 0x04001DBA RID: 7610
		private SqlXml[] values;
	}
}
