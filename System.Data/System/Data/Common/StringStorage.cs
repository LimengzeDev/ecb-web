using System;
using System.Collections;

namespace System.Data.Common
{
	// Token: 0x02000325 RID: 805
	internal sealed class StringStorage : DataStorage
	{
		// Token: 0x060032B6 RID: 12982 RVA: 0x0013BDAC File Offset: 0x0013B1AC
		public StringStorage(DataColumn column) : base(column, typeof(string), string.Empty, StorageType.String)
		{
		}

		// Token: 0x060032B7 RID: 12983 RVA: 0x0013BDD4 File Offset: 0x0013B1D4
		public override object Aggregate(int[] recordNos, AggregateType kind)
		{
			switch (kind)
			{
			case AggregateType.Min:
			{
				int num = -1;
				int i;
				for (i = 0; i < recordNos.Length; i++)
				{
					if (!this.IsNull(recordNos[i]))
					{
						num = recordNos[i];
						break;
					}
				}
				if (num >= 0)
				{
					for (i++; i < recordNos.Length; i++)
					{
						if (!this.IsNull(recordNos[i]) && this.Compare(num, recordNos[i]) > 0)
						{
							num = recordNos[i];
						}
					}
					return this.Get(num);
				}
				return this.NullValue;
			}
			case AggregateType.Max:
			{
				int num2 = -1;
				int i;
				for (i = 0; i < recordNos.Length; i++)
				{
					if (!this.IsNull(recordNos[i]))
					{
						num2 = recordNos[i];
						break;
					}
				}
				if (num2 >= 0)
				{
					for (i++; i < recordNos.Length; i++)
					{
						if (this.Compare(num2, recordNos[i]) < 0)
						{
							num2 = recordNos[i];
						}
					}
					return this.Get(num2);
				}
				return this.NullValue;
			}
			case AggregateType.Count:
			{
				int num3 = 0;
				for (int i = 0; i < recordNos.Length; i++)
				{
					object obj = this.values[recordNos[i]];
					if (obj != null)
					{
						num3++;
					}
				}
				return num3;
			}
			}
			throw ExceptionBuilder.AggregateException(kind, this.DataType);
		}

		// Token: 0x060032B8 RID: 12984 RVA: 0x0013BEEC File Offset: 0x0013B2EC
		public override int Compare(int recordNo1, int recordNo2)
		{
			string text = this.values[recordNo1];
			string text2 = this.values[recordNo2];
			if (text == text2)
			{
				return 0;
			}
			if (text == null)
			{
				return -1;
			}
			if (text2 == null)
			{
				return 1;
			}
			return this.Table.Compare(text, text2);
		}

		// Token: 0x060032B9 RID: 12985 RVA: 0x0013BF28 File Offset: 0x0013B328
		public override int CompareValueTo(int recordNo, object value)
		{
			string text = this.values[recordNo];
			if (text == null)
			{
				if (this.NullValue == value)
				{
					return 0;
				}
				return -1;
			}
			else
			{
				if (this.NullValue == value)
				{
					return 1;
				}
				return this.Table.Compare(text, (string)value);
			}
		}

		// Token: 0x060032BA RID: 12986 RVA: 0x0013BF6C File Offset: 0x0013B36C
		public override object ConvertValue(object value)
		{
			if (this.NullValue != value)
			{
				if (value != null)
				{
					value = value.ToString();
				}
				else
				{
					value = this.NullValue;
				}
			}
			return value;
		}

		// Token: 0x060032BB RID: 12987 RVA: 0x0013BF98 File Offset: 0x0013B398
		public override void Copy(int recordNo1, int recordNo2)
		{
			this.values[recordNo2] = this.values[recordNo1];
		}

		// Token: 0x060032BC RID: 12988 RVA: 0x0013BFB8 File Offset: 0x0013B3B8
		public override object Get(int recordNo)
		{
			string text = this.values[recordNo];
			if (text != null)
			{
				return text;
			}
			return this.NullValue;
		}

		// Token: 0x060032BD RID: 12989 RVA: 0x0013BFDC File Offset: 0x0013B3DC
		public override int GetStringLength(int record)
		{
			string text = this.values[record];
			if (text == null)
			{
				return 0;
			}
			return text.Length;
		}

		// Token: 0x060032BE RID: 12990 RVA: 0x0013C000 File Offset: 0x0013B400
		public override bool IsNull(int record)
		{
			return this.values[record] == null;
		}

		// Token: 0x060032BF RID: 12991 RVA: 0x0013C018 File Offset: 0x0013B418
		public override void Set(int record, object value)
		{
			if (this.NullValue == value)
			{
				this.values[record] = null;
				return;
			}
			this.values[record] = value.ToString();
		}

		// Token: 0x060032C0 RID: 12992 RVA: 0x0013C048 File Offset: 0x0013B448
		public override void SetCapacity(int capacity)
		{
			string[] destinationArray = new string[capacity];
			if (this.values != null)
			{
				Array.Copy(this.values, 0, destinationArray, 0, Math.Min(capacity, this.values.Length));
			}
			this.values = destinationArray;
		}

		// Token: 0x060032C1 RID: 12993 RVA: 0x0013C088 File Offset: 0x0013B488
		public override object ConvertXmlToObject(string s)
		{
			return s;
		}

		// Token: 0x060032C2 RID: 12994 RVA: 0x0013C098 File Offset: 0x0013B498
		public override string ConvertObjectToXml(object value)
		{
			return (string)value;
		}

		// Token: 0x060032C3 RID: 12995 RVA: 0x0013C0AC File Offset: 0x0013B4AC
		protected override object GetEmptyStorage(int recordCount)
		{
			return new string[recordCount];
		}

		// Token: 0x060032C4 RID: 12996 RVA: 0x0013C0C0 File Offset: 0x0013B4C0
		protected override void CopyValue(int record, object store, BitArray nullbits, int storeIndex)
		{
			string[] array = (string[])store;
			array[storeIndex] = this.values[record];
			nullbits.Set(storeIndex, this.IsNull(record));
		}

		// Token: 0x060032C5 RID: 12997 RVA: 0x0013C0F0 File Offset: 0x0013B4F0
		protected override void SetStorage(object store, BitArray nullbits)
		{
			this.values = (string[])store;
		}

		// Token: 0x04001DBB RID: 7611
		private string[] values;
	}
}
