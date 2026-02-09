using System;

namespace ClassBrand.Model
{
	// Token: 0x0200000E RID: 14
	[Serializable]
	public class ecb_Update
	{
		// Token: 0x1700006C RID: 108
		// (get) Token: 0x060000E5 RID: 229 RVA: 0x00003000 File Offset: 0x00001200
		// (set) Token: 0x060000E4 RID: 228 RVA: 0x00002FF3 File Offset: 0x000011F3
		public int VersionCode
		{
			get
			{
				return this._versioncode;
			}
			set
			{
				this._versioncode = value;
			}
		}

		// Token: 0x1700006D RID: 109
		// (get) Token: 0x060000E7 RID: 231 RVA: 0x00003024 File Offset: 0x00001224
		// (set) Token: 0x060000E6 RID: 230 RVA: 0x00003018 File Offset: 0x00001218
		public string UpdateContent
		{
			get
			{
				return this._updatecontent;
			}
			set
			{
				this._updatecontent = value;
			}
		}

		// Token: 0x1700006E RID: 110
		// (get) Token: 0x060000E9 RID: 233 RVA: 0x00003048 File Offset: 0x00001248
		// (set) Token: 0x060000E8 RID: 232 RVA: 0x0000303C File Offset: 0x0000123C
		public string DownLoadUrl
		{
			get
			{
				return this._downloadurl;
			}
			set
			{
				this._downloadurl = value;
			}
		}

		// Token: 0x0400006C RID: 108
		private int _versioncode;

		// Token: 0x0400006D RID: 109
		private string _updatecontent;

		// Token: 0x0400006E RID: 110
		private string _downloadurl;
	}
}
