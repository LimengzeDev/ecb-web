using System;
using System.Text;
using NPOI.Util;

namespace NPOI.HSSF.Record
{
	// Token: 0x020002B4 RID: 692
	public class StyleRecord : StandardRecord
	{
		// Token: 0x06001A23 RID: 6691 RVA: 0x0005BEBC File Offset: 0x0005A0BC
		public StyleRecord()
		{
			this.field_1_xf_index = StyleRecord.isBuiltinFlag.Set(this.field_1_xf_index);
		}

		// Token: 0x17000792 RID: 1938
		// (get) Token: 0x06001A24 RID: 6692 RVA: 0x0005BEDA File Offset: 0x0005A0DA
		public bool IsBuiltin
		{
			get
			{
				return StyleRecord.isBuiltinFlag.IsSet(this.field_1_xf_index);
			}
		}

		// Token: 0x06001A25 RID: 6693 RVA: 0x0005BEEC File Offset: 0x0005A0EC
		public StyleRecord(RecordInputStream in1)
		{
			this.field_1_xf_index = (int)in1.ReadShort();
			if (this.IsBuiltin)
			{
				this.field_2_builtin_style = in1.ReadByte();
				this.field_3_outline_style_level = in1.ReadByte();
				return;
			}
			int num = (int)in1.ReadShort();
			if (in1.Remaining < 1)
			{
				if (num != 0)
				{
					throw new RecordFormatException("Ran out of data reading style record");
				}
				this.field_4_name = "";
				return;
			}
			else
			{
				this.field_3_stringHasMultibyte = (in1.ReadByte() != 0);
				if (this.field_3_stringHasMultibyte)
				{
					this.field_4_name = StringUtil.ReadUnicodeLE(in1, num);
					return;
				}
				this.field_4_name = StringUtil.ReadCompressedUnicode(in1, num);
				return;
			}
		}

		// Token: 0x06001A26 RID: 6694 RVA: 0x0005BF8B File Offset: 0x0005A18B
		public void SetBuiltinStyle(int builtinStyleId)
		{
			this.field_1_xf_index = StyleRecord.isBuiltinFlag.Set(this.field_1_xf_index);
			this.field_2_builtin_style = builtinStyleId;
		}

		// Token: 0x17000793 RID: 1939
		// (get) Token: 0x06001A27 RID: 6695 RVA: 0x0005BFAA File Offset: 0x0005A1AA
		// (set) Token: 0x06001A28 RID: 6696 RVA: 0x0005BFB9 File Offset: 0x0005A1B9
		public short XFIndex
		{
			get
			{
				return (short)(this.field_1_xf_index & 8191);
			}
			set
			{
				this.field_1_xf_index = (int)this.SetField(this.field_1_xf_index, (int)value, 8191, 0);
			}
		}

		// Token: 0x17000794 RID: 1940
		// (get) Token: 0x06001A29 RID: 6697 RVA: 0x0005BFD4 File Offset: 0x0005A1D4
		// (set) Token: 0x06001A2A RID: 6698 RVA: 0x0005BFDC File Offset: 0x0005A1DC
		public string Name
		{
			get
			{
				return this.field_4_name;
			}
			set
			{
				this.field_4_name = value;
				this.field_3_stringHasMultibyte = StringUtil.HasMultibyte(value);
				this.field_1_xf_index = StyleRecord.isBuiltinFlag.Clear(this.field_1_xf_index);
			}
		}

		// Token: 0x17000795 RID: 1941
		// (get) Token: 0x06001A2B RID: 6699 RVA: 0x0005C007 File Offset: 0x0005A207
		// (set) Token: 0x06001A2C RID: 6700 RVA: 0x0005C00F File Offset: 0x0005A20F
		public int OutlineStyleLevel
		{
			get
			{
				return this.field_3_outline_style_level;
			}
			set
			{
				this.field_3_outline_style_level = (value & 255);
			}
		}

		// Token: 0x06001A2D RID: 6701 RVA: 0x0005C020 File Offset: 0x0005A220
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("[STYLE]\n");
			stringBuilder.Append("    .xf_index_raw    = ").Append(HexDump.ShortToHex(this.field_1_xf_index)).Append("\n");
			stringBuilder.Append("        .type        = ").Append(this.IsBuiltin ? "built-in" : "user-defined").Append("\n");
			stringBuilder.Append("        .xf_index    = ").Append(HexDump.ShortToHex((int)this.XFIndex)).Append("\n");
			if (this.IsBuiltin)
			{
				stringBuilder.Append("    .builtin_style   = ").Append(HexDump.ByteToHex(this.field_2_builtin_style)).Append("\n");
				stringBuilder.Append("    .outline_level   = ").Append(HexDump.ByteToHex(this.field_3_outline_style_level)).Append("\n");
			}
			else
			{
				stringBuilder.Append("    .name            = ").Append(this.Name).Append("\n");
			}
			stringBuilder.Append("[/STYLE]\n");
			return stringBuilder.ToString();
		}

		// Token: 0x06001A2E RID: 6702 RVA: 0x0005C143 File Offset: 0x0005A343
		private short SetField(int fieldValue, int new_value, int mask, int ShiftLeft)
		{
			return (short)((fieldValue & ~mask) | (new_value << ShiftLeft & mask));
		}

		// Token: 0x06001A2F RID: 6703 RVA: 0x0005C154 File Offset: 0x0005A354
		public override void Serialize(ILittleEndianOutput o)
		{
			o.WriteShort(this.field_1_xf_index);
			if (this.IsBuiltin)
			{
				o.WriteByte(this.field_2_builtin_style);
				o.WriteByte(this.field_3_outline_style_level);
				return;
			}
			o.WriteShort(this.field_4_name.Length);
			o.WriteByte(this.field_3_stringHasMultibyte ? 1 : 0);
			if (this.field_3_stringHasMultibyte)
			{
				StringUtil.PutUnicodeLE(this.Name, o);
				return;
			}
			StringUtil.PutCompressedUnicode(this.Name, o);
		}

		// Token: 0x17000796 RID: 1942
		// (get) Token: 0x06001A30 RID: 6704 RVA: 0x0005C1D2 File Offset: 0x0005A3D2
		protected override int DataSize
		{
			get
			{
				if (this.IsBuiltin)
				{
					return 4;
				}
				return 5 + this.field_4_name.Length * (this.field_3_stringHasMultibyte ? 2 : 1);
			}
		}

		// Token: 0x17000797 RID: 1943
		// (get) Token: 0x06001A31 RID: 6705 RVA: 0x0005C1F8 File Offset: 0x0005A3F8
		public override short Sid
		{
			get
			{
				return 659;
			}
		}

		// Token: 0x04000F11 RID: 3857
		public const short sid = 659;

		// Token: 0x04000F12 RID: 3858
		private static BitField styleIndexMask = BitFieldFactory.GetInstance(4095);

		// Token: 0x04000F13 RID: 3859
		private static BitField isBuiltinFlag = BitFieldFactory.GetInstance(32768);

		// Token: 0x04000F14 RID: 3860
		private int field_1_xf_index;

		// Token: 0x04000F15 RID: 3861
		private int field_2_builtin_style;

		// Token: 0x04000F16 RID: 3862
		private int field_3_outline_style_level;

		// Token: 0x04000F17 RID: 3863
		private bool field_3_stringHasMultibyte;

		// Token: 0x04000F18 RID: 3864
		private string field_4_name;
	}
}
