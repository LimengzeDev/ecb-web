using System;
using System.Text;
using NPOI.Util;

namespace NPOI.SS.Formula.PTG
{
	// Token: 0x020004F7 RID: 1271
	public class MemAreaPtg : OperandPtg
	{
		// Token: 0x06002BE5 RID: 11237 RVA: 0x0008D799 File Offset: 0x0008B999
		public MemAreaPtg(int subexLen)
		{
			this.field_1_reserved = 0;
			this.field_2_subex_len = subexLen;
		}

		// Token: 0x06002BE6 RID: 11238 RVA: 0x0008D7AF File Offset: 0x0008B9AF
		public MemAreaPtg(ILittleEndianInput in1)
		{
			this.field_1_reserved = in1.ReadInt();
			this.field_2_subex_len = (int)in1.ReadShort();
		}

		// Token: 0x17000C43 RID: 3139
		// (get) Token: 0x06002BE7 RID: 11239 RVA: 0x0008D7CF File Offset: 0x0008B9CF
		// (set) Token: 0x06002BE8 RID: 11240 RVA: 0x0008D7D7 File Offset: 0x0008B9D7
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

		// Token: 0x17000C44 RID: 3140
		// (get) Token: 0x06002BE9 RID: 11241 RVA: 0x0008D7E0 File Offset: 0x0008B9E0
		// (set) Token: 0x06002BEA RID: 11242 RVA: 0x0008D7E8 File Offset: 0x0008B9E8
		public int LenRefSubexpression
		{
			get
			{
				return this.field_2_subex_len;
			}
			set
			{
				this.field_2_subex_len = value;
			}
		}

		// Token: 0x06002BEB RID: 11243 RVA: 0x0008D7F1 File Offset: 0x0008B9F1
		public override void Write(ILittleEndianOutput out1)
		{
			out1.WriteByte((int)(38 + base.PtgClass));
			out1.WriteInt(this.field_1_reserved);
			out1.WriteShort(this.field_2_subex_len);
		}

		// Token: 0x17000C45 RID: 3141
		// (get) Token: 0x06002BEC RID: 11244 RVA: 0x0008D81A File Offset: 0x0008BA1A
		public override int Size
		{
			get
			{
				return 7;
			}
		}

		// Token: 0x06002BED RID: 11245 RVA: 0x0008D81D File Offset: 0x0008BA1D
		public override string ToFormulaString()
		{
			return "";
		}

		// Token: 0x17000C46 RID: 3142
		// (get) Token: 0x06002BEE RID: 11246 RVA: 0x0008D824 File Offset: 0x0008BA24
		public override byte DefaultOperandClass
		{
			get
			{
				return 32;
			}
		}

		// Token: 0x06002BEF RID: 11247 RVA: 0x0008D828 File Offset: 0x0008BA28
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder(64);
			stringBuilder.Append(base.GetType().Name).Append(" [len=");
			stringBuilder.Append(this.field_2_subex_len);
			stringBuilder.Append("]");
			return stringBuilder.ToString();
		}

		// Token: 0x04001483 RID: 5251
		public const short sid = 38;

		// Token: 0x04001484 RID: 5252
		private const int SIZE = 7;

		// Token: 0x04001485 RID: 5253
		private int field_1_reserved;

		// Token: 0x04001486 RID: 5254
		private int field_2_subex_len;
	}
}
