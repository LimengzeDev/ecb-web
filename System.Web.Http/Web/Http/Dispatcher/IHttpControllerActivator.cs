using System;
using System.Net.Http;
using System.Web.Http.Controllers;

namespace System.Web.Http.Dispatcher
{
	// Token: 0x02000046 RID: 70
	public interface IHttpControllerActivator
	{
		// Token: 0x0600018B RID: 395
		IHttpController Create(HttpRequestMessage request, HttpControllerDescriptor controllerDescriptor, Type controllerType);
	}
}
