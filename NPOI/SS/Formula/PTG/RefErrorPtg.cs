using System;
using System.Text;
using NPOI.Util;

namespace NPOI.SS.Formula.PTG
{
	// Token: 0x02000506 RID: 1286
	public class RefErrorPtg : OperandPtg
	{
		// Token: 0x06002C50 RID: 11344 RVA: 0x0008DF86 File Offset: 0x0008C186
		public RefErrorPtg()
		{
			this.field_1_reserved = 0;
		}

		// Token: 0x06002C51 RID: 11345 RVA: 0x0008DF95 File Offset: 0x0008C195
		public RefErrorPtg(ILittleEndianInput in1)
		{
			this.field_1_reserved = in1.ReadInt();
		}

		// Token: 0x06002C52 RID: 11346 RVA: 0x0008DFAC File Offset: 0x0008C1AC
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder("[RefError]\n");
			stringBuilder.Append("reserved = ").Append(this.Reserved).Append("\n");
			return stringBuilder.ToString();
		}

		// Token: 0x06002C53 RID: 11347 RVA: 0x0008DFEB File Offset: 0x0008C1EB
		public override void Write(ILittleEndianOutput out1)
		{
			out1.WriteByte((int)(42 + base.PtgClass));
			out1.WriteInt(this.field_1_reserved);
		}

		// Token: 0x17000C66 RID: 3174
		// (get) Token: 0x06002C54 RID: 11348 RVA: 0x0008E008 File Offset: 0x0008C208
		// (set) Token: 0x06002C55 RID: 11349 RVA: 0x0008E010 File Offset: 0x0008C210
		public int Reserved
		{
			get
			{
				return this.field_1_reserved;
			}
			set
			{
				this.field_1_reserved = value;
			}
		}

		// Token: 0x17000C67 RID: 3175
		// (get) Token: 0x06002C56 RID: 11350 RVA: 0x0008E019 File Offset: 0x0008C219
		public override int Size
		{
			get
			{
				return 5;
			}
		}

		// Token: 0x06002C57 RID: 11351 RVA: 0x0008E01C File Offset: 0x0008C21C
		public override string ToFormulaString()
		{
			return "#REF!";
		}

		// Token: 0x17000C68 RID: 3176
		// (get) Token: 0x06002C58 RID: 11352 RVA: 0x0008E023 File Offset: 0x0008C223
		public override byte DefaultOperandClass
		{
			get
			{
				return 0;
			}
		}

		// Token: 0x040014B1 RID: 5297
		private const int SIZE = 5;

		// Token: 0x040014B2 RID: 5298
		public const byte sid = 42;

		// Token: 0x040014B3 RID: 5299
		private int field_1_reserved;
	}
}
