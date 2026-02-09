using System;
using NPOI.SS.UserModel;

namespace NPOI.XSSF.UserModel
{
	// Token: 0x02000053 RID: 83
	public class XSSFCreationHelper : ICreationHelper
	{
		// Token: 0x060004F6 RID: 1270 RVA: 0x000159C9 File Offset: 0x00013BC9
		public XSSFCreationHelper(XSSFWorkbook wb)
		{
			this.workbook = wb;
		}

		// Token: 0x060004F7 RID: 1271 RVA: 0x000159D8 File Offset: 0x00013BD8
		public IRichTextString CreateRichTextString(string text)
		{
			XSSFRichTextString xssfrichTextString = new XSSFRichTextString(text);
			xssfrichTextString.SetStylesTableReference(this.workbook.GetStylesSource());
			return xssfrichTextString;
		}

		// Token: 0x060004F8 RID: 1272 RVA: 0x000159FE File Offset: 0x00013BFE
		public IDataFormat CreateDataFormat()
		{
			return this.workbook.CreateDataFormat();
		}

		// Token: 0x060004F9 RID: 1273 RVA: 0x00015A0B File Offset: 0x00013C0B
		public IHyperlink CreateHyperlink(HyperlinkType type)
		{
			return new XSSFHyperlink(type);
		}

		// Token: 0x060004FA RID: 1274 RVA: 0x00015A13 File Offset: 0x00013C13
		public IFormulaEvaluator CreateFormulaEvaluator()
		{
			return new XSSFFormulaEvaluator(this.workbook);
		}

		// Token: 0x060004FB RID: 1275 RVA: 0x00015A20 File Offset: 0x00013C20
		public IClientAnchor CreateClientAnchor()
		{
			return new XSSFClientAnchor();
		}

		// Token: 0x0400013D RID: 317
		private XSSFWorkbook workbook;
	}
}
