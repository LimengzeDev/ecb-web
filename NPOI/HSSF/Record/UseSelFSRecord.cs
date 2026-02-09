using System;
using System.Text;
using NPOI.Util;

namespace NPOI.HSSF.Record
{
	// Token: 0x020002C9 RID: 713
	public class UseSelFSRecord : StandardRecord
	{
		// Token: 0x06001B2A RID: 6954 RVA: 0x0005FD4F File Offset: 0x0005DF4F
		public UseSelFSRecord(int options)
		{
			this._options = options;
		}

		// Token: 0x06001B2B RID: 6955 RVA: 0x0005FD5E File Offset: 0x0005DF5E
		public UseSelFSRecord(RecordInputStream in1) : this(in1.ReadUShort())
		{
		}

		// Token: 0x06001B2C RID: 6956 RVA: 0x0005FD6C File Offset: 0x0005DF6C
		public UseSelFSRecord(bool b) : this(0)
		{
			this._options = UseSelFSRecord.useNaturalLanguageFormulasFlag.SetBoolean(this._options, b);
		}

		// Token: 0x06001B2D RID: 6957 RVA: 0x0005FD8C File Offset: 0x0005DF8C
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("[USESELFS]\n");
			stringBuilder.Append("    .flag            = ").Append(HexDump.ShortToHex(this._options)).Append("\n");
			stringBuilder.Append("[/USESELFS]\n");
			return stringBuilder.ToString();
		}

		// Token: 0x06001B2E RID: 6958 RVA: 0x0005FDE3 File Offset: 0x0005DFE3
		public override void Serialize(ILittleEndianOutput out1)
		{
			out1.WriteShort(this._options);
		}

		// Token: 0x170007F3 RID: 2035
		// (get) Token: 0x06001B2F RID: 6959 RVA: 0x0005FDF1 File Offset: 0x0005DFF1
		protected override int DataSize
		{
			get
			{
				return 2;
			}
		}

		// Token: 0x170007F4 RID: 2036
		// (get) Token: 0x06001B30 RID: 6960 RVA: 0x0005FDF4 File Offset: 0x0005DFF4
		public override short Sid
		{
			get
			{
				return 352;
			}
		}

		// Token: 0x04000FC8 RID: 4040
		public const short sid = 352;

		// Token: 0x04000FC9 RID: 4041
		private static BitField useNaturalLanguageFormulasFlag = BitFieldFactory.GetInstance(1);

		// Token: 0x04000FCA RID: 4042
		private int _options;
	}
}
