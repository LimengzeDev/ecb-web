using System;

namespace ECB.API.Service
{
	// Token: 0x02000003 RID: 3
	public class MsgInfo<T>
	{
		// Token: 0x17000001 RID: 1
		// (get) Token: 0x06000022 RID: 34 RVA: 0x00005E91 File Offset: 0x00004091
		// (set) Token: 0x06000023 RID: 35 RVA: 0x00005E99 File Offset: 0x00004099
		public string Action { get; set; }

		// Token: 0x17000002 RID: 2
		// (get) Token: 0x06000024 RID: 36 RVA: 0x00005EA2 File Offset: 0x000040A2
		// (set) Token: 0x06000025 RID: 37 RVA: 0x00005EAA File Offset: 0x000040AA
		public T Info { get; set; }
	}
}
