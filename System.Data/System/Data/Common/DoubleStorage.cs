using System;
using System.Collections;
using System.Xml;

namespace System.Data.Common
{
	// Token: 0x02000300 RID: 768
	internal sealed class DoubleStorage : DataStorage
	{
		// Token: 0x060030DB RID: 12507 RVA: 0x00131204 File Offset: 0x00130604
		internal DoubleStorage(DataColumn column) : base(column, typeof(double), 0.0, StorageType.Double)
		{
		}

		// Token: 0x060030DC RID: 12508 RVA: 0x00131234 File Offset: 0x00130634
		public override object Aggregate(int[] records, AggregateType kind)
		{
			bool flag = false;
			try
			{
				switch (kind)
				{
				case AggregateType.Sum:
				{
					double num = 0.0;
					foreach (int num2 in records)
					{
						if (!this.IsNull(num2))
						{
							num += this.values[num2];
							flag = true;
						}
					}
					if (flag)
					{
						return num;
					}
					return this.NullValue;
				}
				case AggregateType.Mean:
				{
					double num3 = 0.0;
					int num4 = 0;
					foreach (int num5 in records)
					{
						if (!this.IsNull(num5))
						{
							num3 += this.values[num5];
							num4++;
							flag = true;
						}
					}
					if (flag)
					{
						double num6 = num3 / (double)num4;
						return num6;
					}
					return this.NullValue;
				}
				case AggregateType.Min:
				{
					double num7 = double.MaxValue;
					foreach (int num8 in records)
					{
						if (!this.IsNull(num8))
						{
							num7 = Math.Min(this.values[num8], num7);
							flag = true;
						}
					}
					if (flag)
					{
						return num7;
					}
					return this.NullValue;
				}
				case AggregateType.Max:
				{
					double num9 = double.MinValue;
					foreach (int num10 in records)
					{
						if (!this.IsNull(num10))
						{
							num9 = Math.Max(this.values[num10], num9);
							flag = true;
						}
					}
					if (flag)
					{
						return num9;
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
					return base.Aggregate(records, kind);
				case AggregateType.Var:
				case AggregateType.StDev:
				{
					int num11 = 0;
					double num12 = 0.0;
					double num13 = 0.0;
					foreach (int num14 in records)
					{
						if (!this.IsNull(num14))
						{
							num12 += this.values[num14];
							num13 += this.values[num14] * this.values[num14];
							num11++;
						}
					}
					if (num11 <= 1)
					{
						return this.NullValue;
					}
					double num15 = (double)num11 * num13 - num12 * num12;
					double num16 = num15 / (num12 * num12);
					if (num16 < 1E-15 || num15 < 0.0)
					{
						num15 = 0.0;
					}
					else
					{
						num15 /= (double)(num11 * (num11 - 1));
					}
					if (kind == AggregateType.StDev)
					{
						return Math.Sqrt(num15);
					}
					return num15;
				}
				}
			}
			catch (OverflowException)
			{
				throw ExprException.Overflow(typeof(double));
			}
			throw ExceptionBuilder.AggregateException(kind, this.DataType);
		}

		// Token: 0x060030DD RID: 12509 RVA: 0x00131550 File Offset: 0x00130950
		public override int Compare(int recordNo1, int recordNo2)
		{
			double num = this.values[recordNo1];
			double num2 = this.values[recordNo2];
			if (num == 0.0 || num2 == 0.0)
			{
				int num3 = base.CompareBits(recordNo1, recordNo2);
				if (num3 != 0)
				{
					return num3;
				}
			}
			return num.CompareTo(num2);
		}

		// Token: 0x060030DE RID: 12510 RVA: 0x001315A0 File Offset: 0x001309A0
		public override int CompareValueTo(int recordNo, object value)
		{
			if (this.NullValue == value)
			{
				if (this.IsNull(recordNo))
				{
					return 0;
				}
				return 1;
			}
			else
			{
				double num = this.values[recordNo];
				if (0.0 == num && this.IsNull(recordNo))
				{
					return -1;
				}
				return num.CompareTo((double)value);
			}
		}

		// Token: 0x060030DF RID: 12511 RVA: 0x001315F0 File Offset: 0x001309F0
		public override object ConvertValue(object value)
		{
			if (this.NullValue != value)
			{
				if (value != null)
				{
					value = ((IConvertible)value).ToDouble(base.FormatProvider);
				}
				else
				{
					value = this.NullValue;
				}
			}
			return value;
		}

		// Token: 0x060030E0 RID: 12512 RVA: 0x0013162C File Offset: 0x00130A2C
		public override void Copy(int recordNo1, int recordNo2)
		{
			base.CopyBits(recordNo1, recordNo2);
			this.values[recordNo2] = this.values[recordNo1];
		}

		// Token: 0x060030E1 RID: 12513 RVA: 0x00131654 File Offset: 0x00130A54
		public override object Get(int record)
		{
			double num = this.values[record];
			if (num != 0.0)
			{
				return num;
			}
			return base.GetBits(record);
		}

		// Token: 0x060030E2 RID: 12514 RVA: 0x00131684 File Offset: 0x00130A84
		public override void Set(int record, object value)
		{
			if (this.NullValue == value)
			{
				this.values[record] = 0.0;
				base.SetNullBit(record, true);
				return;
			}
			this.values[record] = ((IConvertible)value).ToDouble(base.FormatProvider);
			base.SetNullBit(record, false);
		}

		// Token: 0x060030E3 RID: 12515 RVA: 0x001316D8 File Offset: 0x00130AD8
		public override void SetCapacity(int capacity)
		{
			double[] destinationArray = new double[capacity];
			if (this.values != null)
			{
				Array.Copy(this.values, 0, destinationArray, 0, Math.Min(capacity, this.values.Length));
			}
			this.values = destinationArray;
			base.SetCapacity(capacity);
		}

		// Token: 0x060030E4 RID: 12516 RVA: 0x00131720 File Offset: 0x00130B20
		public override object ConvertXmlToObject(string s)
		{
			return XmlConvert.ToDouble(s);
		}

		// Token: 0x060030E5 RID: 12517 RVA: 0x00131738 File Offset: 0x00130B38
		public override string ConvertObjectToXml(object value)
		{
			return XmlConvert.ToString((double)value);
		}

		// Token: 0x060030E6 RID: 12518 RVA: 0x00131750 File Offset: 0x00130B50
		protected override object GetEmptyStorage(int recordCount)
		{
			return new double[recordCount];
		}

		// Token: 0x060030E7 RID: 12519 RVA: 0x00131764 File Offset: 0x00130B64
		protected override void CopyValue(int record, object store, BitArray nullbits, int storeIndex)
		{
			double[] array = (double[])store;
			array[storeIndex] = this.values[record];
			nullbits.Set(storeIndex, this.IsNull(record));
		}

		// Token: 0x060030E8 RID: 12520 RVA: 0x00131794 File Offset: 0x00130B94
		protected override void SetStorage(object store, BitArray nullbits)
		{
			this.values = (double[])store;
			base.SetNullStorage(nullbits);
		}

		// Token: 0x04001D51 RID: 7505
		private const double defaultValue = 0.0;

		// Token: 0x04001D52 RID: 7506
		private double[] values;
	}
}
