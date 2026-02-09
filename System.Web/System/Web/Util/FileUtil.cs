using System;
using System.Globalization;
using System.IO;
using System.Runtime.InteropServices;
using System.Security.Permissions;

namespace System.Web.Util
{
	// Token: 0x020001FF RID: 511
	internal class FileUtil
	{
		// Token: 0x0600191C RID: 6428 RVA: 0x000031C1 File Offset: 0x000013C1
		private FileUtil()
		{
		}

		// Token: 0x0600191D RID: 6429 RVA: 0x0004DAF0 File Offset: 0x0004BCF0
		[FileIOPermission(SecurityAction.Assert, AllFiles = FileIOPermissionAccess.Read)]
		internal static bool FileExists(string filename)
		{
			bool result = false;
			try
			{
				result = File.Exists(filename);
			}
			catch
			{
			}
			return result;
		}

		// Token: 0x0600191E RID: 6430 RVA: 0x0004DB1C File Offset: 0x0004BD1C
		internal static string GetFirstExistingDirectory(string appRoot, string fileName)
		{
			if (FileUtil.IsBeneathAppRoot(appRoot, fileName))
			{
				string text = appRoot;
				for (;;)
				{
					int num = fileName.IndexOf(Path.DirectorySeparatorChar, text.Length + 1);
					if (num <= -1)
					{
						break;
					}
					string text2 = fileName.Substring(0, num);
					if (!FileUtil.DirectoryExists(text2, false))
					{
						break;
					}
					text = text2;
				}
				return text;
			}
			return null;
		}

		// Token: 0x0600191F RID: 6431 RVA: 0x0004DB65 File Offset: 0x0004BD65
		internal static bool IsBeneathAppRoot(string appRoot, string filePath)
		{
			return filePath.Length > appRoot.Length + 1 && filePath.IndexOf(appRoot, StringComparison.OrdinalIgnoreCase) > -1 && filePath[appRoot.Length] == Path.DirectorySeparatorChar;
		}

		// Token: 0x06001920 RID: 6432 RVA: 0x0004DB98 File Offset: 0x0004BD98
		internal static string RemoveTrailingDirectoryBackSlash(string path)
		{
			if (path == null)
			{
				return null;
			}
			int length = path.Length;
			if (length > 3 && path[length - 1] == '\\')
			{
				path = path.Substring(0, length - 1);
			}
			return path;
		}

		// Token: 0x06001921 RID: 6433 RVA: 0x0004DBD0 File Offset: 0x0004BDD0
		internal static string TruncatePathIfNeeded(string path, int reservedLength)
		{
			int num = FileUtil._maxPathLength - reservedLength;
			if (path.Length > num)
			{
				path = path.Substring(0, num - 13) + path.GetHashCode().ToString(CultureInfo.InvariantCulture);
			}
			return path;
		}

		// Token: 0x06001922 RID: 6434 RVA: 0x0004DC14 File Offset: 0x0004BE14
		internal static string FixUpPhysicalDirectory(string dir)
		{
			if (dir == null)
			{
				return null;
			}
			dir = Path.GetFullPath(dir);
			if (!StringUtil.StringEndsWith(dir, "\\"))
			{
				dir += "\\";
			}
			return dir;
		}

		// Token: 0x06001923 RID: 6435 RVA: 0x0004DC3E File Offset: 0x0004BE3E
		internal static void CheckSuspiciousPhysicalPath(string physicalPath)
		{
			if (FileUtil.IsSuspiciousPhysicalPath(physicalPath))
			{
				throw new HttpException(404, string.Empty);
			}
		}

		// Token: 0x06001924 RID: 6436 RVA: 0x0004DC58 File Offset: 0x0004BE58
		internal static bool IsSuspiciousPhysicalPath(string physicalPath)
		{
			bool flag;
			if (!FileUtil.IsSuspiciousPhysicalPath(physicalPath, out flag))
			{
				return false;
			}
			if (!flag)
			{
				return true;
			}
			if (physicalPath.IndexOf('/') >= 0)
			{
				return true;
			}
			string text = "\\..";
			int num = physicalPath.IndexOf(text, StringComparison.Ordinal);
			if (num >= 0 && (physicalPath.Length == num + text.Length || physicalPath[num + text.Length] == '\\'))
			{
				return true;
			}
			for (int i = physicalPath.LastIndexOf('\\'); i >= 0; i = physicalPath.LastIndexOf('\\', i - 1))
			{
				string physicalPath2 = physicalPath.Substring(0, i);
				if (!FileUtil.IsSuspiciousPhysicalPath(physicalPath2, out flag))
				{
					return false;
				}
				if (!flag)
				{
					return true;
				}
			}
			return true;
		}

		// Token: 0x06001925 RID: 6437 RVA: 0x0004DCF4 File Offset: 0x0004BEF4
		[FileIOPermission(SecurityAction.Assert, AllFiles = FileIOPermissionAccess.PathDiscovery)]
		internal static bool IsSuspiciousPhysicalPath(string physicalPath, out bool pathTooLong)
		{
			if (physicalPath != null && (physicalPath.Length > FileUtil._maxPathLength || physicalPath.IndexOfAny(FileUtil.s_invalidPathChars) != -1 || (physicalPath.Length > 0 && physicalPath[0] == ':') || (physicalPath.Length > 2 && physicalPath.IndexOf(':', 2) > 0)))
			{
				pathTooLong = true;
				return true;
			}
			bool result;
			try
			{
				result = (!string.IsNullOrEmpty(physicalPath) && string.Compare(physicalPath, Path.GetFullPath(physicalPath), StringComparison.OrdinalIgnoreCase) != 0);
				pathTooLong = false;
			}
			catch (PathTooLongException)
			{
				result = true;
				pathTooLong = true;
			}
			catch (NotSupportedException)
			{
				result = true;
				pathTooLong = true;
			}
			catch (ArgumentException)
			{
				result = true;
				pathTooLong = true;
			}
			return result;
		}

