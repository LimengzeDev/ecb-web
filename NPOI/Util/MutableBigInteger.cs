using System;

namespace NPOI.Util
{
	// Token: 0x02000575 RID: 1397
	internal class MutableBigInteger
	{
		// Token: 0x06002F1D RID: 12061 RVA: 0x00098539 File Offset: 0x00096739
		public MutableBigInteger()
		{
			this._value = new int[1];
			this.intLen = 0;
		}

		// Token: 0x06002F1E RID: 12062 RVA: 0x00098554 File Offset: 0x00096754
		public MutableBigInteger(int val)
		{
			this._value = new int[1];
			this.intLen = 1;
			this._value[0] = val;
		}

		// Token: 0x06002F1F RID: 12063 RVA: 0x00098578 File Offset: 0x00096778
		public MutableBigInteger(int[] val)
		{
			this._value = val;
			this.intLen = val.Length;
		}

		// Token: 0x06002F20 RID: 12064 RVA: 0x00098590 File Offset: 0x00096790
		public static int[] ArraysCopyOf(int[] original, int newLength)
		{
			int[] array = new int[newLength];
			Array.Copy(original, 0, array, 0, Math.Min(original.Length, newLength));
			return array;
		}

		// Token: 0x06002F21 RID: 12065 RVA: 0x000985B8 File Offset: 0x000967B8
		public static long[] ArraysCopyOf(long[] original, int newLength)
		{
			long[] array = new long[newLength];
			Array.Copy(original, 0, array, 0, Math.Min(original.Length, newLength));
			return array;
		}

		// Token: 0x06002F22 RID: 12066 RVA: 0x000985E0 File Offset: 0x000967E0
		public static int[] ArraysCopyOfRange(int[] original, int from, int to)
		{
			int num = to - from;
			if (num < 0)
			{
				throw new ArgumentException(from + " > " + to);
			}
			int[] array = new int[num];
			Array.Copy(original, from, array, 0, Math.Min(original.Length - from, num));
			return array;
		}

		// Token: 0x06002F23 RID: 12067 RVA: 0x00098630 File Offset: 0x00096830
		public static long[] ArraysCopyOfRange(long[] original, int from, int to)
		{
			int num = to - from;
			if (num < 0)
			{
				throw new ArgumentException(from + " > " + to);
			}
			long[] array = new long[num];
			Array.Copy(original, from, array, 0, Math.Min(original.Length - from, num));
			return array;
		}

		// Token: 0x06002F24 RID: 12068 RVA: 0x0009867D File Offset: 0x0009687D
		private MutableBigInteger(BigInteger b)
		{
			this.intLen = b.mag.Length;
			this._value = MutableBigInteger.ArraysCopyOf(b.mag, this.intLen);
		}

		// Token: 0x06002F25 RID: 12069 RVA: 0x000986AA File Offset: 0x000968AA
		private MutableBigInteger(MutableBigInteger val)
		{
			this.intLen = val.intLen;
			this._value = MutableBigInteger.ArraysCopyOfRange(val._value, val.offset, val.offset + this.intLen);
		}

		// Token: 0x06002F26 RID: 12070 RVA: 0x000986E2 File Offset: 0x000968E2
		private int[] getMagnitudeArray()
		{
			if (this.offset > 0 || this._value.Length != this.intLen)
			{
				return MutableBigInteger.ArraysCopyOfRange(this._value, this.offset, this.offset + this.intLen);
			}
			return this._value;
		}

		// Token: 0x06002F27 RID: 12071 RVA: 0x00098724 File Offset: 0x00096924
		private long toLong()
		{
			if (this.intLen == 0)
			{
				return 0L;
			}
			long num = (long)this._value[this.offset] & (long)((ulong)-1);
			if (this.intLen != 2)
			{
				return num;
			}
			return num << 32 | ((long)this._value[this.offset + 1] & (long)((ulong)-1));
		}

		// Token: 0x06002F28 RID: 12072 RVA: 0x00098771 File Offset: 0x00096971
		public BigInteger toBigInteger(int sign)
		{
			if (this.intLen == 0 || sign == 0)
			{
				return BigInteger.ZERO;
			}
			return new BigInteger(this.getMagnitudeArray(), sign);
		}

		// Token: 0x06002F29 RID: 12073 RVA: 0x00098790 File Offset: 0x00096990
		private void clear()
		{
			this.offset = (this.intLen = 0);
			int i = 0;
			int num = this._value.Length;
			while (i < num)
			{
				this._value[i] = 0;
				i++;
			}
		}

		// Token: 0x06002F2A RID: 12074 RVA: 0x000987CC File Offset: 0x000969CC
		private void reset()
		{
			this.offset = (this.intLen = 0);
		}

		// Token: 0x06002F2B RID: 12075 RVA: 0x000987EC File Offset: 0x000969EC
		private int compare(MutableBigInteger b)
		{
			int num = b.intLen;
			if (this.intLen < num)
			{
				return -1;
			}
			if (this.intLen > num)
			{
				return 1;
			}
			int[] value = b._value;
			int i = this.offset;
			int num2 = b.offset;
			while (i < this.intLen + this.offset)
			{
				int num3 = (int)((long)this._value[i] + (long)((ulong)int.MinValue));
				int num4 = (int)((long)value[num2] + (long)((ulong)int.MinValue));
				if (num3 < num4)
				{
					return -1;
				}
				if (num3 > num4)
				{
					return 1;
				}
				i++;
				num2++;
			}
			return 0;
		}

