using System;

namespace NPOI.Util
{
	// Token: 0x02000576 RID: 1398
	[Serializable]
	public class BitField
	{
		// Token: 0x06002F59 RID: 12121 RVA: 0x0009A190 File Offset: 0x00098390
		public BitField(int mask)
		{
			this._mask = mask;
			int num = 0;
			int num2 = mask;
			if (num2 != 0)
			{
				while ((num2 & 1) == 0)
				{
					num++;
					num2 >>= 1;
				}
			}
			this._shift_count = num;
		}

		// Token: 0x06002F5A RID: 12122 RVA: 0x0009A1C7 File Offset: 0x000983C7
		public BitField(uint mask) : this((int)mask)
		{
		}

		// Token: 0x06002F5B RID: 12123 RVA: 0x0009A1D0 File Offset: 0x000983D0
		public int Clear(int holder)
		{
			return holder & ~this._mask;
		}

		// Token: 0x06002F5C RID: 12124 RVA: 0x0009A1DB File Offset: 0x000983DB
		public short ClearShort(short holder)
		{
			return (short)this.Clear((int)holder);
		}

		// Token: 0x06002F5D RID: 12125 RVA: 0x0009A1E5 File Offset: 0x000983E5
		public int GetRawValue(int holder)
		{
			return holder & this._mask;
		}

		// Token: 0x06002F5E RID: 12126 RVA: 0x0009A1EF File Offset: 0x000983EF
		public short GetShortRawValue(short holder)
		{
			return (short)this.GetRawValue((int)holder);
		}

		// Token: 0x06002F5F RID: 12127 RVA: 0x0009A1F9 File Offset: 0x000983F9
		public short GetShortValue(short holder)
		{
			return (short)this.GetValue((int)holder);
		}

		// Token: 0x06002F60 RID: 12128 RVA: 0x0009A203 File Offset: 0x00098403
		public int GetValue(int holder)
		{
			return Operator.UnsignedRightShift(this.GetRawValue(holder), this._shift_count);
		}

		// Token: 0x06002F61 RID: 12129 RVA: 0x0009A217 File Offset: 0x00098417
		public bool IsAllSet(int holder)
		{
			return (holder & this._mask) == this._mask;
		}

		// Token: 0x06002F62 RID: 12130 RVA: 0x0009A229 File Offset: 0x00098429
		public bool IsSet(int holder)
		{
			return (holder & this._mask) != 0;
		}

		// Token: 0x06002F63 RID: 12131 RVA: 0x0009A239 File Offset: 0x00098439
		public int Set(int holder)
		{
			return holder | this._mask;
		}

		// Token: 0x06002F64 RID: 12132 RVA: 0x0009A243 File Offset: 0x00098443
		public int SetBoolean(int holder, bool flag)
		{
			if (flag)
			{
				return this.Set(holder);
			}
			return this.Clear(holder);
		}

		// Token: 0x06002F65 RID: 12133 RVA: 0x0009A257 File Offset: 0x00098457
		public short SetShort(short holder)
		{
			return (short)this.Set((int)holder);
		}

		// Token: 0x06002F66 RID: 12134 RVA: 0x0009A261 File Offset: 0x00098461
		public short SetShortBoolean(short holder, bool flag)
		{
			if (flag)
			{
				return this.SetShort(holder);
			}
			return this.ClearShort(holder);
		}

		// Token: 0x06002F67 RID: 12135 RVA: 0x0009A275 File Offset: 0x00098475
		public short SetShortValue(short holder, short value)
		{
			return (short)this.SetValue((int)holder, (int)value);
		}

		// Token: 0x06002F68 RID: 12136 RVA: 0x0009A280 File Offset: 0x00098480
		public int SetValue(int holder, int value)
		{
			return (holder & ~this._mask) | (value << this._shift_count & this._mask);
		}

		// Token: 0x06002F69 RID: 12137 RVA: 0x0009A29E File Offset: 0x0009849E
		public byte SetByteBoolean(byte holder, bool flag)
		{
			if (flag)
			{
				return this.SetByte(holder);
			}
			return this.ClearByte(holder);
		}

		// Token: 0x06002F6A RID: 12138 RVA: 0x0009A2B2 File Offset: 0x000984B2
		public byte ClearByte(byte holder)
		{
			return (byte)this.Clear((int)holder);
		}

		// Token: 0x06002F6B RID: 12139 RVA: 0x0009A2BC File Offset: 0x000984BC
		public byte SetByte(byte holder)
		{
			return (byte)this.Set((int)holder);
		}

		// Token: 0x0400178F RID: 6031
		private int _mask;

		// Token: 0x04001790 RID: 6032
		private int _shift_count;
	}
}
