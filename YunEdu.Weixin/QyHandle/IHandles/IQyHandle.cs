using System;
using YunEdu.Weixin.Entities.Response;

namespace YunEdu.Weixin.QyHandle.IHandles
{
	// Token: 0x0200004A RID: 74
	public interface IQyHandle
	{
		// Token: 0x060001B7 RID: 439
		string HandleRequest();

		// Token: 0x060001B8 RID: 440
		string HandleRequest<T>(T t) where T : QyResponseMessageBase;

		// Token: 0x060001B9 RID: 441
		T GetResponseMessage<T>() where T : QyResponseMessageBase;
	}
}
