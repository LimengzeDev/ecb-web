using System;
using System.Text;
using NPOI.Util;

namespace NPOI.HSSF.Record
{
	// Token: 0x020000FC RID: 252
	public class VCenterRecord : Record
	{
		// Token: 0x06000905 RID: 2309 RVA: 0x000152B9 File Offset: 0x000134B9
		public VCenterRecord()
		{
		}

		// Token: 0x06000906 RID: 2310 RVA: 0x000152C1 File Offset: 0x000134C1
		public VCenterRecord(RecordInputStream in1)
		{
			this.field_1_vcenter = in1.ReadShort();
		}

		// Token: 0x170002FF RID: 767
		// (get) Token: 0x06000907 RID: 2311 RVA: 0x000152D5 File Offset: 0x000134D5
		// (set) Token: 0x06000908 RID: 2312 RVA: 0x000152E0 File Offset: 0x000134E0
		public bool VCenter
		{
			get
			{
				return this.field_1_vcenter == 1;
			}
			set
			{
				if (value)
				{
					this.field_1_vcenter = 1;
					return;
				}
				this.field_1_vcenter = 0;
			}
		}

		// Token: 0x06000909 RID: 2313 RVA: 0x000152F4 File Offset: 0x000134F4
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("[VCENTER]\n");
			stringBuilder.Append("    .vcenter        = ").Append(this.VCenter).Append("\n");
			stringBuilder.Append("[/VCENTER]\n");
			return stringBuilder.ToString();
		}

		// Token: 0x0600090A RID: 2314 RVA: 0x00015346 File Offset: 0x00013546
		public override int Serialize(int offset, byte[] data)
		{
			LittleEndian.PutShort(data, offset, 132);
			LittleEndian.PutShort(data, 2 + offset, 2);
			LittleEndian.PutShort(data, 4 + offset, this.field_1_vcenter);
			return this.RecordSize;
		}

		// Token: 0x17000300 RID: 768
		// (get) Token: 0x0600090B RID: 2315 RVA: 0x00015373 File Offset: 0x00013573
		public override int RecordSize
		{
			get
			{
				return 6;
			}
		}

		// Token: 0x17000301 RID: 769
		// (get) Token: 0x0600090C RID: 2316 RVA: 0x00015376 File Offset: 0x00013576
		public override short Sid
		{
			get
			{
				return 132;
			}
		}

		// Token: 0x0600090D RID: 2317 RVA: 0x00015380 File Offset: 0x00013580
		public override object Clone()
		{
			return new VCenterRecord
			{
				field_1_vcenter = this.field_1_vcenter
			};
		}

		// Token: 0x040003AD RID: 941
		public const short sid = 132;

		// Token: 0x040003AE RID: 942
		private short field_1_vcenter;
	}
}
