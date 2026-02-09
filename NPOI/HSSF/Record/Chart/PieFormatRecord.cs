using System;
using System.Text;
using NPOI.Util;

namespace NPOI.HSSF.Record.Chart
{
	// Token: 0x020000EC RID: 236
	public class PieFormatRecord : StandardRecord
	{
		// Token: 0x060005D9 RID: 1497 RVA: 0x0001543C File Offset: 0x0001363C
		public PieFormatRecord()
		{
		}

		// Token: 0x060005DA RID: 1498 RVA: 0x00015444 File Offset: 0x00013644
		public PieFormatRecord(RecordInputStream ris)
		{
			this.field_1_pcExplode = ris.ReadShort();
		}

		// Token: 0x170001AF RID: 431
		// (get) Token: 0x060005DB RID: 1499 RVA: 0x00015458 File Offset: 0x00013658
		protected override int DataSize
		{
			get
			{
				return 2;
			}
		}

		// Token: 0x060005DC RID: 1500 RVA: 0x0001545B File Offset: 0x0001365B
		public override void Serialize(ILittleEndianOutput out1)
		{
			out1.WriteShort((int)this.field_1_pcExplode);
		}

		// Token: 0x170001B0 RID: 432
		// (get) Token: 0x060005DD RID: 1501 RVA: 0x00015469 File Offset: 0x00013669
		public override short Sid
		{
			get
			{
				return 4107;
			}
		}

		// Token: 0x060005DE RID: 1502 RVA: 0x00015470 File Offset: 0x00013670
		public override object Clone()
		{
			return new PieFormatRecord
			{
				Explode = this.Explode
			};
		}

		// Token: 0x060005DF RID: 1503 RVA: 0x00015490 File Offset: 0x00013690
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("[PIEFORMAT]").AppendLine().Append("   .pcExplode = ").Append(HexDump.ToHex(this.field_1_pcExplode)).Append("(").Append(this.field_1_pcExplode).AppendLine(")").AppendLine("[/PIEFORMAT]");
			return stringBuilder.ToString();
		}

		// Token: 0x170001B1 RID: 433
		// (get) Token: 0x060005E0 RID: 1504 RVA: 0x000154FD File Offset: 0x000136FD
		// (set) Token: 0x060005E1 RID: 1505 RVA: 0x00015505 File Offset: 0x00013705
		public int Explode
		{
			get
			{
				return (int)this.field_1_pcExplode;
			}
			set
			{
				this.field_1_pcExplode = (short)value;
			}
		}

		// Token: 0x04000413 RID: 1043
		public const short sid = 4107;

		// Token: 0x04000414 RID: 1044
		private short field_1_pcExplode;
	}
}
