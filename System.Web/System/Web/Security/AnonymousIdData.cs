using System;

namespace System.Web.Security
{
	// Token: 0x020005CE RID: 1486
	[Serializable]
	internal class AnonymousIdData
	{
		// Token: 0x06004B57 RID: 19287 RVA: 0x000FFA15 File Offset: 0x000FDC15
		internal AnonymousIdData(string id, DateTime dt)
		{
			this.ExpireDate = dt;
			this.AnonymousId = ((dt > DateTime.UtcNow) ? id : null);
		}

		// Token: 0x040028A0 RID: 10400
		internal string AnonymousId;

		// Token: 0x040028A1 RID: 10401
		internal DateTime ExpireDate;
	}
}
