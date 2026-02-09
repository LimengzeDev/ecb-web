using System;
using NPOI.Util;

namespace NPOI.HPSF
{
	// Token: 0x02000011 RID: 17
	internal class Date
	{
		// Token: 0x06000064 RID: 100 RVA: 0x0000341E File Offset: 0x0000161E
		public Date(byte[] data, int offset)
		{
			this._value = LittleEndian.GetByteArray(data, offset, 8);
		}

		// Token: 0x04000033 RID: 51
		public const int SIZE = 8;

		// Token: 0x04000034 RID: 52
		private byte[] _value;
	}
}
