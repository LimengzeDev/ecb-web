using System;
using System.Text;
using NPOI.Util;

namespace NPOI.HSSF.Record.Common
{
	// Token: 0x020000F2 RID: 242
	public class FtrHeader
	{
		// Token: 0x0600061A RID: 1562 RVA: 0x00015BBD File Offset: 0x00013DBD
		public FtrHeader()
		{
			this.reserved = new byte[8];
		}

		// Token: 0x0600061B RID: 1563 RVA: 0x00015BD1 File Offset: 0x00013DD1
		public FtrHeader(RecordInputStream in1)
		{
			this.recordType = in1.ReadShort();
			this.grbitFrt = in1.ReadShort();
			this.reserved = new byte[8];
			in1.Read(this.reserved, 0, 8);
		}

		// Token: 0x0600061C RID: 1564 RVA: 0x00015C0C File Offset: 0x00013E0C
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(" [FUTURE HEADER]\n");
			stringBuilder.Append("   type " + this.recordType);
			stringBuilder.Append("   flags " + this.grbitFrt);
			stringBuilder.Append(" [/FUTURE HEADER]\n");
			return stringBuilder.ToString();
		}

		// Token: 0x0600061D RID: 1565 RVA: 0x00015C75 File Offset: 0x00013E75
		public void Serialize(ILittleEndianOutput out1)
		{
			out1.WriteShort((int)this.recordType);
			out1.WriteShort((int)this.grbitFrt);
			out1.Write(this.reserved);
		}

		// Token: 0x0600061E RID: 1566 RVA: 0x00015C9B File Offset: 0x00013E9B
		public static int GetDataSize()
		{
			return 12;
		}

		// Token: 0x170001C5 RID: 453
		// (get) Token: 0x0600061F RID: 1567 RVA: 0x00015C9F File Offset: 0x00013E9F
		// (set) Token: 0x06000620 RID: 1568 RVA: 0x00015CA7 File Offset: 0x00013EA7
		public short RecordType
		{
			get
			{
				return this.recordType;
			}
			set
			{
				this.recordType = value;
			}
		}

		// Token: 0x170001C6 RID: 454
		// (get) Token: 0x06000621 RID: 1569 RVA: 0x00015CB0 File Offset: 0x00013EB0
		// (set) Token: 0x06000622 RID: 1570 RVA: 0x00015CB8 File Offset: 0x00013EB8
		public short GrbitFrt
		{
			get
			{
				return this.grbitFrt;
			}
			set
			{
				this.grbitFrt = value;
			}
		}

		// Token: 0x170001C7 RID: 455
		// (get) Token: 0x06000623 RID: 1571 RVA: 0x00015CC1 File Offset: 0x00013EC1
		// (set) Token: 0x06000624 RID: 1572 RVA: 0x00015CC9 File Offset: 0x00013EC9
		public byte[] GetReserved
		{
			get
			{
				return this.reserved;
			}
			set
			{
				this.reserved = value;
			}
		}

		// Token: 0x0400042B RID: 1067
		private short recordType;

		// Token: 0x0400042C RID: 1068
		private short grbitFrt;

		// Token: 0x0400042D RID: 1069
		private byte[] reserved;
	}
}
