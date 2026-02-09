using System;
using System.Collections;
using System.Data.SqlTypes;
using System.IO;
using System.Xml;
using System.Xml.Serialization;

namespace System.Data.Common
{
	// Token: 0x02000319 RID: 793
	internal sealed class SqlDateTimeStorage : DataStorage
	{
		// Token: 0x060031FD RID: 12797 RVA: 0x001379E8 File Offset: 0x00136DE8
		public SqlDateTimeStorage(DataColumn column) : base(column, typeof(SqlDateTime), SqlDateTime.Null, SqlDateTime.Null, StorageType.SqlDateTime)
		{
		}

		// Token: 0x060031FE RID: 12798 RVA: 0x00137A1C File Offset: 0x00136E1C
		public override object Aggregate(int[] records, AggregateType kind)
		{
			bool flag = false;
			try
			{
				switch (kind)
				{
				case AggregateType.Min:
				{
					SqlDateTime sqlDateTime = SqlDateTime.MaxValue;
					foreach (int num in records)
					{
						if (!this.IsNull(num))
						{
							if (SqlDateTime.LessThan(this.values[num], sqlDateTime).IsTrue)
							{
								sqlDateTime = this.values[num];
							}
							flag = true;
						}
					}
					if (flag)
					{
						return sqlDateTime;
					}
					return this.NullValue;
				}
				case AggregateType.Max:
				{
					SqlDateTime sqlDateTime2 = SqlDateTime.MinValue;
					foreach (int num2 in records)
					{
						if (!this.IsNull(num2))
						{
							if (SqlDateTime.GreaterThan(this.values[num2], sqlDateTime2).IsTrue)
							{
								sqlDateTime2 = this.values[num2];
							}
							flag = true;
						}
					}
					if (flag)
					{
						return sqlDateTime2;
					}
					return this.NullValue;
				}
				case AggregateType.First:
					if (records.Length != 0)
					{
						return this.values[records[0]];
					}
					return null;
				case AggregateType.Count:
				{
					int num3 = 0;
					for (int k = 0; k < records.Length; k++)
					{
						if (!this.IsNull(records[k]))
						{
							num3++;
						}
					}
					return num3;
				}
				}
			}
			catch (OverflowException)
			{
				throw ExprException.Overflow(typeof(SqlDateTime));
			}
			throw ExceptionBuilder.AggregateException(kind, this.DataType);
		}

		// Token: 0x060031FF RID: 12799 RVA: 0x00137BB4 File Offset: 0x00136FB4
		public override int Compare(int recordNo1, int recordNo2)
		{
			return this.values[recordNo1].CompareTo(this.values[recordNo2]);
		}

		// Token: 0x06003200 RID: 12800 RVA: 0x00137BE0 File Offset: 0x00136FE0
		public override int CompareValueTo(int recordNo, object value)
		{
			return this.values[recordNo].CompareTo((SqlDateTime)value);
		}

		// Token: 0x06003201 RID: 12801 RVA: 0x00137C04 File Offset: 0x00137004
		public override object ConvertValue(object value)
		{
			if (value != null)
			{
				return SqlConvert.ConvertToSqlDateTime(value);
			}
			return this.NullValue;
		}

		// Token: 0x06003202 RID: 12802 RVA: 0x00137C28 File Offset: 0x00137028
		public override void Copy(int recordNo1, int recordNo2)
		{
			this.values[recordNo2] = this.values[recordNo1];
		}

		// Token: 0x06003203 RID: 12803 RVA: 0x00137C50 File Offset: 0x00137050
		public override object Get(int record)
		{
			return this.values[record];
		}

		// Token: 0x06003204 RID: 12804 RVA: 0x00137C70 File Offset: 0x00137070
		public override bool IsNull(int record)
		{
			return this.values[record].IsNull;
		}

		// Token: 0x06003205 RID: 12805 RVA: 0x00137C90 File Offset: 0x00137090
		public override void Set(int record, object value)
		{
			this.values[record] = SqlConvert.ConvertToSqlDateTime(value);
		}

		// Token: 0x06003206 RID: 12806 RVA: 0x00137CB0 File Offset: 0x001370B0
		public override void SetCapacity(int capacity)
		{
			SqlDateTime[] destinationArray = new SqlDateTime[capacity];
			if (this.values != null)
			{
				Array.Copy(this.values, 0, destinationArray, 0, Math.Min(capacity, this.values.Length));
			}
			this.values = destinationArray;
		}

		// Token: 0x06003207 RID: 12807 RVA: 0x00137CF0 File Offset: 0x001370F0
		public override object ConvertXmlToObject(string s)
		{
			SqlDateTime sqlDateTime = default(SqlDateTime);
			string s2 = "<col>" + s + "</col>";
			StringReader input = new StringReader(s2);
			IXmlSerializable xmlSerializable = sqlDateTime;
			using (XmlTextReader xmlTextReader = new XmlTextReader(input))
			{
				xmlSerializable.ReadXml(xmlTextReader);
			}
			return (SqlDateTime)xmlSerializable;
		}

		// Token: 0x06003208 RID: 12808 RVA: 0x00137D68 File Offset: 0x00137168
		public override string ConvertObjectToXml(object value)
		{
			StringWriter stringWriter = new StringWriter(base.FormatProvider);
			using (XmlTextWriter xmlTextWriter = new XmlTextWriter(stringWriter))
			{
				((IXmlSerializable)value).WriteXml(xmlTextWriter);
			}
			return stringWriter.ToString();
		}

		// Token: 0x06003209 RID: 12809 RVA: 0x00137DC4 File Offset: 0x001371C4
		protected override object GetEmptyStorage(int recordCount)
		{
			return new SqlDateTime[recordCount];
		}

		// Token: 0x0600320A RID: 12810 RVA: 0x00137DD8 File Offset: 0x001371D8
		protected override void CopyValue(int record, object store, BitArray nullbits, int storeIndex)
		{
			SqlDateTime[] array = (SqlDateTime[])store;
			array[storeIndex] = this.values[record];
			nullbits.Set(record, this.IsNull(record));
		}

		// Token: 0x0600320B RID: 12811 RVA: 0x00137E10 File Offset: 0x00137210
		protected override void SetStorage(object store, BitArray nullbits)
		{
			this.values = (SqlDateTime[])store;
		}

		// Token: 0x04001DAC RID: 7596
		private SqlDateTime[] values;
	}
}
