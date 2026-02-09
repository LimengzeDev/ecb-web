using System;
using System.Text;
using NPOI.Util;

namespace NPOI.HSSF.Record
{
	// Token: 0x020002C7 RID: 711
	public class UserSViewBegin : StandardRecord
	{
		// Token: 0x06001B1B RID: 6939 RVA: 0x0005FB52 File Offset: 0x0005DD52
		public UserSViewBegin(byte[] data)
		{
			this._rawData = data;
		}

		// Token: 0x06001B1C RID: 6940 RVA: 0x0005FB61 File Offset: 0x0005DD61
		public UserSViewBegin(RecordInputStream in1)
		{
			this._rawData = in1.ReadRemainder();
		}

		// Token: 0x06001B1D RID: 6941 RVA: 0x0005FB75 File Offset: 0x0005DD75
		public override void Serialize(ILittleEndianOutput out1)
		{
			out1.Write(this._rawData);
		}

		// Token: 0x170007EE RID: 2030
		// (get) Token: 0x06001B1E RID: 6942 RVA: 0x0005FB83 File Offset: 0x0005DD83
		protected override int DataSize
		{
			get
			{
				return this._rawData.Length;
			}
		}

		// Token: 0x170007EF RID: 2031
		// (get) Token: 0x06001B1F RID: 6943 RVA: 0x0005FB8D File Offset: 0x0005DD8D
		public override short Sid
		{
			get
			{
				return 426;
			}
		}

		// Token: 0x170007F0 RID: 2032
		// (get) Token: 0x06001B20 RID: 6944 RVA: 0x0005FB94 File Offset: 0x0005DD94
		public byte[] Guid
		{
			get
			{
				byte[] array = new byte[16];
				Array.Copy(this._rawData, 0, array, 0, array.Length);
				return array;
			}
		}

		// Token: 0x06001B21 RID: 6945 RVA: 0x0005FBBC File Offset: 0x0005DDBC
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("[").Append("USERSVIEWBEGIN").Append("] (0x");
			stringBuilder.Append(StringUtil.ToHexString(426).ToUpper() + ")\n");
			stringBuilder.Append("  rawData=").Append(HexDump.ToHex(this._rawData)).Append("\n");
			stringBuilder.Append("[/").Append("USERSVIEWBEGIN").Append("]\n");
			return stringBuilder.ToString();
		}

		// Token: 0x06001B22 RID: 6946 RVA: 0x0005FC5B File Offset: 0x0005DE5B
		public override object Clone()
		{
			return base.CloneViaReserialise();
		}

		// Token: 0x04000FC4 RID: 4036
		public const short sid = 426;

		// Token: 0x04000FC5 RID: 4037
		private byte[] _rawData;
	}
}
