using System;
using System.Collections;
using System.Globalization;
using System.Numerics;

namespace System.Data.Common
{
	// Token: 0x02000331 RID: 817
	internal sealed class BigIntegerStorage : DataStorage
	{
		// Token: 0x06003360 RID: 13152 RVA: 0x0013E0F8 File Offset: 0x0013D4F8
		internal BigIntegerStorage(DataColumn column) : base(column, typeof(BigInteger), BigInteger.Zero, StorageType.BigInteger)
		{
		}

		// Token: 0x06003361 RID: 13153 RVA: 0x0013E124 File Offset: 0x0013D524
		public override object Aggregate(int[] records, AggregateType kind)
		{
			throw ExceptionBuilder.AggregateException(kind, this.DataType);
		}

		// Token: 0x06003362 RID: 13154 RVA: 0x0013E140 File Offset: 0x0013D540
		public override int Compare(int recordNo1, int recordNo2)
		{
			BigInteger bigInteger = this.values[recordNo1];
			BigInteger other = this.values[recordNo2];
			if (bigInteger.IsZero || other.IsZero)
			{
				int num = base.CompareBits(recordNo1, recordNo2);
				if (num != 0)
				{
					return num;
				}
			}
			return bigInteger.CompareTo(other);
		}

		// Token: 0x06003363 RID: 13155 RVA: 0x0013E190 File Offset: 0x0013D590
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
				BigInteger bigInteger = this.values[recordNo];
				if (bigInteger.IsZero && !base.HasValue(recordNo))
				{
					return -1;
				}
				return bigInteger.CompareTo((BigInteger)value);
			}
		}

		// Token: 0x06003364 RID: 13156 RVA: 0x0013E1E4 File Offset: 0x0013D5E4
		internal static BigInteger ConvertToBigInteger(object value, IFormatProvider formatProvider)
		{
			if (value.GetType() == typeof(BigInteger))
			{
				return (BigInteger)value;
			}
			if (value.GetType() == typeof(string))
			{
				return BigInteger.Parse((string)value, formatProvider);
			}
			if (value.GetType() == typeof(long))
			{
				return (long)value;
			}
			if (value.GetType() == typeof(int))
			{
				return (int)value;
			}
			if (value.GetType() == typeof(short))
			{
				return (short)value;
			}
			if (value.GetType() == typeof(sbyte))
			{
				return (sbyte)value;
			}
			if (value.GetType() == typeof(ulong))
			{
				return (ulong)value;
			}
			if (value.GetType() == typeof(uint))
			{
				return (uint)value;
			}
			if (value.GetType() == typeof(ushort))
			{
				return (ushort)value;
			}
			if (value.GetType() == typeof(byte))
			{
				return (byte)value;
			}
			throw ExceptionBuilder.ConvertFailed(value.GetType(), typeof(BigInteger));
		}

		// Token: 0x06003365 RID: 13157 RVA: 0x0013E360 File Offset: 0x0013D760
		internal static object ConvertFromBigInteger(BigInteger value, Type type, IFormatProvider formatProvider)
		{
			if (type == typeof(string))
			{
				return value.ToString("D", formatProvider);
			}
			if (type == typeof(sbyte))
			{
				return (sbyte)value;
			}
			if (type == typeof(short))
			{
				return (short)value;
			}
			if (type == typeof(int))
			{
				return (int)value;
			}
			if (type == typeof(long))
			{
				return (long)value;
			}
			if (type == typeof(byte))
			{
				return (byte)value;
			}
			if (type == typeof(ushort))
			{
				return (ushort)value;
			}
			if (type == typeof(uint))
			{
				return (uint)value;
			}
			if (type == typeof(ulong))
			{
				return (ulong)value;
			}
			if (type == typeof(float))
			{
				return (float)value;
			}
			if (type == typeof(double))
			{
				return (double)value;
			}
			if (type == typeof(decimal))
			{
				return (decimal)value;
			}
			if (type == typeof(BigInteger))
			{
				return value;
			}
			throw ExceptionBuilder.ConvertFailed(typeof(BigInteger), type);
		}

		// Token: 0x06003366 RID: 13158 RVA: 0x0013E504 File Offset: 0x0013D904
		public override object ConvertValue(object value)
		{
			if (this.NullValue != value)
			{
				if (value != null)
				{
					value = BigIntegerStorage.ConvertToBigInteger(value, base.FormatProvider);
				}
				else
				{
					value = this.NullValue;
				}
			}
			return value;
		}

		// Token: 0x06003367 RID: 13159 RVA: 0x0013E53C File Offset: 0x0013D93C
		public override void Copy(int recordNo1, int recordNo2)
		{
			base.CopyBits(recordNo1, recordNo2);
			this.values[recordNo2] = this.values[recordNo1];
		}

		// Token: 0x06003368 RID: 13160 RVA: 0x0013E56C File Offset: 0x0013D96C
		public override object Get(int record)
		{
			BigInteger bigInteger = this.values[record];
			if (!bigInteger.IsZero)
			{
				return bigInteger;
			}
			return base.GetBits(record);
		}

		// Token: 0x06003369 RID: 13161 RVA: 0x0013E5A0 File Offset: 0x0013D9A0
		public override void Set(int record, object value)
		{
			if (this.NullValue == value)
			{
				this.values[record] = BigInteger.Zero;
				base.SetNullBit(record, true);
				return;
			}
			this.values[record] = BigIntegerStorage.ConvertToBigInteger(value, base.FormatProvider);
			base.SetNullBit(record, false);
		}

		// Token: 0x0600336A RID: 13162 RVA: 0x0013E5F0 File Offset: 0x0013D9F0
		public override void SetCapacity(int capacity)
		{
			BigInteger[] destinationArray = new BigInteger[capacity];
			if (this.values != null)
			{
				Array.Copy(this.values, 0, destinationArray, 0, Math.Min(capacity, this.values.Length));
			}
			this.values = destinationArray;
			base.SetCapacity(capacity);
		}

		// Token: 0x0600336B RID: 13163 RVA: 0x0013E638 File Offset: 0x0013DA38
		public override object ConvertXmlToObject(string s)
		{
			return BigInteger.Parse(s, CultureInfo.InvariantCulture);
		}

		// Token: 0x0600336C RID: 13164 RVA: 0x0013E658 File Offset: 0x0013DA58
		public override string ConvertObjectToXml(object value)
		{
			return ((BigInteger)value).ToString("D", CultureInfo.InvariantCulture);
		}

		// Token: 0x0600336D RID: 13165 RVA: 0x0013E680 File Offset: 0x0013DA80
		protected override object GetEmptyStorage(int recordCount)
		{
			return new BigInteger[recordCount];
		}

		// Token: 0x0600336E RID: 13166 RVA: 0x0013E694 File Offset: 0x0013DA94
		protected override void CopyValue(int record, object store, BitArray nullbits, int storeIndex)
		{
			BigInteger[] array = (BigInteger[])store;
			array[storeIndex] = this.values[record];
			nullbits.Set(storeIndex, !base.HasValue(record));
		}

		// Token: 0x0600336F RID: 13167 RVA: 0x0013E6D0 File Offset: 0x0013DAD0
		protected override void SetStorage(object store, BitArray nullbits)
		{
			this.values = (BigInteger[])store;
			base.SetNullStorage(nullbits);
		}

		// Token: 0x04001E06 RID: 7686
		private BigInteger[] values;
	}
}
