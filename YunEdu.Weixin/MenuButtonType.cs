using System;
using YunEdu.Common;

namespace YunEdu.Weixin
{
	// Token: 0x0200000C RID: 12
	public enum MenuButtonType
	{
		// Token: 0x04000008 RID: 8
		[EnumDescription("跳转URL")]
		view,
		// Token: 0x04000009 RID: 9
		[EnumDescription("点击推事件")]
		click,
		// Token: 0x0400000A RID: 10
		[EnumDescription("扫码推事件")]
		scancode_push
	}
}
