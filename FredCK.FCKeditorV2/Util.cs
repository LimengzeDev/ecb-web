using System;
using System.Collections;
using System.IO;
using System.Runtime.InteropServices;

namespace FredCK.FCKeditorV2
{
	// Token: 0x0200000C RID: 12
	internal sealed class Util
	{
		// Token: 0x06000065 RID: 101
		[DllImport("msvcrt.dll", SetLastError = true)]
		private static extern int _mkdir(string path);

		// Token: 0x06000066 RID: 102 RVA: 0x00003E31 File Offset: 0x00002E31
		private Util()
		{
		}

		// Token: 0x06000067 RID: 103 RVA: 0x00003E3C File Offset: 0x00002E3C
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

		// Token: 0x06000068 RID: 104 RVA: 0x00003E88 File Offset: 0x00002E88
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

		// Token: 0x06000069 RID: 105 RVA: 0x00003F44 File Offset: 0x00002F44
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
	}
}
