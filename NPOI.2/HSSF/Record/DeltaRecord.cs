using System;
using System.Text;
using NPOI.Util;

namespace NPOI.HSSF.Record
{
	// Token: 0x02000112 RID: 274
	public class DeltaRecord : Record
	{
		// Token: 0x06000980 RID: 2432 RVA: 0x000163C1 File Offset: 0x000145C1
		public DeltaRecord()
		{
		}

		// Token: 0x06000981 RID: 2433 RVA: 0x000163C9 File Offset: 0x000145C9
		public DeltaRecord(RecordInputStream in1)
		{
			this.field_1_max_Change = in1.ReadDouble();
		}

		// Token: 0x1700031E RID: 798
		// (get) Token: 0x06000982 RID: 2434 RVA: 0x000163DD File Offset: 0x000145DD
		// (set) Token: 0x06000983 RID: 2435 RVA: 0x000163E5 File Offset: 0x000145E5
		public double MaxChange
		{
			get
			{
				return this.field_1_max_Change;
			}
			set
			{
				this.field_1_max_Change = value;
			}
		}

		// Token: 0x06000984 RID: 2436 RVA: 0x000163F0 File Offset: 0x000145F0
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("[DELTA]\n");
			stringBuilder.Append("    .maxChange      = ").Append(this.MaxChange).Append("\n");
			stringBuilder.Append("[/DELTA]\n");
			return stringBuilder.ToString();
		}

		// Token: 0x06000985 RID: 2437 RVA: 0x00016442 File Offset: 0x00014642
		public override int Serialize(int offset, byte[] data)
		{
			LittleEndian.PutShort(data, offset, 16);
			LittleEndian.PutShort(data, 2 + offset, 8);
			LittleEndian.PutDouble(data, 4 + offset, this.MaxChange);
			return this.RecordSize;
		}

		// Token: 0x1700031F RID: 799
		// (get) Token: 0x06000986 RID: 2438 RVA: 0x0001646C File Offset: 0x0001466C
		public override int RecordSize
		{
			get
			{
				return 12;
			}
		}

		// Token: 0x17000320 RID: 800
		// (get) Token: 0x06000987 RID: 2439 RVA: 0x00016470 File Offset: 0x00014670
		public override short Sid
		{
			get
			{
				return 16;
			}
		}

		// Token: 0x06000988 RID: 2440 RVA: 0x00016474 File Offset: 0x00014674
		public override object Clone()
		{
			return new DeltaRecord
			{
				field_1_max_Change = this.field_1_max_Change
			};
		}

		// Token: 0x040003D7 RID: 983
		public const short sid = 16;

		// Token: 0x040003D8 RID: 984
		public static double DEFAULT_VALUE = 0.001;

		// Token: 0x040003D9 RID: 985
		private double field_1_max_Change;
	}
}
