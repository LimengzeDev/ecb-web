using System;
using NPOI.OpenXmlFormats.Spreadsheet;
using NPOI.SS.Formula;
using NPOI.SS.Formula.PTG;
using NPOI.SS.UserModel;
using NPOI.SS.Util;

namespace NPOI.XSSF.UserModel
{
	// Token: 0x0200006B RID: 107
	public class XSSFName : IName
	{
		// Token: 0x06000697 RID: 1687 RVA: 0x000193D4 File Offset: 0x000175D4
		public XSSFName(CT_DefinedName name, XSSFWorkbook workbook)
		{
			this._workbook = workbook;
			this._ctName = name;
		}

		// Token: 0x06000698 RID: 1688 RVA: 0x000193EA File Offset: 0x000175EA
		internal CT_DefinedName GetCTName()
		{
			return this._ctName;
		}

		// Token: 0x17000193 RID: 403
		// (get) Token: 0x06000699 RID: 1689 RVA: 0x000193F2 File Offset: 0x000175F2
		// (set) Token: 0x0600069A RID: 1690 RVA: 0x00019400 File Offset: 0x00017600
		public string NameName
		{
			get
			{
				return this._ctName.name;
			}
			set
			{
				XSSFName.validateName(value);
				int sheetIndex = this.SheetIndex;
				for (int i = 0; i < this._workbook.NumberOfNames; i++)
				{
					IName nameAt = this._workbook.GetNameAt(i);
					if (nameAt != this && value.Equals(nameAt.NameName, StringComparison.InvariantCultureIgnoreCase) && sheetIndex == nameAt.SheetIndex)
					{
						string message = "The " + ((sheetIndex == -1) ? "workbook" : "sheet") + " already contains this name: " + value;
						throw new ArgumentException(message);
					}
				}
				this._ctName.name = value;
			}
		}

		// Token: 0x17000194 RID: 404
		// (get) Token: 0x0600069B RID: 1691 RVA: 0x00019490 File Offset: 0x00017690
		// (set) Token: 0x0600069C RID: 1692 RVA: 0x000194B8 File Offset: 0x000176B8
		public string RefersToFormula
		{
			get
			{
				string value = this._ctName.Value;
				if (value == null || value.Length < 1)
				{
					return null;
				}
				return value;
			}
			set
			{
				XSSFEvaluationWorkbook xssfevaluationWorkbook = XSSFEvaluationWorkbook.Create(this._workbook);
				FormulaParser.Parse(value, xssfevaluationWorkbook, FormulaType.NAMEDRANGE, this.SheetIndex);
				this._ctName.Value = value;
			}
		}

		// Token: 0x17000195 RID: 405
		// (get) Token: 0x0600069D RID: 1693 RVA: 0x000194EC File Offset: 0x000176EC
		public bool IsDeleted
		{
			get
			{
				string refersToFormula = this.RefersToFormula;
				if (refersToFormula == null)
				{
					return false;
				}
				XSSFEvaluationWorkbook xssfevaluationWorkbook = XSSFEvaluationWorkbook.Create(this._workbook);
				Ptg[] array = FormulaParser.Parse(refersToFormula, xssfevaluationWorkbook, FormulaType.NAMEDRANGE, this.SheetIndex);
				return Ptg.DoesFormulaReferToDeletedCell(array);
			}
		}

		// Token: 0x17000196 RID: 406
		// (get) Token: 0x0600069E RID: 1694 RVA: 0x00019526 File Offset: 0x00017726
		// (set) Token: 0x0600069F RID: 1695 RVA: 0x00019544 File Offset: 0x00017744
		public int SheetIndex
		{
			get
			{
				if (!this._ctName.IsSetLocalSheetId())
				{
					return -1;
				}
				return (int)this._ctName.localSheetId;
			}
			set
			{
				int num = this._workbook.NumberOfSheets - 1;
				if (value < -1 || value > num)
				{
					throw new ArgumentException(string.Concat(new object[]
					{
						"Sheet index (",
						value,
						") is out of range",
						(num == -1) ? "" : (" (0.." + num + ")")
					}));
				}
				if (value == -1)
				{
					if (this._ctName.IsSetLocalSheetId())
					{
						this._ctName.UnsetLocalSheetId();
						return;
					}
				}
				else
				{
					this._ctName.localSheetId = (uint)value;
					this._ctName.localSheetIdSpecified = true;
				}
			}
		}

