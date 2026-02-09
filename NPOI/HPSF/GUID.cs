using System;
using NPOI.Util;

namespace NPOI.HPSF
{
	// Token: 0x02000014 RID: 20
	public class GUID
	{
		// Token: 0x0600006C RID: 108 RVA: 0x00003530 File Offset: 0x00001730
		public GUID(byte[] data, int offset)
		{
			this._data1 = LittleEndian.GetInt(data, offset);
			this._data2 = LittleEndian.GetShort(data, offset + 4);
			this._data3 = LittleEndian.GetShort(data, offset + 6);
			this._data4 = LittleEndian.GetLong(data, offset + 8);
		}

		// Token: 0x0400003E RID: 62
		public const int SIZE = 16;

		// Token: 0x0400003F RID: 63
		private int _data1;

		// Token: 0x04000040 RID: 64
		private short _data2;

		// Token: 0x04000041 RID: 65
		private short _data3;

		// Token: 0x04000042 RID: 66
		private long _data4;
	}
}
