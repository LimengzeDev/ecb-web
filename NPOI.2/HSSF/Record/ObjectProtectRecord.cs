using System;
using System.Text;
using NPOI.Util;

namespace NPOI.HSSF.Record
{
	// Token: 0x0200038A RID: 906
	public class ObjectProtectRecord : Record
	{
		// Token: 0x06002187 RID: 8583 RVA: 0x0006256C File Offset: 0x0006076C
		public ObjectProtectRecord()
		{
		}

		// Token: 0x06002188 RID: 8584 RVA: 0x00062574 File Offset: 0x00060774
		public ObjectProtectRecord(RecordInputStream in1)
		{
			this.field_1_protect = in1.ReadShort();
		}

		// Token: 0x17000964 RID: 2404
		// (get) Token: 0x06002189 RID: 8585 RVA: 0x00062588 File Offset: 0x00060788
		// (set) Token: 0x0600218A RID: 8586 RVA: 0x00062593 File Offset: 0x00060793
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

		// Token: 0x0600218B RID: 8587 RVA: 0x000625A8 File Offset: 0x000607A8
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("[SCENARIOPROTECT]\n");
			stringBuilder.Append("    .protect         = ").Append(this.Protect).Append("\n");
			stringBuilder.Append("[/SCENARIOPROTECT]\n");
			return stringBuilder.ToString();
		}

		// Token: 0x0600218C RID: 8588 RVA: 0x000625FA File Offset: 0x000607FA
		public override int Serialize(int offset, byte[] data)
		{
			LittleEndian.PutShort(data, offset, 99);
			LittleEndian.PutShort(data, 2 + offset, 2);
			LittleEndian.PutShort(data, 4 + offset, this.field_1_protect);
			return this.RecordSize;
		}

		// Token: 0x17000965 RID: 2405
		// (get) Token: 0x0600218D RID: 8589 RVA: 0x00062624 File Offset: 0x00060824
		public override int RecordSize
		{
			get
			{
				return 6;
			}
		}

		// Token: 0x17000966 RID: 2406
		// (get) Token: 0x0600218E RID: 8590 RVA: 0x00062627 File Offset: 0x00060827
		public override short Sid
		{
			get
			{
				return 99;
			}
		}

		// Token: 0x0600218F RID: 8591 RVA: 0x0006262C File Offset: 0x0006082C
		public override object Clone()
		{
			return new ObjectProtectRecord
			{
				field_1_protect = this.field_1_protect
			};
		}

		// Token: 0x04000FF6 RID: 4086
		public const short sid = 99;

		// Token: 0x04000FF7 RID: 4087
		private short field_1_protect;
	}
}
