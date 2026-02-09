using System;

namespace OA.Common
{
	// Token: 0x02000023 RID: 35
	public class FileConvert
	{
		// Token: 0x060000A8 RID: 168 RVA: 0x00004F04 File Offset: 0x00003104
		public static string GetFileSize(int size)
		{
			string result;
			if (size != 0)
			{
				if (size >= 1073741824)
				{
					result = Math.Round(Convert.ToDouble((double)size / 1073741824.0), 2).ToString() + "GB";
				}
				else if (size >= 1048576)
				{
					result = Math.Round(Convert.ToDouble((double)size / 1048576.0), 2).ToString() + "MB";
				}
				else if (size >= 1024)
				{
					result = Math.Round(Convert.ToDouble((double)size / 1024.0), 2).ToString() + "KB";
					int num = size / 1024;
					int num2 = size / 1024;
				}
				else
				{
					result = size.ToString() + "bytes";
				}
			}
			else
			{
				result = size.ToString() + "bytes";
			}
			return result;
		}

		// Token: 0x060000A9 RID: 169 RVA: 0x00004FF4 File Offset: 0x000031F4
		public static string GetKBFileSize(int size)
		{
			string result;
			if (size != 0)
			{
				if (size >= 1073741824)
				{
					result = Math.Round(Convert.ToDouble((double)size / 1073741824.0), 2).ToString() + "T";
				}
				else if (size >= 1048576)
				{
					result = Math.Round(Convert.ToDouble((double)size / 1048576.0), 2).ToString() + "GB";
				}
				else if (size >= 1024)
				{
					result = Math.Round(Convert.ToDouble((double)size / 1024.0), 2).ToString() + "MB";
					int num = size / 1024;
					int num2 = size / 1024;
				}
				else
				{
					result = size.ToString() + "KB";
				}
			}
			else
			{
				result = size.ToString() + "KB";
			}
			return result;
		}
	}
}
