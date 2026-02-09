using System;
using System.Text;
using NPOI.Util;
using NPOI.Util.IO;

namespace NPOI.HSSF.Record.PivotTable
{
	// Token: 0x0200024D RID: 589
	public class ViewDefinitionRecord : StandardRecord
	{
		// Token: 0x060015E1 RID: 5601 RVA: 0x0003B354 File Offset: 0x00039554
		public ViewDefinitionRecord(RecordInputStream in1)
		{
			this.rwFirst = in1.ReadUShort();
			this.rwLast = in1.ReadUShort();
			this.colFirst = in1.ReadUShort();
			this.colLast = in1.ReadUShort();
			this.rwFirstHead = in1.ReadUShort();
			this.rwFirstData = in1.ReadUShort();
			this.colFirstData = in1.ReadUShort();
			this.iCache = in1.ReadUShort();
			this.reserved = in1.ReadUShort();
			this.sxaxis4Data = in1.ReadUShort();
			this.ipos4Data = in1.ReadUShort();
			this.cDim = in1.ReadUShort();
			this.cDimRw = in1.ReadUShort();
			this.cDimCol = in1.ReadUShort();
			this.cDimPg = in1.ReadUShort();
			this.cDimData = in1.ReadUShort();
			this.cRw = in1.ReadUShort();
			this.cCol = in1.ReadUShort();
			this.grbit = in1.ReadUShort();
			this.itblAutoFmt = in1.ReadUShort();
			int nChars = in1.ReadUShort();
			int nChars2 = in1.ReadUShort();
			this.name = StringUtil.ReadUnicodeString(in1, nChars);
			this.dataField = StringUtil.ReadUnicodeString(in1, nChars2);
		}

		// Token: 0x060015E2 RID: 5602 RVA: 0x0003B480 File Offset: 0x00039680
		public override void Serialize(LittleEndianOutput out1)
		{
			out1.WriteShort(this.rwFirst);
			out1.WriteShort(this.rwLast);
			out1.WriteShort(this.colFirst);
			out1.WriteShort(this.colLast);
			out1.WriteShort(this.rwFirstHead);
			out1.WriteShort(this.rwFirstData);
			out1.WriteShort(this.colFirstData);
			out1.WriteShort(this.iCache);
			out1.WriteShort(this.reserved);
			out1.WriteShort(this.sxaxis4Data);
			out1.WriteShort(this.ipos4Data);
			out1.WriteShort(this.cDim);
			out1.WriteShort(this.cDimRw);
			out1.WriteShort(this.cDimCol);
			out1.WriteShort(this.cDimPg);
			out1.WriteShort(this.cDimData);
			out1.WriteShort(this.cRw);
			out1.WriteShort(this.cCol);
			out1.WriteShort(this.grbit);
			out1.WriteShort(this.itblAutoFmt);
			out1.WriteShort(this.name.Length);
			out1.WriteShort(this.dataField.Length);
			StringUtil.WriteUnicodeStringFlagAndData(out1, this.name);
			StringUtil.WriteUnicodeStringFlagAndData(out1, this.dataField);
		}

		// Token: 0x17000656 RID: 1622
		// (get) Token: 0x060015E3 RID: 5603 RVA: 0x0003B5B7 File Offset: 0x000397B7
		protected override int DataSize
		{
			get
			{
				return 40 + StringUtil.GetEncodedSize(this.name) + StringUtil.GetEncodedSize(this.dataField);
			}
		}

		// Token: 0x17000657 RID: 1623
		// (get) Token: 0x060015E4 RID: 5604 RVA: 0x0003B5D3 File Offset: 0x000397D3
		public override short Sid
		{
			get
			{
				return 176;
			}
		}

