using System;
using NPOI.Util;

namespace NPOI.HPSF
{
	// Token: 0x0200001B RID: 27
	public class VariantBool
	{
		// Token: 0x06000093 RID: 147 RVA: 0x00003F5E File Offset: 0x0000215E
		public VariantBool(byte[] data, int offset)
		{
			this._value = (LittleEndian.GetShort(data, offset) != 0);
		}

		// Token: 0x1700001F RID: 31
		// (get) Token: 0x06000094 RID: 148 RVA: 0x00003F79 File Offset: 0x00002179
		// (set) Token: 0x06000095 RID: 149 RVA: 0x00003F81 File Offset: 0x00002181
		public bool Value
		{
			get
			{
				return this._value;
			}
			set
			{
				this._value = value;
			}
		}

		// Token: 0x0400004C RID: 76
		public const int SIZE = 2;

		// Token: 0x0400004D RID: 77
		private bool _value;
	}
}