		// Token: 0x06002F2C RID: 12076 RVA: 0x00098878 File Offset: 0x00096A78
		private int compareHalf(MutableBigInteger b)
		{
			int num = b.intLen;
			int num2 = this.intLen;
			if (num2 <= 0)
			{
				if (num > 0)
				{
					return -1;
				}
				return 0;
			}
			else
			{
				if (num2 > num)
				{
					return 1;
				}
				if (num2 < num - 1)
				{
					return -1;
				}
				int[] value = b._value;
				int num3 = 0;
				int num4 = 0;
				if (num2 != num)
				{
					if (value[num3] != 1)
					{
						return -1;
					}
					num3++;
					num4 = int.MinValue;
				}
				int[] value2 = this._value;
				int i = this.offset;
				int num5 = num3;
				while (i < num2 + this.offset)
				{
					int num6 = value[num5++];
					long num7 = (long)(Operator.UnsignedRightShift(num6, 1) + num4) & (long)((ulong)-1);
					long num8 = (long)value2[i++] & (long)((ulong)-1);
					if (num8 != num7)
					{
						if (num8 >= num7)
						{
							return 1;
						}
						return -1;
					}
					else
					{
						num4 = (num6 & 1) << 31;
					}
				}
				if (num4 != 0)
				{
					return -1;
				}
				return 0;
			}
		}

		// Token: 0x06002F2D RID: 12077 RVA: 0x00098940 File Offset: 0x00096B40
		private int getLowestSetBit()
		{
			if (this.intLen == 0)
			{
				return -1;
			}
			int num = this.intLen - 1;
			while (num > 0 && this._value[num + this.offset] == 0)
			{
				num--;
			}
			int num2 = this._value[num + this.offset];
			if (num2 == 0)
			{
				return -1;
			}
			return (this.intLen - 1 - num << 5) + BigInteger.NumberOfTrailingZeros(num2);
		}

		// Token: 0x06002F2E RID: 12078 RVA: 0x000989A3 File Offset: 0x00096BA3
		private int getInt(int index)
		{
			return this._value[this.offset + index];
		}

		// Token: 0x06002F2F RID: 12079 RVA: 0x000989B4 File Offset: 0x00096BB4
		private long getLong(int index)
		{
			return (long)this._value[this.offset + index] & (long)((ulong)-1);
		}

		// Token: 0x06002F30 RID: 12080 RVA: 0x000989CC File Offset: 0x00096BCC
		private void normalize()
		{
			if (this.intLen == 0)
			{
				this.offset = 0;
				return;
			}
			int num = this.offset;
			if (this._value[num] != 0)
			{
				return;
			}
			int num2 = num + this.intLen;
			do
			{
				num++;
			}
			while (num < num2 && this._value[num] == 0);
			int num3 = num - this.offset;
			this.intLen -= num3;
			this.offset = ((this.intLen == 0) ? 0 : (this.offset + num3));
		}

		// Token: 0x06002F31 RID: 12081 RVA: 0x00098A46 File Offset: 0x00096C46
		private void ensureCapacity(int len)
		{
			if (this._value.Length < len)
			{
				this._value = new int[len];
				this.offset = 0;
				this.intLen = len;
			}
		}

		// Token: 0x06002F32 RID: 12082 RVA: 0x00098A70 File Offset: 0x00096C70
		private int[] toIntArray()
		{
			int[] array = new int[this.intLen];
			for (int i = 0; i < this.intLen; i++)
			{
				array[i] = this._value[this.offset + i];
			}
			return array;
		}

		// Token: 0x06002F33 RID: 12083 RVA: 0x00098AAD File Offset: 0x00096CAD
		private void setInt(int index, int val)
		{
			this._value[this.offset + index] = val;
		}

		// Token: 0x06002F34 RID: 12084 RVA: 0x00098ABF File Offset: 0x00096CBF
		private void setValue(int[] val, int length)
		{
			this._value = val;
			this.intLen = length;
			this.offset = 0;
		}

		// Token: 0x06002F35 RID: 12085 RVA: 0x00098AD8 File Offset: 0x00096CD8
		private void copyValue(MutableBigInteger src)
		{
			int num = src.intLen;
			if (this._value.Length < num)
			{
				this._value = new int[num];
			}
			Array.Copy(src._value, src.offset, this._value, 0, num);
			this.intLen = num;
			this.offset = 0;
		}

		// Token: 0x06002F36 RID: 12086 RVA: 0x00098B2C File Offset: 0x00096D2C
		private void copyValue(int[] val)
		{
			int num = val.Length;
			if (this._value.Length < num)
			{
				this._value = new int[num];
			}
			Array.Copy(val, 0, this._value, 0, num);
			this.intLen = num;
			this.offset = 0;
		}

		// Token: 0x06002F37 RID: 12087 RVA: 0x00098B71 File Offset: 0x00096D71
		private bool isOne()
		{
			return this.intLen == 1 && this._value[this.offset] == 1;
		}

		// Token: 0x06002F38 RID: 12088 RVA: 0x00098B8E File Offset: 0x00096D8E
		private bool isZero()
		{
			return this.intLen == 0;
		}

		// Token: 0x06002F39 RID: 12089 RVA: 0x00098B99 File Offset: 0x00096D99
		private bool isEven()
		{
			return this.intLen == 0 || (this._value[this.offset + this.intLen - 1] & 1) == 0;
		}

		// Token: 0x06002F3A RID: 12090 RVA: 0x00098BC0 File Offset: 0x00096DC0
		private bool isOdd()
		{
			return !this.isZero() && (this._value[this.offset + this.intLen - 1] & 1) == 1;
		}

