using System;
using System.Text;
using NPOI.Util;
using NPOI.Util.IO;

namespace NPOI.HSSF.Record.Chart
{
	// Token: 0x020003AD RID: 941
	public class Chart3DBarShapeRecord : StandardRecord
	{
		// Token: 0x06002214 RID: 8724 RVA: 0x00063909 File Offset: 0x00061B09
		public Chart3DBarShapeRecord()
		{
		}

		// Token: 0x06002215 RID: 8725 RVA: 0x00063911 File Offset: 0x00061B11
		public Chart3DBarShapeRecord(RecordInputStream in1)
		{
			this.field_1_riser = (byte)in1.ReadByte();
			this.field_2_taper = (byte)in1.ReadByte();
		}

		// Token: 0x06002216 RID: 8726 RVA: 0x00063934 File Offset: 0x00061B34
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("[Chart3DBarShape]\n");
			stringBuilder.Append("    .axisType             = ").Append("0x").Append(HexDump.ToHex(this.Riser)).Append(" (").Append(this.Riser).Append(" )");
			stringBuilder.Append(Environment.NewLine);
			stringBuilder.Append("    .x                    = ").Append("0x").Append(HexDump.ToHex(this.Taper)).Append(" (").Append(this.Taper).Append(" )");
			stringBuilder.Append(Environment.NewLine);
			stringBuilder.Append("[/Chart3DBarShape]\n");
			return stringBuilder.ToString();
		}

		// Token: 0x06002217 RID: 8727 RVA: 0x00063A07 File Offset: 0x00061C07
		public override void Serialize(LittleEndianOutput out1)
		{
			out1.WriteByte((int)this.field_1_riser);
			out1.WriteByte((int)this.field_2_taper);
		}

		// Token: 0x1700097C RID: 2428
		// (get) Token: 0x06002218 RID: 8728 RVA: 0x00063A21 File Offset: 0x00061C21
		protected override int DataSize
		{
			get
			{
				return 2;
			}
		}

		// Token: 0x06002219 RID: 8729 RVA: 0x00063A24 File Offset: 0x00061C24
		public override object Clone()
		{
			return new Chart3DBarShapeRecord
			{
				Riser = this.Riser,
				Taper = this.Taper
			};
		}

		// Token: 0x1700097D RID: 2429
		// (get) Token: 0x0600221A RID: 8730 RVA: 0x00063A50 File Offset: 0x00061C50
		public override short Sid
		{
			get
			{
				return 4191;
			}
		}

		// Token: 0x1700097E RID: 2430
		// (get) Token: 0x0600221B RID: 8731 RVA: 0x00063A57 File Offset: 0x00061C57
		// (set) Token: 0x0600221C RID: 8732 RVA: 0x00063A5F File Offset: 0x00061C5F
		public byte Riser
		{
			get
			{
				return this.field_1_riser;
			}
			set
			{
				this.field_1_riser = value;
			}
		}

		// Token: 0x1700097F RID: 2431
		// (get) Token: 0x0600221D RID: 8733 RVA: 0x00063A68 File Offset: 0x00061C68
		// (set) Token: 0x0600221E RID: 8734 RVA: 0x00063A70 File Offset: 0x00061C70
		public byte Taper
		{
			get
			{
				return this.field_2_taper;
			}
			set
			{
				this.field_2_taper = value;
			}
		}

		// Token: 0x0400101C RID: 4124
		public const short sid = 4191;

		// Token: 0x0400101D RID: 4125
		private byte field_1_riser;

		// Token: 0x0400101E RID: 4126
		private byte field_2_taper;
	}
}
