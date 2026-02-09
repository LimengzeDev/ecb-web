using System;

namespace System.Web.Util
{
	// Token: 0x0200021E RID: 542
	[Serializable]
	internal struct SimpleBitVector32
	{
		// Token: 0x06001A11 RID: 6673 RVA: 0x00051B00 File Offset: 0x0004FD00
		internal SimpleBitVector32(int data)
		{
			this.data = data;
		}

		// Token: 0x1700076D RID: 1901
		// (get) Token: 0x06001A12 RID: 6674 RVA: 0x00051B09 File Offset: 0x0004FD09
		// (set) Token: 0x06001A13 RID: 6675 RVA: 0x00051B00 File Offset: 0x0004FD00
		internal int IntegerValue
		{
			get
			{
				return this.data;
			}
			set
			{
				this.data = value;
			}
		}

		// Token: 0x1700076E RID: 1902
		internal bool this[int bit]
		{
			get
			{
				return (this.data & bit) == bit;
			}
			set
			{
				int num = this.data;
				if (value)
				{
					this.data = (num | bit);
					return;
				}
				this.data = (num & ~bit);
			}
		}

		// Token: 0x1700076F RID: 1903
		internal int this[int mask, int offset]
		{
			get
			{
				return (this.data & mask) >> offset;
			}
			set
			{
				this.data = ((this.data & ~mask) | value << offset);
			}
		}

		// Token: 0x06001A18 RID: 6680 RVA: 0x00051B72 File Offset: 0x0004FD72
		internal void Set(int bit)
		{
			this.data |= bit;
		}

		// Token: 0x06001A19 RID: 6681 RVA: 0x00051B82 File Offset: 0x0004FD82
		internal void Clear(int bit)
		{
			this.data &= ~bit;
		}

		// Token: 0x04001811 RID: 6161
		private int data;
	}
}
