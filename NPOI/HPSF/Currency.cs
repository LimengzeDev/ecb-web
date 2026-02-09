using System;
using NPOI.Util;

namespace NPOI.HPSF
{
	// Token: 0x02000010 RID: 16
	internal class Currency
	{
		// Token: 0x06000063 RID: 99 RVA: 0x00003408 File Offset: 0x00001608
		public Currency(byte[] data, int offset)
		{
			this._value = LittleEndian.GetByteArray(data, offset, 8);
		}

		// Token: 0x04000031 RID: 49
		public const int SIZE = 8;

		// Token: 0x04000032 RID: 50
		private byte[] _value;
	}
}