		// Token: 0x17000197 RID: 407
		// (get) Token: 0x060006A0 RID: 1696 RVA: 0x000195EB File Offset: 0x000177EB
		// (set) Token: 0x060006A1 RID: 1697 RVA: 0x000195F8 File Offset: 0x000177F8
		public bool Function
		{
			get
			{
				return this._ctName.function;
			}
			set
			{
				this._ctName.function = value;
			}
		}

		// Token: 0x060006A2 RID: 1698 RVA: 0x00019606 File Offset: 0x00017806
		public void SetFunction(bool value)
		{
			this.Function = value;
		}

		// Token: 0x17000198 RID: 408
		// (get) Token: 0x060006A3 RID: 1699 RVA: 0x0001960F File Offset: 0x0001780F
		// (set) Token: 0x060006A4 RID: 1700 RVA: 0x0001961C File Offset: 0x0001781C
		public int FunctionGroupId
		{
			get
			{
				return (int)this._ctName.functionGroupId;
			}
			set
			{
				this._ctName.functionGroupId = (uint)value;
			}
		}

		// Token: 0x17000199 RID: 409
		// (get) Token: 0x060006A5 RID: 1701 RVA: 0x0001962C File Offset: 0x0001782C
		public string SheetName
		{
			get
			{
				if (this._ctName.IsSetLocalSheetId())
				{
					int localSheetId = (int)this._ctName.localSheetId;
					return this._workbook.GetSheetName(localSheetId);
				}
				string refersToFormula = this.RefersToFormula;
				AreaReference areaReference = new AreaReference(refersToFormula);
				return areaReference.FirstCell.SheetName;
			}
		}

		// Token: 0x1700019A RID: 410
		// (get) Token: 0x060006A6 RID: 1702 RVA: 0x00019678 File Offset: 0x00017878
		public bool IsFunctionName
		{
			get
			{
				return this.Function;
			}
		}

		// Token: 0x1700019B RID: 411
		// (get) Token: 0x060006A7 RID: 1703 RVA: 0x00019680 File Offset: 0x00017880
		// (set) Token: 0x060006A8 RID: 1704 RVA: 0x0001968D File Offset: 0x0001788D
		public string Comment
		{
			get
			{
				return this._ctName.comment;
			}
			set
			{
				this._ctName.comment = value;
			}
		}

		// Token: 0x060006A9 RID: 1705 RVA: 0x0001969B File Offset: 0x0001789B
		public override int GetHashCode()
		{
			return this._ctName.ToString().GetHashCode();
		}

		// Token: 0x060006AA RID: 1706 RVA: 0x000196B0 File Offset: 0x000178B0
		public override bool Equals(object o)
		{
			if (o == this)
			{
				return true;
			}
			if (!(o is XSSFName))
			{
				return false;
			}
			XSSFName xssfname = (XSSFName)o;
			return this._ctName.name == xssfname.GetCTName().name && this._ctName.localSheetId == xssfname.GetCTName().localSheetId;
		}

		// Token: 0x060006AB RID: 1707 RVA: 0x0001970C File Offset: 0x0001790C
		private static void validateName(string name)
		{
			if (name.Length == 0)
			{
				throw new ArgumentException("Name cannot be blank");
			}
			char c = name[0];
			if ((c != '_' && !char.IsLetter(c)) || name.IndexOf(' ') != -1)
			{
				throw new ArgumentException("Invalid name: '" + name + "'; Names must begin with a letter or underscore and not contain spaces");
			}
		}

		// Token: 0x0400016E RID: 366
		public static string BUILTIN_PRINT_AREA = "_xlnm.Print_Area";

		// Token: 0x0400016F RID: 367
		public static string BUILTIN_PRINT_TITLE = "_xlnm.Print_Titles";

		// Token: 0x04000170 RID: 368
		public static string BUILTIN_CRITERIA = "_xlnm.Criteria:";

		// Token: 0x04000171 RID: 369
		public static string BUILTIN_EXTRACT = "_xlnm.Extract:";

		// Token: 0x04000172 RID: 370
		public static string BUILTIN_FILTER_DB = "_xlnm._FilterDatabase";

		// Token: 0x04000173 RID: 371
		public static string BUILTIN_CONSOLIDATE_AREA = "_xlnm.Consolidate_Area";

		// Token: 0x04000174 RID: 372
		public static string BUILTIN_DATABASE = "_xlnm.Database";

		// Token: 0x04000175 RID: 373
		public static string BUILTIN_SHEET_TITLE = "_xlnm.Sheet_Title";

		// Token: 0x04000176 RID: 374
		private XSSFWorkbook _workbook;

		// Token: 0x04000177 RID: 375
		private CT_DefinedName _ctName;
	}
}
