using System;
using NPOI.HSSF.UserModel;
using NPOI.Util;
using NPOI.Util.IO;

namespace NPOI.HSSF.Record.Formula
{
	// Token: 0x020001B0 RID: 432
	public class AreaErrPtg : OperandPtg
	{
		// Token: 0x06001085 RID: 4229 RVA: 0x0002C02E File Offset: 0x0002A22E
		public AreaErrPtg(LittleEndianInput in1)
		{
			this.unused1 = in1.ReadInt();
			this.unused2 = in1.ReadInt();
		}

		// Token: 0x06001086 RID: 4230 RVA: 0x0002C04E File Offset: 0x0002A24E
		public AreaErrPtg()
		{
			this.unused1 = 0;
			this.unused2 = 0;
		}

		// Token: 0x06001087 RID: 4231 RVA: 0x0002C064 File Offset: 0x0002A264
		public override void Write(LittleEndianOutput out1)
		{
			out1.WriteByte((int)(43 + base.PtgClass));
			out1.WriteInt(this.unused1);
			out1.WriteInt(this.unused2);
		}

		// Token: 0x06001088 RID: 4232 RVA: 0x0002C08D File Offset: 0x0002A28D
		public override void WriteBytes(byte[] array, int offset)
		{
			LittleEndian.PutByte(array, offset, (int)(43 + base.PtgClass));
			LittleEndian.PutInt(array, offset + 1, this.unused1);
			LittleEndian.PutInt(array, offset + 5, this.unused2);
		}

		// Token: 0x06001089 RID: 4233 RVA: 0x0002C0BD File Offset: 0x0002A2BD
		public override string ToFormulaString()
		{
			return HSSFErrorConstants.GetText(23);
		}

		// Token: 0x17000501 RID: 1281
		// (get) Token: 0x0600108A RID: 4234 RVA: 0x0002C0C6 File Offset: 0x0002A2C6
		public override byte DefaultOperandClass
		{
			get
			{
				return 0;
			}
		}

		// Token: 0x17000502 RID: 1282
		// (get) Token: 0x0600108B RID: 4235 RVA: 0x0002C0C9 File Offset: 0x0002A2C9
		public override int Size
		{
			get
			{
				return 9;
			}
		}

		// Token: 0x0400072E RID: 1838
		public const byte sid = 43;

		// Token: 0x0400072F RID: 1839
		private int unused1;

		// Token: 0x04000730 RID: 1840
		private int unused2;
	}
}