		// Token: 0x06002F3B RID: 12091 RVA: 0x00098BE7 File Offset: 0x00096DE7
		private bool isNormal()
		{
			return this.intLen + this.offset <= this._value.Length && (this.intLen == 0 || this._value[this.offset] != 0);
		}

		// Token: 0x06002F3C RID: 12092 RVA: 0x00098C20 File Offset: 0x00096E20
		public string toString()
		{
			BigInteger bigInteger = this.toBigInteger(1);
			return bigInteger.ToString();
		}

		// Token: 0x06002F3D RID: 12093 RVA: 0x00098C3C File Offset: 0x00096E3C
		private void rightShift(int n)
		{
			if (this.intLen == 0)
			{
				return;
			}
			int num = Operator.UnsignedRightShift(n, 5);
			int num2 = n & 31;
			this.intLen -= num;
			if (num2 == 0)
			{
				return;
			}
			int num3 = BigInteger.BitLengthForInt(this._value[this.offset]);
			if (num2 >= num3)
			{
				this.primitiveLeftShift(32 - num2);
				this.intLen--;
				return;
			}
			this.primitiveRightShift(num2);
		}

		// Token: 0x06002F3E RID: 12094 RVA: 0x00098CA8 File Offset: 0x00096EA8
		private void leftShift(int n)
		{
			if (this.intLen == 0)
			{
				return;
			}
			int num = Operator.UnsignedRightShift(n, 5);
			int num2 = n & 31;
			int num3 = BigInteger.BitLengthForInt(this._value[this.offset]);
			if (n <= 32 - num3)
			{
				this.primitiveLeftShift(num2);
				return;
			}
			int num4 = this.intLen + num + 1;
			if (num2 <= 32 - num3)
			{
				num4--;
			}
			if (this._value.Length < num4)
			{
				int[] array = new int[num4];
				for (int i = 0; i < this.intLen; i++)
				{
					array[i] = this._value[this.offset + i];
				}
				this.setValue(array, num4);
			}
			else if (this._value.Length - this.offset >= num4)
			{
				for (int j = 0; j < num4 - this.intLen; j++)
				{
					this._value[this.offset + this.intLen + j] = 0;
				}
			}
			else
			{
				for (int k = 0; k < this.intLen; k++)
				{
					this._value[k] = this._value[this.offset + k];
				}
				for (int l = this.intLen; l < num4; l++)
				{
					this._value[l] = 0;
				}
				this.offset = 0;
			}
			this.intLen = num4;
			if (num2 == 0)
			{
				return;
			}
			if (num2 <= 32 - num3)
			{
				this.primitiveLeftShift(num2);
				return;
			}
			this.primitiveRightShift(32 - num2);
		}

		// Token: 0x06002F3F RID: 12095 RVA: 0x00098E0C File Offset: 0x0009700C
		private int divadd(int[] a, int[] result, int offset)
		{
			long num = 0L;
			for (int i = a.Length - 1; i >= 0; i--)
			{
				long num2 = ((long)a[i] & (long)((ulong)-1)) + ((long)result[i + offset] & (long)((ulong)-1)) + num;
				result[i + offset] = (int)num2;
				num = Operator.UnsignedRightShift(num2, 32);
			}
			return (int)num;
		}

		// Token: 0x06002F40 RID: 12096 RVA: 0x00098E54 File Offset: 0x00097054
		private int mulsub(int[] q, int[] a, int x, int len, int offset)
		{
			long num = (long)x & (long)((ulong)-1);
			long num2 = 0L;
			offset += len;
			for (int i = len - 1; i >= 0; i--)
			{
				long num3 = ((long)a[i] & (long)((ulong)-1)) * num + num2;
				long num4 = (long)q[offset] - num3;
				q[offset--] = (int)num4;
				num2 = Operator.UnsignedRightShift(num3, 32) + (((num4 & (long)((ulong)-1)) > ((long)(~(long)((int)num3)) & (long)((ulong)-1))) ? 1L : 0L);
			}
			return (int)num2;
		}

		// Token: 0x06002F41 RID: 12097 RVA: 0x00098EC0 File Offset: 0x000970C0
		private void primitiveRightShift(int n)
		{
			int[] value = this._value;
			int num = 32 - n;
			int i = this.offset + this.intLen - 1;
			int num2 = value[i];
			while (i > this.offset)
			{
				int operand = num2;
				num2 = value[i - 1];
				value[i] = (num2 << num | Operator.UnsignedRightShift(operand, n));
				i--;
			}
			value[this.offset] = Operator.UnsignedRightShift(value[this.offset], n);
		}

		// Token: 0x06002F42 RID: 12098 RVA: 0x00098F30 File Offset: 0x00097130
		private void primitiveLeftShift(int n)
		{
			int[] value = this._value;
			int val = 32 - n;
			int i = this.offset;
			int num = value[i];
			int num2 = i + this.intLen - 1;
			while (i < num2)
			{
				int num3 = num;
				num = value[i + 1];
				value[i] = (num3 << n | Operator.UnsignedRightShift(num, val));
				i++;
			}
			value[this.offset + this.intLen - 1] <<= n;
		}

