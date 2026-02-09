using System;
using System.Text;
using NPOI.Util;
using NPOI.Util.IO;

namespace NPOI.HSSF.Record.Chart
{
	// Token: 0x020001B4 RID: 436
	public class ChartFRTInfoRecord : StandardRecord
	{
		// Token: 0x060010A5 RID: 4261 RVA: 0x0002C360 File Offset: 0x0002A560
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

		// Token: 0x1700050C RID: 1292
		// (get) Token: 0x060010A6 RID: 4262 RVA: 0x0002C3D2 File Offset: 0x0002A5D2
		protected override int DataSize
		{
			get
			{
				return 8 + this.rgCFRTID.Length * ChartFRTInfoRecord.CFRTID.ENCODED_SIZE;
			}
		}

		// Token: 0x1700050D RID: 1293
		// (get) Token: 0x060010A7 RID: 4263 RVA: 0x0002C3E4 File Offset: 0x0002A5E4
		public override short Sid
		{
			get
			{
				return ChartFRTInfoRecord.sid;
			}
		}

		// Token: 0x060010A8 RID: 4264 RVA: 0x0002C3EC File Offset: 0x0002A5EC
		public override void Serialize(LittleEndianOutput out1)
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

		// Token: 0x060010A9 RID: 4265 RVA: 0x0002C454 File Offset: 0x0002A654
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

		// Token: 0x0400073A RID: 1850
		public static short sid = 2128;

		// Token: 0x0400073B RID: 1851
		private short rt;

		// Token: 0x0400073C RID: 1852
		private short grbitFrt;

		// Token: 0x0400073D RID: 1853
		private byte verOriginator;

		// Token: 0x0400073E RID: 1854
		private byte verWriter;

		// Token: 0x0400073F RID: 1855
		private ChartFRTInfoRecord.CFRTID[] rgCFRTID;

		// Token: 0x020001B5 RID: 437
		private class CFRTID
		{
			// Token: 0x060010AB RID: 4267 RVA: 0x0002C542 File Offset: 0x0002A742
			public CFRTID(RecordInputStream in1)
			{
				this.rtFirst = (int)in1.ReadShort();
				this.rtLast = (int)in1.ReadShort();
			}

			// Token: 0x060010AC RID: 4268 RVA: 0x0002C562 File Offset: 0x0002A762
			public void Serialize(LittleEndianOutput out1)
			{
				out1.WriteShort(this.rtFirst);
				out1.WriteShort(this.rtLast);
			}

			// Token: 0x04000740 RID: 1856
			public static int ENCODED_SIZE = 4;

			// Token: 0x04000741 RID: 1857
			private int rtFirst;

			// Token: 0x04000742 RID: 1858
			private int rtLast;
		}
	}
}
