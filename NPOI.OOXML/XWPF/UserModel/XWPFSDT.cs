using System;
using NPOI.OpenXmlFormats.Wordprocessing;

namespace NPOI.XWPF.UserModel
{
	// Token: 0x020000CF RID: 207
	public class XWPFSDT : AbstractXWPFSDT, IBodyElement, IRunBody, ISDTContents, IRunElement
	{
		// Token: 0x06000B00 RID: 2816 RVA: 0x0002B1FA File Offset: 0x000293FA
		public XWPFSDT(CT_SdtRun sdtRun, IBody part) : base(sdtRun.sdtPr, part)
		{
			this.content = new XWPFSDTContent(sdtRun.sdtContent, part, this);
		}

		// Token: 0x06000B01 RID: 2817 RVA: 0x0002B21C File Offset: 0x0002941C
		public XWPFSDT(CT_SdtBlock block, IBody part) : base(block.sdtPr, part)
		{
			this.content = new XWPFSDTContent(block.sdtContent, part, this);
		}

		// Token: 0x1700029E RID: 670
		// (get) Token: 0x06000B02 RID: 2818 RVA: 0x0002B23E File Offset: 0x0002943E
		public override ISDTContent Content
		{
			get
			{
				return this.content;
			}
		}

		// Token: 0x1700029F RID: 671
		// (get) Token: 0x06000B03 RID: 2819 RVA: 0x0002B246 File Offset: 0x00029446
		public XWPFDocument Document
		{
			get
			{
				return base.GetDocument();
			}
		}

		// Token: 0x170002A0 RID: 672
		// (get) Token: 0x06000B04 RID: 2820 RVA: 0x0002B24E File Offset: 0x0002944E
		public POIXMLDocumentPart Part
		{
			get
			{
				return base.GetPart();
			}
		}

		// Token: 0x170002A1 RID: 673
		// (get) Token: 0x06000B05 RID: 2821 RVA: 0x0002B256 File Offset: 0x00029456
		public IBody Body
		{
			get
			{
				return base.GetBody();
			}
		}

		// Token: 0x170002A2 RID: 674
		// (get) Token: 0x06000B06 RID: 2822 RVA: 0x0002B25E File Offset: 0x0002945E
		public BodyType PartType
		{
			get
			{
				return base.GetPartType();
			}
		}

		// Token: 0x170002A3 RID: 675
		// (get) Token: 0x06000B07 RID: 2823 RVA: 0x0002B266 File Offset: 0x00029466
		public BodyElementType ElementType
		{
			get
			{
				return base.GetElementType();
			}
		}

		// Token: 0x040003D9 RID: 985
		private ISDTContent content;
	}
}