		// Token: 0x060015E5 RID: 5605 RVA: 0x0003B5DC File Offset: 0x000397DC
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("[SXVIEW]\n");
			stringBuilder.Append("    .rwFirst      =").Append(HexDump.ShortToHex(this.rwFirst)).Append('\n');
			stringBuilder.Append("    .rwLast       =").Append(HexDump.ShortToHex(this.rwLast)).Append('\n');
			stringBuilder.Append("    .colFirst     =").Append(HexDump.ShortToHex(this.colFirst)).Append('\n');
			stringBuilder.Append("    .colLast      =").Append(HexDump.ShortToHex(this.colLast)).Append('\n');
			stringBuilder.Append("    .rwFirstHead  =").Append(HexDump.ShortToHex(this.rwFirstHead)).Append('\n');
			stringBuilder.Append("    .rwFirstData  =").Append(HexDump.ShortToHex(this.rwFirstData)).Append('\n');
			stringBuilder.Append("    .colFirstData =").Append(HexDump.ShortToHex(this.colFirstData)).Append('\n');
			stringBuilder.Append("    .iCache       =").Append(HexDump.ShortToHex(this.iCache)).Append('\n');
			stringBuilder.Append("    .reserved     =").Append(HexDump.ShortToHex(this.reserved)).Append('\n');
			stringBuilder.Append("    .sxaxis4Data  =").Append(HexDump.ShortToHex(this.sxaxis4Data)).Append('\n');
			stringBuilder.Append("    .ipos4Data    =").Append(HexDump.ShortToHex(this.ipos4Data)).Append('\n');
			stringBuilder.Append("    .cDim         =").Append(HexDump.ShortToHex(this.cDim)).Append('\n');
			stringBuilder.Append("    .cDimRw       =").Append(HexDump.ShortToHex(this.cDimRw)).Append('\n');
			stringBuilder.Append("    .cDimCol      =").Append(HexDump.ShortToHex(this.cDimCol)).Append('\n');
			stringBuilder.Append("    .cDimPg       =").Append(HexDump.ShortToHex(this.cDimPg)).Append('\n');
			stringBuilder.Append("    .cDimData     =").Append(HexDump.ShortToHex(this.cDimData)).Append('\n');
			stringBuilder.Append("    .cRw          =").Append(HexDump.ShortToHex(this.cRw)).Append('\n');
			stringBuilder.Append("    .cCol         =").Append(HexDump.ShortToHex(this.cCol)).Append('\n');
			stringBuilder.Append("    .grbit        =").Append(HexDump.ShortToHex(this.grbit)).Append('\n');
			stringBuilder.Append("    .itblAutoFmt  =").Append(HexDump.ShortToHex(this.itblAutoFmt)).Append('\n');
			stringBuilder.Append("    .name         =").Append(this.name).Append('\n');
			stringBuilder.Append("    .dataField    =").Append(this.dataField).Append('\n');
			stringBuilder.Append("[/SXVIEW]\n");
			return stringBuilder.ToString();
		}

		// Token: 0x040009A8 RID: 2472
		public const short sid = 176;

		// Token: 0x040009A9 RID: 2473
		private int rwFirst;

		// Token: 0x040009AA RID: 2474
		private int rwLast;

		// Token: 0x040009AB RID: 2475
		private int colFirst;

		// Token: 0x040009AC RID: 2476
		private int colLast;

		// Token: 0x040009AD RID: 2477
		private int rwFirstHead;

		// Token: 0x040009AE RID: 2478
		private int rwFirstData;

		// Token: 0x040009AF RID: 2479
		private int colFirstData;

		// Token: 0x040009B0 RID: 2480
		private int iCache;

		// Token: 0x040009B1 RID: 2481
		private int reserved;

		// Token: 0x040009B2 RID: 2482
		private int sxaxis4Data;

		// Token: 0x040009B3 RID: 2483
		private int ipos4Data;

		// Token: 0x040009B4 RID: 2484
		private int cDim;

		// Token: 0x040009B5 RID: 2485
		private int cDimRw;

		// Token: 0x040009B6 RID: 2486
		private int cDimCol;

		// Token: 0x040009B7 RID: 2487
		private int cDimPg;

		// Token: 0x040009B8 RID: 2488
		private int cDimData;

		// Token: 0x040009B9 RID: 2489
		private int cRw;

		// Token: 0x040009BA RID: 2490
		private int cCol;

		// Token: 0x040009BB RID: 2491
		private int grbit;

		// Token: 0x040009BC RID: 2492
		private int itblAutoFmt;

		// Token: 0x040009BD RID: 2493
		private string dataField;

		// Token: 0x040009BE RID: 2494
		private string name;
	}
}
