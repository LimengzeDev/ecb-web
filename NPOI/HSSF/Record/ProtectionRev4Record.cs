using System;
using System.Text;
using NPOI.Util;

namespace NPOI.HSSF.Record
{
	// Token: 0x0200029A RID: 666
	public class ProtectionRev4Record : StandardRecord
	{
		// Token: 0x06001905 RID: 6405 RVA: 0x0005848C File Offset: 0x0005668C
		public ProtectionRev4Record(short options)
		{
			this._options = options;
		}

		// Token: 0x06001906 RID: 6406 RVA: 0x0005849B File Offset: 0x0005669B
		public ProtectionRev4Record(bool protect) : this(0)
		{
			this.Protect = protect;
		}

		// Token: 0x06001907 RID: 6407 RVA: 0x000584AB File Offset: 0x000566AB
		public ProtectionRev4Record(RecordInputStream in1) : this(in1.ReadShort())
		{
		}

		// Token: 0x1700073C RID: 1852
		// (get) Token: 0x06001908 RID: 6408 RVA: 0x000584B9 File Offset: 0x000566B9
		// (set) Token: 0x06001909 RID: 6409 RVA: 0x000584CB File Offset: 0x000566CB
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

		// Token: 0x0600190A RID: 6410 RVA: 0x000584E8 File Offset: 0x000566E8
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("[PROT4REV]\n");
			stringBuilder.Append("    .protect         = ").Append(this.Protect).Append("\n");
			stringBuilder.Append("[/PROT4REV]\n");
			return stringBuilder.ToString();
		}

		// Token: 0x0600190B RID: 6411 RVA: 0x0005853A File Offset: 0x0005673A
		public override void Serialize(ILittleEndianOutput out1)
		{
			out1.WriteShort((int)this._options);
		}

		// Token: 0x1700073D RID: 1853
		// (get) Token: 0x0600190C RID: 6412 RVA: 0x00058548 File Offset: 0x00056748
		protected override int DataSize
		{
			get
			{
				return 2;
			}
		}

		// Token: 0x1700073E RID: 1854
		// (get) Token: 0x0600190D RID: 6413 RVA: 0x0005854B File Offset: 0x0005674B
		public override short Sid
		{
			get
			{
				return 431;
			}
		}

		// Token: 0x04000EA1 RID: 3745
		public const short sid = 431;

		// Token: 0x04000EA2 RID: 3746
		private static BitField protectedFlag = BitFieldFactory.GetInstance(1);

		// Token: 0x04000EA3 RID: 3747
		private short _options;
	}
}
