using System;
using NPOI.HSSF.Record;
using NPOI.HSSF.Record.Aggregates;
using NPOI.SS.UserModel;

namespace NPOI.HSSF.UserModel
{
	// Token: 0x0200036A RID: 874
	public class HSSFHeader : HeaderFooter, IHeader, IHeaderFooter
	{
		// Token: 0x0600224A RID: 8778 RVA: 0x00072258 File Offset: 0x00070458
		public HSSFHeader(PageSettingsBlock psb)
		{
			this._psb = psb;
		}

		// Token: 0x17000A48 RID: 2632
		// (get) Token: 0x0600224B RID: 8779 RVA: 0x00072268 File Offset: 0x00070468
		public override string RawText
		{
			get
			{
				HeaderRecord header = this._psb.Header;
				if (header == null)
				{
					return string.Empty;
				}
				return header.Text;
			}
		}

		// Token: 0x0600224C RID: 8780 RVA: 0x00072290 File Offset: 0x00070490
		protected override void SetHeaderFooterText(string text)
		{
			HeaderRecord headerRecord = this._psb.Header;
			if (headerRecord == null)
			{
				headerRecord = new HeaderRecord(text);
				this._psb.Header = headerRecord;
				return;
			}
			headerRecord.Text = text;
		}

		// Token: 0x040011B4 RID: 4532
		private PageSettingsBlock _psb;
	}
}
