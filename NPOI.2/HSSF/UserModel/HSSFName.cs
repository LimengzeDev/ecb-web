using System;
using System.Text;
using NPOI.HSSF.Model;
using NPOI.HSSF.Record;
using NPOI.HSSF.Record.Formula;
using NPOI.SS.Formula;
using NPOI.SS.UserModel;

namespace NPOI.HSSF.UserModel
{
	// Token: 0x02000198 RID: 408
	public class HSSFName : Name, IDisposable
	{
		// Token: 0x06000FA2 RID: 4002 RVA: 0x00029D05 File Offset: 0x00027F05
		public HSSFName(HSSFWorkbook book, NameRecord name)
		{
			this.book = book;
			this._definedNameRec = name;
		}

		// Token: 0x06000FA3 RID: 4003 RVA: 0x00029D1B File Offset: 0x00027F1B
		public void Dispose()
		{
		}

		// Token: 0x170004A9 RID: 1193
		// (get) Token: 0x06000FA4 RID: 4004 RVA: 0x00029D20 File Offset: 0x00027F20
		public string SheetName
		{
			get
			{
				int externSheetNumber = this._definedNameRec.ExternSheetNumber;
				return this.book.Workbook.FindSheetNameFromExternSheet(externSheetNumber);
			}
		}

		// Token: 0x170004AA RID: 1194
		// (get) Token: 0x06000FA5 RID: 4005 RVA: 0x00029D4C File Offset: 0x00027F4C
		// (set) Token: 0x06000FA6 RID: 4006 RVA: 0x00029D68 File Offset: 0x00027F68
		public string NameName
		{
			get
			{
				return this._definedNameRec.NameText;
			}
			set
			{
				this._definedNameRec.NameText = value;
				InternalWorkbook workbook = this.book.Workbook;
				for (int i = workbook.NumNames - 1; i >= 0; i--)
				{
					NameRecord nameRecord = workbook.GetNameRecord(i);
					if (nameRecord != this._definedNameRec && nameRecord.NameText.Equals(this.NameName, StringComparison.InvariantCultureIgnoreCase))
					{
						throw new ArgumentException("The workbook already Contains this name (case-insensitive)");
					}
				}
			}
		}

		// Token: 0x170004AB RID: 1195
		// (get) Token: 0x06000FA7 RID: 4007 RVA: 0x00029DD0 File Offset: 0x00027FD0
		// (set) Token: 0x06000FA8 RID: 4008 RVA: 0x00029E18 File Offset: 0x00028018
		public string RefersToFormula
		{
			get
			{
				if (this._definedNameRec.IsFunctionName)
				{
					throw new InvalidOperationException("Only applicable to named ranges");
				}
				Ptg[] nameDefinition = this._definedNameRec.NameDefinition;
				if (nameDefinition.Length < 1)
				{
					return null;
				}
				return HSSFFormulaParser.ToFormulaString(this.book, nameDefinition);
			}
			set
			{
				Ptg[] nameDefinition = HSSFFormulaParser.Parse(value, this.book, FormulaType.NAMEDRANGE, this.SheetIndex);
				this._definedNameRec.NameDefinition = nameDefinition;
			}
		}

		// Token: 0x170004AC RID: 1196
		// (get) Token: 0x06000FA9 RID: 4009 RVA: 0x00029E45 File Offset: 0x00028045
		// (set) Token: 0x06000FAA RID: 4010 RVA: 0x00029E54 File Offset: 0x00028054
		public int SheetIndex
		{
			get
			{
				return this._definedNameRec.SheetNumber - 1;
			}
			set
			{
				int num = this.book.NumberOfSheets - 1;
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
				this._definedNameRec.SheetNumber = value + 1;
			}
		}

		// Token: 0x170004AD RID: 1197
		// (get) Token: 0x06000FAB RID: 4011 RVA: 0x00029ED4 File Offset: 0x000280D4
		// (set) Token: 0x06000FAC RID: 4012 RVA: 0x00029EE1 File Offset: 0x000280E1
		public string Comment
		{
			get
			{
				return this._definedNameRec.DescriptionText;
			}
			set
			{
				this._definedNameRec.DescriptionText = value;
			}
		}

		// Token: 0x170004AE RID: 1198
		// (get) Token: 0x06000FAD RID: 4013 RVA: 0x00029EF0 File Offset: 0x000280F0
		public bool IsDeleted
		{
			get
			{
				Ptg[] nameDefinition = this._definedNameRec.NameDefinition;
				return Ptg.DoesFormulaReferToDeletedCell(nameDefinition);
			}
		}

		// Token: 0x170004AF RID: 1199
		// (get) Token: 0x06000FAE RID: 4014 RVA: 0x00029F0F File Offset: 0x0002810F
		// (set) Token: 0x06000FAF RID: 4015 RVA: 0x00029F1C File Offset: 0x0002811C
		public bool IsFunctionName
		{
			get
			{
				return this._definedNameRec.IsFunctionName;
			}
			set
			{
				this._definedNameRec.IsFunctionName = value;
			}
		}

		// Token: 0x06000FB0 RID: 4016 RVA: 0x00029F2C File Offset: 0x0002812C
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder(64);
			stringBuilder.Append(base.GetType().Name).Append(" [");
			stringBuilder.Append(this._definedNameRec.NameText);
			stringBuilder.Append("]");
			return stringBuilder.ToString();
		}

		// Token: 0x040006C5 RID: 1733
		private HSSFWorkbook book;

		// Token: 0x040006C6 RID: 1734
		private NameRecord _definedNameRec;
	}
}
