using System;
using System.Text;
using NPOI.Util;

namespace NPOI.HSSF.Record
{
	// Token: 0x020002BE RID: 702
	public class UnknownSubRecord : SubRecord
	{
		// Token: 0x06001AA5 RID: 6821 RVA: 0x0005DD94 File Offset: 0x0005BF94
		public UnknownSubRecord(ILittleEndianInput in1, int sid, int size)
		{
			this._sid = sid;
			byte[] array = new byte[size];
			in1.ReadFully(array);
			this._data = array;
		}

		// Token: 0x170007C3 RID: 1987
		// (get) Token: 0x06001AA6 RID: 6822 RVA: 0x0005DDC3 File Offset: 0x0005BFC3
		public override int DataSize
		{
			get
			{
				return this._data.Length;
			}
		}

		// Token: 0x170007C4 RID: 1988
		// (get) Token: 0x06001AA7 RID: 6823 RVA: 0x0005DDCD File Offset: 0x0005BFCD
		public override short Sid
		{
			get
			{
				return (short)this._sid;
			}
		}

		// Token: 0x06001AA8 RID: 6824 RVA: 0x0005DDD6 File Offset: 0x0005BFD6
		public override void Serialize(ILittleEndianOutput out1)
		{
			out1.WriteShort(this._sid);
			out1.WriteShort(this._data.Length);
			out1.Write(this._data);
		}

		// Token: 0x06001AA9 RID: 6825 RVA: 0x0005DDFE File Offset: 0x0005BFFE
		public override object Clone()
		{
			return this;
		}

		// Token: 0x06001AAA RID: 6826 RVA: 0x0005DE04 File Offset: 0x0005C004
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder(64);
			stringBuilder.Append(base.GetType().Name).Append(" [");
			stringBuilder.Append("sid=").Append(HexDump.ShortToHex(this._sid));
			stringBuilder.Append(" size=").Append(this._data.Length);
			stringBuilder.Append(" : ").Append(HexDump.ToHex(this._data));
			stringBuilder.Append("]\n");
			return stringBuilder.ToString();
		}

		// Token: 0x04000F78 RID: 3960
		private int _sid;

		// Token: 0x04000F79 RID: 3961
		private byte[] _data;
	}
}
