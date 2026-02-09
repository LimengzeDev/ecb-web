using System;
using System.Collections.Generic;
using System.Text;
using NPOI.SS.Util;
using NPOI.Util;

namespace NPOI.HSSF.Record
{
	// Token: 0x020001BF RID: 447
	public class BoundSheetRecord : StandardRecord
	{
		// Token: 0x06000EF0 RID: 3824 RVA: 0x00039A80 File Offset: 0x00037C80
		public BoundSheetRecord(string sheetname)
		{
			this.field_2_option_flags = 0;
			this.Sheetname = sheetname;
		}

		// Token: 0x06000EF1 RID: 3825 RVA: 0x00039A98 File Offset: 0x00037C98
		public BoundSheetRecord(RecordInputStream in1)
		{
			this.field_1_position_of_BOF = in1.ReadInt();
			this.field_2_option_flags = (int)in1.ReadShort();
			int requestedLength = in1.ReadUByte();
			this.field_4_isMultibyteUnicode = (int)((byte)in1.ReadByte());
			if (this.IsMultibyte)
			{
				this.field_5_sheetname = in1.ReadUnicodeLEString(requestedLength);
				return;
			}
			this.field_5_sheetname = in1.ReadCompressedUnicode(requestedLength);
		}

		// Token: 0x170003FE RID: 1022
		// (get) Token: 0x06000EF2 RID: 3826 RVA: 0x00039AFA File Offset: 0x00037CFA
		// (set) Token: 0x06000EF3 RID: 3827 RVA: 0x00039B02 File Offset: 0x00037D02
		public int PositionOfBof
		{
			get
			{
				return this.field_1_position_of_BOF;
			}
			set
			{
				this.field_1_position_of_BOF = value;
			}
		}

		// Token: 0x170003FF RID: 1023
		// (get) Token: 0x06000EF4 RID: 3828 RVA: 0x00039B0B File Offset: 0x00037D0B
		// (set) Token: 0x06000EF5 RID: 3829 RVA: 0x00039B1D File Offset: 0x00037D1D
		public bool IsVeryHidden
		{
			get
			{
				return BoundSheetRecord.veryHiddenFlag.IsSet(this.field_2_option_flags);
			}
			set
			{
				this.field_2_option_flags = BoundSheetRecord.veryHiddenFlag.SetBoolean(this.field_2_option_flags, value);
			}
		}

		// Token: 0x17000400 RID: 1024
		// (get) Token: 0x06000EF6 RID: 3830 RVA: 0x00039B36 File Offset: 0x00037D36
		// (set) Token: 0x06000EF7 RID: 3831 RVA: 0x00039B3E File Offset: 0x00037D3E
		public string Sheetname
		{
			get
			{
				return this.field_5_sheetname;
			}
			set
			{
				WorkbookUtil.ValidateSheetName(value);
				this.field_5_sheetname = value;
				this.field_4_isMultibyteUnicode = (StringUtil.HasMultibyte(value) ? 1 : 0);
			}
		}

		// Token: 0x17000401 RID: 1025
		// (get) Token: 0x06000EF8 RID: 3832 RVA: 0x00039B5F File Offset: 0x00037D5F
		private bool IsMultibyte
		{
			get
			{
				return (this.field_4_isMultibyteUnicode & 1) != 0;
			}
		}

		// Token: 0x06000EF9 RID: 3833 RVA: 0x00039B70 File Offset: 0x00037D70
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("[BOUNDSHEET]\n");
			stringBuilder.Append("    .bof        = ").Append(HexDump.IntToHex(this.PositionOfBof)).Append("\n");
			stringBuilder.Append("    .options    = ").Append(HexDump.ShortToHex(this.field_2_option_flags)).Append("\n");
			stringBuilder.Append("    .unicodeflag= ").Append(HexDump.ByteToHex(this.field_4_isMultibyteUnicode)).Append("\n");
			stringBuilder.Append("    .sheetname  = ").Append(this.field_5_sheetname).Append("\n");
			stringBuilder.Append("[/BOUNDSHEET]\n");
			return stringBuilder.ToString();
		}

		// Token: 0x17000402 RID: 1026
		// (get) Token: 0x06000EFA RID: 3834 RVA: 0x00039C34 File Offset: 0x00037E34
		protected override int DataSize
		{
			get
			{
				return 8 + this.field_5_sheetname.Length * (this.IsMultibyte ? 2 : 1);
			}
		}

		// Token: 0x06000EFB RID: 3835 RVA: 0x00039C50 File Offset: 0x00037E50
		public override void Serialize(ILittleEndianOutput out1)
		{
			out1.WriteInt(this.PositionOfBof);
			out1.WriteShort(this.field_2_option_flags);
			string text = this.field_5_sheetname;
			out1.WriteByte(text.Length);
			out1.WriteByte(this.field_4_isMultibyteUnicode);
			if (this.IsMultibyte)
			{
				StringUtil.PutUnicodeLE(text, out1);
				return;
			}
			StringUtil.PutCompressedUnicode(text, out1);
		}

		// Token: 0x17000403 RID: 1027
		// (get) Token: 0x06000EFC RID: 3836 RVA: 0x00039CAB File Offset: 0x00037EAB
		public override short Sid
		{
			get
			{
				return 133;
			}
		}

		// Token: 0x17000404 RID: 1028
		// (get) Token: 0x06000EFD RID: 3837 RVA: 0x00039CB2 File Offset: 0x00037EB2
		// (set) Token: 0x06000EFE RID: 3838 RVA: 0x00039CC4 File Offset: 0x00037EC4
		public bool IsHidden
		{
			get
			{
				return BoundSheetRecord.hiddenFlag.IsSet(this.field_2_option_flags);
			}
			set
			{
				this.field_2_option_flags = BoundSheetRecord.hiddenFlag.SetBoolean(this.field_2_option_flags, value);
			}
		}

		// Token: 0x06000EFF RID: 3839 RVA: 0x00039CE0 File Offset: 0x00037EE0
		public static BoundSheetRecord[] OrderByBofPosition(List<BoundSheetRecord> boundSheetRecords)
		{
			BoundSheetRecord[] array = boundSheetRecords.ToArray();
			Array.Sort<BoundSheetRecord>(array, new BoundSheetRecord.BOFComparator());
			return array;
		}

		// Token: 0x040008B5 RID: 2229
		public const short sid = 133;

		// Token: 0x040008B6 RID: 2230
		private static BitField hiddenFlag = BitFieldFactory.GetInstance(1);

		// Token: 0x040008B7 RID: 2231
		private static BitField veryHiddenFlag = BitFieldFactory.GetInstance(2);

		// Token: 0x040008B8 RID: 2232
		private int field_1_position_of_BOF;

		// Token: 0x040008B9 RID: 2233
		private int field_2_option_flags;

		// Token: 0x040008BA RID: 2234
		private int field_4_isMultibyteUnicode;

		// Token: 0x040008BB RID: 2235
		private string field_5_sheetname;

		// Token: 0x020001C0 RID: 448
		private class BOFComparator : IComparer<BoundSheetRecord>
		{
			// Token: 0x06000F01 RID: 3841 RVA: 0x00039D18 File Offset: 0x00037F18
			public int Compare(BoundSheetRecord bsr1, BoundSheetRecord bsr2)
			{
				return bsr1.PositionOfBof - bsr2.PositionOfBof;
			}
		}
	}
}
