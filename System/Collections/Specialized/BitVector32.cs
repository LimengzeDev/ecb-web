using System;
using System.Text;

namespace System.Collections.Specialized
{
	// Token: 0x020003A6 RID: 934
	public struct BitVector32
	{
		// Token: 0x060022D5 RID: 8917 RVA: 0x000A5AB4 File Offset: 0x000A3CB4
		public BitVector32(int data)
		{
			this.data = (uint)data;
		}

		// Token: 0x060022D6 RID: 8918 RVA: 0x000A5ABD File Offset: 0x000A3CBD
		public BitVector32(BitVector32 value)
		{
			this.data = value.data;
		}

		// Token: 0x170008D0 RID: 2256
		public bool this[int bit]
		{
			get
			{
				return ((ulong)this.data & (ulong)((long)bit)) == (ulong)bit;
			}
			set
			{
				if (value)
				{
					this.data |= (uint)bit;
					return;
				}
				this.data &= (uint)(~(uint)bit);
			}
		}

		// Token: 0x170008D1 RID: 2257
		public int this[BitVector32.Section section]
		{
			get
			{
				return (int)((this.data & (uint)((uint)section.Mask << (int)section.Offset)) >> (int)section.Offset);
			}
			set
			{
				value <<= (int)section.Offset;
				int num = (65535 & (int)section.Mask) << (int)section.Offset;
				this.data = ((this.data & (uint)(~(uint)num)) | (uint)(value & num));
			}
		}

		// Token: 0x170008D2 RID: 2258
		// (get) Token: 0x060022DB RID: 8923 RVA: 0x000A5B6B File Offset: 0x000A3D6B
		public int Data
		{
			get
			{
				return (int)this.data;
			}
		}

		// Token: 0x060022DC RID: 8924 RVA: 0x000A5B74 File Offset: 0x000A3D74
		private static short CountBitsSet(short mask)
		{
			short num = 0;
			while ((mask & 1) != 0)
			{
				num += 1;
				mask = (short)(mask >> 1);
			}
			return num;
		}

		// Token: 0x060022DD RID: 8925 RVA: 0x000A5B96 File Offset: 0x000A3D96
		public static int CreateMask()
		{
			return BitVector32.CreateMask(0);
		}

		// Token: 0x060022DE RID: 8926 RVA: 0x000A5B9E File Offset: 0x000A3D9E
		public static int CreateMask(int previous)
		{
			if (previous == 0)
			{
				return 1;
			}
			if (previous == -2147483648)
			{
				throw new InvalidOperationException(SR.GetString("BitVectorFull"));
			}
			return previous << 1;
		}

		// Token: 0x060022DF RID: 8927 RVA: 0x000A5BC0 File Offset: 0x000A3DC0
		private static short CreateMaskFromHighValue(short highValue)
		{
			short num = 16;
			while (((int)highValue & 32768) == 0)
			{
				num -= 1;
				highValue = (short)(highValue << 1);
			}
			ushort num2 = 0;
			while (num > 0)
			{
				num -= 1;
				num2 = (ushort)(num2 << 1);
				num2 |= 1;
			}
			return (short)num2;
		}

		// Token: 0x060022E0 RID: 8928 RVA: 0x000A5BFF File Offset: 0x000A3DFF
		public static BitVector32.Section CreateSection(short maxValue)
		{
			return BitVector32.CreateSectionHelper(maxValue, 0, 0);
		}

		// Token: 0x060022E1 RID: 8929 RVA: 0x000A5C09 File Offset: 0x000A3E09
		public static BitVector32.Section CreateSection(short maxValue, BitVector32.Section previous)
		{
			return BitVector32.CreateSectionHelper(maxValue, previous.Mask, previous.Offset);
		}

		// Token: 0x060022E2 RID: 8930 RVA: 0x000A5C20 File Offset: 0x000A3E20
		private static BitVector32.Section CreateSectionHelper(short maxValue, short priorMask, short priorOffset)
		{
			if (maxValue < 1)
			{
				throw new ArgumentException(SR.GetString("Argument_InvalidValue", new object[]
				{
					"maxValue",
					0
				}), "maxValue");
			}
			short num = priorOffset + BitVector32.CountBitsSet(priorMask);
			if (num >= 32)
			{
				throw new InvalidOperationException(SR.GetString("BitVectorFull"));
			}
			return new BitVector32.Section(BitVector32.CreateMaskFromHighValue(maxValue), num);
		}

