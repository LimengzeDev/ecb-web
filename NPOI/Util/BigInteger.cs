using System;
using System.Globalization;
using System.Text;

namespace NPOI.Util
{
	// Token: 0x02000574 RID: 1396
	public class BigInteger : IComparable<BigInteger>
	{
		// Token: 0x06002ED7 RID: 11991 RVA: 0x0009676C File Offset: 0x0009496C
		static BigInteger()
		{
			BigInteger.Init();
		}

		// Token: 0x06002ED8 RID: 11992 RVA: 0x00096AB4 File Offset: 0x00094CB4
		private static void Init()
		{
			if (BigInteger.zeros[63] == null)
			{
				for (int i = 1; i <= 16; i++)
				{
					int[] magnitude = new int[]
					{
						i
					};
					BigInteger.posConst[i] = new BigInteger(magnitude, 1);
					BigInteger.negConst[i] = new BigInteger(magnitude, -1);
				}
				BigInteger.zeros[63] = "000000000000000000000000000000000000000000000000000000000000000";
				for (int j = 0; j < 63; j++)
				{
					BigInteger.zeros[j] = BigInteger.zeros[63].Substring(0, j);
				}
			}
		}

		// Token: 0x06002ED9 RID: 11993 RVA: 0x00096B2F File Offset: 0x00094D2F
		public BigInteger(int[] magnitude, int signum)
		{
			this._signum = ((magnitude.Length == 0) ? 0 : signum);
			this.mag = magnitude;
		}

		// Token: 0x06002EDA RID: 11994 RVA: 0x00096B50 File Offset: 0x00094D50
		public BigInteger(byte[] val)
		{
			if (val.Length == 0)
			{
				throw new ArgumentException("Zero length BigInteger");
			}
			if ((sbyte)val[0] < 0)
			{
				this.mag = BigInteger.makePositive(val);
				this._signum = -1;
				return;
			}
			this.mag = BigInteger.stripLeadingZeroBytes(val);
			this._signum = ((this.mag.Length == 0) ? 0 : 1);
		}

		// Token: 0x06002EDB RID: 11995 RVA: 0x00096BB0 File Offset: 0x00094DB0
		public BigInteger(int[] val)
		{
			if (val.Length == 0)
			{
				throw new ArgumentException("Zero length BigInteger");
			}
			if (val[0] < 0)
			{
				this.mag = BigInteger.makePositive(val);
				this._signum = -1;
				return;
			}
			this.mag = BigInteger.TrustedStripLeadingZeroInts(val);
			this._signum = ((this.mag.Length == 0) ? 0 : 1);
		}

		// Token: 0x06002EDC RID: 11996 RVA: 0x00096C10 File Offset: 0x00094E10
		public BigInteger(long val)
		{
			if (val < 0L)
			{
				val = -val;
				this._signum = -1;
			}
			else
			{
				this._signum = 1;
			}
			int num = (int)Operator.UnsignedRightShift(val, 32);
			if (num == 0)
			{
				this.mag = new int[1];
				this.mag[0] = (int)val;
				return;
			}
			this.mag = new int[2];
			this.mag[0] = num;
			this.mag[1] = (int)val;
		}

		// Token: 0x06002EDD RID: 11997 RVA: 0x00096C7F File Offset: 0x00094E7F
		public BigInteger(string val) : this(val, 10)
		{
		}

		// Token: 0x06002EDE RID: 11998 RVA: 0x00096C8C File Offset: 0x00094E8C
		public BigInteger(string val, int radix)
		{
			int i = 0;
			int length = val.Length;
			if (radix < 2 || radix > 36)
			{
				throw new FormatException("Radix out of range");
			}
			if (length == 0)
			{
				throw new FormatException("Zero length BigInteger");
			}
			int signum = 1;
			int num = val.LastIndexOf('-');
			int num2 = val.LastIndexOf('+');
			if (num + num2 > -1)
			{
				throw new FormatException("Illegal embedded sign character");
			}
			if (num == 0 || num2 == 0)
			{
				i = 1;
				if (length == 1)
				{
					throw new FormatException("Zero length BigInteger");
				}
			}
			if (num == 0)
			{
				signum = -1;
			}
			while (i < length && val[i] == '0')
			{
				i++;
			}
			if (i == length)
			{
				this._signum = 0;
				this.mag = BigInteger.ZERO.mag;
				return;
			}
			int num3 = length - i;
			this._signum = signum;
			int num4 = (int)(Operator.UnsignedRightShift((long)num3 * BigInteger.bitsPerDigit[radix], 10) + 1L);
			int num5 = Operator.UnsignedRightShift(num4 + 31, 5);
			int[] array = new int[num5];
			int num6 = num3 % BigInteger.digitsPerInt[radix];
			if (num6 == 0)
			{
				num6 = BigInteger.digitsPerInt[radix];
			}
			string s = val.Substring(i, i += num6);
			array[num5 - 1] = int.Parse(s, CultureInfo.InvariantCulture);
			if (array[num5 - 1] < 0)
			{
				throw new FormatException("Illegal digit");
			}
			int y = BigInteger.intRadix[radix];
			while (i < length)
			{
				s = val.Substring(i, i += BigInteger.digitsPerInt[radix]);
				int num7 = int.Parse(s, CultureInfo.InvariantCulture);
				if (num7 < 0)
				{
					throw new FormatException("Illegal digit");
				}
				BigInteger.DestructiveMulAdd(array, y, num7);
			}
			this.mag = BigInteger.TrustedStripLeadingZeroInts(array);
		}

		// Token: 0x06002EDF RID: 11999 RVA: 0x00096E28 File Offset: 0x00095028
		private static int[] TrustedStripLeadingZeroInts(int[] val)
		{
			int num = val.Length;
			int num2 = 0;
			while (num2 < num && val[num2] == 0)
			{
				num2++;
			}
			if (num2 != 0)
			{
				return Arrays.CopyOfRange(val, num2, num);
			}
			return val;
		}

