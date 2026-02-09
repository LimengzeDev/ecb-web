using System;
using NPOI.OpenXmlFormats.Spreadsheet;
using NPOI.SS.UserModel;
using NPOI.SS.Util;

namespace NPOI.XSSF.UserModel
{
	// Token: 0x02000057 RID: 87
	public class XSSFDataValidationHelper : IDataValidationHelper
	{
		// Token: 0x06000529 RID: 1321 RVA: 0x00016225 File Offset: 0x00014425
		public XSSFDataValidationHelper(XSSFSheet xssfSheet)
		{
			this.xssfSheet = xssfSheet;
		}

		// Token: 0x0600052A RID: 1322 RVA: 0x00016234 File Offset: 0x00014434
		public IDataValidationConstraint CreateDateConstraint(int operatorType, string formula1, string formula2, string dateFormat)
		{
			return new XSSFDataValidationConstraint(4, operatorType, formula1, formula2);
		}

		// Token: 0x0600052B RID: 1323 RVA: 0x0001623F File Offset: 0x0001443F
		public IDataValidationConstraint CreateDecimalConstraint(int operatorType, string formula1, string formula2)
		{
			return new XSSFDataValidationConstraint(2, operatorType, formula1, formula2);
		}

		// Token: 0x0600052C RID: 1324 RVA: 0x0001624A File Offset: 0x0001444A
		public IDataValidationConstraint CreateExplicitListConstraint(string[] listOfValues)
		{
			return new XSSFDataValidationConstraint(listOfValues);
		}

		// Token: 0x0600052D RID: 1325 RVA: 0x00016252 File Offset: 0x00014452
		public IDataValidationConstraint CreateFormulaListConstraint(string listFormula)
		{
			return new XSSFDataValidationConstraint(3, listFormula);
		}

		// Token: 0x0600052E RID: 1326 RVA: 0x0001625B File Offset: 0x0001445B
		public IDataValidationConstraint CreateNumericConstraint(int validationType, int operatorType, string formula1, string formula2)
		{
			if (validationType == 1)
			{
				return this.CreateintConstraint(operatorType, formula1, formula2);
			}
			if (validationType == 2)
			{
				return this.CreateDecimalConstraint(operatorType, formula1, formula2);
			}
			if (validationType == 6)
			{
				return this.CreateTextLengthConstraint(operatorType, formula1, formula2);
			}
			return null;
		}

		// Token: 0x0600052F RID: 1327 RVA: 0x0001628B File Offset: 0x0001448B
		public IDataValidationConstraint CreateintConstraint(int operatorType, string formula1, string formula2)
		{
			return new XSSFDataValidationConstraint(1, operatorType, formula1, formula2);
		}

		// Token: 0x06000530 RID: 1328 RVA: 0x00016296 File Offset: 0x00014496
		public IDataValidationConstraint CreateTextLengthConstraint(int operatorType, string formula1, string formula2)
		{
			return new XSSFDataValidationConstraint(6, operatorType, formula1, formula2);
		}

		// Token: 0x06000531 RID: 1329 RVA: 0x000162A1 File Offset: 0x000144A1
		public IDataValidationConstraint CreateTimeConstraint(int operatorType, string formula1, string formula2)
		{
			return new XSSFDataValidationConstraint(5, operatorType, formula1, formula2);
		}

		// Token: 0x06000532 RID: 1330 RVA: 0x000162AC File Offset: 0x000144AC
		public IDataValidationConstraint CreateCustomConstraint(string formula)
		{
			return new XSSFDataValidationConstraint(7, formula);
		}

		// Token: 0x06000533 RID: 1331 RVA: 0x000162B8 File Offset: 0x000144B8
		public IDataValidation CreateValidation(IDataValidationConstraint constraint, CellRangeAddressList cellRangeAddressList)
		{
			XSSFDataValidationConstraint constraint2 = (XSSFDataValidationConstraint)constraint;
			CT_DataValidation ct_DataValidation = new CT_DataValidation();
			int validationType = constraint.GetValidationType();
			switch (validationType)
			{
			case 0:
				ct_DataValidation.type = ST_DataValidationType.none;
				break;
			case 1:
				ct_DataValidation.type = ST_DataValidationType.whole;
				break;
			case 2:
				ct_DataValidation.type = ST_DataValidationType.@decimal;
				break;
			case 3:
				ct_DataValidation.type = ST_DataValidationType.list;
				ct_DataValidation.formula1 = constraint.Formula1;
				break;
			case 4:
				ct_DataValidation.type = ST_DataValidationType.date;
				break;
			case 5:
				ct_DataValidation.type = ST_DataValidationType.time;
				break;
			case 6:
				ct_DataValidation.type = ST_DataValidationType.textLength;
				break;
			case 7:
				ct_DataValidation.type = ST_DataValidationType.custom;
				break;
			default:
				ct_DataValidation.type = ST_DataValidationType.none;
				break;
			}
			if (validationType != 0 && validationType != 3)
			{
				ct_DataValidation.@operator = ST_DataValidationOperator.between;
				if (XSSFDataValidation.operatorTypeMappings.ContainsKey(constraint.Operator))
				{
					ct_DataValidation.@operator = XSSFDataValidation.operatorTypeMappings[constraint.Operator];
				}
				if (constraint.Formula1 != null)
				{
					ct_DataValidation.formula1 = constraint.Formula1;
				}
				if (constraint.Formula2 != null)
				{
					ct_DataValidation.formula2 = constraint.Formula2;
				}
			}
			CellRangeAddress[] cellRangeAddresses = cellRangeAddressList.CellRangeAddresses;
			string text = string.Empty;
			foreach (CellRangeAddress cellRangeAddress in cellRangeAddresses)
			{
				if (text.Length == 0)
				{
					text = cellRangeAddress.FormatAsString();
				}
				else
				{
					text = " " + cellRangeAddress.FormatAsString();
				}
			}
			ct_DataValidation.sqref = text;
			ct_DataValidation.allowBlank = true;
			ct_DataValidation.errorStyle = ST_DataValidationErrorStyle.stop;
			return new XSSFDataValidation(constraint2, cellRangeAddressList, ct_DataValidation);
		}

		// Token: 0x0400014C RID: 332
		private XSSFSheet xssfSheet;
	}
}
