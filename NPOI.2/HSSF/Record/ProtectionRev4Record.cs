using System;
using System.Text;
using NPOI.Util;
using NPOI.Util.IO;

namespace NPOI.HSSF.Record
{
	// Token: 0x020000BC RID: 188
	public class ProtectionRev4Record : StandardRecord
	{
		// Token: 0x0600063A RID: 1594 RVA: 0x0000DFC0 File Offset: 0x0000C1C0
		public ProtectionRev4Record(short options)
		{
			this._options = options;
		}

		// Token: 0x0600063B RID: 1595 RVA: 0x0000DFCF File Offset: 0x0000C1CF
		public ProtectionRev4Record(bool protect) : this(0)
		{
			this.Protect = protect;
		}

		// Token: 0x0600063C RID: 1596 RVA: 0x0000DFDF File Offset: 0x0000C1DF
		public ProtectionRev4Record(RecordInputStream in1) : this(in1.ReadShort())
		{
		}

		// Token: 0x1700022A RID: 554
		// (get) Token: 0x0600063D RID: 1597 RVA: 0x0000DFED File Offset: 0x0000C1ED
		// (set) Token: 0x0600063E RID: 1598 RVA: 0x0000DFFF File Offset: 0x0000C1FF
		public bool Protect
		{
			get
			{
				return ProtectionRev4Record.protectedFlag.IsSet((int)this._options);
			}
			set
			{
				this._options = (short)ProtectionRev4Record.protectedFlag.SetBoolean((int)this._options, value);
			}
		}

		// Token: 0x0600063F RID: 1599 RVA: 0x0000E01C File Offset: 0x0000C21C
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("[PROT4REV]\n");
			stringBuilder.Append("    .protect         = ").Append(this.Protect).Append("\n");
			stringBuilder.Append("[/PROT4REV]\n");
			return stringBuilder.ToString();
		}

		// Token: 0x06000640 RID: 1600 RVA: 0x0000E06E File Offset: 0x0000C26E
		public override void Serialize(LittleEndianOutput out1)
		{
			out1.WriteShort((int)this._options);
		}

		// Token: 0x1700022B RID: 555
		// (get) Token: 0x06000641 RID: 1601 RVA: 0x0000E07C File Offset: 0x0000C27C
		protected override int DataSize
		{
			get
			{
				return 2;
			}
		}

		// Token: 0x1700022C RID: 556
		// (get) Token: 0x06000642 RID: 1602 RVA: 0x0000E07F File Offset: 0x0000C27F
		public override short Sid
		{
			get
			{
				return 431;
			}
		}

		// Token: 0x040002B5 RID: 693
		public const short sid = 431;

		// Token: 0x040002B6 RID: 694
		private static BitField protectedFlag = BitFieldFactory.GetInstance(1);

		// Token: 0x040002B7 RID: 695
		private short _options;
	}
}
