using System;

namespace System.Web.Hosting
{
	// Token: 0x02000781 RID: 1921
	public interface IApplicationMonitor : IDisposable
	{
		// Token: 0x06005C42 RID: 23618
		void Start();

		// Token: 0x06005C43 RID: 23619
		void Stop();
	}
}
