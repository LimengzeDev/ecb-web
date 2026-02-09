using System;
using System.Collections;

namespace NPOI.POIFS.Properties
{
	// Token: 0x02000018 RID: 24
	public interface Parent : Child
	{
		// Token: 0x1700005C RID: 92
		// (get) Token: 0x060000D7 RID: 215
		IEnumerator Children { get; }

		// Token: 0x060000D8 RID: 216
		void AddChild(Property property);

		// Token: 0x1700005D RID: 93
		// (get) Token: 0x060000D9 RID: 217
		// (set) Token: 0x060000DA RID: 218
		Child PreviousChild { get; set; }

		// Token: 0x1700005E RID: 94
		// (get) Token: 0x060000DB RID: 219
		// (set) Token: 0x060000DC RID: 220
		Child NextChild { get; set; }
	}
}