		// Token: 0x06002F43 RID: 12099 RVA: 0x00098FAC File Offset: 0x000971AC
		private void add(MutableBigInteger addend)
		{
			int i = this.intLen;
			int j = addend.intLen;
			int num = (this.intLen > addend.intLen) ? this.intLen : addend.intLen;
			int[] array = (this._value.Length < num) ? new int[num] : this._value;
			int num2 = array.Length - 1;
			long num3 = 0L;
			while (i > 0)
			{
				if (j <= 0)
				{
					break;
				}
				i--;
				j--;
				long num4 = ((long)this._value[i + this.offset] & (long)((ulong)-1)) + ((long)addend._value[j + addend.offset] & (long)((ulong)-1)) + num3;
				array[num2--] = (int)num4;
				num3 = Operator.UnsignedRightShift(num4, 32);
			}
			while (i > 0)
			{
				i--;
				if (num3 == 0L && array == this._value && num2 == i + this.offset)
				{
					return;
				}
				long num4 = ((long)this._value[i + this.offset] & (long)((ulong)-1)) + num3;
				array[num2--] = (int)num4;
				num3 = Operator.UnsignedRightShift(num4, 32);
			}
			while (j > 0)
			{
				j--;
				long num4 = ((long)addend._value[j + addend.offset] & (long)((ulong)-1)) + num3;
				array[num2--] = (int)num4;
				num3 = Operator.UnsignedRightShift(num4, 32);
			}
			if (num3 > 0L)
			{
				num++;
				if (array.Length < num)
				{
					int[] array2 = new int[num];
					Array.Copy(array, 0, array2, 1, array.Length);
					array2[0] = 1;
					array = array2;
				}
				else
				{
					array[num2--] = 1;
				}
			}
			this._value = array;
			this.intLen = num;
			this.offset = array.Length - num;
		}

		// Token: 0x06002F44 RID: 12100 RVA: 0x00099140 File Offset: 0x00097340
		private int subtract(MutableBigInteger b)
		{
			MutableBigInteger mutableBigInteger = this;
			int[] array = this._value;
			int num = mutableBigInteger.compare(b);
			if (num == 0)
			{
				this.reset();
				return 0;
			}
			if (num < 0)
			{
				MutableBigInteger mutableBigInteger2 = mutableBigInteger;
				mutableBigInteger = b;
				b = mutableBigInteger2;
			}
			int num2 = mutableBigInteger.intLen;
			if (array.Length < num2)
			{
				array = new int[num2];
			}
			long num3 = 0L;
			int i = mutableBigInteger.intLen;
			int j = b.intLen;
			int num4 = array.Length - 1;
			while (j > 0)
			{
				i--;
				j--;
				num3 = ((long)mutableBigInteger._value[i + mutableBigInteger.offset] & (long)((ulong)-1)) - ((long)b._value[j + b.offset] & (long)((ulong)-1)) - (long)((int)(-(int)(num3 >> 32)));
				array[num4--] = (int)num3;
			}
			while (i > 0)
			{
				i--;
				num3 = ((long)mutableBigInteger._value[i + mutableBigInteger.offset] & (long)((ulong)-1)) - (long)((int)(-(int)(num3 >> 32)));
				array[num4--] = (int)num3;
			}
			this._value = array;
			this.intLen = num2;
			this.offset = this._value.Length - num2;
			this.normalize();
			return num;
		}

		// Token: 0x06002F45 RID: 12101 RVA: 0x00099258 File Offset: 0x00097458
		private int difference(MutableBigInteger b)
		{
			MutableBigInteger mutableBigInteger = this;
			int num = mutableBigInteger.compare(b);
			if (num == 0)
			{
				return 0;
			}
			if (num < 0)
			{
				MutableBigInteger mutableBigInteger2 = mutableBigInteger;
				mutableBigInteger = b;
				b = mutableBigInteger2;
			}
			long num2 = 0L;
			int i = mutableBigInteger.intLen;
			int j = b.intLen;
			while (j > 0)
			{
				i--;
				j--;
				num2 = ((long)mutableBigInteger._value[mutableBigInteger.offset + i] & (long)((ulong)-1)) - ((long)b._value[b.offset + j] & (long)((ulong)-1)) - (long)((int)(-(int)(num2 >> 32)));
				mutableBigInteger._value[mutableBigInteger.offset + i] = (int)num2;
			}
			while (i > 0)
			{
				i--;
				num2 = ((long)mutableBigInteger._value[mutableBigInteger.offset + i] & (long)((ulong)-1)) - (long)((int)(-(int)(num2 >> 32)));
				mutableBigInteger._value[mutableBigInteger.offset + i] = (int)num2;
			}
			mutableBigInteger.normalize();
			return num;
		}

		// Token: 0x06002F46 RID: 12102 RVA: 0x0009932C File Offset: 0x0009752C
		private void multiply(MutableBigInteger y, MutableBigInteger z)
		{
			int num = this.intLen;
			int num2 = y.intLen;
			int num3 = num + num2;
			if (z._value.Length < num3)
			{
				z._value = new int[num3];
			}
			z.offset = 0;
			z.intLen = num3;
			long num4 = 0L;
			int i = num2 - 1;
			int num5 = num2 + num - 1;
			while (i >= 0)
			{
				long num6 = ((long)y._value[i + y.offset] & (long)((ulong)-1)) * ((long)this._value[num - 1 + this.offset] & (long)((ulong)-1)) + num4;
				z._value[num5] = (int)num6;
				num4 = Operator.UnsignedRightShift(num6, 32);
				i--;
				num5--;
			}
			z._value[num - 1] = (int)num4;
			for (int j = num - 2; j >= 0; j--)
			{
				num4 = 0L;
				int k = num2 - 1;
				int num7 = num2 + j;
				while (k >= 0)
				{
					long num8 = ((long)y._value[k + y.offset] & (long)((ulong)-1)) * ((long)this._value[j + this.offset] & (long)((ulong)-1)) + ((long)z._value[num7] & (long)((ulong)-1)) + num4;
					z._value[num7] = (int)num8;
					num4 = Operator.UnsignedRightShift(num8, 32);
					k--;
					num7--;
				}
				z._value[j] = (int)num4;
			}
			z.normalize();
		}

