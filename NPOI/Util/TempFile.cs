using System;
using System.IO;
using System.Threading;

namespace NPOI.Util
{
	// Token: 0x0200059B RID: 1435
	public class TempFile
	{
		// Token: 0x0600311C RID: 12572 RVA: 0x0009F664 File Offset: 0x0009D864
		public static FileInfo CreateTempFile(string prefix, string suffix)
		{
			if (TempFile.dir == null)
			{
				TempFile.dir = Directory.CreateDirectory(Path.GetTempPath() + "\\poifiles").FullName;
			}
			Random random = new Random(DateTime.Now.Millisecond);
			string text = prefix + random.Next() + suffix;
			if (File.Exists(text))
			{
				text = TempFile.CreateTempFile(prefix, suffix).FullName;
			}
			FileStream fileStream = File.Create(text);
			fileStream.Close();
			return new FileInfo(text);
		}

		// Token: 0x0600311D RID: 12573 RVA: 0x0009F6E4 File Offset: 0x0009D8E4
		public static string GetTempFilePath(string prefix, string suffix)
		{
			if (TempFile.dir == null)
			{
				TempFile.dir = Directory.CreateDirectory(Path.GetTempPath() + "\\poifiles").FullName;
			}
			Random random = new Random(DateTime.Now.Millisecond);
			Thread.Sleep(10);
			return prefix + random.Next() + suffix;
		}

		// Token: 0x04001819 RID: 6169
		private static string dir;
	}
}
