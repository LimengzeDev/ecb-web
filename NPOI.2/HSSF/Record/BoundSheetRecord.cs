using System;
using System.Collections;
using System.Text;
using NPOI.Util;

namespace NPOI.HSSF.Record
{
	// Token: 0x020003AF RID: 943
	public class BoundSheetRecord : Record
	{
		// Token: 0x06002234 RID: 8756 RVA: 0x00063E2B File Offset: 0x0006202B
		public BoundSheetRecord(string sheetname)
		{
			this.field_2_option_flags = 0;
			this.Sheetname = sheetname;
		}

		// Token: 0x06002235 RID: 8757 RVA: 0x00063E44 File Offset: 0x00062044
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

		// Token: 0x06002236 RID: 8758 RVA: 0x00063EA8 File Offset: 0x000620A8
		private static void ValidateSheetName(string sheetName)
		{
			if (sheetName == null)
			{
				throw new ArgumentException("sheetName must not be null");
			}
			int length = sheetName.Length;
			if (length < 1)
			{
				throw new ArgumentException("sheetName must not be empty string");
			}
			int i = 0;
			while (i < length)
			{
				char c = sheetName[i];
				char c2 = c;
				if (c2 <= '/')
				{
					if (c2 == '*' || c2 == '/')
					{
						goto IL_62;
					}
				}
				else
				{
					if (c2 == '?')
					{
						goto IL_62;
					}
					switch (c2)
					{
					case '[':
					case '\\':
					case ']':
						goto IL_62;
					}
				}
				i++;
				continue;
				IL_62:
				throw new ArgumentException(string.Concat(new object[]
				{
					"Invalid char (",
					c,
					") found at index (",
					i,
					") in sheet name '",
					sheetName,
					"'"
				}));
			}
		}

		// Token: 0x17000989 RID: 2441
		// (get) Token: 0x06002237 RID: 8759 RVA: 0x00063F74 File Offset: 0x00062174
		// (set) Token: 0x06002238 RID: 8760 RVA: 0x00063F7C File Offset: 0x0006217C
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

		// Token: 0x1700098A RID: 2442
		// (get) Token: 0x06002239 RID: 8761 RVA: 0x00063F85 File Offset: 0x00062185
		// (set) Token: 0x0600223A RID: 8762 RVA: 0x00063F97 File Offset: 0x00062197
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

		// Token: 0x1700098B RID: 2443
		// (get) Token: 0x0600223B RID: 8763 RVA: 0x00063FB0 File Offset: 0x000621B0
		// (set) Token: 0x0600223C RID: 8764 RVA: 0x00063FB8 File Offset: 0x000621B8
		public string Sheetname
		{
			get
			{
				return this.field_5_sheetname;
			}
			set
			{
				BoundSheetRecord.ValidateSheetName(value);
				this.field_5_sheetname = value;
				this.field_4_isMultibyteUnicode = (StringUtil.HasMultibyte(value) ? 1 : 0);
			}
		}

		// Token: 0x1700098C RID: 2444
		// (get) Token: 0x0600223D RID: 8765 RVA: 0x00063FD9 File Offset: 0x000621D9
		private bool IsMultibyte
		{
			get
			{
				return (this.field_4_isMultibyteUnicode & 1) != 0;
			}
		}

		// Token: 0x0600223E RID: 8766 RVA: 0x00063FEC File Offset: 0x000621EC
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("[BOUNDSHEET]\n");
			stringBuilder.Append("    .bof             = ").Append(HexDump.IntToHex(this.PositionOfBof)).Append("\n");
			stringBuilder.Append("    .optionflags     = ").Append(HexDump.ShortToHex(this.field_2_option_flags)).Append("\n");
			stringBuilder.Append("    .sheetname Length= ").Append(HexDump.ByteToHex(this.field_4_isMultibyteUnicode)).Append("\n");
			stringBuilder.Append("    .sheetname       = ").Append(this.Sheetname).Append("\n");
			stringBuilder.Append("[/BOUNDSHEET]\n");
			return stringBuilder.ToString();
		}

