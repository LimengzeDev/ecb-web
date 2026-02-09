using System;
using NPOI.SS.UserModel;

namespace NPOI.HSSF.UserModel
{
	// Token: 0x02000203 RID: 515
	public class HSSFCreationHelper : CreationHelper
	{
		// Token: 0x06001274 RID: 4724 RVA: 0x0002FBE1 File Offset: 0x0002DDE1
		public HSSFCreationHelper(HSSFWorkbook wb)
		{
			this.workbook = wb;
			this.dataFormat = new HSSFDataFormat(this.workbook.Workbook);
		}

		// Token: 0x06001275 RID: 4725 RVA: 0x0002FC06 File Offset: 0x0002DE06
		public RichTextString CreateRichTextString(string text)
		{
			return new HSSFRichTextString(text);
		}

		// Token: 0x06001276 RID: 4726 RVA: 0x0002FC0E File Offset: 0x0002DE0E
		public DataFormat CreateDataFormat()
		{
			return this.dataFormat;
		}

		// Token: 0x06001277 RID: 4727 RVA: 0x0002FC16 File Offset: 0x0002DE16
		public Hyperlink CreateHyperlink(HyperlinkType type)
		{
			return new HSSFHyperlink(type);
		}

		// Token: 0x06001278 RID: 4728 RVA: 0x0002FC1E File Offset: 0x0002DE1E
		public FormulaEvaluator CreateFormulaEvaluator()
		{
			return new HSSFFormulaEvaluator(this.workbook);
		}

		// Token: 0x06001279 RID: 4729 RVA: 0x0002FC2B File Offset: 0x0002DE2B
		public ClientAnchor CreateClientAnchor()
		{
			return new HSSFClientAnchor();
		}

		// Token: 0x04000828 RID: 2088
		private HSSFWorkbook workbook;

		// Token: 0x04000829 RID: 2089
		private HSSFDataFormat dataFormat;
	}
}
