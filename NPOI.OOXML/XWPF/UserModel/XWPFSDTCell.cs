using System;
using NPOI.OpenXmlFormats.Wordprocessing;

namespace NPOI.XWPF.UserModel
{
	// Token: 0x020000D0 RID: 208
	public class XWPFSDTCell : AbstractXWPFSDT, ICell
	{
		// Token: 0x06000B08 RID: 2824 RVA: 0x0002B26E File Offset: 0x0002946E
		public XWPFSDTCell(CT_SdtCell sdtCell, XWPFTableRow xwpfTableRow, IBody part) : base(sdtCell.sdtPr, part)
		{
			this.cellContent = new XWPFSDTContentCell(sdtCell.sdtContent, xwpfTableRow, part);
		}

		// Token: 0x170002A4 RID: 676
		// (get) Token: 0x06000B09 RID: 2825 RVA: 0x0002B290 File Offset: 0x00029490
		public override ISDTContent Content
		{
			get
			{
				return this.cellContent;
			}
		}

		// Token: 0x040003DA RID: 986
		private XWPFSDTContentCell cellContent;
	}
}
