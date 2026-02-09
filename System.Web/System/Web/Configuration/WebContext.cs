using System;

namespace System.Web.Configuration
{
	// Token: 0x02000776 RID: 1910
	public sealed class WebContext
	{
		// Token: 0x06005C15 RID: 23573 RVA: 0x0013ECEB File Offset: 0x0013CEEB
		public WebContext(WebApplicationLevel pathLevel, string site, string applicationPath, string path, string locationSubPath, string appConfigPath)
		{
			this._pathLevel = pathLevel;
			this._site = site;
			this._applicationPath = applicationPath;
			this._path = path;
			this._locationSubPath = locationSubPath;
			this._appConfigPath = appConfigPath;
		}

		// Token: 0x17001AEC RID: 6892
		// (get) Token: 0x06005C16 RID: 23574 RVA: 0x0013ED20 File Offset: 0x0013CF20
		public WebApplicationLevel ApplicationLevel
		{
			get
			{
				return this._pathLevel;
			}
		}

		// Token: 0x17001AED RID: 6893
		// (get) Token: 0x06005C17 RID: 23575 RVA: 0x0013ED28 File Offset: 0x0013CF28
		public string Site
		{
			get
			{
				return this._site;
			}
		}

		// Token: 0x17001AEE RID: 6894
		// (get) Token: 0x06005C18 RID: 23576 RVA: 0x0013ED30 File Offset: 0x0013CF30
		public string ApplicationPath
		{
			get
			{
				return this._applicationPath;
			}
		}

		// Token: 0x17001AEF RID: 6895
		// (get) Token: 0x06005C19 RID: 23577 RVA: 0x0013ED38 File Offset: 0x0013CF38
		public string Path
		{
			get
			{
				return this._path;
			}
		}

		// Token: 0x17001AF0 RID: 6896
		// (get) Token: 0x06005C1A RID: 23578 RVA: 0x0013ED40 File Offset: 0x0013CF40
		public string LocationSubPath
		{
			get
			{
				return this._locationSubPath;
			}
		}

		// Token: 0x06005C1B RID: 23579 RVA: 0x0013ED48 File Offset: 0x0013CF48
		public override string ToString()
		{
			return this._appConfigPath;
		}

		// Token: 0x04003066 RID: 12390
		private WebApplicationLevel _pathLevel;

		// Token: 0x04003067 RID: 12391
		private string _site;

		// Token: 0x04003068 RID: 12392
		private string _applicationPath;

		// Token: 0x04003069 RID: 12393
		private string _path;

		// Token: 0x0400306A RID: 12394
		private string _locationSubPath;

		// Token: 0x0400306B RID: 12395
		private string _appConfigPath;
	}
}
