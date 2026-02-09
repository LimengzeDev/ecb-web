using System;

namespace System.Web.Util
{
	// Token: 0x020001FC RID: 508
	internal abstract class FileData
	{
		// Token: 0x1700074D RID: 1869
		// (get) Token: 0x06001907 RID: 6407 RVA: 0x0004D8B8 File Offset: 0x0004BAB8
		internal string Name
		{
			get
			{
				return this._wfd.cFileName;
			}
		}

		// Token: 0x1700074E RID: 1870
		// (get) Token: 0x06001908 RID: 6408 RVA: 0x0004D8C5 File Offset: 0x0004BAC5
		internal string FullName
		{
			get
			{
				return this._path + "\\" + this._wfd.cFileName;
			}
		}

		// Token: 0x1700074F RID: 1871
		// (get) Token: 0x06001909 RID: 6409 RVA: 0x0004D8E2 File Offset: 0x0004BAE2
		internal bool IsDirectory
		{
			get
			{
				return (this._wfd.dwFileAttributes & 16U) > 0U;
			}
		}

		// Token: 0x17000750 RID: 1872
		// (get) Token: 0x0600190A RID: 6410 RVA: 0x0004D8F5 File Offset: 0x0004BAF5
		internal bool IsHidden
		{
			get
			{
				return (this._wfd.dwFileAttributes & 2U) > 0U;
			}
		}

		// Token: 0x0600190B RID: 6411 RVA: 0x0004D907 File Offset: 0x0004BB07
		internal FindFileData GetFindFileData()
		{
			return new FindFileData(ref this._wfd);
		}

		// Token: 0x040017A5 RID: 6053
		protected string _path;

		// Token: 0x040017A6 RID: 6054
		protected UnsafeNativeMethods.WIN32_FIND_DATA _wfd;
	}
}
