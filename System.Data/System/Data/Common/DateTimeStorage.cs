using System;
using System.Collections;
using System.Xml;

namespace System.Data.Common
{
	// Token: 0x020002DD RID: 733
	internal sealed class DateTimeStorage : DataStorage
	{
		// Token: 0x06002DD8 RID: 11736 RVA: 0x0012656C File Offset: 0x0012596C
		internal DateTimeStorage(DataColumn column) : base(column, typeof(DateTime), DateTimeStorage.defaultValue, StorageType.DateTime)
		{
		}

		// Token: 0x06002DD9 RID: 11737 RVA: 0x00126598 File Offset: 0x00125998
		public override object Aggregate(int[] records, AggregateType kind)
		{
			bool flag = false;
			try
			{
				switch (kind)
				{
				case AggregateType.Min:
				{
					DateTime dateTime = DateTime.MaxValue;
					foreach (int num in records)
					{
						if (base.HasValue(num))
						{
							dateTime = ((DateTime.Compare(this.values[num], dateTime) < 0) ? this.values[num] : dateTime);
							flag = true;
						}
					}
					if (flag)
					{
						return dateTime;
					}
					return this.NullValue;
				}
				case AggregateType.Max:
				{
					DateTime dateTime2 = DateTime.MinValue;
					foreach (int num2 in records)
					{
						if (base.HasValue(num2))
						{
							dateTime2 = ((DateTime.Compare(this.values[num2], dateTime2) >= 0) ? this.values[num2] : dateTime2);
							flag = true;
						}
					}
					if (flag)
					{
						return dateTime2;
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
						if (base.HasValue(records[k]))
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
				throw ExprException.Overflow(typeof(DateTime));
			}
			throw ExceptionBuilder.AggregateException(kind, this.DataType);
		}

		// Token: 0x06002DDA RID: 11738 RVA: 0x00126728 File Offset: 0x00125B28
		public override int Compare(int recordNo1, int recordNo2)
		{
			DateTime dateTime = this.values[recordNo1];
			DateTime dateTime2 = this.values[recordNo2];
			if (dateTime == DateTimeStorage.defaultValue || dateTime2 == DateTimeStorage.defaultValue)
			{
				int num = base.CompareBits(recordNo1, recordNo2);
				if (num != 0)
				{
					return num;
				}
			}
			return DateTime.Compare(dateTime, dateTime2);
		}

		// Token: 0x06002DDB RID: 11739 RVA: 0x00126780 File Offset: 0x00125B80
		public override int CompareValueTo(int recordNo, object value)
		{
			if (this.NullValue == value)
			{
				if (!base.HasValue(recordNo))
				{
					return 0;
				}
				return 1;
			}
			else
			{
				DateTime dateTime = this.values[recordNo];
				if (DateTimeStorage.defaultValue == dateTime && !base.HasValue(recordNo))
				{
					return -1;
				}
				return DateTime.Compare(dateTime, (DateTime)value);
			}
		}

		// Token: 0x06002DDC RID: 11740 RVA: 0x001267D4 File Offset: 0x00125BD4
		public override object ConvertValue(object value)
		{
			if (this.NullValue != value)
			{
				if (value != null)
				{
					value = ((IConvertible)value).ToDateTime(base.FormatProvider);
				}
				else
				{
					value = this.NullValue;
				}
			}
			return value;
		}

		// Token: 0x06002DDD RID: 11741 RVA: 0x00126810 File Offset: 0x00125C10
		public override void Copy(int recordNo1, int recordNo2)
		{
			base.CopyBits(recordNo1, recordNo2);
			this.values[recordNo2] = this.values[recordNo1];
		}

		// Token: 0x06002DDE RID: 11742 RVA: 0x00126840 File Offset: 0x00125C40
		public override object Get(int record)
		{
			DateTime dateTime = this.values[record];
			if (dateTime != DateTimeStorage.defaultValue || base.HasValue(record))
			{
				return dateTime;
			}
			return this.NullValue;
		}

		// Token: 0x06002DDF RID: 11743 RVA: 0x00126880 File Offset: 0x00125C80
		public override void Set(int record, object value)
		{
			if (this.NullValue == value)
			{
				this.values[record] = DateTimeStorage.defaultValue;
				base.SetNullBit(record, true);
				return;
			}
			DateTime dateTime = ((IConvertible)value).ToDateTime(base.FormatProvider);
			DateTime dateTime2;
			switch (base.DateTimeMode)
			{
			case DataSetDateTime.Local:
				if (dateTime.Kind == DateTimeKind.Local)
				{
					dateTime2 = dateTime;
				}
				else if (dateTime.Kind == DateTimeKind.Utc)
				{
					dateTime2 = dateTime.ToLocalTime();
				}
				else
				{
					dateTime2 = DateTime.SpecifyKind(dateTime, DateTimeKind.Local);
				}
				break;
			case DataSetDateTime.Unspecified:
			case DataSetDateTime.UnspecifiedLocal:
				dateTime2 = DateTime.SpecifyKind(dateTime, DateTimeKind.Unspecified);
				break;
			case DataSetDateTime.Utc:
				if (dateTime.Kind == DateTimeKind.Utc)
				{
					dateTime2 = dateTime;
				}
				else if (dateTime.Kind == DateTimeKind.Local)
				{
					dateTime2 = dateTime.ToUniversalTime();
				}
				else
				{
					dateTime2 = DateTime.SpecifyKind(dateTime, DateTimeKind.Utc);
				}
				break;
			default:
				throw ExceptionBuilder.InvalidDateTimeMode(base.DateTimeMode);
			}
			this.values[record] = dateTime2;
			base.SetNullBit(record, false);
		}

		// Token: 0x06002DE0 RID: 11744 RVA: 0x00126968 File Offset: 0x00125D68
		public override void SetCapacity(int capacity)
		{
			DateTime[] destinationArray = new DateTime[capacity];
			if (this.values != null)
			{
				Array.Copy(this.values, 0, destinationArray, 0, Math.Min(capacity, this.values.Length));
			}
			this.values = destinationArray;
			base.SetCapacity(capacity);
		}

		// Token: 0x06002DE1 RID: 11745 RVA: 0x001269B0 File Offset: 0x00125DB0
		public override object ConvertXmlToObject(string s)
		{
			object result;
			if (base.DateTimeMode == DataSetDateTime.UnspecifiedLocal)
			{
				result = XmlConvert.ToDateTime(s, XmlDateTimeSerializationMode.Unspecified);
			}
			else
			{
				result = XmlConvert.ToDateTime(s, XmlDateTimeSerializationMode.RoundtripKind);
			}
			return result;
		}

		// Token: 0x06002DE2 RID: 11746 RVA: 0x001269E4 File Offset: 0x00125DE4
		public override string ConvertObjectToXml(object value)
		{
			string result;
			if (base.DateTimeMode == DataSetDateTime.UnspecifiedLocal)
			{
				result = XmlConvert.ToString((DateTime)value, XmlDateTimeSerializationMode.Local);
			}
			else
			{
				result = XmlConvert.ToString((DateTime)value, XmlDateTimeSerializationMode.RoundtripKind);
			}
			return result;
		}

		// Token: 0x06002DE3 RID: 11747 RVA: 0x00126A18 File Offset: 0x00125E18
		protected override object GetEmptyStorage(int recordCount)
		{
			return new DateTime[recordCount];
		}

		// Token: 0x06002DE4 RID: 11748 RVA: 0x00126A2C File Offset: 0x00125E2C
		protected override void CopyValue(int record, object store, BitArray nullbits, int storeIndex)
		{
			DateTime[] array = (DateTime[])store;
			bool flag = !base.HasValue(record);
			if (flag || (base.DateTimeMode & DataSetDateTime.Local) == (DataSetDateTime)0)
			{
				array[storeIndex] = this.values[record];
			}
			else
			{
				array[storeIndex] = this.values[record].ToUniversalTime();
			}
			nullbits.Set(storeIndex, flag);
		}

		// Token: 0x06002DE5 RID: 11749 RVA: 0x00126A90 File Offset: 0x00125E90
		protected override void SetStorage(object store, BitArray nullbits)
		{
			this.values = (DateTime[])store;
			base.SetNullStorage(nullbits);
			if (base.DateTimeMode == DataSetDateTime.UnspecifiedLocal)
			{
				for (int i = 0; i < this.values.Length; i++)
				{
					if (base.HasValue(i))
					{
						this.values[i] = DateTime.SpecifyKind(this.values[i].ToLocalTime(), DateTimeKind.Unspecified);
					}
				}
				return;
			}
			if (base.DateTimeMode == DataSetDateTime.Local)
			{
				for (int j = 0; j < this.values.Length; j++)
				{
					if (base.HasValue(j))
					{
						this.values[j] = this.values[j].ToLocalTime();
					}
				}
			}
		}

		// Token: 0x04001C75 RID: 7285
		private static readonly DateTime defaultValue = DateTime.MinValue;

		// Token: 0x04001C76 RID: 7286
		private DateTime[] values;
	}
}
