using System;
using System.Text;
using NPOI.Util;
using NPOI.Util.IO;

namespace NPOI.HSSF.Record.Chart
{
	// Token: 0x020002D3 RID: 723
	public class AxisUsedRecord : StandardRecord
	{
		// Token: 0x06001A70 RID: 6768 RVA: 0x0004A251 File Offset: 0x00048451
		public AxisUsedRecord()
		{
		}

		// Token: 0x06001A71 RID: 6769 RVA: 0x0004A259 File Offset: 0x00048459
		public AxisUsedRecord(RecordInputStream in1)
		{
			this.field_1_numAxis = in1.ReadShort();
		}

		// Token: 0x06001A72 RID: 6770 RVA: 0x0004A270 File Offset: 0x00048470
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("[AXISUSED]\n");
			stringBuilder.Append("    .numAxis              = ").Append("0x").Append(HexDump.ToHex(this.NumAxis)).Append(" (").Append(this.NumAxis).Append(" )");
			stringBuilder.Append(Environment.NewLine);
			stringBuilder.Append("[/AXISUSED]\n");
			return stringBuilder.ToString();
		}

		// Token: 0x06001A73 RID: 6771 RVA: 0x0004A2F2 File Offset: 0x000484F2
		public override void Serialize(LittleEndianOutput out1)
		{
			out1.WriteShort((int)this.field_1_numAxis);
		}

		// Token: 0x17000799 RID: 1945
		// (get) Token: 0x06001A74 RID: 6772 RVA: 0x0004A300 File Offset: 0x00048500
		protected override int DataSize
		{
			get
			{
				return 2;
			}
		}

		// Token: 0x1700079A RID: 1946
		// (get) Token: 0x06001A75 RID: 6773 RVA: 0x0004A303 File Offset: 0x00048503
		public override short Sid
		{
			get
			{
				return 4166;
			}
		}

		// Token: 0x06001A76 RID: 6774 RVA: 0x0004A30C File Offset: 0x0004850C
		public override object Clone()
		{
			return new AxisUsedRecord
			{
				field_1_numAxis = this.field_1_numAxis
			};
		}

		// Token: 0x1700079B RID: 1947
		// (get) Token: 0x06001A77 RID: 6775 RVA: 0x0004A32C File Offset: 0x0004852C
		// (set) Token: 0x06001A78 RID: 6776 RVA: 0x0004A334 File Offset: 0x00048534
		public short NumAxis
		{
			get
			{
				return this.field_1_numAxis;
			}
			set
			{
				this.field_1_numAxis = value;
			}
		}

		// Token: 0x04000C8B RID: 3211
		public const short sid = 4166;

		// Token: 0x04000C8C RID: 3212
		private short field_1_numAxis;
	}
}