		// Token: 0x06002EE0 RID: 12000 RVA: 0x00096E58 File Offset: 0x00095058
		private static void DestructiveMulAdd(int[] x, int y, int z)
		{
			long num = (long)y & (long)((ulong)-1);
			long num2 = (long)z & (long)((ulong)-1);
			int num3 = x.Length;
			long num4 = 0L;
			for (int i = num3 - 1; i >= 0; i--)
			{
				long num5 = num * ((long)x[i] & (long)((ulong)-1)) + num4;
				x[i] = (int)num5;
				num4 = Operator.UnsignedRightShift(num5, 32);
			}
			long num6 = ((long)x[num3 - 1] & (long)((ulong)-1)) + num2;
			x[num3 - 1] = (int)num6;
			num4 = Operator.UnsignedRightShift(num6, 32);
			for (int j = num3 - 2; j >= 0; j--)
			{
				num6 = ((long)x[j] & (long)((ulong)-1)) + num4;
				x[j] = (int)num6;
				num4 = Operator.UnsignedRightShift(num6, 32);
			}
		}

		// Token: 0x06002EE1 RID: 12001 RVA: 0x00096F00 File Offset: 0x00095100
		public string ToString(int radix)
		{
			if (this._signum == 0)
			{
				return "0";
			}
			if (radix < 2 || radix > 36)
			{
				radix = 10;
			}
			if (radix != 10)
			{
				throw new ArgumentException("Only support 10 radix rendering");
			}
			int num = (4 * this.mag.Length + 6) / 7;
			string[] array = new string[num];
			BigInteger bigInteger = this.Abs();
			int num2 = 0;
			while (bigInteger._signum != 0)
			{
				BigInteger bigInteger2 = BigInteger.longRadix[radix];
				MutableBigInteger mutableBigInteger = new MutableBigInteger();
				MutableBigInteger mutableBigInteger2 = new MutableBigInteger(bigInteger.mag);
				MutableBigInteger b = new MutableBigInteger(bigInteger2.mag);
				MutableBigInteger mutableBigInteger3 = mutableBigInteger2.divide(b, mutableBigInteger);
				BigInteger bigInteger3 = mutableBigInteger.toBigInteger(bigInteger._signum * bigInteger2._signum);
				BigInteger bigInteger4 = mutableBigInteger3.toBigInteger(bigInteger._signum * bigInteger2._signum);
				array[num2++] = bigInteger4.LongValue().ToString(CultureInfo.InvariantCulture);
				bigInteger = bigInteger3;
			}
			StringBuilder stringBuilder = new StringBuilder(num2 * BigInteger.digitsPerLong[radix] + 1);
			if (this._signum < 0)
			{
				stringBuilder.Append('-');
			}
			stringBuilder.Append(array[num2 - 1]);
			for (int i = num2 - 2; i >= 0; i--)
			{
				int num3 = BigInteger.digitsPerLong[radix] - array[i].Length;
				if (num3 != 0)
				{
					stringBuilder.Append(BigInteger.zeros[num3]);
				}
				stringBuilder.Append(array[i]);
			}
			return stringBuilder.ToString();
		}

		// Token: 0x06002EE2 RID: 12002 RVA: 0x0009706C File Offset: 0x0009526C
		public static BigInteger ValueOf(long val)
		{
			BigInteger.Init();
			if (val == 0L)
			{
				return BigInteger.ZERO;
			}
			if (val > 0L && val <= 16L)
			{
				return BigInteger.posConst[(int)val];
			}
			if (val < 0L && val >= -16L)
			{
				return BigInteger.negConst[(int)(-(int)val)];
			}
			return new BigInteger(val);
		}

		// Token: 0x06002EE3 RID: 12003 RVA: 0x000970B8 File Offset: 0x000952B8
		private static BigInteger ValueOf(int[] val)
		{
			if (val[0] <= 0)
			{
				return new BigInteger(val);
			}
			return new BigInteger(val, 1);
		}

		// Token: 0x06002EE4 RID: 12004 RVA: 0x000970CE File Offset: 0x000952CE
		public static int BitLengthForInt(int n)
		{
			return 32 - BigInteger.NumberOfLeadingZeros(n);
		}

		// Token: 0x06002EE5 RID: 12005 RVA: 0x000970DC File Offset: 0x000952DC
		public int BitLength()
		{
			int num = this.bitLength - 1;
			if (num == -1)
			{
				int[] array = this.mag;
				int num2 = array.Length;
				if (num2 == 0)
				{
					num = 0;
				}
				else
				{
					int num3 = (num2 - 1 << 5) + BigInteger.BitLengthForInt(this.mag[0]);
					if (this._signum < 0)
					{
						bool flag = BigInteger.BitCountForInt(this.mag[0]) == 1;
						int num4 = 1;
						while (num4 < num2 && flag)
						{
							flag = (this.mag[num4] == 0);
							num4++;
						}
						num = (flag ? (num3 - 1) : num3);
					}
					else
					{
						num = num3;
					}
				}
				this.bitLength = num + 1;
			}
			return num;
		}

		// Token: 0x06002EE6 RID: 12006 RVA: 0x00097174 File Offset: 0x00095374
		public int BitCount()
		{
			int num = this.bitCount - 1;
			if (num == -1)
			{
				num = 0;
				for (int i = 0; i < this.mag.Length; i++)
				{
					num += BigInteger.BitCountForInt(this.mag[i]);
				}
				if (this._signum < 0)
				{
					int num2 = 0;
					int num3 = this.mag.Length - 1;
					while (this.mag[num3] == 0)
					{
						num2 += 32;
						num3--;
					}
					num2 += BigInteger.NumberOfTrailingZeros(this.mag[num3]);
					num += num2 - 1;
				}
				this.bitCount = num + 1;
			}
			return num;
		}

		// Token: 0x06002EE7 RID: 12007 RVA: 0x000971FE File Offset: 0x000953FE
		public BigInteger Abs()
		{
			if (this._signum < 0)
			{
				return this.Negate();
			}
			return this;
		}

		// Token: 0x06002EE8 RID: 12008 RVA: 0x00097211 File Offset: 0x00095411
		public BigInteger Negate()
		{
			return new BigInteger(this.mag, -this._signum);
		}

