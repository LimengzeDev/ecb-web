using System;
using System.Text;
using NPOI.Util;

namespace NPOI.HSSF.Record.Chart
{
	// Token: 0x020001D3 RID: 467
	public class ChartFRTInfoRecord : StandardRecord
	{
		// Token: 0x06001054 RID: 4180 RVA: 0x0003D5D8 File Offset: 0x0003B7D8
		public ChartFRTInfoRecord()
		{
			this.rt = 2128;
			this.grbitFrt = 0;
			this.verOriginator = 10;
			this.verWriter = 10;
			this.rgCFRTID = new ChartFRTInfoRecord.CFRTID[3];
			this.rgCFRTID[0] = new ChartFRTInfoRecord.CFRTID(2128, 2138);
			this.rgCFRTID[1] = new ChartFRTInfoRecord.CFRTID(2145, 2145);
			this.rgCFRTID[2] = new ChartFRTInfoRecord.CFRTID(2154, 2155);
		}

		// Token: 0x06001055 RID: 4181 RVA: 0x0003D660 File Offset: 0x0003B860
		public ChartFRTInfoRecord(RecordInputStream in1)
		{
			this.rt = in1.ReadShort();
			this.grbitFrt = in1.ReadShort();
			this.verOriginator = (byte)in1.ReadByte();
			this.verWriter = (byte)in1.ReadByte();
			int num = (int)in1.ReadShort();
			this.rgCFRTID = new ChartFRTInfoRecord.CFRTID[num];
			for (int i = 0; i < num; i++)
			{
				this.rgCFRTID[i] = new ChartFRTInfoRecord.CFRTID(in1);
			}
		}

		// Token: 0x1700047F RID: 1151
		// (get) Token: 0x06001056 RID: 4182 RVA: 0x0003D6D2 File Offset: 0x0003B8D2
		protected override int DataSize
		{
			get
			{
				return 8 + this.rgCFRTID.Length * 4;
			}
		}

		// Token: 0x17000480 RID: 1152
		// (get) Token: 0x06001057 RID: 4183 RVA: 0x0003D6E0 File Offset: 0x0003B8E0
		public override short Sid
		{
			get
			{
				return 2128;
			}
		}

		// Token: 0x06001058 RID: 4184 RVA: 0x0003D6E8 File Offset: 0x0003B8E8
		public override void Serialize(ILittleEndianOutput out1)
		{
			out1.WriteShort((int)this.rt);
			out1.WriteShort((int)this.grbitFrt);
			out1.WriteByte((int)this.verOriginator);
			out1.WriteByte((int)this.verWriter);
			int num = this.rgCFRTID.Length;
			out1.WriteShort(num);
			for (int i = 0; i < num; i++)
			{
				this.rgCFRTID[i].Serialize(out1);
			}
		}

		// Token: 0x06001059 RID: 4185 RVA: 0x0003D750 File Offset: 0x0003B950
		public override object Clone()
		{
			ChartFRTInfoRecord chartFRTInfoRecord = new ChartFRTInfoRecord();
			chartFRTInfoRecord.grbitFrt = this.grbitFrt;
			chartFRTInfoRecord.rgCFRTID = new ChartFRTInfoRecord.CFRTID[this.rgCFRTID.Length];
			chartFRTInfoRecord.rt = this.rt;
			chartFRTInfoRecord.verOriginator = this.verOriginator;
			chartFRTInfoRecord.verWriter = this.verWriter;
			for (int i = 0; i < this.rgCFRTID.Length; i++)
			{
				chartFRTInfoRecord.rgCFRTID[i] = (ChartFRTInfoRecord.CFRTID)this.rgCFRTID[i].Clone();
			}
			return chartFRTInfoRecord;
		}

		// Token: 0x0600105A RID: 4186 RVA: 0x0003D7D4 File Offset: 0x0003B9D4
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("[CHARTFRTINFO]\n");
			stringBuilder.Append("    .rt           =").Append(HexDump.ShortToHex((int)this.rt)).Append('\n');
			stringBuilder.Append("    .grbitFrt     =").Append(HexDump.ShortToHex((int)this.grbitFrt)).Append('\n');
			stringBuilder.Append("    .verOriginator=").Append(HexDump.ByteToHex((int)this.verOriginator)).Append('\n');
			stringBuilder.Append("    .verWriter    =").Append(HexDump.ByteToHex((int)this.verOriginator)).Append('\n');
			stringBuilder.Append("    .nCFRTIDs     =").Append(HexDump.ShortToHex(this.rgCFRTID.Length)).Append('\n');
			stringBuilder.Append("[/CHARTFRTINFO]\n");
			return stringBuilder.ToString();
		}

		// Token: 0x04000979 RID: 2425
		public const short sid = 2128;

		// Token: 0x0400097A RID: 2426
		private short rt;

		// Token: 0x0400097B RID: 2427
		private short grbitFrt;

		// Token: 0x0400097C RID: 2428
		private byte verOriginator;

		// Token: 0x0400097D RID: 2429
		private byte verWriter;

		// Token: 0x0400097E RID: 2430
		private ChartFRTInfoRecord.CFRTID[] rgCFRTID;

		// Token: 0x020001D4 RID: 468
		private class CFRTID : ICloneable
		{
			// Token: 0x0600105B RID: 4187 RVA: 0x0003D8B6 File Offset: 0x0003BAB6
			public CFRTID(int first, int last)
			{
				this.rtFirst = first;
				this.rtLast = last;
			}

			// Token: 0x0600105C RID: 4188 RVA: 0x0003D8CC File Offset: 0x0003BACC
			public CFRTID(RecordInputStream in1)
			{
				this.rtFirst = (int)in1.ReadShort();
				this.rtLast = (int)in1.ReadShort();
			}

			// Token: 0x0600105D RID: 4189 RVA: 0x0003D8EC File Offset: 0x0003BAEC
			public void Serialize(ILittleEndianOutput out1)
			{
				out1.WriteShort(this.rtFirst);
				out1.WriteShort(this.rtLast);
			}

			// Token: 0x0600105E RID: 4190 RVA: 0x0003D906 File Offset: 0x0003BB06
			public object Clone()
			{
				return new ChartFRTInfoRecord.CFRTID(this.rtFirst, this.rtLast);
			}

			// Token: 0x0400097F RID: 2431
			public const int ENCODED_SIZE = 4;

			// Token: 0x04000980 RID: 2432
			private int rtFirst;

			// Token: 0x04000981 RID: 2433
			private int rtLast;
		}
	}
}
