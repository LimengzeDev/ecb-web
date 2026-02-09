using System;
using System.Text;
using NPOI.Util;

namespace NPOI.HSSF.Record
{
	// Token: 0x02000103 RID: 259
	public class InterfaceEndRecord : Record
	{
		// Token: 0x06000942 RID: 2370 RVA: 0x00016030 File Offset: 0x00014230
		public InterfaceEndRecord()
		{
		}

		// Token: 0x06000943 RID: 2371 RVA: 0x00016038 File Offset: 0x00014238
		public InterfaceEndRecord(RecordInputStream in1)
		{
		}

		// Token: 0x06000944 RID: 2372 RVA: 0x00016040 File Offset: 0x00014240
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("[INTERFACEEND]\n");
			stringBuilder.Append("[/INTERFACEEND]\n");
			return stringBuilder.ToString();
		}

		// Token: 0x06000945 RID: 2373 RVA: 0x00016071 File Offset: 0x00014271
		public override int Serialize(int offset, byte[] data)
		{
			LittleEndian.PutShort(data, offset, 226);
			LittleEndian.PutShort(data, 2 + offset, 0);
			return this.RecordSize;
		}

		// Token: 0x17000311 RID: 785
		// (get) Token: 0x06000946 RID: 2374 RVA: 0x0001608F File Offset: 0x0001428F
		public override int RecordSize
		{
			get
			{
				return 4;
			}
		}

		// Token: 0x17000312 RID: 786
		// (get) Token: 0x06000947 RID: 2375 RVA: 0x00016092 File Offset: 0x00014292
		public override short Sid
		{
			get
			{
				return 226;
			}
		}

		// Token: 0x040003CA RID: 970
		public const short sid = 226;
	}
}
