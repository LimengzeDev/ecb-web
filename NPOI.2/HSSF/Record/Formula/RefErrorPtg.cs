using System;
using System.Text;
using NPOI.Util;
using NPOI.Util.IO;

namespace NPOI.HSSF.Record.Formula
{
	// Token: 0x020002F7 RID: 759
	public class RefErrorPtg : OperandPtg
	{
		// Token: 0x06001C28 RID: 7208 RVA: 0x0005046B File Offset: 0x0004E66B
		public RefErrorPtg()
		{
			this.field_1_reserved = 0;
		}

		// Token: 0x06001C29 RID: 7209 RVA: 0x0005047A File Offset: 0x0004E67A
		public RefErrorPtg(LittleEndianInput in1)
		{
			this.field_1_reserved = in1.ReadInt();
		}

		// Token: 0x06001C2A RID: 7210 RVA: 0x00050490 File Offset: 0x0004E690
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder("[RefError]\n");
			stringBuilder.Append("reserved = ").Append(this.Reserved).Append("\n");
			return stringBuilder.ToString();
		}

		// Token: 0x06001C2B RID: 7211 RVA: 0x000504CF File Offset: 0x0004E6CF
		public override void Write(LittleEndianOutput out1)
		{
			out1.WriteByte((int)(42 + base.PtgClass));
			out1.WriteInt(this.field_1_reserved);
		}

		// Token: 0x06001C2C RID: 7212 RVA: 0x000504EC File Offset: 0x0004E6EC
		public override void WriteBytes(byte[] array, int offset)
		{
			array[offset] = 42 + base.PtgClass;
			LittleEndian.PutInt(array, offset + 1, this.field_1_reserved);
		}

		// Token: 0x1700080D RID: 2061
		// (get) Token: 0x06001C2D RID: 7213 RVA: 0x0005050A File Offset: 0x0004E70A
		// (set) Token: 0x06001C2E RID: 7214 RVA: 0x00050512 File Offset: 0x0004E712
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

		// Token: 0x1700080E RID: 2062
		// (get) Token: 0x06001C2F RID: 7215 RVA: 0x0005051B File Offset: 0x0004E71B
		public override int Size
		{
			get
			{
				return RefErrorPtg.SIZE;
			}
		}

		// Token: 0x06001C30 RID: 7216 RVA: 0x00050522 File Offset: 0x0004E722
		public override string ToFormulaString()
		{
			return "#REF!";
		}

		// Token: 0x1700080F RID: 2063
		// (get) Token: 0x06001C31 RID: 7217 RVA: 0x00050529 File Offset: 0x0004E729
		public override byte DefaultOperandClass
		{
			get
			{
				return 0;
			}
		}

		// Token: 0x04000D5C RID: 3420
		public const byte sid = 42;

		// Token: 0x04000D5D RID: 3421
		private static int SIZE = 5;

		// Token: 0x04000D5E RID: 3422
		private int field_1_reserved;
	}
}
