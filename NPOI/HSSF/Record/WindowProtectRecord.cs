using System;
using System.Text;
using NPOI.Util;

namespace NPOI.HSSF.Record
{
	// Token: 0x020002CD RID: 717
	public class WindowProtectRecord : StandardRecord
	{
		// Token: 0x06001B66 RID: 7014 RVA: 0x00060449 File Offset: 0x0005E649
		public WindowProtectRecord(int options)
		{
			this._options = options;
		}

		// Token: 0x06001B67 RID: 7015 RVA: 0x00060458 File Offset: 0x0005E658
		public WindowProtectRecord(RecordInputStream in1) : this(in1.ReadUShort())
		{
		}

		// Token: 0x06001B68 RID: 7016 RVA: 0x00060466 File Offset: 0x0005E666
		public WindowProtectRecord(bool protect) : this(0)
		{
			this.Protect = protect;
		}

		// Token: 0x1700080B RID: 2059
		// (get) Token: 0x06001B69 RID: 7017 RVA: 0x00060476 File Offset: 0x0005E676
		// (set) Token: 0x06001B6A RID: 7018 RVA: 0x00060488 File Offset: 0x0005E688
		public bool Protect
		{
			get
			{
				return WindowProtectRecord.settingsProtectedFlag.IsSet(this._options);
			}
			set
			{
				this._options = WindowProtectRecord.settingsProtectedFlag.SetBoolean(this._options, value);
			}
		}

		// Token: 0x06001B6B RID: 7019 RVA: 0x000604A4 File Offset: 0x0005E6A4
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("[WINDOWPROTECT]\n");
			stringBuilder.Append("    .protect         = ").Append(this.Protect).Append("\n");
			stringBuilder.Append("[/WINDOWPROTECT]\n");
			return stringBuilder.ToString();
		}

		// Token: 0x06001B6C RID: 7020 RVA: 0x000604F6 File Offset: 0x0005E6F6
		public override void Serialize(ILittleEndianOutput out1)
		{
			out1.WriteShort(this._options);
		}

		// Token: 0x1700080C RID: 2060
		// (get) Token: 0x06001B6D RID: 7021 RVA: 0x00060504 File Offset: 0x0005E704
		protected override int DataSize
		{
			get
			{
				return 2;
			}
		}

		// Token: 0x1700080D RID: 2061
		// (get) Token: 0x06001B6E RID: 7022 RVA: 0x00060507 File Offset: 0x0005E707
		public override short Sid
		{
			get
			{
				return 25;
			}
		}

		// Token: 0x04000FDE RID: 4062
		public const short sid = 25;

		// Token: 0x04000FDF RID: 4063
		private static BitField settingsProtectedFlag = BitFieldFactory.GetInstance(1);

		// Token: 0x04000FE0 RID: 4064
		private int _options;
	}
}
