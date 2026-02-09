using System;
using System.Text;
using NPOI.Util;
using NPOI.Util.IO;

namespace NPOI.HSSF.Record
{
	// Token: 0x020002BF RID: 703
	public class ProtectRecord : StandardRecord
	{
		// Token: 0x060019B6 RID: 6582 RVA: 0x00048578 File Offset: 0x00046778
		public ProtectRecord(short options)
		{
			this._options = options;
		}

		// Token: 0x060019B7 RID: 6583 RVA: 0x00048587 File Offset: 0x00046787
		public ProtectRecord(RecordInputStream in1) : this(in1.ReadShort())
		{
		}

		// Token: 0x060019B8 RID: 6584 RVA: 0x00048595 File Offset: 0x00046795
		public ProtectRecord(bool isProtected) : this(0)
		{
			this.Protect = isProtected;
		}

		// Token: 0x1700075A RID: 1882
		// (get) Token: 0x060019B9 RID: 6585 RVA: 0x000485A5 File Offset: 0x000467A5
		// (set) Token: 0x060019BA RID: 6586 RVA: 0x000485B7 File Offset: 0x000467B7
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

		// Token: 0x060019BB RID: 6587 RVA: 0x000485D4 File Offset: 0x000467D4
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("[PROTECT]\n");
			stringBuilder.Append("    .options = ").Append(HexDump.ShortToHex((int)this._options)).Append("\n");
			stringBuilder.Append("[/PROTECT]\n");
			return stringBuilder.ToString();
		}

		// Token: 0x060019BC RID: 6588 RVA: 0x0004862B File Offset: 0x0004682B
		public override void Serialize(LittleEndianOutput out1)
		{
			out1.WriteShort((int)this._options);
		}

		// Token: 0x1700075B RID: 1883
		// (get) Token: 0x060019BD RID: 6589 RVA: 0x00048639 File Offset: 0x00046839
		protected override int DataSize
		{
			get
			{
				return 2;
			}
		}

		// Token: 0x1700075C RID: 1884
		// (get) Token: 0x060019BE RID: 6590 RVA: 0x0004863C File Offset: 0x0004683C
		public override short Sid
		{
			get
			{
				return 18;
			}
		}

		// Token: 0x060019BF RID: 6591 RVA: 0x00048640 File Offset: 0x00046840
		public override object Clone()
		{
			return new ProtectRecord(this._options);
		}

		// Token: 0x04000C2A RID: 3114
		public const short sid = 18;

		// Token: 0x04000C2B RID: 3115
		private static BitField protectFlag = BitFieldFactory.GetInstance(1);

		// Token: 0x04000C2C RID: 3116
		private short _options;
	}
}