		// Token: 0x06002EE9 RID: 12009 RVA: 0x00097228 File Offset: 0x00095428
		public BigInteger Pow(int exponent)
		{
			if (exponent < 0)
			{
				throw new ArithmeticException("Negative exponent");
			}
			if (this._signum != 0)
			{
				int signum = (this._signum < 0 && (exponent & 1) == 1) ? -1 : 1;
				int[] array = this.mag;
				int[] array2 = new int[]
				{
					1
				};
				while (exponent != 0)
				{
					if ((exponent & 1) == 1)
					{
						array2 = this.MultiplyToLen(array2, array2.Length, array, array.Length, null);
						array2 = BigInteger.TrustedStripLeadingZeroInts(array2);
					}
					exponent = Operator.UnsignedRightShift(exponent, 1);
					if (exponent != 0)
					{
						array = BigInteger.squareToLen(array, array.Length, null);
						array = BigInteger.TrustedStripLeadingZeroInts(array);
					}
				}
				return new BigInteger(array2, signum);
			}
			if (exponent != 0)
			{
				return this;
			}
			return BigInteger.One;
		}

		// Token: 0x06002EEA RID: 12010 RVA: 0x000972C8 File Offset: 0x000954C8
		private int[] MultiplyToLen(int[] x, int xlen, int[] y, int ylen, int[] z)
		{
			int num = xlen - 1;
			int num2 = ylen - 1;
			if (z == null || z.Length < xlen + ylen)
			{
				z = new int[xlen + ylen];
			}
			long num3 = 0L;
			int i = num2;
			int num4 = num2 + 1 + num;
			while (i >= 0)
			{
				long num5 = ((long)y[i] & (long)((ulong)-1)) * ((long)x[num] & (long)((ulong)-1)) + num3;
				z[num4] = (int)num5;
				num3 = Operator.UnsignedRightShift(num5, 32);
				i--;
				num4--;
			}
			z[num] = (int)num3;
			for (int j = num - 1; j >= 0; j--)
			{
				num3 = 0L;
				int k = num2;
				int num6 = num2 + 1 + j;
				while (k >= 0)
				{
					long num7 = ((long)y[k] & (long)((ulong)-1)) * ((long)x[j] & (long)((ulong)-1)) + ((long)z[num6] & (long)((ulong)-1)) + num3;
					z[num6] = (int)num7;
					num3 = Operator.UnsignedRightShift(num7, 32);
					k--;
					num6--;
				}
				z[j] = (int)num3;
			}
			return z;
		}

		// Token: 0x06002EEB RID: 12011 RVA: 0x000973AC File Offset: 0x000955AC
		private static int mulAdd(int[] output, int[] input, int offset, int len, int k)
		{
			long num = (long)k & (long)((ulong)-1);
			long num2 = 0L;
			offset = output.Length - offset - 1;
			for (int i = len - 1; i >= 0; i--)
			{
				long num3 = ((long)input[i] & (long)((ulong)-1)) * num + ((long)output[offset] & (long)((ulong)-1)) + num2;
				output[offset--] = (int)num3;
				num2 = Operator.UnsignedRightShift(num3, 32);
			}
			return (int)num2;
		}

		// Token: 0x06002EEC RID: 12012 RVA: 0x00097404 File Offset: 0x00095604
		private static int[] squareToLen(int[] x, int len, int[] z)
		{
			int num = len << 1;
			if (z == null || z.Length < num)
			{
				z = new int[num];
			}
			int num2 = 0;
			int i = 0;
			int num3 = 0;
			while (i < len)
			{
				long num4 = (long)x[i] & (long)((ulong)-1);
				long num5 = num4 * num4;
				z[num3++] = (num2 << 31 | (int)Operator.UnsignedRightShift(num5, 33));
				z[num3++] = (int)Operator.UnsignedRightShift(num5, 1);
				num2 = (int)num5;
				i++;
			}
			int j = len;
			int num6 = 1;
			while (j > 0)
			{
				int num7 = x[j - 1];
				num7 = BigInteger.mulAdd(z, x, num6, j - 1, num7);
				BigInteger.addOne(z, num6 - 1, j, num7);
				j--;
				num6 += 2;
			}
			BigInteger.PrimitiveLeftShift(z, num, 1);
			z[num - 1] |= (x[len - 1] & 1);
			return z;
		}

		// Token: 0x06002EED RID: 12013 RVA: 0x000974D8 File Offset: 0x000956D8
		public static void PrimitiveLeftShift(int[] a, int len, int n)
		{
			if (len == 0 || n == 0)
			{
				return;
			}
			int val = 32 - n;
			int i = 0;
			int num = a[i];
			int num2 = i + len - 1;
			while (i < num2)
			{
				int num3 = num;
				num = a[i + 1];
				a[i] = (num3 << n | Operator.UnsignedRightShift(num, val));
				i++;
			}
			a[len - 1] <<= n;
		}

		// Token: 0x06002EEE RID: 12014 RVA: 0x0009753C File Offset: 0x0009573C
		private static int addOne(int[] a, int offset, int mlen, int carry)
		{
			offset = a.Length - 1 - mlen - offset;
			long num = ((long)a[offset] & (long)((ulong)-1)) + ((long)carry & (long)((ulong)-1));
			a[offset] = (int)num;
			if (num >> 32 == 0L)
			{
				return 0;
			}
			while (--mlen >= 0)
			{
				if (--offset < 0)
				{
					return 1;
				}
				a[offset]++;
				if (a[offset] != 0)
				{
					return 0;
				}
			}
			return 1;
		}

		// Token: 0x06002EEF RID: 12015 RVA: 0x000975A1 File Offset: 0x000957A1
		public int Signum()
		{
			return this._signum;
		}

		// Token: 0x06002EF0 RID: 12016 RVA: 0x000975AC File Offset: 0x000957AC
		public byte[] ToByteArray()
		{
			int num = this.BitLength() / 8 + 1;
			byte[] array = new byte[num];
			int i = num - 1;
			int num2 = 4;
			int num3 = 0;
			int num4 = 0;
			while (i >= 0)
			{
				if (num2 == 4)
				{
					num3 = this.GetInt(num4++);
					num2 = 1;
				}
				else
				{
					num3 = Operator.UnsignedRightShift(num3, 8);
					num2++;
				}
				array[i] = (byte)num3;
				i--;
			}
			return array;
		}

