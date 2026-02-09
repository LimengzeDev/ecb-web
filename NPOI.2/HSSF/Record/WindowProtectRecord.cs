using System;
using System.Text;
using NPOI.Util;

namespace NPOI.HSSF.Record
{
	// Token: 0x020003BE RID: 958
	public class WindowProtectRecord : Record
	{
		// Token: 0x060022D0 RID: 8912 RVA: 0x000664AF File Offset: 0x000646AF
		public WindowProtectRecord()
		{
		}

		// Token: 0x060022D1 RID: 8913 RVA: 0x000664B7 File Offset: 0x000646B7
		public WindowProtectRecord(RecordInputStream in1)
		{
			this.field_1_protect = in1.ReadShort();
		}

		// Token: 0x170009A9 RID: 2473
		// (get) Token: 0x060022D2 RID: 8914 RVA: 0x000664CB File Offset: 0x000646CB
		// (set) Token: 0x060022D3 RID: 8915 RVA: 0x000664D6 File Offset: 0x000646D6
		public bool Protect
		{
			get
			{
				return this.field_1_protect == 1;
			}
			set
			{
				if (value)
				{
					this.field_1_protect = 1;
					return;
				}
				this.field_1_protect = 0;
			}
		}

		// Token: 0x060022D4 RID: 8916 RVA: 0x000664EC File Offset: 0x000646EC
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("[WINDOWPROTECT]\n");
			stringBuilder.Append("    .protect         = ").Append(this.Protect).Append("\n");
			stringBuilder.Append("[/WINDOWPROTECT]\n");
			return stringBuilder.ToString();
		}

		// Token: 0x060022D5 RID: 8917 RVA: 0x0006653E File Offset: 0x0006473E
		public override int Serialize(int offset, byte[] data)
		{
			LittleEndian.PutShort(data, offset, 25);
			LittleEndian.PutShort(data, 2 + offset, 2);
			LittleEndian.PutShort(data, 4 + offset, this.field_1_protect);
			return this.RecordSize;
		}

		// Token: 0x170009AA RID: 2474
		// (get) Token: 0x060022D6 RID: 8918 RVA: 0x00066568 File Offset: 0x00064768
		public override int RecordSize
		{
			get
			{
				return 6;
			}
		}

		// Token: 0x170009AB RID: 2475
		// (get) Token: 0x060022D7 RID: 8919 RVA: 0x0006656B File Offset: 0x0006476B
		public override short Sid
		{
			get
			{
				return 25;
			}
		}

		// Token: 0x0400106E RID: 4206
		public const short sid = 25;

		// Token: 0x0400106F RID: 4207
		private short field_1_protect;
	}
}
