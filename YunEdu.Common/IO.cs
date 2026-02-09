using System;
using System.IO;

namespace YunEdu.Common
{
	// Token: 0x0200000D RID: 13
	public class IO
	{
		// Token: 0x0600006D RID: 109 RVA: 0x000063E8 File Offset: 0x000053E8
		public static long GetDirectoryLength(string dirPath)
		{
			bool flag = !Directory.Exists(dirPath);
			long result;
			if (flag)
			{
				result = 0L;
			}
			else
			{
				long num = 0L;
				DirectoryInfo directoryInfo = new DirectoryInfo(dirPath);
				foreach (FileInfo fileInfo in directoryInfo.GetFiles())
				{
					num += fileInfo.Length;
				}
				DirectoryInfo[] directories = directoryInfo.GetDirectories();
				bool flag2 = directories.Length != 0;
				if (flag2)
				{
					for (int j = 0; j < directories.Length; j++)
					{
						num += IO.GetDirectoryLength(directories[j].FullName);
					}
				}
				result = num;
			}
			return result;
		}

		// Token: 0x0600006E RID: 110 RVA: 0x00006488 File Offset: 0x00005488
		public static string UploadMoveFile(string RootPath, string SourcePath, string DesFilePath)
		{
			string result;
			try
			{
				bool flag = SourcePath.ToLower().Contains("temp");
				if (flag)
				{
					bool flag2 = RootPath.EndsWith("\\");
					if (flag2)
					{
						RootPath = RootPath.Substring(0, RootPath.Length - 1);
					}
					string text = SourcePath.ToLower().Replace("/userfiles/temp/", DesFilePath);
					string str = SourcePath.ToLower().Replace("/", "\\");
					text = text.ToLower().Replace("/", "\\");
					bool flag3 = File.Exists(RootPath + text);
					if (flag3)
					{
						File.Delete(RootPath + text);
					}
					bool flag4 = File.Exists(RootPath + str);
					if (flag4)
					{
						string text2 = RootPath;
						foreach (string text3 in text.Split(new char[]
						{
							'\\'
						}))
						{
							bool flag5 = !text3.Equals("") && !text3.Contains(".");
							if (flag5)
							{
								text2 = text2 + "\\" + text3;
								bool flag6 = !Directory.Exists(text2);
								if (flag6)
								{
									Directory.CreateDirectory(text2);
								}
							}
						}
						File.Move(RootPath + str, RootPath + text);
						result = text.Replace("\\", "/");
					}
					else
					{
						result = "";
					}
				}
				else
				{
					result = "";
				}
			}
			catch (Exception ex)
			{
				result = "";
			}
			return result;
		}

		// Token: 0x0600006F RID: 111 RVA: 0x00006634 File Offset: 0x00005634
		public static string UploadMoveFile(string RootPath, string SourcePath, string DesFilePath, string UserName)
		{
			string result;
			try
			{
				bool flag = SourcePath.ToLower().Contains("temp");
				if (flag)
				{
					bool flag2 = RootPath.EndsWith("\\");
					if (flag2)
					{
						RootPath = RootPath.Substring(0, RootPath.Length - 1);
					}
					string text = SourcePath.ToLower().Replace("/userfiles/temp/" + UserName + "/", DesFilePath);
					string str = SourcePath.ToLower().Replace("/", "\\");
					text = text.ToLower().Replace("/", "\\");
					bool flag3 = File.Exists(RootPath + text);
					if (flag3)
					{
						File.Delete(RootPath + text);
					}
					bool flag4 = File.Exists(RootPath + str);
					if (flag4)
					{
						string text2 = RootPath;
						foreach (string text3 in text.Split(new char[]
						{
							'\\'
						}))
						{
							bool flag5 = !text3.Equals("") && !text3.Contains(".");
							if (flag5)
							{
								text2 = text2 + "\\" + text3;
								bool flag6 = !Directory.Exists(text2);
								if (flag6)
								{
									Directory.CreateDirectory(text2);
								}
							}
						}
						File.Move(RootPath + str, RootPath + text);
						result = text.Replace("\\", "/");
					}
					else
					{
						result = SourcePath;
					}
				}
				else
				{
					result = SourcePath;
				}
			}
			catch (Exception ex)
			{
				result = "";
			}
			return result;
		}
	}
}
