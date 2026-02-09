using System;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using System.Security.Cryptography;
using System.Web;
using System.Web.Configuration;

namespace OA.Common
{
	// Token: 0x0200002B RID: 43
	public class IO
	{
		// Token: 0x06000100 RID: 256 RVA: 0x00006830 File Offset: 0x00004A30
		public static long GetDirectoryLength(string dirPath)
		{
			if (!Directory.Exists(dirPath))
			{
				return 0L;
			}
			long num = 0L;
			DirectoryInfo directoryInfo = new DirectoryInfo(dirPath);
			foreach (FileInfo fileInfo in directoryInfo.GetFiles())
			{
				num += fileInfo.Length;
			}
			DirectoryInfo[] directories = directoryInfo.GetDirectories();
			if (directories.Length > 0)
			{
				for (int j = 0; j < directories.Length; j++)
				{
					num += IO.GetDirectoryLength(directories[j].FullName);
				}
			}
			return num;
		}

		// Token: 0x06000101 RID: 257 RVA: 0x000068B0 File Offset: 0x00004AB0
		public static void DownLoadFile(string customerFileName, string filePath, string fileType)
		{
			FileInfo fileInfo = new FileInfo(filePath);
			if (fileInfo.Exists)
			{
				byte[] buffer = new byte[102400L];
				HttpContext.Current.Response.Clear();
				FileStream fileStream = File.OpenRead(filePath);
				long num = fileStream.Length;
				if (fileType.Trim() != "")
				{
					HttpContext.Current.Response.ContentType = fileType;
				}
				else
				{
					HttpContext.Current.Response.ContentType = "application/octet-stream";
				}
				HttpContext.Current.Response.AddHeader("Content-Disposition", "attachment; filename=" + HttpUtility.UrlEncode(customerFileName));
				while (num > 0L && HttpContext.Current.Response.IsClientConnected)
				{
					int num2 = fileStream.Read(buffer, 0, Convert.ToInt32(102400L));
					HttpContext.Current.Response.OutputStream.Write(buffer, 0, num2);
					HttpContext.Current.Response.Flush();
					num -= (long)num2;
				}
				HttpContext.Current.Response.Close();
			}
		}

		// Token: 0x06000102 RID: 258 RVA: 0x000069C0 File Offset: 0x00004BC0
		public static List<FileInfo> getFile(string path, string extName)
		{
			List<FileInfo> list = new List<FileInfo>();
			IO.getdir(path, extName, list);
			return list;
		}

		// Token: 0x06000103 RID: 259 RVA: 0x000069DC File Offset: 0x00004BDC
		private static void getdir(string path, string extName, List<FileInfo> lst)
		{
			try
			{
				string[] directories = Directory.GetDirectories(path);
				DirectoryInfo directoryInfo = new DirectoryInfo(path);
				FileInfo[] files = directoryInfo.GetFiles();
				if (files.Length != 0 || directories.Length != 0)
				{
					foreach (FileInfo fileInfo in files)
					{
						if (extName.ToLower().IndexOf(fileInfo.Extension.ToLower()) >= 0)
						{
							lst.Add(fileInfo);
						}
					}
					foreach (string path2 in directories)
					{
						IO.getdir(path2, extName, lst);
					}
				}
			}
			catch
			{
			}
		}

		// Token: 0x06000104 RID: 260 RVA: 0x00006A80 File Offset: 0x00004C80
		public static string UploadMoveFile(string RootPath, string SourcePath, string DesFilePath, string UserName, string rename)
		{
			string result;
			try
			{
				if (SourcePath.ToLower().Contains("temp"))
				{
					if (RootPath.EndsWith("\\"))
					{
						RootPath = RootPath.Substring(0, RootPath.Length - 1);
					}
					string text = SourcePath.ToLower().Replace("/userfiles/temp/" + UserName.ToLower() + "/", DesFilePath);
					string str = SourcePath.ToLower().Replace("/", "\\");
					text = text.ToLower().Replace("/", "\\");
					if (rename != "")
					{
						text = text.Replace(Path.GetFileNameWithoutExtension(text), rename);
					}
					if (File.Exists(RootPath + text))
					{
						int num = 1;
						string text2 = text;
						while (File.Exists(RootPath + text2))
						{
							string newValue = Path.GetFileNameWithoutExtension(text) + "(" + num.ToString() + ")";
							text2 = text.Replace(Path.GetFileNameWithoutExtension(text), newValue);
							num++;
						}
						text = text2;
					}
					if (File.Exists(RootPath + str))
					{
						string text3 = RootPath;
						foreach (string text4 in text.Split(new char[]
						{
							'\\'
						}))
						{
							if (!text4.Equals("") && !text4.Contains("."))
							{
								text3 = text3 + "\\" + text4;
								if (!Directory.Exists(text3))
								{
									Directory.CreateDirectory(text3);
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
			catch (Exception)
			{
				result = "";
			}
			return result;
		}

		// Token: 0x06000105 RID: 261 RVA: 0x00006C68 File Offset: 0x00004E68
		public static void DeleteFile(string dirPath)
		{
			try
			{
				if (File.Exists(dirPath))
				{
					File.Delete(dirPath);
				}
			}
			catch (Exception)
			{
				throw;
			}
		}

		// Token: 0x06000106 RID: 262 RVA: 0x00006C98 File Offset: 0x00004E98
		public static string MD5File(string fileName)
		{
			return IO.HashFile(fileName, "md5");
		}

		// Token: 0x06000107 RID: 263 RVA: 0x00006CA8 File Offset: 0x00004EA8
		public static string HashFile(string fileName, string algName)
		{
			if (!File.Exists(fileName))
			{
				return string.Empty;
			}
			FileStream fileStream = new FileStream(fileName, FileMode.Open, FileAccess.Read);
			byte[] buf = IO.HashData(fileStream, algName);
			fileStream.Close();
			return IO.ByteArrayToHexString(buf);
		}

		// Token: 0x06000108 RID: 264 RVA: 0x00006CE0 File Offset: 0x00004EE0
		public static byte[] HashData(Stream stream, string algName)
		{
			if (algName == null)
			{
				throw new ArgumentNullException("algName 不能为 null");
			}
			HashAlgorithm hashAlgorithm;
			if (string.Compare(algName, "sha1", true) == 0)
			{
				hashAlgorithm = SHA1.Create();
			}
			else
			{
				if (string.Compare(algName, "md5", true) != 0)
				{
					throw new Exception("algName 只能使用 sha1 或 md5");
				}
				hashAlgorithm = MD5.Create();
			}
			return hashAlgorithm.ComputeHash(stream);
		}

		// Token: 0x06000109 RID: 265 RVA: 0x00006D38 File Offset: 0x00004F38
		public static string ByteArrayToHexString(byte[] buf)
		{
			int num = 0;
			Type typeFromHandle = typeof(MachineKeySection);
			MethodInfo method = typeFromHandle.GetMethod("ByteArrayToHexString", BindingFlags.Static | BindingFlags.NonPublic);
			return (string)method.Invoke(null, new object[]
			{
				buf,
				num
			});
		}
	}
}
