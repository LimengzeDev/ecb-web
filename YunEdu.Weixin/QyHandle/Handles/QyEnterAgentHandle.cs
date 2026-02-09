using System;
using YunEdu.Weixin.Entities.Event;
using YunEdu.Weixin.Entities.Response;
using YunEdu.Weixin.QyHandle.IHandles;
using YunEdu.Weixin.Utilities;

namespace YunEdu.Weixin.QyHandle.Handles
{
	// Token: 0x0200004C RID: 76
	public class QyEnterAgentHandle : IQyHandle
	{
		// Token: 0x060001BE RID: 446 RVA: 0x00006333 File Offset: 0x00004533
		public QyEnterAgentHandle(string requestXml)
		{
			this.requestMessage = XmlUtility.DeserializeFromXML<QyEnterAgentEvent>(requestXml);
		}

		// Token: 0x060001BF RID: 447 RVA: 0x00006348 File Offset: 0x00004548
		public string HandleRequest()
		{
			return string.Empty;
		}

		// Token: 0x060001C0 RID: 448 RVA: 0x0000635C File Offset: 0x0000455C
		public T GetResponseMessage<T>() where T : QyResponseMessageBase
		{
			return QyResponseMessageBase.CreateFromRequestMessage<T>(this.requestMessage);
		}

		// Token: 0x060001C1 RID: 449 RVA: 0x00006369 File Offset: 0x00004569
		public string HandleRequest<T>(T t) where T : QyResponseMessageBase
		{
			return XmlUtility.SerializeToXML(t);
		}

		// Token: 0x040001A9 RID: 425
		private QyEnterAgentEvent requestMessage;
	}
}
