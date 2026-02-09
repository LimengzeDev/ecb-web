using System;
using System.Text;
using NPOI.Util;

namespace NPOI.HSSF.Record.PivotTable
{
	// Token: 0x02000291 RID: 657
	public class ViewDefinitionRecord : StandardRecord
	{
		// Token: 0x060018A3 RID: 6307 RVA: 0x000571D0 File Offset: 0x000553D0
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

		// Token: 0x060018A4 RID: 6308 RVA: 0x000572FC File Offset: 0x000554FC
		public override void Serialize(ILittleEndianOutput out1)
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

		// Token: 0x17000713 RID: 1811
		// (get) Token: 0x060018A5 RID: 6309 RVA: 0x00057433 File Offset: 0x00055633
		protected override int DataSize
		{
			get
			{
				return 40 + StringUtil.GetEncodedSize(this.name) + StringUtil.GetEncodedSize(this.dataField);
			}
		}

		// Token: 0x17000714 RID: 1812
		// (get) Token: 0x060018A6 RID: 6310 RVA: 0x0005744F File Offset: 0x0005564F
		public override short Sid
		{
			get
			{
				return 176;
			}
		}

		// Token: 0x060018A7 RID: 6311 RVA: 0x00057458 File Offset: 0x00055658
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

		// Token: 0x04000E5C RID: 3676
		public const short sid = 176;

		// Token: 0x04000E5D RID: 3677
		private int rwFirst;

		// Token: 0x04000E5E RID: 3678
		private int rwLast;

		// Token: 0x04000E5F RID: 3679
		private int colFirst;

		// Token: 0x04000E60 RID: 3680
		private int colLast;

		// Token: 0x04000E61 RID: 3681
		private int rwFirstHead;

		// Token: 0x04000E62 RID: 3682
		private int rwFirstData;

		// Token: 0x04000E63 RID: 3683
		private int colFirstData;

		// Token: 0x04000E64 RID: 3684
		private int iCache;

		// Token: 0x04000E65 RID: 3685
		private int reserved;

		// Token: 0x04000E66 RID: 3686
		private int sxaxis4Data;

		// Token: 0x04000E67 RID: 3687
		private int ipos4Data;

		// Token: 0x04000E68 RID: 3688
		private int cDim;

		// Token: 0x04000E69 RID: 3689
		private int cDimRw;

		// Token: 0x04000E6A RID: 3690
		private int cDimCol;

		// Token: 0x04000E6B RID: 3691
		private int cDimPg;

		// Token: 0x04000E6C RID: 3692
		private int cDimData;

		// Token: 0x04000E6D RID: 3693
		private int cRw;

		// Token: 0x04000E6E RID: 3694
		private int cCol;

		// Token: 0x04000E6F RID: 3695
		private int grbit;

		// Token: 0x04000E70 RID: 3696
		private int itblAutoFmt;

		// Token: 0x04000E71 RID: 3697
		private string dataField;

		// Token: 0x04000E72 RID: 3698
		private string name;
	}
}
