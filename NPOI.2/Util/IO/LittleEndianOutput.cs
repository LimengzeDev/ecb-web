using System;

namespace NPOI.Util.IO
{
	// Token: 0x020000E9 RID: 233
	public interface LittleEndianOutput
	{
		// Token: 0x060007FF RID: 2047
		void WriteByte(int v);

		// Token: 0x06000800 RID: 2048
		void WriteShort(int v);

		// Token: 0x06000801 RID: 2049
		void WriteInt(int v);

		// Token: 0x06000802 RID: 2050
		void WriteLong(long v);

		// Token: 0x06000803 RID: 2051
		void WriteDouble(double v);

		// Token: 0x06000804 RID: 2052
		void Write(byte[] b);

		// Token: 0x06000805 RID: 2053
		void Write(byte[] b, int offset, int len);
	}
}