		// Token: 0x06002F47 RID: 12103 RVA: 0x00099480 File Offset: 0x00097680
		public void mul(int y, MutableBigInteger z)
		{
			if (y == 1)
			{
				z.copyValue(this);
				return;
			}
			if (y == 0)
			{
				z.clear();
				return;
			}
			long num = (long)y & (long)((ulong)-1);
			int[] array = (z._value.Length < this.intLen + 1) ? new int[this.intLen + 1] : z._value;
			long num2 = 0L;
			for (int i = this.intLen - 1; i >= 0; i--)
			{
				long num3 = num * ((long)this._value[i + this.offset] & (long)((ulong)-1)) + num2;
				array[i + 1] = (int)num3;
				num2 = Operator.UnsignedRightShift(num3, 32);
			}
			if (num2 == 0L)
			{
				z.offset = 1;
				z.intLen = this.intLen;
			}
			else
			{
				z.offset = 0;
				z.intLen = this.intLen + 1;
				array[0] = (int)num2;
			}
			z._value = array;
		}

		// Token: 0x06002F48 RID: 12104 RVA: 0x00099550 File Offset: 0x00097750
		public int divideOneWord(int divisor, MutableBigInteger quotient)
		{
			long num = (long)divisor & (long)((ulong)-1);
			if (this.intLen == 1)
			{
				long num2 = (long)this._value[this.offset] & (long)((ulong)-1);
				int num3 = (int)(num2 / num);
				int result = (int)(num2 - (long)num3 * num);
				quotient._value[0] = num3;
				quotient.intLen = ((num3 == 0) ? 0 : 1);
				quotient.offset = 0;
				return result;
			}
			if (quotient._value.Length < this.intLen)
			{
				quotient._value = new int[this.intLen];
			}
			quotient.offset = 0;
			quotient.intLen = this.intLen;
			int num4 = BigInteger.NumberOfLeadingZeros(divisor);
			int num5 = this._value[this.offset];
			long num6 = (long)num5 & (long)((ulong)-1);
			if (num6 < num)
			{
				quotient._value[0] = 0;
			}
			else
			{
				quotient._value[0] = (int)(num6 / num);
				num5 = (int)(num6 - (long)quotient._value[0] * num);
				num6 = ((long)num5 & (long)((ulong)-1));
			}
			int num7 = this.intLen;
			int[] array = new int[2];
			while (--num7 > 0)
			{
				long num8 = num6 << 32 | ((long)this._value[this.offset + this.intLen - num7] & (long)((ulong)-1));
				if (num8 >= 0L)
				{
					array[0] = (int)(num8 / num);
					array[1] = (int)(num8 - (long)array[0] * num);
				}
				else
				{
					this.divWord(array, num8, divisor);
				}
				quotient._value[this.intLen - num7] = array[0];
				num5 = array[1];
				num6 = ((long)num5 & (long)((ulong)-1));
			}
			quotient.normalize();
			if (num4 > 0)
			{
				return num5 % divisor;
			}
			return num5;
		}

		// Token: 0x06002F49 RID: 12105 RVA: 0x000996D4 File Offset: 0x000978D4
		public MutableBigInteger divide(MutableBigInteger b, MutableBigInteger quotient)
		{
			if (b.intLen == 0)
			{
				throw new ArithmeticException("BigInteger divide by zero");
			}
			if (this.intLen == 0)
			{
				quotient.intLen = quotient.offset;
				return new MutableBigInteger();
			}
			int num = this.compare(b);
			if (num < 0)
			{
				quotient.intLen = (quotient.offset = 0);
				return new MutableBigInteger(this);
			}
			if (num == 0)
			{
				quotient._value[0] = (quotient.intLen = 1);
				quotient.offset = 0;
				return new MutableBigInteger();
			}
			quotient.clear();
			if (b.intLen != 1)
			{
				int[] divisor = MutableBigInteger.ArraysCopyOfRange(b._value, b.offset, b.offset + b.intLen);
				return this.divideMagnitude(divisor, quotient);
			}
			int num2 = this.divideOneWord(b._value[b.offset], quotient);
			if (num2 == 0)
			{
				return new MutableBigInteger();
			}
			return new MutableBigInteger(num2);
		}

		// Token: 0x06002F4A RID: 12106 RVA: 0x000997B0 File Offset: 0x000979B0
		public long divide(long v, MutableBigInteger quotient)
		{
			if (v == 0L)
			{
				throw new ArithmeticException("BigInteger divide by zero");
			}
			if (this.intLen == 0)
			{
				quotient.intLen = (quotient.offset = 0);
				return 0L;
			}
			if (v < 0L)
			{
				v = -v;
			}
			int num = (int)Operator.UnsignedRightShift(v, 32);
			quotient.clear();
			if (num == 0)
			{
				return (long)this.divideOneWord((int)v, quotient) & (long)((ulong)-1);
			}
			int[] divisor = new int[]
			{
				num,
				(int)(v & (long)((ulong)-1))
			};
			return this.divideMagnitude(divisor, quotient).toLong();
		}

