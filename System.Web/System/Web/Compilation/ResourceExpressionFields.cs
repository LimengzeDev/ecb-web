using System;

namespace System.Web.Compilation
{
	// Token: 0x02000858 RID: 2136
	public sealed class ResourceExpressionFields
	{
		// Token: 0x06006543 RID: 25923 RVA: 0x00164694 File Offset: 0x00162894
		internal ResourceExpressionFields(string classKey, string resourceKey)
		{
			this._classKey = classKey;
			this._resourceKey = resourceKey;
		}

		// Token: 0x17001C70 RID: 7280
		// (get) Token: 0x06006544 RID: 25924 RVA: 0x001646AA File Offset: 0x001628AA
		public string ClassKey
		{
			get
			{
				if (this._classKey == null)
				{
					return string.Empty;
				}
				return this._classKey;
			}
		}

		// Token: 0x17001C71 RID: 7281
		// (get) Token: 0x06006545 RID: 25925 RVA: 0x001646C0 File Offset: 0x001628C0
		public string ResourceKey
		{
			get
			{
				if (this._resourceKey == null)
				{
					return string.Empty;
				}
				return this._resourceKey;
			}
		}

		// Token: 0x0400342F RID: 13359
		private string _classKey;

		// Token: 0x04003430 RID: 13360
		private string _resourceKey;
	}
}
