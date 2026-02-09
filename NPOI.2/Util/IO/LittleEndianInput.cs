using System;

namespace NPOI.Util.IO
{
	// Token: 0x02000121 RID: 289
	public interface LittleEndianInput
	{
		// Token: 0x06000A32 RID: 2610
		int Available();

		// Token: 0x06000A33 RID: 2611
		int ReadByte();

		// Token: 0x06000A34 RID: 2612
		int ReadUByte();

		// Token: 0x06000A35 RID: 2613
		short ReadShort();

		// Token: 0x06000A36 RID: 2614
		int ReadUShort();

		// Token: 0x06000A37 RID: 2615
		int ReadInt();

		// Token: 0x06000A38 RID: 2616
		long ReadLong();

		// Token: 0x06000A39 RID: 2617
		double ReadDouble();

		// Token: 0x06000A3A RID: 2618
		void ReadFully(byte[] buf);

		// Token: 0x06000A3B RID: 2619
		void ReadFully(byte[] buf, int off, int len);
	}
}
