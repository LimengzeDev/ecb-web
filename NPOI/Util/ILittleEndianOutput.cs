using System;

namespace NPOI.Util
{
	// Token: 0x02000239 RID: 569
	public interface ILittleEndianOutput
	{
		// Token: 0x06001474 RID: 5236
		void WriteByte(int v);

		// Token: 0x06001475 RID: 5237
		void WriteShort(int v);

		// Token: 0x06001476 RID: 5238
		void WriteInt(int v);

		// Token: 0x06001477 RID: 5239
		void WriteLong(long v);

		// Token: 0x06001478 RID: 5240
		void WriteDouble(double v);

		// Token: 0x06001479 RID: 5241
		void Write(byte[] b);

		// Token: 0x0600147A RID: 5242
		void Write(byte[] b, int offset, int len);
	}
}
