using System;
using System.Collections;
using System.IO;
using System.Runtime.InteropServices;
using System.Security.Cryptography;
using System.Text;

namespace CKFinder.Connector
{
	// Token: 0x02000008 RID: 8
	public sealed class Util
	{
		// Token: 0x06000033 RID: 51
		[DllImport("msvcrt.dll", CharSet = CharSet.Unicode, ExactSpelling = true, SetLastError = true)]
		private static extern int _mkdir(string path);

		// Token: 0x06000034 RID: 52 RVA: 0x00003164 File Offset: 0x00002164
		private Util()
		{
		}

		// Token: 0x06000035 RID: 53 RVA: 0x00003170 File Offset: 0x00002170
		public static DirectoryInfo CreateDirectory(string path)
		{
			DirectoryInfo directoryInfo = new DirectoryInfo(Path.GetFullPath(path));
			DirectoryInfo result;
			try
			{
				if (!directoryInfo.Exists)
				{
					directoryInfo.Create();
				}
				result = directoryInfo;
			}
			catch
			{
				Util.CreateDirectoryUsingDll(directoryInfo);
				result = new DirectoryInfo(path);
			}
			return result;
		}

		// Token: 0x06000036 RID: 54 RVA: 0x000031C4 File Offset: 0x000021C4
		private static void CreateDirectoryUsingDll(DirectoryInfo dir)
		{
			ArrayList arrayList = new ArrayList();
			while (dir != null && !dir.Exists)
			{
				arrayList.Add(dir.FullName);
				dir = dir.Parent;
			}
			if (dir == null)
			{
				throw new DirectoryNotFoundException("Directory \"" + arrayList[arrayList.Count - 1] + "\" not found.");
			}
			for (int i = arrayList.Count - 1; i >= 0; i--)
			{
				string text = (string)arrayList[i];
				int num = Util._mkdir(text);
				if (num != 0)
				{
					throw new ApplicationException(string.Concat(new object[]
					{
						"Error calling [msvcrt.dll]:_wmkdir(",
						text,
						"), error code: ",
						num
					}));
				}
			}
		}

		// Token: 0x06000037 RID: 55 RVA: 0x000032AC File Offset: 0x000022AC
		public static string ReadTextFile(string filePath)
		{
			StreamReader streamReader = new StreamReader(filePath);
			string result = streamReader.ReadToEnd();
			streamReader.Close();
			return result;
		}

		// Token: 0x06000038 RID: 56 RVA: 0x000032D4 File Offset: 0x000022D4
		public static bool ArrayContains(Array array, object value, IComparer comparer)
		{
			foreach (object x in array)
			{
				if (comparer.Compare(x, value) == 0)
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x06000039 RID: 57 RVA: 0x00003348 File Offset: 0x00002348
		public static string GetMd5Hash(string input)
		{
			MD5 md = MD5.Create();
			byte[] array = md.ComputeHash(Encoding.Default.GetBytes(input));
			StringBuilder stringBuilder = new StringBuilder();
			for (int i = 0; i < array.Length; i++)
			{
				stringBuilder.Append(array[i].ToString("x2"));
			}
			return stringBuilder.ToString();
		}
	}
}
