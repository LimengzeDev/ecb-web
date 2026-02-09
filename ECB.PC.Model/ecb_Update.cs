using System;

namespace ECB.PC.Model
{
	// Token: 0x02000037 RID: 55
	[Serializable]
	public class ecb_Update
	{
		// Token: 0x17000206 RID: 518
		// (get) Token: 0x06000442 RID: 1090 RVA: 0x0000685C File Offset: 0x00004A5C
		// (set) Token: 0x06000441 RID: 1089 RVA: 0x00006850 File Offset: 0x00004A50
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

		// Token: 0x17000207 RID: 519
		// (get) Token: 0x06000444 RID: 1092 RVA: 0x00006880 File Offset: 0x00004A80
		// (set) Token: 0x06000443 RID: 1091 RVA: 0x00006874 File Offset: 0x00004A74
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

		// Token: 0x17000208 RID: 520
		// (get) Token: 0x06000446 RID: 1094 RVA: 0x000068A4 File Offset: 0x00004AA4
		// (set) Token: 0x06000445 RID: 1093 RVA: 0x00006898 File Offset: 0x00004A98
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

		// Token: 0x0400020E RID: 526
		private int _versioncode;

		// Token: 0x0400020F RID: 527
		private string _updatecontent;

		// Token: 0x04000210 RID: 528
		private string _downloadurl;
	}
}
