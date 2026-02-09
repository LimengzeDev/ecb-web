using System;

namespace NPOI
{
	// Token: 0x02000118 RID: 280
	public abstract class UnsupportedFileFormatException : ArgumentException
	{
		// Token: 0x06000745 RID: 1861 RVA: 0x00019AC8 File Offset: 0x00017CC8
		public UnsupportedFileFormatException(string s) : base(s)
		{
		}

		// Token: 0x040004C5 RID: 1221
		private static long serialVersionUID = -8281969197282030046L;
	}
}