		// Token: 0x060022E3 RID: 8931 RVA: 0x000A5C88 File Offset: 0x000A3E88
		public override bool Equals(object o)
		{
			return o is BitVector32 && this.data == ((BitVector32)o).data;
		}

		// Token: 0x060022E4 RID: 8932 RVA: 0x000A5CA7 File Offset: 0x000A3EA7
		public override int GetHashCode()
		{
			return base.GetHashCode();
		}

		// Token: 0x060022E5 RID: 8933 RVA: 0x000A5CBC File Offset: 0x000A3EBC
		public static string ToString(BitVector32 value)
		{
			StringBuilder stringBuilder = new StringBuilder(45);
			stringBuilder.Append("BitVector32{");
			int num = (int)value.data;
			for (int i = 0; i < 32; i++)
			{
				if (((long)num & (long)((ulong)-2147483648)) != 0L)
				{
					stringBuilder.Append("1");
				}
				else
				{
					stringBuilder.Append("0");
				}
				num <<= 1;
			}
			stringBuilder.Append("}");
			return stringBuilder.ToString();
		}

		// Token: 0x060022E6 RID: 8934 RVA: 0x000A5D2C File Offset: 0x000A3F2C
		public override string ToString()
		{
			return BitVector32.ToString(this);
		}

		// Token: 0x04001F99 RID: 8089
		private uint data;

		// Token: 0x020007E5 RID: 2021
		public struct Section
		{
			// Token: 0x060043BD RID: 17341 RVA: 0x0011CBAD File Offset: 0x0011ADAD
			internal Section(short mask, short offset)
			{
				this.mask = mask;
				this.offset = offset;
			}

			// Token: 0x17000F4F RID: 3919
			// (get) Token: 0x060043BE RID: 17342 RVA: 0x0011CBBD File Offset: 0x0011ADBD
			public short Mask
			{
				get
				{
					return this.mask;
				}
			}

			// Token: 0x17000F50 RID: 3920
			// (get) Token: 0x060043BF RID: 17343 RVA: 0x0011CBC5 File Offset: 0x0011ADC5
			public short Offset
			{
				get
				{
					return this.offset;
				}
			}

			// Token: 0x060043C0 RID: 17344 RVA: 0x0011CBCD File Offset: 0x0011ADCD
			public override bool Equals(object o)
			{
				return o is BitVector32.Section && this.Equals((BitVector32.Section)o);
			}

			// Token: 0x060043C1 RID: 17345 RVA: 0x0011CBE5 File Offset: 0x0011ADE5
			public bool Equals(BitVector32.Section obj)
			{
				return obj.mask == this.mask && obj.offset == this.offset;
			}

			// Token: 0x060043C2 RID: 17346 RVA: 0x0011CC05 File Offset: 0x0011AE05
			public static bool operator ==(BitVector32.Section a, BitVector32.Section b)
			{
				return a.Equals(b);
			}

			// Token: 0x060043C3 RID: 17347 RVA: 0x0011CC0F File Offset: 0x0011AE0F
			public static bool operator !=(BitVector32.Section a, BitVector32.Section b)
			{
				return !(a == b);
			}

			// Token: 0x060043C4 RID: 17348 RVA: 0x0011CC1B File Offset: 0x0011AE1B
			public override int GetHashCode()
			{
				return base.GetHashCode();
			}

			// Token: 0x060043C5 RID: 17349 RVA: 0x0011CC30 File Offset: 0x0011AE30
			public static string ToString(BitVector32.Section value)
			{
				return string.Concat(new string[]
				{
					"Section{0x",
					Convert.ToString(value.Mask, 16),
					", 0x",
					Convert.ToString(value.Offset, 16),
					"}"
				});
			}

			// Token: 0x060043C6 RID: 17350 RVA: 0x0011CC82 File Offset: 0x0011AE82
			public override string ToString()
			{
				return BitVector32.Section.ToString(this);
			}

			// Token: 0x040034D5 RID: 13525
			private readonly short mask;

			// Token: 0x040034D6 RID: 13526
			private readonly short offset;
		}
	}
}
