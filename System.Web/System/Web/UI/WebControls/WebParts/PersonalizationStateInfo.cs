using System;
using System.Web.Util;

namespace System.Web.UI.WebControls.WebParts
{
	// Token: 0x0200055E RID: 1374
	[Serializable]
	public abstract class PersonalizationStateInfo
	{
		// Token: 0x060045D3 RID: 17875 RVA: 0x000E6216 File Offset: 0x000E4416
		internal PersonalizationStateInfo(string path, DateTime lastUpdatedDate, int size)
		{
			this._path = StringUtil.CheckAndTrimString(path, "path");
			PersonalizationProviderHelper.CheckNegativeInteger(size, "size");
			this._lastUpdatedDate = lastUpdatedDate.ToUniversalTime();
			this._size = size;
		}

		// Token: 0x1700148E RID: 5262
		// (get) Token: 0x060045D4 RID: 17876 RVA: 0x000E624E File Offset: 0x000E444E
		public string Path
		{
			get
			{
				return this._path;
			}
		}

		// Token: 0x1700148F RID: 5263
		// (get) Token: 0x060045D5 RID: 17877 RVA: 0x000E6256 File Offset: 0x000E4456
		public DateTime LastUpdatedDate
		{
			get
			{
				return this._lastUpdatedDate.ToLocalTime();
			}
		}

		// Token: 0x17001490 RID: 5264
		// (get) Token: 0x060045D6 RID: 17878 RVA: 0x000E6263 File Offset: 0x000E4463
		public int Size
		{
			get
			{
				return this._size;
			}
		}

		// Token: 0x0400267C RID: 9852
		private string _path;

		// Token: 0x0400267D RID: 9853
		private DateTime _lastUpdatedDate;

		// Token: 0x0400267E RID: 9854
		private int _size;
	}
}
