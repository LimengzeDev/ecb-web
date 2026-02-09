using System;
using System.Text;
using NPOI.Util;

namespace NPOI.HSSF.Record
{
	// Token: 0x020003D6 RID: 982
	public class CalcModeRecord : Record
	{
		// Token: 0x0600239B RID: 9115 RVA: 0x00068BBF File Offset: 0x00066DBF
		public CalcModeRecord()
		{
		}

		// Token: 0x0600239C RID: 9116 RVA: 0x00068BC7 File Offset: 0x00066DC7
		public CalcModeRecord(RecordInputStream in1)
		{
			this.field_1_calcmode = in1.ReadShort();
		}

		// Token: 0x0600239D RID: 9117 RVA: 0x00068BDB File Offset: 0x00066DDB
		public void SetCalcMode(short calcmode)
		{
			this.field_1_calcmode = calcmode;
		}

		// Token: 0x0600239E RID: 9118 RVA: 0x00068BE4 File Offset: 0x00066DE4
		public short GetCalcMode()
		{
			return this.field_1_calcmode;
		}

		// Token: 0x0600239F RID: 9119 RVA: 0x00068BEC File Offset: 0x00066DEC
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("[CALCMODE]\n");
			stringBuilder.Append("    .Calcmode       = ").Append(StringUtil.ToHexString(this.GetCalcMode())).Append("\n");
			stringBuilder.Append("[/CALCMODE]\n");
			return stringBuilder.ToString();
		}

		// Token: 0x060023A0 RID: 9120 RVA: 0x00068C43 File Offset: 0x00066E43
		public override int Serialize(int offset, byte[] data)
		{
			LittleEndian.PutShort(data, offset, 13);
			LittleEndian.PutShort(data, 2 + offset, 2);
			LittleEndian.PutShort(data, 4 + offset, this.GetCalcMode());
			return this.RecordSize;
		}

		// Token: 0x170009E2 RID: 2530
		// (get) Token: 0x060023A1 RID: 9121 RVA: 0x00068C6D File Offset: 0x00066E6D
		public override int RecordSize
		{
			get
			{
				return 6;
			}
		}

		// Token: 0x170009E3 RID: 2531
		// (get) Token: 0x060023A2 RID: 9122 RVA: 0x00068C70 File Offset: 0x00066E70
		public override short Sid
		{
			get
			{
				return 13;
			}
		}

		// Token: 0x060023A3 RID: 9123 RVA: 0x00068C74 File Offset: 0x00066E74
		public override object Clone()
		{
			return new CalcModeRecord
			{
				field_1_calcmode = this.field_1_calcmode
			};
		}

		// Token: 0x040010D4 RID: 4308
		public const short sid = 13;

		// Token: 0x040010D5 RID: 4309
		public static short MANUAL = 0;

		// Token: 0x040010D6 RID: 4310
		public static short AUTOMATIC = 1;

		// Token: 0x040010D7 RID: 4311
		public static short AUTOMATIC_EXCEPT_TABLES = -1;

		// Token: 0x040010D8 RID: 4312
		private short field_1_calcmode;
	}
}
