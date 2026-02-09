using System;

namespace Getui
{
	// Token: 0x0200002D RID: 45
	public class TContent
	{
		// Token: 0x17000007 RID: 7
		// (get) Token: 0x060000F7 RID: 247 RVA: 0x00008F08 File Offset: 0x00007108
		// (set) Token: 0x060000F8 RID: 248 RVA: 0x00008F1F File Offset: 0x0000711F
		public string title { get; set; }

		// Token: 0x17000008 RID: 8
		// (get) Token: 0x060000F9 RID: 249 RVA: 0x00008F28 File Offset: 0x00007128
		// (set) Token: 0x060000FA RID: 250 RVA: 0x00008F3F File Offset: 0x0000713F
		public string content { get; set; }

		// Token: 0x17000009 RID: 9
		// (get) Token: 0x060000FB RID: 251 RVA: 0x00008F48 File Offset: 0x00007148
		// (set) Token: 0x060000FC RID: 252 RVA: 0x00008F5F File Offset: 0x0000715F
		public TPayload payload { get; set; }
	}
}