		// Token: 0x1700098D RID: 2445
		// (get) Token: 0x0600223F RID: 8767 RVA: 0x000640B0 File Offset: 0x000622B0
		private int DataSize
		{
			get
			{
				return 8 + this.field_5_sheetname.Length * (this.IsMultibyte ? 2 : 1);
			}
		}

		// Token: 0x06002240 RID: 8768 RVA: 0x000640CC File Offset: 0x000622CC
		public override int Serialize(int offset, byte[] data)
		{
			LittleEndian.PutUShort(data, offset, 133);
			LittleEndian.PutUShort(data, 2 + offset, this.DataSize);
			LittleEndian.PutInt(data, 4 + offset, this.PositionOfBof);
			LittleEndian.PutUShort(data, 8 + offset, this.field_2_option_flags);
			string text = this.field_5_sheetname;
			LittleEndian.PutByte(data, 10 + offset, text.Length);
			LittleEndian.PutByte(data, 11 + offset, this.field_4_isMultibyteUnicode);
			if (this.IsMultibyte)
			{
				StringUtil.PutUnicodeLE(this.Sheetname, data, 12 + offset);
			}
			else
			{
				StringUtil.PutCompressedUnicode(this.Sheetname, data, 12 + offset);
			}
			return this.RecordSize;
		}

		// Token: 0x1700098E RID: 2446
		// (get) Token: 0x06002241 RID: 8769 RVA: 0x00064169 File Offset: 0x00062369
		public override int RecordSize
		{
			get
			{
				return 4 + this.DataSize;
			}
		}

		// Token: 0x1700098F RID: 2447
		// (get) Token: 0x06002242 RID: 8770 RVA: 0x00064173 File Offset: 0x00062373
		public override short Sid
		{
			get
			{
				return 133;
			}
		}

		// Token: 0x17000990 RID: 2448
		// (get) Token: 0x06002243 RID: 8771 RVA: 0x0006417A File Offset: 0x0006237A
		// (set) Token: 0x06002244 RID: 8772 RVA: 0x0006418C File Offset: 0x0006238C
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

		// Token: 0x06002245 RID: 8773 RVA: 0x000641A8 File Offset: 0x000623A8
		public static BoundSheetRecord[] OrderByBofPosition(ArrayList boundSheetRecords)
		{
			BoundSheetRecord[] array = (BoundSheetRecord[])boundSheetRecords.ToArray(typeof(BoundSheetRecord));
			Array.Sort(array, new BoundSheetRecord.BOFComparator());
			return array;
		}

		// Token: 0x04001027 RID: 4135
		public const short sid = 133;

		// Token: 0x04001028 RID: 4136
		private static BitField hiddenFlag = BitFieldFactory.GetInstance(1);

		// Token: 0x04001029 RID: 4137
		private static BitField veryHiddenFlag = BitFieldFactory.GetInstance(2);

		// Token: 0x0400102A RID: 4138
		private int field_1_position_of_BOF;

		// Token: 0x0400102B RID: 4139
		private int field_2_option_flags;

		// Token: 0x0400102C RID: 4140
		private int field_4_isMultibyteUnicode;

		// Token: 0x0400102D RID: 4141
		private string field_5_sheetname;

		// Token: 0x020003B0 RID: 944
		private class BOFComparator : IComparer
		{
			// Token: 0x06002247 RID: 8775 RVA: 0x000641EF File Offset: 0x000623EF
			public int Compare(BoundSheetRecord bsr1, BoundSheetRecord bsr2)
			{
				return bsr1.PositionOfBof - bsr2.PositionOfBof;
			}

			// Token: 0x06002248 RID: 8776 RVA: 0x000641FE File Offset: 0x000623FE
			int IComparer.Compare(object x, object y)
			{
				return this.Compare((BoundSheetRecord)x, (BoundSheetRecord)y);
			}
		}
	}
}