		// Token: 0x06001926 RID: 6438 RVA: 0x0004DDB0 File Offset: 0x0004BFB0
		private static bool HasInvalidLastChar(string physicalPath)
		{
			if (string.IsNullOrEmpty(physicalPath))
			{
				return false;
			}
			char c = physicalPath[physicalPath.Length - 1];
			return c == ' ' || c == '.';
		}

		// Token: 0x06001927 RID: 6439 RVA: 0x0004DDE4 File Offset: 0x0004BFE4
		internal static bool DirectoryExists(string dirname)
		{
			bool result = false;
			dirname = FileUtil.RemoveTrailingDirectoryBackSlash(dirname);
			if (FileUtil.HasInvalidLastChar(dirname))
			{
				return false;
			}
			try
			{
				result = Directory.Exists(dirname);
			}
			catch
			{
			}
			return result;
		}

		// Token: 0x06001928 RID: 6440 RVA: 0x0004DE24 File Offset: 0x0004C024
		internal static bool DirectoryAccessible(string dirname)
		{
			bool result = false;
			dirname = FileUtil.RemoveTrailingDirectoryBackSlash(dirname);
			if (FileUtil.HasInvalidLastChar(dirname))
			{
				return false;
			}
			try
			{
				result = new DirectoryInfo(dirname).Exists;
			}
			catch
			{
			}
			return result;
		}

		// Token: 0x06001929 RID: 6441 RVA: 0x0004DE68 File Offset: 0x0004C068
		internal static bool IsValidDirectoryName(string name)
		{
			return !string.IsNullOrEmpty(name) && name.IndexOfAny(FileUtil._invalidFileNameChars, 0) == -1 && !name.Equals(".") && !name.Equals("..");
		}

		// Token: 0x0600192A RID: 6442 RVA: 0x0004DEA4 File Offset: 0x0004C0A4
		internal static void PhysicalPathStatus(string physicalPath, bool directoryExistsOnError, bool fileExistsOnError, out bool exists, out bool isDirectory)
		{
			exists = false;
			isDirectory = true;
			if (string.IsNullOrEmpty(physicalPath))
			{
				return;
			}
			using (new ApplicationImpersonationContext())
			{
				UnsafeNativeMethods.WIN32_FILE_ATTRIBUTE_DATA win32_FILE_ATTRIBUTE_DATA;
				bool fileAttributesEx = UnsafeNativeMethods.GetFileAttributesEx(physicalPath, 0, out win32_FILE_ATTRIBUTE_DATA);
				if (fileAttributesEx)
				{
					exists = true;
					isDirectory = ((win32_FILE_ATTRIBUTE_DATA.fileAttributes & 16) == 16);
					if (isDirectory && FileUtil.HasInvalidLastChar(physicalPath))
					{
						exists = false;
					}
				}
				else if (directoryExistsOnError || fileExistsOnError)
				{
					int hrforLastWin32Error = Marshal.GetHRForLastWin32Error();
					if (hrforLastWin32Error != -2147024894 && hrforLastWin32Error != -2147024893 && (hrforLastWin32Error != -2147024878 || !AppSettings.HandleNoMoreFiles))
					{
						exists = true;
						isDirectory = directoryExistsOnError;
					}
				}
			}
		}

		// Token: 0x0600192B RID: 6443 RVA: 0x0004DF48 File Offset: 0x0004C148
		internal static bool DirectoryExists(string filename, bool trueOnError)
		{
			filename = FileUtil.RemoveTrailingDirectoryBackSlash(filename);
			if (FileUtil.HasInvalidLastChar(filename))
			{
				return false;
			}
			UnsafeNativeMethods.WIN32_FILE_ATTRIBUTE_DATA win32_FILE_ATTRIBUTE_DATA;
			bool fileAttributesEx = UnsafeNativeMethods.GetFileAttributesEx(filename, 0, out win32_FILE_ATTRIBUTE_DATA);
			if (fileAttributesEx)
			{
				return (win32_FILE_ATTRIBUTE_DATA.fileAttributes & 16) == 16;
			}
			if (!trueOnError)
			{
				return false;
			}
			int hrforLastWin32Error = Marshal.GetHRForLastWin32Error();
			return hrforLastWin32Error != -2147024894 && hrforLastWin32Error != -2147024893 && (hrforLastWin32Error != -2147024878 || !AppSettings.HandleNoMoreFiles);
		}

		// Token: 0x040017AB RID: 6059
		private static int _maxPathLength = 259;

		// Token: 0x040017AC RID: 6060
		private static readonly char[] s_invalidPathChars = Path.GetInvalidPathChars();

		// Token: 0x040017AD RID: 6061
		private static char[] _invalidFileNameChars = Path.GetInvalidFileNameChars();
	}
}
