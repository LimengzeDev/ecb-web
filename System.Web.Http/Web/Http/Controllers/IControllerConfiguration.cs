using System;

namespace System.Web.Http.Controllers
{
	// Token: 0x02000019 RID: 25
	public interface IControllerConfiguration
	{
		// Token: 0x0600009E RID: 158
		void Initialize(HttpControllerSettings controllerSettings, HttpControllerDescriptor controllerDescriptor);
	}
}
