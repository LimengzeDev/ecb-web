using System;
using System.Text;
using NPOI.Util;

namespace NPOI.HSSF.Record
{
	// Token: 0x020002B8 RID: 696
	public class EndSubRecord : SubRecord
	{
		// Token: 0x06001A61 RID: 6753 RVA: 0x0005CF5B File Offset: 0x0005B15B
		public EndSubRecord()
		{
		}

		// Token: 0x06001A62 RID: 6754 RVA: 0x0005CF63 File Offset: 0x0005B163
		public EndSubRecord(ILittleEndianInput in1, int size)
		{
			if ((size & 255) != 0)
			{
				throw new RecordFormatException("Unexpected size (" + size + ")");
			}
		}

		// Token: 0x170007A9 RID: 1961
		// (get) Token: 0x06001A63 RID: 6755 RVA: 0x0005CF8F File Offset: 0x0005B18F
		public override bool IsTerminating
		{
			get
			{
				return true;
			}
		}

		// Token: 0x06001A64 RID: 6756 RVA: 0x0005CF94 File Offset: 0x0005B194
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("[ftEnd]\n");
			stringBuilder.Append("[/ftEnd]\n");
			return stringBuilder.ToString();
		}

		// Token: 0x06001A65 RID: 6757 RVA: 0x0005CFC5 File Offset: 0x0005B1C5
		public override void Serialize(ILittleEndianOutput out1)
		{
			out1.WriteShort(0);
			out1.WriteShort(0);
		}

		// Token: 0x170007AA RID: 1962
		// (get) Token: 0x06001A66 RID: 6758 RVA: 0x0005CFD5 File Offset: 0x0005B1D5
		public override int DataSize
		{
			get
			{
				return 0;
			}
		}

		// Token: 0x170007AB RID: 1963
		// (get) Token: 0x06001A67 RID: 6759 RVA: 0x0005CFD8 File Offset: 0x0005B1D8
		public override short Sid
		{
			get
			{
				return 0;
			}
		}

		// Token: 0x06001A68 RID: 6760 RVA: 0x0005CFDC File Offset: 0x0005B1DC
		public override object Clone()
		{
			return new EndSubRecord();
		}

		// Token: 0x04000F4F RID: 3919
		public const short sid = 0;

		// Token: 0x04000F50 RID: 3920
		private const int ENCODED_SIZE = 0;
	}
}
