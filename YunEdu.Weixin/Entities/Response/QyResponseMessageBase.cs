using System;
using System.Xml.Serialization;
using YunEdu.Weixin.Utilities;

namespace YunEdu.Weixin.Entities.Response
{
	// Token: 0x0200003C RID: 60
	[XmlRoot(ElementName = "xml")]
	public class QyResponseMessageBase : QyMessageBase
	{
		// Token: 0x0600019B RID: 411 RVA: 0x00005D34 File Offset: 0x00003F34
		private static QyResponseMessageBase CreateFromRequestMessage(QyMessageBase requestMessage, ResponseMsgType msgType)
		{
			QyResponseMessageBase qyResponseMessageBase = null;
			try
			{
				switch (msgType)
				{
				case ResponseMsgType.text:
					qyResponseMessageBase = new ReplyTextMessage();
					break;
				case ResponseMsgType.news:
					qyResponseMessageBase = new ReplyNewsMessage();
					break;
				case ResponseMsgType.image:
					qyResponseMessageBase = new ReplyImageMessage();
					break;
				case ResponseMsgType.voice:
					qyResponseMessageBase = new ReplyVoiceMessage();
					break;
				case ResponseMsgType.video:
					qyResponseMessageBase = new ReplyVideoMessage();
					break;
				default:
					throw new Exception("获取微信消息响应对象时出错，未找到指定消息类型的响应处理器！");
				}
				qyResponseMessageBase.ToUserName = requestMessage.FromUserName;
				qyResponseMessageBase.FromUserName = requestMessage.ToUserName;
				qyResponseMessageBase.CreateTime = DateTime.Now.DateTimeToInt();
			}
			catch (Exception ex)
			{
				throw new Exception("获取微信消息响应对象时出错！错误内容：" + ex.Message);
			}
			return qyResponseMessageBase;
		}

		// Token: 0x0600019C RID: 412 RVA: 0x00005DE8 File Offset: 0x00003FE8
		public static T CreateFromRequestMessage<T>(QyMessageBase requestMessage) where T : QyResponseMessageBase
		{
			T result;
			try
			{
				Type typeFromHandle = typeof(T);
				string value = typeFromHandle.Name.Replace("Reply", "").Replace("Message", "").ToLower();
				ResponseMsgType msgType = (ResponseMsgType)Enum.Parse(typeof(ResponseMsgType), value);
				result = (QyResponseMessageBase.CreateFromRequestMessage(requestMessage, msgType) as T);
			}
			catch (Exception innerException)
			{
				throw new Exception("QyResponseMessageBase.CreateFromRequestMessage<T>过程发生异常！", innerException);
			}
			return result;
		}
	}
}
