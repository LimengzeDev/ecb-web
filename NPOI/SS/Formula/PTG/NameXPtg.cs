using System;
using NPOI.Util;

namespace NPOI.SS.Formula.PTG
{
	// Token: 0x020004FD RID: 1277
	[Serializable]
	public class NameXPtg : OperandPtg, WorkbookDependentFormula
	{
		// Token: 0x06002C0D RID: 11277 RVA: 0x0008DA0C File Offset: 0x0008BC0C
		private NameXPtg(int sheetRefIndex, int nameNumber, int reserved)
		{
			this._sheetRefIndex = sheetRefIndex;
			this._nameNumber = nameNumber;
			this._reserved = reserved;
		}

		// Token: 0x06002C0E RID: 11278 RVA: 0x0008DA29 File Offset: 0x0008BC29
		public NameXPtg(int sheetRefIndex, int nameIndex) : this(sheetRefIndex, nameIndex + 1, 0)
		{
		}

		// Token: 0x06002C0F RID: 11279 RVA: 0x0008DA36 File Offset: 0x0008BC36
		public NameXPtg(ILittleEndianInput in1) : this(in1.ReadUShort(), in1.ReadUShort(), in1.ReadUShort())
		{
		}

		// Token: 0x06002C10 RID: 11280 RVA: 0x0008DA50 File Offset: 0x0008BC50
		public override void Write(ILittleEndianOutput out1)
		{
			out1.WriteByte((int)(57 + base.PtgClass));
			out1.WriteShort(this._sheetRefIndex);
			out1.WriteShort(this._nameNumber);
			out1.WriteShort(this._reserved);
		}

		// Token: 0x17000C51 RID: 3153
		// (get) Token: 0x06002C11 RID: 11281 RVA: 0x0008DA85 File Offset: 0x0008BC85
		public override int Size
		{
			get
			{
				return 7;
			}
		}

		// Token: 0x06002C12 RID: 11282 RVA: 0x0008DA88 File Offset: 0x0008BC88
		public string ToFormulaString(IFormulaRenderingWorkbook book)
		{
			return book.ResolveNameXText(this);
		}

		// Token: 0x06002C13 RID: 11283 RVA: 0x0008DA91 File Offset: 0x0008BC91
		public override string ToFormulaString()
		{
			throw new NotImplementedException("3D references need a workbook to determine formula text");
		}

		// Token: 0x17000C52 RID: 3154
		// (get) Token: 0x06002C14 RID: 11284 RVA: 0x0008DA9D File Offset: 0x0008BC9D
		public override byte DefaultOperandClass
		{
			get
			{
				return 32;
			}
		}

		// Token: 0x17000C53 RID: 3155
		// (get) Token: 0x06002C15 RID: 11285 RVA: 0x0008DAA1 File Offset: 0x0008BCA1
		public int SheetRefIndex
		{
			get
			{
				return this._sheetRefIndex;
			}
		}

		// Token: 0x17000C54 RID: 3156
		// (get) Token: 0x06002C16 RID: 11286 RVA: 0x0008DAA9 File Offset: 0x0008BCA9
		public int NameIndex
		{
			get
			{
				return this._nameNumber - 1;
			}
		}

		// Token: 0x04001495 RID: 5269
		public const short sid = 57;

		// Token: 0x04001496 RID: 5270
		private const int SIZE = 7;

		// Token: 0x04001497 RID: 5271
		private int _sheetRefIndex;

		// Token: 0x04001498 RID: 5272
		private int _nameNumber;

		// Token: 0x04001499 RID: 5273
		private int _reserved;
	}
}
