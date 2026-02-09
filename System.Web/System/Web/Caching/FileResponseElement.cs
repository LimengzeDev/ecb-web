using System;
using System.Security.Permissions;

namespace System.Web.Caching
{
	// Token: 0x02000881 RID: 2177
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Unrestricted)]
	[Serializable]
	public class FileResponseElement : ResponseElement
	{
		// Token: 0x17001CAF RID: 7343
		// (get) Token: 0x06006695 RID: 26261 RVA: 0x0016951A File Offset: 0x0016771A
		public string Path
		{
			get
			{
				return this._path;
			}
		}

		// Token: 0x17001CB0 RID: 7344
		// (get) Token: 0x06006696 RID: 26262 RVA: 0x00169522 File Offset: 0x00167722
		public long Offset
		{
			get
			{
				return this._offset;
			}
		}

		// Token: 0x17001CB1 RID: 7345
		// (get) Token: 0x06006697 RID: 26263 RVA: 0x0016952A File Offset: 0x0016772A
		public long Length
		{
			get
			{
				return this._length;
			}
		}

		// Token: 0x06006698 RID: 26264 RVA: 0x00169532 File Offset: 0x00167732
		private FileResponseElement()
		{
		}

		// Token: 0x06006699 RID: 26265 RVA: 0x0016953C File Offset: 0x0016773C
		public FileResponseElement(string path, long offset, long length)
		{
			if (path == null)
			{
				throw new ArgumentNullException("path");
			}
			if (offset < 0L)
			{
				throw new ArgumentOutOfRangeException("offset");
			}
			if (length < 0L)
			{
				throw new ArgumentOutOfRangeException("length");
			}
			this._path = path;
			this._offset = offset;
			this._length = length;
		}

		// Token: 0x040034E4 RID: 13540
		private string _path;

		// Token: 0x040034E5 RID: 13541
		private long _offset;

		// Token: 0x040034E6 RID: 13542
		private long _length;
	}
}
