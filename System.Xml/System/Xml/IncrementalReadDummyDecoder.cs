using System;

namespace System.Xml
{
	// Token: 0x020000AF RID: 175
	internal class IncrementalReadDummyDecoder : IncrementalReadDecoder
	{
		// Token: 0x17000141 RID: 321
		// (get) Token: 0x06000613 RID: 1555 RVA: 0x000161FA File Offset: 0x000143FA
		internal override int DecodedCount
		{
			get
			{
				return -1;
			}
		}

		// Token: 0x17000142 RID: 322
		// (get) Token: 0x06000614 RID: 1556 RVA: 0x000161FD File Offset: 0x000143FD
		internal override bool IsFull
		{
			get
			{
				return false;
			}
		}

		// Token: 0x06000615 RID: 1557 RVA: 0x00016200 File Offset: 0x00014400
		internal override void SetNextOutputBuffer(Array array, int offset, int len)
		{
		}

		// Token: 0x06000616 RID: 1558 RVA: 0x00016202 File Offset: 0x00014402
		internal override int Decode(char[] chars, int startPos, int len)
		{
			return len;
		}

		// Token: 0x06000617 RID: 1559 RVA: 0x00016205 File Offset: 0x00014405
		internal override int Decode(string str, int startPos, int len)
		{
			return len;
		}

		// Token: 0x06000618 RID: 1560 RVA: 0x00016208 File Offset: 0x00014408
		internal override void Reset()
		{
		}
	}
}
