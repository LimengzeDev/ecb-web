using System;

namespace System.Xml
{
	// Token: 0x020000B0 RID: 176
	internal class IncrementalReadCharsDecoder : IncrementalReadDecoder
	{
		// Token: 0x0600061A RID: 1562 RVA: 0x00016212 File Offset: 0x00014412
		internal IncrementalReadCharsDecoder()
		{
		}

		// Token: 0x17000143 RID: 323
		// (get) Token: 0x0600061B RID: 1563 RVA: 0x0001621A File Offset: 0x0001441A
		internal override int DecodedCount
		{
			get
			{
				return this.curIndex - this.startIndex;
			}
		}

		// Token: 0x17000144 RID: 324
		// (get) Token: 0x0600061C RID: 1564 RVA: 0x00016229 File Offset: 0x00014429
		internal override bool IsFull
		{
			get
			{
				return this.curIndex == this.endIndex;
			}
		}

		// Token: 0x0600061D RID: 1565 RVA: 0x0001623C File Offset: 0x0001443C
		internal override int Decode(char[] chars, int startPos, int len)
		{
			int num = this.endIndex - this.curIndex;
			if (num > len)
			{
				num = len;
			}
			Buffer.BlockCopy(chars, startPos * 2, this.buffer, this.curIndex * 2, num * 2);
			this.curIndex += num;
			return num;
		}

		// Token: 0x0600061E RID: 1566 RVA: 0x00016288 File Offset: 0x00014488
		internal override int Decode(string str, int startPos, int len)
		{
			int num = this.endIndex - this.curIndex;
			if (num > len)
			{
				num = len;
			}
			str.CopyTo(startPos, this.buffer, this.curIndex, num);
			this.curIndex += num;
			return num;
		}

		// Token: 0x0600061F RID: 1567 RVA: 0x000162CC File Offset: 0x000144CC
		internal override void Reset()
		{
		}

		// Token: 0x06000620 RID: 1568 RVA: 0x000162CE File Offset: 0x000144CE
		internal override void SetNextOutputBuffer(Array buffer, int index, int count)
		{
			this.buffer = (char[])buffer;
			this.startIndex = index;
			this.curIndex = index;
			this.endIndex = index + count;
		}

		// Token: 0x0400027C RID: 636
		private char[] buffer;

		// Token: 0x0400027D RID: 637
		private int startIndex;

		// Token: 0x0400027E RID: 638
		private int curIndex;

		// Token: 0x0400027F RID: 639
		private int endIndex;
	}
}
