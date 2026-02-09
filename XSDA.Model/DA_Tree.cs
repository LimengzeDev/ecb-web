using System;

namespace XSDA.Model
{
	// Token: 0x02000006 RID: 6
	public class DA_Tree
	{
		// Token: 0x0600004B RID: 75 RVA: 0x000022C3 File Offset: 0x000004C3
		public DA_Tree()
		{
		}

		// Token: 0x0600004C RID: 76 RVA: 0x000022CC File Offset: 0x000004CC
		public DA_Tree(DA_Tree treeData)
		{
			this.id = treeData.id;
			this.pId = treeData.pId;
			this.name = treeData.name;
			this.isParent = treeData.isParent;
			this.curType = treeData.curType;
		}

		// Token: 0x17000024 RID: 36
		// (get) Token: 0x0600004D RID: 77 RVA: 0x0000231B File Offset: 0x0000051B
		// (set) Token: 0x0600004E RID: 78 RVA: 0x00002323 File Offset: 0x00000523
		public string id { get; set; }

		// Token: 0x17000025 RID: 37
		// (get) Token: 0x0600004F RID: 79 RVA: 0x0000232C File Offset: 0x0000052C
		// (set) Token: 0x06000050 RID: 80 RVA: 0x00002334 File Offset: 0x00000534
		public string pId { get; set; }

		// Token: 0x17000026 RID: 38
		// (get) Token: 0x06000051 RID: 81 RVA: 0x0000233D File Offset: 0x0000053D
		// (set) Token: 0x06000052 RID: 82 RVA: 0x00002345 File Offset: 0x00000545
		public string name { get; set; }

		// Token: 0x17000027 RID: 39
		// (get) Token: 0x06000053 RID: 83 RVA: 0x0000234E File Offset: 0x0000054E
		// (set) Token: 0x06000054 RID: 84 RVA: 0x00002356 File Offset: 0x00000556
		public bool isParent { get; set; }

		// Token: 0x17000028 RID: 40
		// (get) Token: 0x06000055 RID: 85 RVA: 0x0000235F File Offset: 0x0000055F
		// (set) Token: 0x06000056 RID: 86 RVA: 0x00002367 File Offset: 0x00000567
		public string curType { get; set; }

		// Token: 0x17000029 RID: 41
		// (get) Token: 0x06000057 RID: 87 RVA: 0x00002370 File Offset: 0x00000570
		// (set) Token: 0x06000058 RID: 88 RVA: 0x00002378 File Offset: 0x00000578
		public string extraAttributes { get; set; }
	}
}
