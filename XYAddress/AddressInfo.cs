using System;
using System.Collections.Generic;

namespace XYAddress
{
	// Token: 0x02000002 RID: 2
	public class AddressInfo
	{
		// Token: 0x17000001 RID: 1
		// (get) Token: 0x06000001 RID: 1 RVA: 0x00002050 File Offset: 0x00000250
		// (set) Token: 0x06000002 RID: 2 RVA: 0x00002067 File Offset: 0x00000267
		public int ColumnId { get; set; }

		// Token: 0x17000002 RID: 2
		// (get) Token: 0x06000003 RID: 3 RVA: 0x00002070 File Offset: 0x00000270
		// (set) Token: 0x06000004 RID: 4 RVA: 0x00002087 File Offset: 0x00000287
		public string ColumnPath { get; set; }

		// Token: 0x17000003 RID: 3
		// (get) Token: 0x06000005 RID: 5 RVA: 0x00002090 File Offset: 0x00000290
		// (set) Token: 0x06000006 RID: 6 RVA: 0x000020A7 File Offset: 0x000002A7
		public string AreaName { get; set; }

		// Token: 0x17000004 RID: 4
		// (get) Token: 0x06000007 RID: 7 RVA: 0x000020B0 File Offset: 0x000002B0
		// (set) Token: 0x06000008 RID: 8 RVA: 0x000020C7 File Offset: 0x000002C7
		public int ParentId { get; set; }

		// Token: 0x04000001 RID: 1
		public List<AddressInfo> Childs = new List<AddressInfo>();
	}
}
