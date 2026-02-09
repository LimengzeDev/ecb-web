using System;
using System.Collections.Generic;
using System.Text;
using NPOI.OpenXmlFormats.Spreadsheet;
using NPOI.SS.UserModel;
using NPOI.SS.Util;

namespace NPOI.XSSF.UserModel
{
	// Token: 0x02000055 RID: 85
	public class XSSFDataValidation : IDataValidation
	{
		// Token: 0x06000500 RID: 1280 RVA: 0x00015A98 File Offset: 0x00013C98
		static XSSFDataValidation()
		{
			XSSFDataValidation.errorStyleMappings[2] = ST_DataValidationErrorStyle.information;
			XSSFDataValidation.errorStyleMappings[0] = ST_DataValidationErrorStyle.stop;
			XSSFDataValidation.errorStyleMappings[1] = ST_DataValidationErrorStyle.warning;
			XSSFDataValidation.operatorTypeMappings[0] = ST_DataValidationOperator.between;
			XSSFDataValidation.operatorTypeMappings[1] = ST_DataValidationOperator.notBetween;
			XSSFDataValidation.operatorTypeMappings[2] = ST_DataValidationOperator.equal;
			XSSFDataValidation.operatorTypeMappings[3] = ST_DataValidationOperator.notEqual;
			XSSFDataValidation.operatorTypeMappings[4] = ST_DataValidationOperator.greaterThan;
			XSSFDataValidation.operatorTypeMappings[6] = ST_DataValidationOperator.greaterThanOrEqual;
			XSSFDataValidation.operatorTypeMappings[5] = ST_DataValidationOperator.lessThan;
			XSSFDataValidation.operatorTypeMappings[7] = ST_DataValidationOperator.lessThanOrEqual;
			foreach (KeyValuePair<int, ST_DataValidationOperator> keyValuePair in XSSFDataValidation.operatorTypeMappings)
			{
				XSSFDataValidation.operatorTypeReverseMappings[keyValuePair.Value] = keyValuePair.Key;
			}
			XSSFDataValidation.validationTypeMappings[7] = ST_DataValidationType.custom;
			XSSFDataValidation.validationTypeMappings[4] = ST_DataValidationType.date;
			XSSFDataValidation.validationTypeMappings[2] = ST_DataValidationType.@decimal;
			XSSFDataValidation.validationTypeMappings[3] = ST_DataValidationType.list;
			XSSFDataValidation.validationTypeMappings[0] = ST_DataValidationType.none;
			XSSFDataValidation.validationTypeMappings[6] = ST_DataValidationType.textLength;
			XSSFDataValidation.validationTypeMappings[5] = ST_DataValidationType.time;
			XSSFDataValidation.validationTypeMappings[1] = ST_DataValidationType.whole;
			foreach (KeyValuePair<int, ST_DataValidationType> keyValuePair2 in XSSFDataValidation.validationTypeMappings)
			{
				XSSFDataValidation.validationTypeReverseMappings[keyValuePair2.Value] = keyValuePair2.Key;
			}
		}

		// Token: 0x06000501 RID: 1281 RVA: 0x00015C64 File Offset: 0x00013E64
		public XSSFDataValidation(CellRangeAddressList regions, CT_DataValidation ctDataValidation) : this(XSSFDataValidation.GetConstraint(ctDataValidation), regions, ctDataValidation)
		{
		}

		// Token: 0x06000502 RID: 1282 RVA: 0x00015C74 File Offset: 0x00013E74
		public XSSFDataValidation(XSSFDataValidationConstraint constraint, CellRangeAddressList regions, CT_DataValidation ctDataValidation)
		{
			this.validationConstraint = constraint;
			this.ctDdataValidation = ctDataValidation;
			this.regions = regions;
		}

		// Token: 0x06000503 RID: 1283 RVA: 0x00015C91 File Offset: 0x00013E91
		internal CT_DataValidation GetCTDataValidation()
		{
			return this.ctDdataValidation;
		}

		// Token: 0x06000504 RID: 1284 RVA: 0x00015C99 File Offset: 0x00013E99
		public void CreateErrorBox(string title, string text)
		{
			this.ctDdataValidation.errorTitle = title;
			this.ctDdataValidation.error = text;
		}

		// Token: 0x06000505 RID: 1285 RVA: 0x00015CB3 File Offset: 0x00013EB3
		public void CreatePromptBox(string title, string text)
		{
			this.ctDdataValidation.promptTitle = title;
			this.ctDdataValidation.prompt = text;
		}

		// Token: 0x17000124 RID: 292
		// (get) Token: 0x06000506 RID: 1286 RVA: 0x00015CCD File Offset: 0x00013ECD
		// (set) Token: 0x06000507 RID: 1287 RVA: 0x00015CDA File Offset: 0x00013EDA
		public bool EmptyCellAllowed
		{
			get
			{
				return this.ctDdataValidation.allowBlank;
			}
			set
			{
				this.ctDdataValidation.allowBlank = value;
			}
		}

		// Token: 0x17000125 RID: 293
		// (get) Token: 0x06000508 RID: 1288 RVA: 0x00015CE8 File Offset: 0x00013EE8
		public string ErrorBoxText
		{
			get
			{
				return this.ctDdataValidation.error;
			}
		}

		// Token: 0x17000126 RID: 294
		// (get) Token: 0x06000509 RID: 1289 RVA: 0x00015CF5 File Offset: 0x00013EF5
		public string ErrorBoxTitle
		{
			get
			{
				return this.ctDdataValidation.errorTitle;
			}
		}

