using System;
using YunEdu.Weixin.Entities;
using YunEdu.Weixin.QyHandle.Handles;
using YunEdu.Weixin.QyHandle.IHandles;
using YunEdu.Weixin.Utilities;

namespace YunEdu.Weixin.QyHandle.Factorys
{
	// Token: 0x02000049 RID: 73
	public class QyHandleFactory
	{
		// Token: 0x060001B5 RID: 437 RVA: 0x00006074 File Offset: 0x00004274
		public static IQyHandle CreateHandle(string requestXml)
		{
			QyMessageBase qyMessageBase = XmlUtility.DeserializeFromXML<QyMessageBase>(requestXml);
			IQyHandle result = null;
			if (qyMessageBase != null && qyMessageBase.MsgType == "event")
			{
				QyEventBase qyEventBase = XmlUtility.DeserializeFromXML<QyEventBase>(requestXml);
				string a;
				if (qyEventBase != null && (a = qyEventBase.Event) != null)
				{
					if (!(a == "enter_agent"))
					{
						if (a == "subscribe" || a == "unsubscribe")
						{
							result = new QyConcernHandle(requestXml);
						}
					}
					else
					{
						result = new QyEnterAgentHandle(requestXml);
					}
				}
			}
			return result;
		}
	}
}
