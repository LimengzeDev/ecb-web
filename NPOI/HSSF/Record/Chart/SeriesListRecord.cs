using System;
using System.Text;
using NPOI.Util;

namespace NPOI.HSSF.Record.Chart
{
	// Token: 0x020001EA RID: 490
	public class SeriesListRecord : StandardRecord
	{
		// Token: 0x0600116E RID: 4462 RVA: 0x000403C3 File Offset: 0x0003E5C3
		public SeriesListRecord(short[] seriesNumbers)
		{
			this.field_1_seriesNumbers = seriesNumbers;
		}

		// Token: 0x0600116F RID: 4463 RVA: 0x000403D4 File Offset: 0x0003E5D4
		public SeriesListRecord(RecordInputStream in1)
		{
			int num = in1.ReadUShort();
			short[] array = new short[num];
			for (int i = 0; i < num; i++)
			{
				array[i] = in1.ReadShort();
			}
			this.field_1_seriesNumbers = array;
		}

		// Token: 0x06001170 RID: 4464 RVA: 0x00040414 File Offset: 0x0003E614
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("[SERIESLIST]\n");
			stringBuilder.Append("    .seriesNumbers        = ").Append(" (").Append(this.SeriesNumbers).Append(" )");
			stringBuilder.Append(Environment.NewLine);
			stringBuilder.Append("[/SERIESLIST]\n");
			return stringBuilder.ToString();
		}

		// Token: 0x06001171 RID: 4465 RVA: 0x0004047C File Offset: 0x0003E67C
		public override void Serialize(ILittleEndianOutput out1)
		{
			int num = this.field_1_seriesNumbers.Length;
			out1.WriteShort(num);
			for (int i = 0; i < num; i++)
			{
				out1.WriteShort((int)this.field_1_seriesNumbers[i]);
			}
		}

		// Token: 0x170004E6 RID: 1254
		// (get) Token: 0x06001172 RID: 4466 RVA: 0x000404B3 File Offset: 0x0003E6B3
		protected override int DataSize
		{
			get
			{
				return this.field_1_seriesNumbers.Length * 2 + 2;
			}
		}

		// Token: 0x170004E7 RID: 1255
		// (get) Token: 0x06001173 RID: 4467 RVA: 0x000404C1 File Offset: 0x0003E6C1
		public override short Sid
		{
			get
			{
				return 4118;
			}
		}

		// Token: 0x06001174 RID: 4468 RVA: 0x000404C8 File Offset: 0x0003E6C8
		public override object Clone()
		{
			return new SeriesListRecord((short[])this.field_1_seriesNumbers.Clone());
		}

		// Token: 0x170004E8 RID: 1256
		// (get) Token: 0x06001175 RID: 4469 RVA: 0x000404DF File Offset: 0x0003E6DF
		// (set) Token: 0x06001176 RID: 4470 RVA: 0x000404E7 File Offset: 0x0003E6E7
		public short[] SeriesNumbers
		{
			get
			{
				return this.field_1_seriesNumbers;
			}
			set
			{
				this.field_1_seriesNumbers = value;
			}
		}

		// Token: 0x04000A0A RID: 2570
		public const short sid = 4118;

		// Token: 0x04000A0B RID: 2571
		private short[] field_1_seriesNumbers;
	}
}
