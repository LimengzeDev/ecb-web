using System;
using System.IO;
using System.Runtime.InteropServices;

namespace System.Web.Util
{
	// Token: 0x02000201 RID: 513
	internal sealed class FileAttributesData
	{
		// Token: 0x17000755 RID: 1877
		// (get) Token: 0x06001934 RID: 6452 RVA: 0x0004E206 File Offset: 0x0004C406
		internal static FileAttributesData NonExistantAttributesData
		{
			get
			{
				return new FileAttributesData();
			}
		}

		// Token: 0x06001935 RID: 6453 RVA: 0x0004E210 File Offset: 0x0004C410
		internal static int GetFileAttributes(string path, out FileAttributesData fad)
		{
			fad = null;
			UnsafeNativeMethods.WIN32_FILE_ATTRIBUTE_DATA win32_FILE_ATTRIBUTE_DATA;
			if (!UnsafeNativeMethods.GetFileAttributesEx(path, 0, out win32_FILE_ATTRIBUTE_DATA))
			{
				return HttpException.HResultFromLastError(Marshal.GetLastWin32Error());
			}
			fad = new FileAttributesData(ref win32_FILE_ATTRIBUTE_DATA);
			return 0;
		}

		// Token: 0x06001936 RID: 6454 RVA: 0x0004E240 File Offset: 0x0004C440
		private FileAttributesData()
		{
			this.FileSize = -1L;
			this.UtcCreationTime = new DateTime(0L, DateTimeKind.Utc);
			this.UtcLastAccessTime = new DateTime(0L, DateTimeKind.Utc);
			this.UtcLastWriteTime = new DateTime(0L, DateTimeKind.Utc);
		}

		// Token: 0x06001937 RID: 6455 RVA: 0x0004E27C File Offset: 0x0004C47C
		private FileAttributesData(ref UnsafeNativeMethods.WIN32_FILE_ATTRIBUTE_DATA data)
		{
			this.FileAttributes = (FileAttributes)data.fileAttributes;
			this.UtcCreationTime = DateTimeUtil.FromFileTimeToUtc((long)((ulong)data.ftCreationTimeHigh << 32 | (ulong)data.ftCreationTimeLow));
			this.UtcLastAccessTime = DateTimeUtil.FromFileTimeToUtc((long)((ulong)data.ftLastAccessTimeHigh << 32 | (ulong)data.ftLastAccessTimeLow));
			this.UtcLastWriteTime = DateTimeUtil.FromFileTimeToUtc((long)((ulong)data.ftLastWriteTimeHigh << 32 | (ulong)data.ftLastWriteTimeLow));
			this.FileSize = (long)((ulong)data.fileSizeHigh << 32 | (ulong)data.fileSizeLow);
		}

		// Token: 0x06001938 RID: 6456 RVA: 0x0004E30C File Offset: 0x0004C50C
		internal FileAttributesData(ref UnsafeNativeMethods.WIN32_FIND_DATA wfd)
		{
			this.FileAttributes = (FileAttributes)wfd.dwFileAttributes;
			this.UtcCreationTime = DateTimeUtil.FromFileTimeToUtc((long)((ulong)wfd.ftCreationTime_dwHighDateTime << 32 | (ulong)wfd.ftCreationTime_dwLowDateTime));
			this.UtcLastAccessTime = DateTimeUtil.FromFileTimeToUtc((long)((ulong)wfd.ftLastAccessTime_dwHighDateTime << 32 | (ulong)wfd.ftLastAccessTime_dwLowDateTime));
			this.UtcLastWriteTime = DateTimeUtil.FromFileTimeToUtc((long)((ulong)wfd.ftLastWriteTime_dwHighDateTime << 32 | (ulong)wfd.ftLastWriteTime_dwLowDateTime));
			this.FileSize = (long)((ulong)wfd.nFileSizeHigh << 32 | (ulong)wfd.nFileSizeLow);
		}

		// Token: 0x040017B1 RID: 6065
		internal readonly FileAttributes FileAttributes;

		// Token: 0x040017B2 RID: 6066
		internal readonly DateTime UtcCreationTime;

		// Token: 0x040017B3 RID: 6067
		internal readonly DateTime UtcLastAccessTime;

		// Token: 0x040017B4 RID: 6068
		internal readonly DateTime UtcLastWriteTime;

		// Token: 0x040017B5 RID: 6069
		internal readonly long FileSize;
	}
}
