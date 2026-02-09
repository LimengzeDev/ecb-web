using System;
using NPOI.HSSF.Record;
using NPOI.HSSF.Record.Aggregates;
using NPOI.SS.UserModel;

namespace NPOI.HSSF.UserModel
{
	// Token: 0x020002E6 RID: 742
	public class HSSFFooter : HeaderFooter, Footer, HeaderFooter
	{
		// Token: 0x06001AF8 RID: 6904 RVA: 0x0004BE5F File Offset: 0x0004A05F
		public HSSFFooter(PageSettingsBlock psb)
		{
			this._psb = psb;
		}

		// Token: 0x170007C3 RID: 1987
		// (get) Token: 0x06001AF9 RID: 6905 RVA: 0x0004BE70 File Offset: 0x0004A070
		protected override string RawText
		{
			get
			{
				FooterRecord footer = this._psb.Footer;
				if (footer == null)
				{
					return string.Empty;
				}
				return footer.Text;
			}
		}

		// Token: 0x06001AFA RID: 6906 RVA: 0x0004BE98 File Offset: 0x0004A098
		protected override void SetHeaderFooterText(string text)
		{
			FooterRecord footerRecord = this._psb.Footer;
			if (footerRecord == null)
			{
				footerRecord = new FooterRecord(text);
				this._psb.Footer = footerRecord;
				return;
			}
			footerRecord.Text = text;
		}

		// Token: 0x04000CFC RID: 3324
		private PageSettingsBlock _psb;
	}
}
