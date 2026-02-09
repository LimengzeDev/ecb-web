using System;
using System.Text;
using NPOI.Util.IO;

namespace NPOI.HSSF.Record.Chart
{
	// Token: 0x020003D2 RID: 978
	public class SeriesListRecord : StandardRecord
	{
		// Token: 0x0600234B RID: 9035 RVA: 0x00067FEF File Offset: 0x000661EF
		public SeriesListRecord(short[] seriesNumbers)
		{
			this.field_1_seriesNumbers = seriesNumbers;
		}

		// Token: 0x0600234C RID: 9036 RVA: 0x00068000 File Offset: 0x00066200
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

		// Token: 0x0600234D RID: 9037 RVA: 0x00068040 File Offset: 0x00066240
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("[SERIESLIST]\n");
			stringBuilder.Append("    .seriesNumbers        = ").Append(" (").Append(this.SeriesNumbers).Append(" )");
			stringBuilder.Append(Environment.NewLine);
			stringBuilder.Append("[/SERIESLIST]\n");
			return stringBuilder.ToString();
		}

		// Token: 0x0600234E RID: 9038 RVA: 0x000680A8 File Offset: 0x000662A8
		public override void Serialize(LittleEndianOutput out1)
		{
			int num = this.field_1_seriesNumbers.Length;
			out1.WriteShort(num);
			for (int i = 0; i < num; i++)
			{
				out1.WriteShort((int)this.field_1_seriesNumbers[i]);
			}
		}

		// Token: 0x170009C3 RID: 2499
		// (get) Token: 0x0600234F RID: 9039 RVA: 0x000680DF File Offset: 0x000662DF
		protected override int DataSize
		{
			get
			{
				return this.field_1_seriesNumbers.Length * 2 + 2;
			}
		}

		// Token: 0x170009C4 RID: 2500
		// (get) Token: 0x06002350 RID: 9040 RVA: 0x000680ED File Offset: 0x000662ED
		public override short Sid
		{
			get
			{
				return SeriesListRecord.sid;
			}
		}

		// Token: 0x06002351 RID: 9041 RVA: 0x000680F4 File Offset: 0x000662F4
		public override object Clone()
		{
			return new SeriesListRecord((short[])this.field_1_seriesNumbers.Clone());
		}

		// Token: 0x170009C5 RID: 2501
		// (get) Token: 0x06002352 RID: 9042 RVA: 0x0006810B File Offset: 0x0006630B
		// (set) Token: 0x06002353 RID: 9043 RVA: 0x00068113 File Offset: 0x00066313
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

		// Token: 0x04001097 RID: 4247
		public static short sid = 4118;

		// Token: 0x04001098 RID: 4248
		private short[] field_1_seriesNumbers;
	}
}
