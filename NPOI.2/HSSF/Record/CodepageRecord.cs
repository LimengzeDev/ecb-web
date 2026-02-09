using System;
using System.Text;
using NPOI.Util;

namespace NPOI.HSSF.Record
{
	// Token: 0x020001B3 RID: 435
	public class CodepageRecord : Record
	{
		// Token: 0x0600109C RID: 4252 RVA: 0x0002C29F File Offset: 0x0002A49F
		public CodepageRecord()
		{
		}

		// Token: 0x0600109D RID: 4253 RVA: 0x0002C2A7 File Offset: 0x0002A4A7
		public CodepageRecord(RecordInputStream in1)
		{
			this.field_1_codepage = in1.ReadShort();
		}

		// Token: 0x17000509 RID: 1289
		// (get) Token: 0x0600109E RID: 4254 RVA: 0x0002C2BB File Offset: 0x0002A4BB
		// (set) Token: 0x0600109F RID: 4255 RVA: 0x0002C2C3 File Offset: 0x0002A4C3
		public short Codepage
		{
			get
			{
				return this.field_1_codepage;
			}
			set
			{
				this.field_1_codepage = value;
			}
		}

		// Token: 0x060010A0 RID: 4256 RVA: 0x0002C2CC File Offset: 0x0002A4CC
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("[CODEPAGE]\n");
			stringBuilder.Append("    .codepage        = ").Append(StringUtil.ToHexString(this.Codepage)).Append("\n");
			stringBuilder.Append("[/CODEPAGE]\n");
			return stringBuilder.ToString();
		}

		// Token: 0x060010A1 RID: 4257 RVA: 0x0002C323 File Offset: 0x0002A523
		public override int Serialize(int offset, byte[] data)
		{
			LittleEndian.PutShort(data, offset, 66);
			LittleEndian.PutShort(data, 2 + offset, 2);
			LittleEndian.PutShort(data, 4 + offset, this.Codepage);
			return this.RecordSize;
		}

		// Token: 0x1700050A RID: 1290
		// (get) Token: 0x060010A2 RID: 4258 RVA: 0x0002C34D File Offset: 0x0002A54D
		public override int RecordSize
		{
			get
			{
				return 6;
			}
		}

		// Token: 0x1700050B RID: 1291
		// (get) Token: 0x060010A3 RID: 4259 RVA: 0x0002C350 File Offset: 0x0002A550
		public override short Sid
		{
			get
			{
				return 66;
			}
		}

		// Token: 0x04000737 RID: 1847
		public const short sid = 66;

		// Token: 0x04000738 RID: 1848
		private short field_1_codepage;

		// Token: 0x04000739 RID: 1849
		public static short CODEPAGE = 1200;
	}
}
