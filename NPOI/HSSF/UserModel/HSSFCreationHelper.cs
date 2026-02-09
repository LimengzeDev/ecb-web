using System;
using NPOI.SS.UserModel;

namespace NPOI.HSSF.UserModel
{
	// Token: 0x02000357 RID: 855
	public class HSSFCreationHelper : ICreationHelper
	{
		// Token: 0x06002166 RID: 8550 RVA: 0x00070E67 File Offset: 0x0006F067
		public HSSFCreationHelper(HSSFWorkbook wb)
		{
			this.workbook = wb;
			this.dataFormat = new HSSFDataFormat(this.workbook.Workbook);
		}

		// Token: 0x06002167 RID: 8551 RVA: 0x00070E8C File Offset: 0x0006F08C
		public IRichTextString CreateRichTextString(string text)
		{
			return new HSSFRichTextString(text);
		}

		// Token: 0x06002168 RID: 8552 RVA: 0x00070E94 File Offset: 0x0006F094
		public IDataFormat CreateDataFormat()
		{
			return this.dataFormat;
		}

		// Token: 0x06002169 RID: 8553 RVA: 0x00070E9C File Offset: 0x0006F09C
		public IHyperlink CreateHyperlink(HyperlinkType type)
		{
			return new HSSFHyperlink(type);
		}

		// Token: 0x0600216A RID: 8554 RVA: 0x00070EA4 File Offset: 0x0006F0A4
		public IFormulaEvaluator CreateFormulaEvaluator()
		{
			return new HSSFFormulaEvaluator(this.workbook);
		}

		// Token: 0x0600216B RID: 8555 RVA: 0x00070EB1 File Offset: 0x0006F0B1
		public IClientAnchor CreateClientAnchor()
		{
			return new HSSFClientAnchor();
		}

		// Token: 0x04001197 RID: 4503
		private HSSFWorkbook workbook;

		// Token: 0x04001198 RID: 4504
		private HSSFDataFormat dataFormat;
	}
}
