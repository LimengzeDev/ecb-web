using System;

namespace Newtonsoft.Json.Converters
{
	// Token: 0x0200001C RID: 28
	internal interface IEntityKeyMember
	{
		// Token: 0x1700002D RID: 45
		// (get) Token: 0x0600013D RID: 317
		// (set) Token: 0x0600013E RID: 318
		string Key { get; set; }

		// Token: 0x1700002E RID: 46
		// (get) Token: 0x0600013F RID: 319
		// (set) Token: 0x06000140 RID: 320
		object Value { get; set; }
	}
}
