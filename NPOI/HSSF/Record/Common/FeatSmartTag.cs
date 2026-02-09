using System;
using System.Text;
using NPOI.Util;

namespace NPOI.HSSF.Record.Common
{
	// Token: 0x020000F1 RID: 241
	public class FeatSmartTag : SharedFeature
	{
		// Token: 0x06000615 RID: 1557 RVA: 0x00015B4A File Offset: 0x00013D4A
		public FeatSmartTag()
		{
			this.data = new byte[0];
		}

		// Token: 0x06000616 RID: 1558 RVA: 0x00015B5E File Offset: 0x00013D5E
		public FeatSmartTag(RecordInputStream in1)
		{
			this.data = in1.ReadRemainder();
		}

		// Token: 0x06000617 RID: 1559 RVA: 0x00015B74 File Offset: 0x00013D74
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(" [FEATURE SMART TAGS]\n");
			stringBuilder.Append(" [/FEATURE SMART TAGS]\n");
			return stringBuilder.ToString();
		}

		// Token: 0x170001C4 RID: 452
		// (get) Token: 0x06000618 RID: 1560 RVA: 0x00015BA5 File Offset: 0x00013DA5
		public int DataSize
		{
			get
			{
				return this.data.Length;
			}
		}

		// Token: 0x06000619 RID: 1561 RVA: 0x00015BAF File Offset: 0x00013DAF
		public void Serialize(ILittleEndianOutput out1)
		{
			out1.Write(this.data);
		}

		// Token: 0x0400042A RID: 1066
		private byte[] data;
	}
}
