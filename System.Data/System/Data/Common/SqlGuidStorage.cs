using System;
using System.Collections;
using System.Data.SqlTypes;
using System.IO;
using System.Xml;
using System.Xml.Serialization;

namespace System.Data.Common
{
	// Token: 0x0200031C RID: 796
	internal sealed class SqlGuidStorage : DataStorage
	{
		// Token: 0x0600322A RID: 12842 RVA: 0x00138BD4 File Offset: 0x00137FD4
		public SqlGuidStorage(DataColumn column) : base(column, typeof(SqlGuid), SqlGuid.Null, SqlGuid.Null, StorageType.SqlGuid)
		{
		}

		// Token: 0x0600322B RID: 12843 RVA: 0x00138C08 File Offset: 0x00138008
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
				throw ExprException.Overflow(typeof(SqlGuid));
			}
			throw ExceptionBuilder.AggregateException(kind, this.DataType);
		}

		// Token: 0x0600322C RID: 12844 RVA: 0x00138CA8 File Offset: 0x001380A8
		public override int Compare(int recordNo1, int recordNo2)
		{
			return this.values[recordNo1].CompareTo(this.values[recordNo2]);
		}

		// Token: 0x0600322D RID: 12845 RVA: 0x00138CD4 File Offset: 0x001380D4
		public override int CompareValueTo(int recordNo, object value)
		{
			return this.values[recordNo].CompareTo((SqlGuid)value);
		}

		// Token: 0x0600322E RID: 12846 RVA: 0x00138CF8 File Offset: 0x001380F8
		public override object ConvertValue(object value)
		{
			if (value != null)
			{
				return SqlConvert.ConvertToSqlGuid(value);
			}
			return this.NullValue;
		}

		// Token: 0x0600322F RID: 12847 RVA: 0x00138D1C File Offset: 0x0013811C
		public override void Copy(int recordNo1, int recordNo2)
		{
			this.values[recordNo2] = this.values[recordNo1];
		}

		// Token: 0x06003230 RID: 12848 RVA: 0x00138D44 File Offset: 0x00138144
		public override object Get(int record)
		{
			return this.values[record];
		}

		// Token: 0x06003231 RID: 12849 RVA: 0x00138D64 File Offset: 0x00138164
		public override bool IsNull(int record)
		{
			return this.values[record].IsNull;
		}

		// Token: 0x06003232 RID: 12850 RVA: 0x00138D84 File Offset: 0x00138184
		public override void Set(int record, object value)
		{
			this.values[record] = SqlConvert.ConvertToSqlGuid(value);
		}

		// Token: 0x06003233 RID: 12851 RVA: 0x00138DA4 File Offset: 0x001381A4
		public override void SetCapacity(int capacity)
		{
			SqlGuid[] destinationArray = new SqlGuid[capacity];
			if (this.values != null)
			{
				Array.Copy(this.values, 0, destinationArray, 0, Math.Min(capacity, this.values.Length));
			}
			this.values = destinationArray;
		}

		// Token: 0x06003234 RID: 12852 RVA: 0x00138DE4 File Offset: 0x001381E4
		public override object ConvertXmlToObject(string s)
		{
			SqlGuid sqlGuid = default(SqlGuid);
			string s2 = "<col>" + s + "</col>";
			StringReader input = new StringReader(s2);
			IXmlSerializable xmlSerializable = sqlGuid;
			using (XmlTextReader xmlTextReader = new XmlTextReader(input))
			{
				xmlSerializable.ReadXml(xmlTextReader);
			}
			return (SqlGuid)xmlSerializable;
		}

		// Token: 0x06003235 RID: 12853 RVA: 0x00138E5C File Offset: 0x0013825C
		public override string ConvertObjectToXml(object value)
		{
			StringWriter stringWriter = new StringWriter(base.FormatProvider);
			using (XmlTextWriter xmlTextWriter = new XmlTextWriter(stringWriter))
			{
				((IXmlSerializable)value).WriteXml(xmlTextWriter);
			}
			return stringWriter.ToString();
		}

		// Token: 0x06003236 RID: 12854 RVA: 0x00138EB8 File Offset: 0x001382B8
		protected override object GetEmptyStorage(int recordCount)
		{
			return new SqlGuid[recordCount];
		}

		// Token: 0x06003237 RID: 12855 RVA: 0x00138ECC File Offset: 0x001382CC
		protected override void CopyValue(int record, object store, BitArray nullbits, int storeIndex)
		{
			SqlGuid[] array = (SqlGuid[])store;
			array[storeIndex] = this.values[record];
			nullbits.Set(storeIndex, this.IsNull(record));
		}

		// Token: 0x06003238 RID: 12856 RVA: 0x00138F04 File Offset: 0x00138304
		protected override void SetStorage(object store, BitArray nullbits)
		{
			this.values = (SqlGuid[])store;
		}

		// Token: 0x04001DAF RID: 7599
		private SqlGuid[] values;
	}
}