		// Token: 0x06002EF1 RID: 12017 RVA: 0x0009760D File Offset: 0x0009580D
		private int intLength()
		{
			return Operator.UnsignedRightShift(this.BitLength(), 5) + 1;
		}

		// Token: 0x06002EF2 RID: 12018 RVA: 0x0009761D File Offset: 0x0009581D
		private int signBit()
		{
			if (this._signum >= 0)
			{
				return 0;
			}
			return 1;
		}

		// Token: 0x06002EF3 RID: 12019 RVA: 0x0009762B File Offset: 0x0009582B
		private int signInt()
		{
			if (this._signum >= 0)
			{
				return 0;
			}
			return -1;
		}

		// Token: 0x06002EF4 RID: 12020 RVA: 0x0009763C File Offset: 0x0009583C
		private int GetInt(int n)
		{
			if (n < 0)
			{
				return 0;
			}
			if (n >= this.mag.Length)
			{
				return this.signInt();
			}
			int num = this.mag[this.mag.Length - n - 1];
			if (this._signum >= 0)
			{
				return num;
			}
			if (n > this.FirstNonzeroIntNum())
			{
				return ~num;
			}
			return -num;
		}

		// Token: 0x06002EF5 RID: 12021 RVA: 0x00097690 File Offset: 0x00095890
		private int FirstNonzeroIntNum()
		{
			int num = this.firstNonzeroIntNum - 2;
			if (num == -2)
			{
				int num2 = this.mag.Length;
				int num3 = num2 - 1;
				while (num3 >= 0 && this.mag[num3] == 0)
				{
					num3--;
				}
				num = num2 - num3 - 1;
				this.firstNonzeroIntNum = num + 2;
			}
			return num;
		}

		// Token: 0x06002EF6 RID: 12022 RVA: 0x000976E0 File Offset: 0x000958E0
		private static int[] stripLeadingZeroBytes(byte[] a)
		{
			int num = a.Length;
			int num2 = 0;
			while (num2 < num && a[num2] == 0)
			{
				num2++;
			}
			int num3 = Operator.UnsignedRightShift(num - num2 + 3, 2);
			int[] array = new int[num3];
			int num4 = num - 1;
			for (int i = num3 - 1; i >= 0; i--)
			{
				array[i] = (int)(a[num4--] & byte.MaxValue);
				int val = num4 - num2 + 1;
				int num5 = Math.Min(3, val);
				for (int j = 8; j <= num5 << 3; j += 8)
				{
					array[i] |= (int)(a[num4--] & byte.MaxValue) << j;
				}
			}
			return array;
		}

		// Token: 0x06002EF7 RID: 12023 RVA: 0x00097790 File Offset: 0x00095990
		private static int[] makePositive(byte[] a)
		{
			int num = a.Length;
			int num2 = 0;
			while (num2 < num && (sbyte)a[num2] == -1)
			{
				num2++;
			}
			int num3 = num2;
			while (num3 < num && a[num3] == 0)
			{
				num3++;
			}
			int num4 = (num3 == num) ? 1 : 0;
			int num5 = (num - num2 + num4 + 3) / 4;
			int[] array = new int[num5];
			int num6 = num - 1;
			for (int i = num5 - 1; i >= 0; i--)
			{
				array[i] = (int)(a[num6--] & byte.MaxValue);
				int num7 = Math.Min(3, num6 - num2 + 1);
				if (num7 < 0)
				{
					num7 = 0;
				}
				for (int j = 8; j <= 8 * num7; j += 8)
				{
					array[i] |= (int)(a[num6--] & byte.MaxValue) << j;
				}
				int num8 = Operator.UnsignedRightShift(-1, 8 * (3 - num7));
				array[i] = (~array[i] & num8);
			}
			for (int k = array.Length - 1; k >= 0; k--)
			{
				array[k] = (int)(((long)array[k] & (long)((ulong)-1)) + 1L);
				if (array[k] != 0)
				{
					break;
				}
			}
			return array;
		}

		// Token: 0x06002EF8 RID: 12024 RVA: 0x000978B4 File Offset: 0x00095AB4
		private static int[] makePositive(int[] a)
		{
			int num = 0;
			while (num < a.Length && a[num] == -1)
			{
				num++;
			}
			int num2 = num;
			while (num2 < a.Length && a[num2] == 0)
			{
				num2++;
			}
			int num3 = (num2 == a.Length) ? 1 : 0;
			int[] array = new int[a.Length - num + num3];
			for (int i = num; i < a.Length; i++)
			{
				array[i - num + num3] = ~a[i];
			}
			int num4 = array.Length - 1;
			while (++array[num4] == 0)
			{
				num4--;
			}
			return array;
		}

		// Token: 0x06002EF9 RID: 12025 RVA: 0x0009794C File Offset: 0x00095B4C
		public static int NumberOfLeadingZeros(int i)
		{
			if (i == 0)
			{
				return 32;
			}
			int num = 1;
			if (Operator.UnsignedRightShift(i, 16) == 0)
			{
				num += 16;
				i <<= 16;
			}
			if (Operator.UnsignedRightShift(i, 24) == 0)
			{
				num += 8;
				i <<= 8;
			}
			if (Operator.UnsignedRightShift(i, 28) == 0)
			{
				num += 4;
				i <<= 4;
			}
			if (Operator.UnsignedRightShift(i, 30) == 0)
			{
				num += 2;
				i <<= 2;
			}
			return num - Operator.UnsignedRightShift(i, 31);
		}

		// Token: 0x06002EFA RID: 12026 RVA: 0x000979BC File Offset: 0x00095BBC
		public static int NumberOfTrailingZeros(int i)
		{
			if (i == 0)
			{
				return 32;
			}
			int num = 31;
			int num2 = i << 16;
			if (num2 != 0)
			{
				num -= 16;
				i = num2;
			}
			num2 = i << 8;
			if (num2 != 0)
			{
				num -= 8;
				i = num2;
			}
			num2 = i << 4;
			if (num2 != 0)
			{
				num -= 4;
				i = num2;
			}
			num2 = i << 2;
			if (num2 != 0)
			{
				num -= 2;
				i = num2;
			}
			return num - Operator.UnsignedRightShift(i << 1, 31);
		}

