using System;

namespace OA.Model
{
	// Token: 0x02000052 RID: 82
	[Serializable]
	public class OA_UploadFile_Info
	{
		// Token: 0x17000370 RID: 880
		// (get) Token: 0x0600072F RID: 1839 RVA: 0x00005DCA File Offset: 0x00003FCA
		// (set) Token: 0x06000730 RID: 1840 RVA: 0x00005DD2 File Offset: 0x00003FD2
		public string Name { get; set; }

		// Token: 0x17000371 RID: 881
		// (get) Token: 0x06000731 RID: 1841 RVA: 0x00005DDB File Offset: 0x00003FDB
		// (set) Token: 0x06000732 RID: 1842 RVA: 0x00005DE3 File Offset: 0x00003FE3
		public string Path { get; set; }

		// Token: 0x17000372 RID: 882
		// (get) Token: 0x06000733 RID: 1843 RVA: 0x00005DEC File Offset: 0x00003FEC
		// (set) Token: 0x06000734 RID: 1844 RVA: 0x00005DF4 File Offset: 0x00003FF4
		public string Format { get; set; }
	}
}
