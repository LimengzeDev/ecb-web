using System;

namespace NPOI.SS.Extractor
{
	// Token: 0x0200017C RID: 380
	public interface IExcelExtractor
	{
		// Token: 0x17000325 RID: 805
		// (get) Token: 0x06000B66 RID: 2918
		// (set) Token: 0x06000B67 RID: 2919
		bool IncludeCellComments { get; set; }

		// Token: 0x17000326 RID: 806
		// (get) Token: 0x06000B68 RID: 2920
		// (set) Token: 0x06000B69 RID: 2921
		bool IncludeSheetNames { get; set; }

		// Token: 0x17000327 RID: 807
		// (get) Token: 0x06000B6A RID: 2922
		// (set) Token: 0x06000B6B RID: 2923
		bool FormulasNotResults { get; set; }

		// Token: 0x17000328 RID: 808
		// (get) Token: 0x06000B6C RID: 2924
		// (set) Token: 0x06000B6D RID: 2925
		bool IncludeHeaderFooter { get; set; }

		// Token: 0x17000329 RID: 809
		// (get) Token: 0x06000B6E RID: 2926
		string Text { get; }
	}
}
