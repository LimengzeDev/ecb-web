using System;
using System.Text;
using NPOI.HSSF.Model;
using NPOI.HSSF.Record;
using NPOI.SS.Formula;
using NPOI.SS.Formula.PTG;
using NPOI.SS.UserModel;

namespace NPOI.HSSF.UserModel
{
	// Token: 0x0200036E RID: 878
	public class HSSFName : IName
	{
		// Token: 0x0600227B RID: 8827 RVA: 0x0007241A File Offset: 0x0007061A
		internal HSSFName(HSSFWorkbook book, NameRecord name) : this(book, name, null)
		{
		}

		// Token: 0x0600227C RID: 8828 RVA: 0x00072425 File Offset: 0x00070625
		internal HSSFName(HSSFWorkbook book, NameRecord name, NameCommentRecord comment)
		{
			this.book = book;
			this._definedNameRec = name;
			this._commentRec = comment;
		}

		// Token: 0x17000A61 RID: 2657
		// (get) Token: 0x0600227D RID: 8829 RVA: 0x00072444 File Offset: 0x00070644
		public string SheetName
		{
			get
			{
				int externSheetNumber = this._definedNameRec.ExternSheetNumber;
				return this.book.Workbook.FindSheetFirstNameFromExternSheet(externSheetNumber);
			}
		}

		// Token: 0x17000A62 RID: 2658
		// (get) Token: 0x0600227E RID: 8830 RVA: 0x00072470 File Offset: 0x00070670
		// (set) Token: 0x0600227F RID: 8831 RVA: 0x0007248C File Offset: 0x0007068C
		public string NameName
		{
			get
			{
				return this._definedNameRec.NameText;
			}
			set
			{
				this.ValidateName(value);
				this._definedNameRec.NameText = value;
				InternalWorkbook workbook = this.book.Workbook;
				int sheetNumber = this._definedNameRec.SheetNumber;
				for (int i = workbook.NumNames - 1; i >= 0; i--)
				{
					NameRecord nameRecord = workbook.GetNameRecord(i);
					if (nameRecord != this._definedNameRec && nameRecord.NameText.Equals(this.NameName, StringComparison.OrdinalIgnoreCase) && sheetNumber == nameRecord.SheetNumber)
					{
						string message = "The " + ((sheetNumber == 0) ? "workbook" : "sheet") + " already contains this name: " + value;
						this._definedNameRec.NameText = value + "(2)";
						throw new ArgumentException(message);
					}
				}
				if (this._commentRec != null)
				{
					string nameText = this._commentRec.NameText;
					this._commentRec.NameText = value;
					this.book.Workbook.UpdateNameCommentRecordCache(this._commentRec);
				}
			}
		}

		// Token: 0x06002280 RID: 8832 RVA: 0x0007257C File Offset: 0x0007077C
		private void ValidateName(string name)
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

		// Token: 0x17000A63 RID: 2659
		// (get) Token: 0x06002281 RID: 8833 RVA: 0x000725D4 File Offset: 0x000707D4
		// (set) Token: 0x06002282 RID: 8834 RVA: 0x0007261C File Offset: 0x0007081C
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
				Ptg[] nameDefinition = HSSFFormulaParser.Parse(value, this.book, FormulaType.NamedRange, this.SheetIndex);
				this._definedNameRec.NameDefinition = nameDefinition;
			}
		}

		// Token: 0x17000A64 RID: 2660
		// (get) Token: 0x06002283 RID: 8835 RVA: 0x00072649 File Offset: 0x00070849
		// (set) Token: 0x06002284 RID: 8836 RVA: 0x00072658 File Offset: 0x00070858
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

		// Token: 0x17000A65 RID: 2661
		// (get) Token: 0x06002285 RID: 8837 RVA: 0x000726D8 File Offset: 0x000708D8
		// (set) Token: 0x06002286 RID: 8838 RVA: 0x00072724 File Offset: 0x00070924
		public string Comment
		{
			get
			{
				if (this._commentRec != null && this._commentRec.CommentText != null && this._commentRec.CommentText.Length > 0)
				{
					return this._commentRec.CommentText;
				}
				return this._definedNameRec.DescriptionText;
			}
			set
			{
				this._definedNameRec.DescriptionText = value;
			}
		}

		// Token: 0x06002287 RID: 8839 RVA: 0x00072732 File Offset: 0x00070932
		public void SetNameDefinition(Ptg[] ptgs)
		{
			this._definedNameRec.NameDefinition = ptgs;
		}

		// Token: 0x17000A66 RID: 2662
		// (get) Token: 0x06002288 RID: 8840 RVA: 0x00072740 File Offset: 0x00070940
		public bool IsDeleted
		{
			get
			{
				Ptg[] nameDefinition = this._definedNameRec.NameDefinition;
				return Ptg.DoesFormulaReferToDeletedCell(nameDefinition);
			}
		}

		// Token: 0x17000A67 RID: 2663
		// (get) Token: 0x06002289 RID: 8841 RVA: 0x0007275F File Offset: 0x0007095F
		public bool IsFunctionName
		{
			get
			{
				return this._definedNameRec.IsFunctionName;
			}
		}

		// Token: 0x0600228A RID: 8842 RVA: 0x0007276C File Offset: 0x0007096C
		public void SetFunction(bool value)
		{
			this._definedNameRec.SetFunction(value);
		}

		// Token: 0x0600228B RID: 8843 RVA: 0x0007277C File Offset: 0x0007097C
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder(64);
			stringBuilder.Append(base.GetType().Name).Append(" [");
			stringBuilder.Append(this._definedNameRec.NameText);
			stringBuilder.Append("]");
			return stringBuilder.ToString();
		}

		// Token: 0x040011B7 RID: 4535
		private HSSFWorkbook book;

		// Token: 0x040011B8 RID: 4536
		private NameRecord _definedNameRec;

		// Token: 0x040011B9 RID: 4537
		private NameCommentRecord _commentRec;
	}
}
