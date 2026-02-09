using System;
using System.Text;
using NPOI.Util;

namespace NPOI.HSSF.Record
{
	// Token: 0x02000275 RID: 629
	public class InterfaceHdrRecord : StandardRecord
	{
		// Token: 0x06001784 RID: 6020 RVA: 0x00053B4B File Offset: 0x00051D4B
		public InterfaceHdrRecord(int codePage)
		{
			this._codepage = codePage;
		}

		// Token: 0x06001785 RID: 6021 RVA: 0x00053B5A File Offset: 0x00051D5A
		public InterfaceHdrRecord(RecordInputStream in1)
		{
			this._codepage = (int)in1.ReadShort();
		}

		// Token: 0x06001786 RID: 6022 RVA: 0x00053B70 File Offset: 0x00051D70
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("[INTERFACEHDR]\n");
			stringBuilder.Append("    .codepage        = ").Append(StringUtil.ToHexString(this._codepage)).Append("\n");
			stringBuilder.Append("[/INTERFACEHDR]\n");
			return stringBuilder.ToString();
		}

		// Token: 0x06001787 RID: 6023 RVA: 0x00053BC7 File Offset: 0x00051DC7
		public override void Serialize(ILittleEndianOutput out1)
		{
			out1.WriteShort(this._codepage);
		}

		// Token: 0x170006A5 RID: 1701
		// (get) Token: 0x06001788 RID: 6024 RVA: 0x00053BD5 File Offset: 0x00051DD5
		protected override int DataSize
		{
			get
			{
				return 2;
			}
		}

		// Token: 0x170006A6 RID: 1702
		// (get) Token: 0x06001789 RID: 6025 RVA: 0x00053BD8 File Offset: 0x00051DD8
		public override short Sid
		{
			get
			{
				return 225;
			}
		}

		// Token: 0x04000DC6 RID: 3526
		public const short sid = 225;

		// Token: 0x04000DC7 RID: 3527
		public const short CODEPAGE = 1200;

		// Token: 0x04000DC8 RID: 3528
		private int _codepage;
	}
}
