using System;

namespace WXZB.Model
{
	// Token: 0x02000002 RID: 2
	[Serializable]
	public class AssignDeviceInfo
	{
		// Token: 0x17000001 RID: 1
		// (get) Token: 0x06000001 RID: 1 RVA: 0x00002050 File Offset: 0x00000250
		// (set) Token: 0x06000002 RID: 2 RVA: 0x00002067 File Offset: 0x00000267
		public int TypeId { get; set; }

		// Token: 0x17000002 RID: 2
		// (get) Token: 0x06000003 RID: 3 RVA: 0x00002070 File Offset: 0x00000270
		// (set) Token: 0x06000004 RID: 4 RVA: 0x00002087 File Offset: 0x00000287
		public int ModelId { get; set; }

		// Token: 0x17000003 RID: 3
		// (get) Token: 0x06000005 RID: 5 RVA: 0x00002090 File Offset: 0x00000290
		// (set) Token: 0x06000006 RID: 6 RVA: 0x000020A7 File Offset: 0x000002A7
		public int AsiNum { get; set; }
	}
}
