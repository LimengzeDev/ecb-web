using System;

namespace NPOI.XSSF
{
	// Token: 0x02000099 RID: 153
	public class XLSBUnsupportedException : UnsupportedFileFormatException
	{
		// Token: 0x060008EE RID: 2286 RVA: 0x00022F5E File Offset: 0x0002115E
		public XLSBUnsupportedException() : base(XLSBUnsupportedException.MESSAGE)
		{
		}

		// Token: 0x04000206 RID: 518
		public static string MESSAGE = ".XLSB Binary Workbooks are not supported";
	}
}
