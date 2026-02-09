using System;

namespace WXZB.Common
{
	// Token: 0x0200000E RID: 14
	public class PorductsListTree
	{
		// Token: 0x06000007 RID: 7 RVA: 0x0000246D File Offset: 0x0000066D
		public PorductsListTree()
		{
		}

		// Token: 0x06000008 RID: 8 RVA: 0x00002478 File Offset: 0x00000678
		public PorductsListTree(PorductsListTree treeData)
		{
			this.id = treeData.id;
			this.pId = treeData.pId;
			this.name = treeData.name;
			this.isParent = treeData.isParent;
			this.curType = treeData.curType;
		}

		// Token: 0x17000001 RID: 1
		// (get) Token: 0x06000009 RID: 9 RVA: 0x000024D0 File Offset: 0x000006D0
		// (set) Token: 0x0600000A RID: 10 RVA: 0x000024E7 File Offset: 0x000006E7
		public string id { get; set; }

		// Token: 0x17000002 RID: 2
		// (get) Token: 0x0600000B RID: 11 RVA: 0x000024F0 File Offset: 0x000006F0
		// (set) Token: 0x0600000C RID: 12 RVA: 0x00002507 File Offset: 0x00000707
		public string pId { get; set; }

		// Token: 0x17000003 RID: 3
		// (get) Token: 0x0600000D RID: 13 RVA: 0x00002510 File Offset: 0x00000710
		// (set) Token: 0x0600000E RID: 14 RVA: 0x00002527 File Offset: 0x00000727
		public string name { get; set; }

		// Token: 0x17000004 RID: 4
		// (get) Token: 0x0600000F RID: 15 RVA: 0x00002530 File Offset: 0x00000730
		// (set) Token: 0x06000010 RID: 16 RVA: 0x00002547 File Offset: 0x00000747
		public bool isParent { get; set; }

		// Token: 0x17000005 RID: 5
		// (get) Token: 0x06000011 RID: 17 RVA: 0x00002550 File Offset: 0x00000750
		// (set) Token: 0x06000012 RID: 18 RVA: 0x00002567 File Offset: 0x00000767
		public bool open { get; set; }

		// Token: 0x17000006 RID: 6
		// (get) Token: 0x06000013 RID: 19 RVA: 0x00002570 File Offset: 0x00000770
		// (set) Token: 0x06000014 RID: 20 RVA: 0x00002587 File Offset: 0x00000787
		public string curType { get; set; }
	}
}
