using System;

namespace System.Web.Hosting
{
	// Token: 0x020007DD RID: 2013
	public class AppDomainInfoEnum : IAppDomainInfoEnum
	{
		// Token: 0x06006049 RID: 24649 RVA: 0x0014C4B4 File Offset: 0x0014A6B4
		internal AppDomainInfoEnum(AppDomainInfo[] appDomainInfos)
		{
			this._appDomainInfos = appDomainInfos;
			this._curPos = -1;
		}

		// Token: 0x0600604A RID: 24650 RVA: 0x0014C4CA File Offset: 0x0014A6CA
		public int Count()
		{
			return this._appDomainInfos.Length;
		}

		// Token: 0x0600604B RID: 24651 RVA: 0x0014C4D4 File Offset: 0x0014A6D4
		public IAppDomainInfo GetData()
		{
			return this._appDomainInfos[this._curPos];
		}

		// Token: 0x0600604C RID: 24652 RVA: 0x0014C4E3 File Offset: 0x0014A6E3
		public bool MoveNext()
		{
			this._curPos++;
			return this._curPos < this._appDomainInfos.Length;
		}

		// Token: 0x0600604D RID: 24653 RVA: 0x0014C506 File Offset: 0x0014A706
		public void Reset()
		{
			this._curPos = -1;
		}

		// Token: 0x04003245 RID: 12869
		private AppDomainInfo[] _appDomainInfos;

		// Token: 0x04003246 RID: 12870
		private int _curPos;
	}
}
