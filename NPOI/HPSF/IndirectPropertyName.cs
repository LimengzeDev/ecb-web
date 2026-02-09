using System;

namespace NPOI.HPSF
{
	// Token: 0x02000017 RID: 23
	public class IndirectPropertyName
	{
		// Token: 0x06000082 RID: 130 RVA: 0x00003883 File Offset: 0x00001A83
		public IndirectPropertyName(byte[] data, int offset)
		{
			this._value = new CodePageString(data, offset);
		}

		// Token: 0x1700001B RID: 27
		// (get) Token: 0x06000083 RID: 131 RVA: 0x00003898 File Offset: 0x00001A98
		public int Size
		{
			get
			{
				return this._value.Size;
			}
		}

		// Token: 0x04000047 RID: 71
		private CodePageString _value;
	}
}
