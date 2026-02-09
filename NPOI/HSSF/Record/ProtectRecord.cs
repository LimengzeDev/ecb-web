using System;
using System.Text;
using NPOI.Util;

namespace NPOI.HSSF.Record
{
	// Token: 0x0200029B RID: 667
	public class ProtectRecord : StandardRecord
	{
		// Token: 0x0600190F RID: 6415 RVA: 0x0005855F File Offset: 0x0005675F
		public ProtectRecord(short options)
		{
			this._options = options;
		}

		// Token: 0x06001910 RID: 6416 RVA: 0x0005856E File Offset: 0x0005676E
		public ProtectRecord(RecordInputStream in1) : this(in1.ReadShort())
		{
		}

		// Token: 0x06001911 RID: 6417 RVA: 0x0005857C File Offset: 0x0005677C
		public ProtectRecord(bool isProtected) : this(0)
		{
			this.Protect = isProtected;
		}

		// Token: 0x1700073F RID: 1855
		// (get) Token: 0x06001912 RID: 6418 RVA: 0x0005858C File Offset: 0x0005678C
		// (set) Token: 0x06001913 RID: 6419 RVA: 0x0005859E File Offset: 0x0005679E
		public bool Protect
		{
			get
			{
				return ProtectRecord.protectFlag.IsSet((int)this._options);
			}
			set
			{
				this._options = (short)ProtectRecord.protectFlag.SetBoolean((int)this._options, value);
			}
		}

		// Token: 0x06001914 RID: 6420 RVA: 0x000585B8 File Offset: 0x000567B8
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("[PROTECT]\n");
			stringBuilder.Append("    .options = ").Append(HexDump.ShortToHex((int)this._options)).Append("\n");
			stringBuilder.Append("[/PROTECT]\n");
			return stringBuilder.ToString();
		}

		// Token: 0x06001915 RID: 6421 RVA: 0x0005860F File Offset: 0x0005680F
		public override void Serialize(ILittleEndianOutput out1)
		{
			out1.WriteShort((int)this._options);
		}

		// Token: 0x17000740 RID: 1856
		// (get) Token: 0x06001916 RID: 6422 RVA: 0x0005861D File Offset: 0x0005681D
		protected override int DataSize
		{
			get
			{
				return 2;
			}
		}

		// Token: 0x17000741 RID: 1857
		// (get) Token: 0x06001917 RID: 6423 RVA: 0x00058620 File Offset: 0x00056820
		public override short Sid
		{
			get
			{
				return 18;
			}
		}

		// Token: 0x06001918 RID: 6424 RVA: 0x00058624 File Offset: 0x00056824
		public override object Clone()
		{
			return new ProtectRecord(this._options);
		}

		// Token: 0x04000EA4 RID: 3748
		public const short sid = 18;

		// Token: 0x04000EA5 RID: 3749
		private static BitField protectFlag = BitFieldFactory.GetInstance(1);

		// Token: 0x04000EA6 RID: 3750
		private short _options;
	}
}