		// Token: 0x06002EFB RID: 12027 RVA: 0x00097A18 File Offset: 0x00095C18
		public static int BitCountForInt(int i)
		{
			uint num = (uint)(i - (int)((uint)i >> 1 & 1431655765U));
			num = (num & 858993459U) + (num >> 2 & 858993459U);
			num = (num + (num >> 4) & 252645135U);
			num += num >> 8;
			num += num >> 16;
			return (int)(num & 63U);
		}

		// Token: 0x06002EFC RID: 12028 RVA: 0x00097A64 File Offset: 0x00095C64
		public int CompareTo(BigInteger val)
		{
			if (this._signum == val._signum)
			{
				switch (this._signum)
				{
				case -1:
					return val.compareMagnitude(this);
				case 1:
					return this.compareMagnitude(val);
				}
				return 0;
			}
			if (this._signum <= val._signum)
			{
				return -1;
			}
			return 1;
		}

		// Token: 0x06002EFD RID: 12029 RVA: 0x00097AC0 File Offset: 0x00095CC0
		private int compareMagnitude(BigInteger val)
		{
			int[] array = this.mag;
			int num = array.Length;
			int[] array2 = val.mag;
			int num2 = array2.Length;
			if (num < num2)
			{
				return -1;
			}
			if (num > num2)
			{
				return 1;
			}
			int i = 0;
			while (i < num)
			{
				int num3 = array[i];
				int num4 = array2[i];
				if (num3 != num4)
				{
					if (((long)num3 & (long)((ulong)-1)) >= ((long)num4 & (long)((ulong)-1)))
					{
						return 1;
					}
					return -1;
				}
				else
				{
					i++;
				}
			}
			return 0;
		}

		// Token: 0x06002EFE RID: 12030 RVA: 0x00097B24 File Offset: 0x00095D24
		public override bool Equals(object x)
		{
			if (object.ReferenceEquals(x, this))
			{
				return true;
			}
			if (!(x is BigInteger) || x == null)
			{
				return false;
			}
			BigInteger bigInteger = (BigInteger)x;
			if (bigInteger._signum != this._signum)
			{
				return false;
			}
			int[] array = this.mag;
			int num = array.Length;
			int[] array2 = bigInteger.mag;
			if (num != array2.Length)
			{
				return false;
			}
			for (int i = 0; i < num; i++)
			{
				if (array2[i] != array[i])
				{
					return false;
				}
			}
			return true;
		}

		// Token: 0x06002EFF RID: 12031 RVA: 0x00097B97 File Offset: 0x00095D97
		public BigInteger Min(BigInteger val)
		{
			if (this.CompareTo(val) >= 0)
			{
				return val;
			}
			return this;
		}

		// Token: 0x06002F00 RID: 12032 RVA: 0x00097BA6 File Offset: 0x00095DA6
		public BigInteger Max(BigInteger val)
		{
			if (this.CompareTo(val) <= 0)
			{
				return val;
			}
			return this;
		}

		// Token: 0x06002F01 RID: 12033 RVA: 0x00097BB8 File Offset: 0x00095DB8
		public override int GetHashCode()
		{
			int num = 0;
			for (int i = 0; i < this.mag.Length; i++)
			{
				num = (int)((long)(31 * num) + ((long)this.mag[i] & (long)((ulong)-1)));
			}
			return num * this._signum;
		}

		// Token: 0x06002F02 RID: 12034 RVA: 0x00097BF8 File Offset: 0x00095DF8
		public int IntValue()
		{
			return this.GetInt(0);
		}

		// Token: 0x06002F03 RID: 12035 RVA: 0x00097C10 File Offset: 0x00095E10
		public BigInteger ShiftLeft(int n)
		{
			if (this._signum == 0)
			{
				return BigInteger.ZERO;
			}
			if (n == 0)
			{
				return this;
			}
			if (n >= 0)
			{
				int num = Operator.UnsignedRightShift(n, 5);
				int num2 = n & 31;
				int num3 = this.mag.Length;
				int[] array;
				if (num2 == 0)
				{
					array = new int[num3 + num];
					for (int i = 0; i < num3; i++)
					{
						array[i] = this.mag[i];
					}
				}
				else
				{
					int num4 = 0;
					int val = 32 - num2;
					int num5 = Operator.UnsignedRightShift(this.mag[0], val);
					if (num5 != 0)
					{
						array = new int[num3 + num + 1];
						array[num4++] = num5;
					}
					else
					{
						array = new int[num3 + num];
					}
					int j = 0;
					while (j < num3 - 1)
					{
						array[num4++] = (this.mag[j++] << (num2 & 31) | Operator.UnsignedRightShift(this.mag[j], val));
					}
					array[num4] = this.mag[j] << num2;
				}
				return new BigInteger(array, this._signum);
			}
			if (n == -2147483648)
			{
				throw new ArithmeticException("Shift distance of Integer.Min_VALUE not supported.");
			}
			return this.ShiftRight(-n);
		}

		// Token: 0x06002F04 RID: 12036 RVA: 0x00097D2C File Offset: 0x00095F2C
		public long LongValue()
		{
			long num = 0L;
			for (int i = 1; i >= 0; i--)
			{
				num = (num << 32) + ((long)this.GetInt(i) & (long)((ulong)-1));
			}
			return num;
		}

