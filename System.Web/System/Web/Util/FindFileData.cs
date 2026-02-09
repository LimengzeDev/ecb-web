using System;
using System.IO;
using System.Runtime.InteropServices;

namespace System.Web.Util
{
	// Token: 0x02000200 RID: 512
	internal sealed class FindFileData
	{
		// Token: 0x17000752 RID: 1874
		// (get) Token: 0x0600192D RID: 6445 RVA: 0x0004DFCF File Offset: 0x0004C1CF
		internal string FileNameLong
		{
			get
			{
				return this._fileNameLong;
			}
		}

		// Token: 0x17000753 RID: 1875
		// (get) Token: 0x0600192E RID: 6446 RVA: 0x0004DFD7 File Offset: 0x0004C1D7
		internal string FileNameShort
		{
			get
			{
				return this._fileNameShort;
			}
		}

		// Token: 0x17000754 RID: 1876
		// (get) Token: 0x0600192F RID: 6447 RVA: 0x0004DFDF File Offset: 0x0004C1DF
		internal FileAttributesData FileAttributesData
		{
			get
			{
				return this._fileAttributesData;
			}
		}

		// Token: 0x06001930 RID: 6448 RVA: 0x0004DFE8 File Offset: 0x0004C1E8
		internal static int FindFile(string path, out FindFileData data)
		{
			data = null;
			path = FileUtil.RemoveTrailingDirectoryBackSlash(path);
			UnsafeNativeMethods.WIN32_FIND_DATA win32_FIND_DATA;
			IntPtr intPtr = UnsafeNativeMethods.FindFirstFile(path, out win32_FIND_DATA);
			int lastWin32Error = Marshal.GetLastWin32Error();
			if (intPtr == UnsafeNativeMethods.INVALID_HANDLE_VALUE)
			{
				return HttpException.HResultFromLastError(lastWin32Error);
			}
			UnsafeNativeMethods.FindClose(intPtr);
			data = new FindFileData(ref win32_FIND_DATA);
			return 0;
		}

		// Token: 0x06001931 RID: 6449 RVA: 0x0004E034 File Offset: 0x0004C234
		internal static int FindFile(string fullPath, string rootDirectoryPath, out FindFileData data)
		{
			int num = FindFileData.FindFile(fullPath, out data);
			if (num != 0 || string.IsNullOrEmpty(rootDirectoryPath))
			{
				return num;
			}
			rootDirectoryPath = FileUtil.RemoveTrailingDirectoryBackSlash(rootDirectoryPath);
			string text = string.Empty;
			string text2 = string.Empty;
			string directoryName = Path.GetDirectoryName(fullPath);
			while (directoryName != null && directoryName.Length > rootDirectoryPath.Length + 1 && directoryName.IndexOf(rootDirectoryPath, StringComparison.OrdinalIgnoreCase) == 0)
			{
				UnsafeNativeMethods.WIN32_FIND_DATA win32_FIND_DATA;
				IntPtr intPtr = UnsafeNativeMethods.FindFirstFile(directoryName, out win32_FIND_DATA);
				int lastWin32Error = Marshal.GetLastWin32Error();
				if (intPtr == UnsafeNativeMethods.INVALID_HANDLE_VALUE)
				{
					return HttpException.HResultFromLastError(lastWin32Error);
				}
				UnsafeNativeMethods.FindClose(intPtr);
				text = win32_FIND_DATA.cFileName + Path.DirectorySeparatorChar.ToString() + text;
				if (!string.IsNullOrEmpty(win32_FIND_DATA.cAlternateFileName))
				{
					text2 = win32_FIND_DATA.cAlternateFileName + Path.DirectorySeparatorChar.ToString() + text2;
				}
				else
				{
					text2 = win32_FIND_DATA.cFileName + Path.DirectorySeparatorChar.ToString() + text2;
				}
				directoryName = Path.GetDirectoryName(directoryName);
			}
			if (!string.IsNullOrEmpty(text))
			{
				data.PrependRelativePath(text, text2);
			}
			return num;
		}

		// Token: 0x06001932 RID: 6450 RVA: 0x0004E144 File Offset: 0x0004C344
		internal FindFileData(ref UnsafeNativeMethods.WIN32_FIND_DATA wfd)
		{
			this._fileAttributesData = new FileAttributesData(ref wfd);
			this._fileNameLong = wfd.cFileName;
			if (wfd.cAlternateFileName != null && wfd.cAlternateFileName.Length > 0 && !StringUtil.EqualsIgnoreCase(wfd.cFileName, wfd.cAlternateFileName))
			{
				this._fileNameShort = wfd.cAlternateFileName;
			}
		}

		// Token: 0x06001933 RID: 6451 RVA: 0x0004E1A4 File Offset: 0x0004C3A4
		private void PrependRelativePath(string relativePathLong, string relativePathShort)
		{
			this._fileNameLong = relativePathLong + this._fileNameLong;
			string str = string.IsNullOrEmpty(this._fileNameShort) ? this._fileNameLong : this._fileNameShort;
			this._fileNameShort = relativePathShort + str;
			if (StringUtil.EqualsIgnoreCase(this._fileNameShort, this._fileNameLong))
			{
				this._fileNameShort = null;
			}
		}

		// Token: 0x040017AE RID: 6062
		private FileAttributesData _fileAttributesData;

		// Token: 0x040017AF RID: 6063
		private string _fileNameLong;

		// Token: 0x040017B0 RID: 6064
		private string _fileNameShort;
	}
}
