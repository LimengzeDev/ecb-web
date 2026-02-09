using System;
using NPOI.SS.UserModel;
using NPOI.SS.Util;

namespace NPOI.HSSF.UserModel
{
	// Token: 0x02000114 RID: 276
	public class HSSFDataValidationHelper : IDataValidationHelper
	{
		// Token: 0x0600071C RID: 1820 RVA: 0x00018F83 File Offset: 0x00017183
		public HSSFDataValidationHelper(HSSFSheet sheet)
		{
			this.sheet = sheet;
		}

		// Token: 0x0600071D RID: 1821 RVA: 0x00018F92 File Offset: 0x00017192
		public IDataValidationConstraint CreateDateConstraint(int operatorType, string formula1, string formula2, string dateFormat)
		{
			return DVConstraint.CreateDateConstraint(operatorType, formula1, formula2, dateFormat);
		}

		// Token: 0x0600071E RID: 1822 RVA: 0x00018F9E File Offset: 0x0001719E
		public IDataValidationConstraint CreateExplicitListConstraint(string[] listOfValues)
		{
			return DVConstraint.CreateExplicitListConstraint(listOfValues);
		}

		// Token: 0x0600071F RID: 1823 RVA: 0x00018FA6 File Offset: 0x000171A6
		public IDataValidationConstraint CreateFormulaListConstraint(string listFormula)
		{
			return DVConstraint.CreateFormulaListConstraint(listFormula);
		}

		// Token: 0x06000720 RID: 1824 RVA: 0x00018FAE File Offset: 0x000171AE
		public IDataValidationConstraint CreateNumericConstraint(int validationType, int operatorType, string formula1, string formula2)
		{
			return DVConstraint.CreateNumericConstraint(validationType, operatorType, formula1, formula2);
		}

		// Token: 0x06000721 RID: 1825 RVA: 0x00018FBA File Offset: 0x000171BA
		public IDataValidationConstraint CreateintConstraint(int operatorType, string formula1, string formula2)
		{
			return DVConstraint.CreateNumericConstraint(1, operatorType, formula1, formula2);
		}

		// Token: 0x06000722 RID: 1826 RVA: 0x00018FC5 File Offset: 0x000171C5
		public IDataValidationConstraint CreateDecimalConstraint(int operatorType, string formula1, string formula2)
		{
			return DVConstraint.CreateNumericConstraint(2, operatorType, formula1, formula2);
		}

		// Token: 0x06000723 RID: 1827 RVA: 0x00018FD0 File Offset: 0x000171D0
		public IDataValidationConstraint CreateTextLengthConstraint(int operatorType, string formula1, string formula2)
		{
			return DVConstraint.CreateNumericConstraint(6, operatorType, formula1, formula2);
		}

		// Token: 0x06000724 RID: 1828 RVA: 0x00018FDB File Offset: 0x000171DB
		public IDataValidationConstraint CreateTimeConstraint(int operatorType, string formula1, string formula2)
		{
			return DVConstraint.CreateTimeConstraint(operatorType, formula1, formula2);
		}

		// Token: 0x06000725 RID: 1829 RVA: 0x00018FE5 File Offset: 0x000171E5
		public IDataValidationConstraint CreateCustomConstraint(string formula)
		{
			return DVConstraint.CreateCustomFormulaConstraint(formula);
		}

		// Token: 0x06000726 RID: 1830 RVA: 0x00018FED File Offset: 0x000171ED
		public IDataValidation CreateValidation(IDataValidationConstraint constraint, CellRangeAddressList cellRangeAddressList)
		{
			return new HSSFDataValidation(cellRangeAddressList, constraint);
		}

		// Token: 0x040004B3 RID: 1203
		private HSSFSheet sheet;
	}
}
