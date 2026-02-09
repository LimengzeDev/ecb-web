using System;
using System.Text;
using NPOI.Util;

namespace NPOI.HSSF.Record
{
	// Token: 0x02000102 RID: 258
	public class ScenarioProtectRecord : Record
	{
		// Token: 0x06000939 RID: 2361 RVA: 0x00015F46 File Offset: 0x00014146
		public ScenarioProtectRecord()
		{
		}

		// Token: 0x0600093A RID: 2362 RVA: 0x00015F4E File Offset: 0x0001414E
		public ScenarioProtectRecord(RecordInputStream in1)
		{
			this.field_1_protect = in1.ReadShort();
		}

		// Token: 0x1700030E RID: 782
		// (get) Token: 0x0600093B RID: 2363 RVA: 0x00015F62 File Offset: 0x00014162
		// (set) Token: 0x0600093C RID: 2364 RVA: 0x00015F6D File Offset: 0x0001416D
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

		// Token: 0x0600093D RID: 2365 RVA: 0x00015F84 File Offset: 0x00014184
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("[SCENARIOPROTECT]\n");
			stringBuilder.Append("    .protect         = ").Append(this.Protect).Append("\n");
			stringBuilder.Append("[/SCENARIOPROTECT]\n");
			return stringBuilder.ToString();
		}

		// Token: 0x0600093E RID: 2366 RVA: 0x00015FD6 File Offset: 0x000141D6
		public override int Serialize(int offset, byte[] data)
		{
			LittleEndian.PutShort(data, offset, 221);
			LittleEndian.PutShort(data, 2 + offset, 2);
			LittleEndian.PutShort(data, 4 + offset, this.field_1_protect);
			return this.RecordSize;
		}

		// Token: 0x1700030F RID: 783
		// (get) Token: 0x0600093F RID: 2367 RVA: 0x00016003 File Offset: 0x00014203
		public override int RecordSize
		{
			get
			{
				return 6;
			}
		}

		// Token: 0x17000310 RID: 784
		// (get) Token: 0x06000940 RID: 2368 RVA: 0x00016006 File Offset: 0x00014206
		public override short Sid
		{
			get
			{
				return 221;
			}
		}

		// Token: 0x06000941 RID: 2369 RVA: 0x00016010 File Offset: 0x00014210
		public override object Clone()
		{
			return new ScenarioProtectRecord
			{
				field_1_protect = this.field_1_protect
			};
		}

		// Token: 0x040003C8 RID: 968
		public const short sid = 221;

		// Token: 0x040003C9 RID: 969
		private short field_1_protect;
	}
}
