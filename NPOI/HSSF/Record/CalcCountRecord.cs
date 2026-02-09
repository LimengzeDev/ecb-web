using System;
using System.Text;
using NPOI.Util;

namespace NPOI.HSSF.Record
{
	// Token: 0x020001C1 RID: 449
	public class CalcCountRecord : StandardRecord
	{
		// Token: 0x06000F03 RID: 3843 RVA: 0x00039D2F File Offset: 0x00037F2F
		public CalcCountRecord()
		{
		}

		// Token: 0x06000F04 RID: 3844 RVA: 0x00039D37 File Offset: 0x00037F37
		public CalcCountRecord(RecordInputStream in1)
		{
			this.field_1_iterations = in1.ReadShort();
		}

		// Token: 0x17000405 RID: 1029
		// (get) Token: 0x06000F05 RID: 3845 RVA: 0x00039D4B File Offset: 0x00037F4B
		// (set) Token: 0x06000F06 RID: 3846 RVA: 0x00039D53 File Offset: 0x00037F53
		public short Iterations
		{
			get
			{
				return this.field_1_iterations;
			}
			set
			{
				this.field_1_iterations = value;
			}
		}

		// Token: 0x06000F07 RID: 3847 RVA: 0x00039D5C File Offset: 0x00037F5C
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("[CALCCOUNT]\n");
			stringBuilder.Append("    .iterations     = ").Append(StringUtil.ToHexString(this.Iterations)).Append("\n");
			stringBuilder.Append("[/CALCCOUNT]\n");
			return stringBuilder.ToString();
		}

		// Token: 0x06000F08 RID: 3848 RVA: 0x00039DB3 File Offset: 0x00037FB3
		public override void Serialize(ILittleEndianOutput out1)
		{
			out1.WriteShort((int)this.Iterations);
		}

		// Token: 0x17000406 RID: 1030
		// (get) Token: 0x06000F09 RID: 3849 RVA: 0x00039DC1 File Offset: 0x00037FC1
		protected override int DataSize
		{
			get
			{
				return 2;
			}
		}

		// Token: 0x17000407 RID: 1031
		// (get) Token: 0x06000F0A RID: 3850 RVA: 0x00039DC4 File Offset: 0x00037FC4
		public override short Sid
		{
			get
			{
				return 12;
			}
		}

		// Token: 0x06000F0B RID: 3851 RVA: 0x00039DC8 File Offset: 0x00037FC8
		public override object Clone()
		{
			return new CalcCountRecord
			{
				field_1_iterations = this.field_1_iterations
			};
		}

		// Token: 0x040008BC RID: 2236
		public const short sid = 12;

		// Token: 0x040008BD RID: 2237
		private short field_1_iterations;
	}
}