		// Token: 0x17000127 RID: 295
		// (get) Token: 0x0600050A RID: 1290 RVA: 0x00015D02 File Offset: 0x00013F02
		// (set) Token: 0x0600050B RID: 1291 RVA: 0x00015D0F File Offset: 0x00013F0F
		public int ErrorStyle
		{
			get
			{
				return (int)this.ctDdataValidation.errorStyle;
			}
			set
			{
				this.ctDdataValidation.errorStyle = XSSFDataValidation.errorStyleMappings[value];
			}
		}

		// Token: 0x17000128 RID: 296
		// (get) Token: 0x0600050C RID: 1292 RVA: 0x00015D27 File Offset: 0x00013F27
		public string PromptBoxText
		{
			get
			{
				return this.ctDdataValidation.prompt;
			}
		}

		// Token: 0x17000129 RID: 297
		// (get) Token: 0x0600050D RID: 1293 RVA: 0x00015D34 File Offset: 0x00013F34
		public string PromptBoxTitle
		{
			get
			{
				return this.ctDdataValidation.promptTitle;
			}
		}

		// Token: 0x1700012A RID: 298
		// (get) Token: 0x0600050E RID: 1294 RVA: 0x00015D41 File Offset: 0x00013F41
		// (set) Token: 0x0600050F RID: 1295 RVA: 0x00015D4E File Offset: 0x00013F4E
		public bool ShowErrorBox
		{
			get
			{
				return this.ctDdataValidation.showErrorMessage;
			}
			set
			{
				this.ctDdataValidation.showErrorMessage = value;
			}
		}

		// Token: 0x1700012B RID: 299
		// (get) Token: 0x06000510 RID: 1296 RVA: 0x00015D5C File Offset: 0x00013F5C
		// (set) Token: 0x06000511 RID: 1297 RVA: 0x00015D69 File Offset: 0x00013F69
		public bool ShowPromptBox
		{
			get
			{
				return this.ctDdataValidation.showInputMessage;
			}
			set
			{
				this.ctDdataValidation.showInputMessage = value;
			}
		}

		// Token: 0x1700012C RID: 300
		// (get) Token: 0x06000512 RID: 1298 RVA: 0x00015D77 File Offset: 0x00013F77
		// (set) Token: 0x06000513 RID: 1299 RVA: 0x00015D87 File Offset: 0x00013F87
		public bool SuppressDropDownArrow
		{
			get
			{
				return !this.ctDdataValidation.showDropDown;
			}
			set
			{
				if (this.validationConstraint.GetValidationType() == 3)
				{
					this.ctDdataValidation.showDropDown = !value;
				}
			}
		}

		// Token: 0x1700012D RID: 301
		// (get) Token: 0x06000514 RID: 1300 RVA: 0x00015DA6 File Offset: 0x00013FA6
		public IDataValidationConstraint ValidationConstraint
		{
			get
			{
				return this.validationConstraint;
			}
		}

		// Token: 0x1700012E RID: 302
		// (get) Token: 0x06000515 RID: 1301 RVA: 0x00015DAE File Offset: 0x00013FAE
		public CellRangeAddressList Regions
		{
			get
			{
				return this.regions;
			}
		}

		// Token: 0x06000516 RID: 1302 RVA: 0x00015DB8 File Offset: 0x00013FB8
		public string PrettyPrint()
		{
			StringBuilder stringBuilder = new StringBuilder();
			foreach (CellRangeAddress cellRangeAddress in this.regions.CellRangeAddresses)
			{
				stringBuilder.Append(cellRangeAddress.FormatAsString());
			}
			stringBuilder.Append(" => ");
			stringBuilder.Append(this.validationConstraint.PrettyPrint());
			return stringBuilder.ToString();
		}

		// Token: 0x06000517 RID: 1303 RVA: 0x00015E1C File Offset: 0x0001401C
		private static XSSFDataValidationConstraint GetConstraint(CT_DataValidation ctDataValidation)
		{
			string formula = ctDataValidation.formula1;
			string formula2 = ctDataValidation.formula2;
			ST_DataValidationOperator @operator = ctDataValidation.@operator;
			ST_DataValidationType type = ctDataValidation.type;
			int validationType = XSSFDataValidation.validationTypeReverseMappings[type];
			int operator2 = XSSFDataValidation.operatorTypeReverseMappings[@operator];
			return new XSSFDataValidationConstraint(validationType, operator2, formula, formula2);
		}

		// Token: 0x0400013F RID: 319
		private CT_DataValidation ctDdataValidation;

		// Token: 0x04000140 RID: 320
		private XSSFDataValidationConstraint validationConstraint;

		// Token: 0x04000141 RID: 321
		private CellRangeAddressList regions;

		// Token: 0x04000142 RID: 322
		internal static Dictionary<int, ST_DataValidationOperator> operatorTypeMappings = new Dictionary<int, ST_DataValidationOperator>();

		// Token: 0x04000143 RID: 323
		internal static Dictionary<ST_DataValidationOperator, int> operatorTypeReverseMappings = new Dictionary<ST_DataValidationOperator, int>();

		// Token: 0x04000144 RID: 324
		internal static Dictionary<int, ST_DataValidationType> validationTypeMappings = new Dictionary<int, ST_DataValidationType>();

		// Token: 0x04000145 RID: 325
		internal static Dictionary<ST_DataValidationType, int> validationTypeReverseMappings = new Dictionary<ST_DataValidationType, int>();

		// Token: 0x04000146 RID: 326
		internal static Dictionary<int, ST_DataValidationErrorStyle> errorStyleMappings = new Dictionary<int, ST_DataValidationErrorStyle>();
	}
}
