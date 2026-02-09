using System;

namespace System.Web.SessionState
{
	// Token: 0x02000127 RID: 295
	public interface ISessionIDManager
	{
		// Token: 0x060011B5 RID: 4533
		bool InitializeRequest(HttpContext context, bool suppressAutoDetectRedirect, out bool supportSessionIDReissue);

		// Token: 0x060011B6 RID: 4534
		string GetSessionID(HttpContext context);

		// Token: 0x060011B7 RID: 4535
		string CreateSessionID(HttpContext context);

		// Token: 0x060011B8 RID: 4536
		void SaveSessionID(HttpContext context, string id, out bool redirected, out bool cookieAdded);

		// Token: 0x060011B9 RID: 4537
		void RemoveSessionID(HttpContext context);

		// Token: 0x060011BA RID: 4538
		bool Validate(string id);

		// Token: 0x060011BB RID: 4539
		void Initialize();
	}
}
