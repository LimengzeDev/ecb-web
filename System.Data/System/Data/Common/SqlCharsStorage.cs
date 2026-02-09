using System;
using System.Collections;
using System.Data.SqlTypes;
using System.IO;
using System.Xml;
using System.Xml.Serialization;

namespace System.Data.Common
{
	// Token: 0x02000318 RID: 792
	internal sealed class SqlCharsStorage : DataStorage
	{
		// Token: 0x060031EF RID: 12783 RVA: 0x0013770C File Offset: 0x00136B0C
		public SqlCharsStorage(DataColumn column) : base(column, typeof(SqlChars), SqlChars.Null, SqlChars.Null, StorageType.SqlChars)
		{
		}

		// Token: 0x060031F0 RID: 12784 RVA: 0x00137738 File Offset: 0x00136B38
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
				throw ExprException.Overflow(typeof(SqlChars));
			}
			throw ExceptionBuilder.AggregateException(kind, this.DataType);
		}

		// Token: 0x060031F1 RID: 12785 RVA: 0x001377CC File Offset: 0x00136BCC
		public override int Compare(int recordNo1, int recordNo2)
		{
			return 0;
		}

		// Token: 0x060031F2 RID: 12786 RVA: 0x001377DC File Offset: 0x00136BDC
		public override int CompareValueTo(int recordNo, object value)
		{
			return 0;
		}

		// Token: 0x060031F3 RID: 12787 RVA: 0x001377EC File Offset: 0x00136BEC
		public override void Copy(int recordNo1, int recordNo2)
		{
			this.values[recordNo2] = this.values[recordNo1];
		}

		// Token: 0x060031F4 RID: 12788 RVA: 0x0013780C File Offset: 0x00136C0C
		public override object Get(int record)
		{
			return this.values[record];
		}

		// Token: 0x060031F5 RID: 12789 RVA: 0x00137824 File Offset: 0x00136C24
		public override bool IsNull(int record)
		{
			return this.values[record].IsNull;
		}

		// Token: 0x060031F6 RID: 12790 RVA: 0x00137840 File Offset: 0x00136C40
		public override void Set(int record, object value)
		{
			if (value == DBNull.Value || value == null)
			{
				this.values[record] = SqlChars.Null;
				return;
			}
			this.values[record] = (SqlChars)value;
		}

		// Token: 0x060031F7 RID: 12791 RVA: 0x00137874 File Offset: 0x00136C74
		public override void SetCapacity(int capacity)
		{
			SqlChars[] destinationArray = new SqlChars[capacity];
			if (this.values != null)
			{
				Array.Copy(this.values, 0, destinationArray, 0, Math.Min(capacity, this.values.Length));
			}
			this.values = destinationArray;
		}

		// Token: 0x060031F8 RID: 12792 RVA: 0x001378B4 File Offset: 0x00136CB4
		public override object ConvertXmlToObject(string s)
		{
			SqlString sqlString = default(SqlString);
			string s2 = "<col>" + s + "</col>";
			StringReader input = new StringReader(s2);
			IXmlSerializable xmlSerializable = sqlString;
			using (XmlTextReader xmlTextReader = new XmlTextReader(input))
			{
				xmlSerializable.ReadXml(xmlTextReader);
			}
			return new SqlChars((SqlString)xmlSerializable);
		}

		// Token: 0x060031F9 RID: 12793 RVA: 0x0013792C File Offset: 0x00136D2C
		public override string ConvertObjectToXml(object value)
		{
			StringWriter stringWriter = new StringWriter(base.FormatProvider);
			using (XmlTextWriter xmlTextWriter = new XmlTextWriter(stringWriter))
			{
				((IXmlSerializable)value).WriteXml(xmlTextWriter);
			}
			return stringWriter.ToString();
		}

		// Token: 0x060031FA RID: 12794 RVA: 0x00137988 File Offset: 0x00136D88
		protected override object GetEmptyStorage(int recordCount)
		{
			return new SqlChars[recordCount];
		}

		// Token: 0x060031FB RID: 12795 RVA: 0x0013799C File Offset: 0x00136D9C
		protected override void CopyValue(int record, object store, BitArray nullbits, int storeIndex)
		{
			SqlChars[] array = (SqlChars[])store;
			array[storeIndex] = this.values[record];
			nullbits.Set(storeIndex, this.IsNull(record));
		}

		// Token: 0x060031FC RID: 12796 RVA: 0x001379CC File Offset: 0x00136DCC
		protected override void SetStorage(object store, BitArray nullbits)
		{
			this.values = (SqlChars[])store;
		}

		// Token: 0x04001DAB RID: 7595
		private SqlChars[] values;
	}
}
