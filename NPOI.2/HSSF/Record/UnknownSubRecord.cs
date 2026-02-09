using System;
using System.Text;
using NPOI.Util;
using NPOI.Util.IO;

namespace NPOI.HSSF.Record
{
	// Token: 0x02000323 RID: 803
	public class UnknownSubRecord : SubRecord
	{
		// Token: 0x06001DAB RID: 7595 RVA: 0x000552BC File Offset: 0x000534BC
		public UnknownSubRecord(LittleEndianInput in1, int sid, int size)
		{
			this._sid = sid;
			byte[] array = new byte[size];
			in1.ReadFully(array);
			this._data = array;
		}

		// Token: 0x17000882 RID: 2178
		// (get) Token: 0x06001DAC RID: 7596 RVA: 0x000552EB File Offset: 0x000534EB
		public override int DataSize
		{
			get
			{
				return this._data.Length;
			}
		}

		// Token: 0x17000883 RID: 2179
		// (get) Token: 0x06001DAD RID: 7597 RVA: 0x000552F5 File Offset: 0x000534F5
		public override short Sid
		{
			get
			{
				return (short)this._sid;
			}
		}

		// Token: 0x06001DAE RID: 7598 RVA: 0x000552FE File Offset: 0x000534FE
		public override void Serialize(LittleEndianOutput out1)
		{
			out1.WriteShort(this._sid);
			out1.WriteShort(this._data.Length);
			out1.Write(this._data);
		}

		// Token: 0x06001DAF RID: 7599 RVA: 0x00055326 File Offset: 0x00053526
		public override object Clone()
		{
			return this;
		}

		// Token: 0x06001DB0 RID: 7600 RVA: 0x0005532C File Offset: 0x0005352C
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

		// Token: 0x04000E21 RID: 3617
		private int _sid;

		// Token: 0x04000E22 RID: 3618
		private byte[] _data;
	}
}
