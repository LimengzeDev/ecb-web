using System;

namespace YunEdu.API.Payment.weixinpay
{
	// Token: 0x0200000F RID: 15
	public class WxPayException : Exception
	{
		// Token: 0x06000081 RID: 129 RVA: 0x00006078 File Offset: 0x00004278
		public WxPayException(string msg) : base(msg)
		{
		}
	}
}
