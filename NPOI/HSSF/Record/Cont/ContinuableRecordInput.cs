using System;
using NPOI.Util;

namespace NPOI.HSSF.Record.Cont
{
	// Token: 0x020000F8 RID: 248
	public class ContinuableRecordInput : ILittleEndianInput
	{
		// Token: 0x06000668 RID: 1640 RVA: 0x00016D40 File Offset: 0x00014F40
		public ContinuableRecordInput(RecordInputStream in1)
		{
			this._in = in1;
		}

		// Token: 0x06000669 RID: 1641 RVA: 0x00016D4F File Offset: 0x00014F4F
		public int Available()
		{
			return this._in.Available();
		}

		// Token: 0x0600066A RID: 1642 RVA: 0x00016D5C File Offset: 0x00014F5C
		public int ReadByte()
		{
			return this._in.ReadByte();
		}

		// Token: 0x0600066B RID: 1643 RVA: 0x00016D69 File Offset: 0x00014F69
		public int ReadUByte()
		{
			return this._in.ReadUByte();
		}

		// Token: 0x0600066C RID: 1644 RVA: 0x00016D76 File Offset: 0x00014F76
		public short ReadShort()
		{
			return this._in.ReadShort();
		}

		// Token: 0x0600066D RID: 1645 RVA: 0x00016D84 File Offset: 0x00014F84
		public int ReadUShort()
		{
			int num = this.ReadUByte();
			int num2 = this.ReadUByte();
			return (num2 << 8) + num;
		}

		// Token: 0x0600066E RID: 1646 RVA: 0x00016DA4 File Offset: 0x00014FA4
		public int ReadInt()
		{
			int num = this._in.ReadUByte();
			int num2 = this._in.ReadUByte();
			int num3 = this._in.ReadUByte();
			int num4 = this._in.ReadUByte();
			return (num4 << 24) + (num3 << 16) + (num2 << 8) + num;
		}

		// Token: 0x0600066F RID: 1647 RVA: 0x00016DF0 File Offset: 0x00014FF0
		public long ReadLong()
		{
			int num = this._in.ReadUByte();
			int num2 = this._in.ReadUByte();
			int num3 = this._in.ReadUByte();
			int num4 = this._in.ReadUByte();
			int num5 = this._in.ReadUByte();
			int num6 = this._in.ReadUByte();
			int num7 = this._in.ReadUByte();
			int num8 = this._in.ReadUByte();
			return ((long)num8 << 56) + ((long)num7 << 48) + ((long)num6 << 40) + ((long)num5 << 32) + ((long)num4 << 24) + (long)((long)num3 << 16) + (long)((long)num2 << 8) + (long)num;
		}

		// Token: 0x06000670 RID: 1648 RVA: 0x00016E90 File Offset: 0x00015090
		public double ReadDouble()
		{
			return this._in.ReadDouble();
		}

		// Token: 0x06000671 RID: 1649 RVA: 0x00016E9D File Offset: 0x0001509D
		public void ReadFully(byte[] buf)
		{
			this._in.ReadFully(buf);
		}

		// Token: 0x06000672 RID: 1650 RVA: 0x00016EAB File Offset: 0x000150AB
		public void ReadFully(byte[] buf, int off, int len)
		{
			this._in.ReadFully(buf, off, len);
		}

		// Token: 0x04000443 RID: 1091
		private RecordInputStream _in;
	}
}