		// Token: 0x06002F4B RID: 12107 RVA: 0x00099834 File Offset: 0x00097A34
		private MutableBigInteger divideMagnitude(int[] divisor, MutableBigInteger quotient)
		{
			MutableBigInteger mutableBigInteger = new MutableBigInteger(new int[this.intLen + 1]);
			Array.Copy(this._value, this.offset, mutableBigInteger._value, 1, this.intLen);
			mutableBigInteger.intLen = this.intLen;
			mutableBigInteger.offset = 1;
			int num = mutableBigInteger.intLen;
			int num2 = divisor.Length;
			int num3 = num - num2 + 1;
			if (quotient._value.Length < num3)
			{
				quotient._value = new int[num3];
				quotient.offset = 0;
			}
			quotient.intLen = num3;
			int[] value = quotient._value;
			int num4 = BigInteger.NumberOfLeadingZeros(divisor[0]);
			if (num4 > 0)
			{
				BigInteger.PrimitiveLeftShift(divisor, num2, num4);
				mutableBigInteger.leftShift(num4);
			}
			if (mutableBigInteger.intLen == num)
			{
				mutableBigInteger.offset = 0;
				mutableBigInteger._value[0] = 0;
				mutableBigInteger.intLen++;
			}
			int num5 = divisor[0];
			long num6 = (long)num5 & (long)((ulong)-1);
			int num7 = divisor[1];
			int[] array = new int[2];
			for (int i = 0; i < num3; i++)
			{
				bool flag = false;
				int num8 = mutableBigInteger._value[i + mutableBigInteger.offset];
				int num9 = (int)((long)num8 + (long)((ulong)int.MinValue));
				int num10 = mutableBigInteger._value[i + 1 + mutableBigInteger.offset];
				int num11;
				int num12;
				if (num8 == num5)
				{
					num11 = -1;
					num12 = num8 + num10;
					flag = ((long)num12 + (long)((ulong)int.MinValue) < (long)num9);
				}
				else
				{
					long num13 = (long)num8 << 32 | ((long)num10 & (long)((ulong)-1));
					if (num13 >= 0L)
					{
						num11 = (int)(num13 / num6);
						num12 = (int)(num13 - (long)num11 * num6);
					}
					else
					{
						this.divWord(array, num13, num5);
						num11 = array[0];
						num12 = array[1];
					}
				}
				if (num11 != 0)
				{
					if (!flag)
					{
						long num14 = (long)mutableBigInteger._value[i + 2 + mutableBigInteger.offset] & (long)((ulong)-1);
						long two = ((long)num12 & (long)((ulong)-1)) << 32 | num14;
						long num15 = ((long)num7 & (long)((ulong)-1)) * ((long)num11 & (long)((ulong)-1));
						if (this.unsignedLongCompare(num15, two))
						{
							num11--;
							num12 = (int)(((long)num12 & (long)((ulong)-1)) + num6);
							if (((long)num12 & (long)((ulong)-1)) >= num6)
							{
								num15 -= ((long)num7 & (long)((ulong)-1));
								two = (((long)num12 & (long)((ulong)-1)) << 32 | num14);
								if (this.unsignedLongCompare(num15, two))
								{
									num11--;
								}
							}
						}
					}
					mutableBigInteger._value[i + mutableBigInteger.offset] = 0;
					int num16 = this.mulsub(mutableBigInteger._value, divisor, num11, num2, i + mutableBigInteger.offset);
					if ((int)((long)num16 + (long)((ulong)-2147483648)) > num9)
					{
						this.divadd(divisor, mutableBigInteger._value, i + 1 + mutableBigInteger.offset);
						num11--;
					}
					value[i] = num11;
				}
			}
			if (num4 > 0)
			{
				mutableBigInteger.rightShift(num4);
			}
			quotient.normalize();
			mutableBigInteger.normalize();
			return mutableBigInteger;
		}

		// Token: 0x06002F4C RID: 12108 RVA: 0x00099AED File Offset: 0x00097CED
		private bool unsignedLongCompare(long one, long two)
		{
			return one + long.MinValue > two + long.MinValue;
		}

		// Token: 0x06002F4D RID: 12109 RVA: 0x00099B08 File Offset: 0x00097D08
		private void divWord(int[] result, long n, int d)
		{
			long num = (long)d & (long)((ulong)-1);
			if (num == 1L)
			{
				result[0] = (int)n;
				result[1] = 0;
				return;
			}
			long num2 = Operator.UnsignedRightShift(n, 1) / Operator.UnsignedRightShift(num, 1);
			long num3 = n - num2 * num;
			while (num3 < 0L)
			{
				num3 += num;
				num2 -= 1L;
			}
			while (num3 >= num)
			{
				num3 -= num;
				num2 += 1L;
			}
			result[0] = (int)num2;
			result[1] = (int)num3;
		}

		// Token: 0x06002F4E RID: 12110 RVA: 0x00099B6C File Offset: 0x00097D6C
		private MutableBigInteger hybridGCD(MutableBigInteger b)
		{
			MutableBigInteger mutableBigInteger = this;
			MutableBigInteger quotient = new MutableBigInteger();
			while (b.intLen != 0)
			{
				if (Math.Abs(mutableBigInteger.intLen - b.intLen) < 2)
				{
					return mutableBigInteger.binaryGCD(b);
				}
				MutableBigInteger mutableBigInteger2 = mutableBigInteger.divide(b, quotient);
				mutableBigInteger = b;
				b = mutableBigInteger2;
			}
			return mutableBigInteger;
		}