		// Token: 0x06002F05 RID: 12037 RVA: 0x00097D5C File Offset: 0x00095F5C
		public BigInteger ShiftRight(int n)
		{
			if (n == 0)
			{
				return this;
			}
			if (n < 0)
			{
				if (n == -2147483648)
				{
					throw new ArithmeticException("Shift distance of Integer.Min_VALUE not supported.");
				}
				return this.ShiftLeft(-n);
			}
			else
			{
				int num = Operator.UnsignedRightShift(n, 5);
				int num2 = n & 31;
				int num3 = this.mag.Length;
				if (num < num3)
				{
					int[] array;
					if (num2 == 0)
					{
						int num4 = num3 - num;
						array = new int[num4];
						for (int i = 0; i < num4; i++)
						{
							array[i] = this.mag[i];
						}
					}
					else
					{
						int num5 = 0;
						int num6 = Operator.UnsignedRightShift(this.mag[0], num2);
						if (num6 != 0)
						{
							array = new int[num3 - num];
							array[num5++] = num6;
						}
						else
						{
							array = new int[num3 - num - 1];
						}
						int num7 = 32 - num2;
						int j = 0;
						while (j < num3 - num - 1)
						{
							array[num5++] = (this.mag[j++] << (num7 & 31) | Operator.UnsignedRightShift(this.mag[j], num2));
						}
					}
					if (this._signum < 0)
					{
						bool flag = false;
						int num8 = num3 - 1;
						int num9 = num3 - num;
						while (num8 >= num9 && !flag)
						{
							flag = (this.mag[num8] != 0);
							num8--;
						}
						if (!flag && num2 != 0)
						{
							flag = (this.mag[num3 - num - 1] << 32 - num2 != 0);
						}
						if (flag)
						{
							array = this.Increment(array);
						}
					}
					return new BigInteger(array, this._signum);
				}
				if (this._signum < 0)
				{
					return BigInteger.negConst[1];
				}
				return BigInteger.ZERO;
			}
		}

		// Token: 0x06002F06 RID: 12038 RVA: 0x00097EE0 File Offset: 0x000960E0
		private int[] Increment(int[] val)
		{
			int num = 0;
			int num2 = val.Length - 1;
			while (num2 >= 0 && num == 0)
			{
				num = ++val[num2];
				num2--;
			}
			if (num == 0)
			{
				val = new int[val.Length + 1];
				val[0] = 1;
			}
			return val;
		}

		// Token: 0x06002F07 RID: 12039 RVA: 0x00097F30 File Offset: 0x00096130
		public BigInteger and(BigInteger val)
		{
			int[] array = new int[Math.Max(this.intLength(), val.intLength())];
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = (this.GetInt(array.Length - i - 1) & val.GetInt(array.Length - i - 1));
			}
			return BigInteger.ValueOf(array);
		}

