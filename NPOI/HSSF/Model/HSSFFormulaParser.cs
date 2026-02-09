using System;
using NPOI.HSSF.UserModel;
using NPOI.SS.Formula;
using NPOI.SS.Formula.PTG;

namespace NPOI.HSSF.Model
{
	// Token: 0x02000185 RID: 389
	public class HSSFFormulaParser
	{
		// Token: 0x06000BA9 RID: 2985 RVA: 0x0002CE70 File Offset: 0x0002B070
		private static IFormulaParsingWorkbook CreateParsingWorkbook(HSSFWorkbook book)
		{
			return HSSFEvaluationWorkbook.Create(book);
		}

		// Token: 0x06000BAA RID: 2986 RVA: 0x0002CE78 File Offset: 0x0002B078
		private HSSFFormulaParser()
		{
		}

		// Token: 0x06000BAB RID: 2987 RVA: 0x0002CE80 File Offset: 0x0002B080
		public static Ptg[] Parse(string formula, HSSFWorkbook workbook)
		{
			return FormulaParser.Parse(formula, HSSFFormulaParser.CreateParsingWorkbook(workbook));
		}

		// Token: 0x06000BAC RID: 2988 RVA: 0x0002CE8E File Offset: 0x0002B08E
		public static Ptg[] Parse(string formula, HSSFWorkbook workbook, FormulaType formulaType)
		{
			return FormulaParser.Parse(formula, HSSFFormulaParser.CreateParsingWorkbook(workbook), formulaType);
		}

		// Token: 0x06000BAD RID: 2989 RVA: 0x0002CE9D File Offset: 0x0002B09D
		public static Ptg[] Parse(string formula, HSSFWorkbook workbook, FormulaType formulaType, int sheetIndex)
		{
			return FormulaParser.Parse(formula, HSSFFormulaParser.CreateParsingWorkbook(workbook), formulaType, sheetIndex);
		}

		// Token: 0x06000BAE RID: 2990 RVA: 0x0002CEAD File Offset: 0x0002B0AD
		public static string ToFormulaString(HSSFWorkbook book, Ptg[] ptgs)
		{
			return FormulaRenderer.ToFormulaString(HSSFEvaluationWorkbook.Create(book), ptgs);
		}
	}
}
