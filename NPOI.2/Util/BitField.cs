using System;

namespace NPOI.Util
{
	// Token: 0x02000377 RID: 887
	[Serializable]
	public class BitField
	{
		// Token: 0x060020C8 RID: 8392 RVA: 0x0005F2E4 File Offset: 0x0005D4E4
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

		// Token: 0x060020C9 RID: 8393 RVA: 0x0005F31B File Offset: 0x0005D51B
		public BitField(uint mask) : this((int)mask)
		{
		}

		// Token: 0x060020CA RID: 8394 RVA: 0x0005F324 File Offset: 0x0005D524
		public int Clear(int holder)
		{
			return holder & ~this._mask;
		}

		// Token: 0x060020CB RID: 8395 RVA: 0x0005F32F File Offset: 0x0005D52F
		public short ClearShort(short holder)
		{
			return (short)this.Clear((int)holder);
		}

		// Token: 0x060020CC RID: 8396 RVA: 0x0005F339 File Offset: 0x0005D539
		public int GetRawValue(int holder)
		{
			return holder & this._mask;
		}

		// Token: 0x060020CD RID: 8397 RVA: 0x0005F343 File Offset: 0x0005D543
		public short GetShortRawValue(short holder)
		{
			return (short)this.GetRawValue((int)holder);
		}

		// Token: 0x060020CE RID: 8398 RVA: 0x0005F34D File Offset: 0x0005D54D
		public short GetShortValue(short holder)
		{
			return (short)this.GetValue((int)holder);
		}

		// Token: 0x060020CF RID: 8399 RVA: 0x0005F357 File Offset: 0x0005D557
		public int GetValue(int holder)
		{
			return this.GetRawValue(holder) >> this._shift_count;
		}

		// Token: 0x060020D0 RID: 8400 RVA: 0x0005F36A File Offset: 0x0005D56A
		public bool IsAllSet(int holder)
		{
			return (holder & this._mask) == this._mask;
		}

		// Token: 0x060020D1 RID: 8401 RVA: 0x0005F37C File Offset: 0x0005D57C
		public bool IsSet(int holder)
		{
			return (holder & this._mask) != 0;
		}

		// Token: 0x060020D2 RID: 8402 RVA: 0x0005F38C File Offset: 0x0005D58C
		public int Set(int holder)
		{
			return holder | this._mask;
		}

		// Token: 0x060020D3 RID: 8403 RVA: 0x0005F396 File Offset: 0x0005D596
		public int SetBoolean(int holder, bool flag)
		{
			if (flag)
			{
				return this.Set(holder);
			}
			return this.Clear(holder);
		}

		// Token: 0x060020D4 RID: 8404 RVA: 0x0005F3AA File Offset: 0x0005D5AA
		public short SetShort(short holder)
		{
			return (short)this.Set((int)holder);
		}

		// Token: 0x060020D5 RID: 8405 RVA: 0x0005F3B4 File Offset: 0x0005D5B4
		public short SetShortBoolean(short holder, bool flag)
		{
			if (flag)
			{
				return this.SetShort(holder);
			}
			return this.ClearShort(holder);
		}

		// Token: 0x060020D6 RID: 8406 RVA: 0x0005F3C8 File Offset: 0x0005D5C8
		public short SetShortValue(short holder, short value)
		{
			return (short)this.SetValue((int)holder, (int)value);
		}

		// Token: 0x060020D7 RID: 8407 RVA: 0x0005F3D3 File Offset: 0x0005D5D3
		public int SetValue(int holder, int value)
		{
			return (holder & ~this._mask) | (value << this._shift_count & this._mask);
		}

		// Token: 0x060020D8 RID: 8408 RVA: 0x0005F3F1 File Offset: 0x0005D5F1
		public byte SetByteBoolean(byte holder, bool flag)
		{
			if (flag)
			{
				return this.SetByte(holder);
			}
			return this.ClearByte(holder);
		}

		// Token: 0x060020D9 RID: 8409 RVA: 0x0005F405 File Offset: 0x0005D605
		public byte ClearByte(byte holder)
		{
			return (byte)this.Clear((int)holder);
		}

		// Token: 0x060020DA RID: 8410 RVA: 0x0005F40F File Offset: 0x0005D60F
		public byte SetByte(byte holder)
		{
			return (byte)this.Set((int)holder);
		}

		// Token: 0x04000FB5 RID: 4021
		private int _mask;

		// Token: 0x04000FB6 RID: 4022
		private int _shift_count;
	}
}
