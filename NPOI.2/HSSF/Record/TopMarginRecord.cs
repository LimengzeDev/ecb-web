using System;
using System.Text;
using NPOI.Util;

namespace NPOI.HSSF.Record
{
	// Token: 0x02000168 RID: 360
	public class TopMarginRecord : Record, Margin
	{
		// Token: 0x06000D78 RID: 3448 RVA: 0x00021B8E File Offset: 0x0001FD8E
		public TopMarginRecord()
		{
		}

		// Token: 0x06000D79 RID: 3449 RVA: 0x00021B96 File Offset: 0x0001FD96
		public TopMarginRecord(RecordInputStream in1)
		{
			this.field_1_margin = in1.ReadDouble();
		}

		// Token: 0x06000D7A RID: 3450 RVA: 0x00021BAC File Offset: 0x0001FDAC
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("[TopMargin]\n");
			stringBuilder.Append("    .margin               = ").Append(" (").Append(this.Margin).Append(" )\n");
			stringBuilder.Append("[/TopMargin]\n");
			return stringBuilder.ToString();
		}

		// Token: 0x06000D7B RID: 3451 RVA: 0x00021C08 File Offset: 0x0001FE08
		public override int Serialize(int offset, byte[] data)
		{
			LittleEndian.PutShort(data, offset, 40);
			LittleEndian.PutShort(data, 2 + offset, (short)(this.RecordSize - 4));
			LittleEndian.PutDouble(data, 4 + offset, this.field_1_margin);
			return this.RecordSize;
		}

		// Token: 0x170003F6 RID: 1014
		// (get) Token: 0x06000D7C RID: 3452 RVA: 0x00021C3A File Offset: 0x0001FE3A
		public override int RecordSize
		{
			get
			{
				return 12;
			}
		}

		// Token: 0x170003F7 RID: 1015
		// (get) Token: 0x06000D7D RID: 3453 RVA: 0x00021C3E File Offset: 0x0001FE3E
		public override short Sid
		{
			get
			{
				return 40;
			}
		}

		// Token: 0x170003F8 RID: 1016
		// (get) Token: 0x06000D7E RID: 3454 RVA: 0x00021C42 File Offset: 0x0001FE42
		// (set) Token: 0x06000D7F RID: 3455 RVA: 0x00021C4A File Offset: 0x0001FE4A
		public double Margin
		{
			get
			{
				return this.field_1_margin;
			}
			set
			{
				this.field_1_margin = value;
			}
		}

		// Token: 0x06000D80 RID: 3456 RVA: 0x00021C54 File Offset: 0x0001FE54
		public override object Clone()
		{
			return new TopMarginRecord
			{
				field_1_margin = this.field_1_margin
			};
		}

		// Token: 0x0400050A RID: 1290
		public const short sid = 40;

		// Token: 0x0400050B RID: 1291
		private double field_1_margin;
	}
}
