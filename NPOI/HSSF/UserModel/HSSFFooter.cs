using System;
using NPOI.HSSF.Record;
using NPOI.HSSF.Record.Aggregates;
using NPOI.SS.UserModel;

namespace NPOI.HSSF.UserModel
{
	// Token: 0x02000366 RID: 870
	public class HSSFFooter : HeaderFooter, IFooter, IHeaderFooter
	{
		// Token: 0x0600221F RID: 8735 RVA: 0x00071C47 File Offset: 0x0006FE47
		public HSSFFooter(PageSettingsBlock psb)
		{
			this._psb = psb;
		}

		// Token: 0x17000A43 RID: 2627
		// (get) Token: 0x06002220 RID: 8736 RVA: 0x00071C58 File Offset: 0x0006FE58
		public override string RawText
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

		// Token: 0x06002221 RID: 8737 RVA: 0x00071C80 File Offset: 0x0006FE80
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

		// Token: 0x040011AA RID: 4522
		private PageSettingsBlock _psb;
	}
}
