using System;
using System.Text;
using NPOI.SS.UserModel;
using NPOI.Util;

namespace NPOI.HSSF.Record.CF
{
	// Token: 0x020001C8 RID: 456
	public class PatternFormatting : ICloneable
	{
		// Token: 0x06000FBE RID: 4030 RVA: 0x0003BB3F File Offset: 0x00039D3F
		public PatternFormatting()
		{
			this.field_15_pattern_style = 0;
			this.field_16_pattern_color_indexes = 0;
		}

		// Token: 0x06000FBF RID: 4031 RVA: 0x0003BB55 File Offset: 0x00039D55
		public PatternFormatting(RecordInputStream in1)
		{
			this.field_15_pattern_style = in1.ReadShort();
			this.field_16_pattern_color_indexes = in1.ReadShort();
		}

		// Token: 0x17000445 RID: 1093
		// (get) Token: 0x06000FC0 RID: 4032 RVA: 0x0003BB75 File Offset: 0x00039D75
		// (set) Token: 0x06000FC1 RID: 4033 RVA: 0x0003BB87 File Offset: 0x00039D87
		public FillPattern FillPattern
		{
			get
			{
				return (FillPattern)PatternFormatting.FillPatternStyle.GetShortValue(this.field_15_pattern_style);
			}
			set
			{
				this.field_15_pattern_style = PatternFormatting.FillPatternStyle.SetShortValue(this.field_15_pattern_style, (short)value);
			}
		}

		// Token: 0x17000446 RID: 1094
		// (get) Token: 0x06000FC2 RID: 4034 RVA: 0x0003BBA0 File Offset: 0x00039DA0
		// (set) Token: 0x06000FC3 RID: 4035 RVA: 0x0003BBB2 File Offset: 0x00039DB2
		public short FillBackgroundColor
		{
			get
			{
				return PatternFormatting.patternBackgroundColorIndex.GetShortValue(this.field_16_pattern_color_indexes);
			}
			set
			{
				this.field_16_pattern_color_indexes = PatternFormatting.patternBackgroundColorIndex.SetShortValue(this.field_16_pattern_color_indexes, value);
			}
		}

		// Token: 0x17000447 RID: 1095
		// (get) Token: 0x06000FC4 RID: 4036 RVA: 0x0003BBCB File Offset: 0x00039DCB
		// (set) Token: 0x06000FC5 RID: 4037 RVA: 0x0003BBDD File Offset: 0x00039DDD
		public short FillForegroundColor
		{
			get
			{
				return PatternFormatting.patternColorIndex.GetShortValue(this.field_16_pattern_color_indexes);
			}
			set
			{
				this.field_16_pattern_color_indexes = PatternFormatting.patternColorIndex.SetShortValue(this.field_16_pattern_color_indexes, value);
			}
		}

		// Token: 0x06000FC6 RID: 4038 RVA: 0x0003BBF8 File Offset: 0x00039DF8
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("    [Pattern Formatting]\n");
			stringBuilder.Append("          .Fillpattern= ").Append(StringUtil.ToHexString((int)this.FillPattern)).Append("\n");
			stringBuilder.Append("          .fgcoloridx= ").Append(StringUtil.ToHexString(this.FillForegroundColor)).Append("\n");
			stringBuilder.Append("          .bgcoloridx= ").Append(StringUtil.ToHexString(this.FillBackgroundColor)).Append("\n");
			stringBuilder.Append("    [/Pattern Formatting]\n");
			return stringBuilder.ToString();
		}

		// Token: 0x06000FC7 RID: 4039 RVA: 0x0003BC9C File Offset: 0x00039E9C
		public object Clone()
		{
			return new PatternFormatting
			{
				field_15_pattern_style = this.field_15_pattern_style,
				field_16_pattern_color_indexes = this.field_16_pattern_color_indexes
			};
		}

		// Token: 0x06000FC8 RID: 4040 RVA: 0x0003BCC8 File Offset: 0x00039EC8
		public int Serialize(int offset, byte[] data)
		{
			LittleEndian.PutShort(data, offset, this.field_15_pattern_style);
			offset += 2;
			LittleEndian.PutShort(data, offset, this.field_16_pattern_color_indexes);
			offset += 2;
			return 4;
		}

		// Token: 0x06000FC9 RID: 4041 RVA: 0x0003BCEF File Offset: 0x00039EEF
		public void Serialize(ILittleEndianOutput out1)
		{
			out1.WriteShort((int)this.field_15_pattern_style);
			out1.WriteShort((int)this.field_16_pattern_color_indexes);
		}

		// Token: 0x0400091F RID: 2335
		private short field_15_pattern_style;

		// Token: 0x04000920 RID: 2336
		private static BitField FillPatternStyle = BitFieldFactory.GetInstance(64512);

		// Token: 0x04000921 RID: 2337
		private short field_16_pattern_color_indexes;

		// Token: 0x04000922 RID: 2338
		private static BitField patternColorIndex = BitFieldFactory.GetInstance(127);

		// Token: 0x04000923 RID: 2339
		private static BitField patternBackgroundColorIndex = BitFieldFactory.GetInstance(16256);
	}
}
