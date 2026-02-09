using System;
using System.IO;

namespace NPOI.Util
{
	// Token: 0x020001C5 RID: 453
	public class TempFile
	{
		// Token: 0x06001137 RID: 4407 RVA: 0x0002DF8C File Offset: 0x0002C18C
		public static FileStream CreateTempFile(string prefix, string suffix)
		{
			return File.Open(prefix + TempFile.rnd.Next() + suffix, FileMode.OpenOrCreate);
		}

		// Token: 0x06001138 RID: 4408 RVA: 0x0002DFB7 File Offset: 0x0002C1B7
		public static string GetTempFilePath(string prefix, string suffix)
		{
			return prefix + TempFile.rnd.Next() + suffix;
		}

		// Token: 0x04000774 RID: 1908
		private static DirectoryInfo dir;

		// Token: 0x04000775 RID: 1909
		private static Random rnd = new Random();
	}
}