		// Token: 0x06002F4F RID: 12111 RVA: 0x00099BB8 File Offset: 0x00097DB8
		private MutableBigInteger binaryGCD(MutableBigInteger v)
		{
			MutableBigInteger mutableBigInteger = this;
			MutableBigInteger mutableBigInteger2 = new MutableBigInteger();
			int lowestSetBit = mutableBigInteger.getLowestSetBit();
			int lowestSetBit2 = v.getLowestSetBit();
			int num = (lowestSetBit < lowestSetBit2) ? lowestSetBit : lowestSetBit2;
			if (num != 0)
			{
				mutableBigInteger.rightShift(num);
				v.rightShift(num);
			}
			bool flag = num == lowestSetBit;
			MutableBigInteger mutableBigInteger3 = flag ? v : mutableBigInteger;
			int num2 = flag ? -1 : 1;
			int lowestSetBit3;
			while ((lowestSetBit3 = mutableBigInteger3.getLowestSetBit()) >= 0)
			{
				mutableBigInteger3.rightShift(lowestSetBit3);
				if (num2 > 0)
				{
					mutableBigInteger = mutableBigInteger3;
				}
				else
				{
					v = mutableBigInteger3;
				}
				if (mutableBigInteger.intLen < 2 && v.intLen < 2)
				{
					int num3 = mutableBigInteger._value[mutableBigInteger.offset];
					int b = v._value[v.offset];
					num3 = MutableBigInteger.binaryGcd(num3, b);
					mutableBigInteger2._value[0] = num3;
					mutableBigInteger2.intLen = 1;
					mutableBigInteger2.offset = 0;
					if (num > 0)
					{
						mutableBigInteger2.leftShift(num);
					}
					return mutableBigInteger2;
				}
				if ((num2 = mutableBigInteger.difference(v)) == 0)
				{
					break;
				}
				mutableBigInteger3 = ((num2 >= 0) ? mutableBigInteger : v);
			}
			if (num > 0)
			{
				mutableBigInteger.leftShift(num);
			}
			return mutableBigInteger;
		}

		// Token: 0x06002F50 RID: 12112 RVA: 0x00099CC8 File Offset: 0x00097EC8
		private static int binaryGcd(int a, int b)
		{
			if (b == 0)
			{
				return a;
			}
			if (a == 0)
			{
				return b;
			}
			int num = BigInteger.NumberOfTrailingZeros(a);
			int num2 = BigInteger.NumberOfTrailingZeros(b);
			a = Operator.UnsignedRightShift(a, num);
			b = Operator.UnsignedRightShift(b, num2);
			int num3 = (num < num2) ? num : num2;
			while (a != b)
			{
				if ((long)a + (long)((ulong)-2147483648) > (long)b + (long)((ulong)-2147483648))
				{
					a -= b;
					a = Operator.UnsignedRightShift(a, BigInteger.NumberOfTrailingZeros(a));
				}
				else
				{
					b -= a;
					b = Operator.UnsignedRightShift(b, BigInteger.NumberOfTrailingZeros(b));
				}
			}
			return a << num3;
		}

		// Token: 0x06002F51 RID: 12113 RVA: 0x00099D50 File Offset: 0x00097F50
		private MutableBigInteger mutableModInverse(MutableBigInteger p)
		{
			if (p.isOdd())
			{
				return this.modInverse(p);
			}
			if (this.isEven())
			{
				throw new ArithmeticException("BigInteger not invertible.");
			}
			int lowestSetBit = p.getLowestSetBit();
			MutableBigInteger mutableBigInteger = new MutableBigInteger(p);
			mutableBigInteger.rightShift(lowestSetBit);
			if (mutableBigInteger.isOne())
			{
				return this.modInverseMP2(lowestSetBit);
			}
			MutableBigInteger mutableBigInteger2 = this.modInverse(mutableBigInteger);
			MutableBigInteger mutableBigInteger3 = this.modInverseMP2(lowestSetBit);
			MutableBigInteger y = MutableBigInteger.modInverseBP2(mutableBigInteger, lowestSetBit);
			MutableBigInteger y2 = mutableBigInteger.modInverseMP2(lowestSetBit);
			MutableBigInteger mutableBigInteger4 = new MutableBigInteger();
			MutableBigInteger mutableBigInteger5 = new MutableBigInteger();
			MutableBigInteger mutableBigInteger6 = new MutableBigInteger();
			mutableBigInteger2.leftShift(lowestSetBit);
			mutableBigInteger2.multiply(y, mutableBigInteger6);
			mutableBigInteger3.multiply(mutableBigInteger, mutableBigInteger4);
			mutableBigInteger4.multiply(y2, mutableBigInteger5);
			mutableBigInteger6.add(mutableBigInteger5);
			return mutableBigInteger6.divide(p, mutableBigInteger4);
		}

		// Token: 0x06002F52 RID: 12114 RVA: 0x00099E14 File Offset: 0x00098014
		private MutableBigInteger modInverseMP2(int k)
		{
			if (this.isEven())
			{
				throw new ArithmeticException("Non-invertible. (GCD != 1)");
			}
			if (k > 64)
			{
				return this.euclidModInverse(k);
			}
			int num = MutableBigInteger.inverseMod32(this._value[this.offset + this.intLen - 1]);
			if (k < 33)
			{
				num = ((k == 32) ? num : (num & (1 << k) - 1));
				return new MutableBigInteger(num);
			}
			long num2 = (long)this._value[this.offset + this.intLen - 1] & (long)((ulong)-1);
			if (this.intLen > 1)
			{
				num2 |= (long)this._value[this.offset + this.intLen - 2] << 32;
			}
			long num3 = (long)num & (long)((ulong)-1);
			num3 *= 2L - num2 * num3;
			num3 = ((k == 64) ? num3 : (num3 & (1L << k) - 1L));
			MutableBigInteger mutableBigInteger = new MutableBigInteger(new int[2]);
			mutableBigInteger._value[0] = (int)Operator.UnsignedRightShift(num3, 32);
			mutableBigInteger._value[1] = (int)num3;
			mutableBigInteger.intLen = 2;
			mutableBigInteger.normalize();
			return mutableBigInteger;
		}