		// Token: 0x06002F08 RID: 12040 RVA: 0x00097F88 File Offset: 0x00096188
		public BigInteger Not()
		{
			int[] array = new int[this.intLength()];
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = ~this.GetInt(array.Length - i - 1);
			}
			return BigInteger.ValueOf(array);
		}

		// Token: 0x06002F09 RID: 12041 RVA: 0x00097FC8 File Offset: 0x000961C8
		public BigInteger Or(BigInteger val)
		{
			int[] array = new int[Math.Max(this.intLength(), val.intLength())];
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = (this.GetInt(array.Length - i - 1) | val.GetInt(array.Length - i - 1));
			}
			return BigInteger.ValueOf(array);
		}

		// Token: 0x06002F0A RID: 12042 RVA: 0x00098020 File Offset: 0x00096220
		private BigInteger Multiply(long v)
		{
			if (v == 0L || this._signum == 0)
			{
				return BigInteger.ZERO;
			}
			if (v == -9223372036854775808L)
			{
				return this.Multiply(BigInteger.ValueOf(v));
			}
			int signum = (v > 0L) ? this._signum : (-this._signum);
			if (v < 0L)
			{
				v = -v;
			}
			long num = Operator.UnsignedRightShift(v, 32);
			long num2 = v & (long)((ulong)-1);
			int num3 = this.mag.Length;
			int[] array = this.mag;
			int[] array2 = (num == 0L) ? new int[num3 + 1] : new int[num3 + 2];
			long num4 = 0L;
			int num5 = array2.Length - 1;
			for (int i = num3 - 1; i >= 0; i--)
			{
				long num6 = ((long)array[i] & (long)((ulong)-1)) * num2 + num4;
				array2[num5--] = (int)num6;
				num4 = Operator.UnsignedRightShift(num6, 32);
			}
			array2[num5] = (int)num4;
			if (num != 0L)
			{
				num4 = 0L;
				num5 = array2.Length - 2;
				for (int j = num3 - 1; j >= 0; j--)
				{
					long num7 = ((long)array[j] & (long)((ulong)-1)) * num + ((long)array2[num5] & (long)((ulong)-1)) + num4;
					array2[num5--] = (int)num7;
					num4 = Operator.UnsignedRightShift(num7, 32);
				}
				array2[0] = (int)num4;
			}
			if (num4 == 0L)
			{
				array2 = Arrays.CopyOfRange(array2, 1, array2.Length);
			}
			return new BigInteger(array2, signum);
		}

		// Token: 0x06002F0B RID: 12043 RVA: 0x00098178 File Offset: 0x00096378
		public BigInteger Multiply(BigInteger val)
		{
			if (val._signum == 0 || this._signum == 0)
			{
				return BigInteger.ZERO;
			}
			int[] array = this.MultiplyToLen(this.mag, this.mag.Length, val.mag, val.mag.Length, null);
			array = BigInteger.TrustedStripLeadingZeroInts(array);
			return new BigInteger(array, (this._signum == val._signum) ? 1 : -1);
		}

		// Token: 0x06002F0C RID: 12044 RVA: 0x000981E0 File Offset: 0x000963E0
		public BigInteger Add(BigInteger val)
		{
			if (val._signum == 0)
			{
				return this;
			}
			if (this._signum == 0)
			{
				return val;
			}
			if (val._signum == this._signum)
			{
				return new BigInteger(BigInteger.add(this.mag, val.mag), this._signum);
			}
			int num = this.compareMagnitude(val);
			if (num == 0)
			{
				return BigInteger.ZERO;
			}
			int[] array = (num > 0) ? BigInteger.Subtract(this.mag, val.mag) : BigInteger.Subtract(val.mag, this.mag);
			array = BigInteger.TrustedStripLeadingZeroInts(array);
			return new BigInteger(array, (num == this._signum) ? 1 : -1);
		}

		// Token: 0x06002F0D RID: 12045 RVA: 0x00098280 File Offset: 0x00096480
		private static int[] add(int[] x, int[] y)
		{
			if (x.Length < y.Length)
			{
				int[] array = x;
				x = y;
				y = array;
			}
			int i = x.Length;
			int j = y.Length;
			int[] array2 = new int[i];
			long num = 0L;
			while (j > 0)
			{
				num = ((long)x[--i] & (long)((ulong)-1)) + ((long)y[--j] & (long)((ulong)-1)) + Operator.UnsignedRightShift(num, 32);
				array2[i] = (int)num;
			}
			bool flag = Operator.UnsignedRightShift(num, 32) != 0L;
			while (i > 0)
			{
				if (!flag)
				{
					break;
				}
				flag = ((array2[--i] = x[i] + 1) == 0);
			}
			while (i > 0)
			{
				array2[--i] = x[i];
			}
			if (flag)
			{
				int[] array3 = new int[array2.Length + 1];
				Array.Copy(array2, 0, array3, 1, array2.Length);
				array3[0] = 1;
				return array3;
			}
			return array2;
		}

		// Token: 0x06002F0E RID: 12046 RVA: 0x00098348 File Offset: 0x00096548
		public BigInteger Subtract(BigInteger val)
		{
			if (val._signum == 0)
			{
				return this;
			}
			if (this._signum == 0)
			{
				return val.Negate();
			}
			if (val._signum != this._signum)
			{
				return new BigInteger(BigInteger.add(this.mag, val.mag), this._signum);
			}
			int num = this.compareMagnitude(val);
			if (num == 0)
			{
				return BigInteger.ZERO;
			}
			int[] array = (num > 0) ? BigInteger.Subtract(this.mag, val.mag) : BigInteger.Subtract(val.mag, this.mag);
			array = BigInteger.TrustedStripLeadingZeroInts(array);
			return new BigInteger(array, (num == this._signum) ? 1 : -1);
		}

		// Token: 0x06002F0F RID: 12047 RVA: 0x000983F0 File Offset: 0x000965F0
		private static int[] Subtract(int[] big, int[] little)
		{
			int i = big.Length;
			int[] array = new int[i];
			int j = little.Length;
			long num = 0L;
			while (j > 0)
			{
				num = ((long)big[--i] & (long)((ulong)-1)) - ((long)little[--j] & (long)((ulong)-1)) + (num >> 32);
				array[i] = (int)num;
			}
			bool flag = num >> 32 != 0L;
			while (i > 0)
			{
				if (!flag)
				{
					break;
				}
				flag = ((array[--i] = big[i] - 1) == -1);
			}
			while (i > 0)
			{
				array[--i] = big[i];
			}
			return array;
		}

		// Token: 0x06002F10 RID: 12048 RVA: 0x00098478 File Offset: 0x00096678
		public BigInteger Divide(BigInteger val)
		{
			MutableBigInteger mutableBigInteger = new MutableBigInteger();
			MutableBigInteger mutableBigInteger2 = new MutableBigInteger(this.mag);
			MutableBigInteger b = new MutableBigInteger(val.mag);
			mutableBigInteger2.divide(b, mutableBigInteger);
			return mutableBigInteger.toBigInteger((this._signum == val._signum) ? 1 : -1);
		}

		// Token: 0x06002F11 RID: 12049 RVA: 0x000984C4 File Offset: 0x000966C4
		public static BigInteger operator >>(BigInteger bi1, int shiftVal)
		{
			return bi1.ShiftRight(shiftVal);
		}

		// Token: 0x06002F12 RID: 12050 RVA: 0x000984CD File Offset: 0x000966CD
		public static BigInteger operator <<(BigInteger bi1, int shiftVal)
		{
			return bi1.ShiftLeft(shiftVal);
		}

		// Token: 0x06002F13 RID: 12051 RVA: 0x000984D6 File Offset: 0x000966D6
		public static BigInteger operator &(BigInteger bi1, BigInteger bi2)
		{
			return bi1.and(bi2);
		}

		// Token: 0x06002F14 RID: 12052 RVA: 0x000984DF File Offset: 0x000966DF
		public static BigInteger operator |(BigInteger bi1, BigInteger bi2)
		{
			return bi1.Or(bi2);
		}

		// Token: 0x06002F15 RID: 12053 RVA: 0x000984E8 File Offset: 0x000966E8
		public static BigInteger operator *(BigInteger bi1, BigInteger bi2)
		{
			return bi1.Multiply(bi2);
		}

		// Token: 0x06002F16 RID: 12054 RVA: 0x000984F1 File Offset: 0x000966F1
		public static BigInteger operator +(BigInteger bi1, BigInteger bi2)
		{
			return bi1.Add(bi2);
		}

		// Token: 0x06002F17 RID: 12055 RVA: 0x000984FA File Offset: 0x000966FA
		public static BigInteger operator -(BigInteger bi1, BigInteger bi2)
		{
			return bi1.Subtract(bi2);
		}

		// Token: 0x06002F18 RID: 12056 RVA: 0x00098503 File Offset: 0x00096703
		public static bool operator <(BigInteger bi1, BigInteger bi2)
		{
			return bi1.CompareTo(bi2) < 0;
		}

		// Token: 0x06002F19 RID: 12057 RVA: 0x0009850F File Offset: 0x0009670F
		public static bool operator >(BigInteger bi1, BigInteger bi2)
		{
			return bi1.CompareTo(bi2) > 0;
		}

		// Token: 0x06002F1A RID: 12058 RVA: 0x0009851B File Offset: 0x0009671B
		public static BigInteger operator /(BigInteger bi1, BigInteger bi2)
		{
			return bi1.Divide(bi2);
		}

		// Token: 0x06002F1B RID: 12059 RVA: 0x00098524 File Offset: 0x00096724
		public static bool operator ==(BigInteger bi1, BigInteger bi2)
		{
			return bi1.Equals(bi2);
		}

		// Token: 0x06002F1C RID: 12060 RVA: 0x0009852D File Offset: 0x0009672D
		public static bool operator !=(BigInteger bi1, BigInteger bi2)
		{
			return !(bi1 == bi2);
		}

		// Token: 0x04001773 RID: 6003
		public const long LONG_MASK = 4294967295L;

		// Token: 0x04001774 RID: 6004
		public const long INFLATED = -9223372036854775808L;

		// Token: 0x04001775 RID: 6005
		public const int Min_RADIX = 2;

		// Token: 0x04001776 RID: 6006
		public const int Max_RADIX = 36;

		// Token: 0x04001777 RID: 6007
		private const int Max_CONSTANT = 16;

		// Token: 0x04001778 RID: 6008
		private int _signum;

		// Token: 0x04001779 RID: 6009
		internal int[] mag;

		// Token: 0x0400177A RID: 6010
		private int bitCount;

		// Token: 0x0400177B RID: 6011
		private int bitLength;

		// Token: 0x0400177C RID: 6012
		private int firstNonzeroIntNum;

		// Token: 0x0400177D RID: 6013
		private static BigInteger[] posConst = new BigInteger[17];

		// Token: 0x0400177E RID: 6014
		private static BigInteger[] negConst = new BigInteger[17];

		// Token: 0x0400177F RID: 6015
		private static readonly string[] zeros = new string[64];

		// Token: 0x04001780 RID: 6016
		public static readonly BigInteger ZERO = new BigInteger(new int[0], 0);

		// Token: 0x04001781 RID: 6017
		public static readonly BigInteger One = BigInteger.ValueOf(1L);

		// Token: 0x04001782 RID: 6018
		private static readonly BigInteger Two = BigInteger.ValueOf(2L);

		// Token: 0x04001783 RID: 6019
		public static readonly BigInteger TEN = BigInteger.ValueOf(10L);

		// Token: 0x04001784 RID: 6020
		private static readonly int[] digitsPerLong = new int[]
		{
			0,
			0,
			62,
			39,
			31,
			27,
			24,
			22,
			20,
			19,
			18,
			18,
			17,
			17,
			16,
			16,
			15,
			15,
			15,
			14,
			14,
			14,
			14,
			13,
			13,
			13,
			13,
			13,
			13,
			12,
			12,
			12,
			12,
			12,
			12,
			12,
			12
		};

		// Token: 0x04001785 RID: 6021
		private static readonly BigInteger[] longRadix = new BigInteger[]
		{
			null,
			null,
			BigInteger.ValueOf(4611686018427387904L),
			BigInteger.ValueOf(4052555153018976267L),
			BigInteger.ValueOf(4611686018427387904L),
			BigInteger.ValueOf(7450580596923828125L),
			BigInteger.ValueOf(4738381338321616896L),
			BigInteger.ValueOf(3909821048582988049L),
			BigInteger.ValueOf(1152921504606846976L),
			BigInteger.ValueOf(1350851717672992089L),
			BigInteger.ValueOf(1000000000000000000L),
			BigInteger.ValueOf(5559917313492231481L),
			BigInteger.ValueOf(2218611106740436992L),
			BigInteger.ValueOf(8650415919381337933L),
			BigInteger.ValueOf(2177953337809371136L),
			BigInteger.ValueOf(6568408355712890625L),
			BigInteger.ValueOf(1152921504606846976L),
			BigInteger.ValueOf(2862423051509815793L),
			BigInteger.ValueOf(6746640616477458432L),
			BigInteger.ValueOf(799006685782884121L),
			BigInteger.ValueOf(1638400000000000000L),
			BigInteger.ValueOf(3243919932521508681L),
			BigInteger.ValueOf(6221821273427820544L),
			BigInteger.ValueOf(504036361936467383L),
			BigInteger.ValueOf(876488338465357824L),
			BigInteger.ValueOf(1490116119384765625L),
			BigInteger.ValueOf(2481152873203736576L),
			BigInteger.ValueOf(4052555153018976267L),
			BigInteger.ValueOf(6502111422497947648L),
			BigInteger.ValueOf(353814783205469041L),
			BigInteger.ValueOf(531441000000000000L),
			BigInteger.ValueOf(787662783788549761L),
			BigInteger.ValueOf(1152921504606846976L),
			BigInteger.ValueOf(1667889514952984961L),
			BigInteger.ValueOf(2386420683693101056L),
			BigInteger.ValueOf(3379220508056640625L),
			BigInteger.ValueOf(4738381338321616896L)
		};

		// Token: 0x04001786 RID: 6022
		private static readonly long[] bitsPerDigit = new long[]
		{
			0L,
			0L,
			1024L,
			1624L,
			2048L,
			2378L,
			2648L,
			2875L,
			3072L,
			3247L,
			3402L,
			3543L,
			3672L,
			3790L,
			3899L,
			4001L,
			4096L,
			4186L,
			4271L,
			4350L,
			4426L,
			4498L,
			4567L,
			4633L,
			4696L,
			4756L,
			4814L,
			4870L,
			4923L,
			4975L,
			5025L,
			5074L,
			5120L,
			5166L,
			5210L,
			5253L,
			5295L
		};

		// Token: 0x04001787 RID: 6023
		private static readonly int[] digitsPerInt = new int[]
		{
			0,
			0,
			30,
			19,
			15,
			13,
			11,
			11,
			10,
			9,
			9,
			8,
			8,
			8,
			8,
			7,
			7,
			7,
			7,
			7,
			7,
			7,
			6,
			6,
			6,
			6,
			6,
			6,
			6,
			6,
			6,
			6,
			6,
			6,
			6,
			6,
			5
		};

		// Token: 0x04001788 RID: 6024
		private static readonly int[] intRadix = new int[]
		{
			0,
			0,
			1073741824,
			1162261467,
			1073741824,
			1220703125,
			362797056,
			1977326743,
			1073741824,
			387420489,
			1000000000,
			214358881,
			429981696,
			815730721,
			1475789056,
			170859375,
			268435456,
			410338673,
			612220032,
			893871739,
			1280000000,
			1801088541,
			113379904,
			148035889,
			191102976,
			244140625,
			308915776,
			387420489,
			481890304,
			594823321,
			729000000,
			887503681,
			1073741824,
			1291467969,
			1544804416,
			1838265625,
			60466176
		};
	}
}
