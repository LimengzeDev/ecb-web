using System;
using NPOI.SS.Util;

namespace NPOI.SS.UserModel
{
	// Token: 0x02000113 RID: 275
	public interface IDataValidationHelper
	{
		// Token: 0x06000712 RID: 1810
		IDataValidationConstraint CreateFormulaListConstraint(string listFormula);

		// Token: 0x06000713 RID: 1811
		IDataValidationConstraint CreateExplicitListConstraint(string[] listOfValues);

		// Token: 0x06000714 RID: 1812
		IDataValidationConstraint CreateNumericConstraint(int validationType, int operatorType, string formula1, string formula2);

		// Token: 0x06000715 RID: 1813
		IDataValidationConstraint CreateTextLengthConstraint(int operatorType, string formula1, string formula2);

		// Token: 0x06000716 RID: 1814
		IDataValidationConstraint CreateDecimalConstraint(int operatorType, string formula1, string formula2);

		// Token: 0x06000717 RID: 1815
		IDataValidationConstraint CreateintConstraint(int operatorType, string formula1, string formula2);

		// Token: 0x06000718 RID: 1816
		IDataValidationConstraint CreateDateConstraint(int operatorType, string formula1, string formula2, string dateFormat);

		// Token: 0x06000719 RID: 1817
		IDataValidationConstraint CreateTimeConstraint(int operatorType, string formula1, string formula2);

		// Token: 0x0600071A RID: 1818
		IDataValidationConstraint CreateCustomConstraint(string formula);

		// Token: 0x0600071B RID: 1819
		IDataValidation CreateValidation(IDataValidationConstraint constraint, CellRangeAddressList cellRangeAddressList);
	}
}
