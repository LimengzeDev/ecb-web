using System;
using System.Text;
using NPOI.HSSF.Record.Common;
using NPOI.Util;

namespace NPOI.HSSF.Record
{
	// Token: 0x020000F9 RID: 249
	public class FeatHdrRecord : StandardRecord
	{
		// Token: 0x06000673 RID: 1651 RVA: 0x00016EBB File Offset: 0x000150BB
		public FeatHdrRecord()
		{
			this.futureHeader = new FtrHeader();
			this.futureHeader.RecordType = 2151;
		}

		// Token: 0x170001D8 RID: 472
		// (get) Token: 0x06000674 RID: 1652 RVA: 0x00016EDE File Offset: 0x000150DE
		public override short Sid
		{
			get
			{
				return 2151;
			}
		}

		// Token: 0x06000675 RID: 1653 RVA: 0x00016EE8 File Offset: 0x000150E8
		public FeatHdrRecord(RecordInputStream in1)
		{
			this.futureHeader = new FtrHeader(in1);
			this.isf_sharedFeatureType = (int)in1.ReadShort();
			this.reserved = (byte)in1.ReadByte();
			this.cbHdrData = (long)in1.ReadInt();
			this.rgbHdrData = in1.ReadRemainder();
		}

		// Token: 0x06000676 RID: 1654 RVA: 0x00016F3C File Offset: 0x0001513C
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("[FEATURE HEADER]\n");
			stringBuilder.Append("[/FEATURE HEADER]\n");
			return stringBuilder.ToString();
		}

		// Token: 0x06000677 RID: 1655 RVA: 0x00016F6D File Offset: 0x0001516D
		public override void Serialize(ILittleEndianOutput out1)
		{
			this.futureHeader.Serialize(out1);
			out1.WriteShort(this.isf_sharedFeatureType);
			out1.WriteByte((int)this.reserved);
			out1.WriteInt((int)this.cbHdrData);
			out1.Write(this.rgbHdrData);
		}

		// Token: 0x170001D9 RID: 473
		// (get) Token: 0x06000678 RID: 1656 RVA: 0x00016FAC File Offset: 0x000151AC
		protected override int DataSize
		{
			get
			{
				return 19 + this.rgbHdrData.Length;
			}
		}

		// Token: 0x06000679 RID: 1657 RVA: 0x00016FB9 File Offset: 0x000151B9
		public override object Clone()
		{
			return base.CloneViaReserialise();
		}

		// Token: 0x04000444 RID: 1092
		public const int SHAREDFEATURES_ISFPROTECTION = 2;

		// Token: 0x04000445 RID: 1093
		public const int SHAREDFEATURES_ISFFEC2 = 3;

		// Token: 0x04000446 RID: 1094
		public const int SHAREDFEATURES_ISFFACTOID = 4;

		// Token: 0x04000447 RID: 1095
		public const int SHAREDFEATURES_ISFLIST = 5;

		// Token: 0x04000448 RID: 1096
		public const short sid = 2151;

		// Token: 0x04000449 RID: 1097
		private FtrHeader futureHeader;

		// Token: 0x0400044A RID: 1098
		private int isf_sharedFeatureType;

		// Token: 0x0400044B RID: 1099
		private byte reserved;

		// Token: 0x0400044C RID: 1100
		private long cbHdrData;

		// Token: 0x0400044D RID: 1101
		private byte[] rgbHdrData;
	}
}
