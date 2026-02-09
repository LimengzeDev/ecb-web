using System;
using System.IO;

namespace NPOI.OpenXml4Net.OPC.Internal
{
	// Token: 0x0200000C RID: 12
	public class FileHelper
	{
		// Token: 0x06000029 RID: 41 RVA: 0x00002C9E File Offset: 0x00000E9E
		public static string GetDirectory(string filepath)
		{
			return Path.GetDirectoryName(filepath).Replace("\\", "/");
		}

		// Token: 0x0600002A RID: 42 RVA: 0x00002CB5 File Offset: 0x00000EB5
		public static void CopyFile(string inpath, string outpath)
		{
			File.Copy(inpath, outpath, true);
		}

		// Token: 0x0600002B RID: 43 RVA: 0x00002CC0 File Offset: 0x00000EC0
		public static string GetFilename(string filepath)
		{
			int length = filepath.Length;
			int num = length;
			while (--num >= 0)
			{
				char c = filepath[num];
				if (c == '\\')
				{
					return filepath.Substring(num + 1, length);
				}
			}
			return "";
		}
	}
}
