using System;
using System.Collections;
using System.Data.SqlTypes;
using System.IO;
using System.Xml;
using System.Xml.Serialization;

namespace System.Data.Common
{
	// Token: 0x02000314 RID: 788
	internal sealed class SqlBinaryStorage : DataStorage
	{
		// Token: 0x060031B4 RID: 12724 RVA: 0x001365E4 File Offset: 0x001359E4
		public SqlBinaryStorage(DataColumn column) : base(column, typeof(SqlBinary), SqlBinary.Null, SqlBinary.Null, StorageType.SqlBinary)
		{
		}

		// Token: 0x060031B5 RID: 12725 RVA: 0x00136618 File Offset: 0x00135A18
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
				throw ExprException.Overflow(typeof(SqlBinary));
			}
			throw ExceptionBuilder.AggregateException(kind, this.DataType);
		}

		// Token: 0x060031B6 RID: 12726 RVA: 0x001366B8 File Offset: 0x00135AB8
		public override int Compare(int recordNo1, int recordNo2)
		{
			return this.values[recordNo1].CompareTo(this.values[recordNo2]);
		}

		// Token: 0x060031B7 RID: 12727 RVA: 0x001366E4 File Offset: 0x00135AE4
		public override int CompareValueTo(int recordNo, object value)
		{
			return this.values[recordNo].CompareTo((SqlBinary)value);
		}

		// Token: 0x060031B8 RID: 12728 RVA: 0x00136708 File Offset: 0x00135B08
		public override object ConvertValue(object value)
		{
			if (value != null)
			{
				return SqlConvert.ConvertToSqlBinary(value);
			}
			return this.NullValue;
		}

		// Token: 0x060031B9 RID: 12729 RVA: 0x0013672C File Offset: 0x00135B2C
		public override void Copy(int recordNo1, int recordNo2)
		{
			this.values[recordNo2] = this.values[recordNo1];
		}

		// Token: 0x060031BA RID: 12730 RVA: 0x00136754 File Offset: 0x00135B54
		public override object Get(int record)
		{
			return this.values[record];
		}

		// Token: 0x060031BB RID: 12731 RVA: 0x00136774 File Offset: 0x00135B74
		public override bool IsNull(int record)
		{
			return this.values[record].IsNull;
		}

		// Token: 0x060031BC RID: 12732 RVA: 0x00136794 File Offset: 0x00135B94
		public override void Set(int record, object value)
		{
			this.values[record] = SqlConvert.ConvertToSqlBinary(value);
		}

		// Token: 0x060031BD RID: 12733 RVA: 0x001367B4 File Offset: 0x00135BB4
		public override void SetCapacity(int capacity)
		{
			SqlBinary[] destinationArray = new SqlBinary[capacity];
			if (this.values != null)
			{
				Array.Copy(this.values, 0, destinationArray, 0, Math.Min(capacity, this.values.Length));
			}
			this.values = destinationArray;
		}

		// Token: 0x060031BE RID: 12734 RVA: 0x001367F4 File Offset: 0x00135BF4
		public override object ConvertXmlToObject(string s)
		{
			SqlBinary sqlBinary = default(SqlBinary);
			string s2 = "<col>" + s + "</col>";
			StringReader input = new StringReader(s2);
			IXmlSerializable xmlSerializable = sqlBinary;
			using (XmlTextReader xmlTextReader = new XmlTextReader(input))
			{
				xmlSerializable.ReadXml(xmlTextReader);
			}
			return (SqlBinary)xmlSerializable;
		}

		// Token: 0x060031BF RID: 12735 RVA: 0x0013686C File Offset: 0x00135C6C
		public override string ConvertObjectToXml(object value)
		{
			StringWriter stringWriter = new StringWriter(base.FormatProvider);
			using (XmlTextWriter xmlTextWriter = new XmlTextWriter(stringWriter))
			{
				((IXmlSerializable)value).WriteXml(xmlTextWriter);
			}
			return stringWriter.ToString();
		}

		// Token: 0x060031C0 RID: 12736 RVA: 0x001368C8 File Offset: 0x00135CC8
		protected override object GetEmptyStorage(int recordCount)
		{
			return new SqlBinary[recordCount];
		}

		// Token: 0x060031C1 RID: 12737 RVA: 0x001368DC File Offset: 0x00135CDC
		protected override void CopyValue(int record, object store, BitArray nullbits, int storeIndex)
		{
			SqlBinary[] array = (SqlBinary[])store;
			array[storeIndex] = this.values[record];
			nullbits.Set(storeIndex, this.IsNull(record));
		}

		// Token: 0x060031C2 RID: 12738 RVA: 0x00136914 File Offset: 0x00135D14
		protected override void SetStorage(object store, BitArray nullbits)
		{
			this.values = (SqlBinary[])store;
		}

		// Token: 0x04001DA7 RID: 7591
		private SqlBinary[] values;
	}
}
