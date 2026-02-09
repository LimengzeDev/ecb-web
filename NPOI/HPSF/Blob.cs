using System;
using NPOI.Util;

namespace NPOI.HPSF
{
	// Token: 0x0200000D RID: 13
	internal class Blob
	{
		// Token: 0x06000056 RID: 86 RVA: 0x00003194 File Offset: 0x00001394
		public Blob(byte[] data, int offset)
		{
			int @int = LittleEndian.GetInt(data, offset);
			if (@int == 0)
			{
				this._value = new byte[0];
				return;
			}
			this._value = LittleEndian.GetByteArray(data, offset + 4, @int);
		}

		// Token: 0x17000013 RID: 19
		// (get) Token: 0x06000057 RID: 87 RVA: 0x000031CF File Offset: 0x000013CF
		public int Size
		{
			get
			{
				return 4 + this._value.Length;
			}
		}

		// Token: 0x0400002D RID: 45
		private byte[] _value;
	}
}
