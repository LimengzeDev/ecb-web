using System;
using System.Text;
using NPOI.Util;

namespace NPOI.HSSF.Record
{
	// Token: 0x0200001D RID: 29
	public class RefreshAllRecord : Record
	{
		// Token: 0x060000F3 RID: 243 RVA: 0x000039FE File Offset: 0x00001BFE
		public RefreshAllRecord()
		{
		}

		// Token: 0x060000F4 RID: 244 RVA: 0x00003A06 File Offset: 0x00001C06
		public RefreshAllRecord(RecordInputStream in1)
		{
			this.field_1_refreshall = in1.ReadShort();
		}

		// Token: 0x17000064 RID: 100
		// (get) Token: 0x060000F5 RID: 245 RVA: 0x00003A1A File Offset: 0x00001C1A
		// (set) Token: 0x060000F6 RID: 246 RVA: 0x00003A25 File Offset: 0x00001C25
		public bool RefreshAll
		{
			get
			{
				return this.field_1_refreshall == 1;
			}
			set
			{
				if (value)
				{
					this.field_1_refreshall = 1;
					return;
				}
				this.field_1_refreshall = 0;
			}
		}

		// Token: 0x060000F7 RID: 247 RVA: 0x00003A3C File Offset: 0x00001C3C
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("[REFRESHALL]\n");
			stringBuilder.Append("    .refreshall      = ").Append(this.RefreshAll).Append("\n");
			stringBuilder.Append("[/REFRESHALL]\n");
			return stringBuilder.ToString();
		}

		// Token: 0x060000F8 RID: 248 RVA: 0x00003A8E File Offset: 0x00001C8E
		public override int Serialize(int offset, byte[] data)
		{
			LittleEndian.PutShort(data, offset, RefreshAllRecord.sid);
			LittleEndian.PutShort(data, 2 + offset, 2);
			LittleEndian.PutShort(data, 4 + offset, this.field_1_refreshall);
			return this.RecordSize;
		}

		// Token: 0x17000065 RID: 101
		// (get) Token: 0x060000F9 RID: 249 RVA: 0x00003ABB File Offset: 0x00001CBB
		public override int RecordSize
		{
			get
			{
				return 6;
			}
		}

		// Token: 0x17000066 RID: 102
		// (get) Token: 0x060000FA RID: 250 RVA: 0x00003ABE File Offset: 0x00001CBE
		public override short Sid
		{
			get
			{
				return RefreshAllRecord.sid;
			}
		}

		// Token: 0x040000A2 RID: 162
		public static short sid = 439;

		// Token: 0x040000A3 RID: 163
		private short field_1_refreshall;
	}
}
