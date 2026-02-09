using System;

namespace YunEdu.Weixin.Tencent
{
	// Token: 0x0200004F RID: 79
	public class CorpApi
	{
		// Token: 0x060001CB RID: 459 RVA: 0x00006500 File Offset: 0x00004700
		public bool CheckSignature(string token, string signature, string timestamp, string nonce, string corpId, string encodingAESKey, string echostr, ref string retEchostr)
		{
			WXBizMsgCrypt wxbizMsgCrypt = new WXBizMsgCrypt(token, encodingAESKey, corpId);
			int num = wxbizMsgCrypt.VerifyURL(signature, timestamp, nonce, echostr, ref retEchostr);
			bool result = true;
			if (num != 0)
			{
				result = false;
			}
			return result;
		}
	}
}
