using System;

namespace System.Web.Hosting
{
	// Token: 0x02000794 RID: 1940
	public interface ISuspendibleRegisteredObject : IRegisteredObject
	{
		// Token: 0x06005C9C RID: 23708
		Action Suspend();
	}
}
