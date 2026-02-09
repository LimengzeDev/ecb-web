using System;
using System.Text;
using NPOI.Util;

namespace NPOI.HSSF.Record
{
	// Token: 0x020002C8 RID: 712
	public class UserSViewEnd : StandardRecord
	{
		// Token: 0x06001B23 RID: 6947 RVA: 0x0005FC63 File Offset: 0x0005DE63
		public UserSViewEnd(byte[] data)
		{
			this._rawData = data;
		}

		// Token: 0x06001B24 RID: 6948 RVA: 0x0005FC72 File Offset: 0x0005DE72
		public UserSViewEnd(RecordInputStream in1)
		{
			this._rawData = in1.ReadRemainder();
		}

		// Token: 0x06001B25 RID: 6949 RVA: 0x0005FC86 File Offset: 0x0005DE86
		public override void Serialize(ILittleEndianOutput out1)
		{
			out1.Write(this._rawData);
		}

		// Token: 0x170007F1 RID: 2033
		// (get) Token: 0x06001B26 RID: 6950 RVA: 0x0005FC94 File Offset: 0x0005DE94
		protected override int DataSize
		{
			get
			{
				return this._rawData.Length;
			}
		}

		// Token: 0x170007F2 RID: 2034
		// (get) Token: 0x06001B27 RID: 6951 RVA: 0x0005FC9E File Offset: 0x0005DE9E
		public override short Sid
		{
			get
			{
				return 427;
			}
		}

		// Token: 0x06001B28 RID: 6952 RVA: 0x0005FCA8 File Offset: 0x0005DEA8
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("[").Append("USERSVIEWEND").Append("] (0x");
			stringBuilder.Append(StringUtil.ToHexString(427).ToUpper() + ")\n");
			stringBuilder.Append("  rawData=").Append(HexDump.ToHex(this._rawData)).Append("\n");
			stringBuilder.Append("[/").Append("USERSVIEWEND").Append("]\n");
			return stringBuilder.ToString();
		}

		// Token: 0x06001B29 RID: 6953 RVA: 0x0005FD47 File Offset: 0x0005DF47
		public override object Clone()
		{
			return base.CloneViaReserialise();
		}

		// Token: 0x04000FC6 RID: 4038
		public const short sid = 427;

		// Token: 0x04000FC7 RID: 4039
		private byte[] _rawData;
	}
}