		// Token: 0x06002F53 RID: 12115 RVA: 0x00099F18 File Offset: 0x00098118
		private static int inverseMod32(int val)
		{
			int num = val * (2 - val * val);
			num *= 2 - val * num;
			num *= 2 - val * num;
			return num * (2 - val * num);
		}

		// Token: 0x06002F54 RID: 12116 RVA: 0x00099F48 File Offset: 0x00098148
		private static MutableBigInteger modInverseBP2(MutableBigInteger mod, int k)
		{
			return MutableBigInteger.fixup(new MutableBigInteger(1), new MutableBigInteger(mod), k);
		}

		// Token: 0x06002F55 RID: 12117 RVA: 0x00099F5C File Offset: 0x0009815C
		private MutableBigInteger modInverse(MutableBigInteger mod)
		{
			throw new NotImplementedException("This method uses SignedMutableBigInteger class.");
		}

		// Token: 0x06002F56 RID: 12118 RVA: 0x00099F68 File Offset: 0x00098168
		private static MutableBigInteger fixup(MutableBigInteger c, MutableBigInteger p, int k)
		{
			MutableBigInteger mutableBigInteger = new MutableBigInteger();
			int num = -MutableBigInteger.inverseMod32(p._value[p.offset + p.intLen - 1]);
			int i = 0;
			int num2 = k >> 5;
			while (i < num2)
			{
				int y = num * c._value[c.offset + c.intLen - 1];
				p.mul(y, mutableBigInteger);
				c.add(mutableBigInteger);
				c.intLen--;
				i++;
			}
			int num3 = k & 31;
			if (num3 != 0)
			{
				int num4 = num * c._value[c.offset + c.intLen - 1];
				num4 &= (1 << num3) - 1;
				p.mul(num4, mutableBigInteger);
				c.add(mutableBigInteger);
				c.rightShift(num3);
			}
			while (c.compare(p) >= 0)
			{
				c.subtract(p);
			}
			return c;
		}

		// Token: 0x06002F57 RID: 12119 RVA: 0x0009A040 File Offset: 0x00098240
		private MutableBigInteger euclidModInverse(int k)
		{
			MutableBigInteger mutableBigInteger = new MutableBigInteger(1);
			mutableBigInteger.leftShift(k);
			MutableBigInteger mutableBigInteger2 = new MutableBigInteger(mutableBigInteger);
			MutableBigInteger mutableBigInteger3 = new MutableBigInteger(this);
			MutableBigInteger mutableBigInteger4 = new MutableBigInteger();
			MutableBigInteger mutableBigInteger5 = mutableBigInteger.divide(mutableBigInteger3, mutableBigInteger4);
			mutableBigInteger = mutableBigInteger5;
			MutableBigInteger mutableBigInteger6 = new MutableBigInteger(mutableBigInteger4);
			MutableBigInteger mutableBigInteger7 = new MutableBigInteger(1);
			MutableBigInteger mutableBigInteger8 = new MutableBigInteger();
			while (!mutableBigInteger.isOne())
			{
				mutableBigInteger5 = mutableBigInteger3.divide(mutableBigInteger, mutableBigInteger4);
				if (mutableBigInteger5.intLen == 0)
				{
					throw new ArithmeticException("BigInteger not invertible.");
				}
				MutableBigInteger mutableBigInteger9 = mutableBigInteger5;
				mutableBigInteger3 = mutableBigInteger9;
				if (mutableBigInteger4.intLen == 1)
				{
					mutableBigInteger6.mul(mutableBigInteger4._value[mutableBigInteger4.offset], mutableBigInteger8);
				}
				else
				{
					mutableBigInteger4.multiply(mutableBigInteger6, mutableBigInteger8);
				}
				mutableBigInteger9 = mutableBigInteger4;
				mutableBigInteger4 = mutableBigInteger8;
				mutableBigInteger8 = mutableBigInteger9;
				mutableBigInteger7.add(mutableBigInteger4);
				if (mutableBigInteger3.isOne())
				{
					return mutableBigInteger7;
				}
				mutableBigInteger5 = mutableBigInteger.divide(mutableBigInteger3, mutableBigInteger4);
				if (mutableBigInteger5.intLen == 0)
				{
					throw new ArithmeticException("BigInteger not invertible.");
				}
				mutableBigInteger = mutableBigInteger5;
				if (mutableBigInteger4.intLen == 1)
				{
					mutableBigInteger7.mul(mutableBigInteger4._value[mutableBigInteger4.offset], mutableBigInteger8);
				}
				else
				{
					mutableBigInteger4.multiply(mutableBigInteger7, mutableBigInteger8);
				}
				mutableBigInteger9 = mutableBigInteger4;
				mutableBigInteger4 = mutableBigInteger8;
				mutableBigInteger8 = mutableBigInteger9;
				mutableBigInteger6.add(mutableBigInteger4);
			}
			mutableBigInteger2.subtract(mutableBigInteger6);
			return mutableBigInteger2;
		}

		// Token: 0x04001789 RID: 6025
		private const long LONG_MASK = 4294967295L;

		// Token: 0x0400178A RID: 6026
		private const long INFLATED = -9223372036854775808L;

		// Token: 0x0400178B RID: 6027
		private int[] _value;

		// Token: 0x0400178C RID: 6028
		private int intLen;

		// Token: 0x0400178D RID: 6029
		private int offset;

		// Token: 0x0400178E RID: 6030
		private static readonly MutableBigInteger One = new MutableBigInteger(1);
	}
}
