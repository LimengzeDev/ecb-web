using System;
using System.Text;
using NPOI.HSSF.Record.Common;
using NPOI.SS.Util;
using NPOI.Util;

namespace NPOI.HSSF.Record
{
	// Token: 0x020000FA RID: 250
	public class FeatRecord : StandardRecord
	{
		// Token: 0x0600067A RID: 1658 RVA: 0x00016FC1 File Offset: 0x000151C1
		public FeatRecord()
		{
			this.futureHeader = new FtrHeader();
			this.futureHeader.RecordType = 2152;
		}

		// Token: 0x170001DA RID: 474
		// (get) Token: 0x0600067B RID: 1659 RVA: 0x00016FE4 File Offset: 0x000151E4
		public override short Sid
		{
			get
			{
				return 2152;
			}
		}

		// Token: 0x0600067C RID: 1660 RVA: 0x00016FEC File Offset: 0x000151EC
		public FeatRecord(RecordInputStream in1)
		{
			this.futureHeader = new FtrHeader(in1);
			this.isf_sharedFeatureType = (int)in1.ReadShort();
			this.reserved1 = (byte)in1.ReadByte();
			this.reserved2 = (long)in1.ReadInt();
			int num = in1.ReadUShort();
			this.cbFeatData = (long)in1.ReadInt();
			this.reserved3 = (int)in1.ReadShort();
			this.cellRefs = new CellRangeAddress[num];
			for (int i = 0; i < this.cellRefs.Length; i++)
			{
				this.cellRefs[i] = new CellRangeAddress(in1);
			}
			switch (this.isf_sharedFeatureType)
			{
			case 2:
				this.sharedFeature = new FeatProtection(in1);
				return;
			case 3:
				this.sharedFeature = new FeatFormulaErr2(in1);
				return;
			case 4:
				this.sharedFeature = new FeatSmartTag(in1);
				return;
			default:
				FeatRecord.logger.Log(7, "Unknown Shared Feature " + this.isf_sharedFeatureType + " found!");
				return;
			}
		}

		// Token: 0x0600067D RID: 1661 RVA: 0x000170E8 File Offset: 0x000152E8
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("[SHARED FEATURE]\n");
			stringBuilder.Append("[/SHARED FEATURE]\n");
			return stringBuilder.ToString();
		}

		// Token: 0x0600067E RID: 1662 RVA: 0x0001711C File Offset: 0x0001531C
		public override void Serialize(ILittleEndianOutput out1)
		{
			this.futureHeader.Serialize(out1);
			out1.WriteShort(this.isf_sharedFeatureType);
			out1.WriteByte((int)this.reserved1);
			out1.WriteInt((int)this.reserved2);
			out1.WriteShort(this.cellRefs.Length);
			out1.WriteInt((int)this.cbFeatData);
			out1.WriteShort(this.reserved3);
			for (int i = 0; i < this.cellRefs.Length; i++)
			{
				this.cellRefs[i].Serialize(out1);
			}
			this.sharedFeature.Serialize(out1);
		}

		// Token: 0x170001DB RID: 475
		// (get) Token: 0x0600067F RID: 1663 RVA: 0x000171AE File Offset: 0x000153AE
		protected override int DataSize
		{
			get
			{
				return 27 + this.cellRefs.Length * 8 + this.sharedFeature.DataSize;
			}
		}

		// Token: 0x170001DC RID: 476
		// (get) Token: 0x06000680 RID: 1664 RVA: 0x000171C9 File Offset: 0x000153C9
		public int Isf_sharedFeatureType
		{
			get
			{
				return this.isf_sharedFeatureType;
			}
		}

		// Token: 0x170001DD RID: 477
		// (get) Token: 0x06000681 RID: 1665 RVA: 0x000171D1 File Offset: 0x000153D1
		// (set) Token: 0x06000682 RID: 1666 RVA: 0x000171D9 File Offset: 0x000153D9
		public long CbFeatData
		{
			get
			{
				return this.cbFeatData;
			}
			set
			{
				this.cbFeatData = value;
			}
		}

		// Token: 0x170001DE RID: 478
		// (get) Token: 0x06000683 RID: 1667 RVA: 0x000171E2 File Offset: 0x000153E2
		// (set) Token: 0x06000684 RID: 1668 RVA: 0x000171EA File Offset: 0x000153EA
		public CellRangeAddress[] CellRefs
		{
			get
			{
				return this.cellRefs;
			}
			set
			{
				this.cellRefs = value;
			}
		}

		// Token: 0x170001DF RID: 479
		// (get) Token: 0x06000685 RID: 1669 RVA: 0x000171F3 File Offset: 0x000153F3
		// (set) Token: 0x06000686 RID: 1670 RVA: 0x000171FC File Offset: 0x000153FC
		public SharedFeature SharedFeature
		{
			get
			{
				return this.sharedFeature;
			}
			set
			{
				this.sharedFeature = value;
				if (value is FeatProtection)
				{
					this.isf_sharedFeatureType = 2;
				}
				if (value is FeatFormulaErr2)
				{
					this.isf_sharedFeatureType = 3;
				}
				if (value is FeatSmartTag)
				{
					this.isf_sharedFeatureType = 4;
				}
				if (this.isf_sharedFeatureType == 3)
				{
					this.cbFeatData = (long)this.sharedFeature.DataSize;
					return;
				}
				this.cbFeatData = 0L;
			}
		}

		// Token: 0x06000687 RID: 1671 RVA: 0x00017261 File Offset: 0x00015461
		public override object Clone()
		{
			return base.CloneViaReserialise();
		}

		// Token: 0x0400044E RID: 1102
		public const short sid = 2152;

		// Token: 0x0400044F RID: 1103
		private static POILogger logger = POILogFactory.GetLogger(typeof(FeatRecord));

		// Token: 0x04000450 RID: 1104
		private FtrHeader futureHeader;

		// Token: 0x04000451 RID: 1105
		private int isf_sharedFeatureType;

		// Token: 0x04000452 RID: 1106
		private byte reserved1;

		// Token: 0x04000453 RID: 1107
		private long reserved2;

		// Token: 0x04000454 RID: 1108
		private long cbFeatData;

		// Token: 0x04000455 RID: 1109
		private int reserved3;

		// Token: 0x04000456 RID: 1110
		private CellRangeAddress[] cellRefs;

		// Token: 0x04000457 RID: 1111
		private SharedFeature sharedFeature;
	}
}
