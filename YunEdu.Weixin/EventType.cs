using System;

namespace YunEdu.Weixin
{
	// Token: 0x02000013 RID: 19
	public enum EventType
	{
		// Token: 0x04000101 RID: 257
		subscribe,
		// Token: 0x04000102 RID: 258
		unsubscribe,
		// Token: 0x04000103 RID: 259
		LOCATION,
		// Token: 0x04000104 RID: 260
		click,
		// Token: 0x04000105 RID: 261
		view,
		// Token: 0x04000106 RID: 262
		scancode_push,
		// Token: 0x04000107 RID: 263
		scancode_waitmsg,
		// Token: 0x04000108 RID: 264
		pic_sysphoto,
		// Token: 0x04000109 RID: 265
		pic_photo_or_album,
		// Token: 0x0400010A RID: 266
		pic_weixin,
		// Token: 0x0400010B RID: 267
		location_select,
		// Token: 0x0400010C RID: 268
		enter_agent,
		// Token: 0x0400010D RID: 269
		batch_job_result
	}
}
