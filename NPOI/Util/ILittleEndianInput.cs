using System;

namespace NPOI.Util
{
	// Token: 0x020000F7 RID: 247
	public interface ILittleEndianInput
	{
		// Token: 0x0600065E RID: 1630
		int Available();

		// Token: 0x0600065F RID: 1631
		int ReadByte();

		// Token: 0x06000660 RID: 1632
		int ReadUByte();

		// Token: 0x06000661 RID: 1633
		short ReadShort();

		// Token: 0x06000662 RID: 1634
		int ReadUShort();

		// Token: 0x06000663 RID: 1635
		int ReadInt();

		// Token: 0x06000664 RID: 1636
		long ReadLong();

		// Token: 0x06000665 RID: 1637
		double ReadDouble();

		// Token: 0x06000666 RID: 1638
		void ReadFully(byte[] buf);

		// Token: 0x06000667 RID: 1639
		void ReadFully(byte[] buf, int off, int len);
	}
}
