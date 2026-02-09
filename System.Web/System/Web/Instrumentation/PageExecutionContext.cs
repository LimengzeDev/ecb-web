using System;
using System.IO;

namespace System.Web.Instrumentation
{
	// Token: 0x020001B2 RID: 434
	public class PageExecutionContext
	{
		// Token: 0x1700069F RID: 1695
		// (get) Token: 0x06001672 RID: 5746 RVA: 0x00047563 File Offset: 0x00045763
		// (set) Token: 0x06001673 RID: 5747 RVA: 0x0004756B File Offset: 0x0004576B
		public bool IsLiteral { get; set; }

		// Token: 0x170006A0 RID: 1696
		// (get) Token: 0x06001674 RID: 5748 RVA: 0x00047574 File Offset: 0x00045774
		// (set) Token: 0x06001675 RID: 5749 RVA: 0x0004757C File Offset: 0x0004577C
		public int Length { get; set; }

		// Token: 0x170006A1 RID: 1697
		// (get) Token: 0x06001676 RID: 5750 RVA: 0x00047585 File Offset: 0x00045785
		// (set) Token: 0x06001677 RID: 5751 RVA: 0x0004758D File Offset: 0x0004578D
		public int StartPosition { get; set; }

		// Token: 0x170006A2 RID: 1698
		// (get) Token: 0x06001678 RID: 5752 RVA: 0x00047596 File Offset: 0x00045796
		// (set) Token: 0x06001679 RID: 5753 RVA: 0x0004759E File Offset: 0x0004579E
		public TextWriter TextWriter { get; set; }

		// Token: 0x170006A3 RID: 1699
		// (get) Token: 0x0600167A RID: 5754 RVA: 0x000475A7 File Offset: 0x000457A7
		// (set) Token: 0x0600167B RID: 5755 RVA: 0x000475AF File Offset: 0x000457AF
		public string VirtualPath { get; set; }
	}
}
