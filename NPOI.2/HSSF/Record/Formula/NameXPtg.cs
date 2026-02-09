using System;
using NPOI.SS.Formula;
using NPOI.Util;
using NPOI.Util.IO;

namespace NPOI.HSSF.Record.Formula
{
	// Token: 0x020003C7 RID: 967
	public class NameXPtg : OperandPtg, WorkbookDependentFormula
	{
		// Token: 0x06002317 RID: 8983 RVA: 0x00067B85 File Offset: 0x00065D85
		private NameXPtg(int sheetRefIndex, int nameNumber, int reserved)
		{
			this._sheetRefIndex = sheetRefIndex;
			this._nameNumber = nameNumber;
			this._reserved = reserved;
		}

		// Token: 0x06002318 RID: 8984 RVA: 0x00067BA2 File Offset: 0x00065DA2
		public NameXPtg(int sheetRefIndex, int nameIndex) : this(sheetRefIndex, nameIndex + 1, 0)
		{
		}

		// Token: 0x06002319 RID: 8985 RVA: 0x00067BAF File Offset: 0x00065DAF
		public NameXPtg(LittleEndianInput in1) : this(in1.ReadUShort(), in1.ReadUShort(), in1.ReadUShort())
		{
		}

		// Token: 0x0600231A RID: 8986 RVA: 0x00067BC9 File Offset: 0x00065DC9
		public override void Write(LittleEndianOutput out1)
		{
			out1.WriteByte((int)(57 + base.PtgClass));
			out1.WriteShort(this._sheetRefIndex);
			out1.WriteShort(this._nameNumber);
			out1.WriteShort(this._reserved);
		}

		// Token: 0x0600231B RID: 8987 RVA: 0x00067BFE File Offset: 0x00065DFE
		public override void WriteBytes(byte[] array, int offset)
		{
			LittleEndian.PutByte(array, offset, (int)(57 + base.PtgClass));
			LittleEndian.PutUShort(array, offset + 1, this._sheetRefIndex);
			LittleEndian.PutUShort(array, offset + 3, this._nameNumber);
			LittleEndian.PutUShort(array, offset + 5, this._reserved);
		}

		// Token: 0x170009BC RID: 2492
		// (get) Token: 0x0600231C RID: 8988 RVA: 0x00067C3D File Offset: 0x00065E3D
		public override int Size
		{
			get
			{
				return NameXPtg.SIZE;
			}
		}

		// Token: 0x0600231D RID: 8989 RVA: 0x00067C44 File Offset: 0x00065E44
		public string ToFormulaString(FormulaRenderingWorkbook book)
		{
			return book.ResolveNameXText(this);
		}

		// Token: 0x0600231E RID: 8990 RVA: 0x00067C4D File Offset: 0x00065E4D
		public override string ToFormulaString()
		{
			throw new NotImplementedException("3D references need a workbook to determine formula text");
		}

		// Token: 0x170009BD RID: 2493
		// (get) Token: 0x0600231F RID: 8991 RVA: 0x00067C59 File Offset: 0x00065E59
		public override byte DefaultOperandClass
		{
			get
			{
				return 32;
			}
		}

		// Token: 0x170009BE RID: 2494
		// (get) Token: 0x06002320 RID: 8992 RVA: 0x00067C5D File Offset: 0x00065E5D
		public int SheetRefIndex
		{
			get
			{
				return this._sheetRefIndex;
			}
		}

		// Token: 0x170009BF RID: 2495
		// (get) Token: 0x06002321 RID: 8993 RVA: 0x00067C65 File Offset: 0x00065E65
		public int NameIndex
		{
			get
			{
				return this._nameNumber - 1;
			}
		}

		// Token: 0x0400108A RID: 4234
		public const short sid = 57;

		// Token: 0x0400108B RID: 4235
		private static int SIZE = 7;

		// Token: 0x0400108C RID: 4236
		private int _sheetRefIndex;

		// Token: 0x0400108D RID: 4237
		private int _nameNumber;

		// Token: 0x0400108E RID: 4238
		private int _reserved;
	}
}
