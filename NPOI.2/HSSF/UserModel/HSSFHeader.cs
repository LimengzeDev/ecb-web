using System;
using NPOI.HSSF.Record;
using NPOI.HSSF.Record.Aggregates;
using NPOI.SS.UserModel;

namespace NPOI.HSSF.UserModel
{
	// Token: 0x02000067 RID: 103
	public class HSSFHeader : HeaderFooter, Header, HeaderFooter
	{
		// Token: 0x06000336 RID: 822 RVA: 0x0000843A File Offset: 0x0000663A
		public HSSFHeader(PageSettingsBlock psb)
		{
			this._psb = psb;
		}

		// Token: 0x1700012C RID: 300
		// (get) Token: 0x06000337 RID: 823 RVA: 0x0000844C File Offset: 0x0000664C
		protected override string RawText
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

		// Token: 0x06000338 RID: 824 RVA: 0x00008474 File Offset: 0x00006674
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

		// Token: 0x04000191 RID: 401
		private PageSettingsBlock _psb;
	}
}
