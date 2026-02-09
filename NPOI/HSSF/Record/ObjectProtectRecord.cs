using System;
using System.Text;
using NPOI.Util;

namespace NPOI.HSSF.Record
{
	// Token: 0x02000285 RID: 645
	public class ObjectProtectRecord : StandardRecord
	{
		// Token: 0x06001845 RID: 6213 RVA: 0x00055A27 File Offset: 0x00053C27
		public ObjectProtectRecord()
		{
		}

		// Token: 0x06001846 RID: 6214 RVA: 0x00055A2F File Offset: 0x00053C2F
		public ObjectProtectRecord(RecordInputStream in1)
		{
			this.field_1_protect = in1.ReadShort();
		}

		// Token: 0x170006F6 RID: 1782
		// (get) Token: 0x06001847 RID: 6215 RVA: 0x00055A43 File Offset: 0x00053C43
		// (set) Token: 0x06001848 RID: 6216 RVA: 0x00055A4E File Offset: 0x00053C4E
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

		// Token: 0x06001849 RID: 6217 RVA: 0x00055A64 File Offset: 0x00053C64
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("[SCENARIOPROTECT]\n");
			stringBuilder.Append("    .protect         = ").Append(this.Protect).Append("\n");
			stringBuilder.Append("[/SCENARIOPROTECT]\n");
			return stringBuilder.ToString();
		}

		// Token: 0x0600184A RID: 6218 RVA: 0x00055AB6 File Offset: 0x00053CB6
		public override void Serialize(ILittleEndianOutput out1)
		{
			out1.WriteShort((int)this.field_1_protect);
		}

		// Token: 0x170006F7 RID: 1783
		// (get) Token: 0x0600184B RID: 6219 RVA: 0x00055AC4 File Offset: 0x00053CC4
		protected override int DataSize
		{
			get
			{
				return 2;
			}
		}

		// Token: 0x170006F8 RID: 1784
		// (get) Token: 0x0600184C RID: 6220 RVA: 0x00055AC7 File Offset: 0x00053CC7
		public override short Sid
		{
			get
			{
				return 99;
			}
		}

		// Token: 0x0600184D RID: 6221 RVA: 0x00055ACC File Offset: 0x00053CCC
		public override object Clone()
		{
			return new ObjectProtectRecord
			{
				field_1_protect = this.field_1_protect
			};
		}

		// Token: 0x04000E24 RID: 3620
		public const short sid = 99;

		// Token: 0x04000E25 RID: 3621
		private short field_1_protect;
	}
}
