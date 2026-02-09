using System;
using System.Text;
using NPOI.OpenXmlFormats.Spreadsheet;
using NPOI.SS.UserModel;
using NPOI.Util;

namespace NPOI.XSSF.UserModel
{
	// Token: 0x02000056 RID: 86
	public class XSSFDataValidationConstraint : IDataValidationConstraint
	{
		// Token: 0x06000518 RID: 1304 RVA: 0x00015E70 File Offset: 0x00014070
		public XSSFDataValidationConstraint(string[] explicitListOfValues)
		{
			if (explicitListOfValues == null || explicitListOfValues.Length == 0)
			{
				throw new ArgumentException("List validation with explicit values must specify at least one value");
			}
			this.validationType = 3;
			this.ExplicitListValues = explicitListOfValues;
			this.Validate();
		}

		// Token: 0x06000519 RID: 1305 RVA: 0x00015EAD File Offset: 0x000140AD
		public XSSFDataValidationConstraint(int validationType, string formula1)
		{
			this.Formula1 = formula1;
			this.validationType = validationType;
			this.Validate();
		}

		// Token: 0x0600051A RID: 1306 RVA: 0x00015ED7 File Offset: 0x000140D7
		public XSSFDataValidationConstraint(int validationType, int operator1, string formula1)
		{
			this.Formula1 = formula1;
			this.validationType = validationType;
			this.operator1 = operator1;
			this.Validate();
		}

		// Token: 0x0600051B RID: 1307 RVA: 0x00015F08 File Offset: 0x00014108
		public XSSFDataValidationConstraint(int validationType, int operator1, string formula1, string formula2)
		{
			this.Formula1 = formula1;
			this.Formula2 = formula2;
			this.validationType = validationType;
			this.operator1 = operator1;
			this.Validate();
			if (3 == validationType)
			{
				this.explicitListOfValues = formula1.Split(new char[]
				{
					','
				});
			}
		}

		// Token: 0x1700012F RID: 303
		// (get) Token: 0x0600051C RID: 1308 RVA: 0x00015F69 File Offset: 0x00014169
		// (set) Token: 0x0600051D RID: 1309 RVA: 0x00015F74 File Offset: 0x00014174
		public string[] ExplicitListValues
		{
			get
			{
				return this.explicitListOfValues;
			}
			set
			{
				this.explicitListOfValues = value;
				if (this.explicitListOfValues != null && this.explicitListOfValues.Length > 0)
				{
					StringBuilder stringBuilder = new StringBuilder("\"");
					for (int i = 0; i < value.Length; i++)
					{
						string value2 = value[i];
						if (stringBuilder.Length > 1)
						{
							stringBuilder.Append(",");
						}
						stringBuilder.Append(value2);
					}
					stringBuilder.Append("\"");
					this.Formula1 = stringBuilder.ToString();
				}
			}
		}

		// Token: 0x17000130 RID: 304
		// (get) Token: 0x0600051E RID: 1310 RVA: 0x00015FED File Offset: 0x000141ED
		// (set) Token: 0x0600051F RID: 1311 RVA: 0x00015FF5 File Offset: 0x000141F5
		public string Formula1
		{
			get
			{
				return this.formula1;
			}
			set
			{
				this.formula1 = this.RemoveLeadingEquals(value);
			}
		}

		// Token: 0x17000131 RID: 305
		// (get) Token: 0x06000520 RID: 1312 RVA: 0x00016004 File Offset: 0x00014204
		// (set) Token: 0x06000521 RID: 1313 RVA: 0x0001600C File Offset: 0x0001420C
		public string Formula2
		{
			get
			{
				return this.formula2;
			}
			set
			{
				this.formula2 = this.RemoveLeadingEquals(value);
			}
		}

		// Token: 0x17000132 RID: 306
		// (get) Token: 0x06000522 RID: 1314 RVA: 0x0001601B File Offset: 0x0001421B
		// (set) Token: 0x06000523 RID: 1315 RVA: 0x00016023 File Offset: 0x00014223
		public int Operator
		{
			get
			{
				return this.operator1;
			}
			set
			{
				this.operator1 = value;
			}
		}

		// Token: 0x06000524 RID: 1316 RVA: 0x0001602C File Offset: 0x0001422C
		public int GetValidationType()
		{
			return this.validationType;
		}

		// Token: 0x06000525 RID: 1317 RVA: 0x00016034 File Offset: 0x00014234
		protected string RemoveLeadingEquals(string formula1)
		{
			if (this.IsFormulaEmpty(formula1))
			{
				return formula1;
			}
			if (formula1[0] != '=')
			{
				return formula1;
			}
			return formula1.Substring(1);
		}

		// Token: 0x06000526 RID: 1318 RVA: 0x00016058 File Offset: 0x00014258
		public void Validate()
		{
			if (this.validationType == 0)
			{
				return;
			}
			if (this.validationType == 3)
			{
				if (this.IsFormulaEmpty(this.formula1))
				{
					throw new ArgumentException("A valid formula or a list of values must be specified for list validation.");
				}
			}
			else
			{
				if (this.IsFormulaEmpty(this.formula1))
				{
					throw new ArgumentException("Formula is not specified. Formula is required for all validation types except explicit list validation.");
				}
				if (this.validationType != 7)
				{
					if (this.operator1 == -1)
					{
						throw new ArgumentException("This validation type requires an operator to be specified.");
					}
					if ((this.operator1 == 0 || this.operator1 == 1) && this.IsFormulaEmpty(this.formula2))
					{
						throw new ArgumentException("Between and not between comparisons require two formulae to be specified.");
					}
				}
			}
		}

		// Token: 0x06000527 RID: 1319 RVA: 0x000160F0 File Offset: 0x000142F0
		protected bool IsFormulaEmpty(string formula1)
		{
			return formula1 == null || formula1.Trim().Length == 0;
		}

		// Token: 0x06000528 RID: 1320 RVA: 0x00016108 File Offset: 0x00014308
		public string PrettyPrint()
		{
			StringBuilder stringBuilder = new StringBuilder();
			ST_DataValidationType st_DataValidationType = XSSFDataValidation.validationTypeMappings[this.validationType];
			Enum value = XSSFDataValidation.operatorTypeMappings[this.operator1];
			stringBuilder.Append(st_DataValidationType);
			stringBuilder.Append(' ');
			if (this.validationType != 0)
			{
				if (this.validationType != 3 && this.validationType != 0 && this.validationType != 7)
				{
					stringBuilder.Append(",").Append(value).Append(", ");
				}
				string value2 = "";
				if (this.validationType == 3 && this.explicitListOfValues != null)
				{
					stringBuilder.Append(value2).Append(Arrays.AsList(this.explicitListOfValues)).Append(value2).Append(' ');
				}
				else
				{
					stringBuilder.Append(value2).Append(this.formula1).Append(value2).Append(' ');
				}
				if (this.formula2 != null)
				{
					stringBuilder.Append(value2).Append(this.formula2).Append(value2).Append(' ');
				}
			}
			return stringBuilder.ToString();
		}

		// Token: 0x04000147 RID: 327
		private string formula1;

		// Token: 0x04000148 RID: 328
		private string formula2;

		// Token: 0x04000149 RID: 329
		private int validationType = -1;

		// Token: 0x0400014A RID: 330
		private int operator1 = -1;

		// Token: 0x0400014B RID: 331
		private string[] explicitListOfValues;
	}
}
