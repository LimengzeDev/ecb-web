using System;

namespace OA.Model
{
	// Token: 0x02000037 RID: 55
	[Serializable]
	public class OAuth_Config
	{
		// Token: 0x17000256 RID: 598
		// (get) Token: 0x060004E2 RID: 1250 RVA: 0x00004A19 File Offset: 0x00002C19
		// (set) Token: 0x060004E1 RID: 1249 RVA: 0x00004A10 File Offset: 0x00002C10
		public Guid ConfigID
		{
			get
			{
				return this._configid;
			}
			set
			{
				this._configid = value;
			}
		}

		// Token: 0x17000257 RID: 599
		// (get) Token: 0x060004E4 RID: 1252 RVA: 0x00004A2A File Offset: 0x00002C2A
		// (set) Token: 0x060004E3 RID: 1251 RVA: 0x00004A21 File Offset: 0x00002C21
		public bool IsOpenSSO
		{
			get
			{
				return this._isopensso;
			}
			set
			{
				this._isopensso = value;
			}
		}

		// Token: 0x17000258 RID: 600
		// (get) Token: 0x060004E6 RID: 1254 RVA: 0x00004A3B File Offset: 0x00002C3B
		// (set) Token: 0x060004E5 RID: 1253 RVA: 0x00004A32 File Offset: 0x00002C32
		public string SSOServicePath
		{
			get
			{
				return this._ssoservicepath;
			}
			set
			{
				this._ssoservicepath = value;
			}
		}

		// Token: 0x17000259 RID: 601
		// (get) Token: 0x060004E8 RID: 1256 RVA: 0x00004A4C File Offset: 0x00002C4C
		// (set) Token: 0x060004E7 RID: 1255 RVA: 0x00004A43 File Offset: 0x00002C43
		public string SSOLoginPath
		{
			get
			{
				return this._ssologinpath;
			}
			set
			{
				this._ssologinpath = value;
			}
		}

		// Token: 0x1700025A RID: 602
		// (get) Token: 0x060004EA RID: 1258 RVA: 0x00004A5D File Offset: 0x00002C5D
		// (set) Token: 0x060004E9 RID: 1257 RVA: 0x00004A54 File Offset: 0x00002C54
		public string SSOLogoutPath
		{
			get
			{
				return this._ssologoutpath;
			}
			set
			{
				this._ssologoutpath = value;
			}
		}

		// Token: 0x04000256 RID: 598
		private Guid _configid;

		// Token: 0x04000257 RID: 599
		private bool _isopensso;

		// Token: 0x04000258 RID: 600
		private string _ssoservicepath;

		// Token: 0x04000259 RID: 601
		private string _ssologinpath;

		// Token: 0x0400025A RID: 602
		private string _ssologoutpath;
	}
}
