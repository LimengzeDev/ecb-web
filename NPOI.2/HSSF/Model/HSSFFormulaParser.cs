using System;
using NPOI.HSSF.Record.Formula;
using NPOI.HSSF.UserModel;
using NPOI.SS.Formula;

namespace NPOI.HSSF.Model
{
	// Token: 0x02000403 RID: 1027
	public class HSSFFormulaParser
	{
		// Token: 0x0600250F RID: 9487 RVA: 0x00070346 File Offset: 0x0006E546
		private static FormulaParsingWorkbook CreateParsingWorkbook(HSSFWorkbook book)
		{
			return HSSFEvaluationWorkbook.Create(book);
		}

		// Token: 0x06002510 RID: 9488 RVA: 0x0007034E File Offset: 0x0006E54E
		private HSSFFormulaParser()
		{
		}

		// Token: 0x06002511 RID: 9489 RVA: 0x00070356 File Offset: 0x0006E556
		public static Ptg[] Parse(string formula, HSSFWorkbook workbook)
		{
			return FormulaParser.Parse(formula, HSSFFormulaParser.CreateParsingWorkbook(workbook));
		}

		// Token: 0x06002512 RID: 9490 RVA: 0x00070364 File Offset: 0x0006E564
		public static Ptg[] Parse(string formula, HSSFWorkbook workbook, FormulaType formulaType)
		{
			return FormulaParser.Parse(formula, HSSFFormulaParser.CreateParsingWorkbook(workbook), formulaType);
		}

		// Token: 0x06002513 RID: 9491 RVA: 0x00070373 File Offset: 0x0006E573
		public static Ptg[] Parse(string formula, HSSFWorkbook workbook, FormulaType formulaType, int sheetIndex)
		{
			return FormulaParser.Parse(formula, HSSFFormulaParser.CreateParsingWorkbook(workbook), formulaType, sheetIndex);
		}

		// Token: 0x06002514 RID: 9492 RVA: 0x00070383 File Offset: 0x0006E583
		public static string ToFormulaString(HSSFWorkbook book, Ptg[] ptgs)
		{
			return FormulaRenderer.ToFormulaString(HSSFEvaluationWorkbook.Create(book), ptgs);
		}
	}
}
