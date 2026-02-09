using System;
using System.Text;
using NPOI.Util;
using NPOI.Util.IO;

namespace NPOI.HSSF.Record
{
	// Token: 0x020001A1 RID: 417
	public class WSBoolRecord : StandardRecord
	{
		// Token: 0x06001011 RID: 4113 RVA: 0x0002A799 File Offset: 0x00028999
		public WSBoolRecord()
		{
		}

		// Token: 0x06001012 RID: 4114 RVA: 0x0002A7A4 File Offset: 0x000289A4
		public WSBoolRecord(RecordInputStream in1)
		{
			byte[] array = in1.ReadRemainder();
			this.field_1_wsbool = array[1];
			this.field_2_wsbool = array[0];
		}

		// Token: 0x170004DF RID: 1247
		// (get) Token: 0x06001013 RID: 4115 RVA: 0x0002A7D0 File Offset: 0x000289D0
		// (set) Token: 0x06001014 RID: 4116 RVA: 0x0002A7D8 File Offset: 0x000289D8
		public byte WSBool1
		{
			get
			{
				return this.field_1_wsbool;
			}
			set
			{
				this.field_1_wsbool = value;
			}
		}

		// Token: 0x170004E0 RID: 1248
		// (get) Token: 0x06001015 RID: 4117 RVA: 0x0002A7E1 File Offset: 0x000289E1
		// (set) Token: 0x06001016 RID: 4118 RVA: 0x0002A7F3 File Offset: 0x000289F3
		public bool Autobreaks
		{
			get
			{
				return WSBoolRecord.autobreaks.IsSet((int)this.field_1_wsbool);
			}
			set
			{
				this.field_1_wsbool = WSBoolRecord.autobreaks.SetByteBoolean(this.field_1_wsbool, value);
			}
		}

		// Token: 0x170004E1 RID: 1249
		// (get) Token: 0x06001017 RID: 4119 RVA: 0x0002A80C File Offset: 0x00028A0C
		// (set) Token: 0x06001018 RID: 4120 RVA: 0x0002A81E File Offset: 0x00028A1E
		public bool Dialog
		{
			get
			{
				return WSBoolRecord.dialog.IsSet((int)this.field_1_wsbool);
			}
			set
			{
				this.field_1_wsbool = WSBoolRecord.dialog.SetByteBoolean(this.field_1_wsbool, value);
			}
		}

		// Token: 0x170004E2 RID: 1250
		// (get) Token: 0x06001019 RID: 4121 RVA: 0x0002A837 File Offset: 0x00028A37
		// (set) Token: 0x0600101A RID: 4122 RVA: 0x0002A849 File Offset: 0x00028A49
		public bool RowSumsBelow
		{
			get
			{
				return WSBoolRecord.rowsumsbelow.IsSet((int)this.field_1_wsbool);
			}
			set
			{
				this.field_1_wsbool = WSBoolRecord.rowsumsbelow.SetByteBoolean(this.field_1_wsbool, value);
			}
		}

		// Token: 0x170004E3 RID: 1251
		// (get) Token: 0x0600101B RID: 4123 RVA: 0x0002A862 File Offset: 0x00028A62
		// (set) Token: 0x0600101C RID: 4124 RVA: 0x0002A874 File Offset: 0x00028A74
		public bool RowSumsRight
		{
			get
			{
				return WSBoolRecord.rowsumsright.IsSet((int)this.field_1_wsbool);
			}
			set
			{
				this.field_1_wsbool = WSBoolRecord.rowsumsright.SetByteBoolean(this.field_1_wsbool, value);
			}
		}

		// Token: 0x170004E4 RID: 1252
		// (get) Token: 0x0600101D RID: 4125 RVA: 0x0002A88D File Offset: 0x00028A8D
		// (set) Token: 0x0600101E RID: 4126 RVA: 0x0002A895 File Offset: 0x00028A95
		public byte WSBool2
		{
			get
			{
				return this.field_2_wsbool;
			}
			set
			{
				this.field_2_wsbool = value;
			}
		}

		// Token: 0x170004E5 RID: 1253
		// (get) Token: 0x0600101F RID: 4127 RVA: 0x0002A89E File Offset: 0x00028A9E
		// (set) Token: 0x06001020 RID: 4128 RVA: 0x0002A8B0 File Offset: 0x00028AB0
		public bool FitToPage
		{
			get
			{
				return WSBoolRecord.fittopage.IsSet((int)this.field_2_wsbool);
			}
			set
			{
				this.field_2_wsbool = WSBoolRecord.fittopage.SetByteBoolean(this.field_2_wsbool, value);
			}
		}

		// Token: 0x170004E6 RID: 1254
		// (get) Token: 0x06001021 RID: 4129 RVA: 0x0002A8C9 File Offset: 0x00028AC9
		// (set) Token: 0x06001022 RID: 4130 RVA: 0x0002A8DB File Offset: 0x00028ADB
		public bool DisplayGuts
		{
			get
			{
				return WSBoolRecord.Displayguts.IsSet((int)this.field_2_wsbool);
			}
			set
			{
				this.field_2_wsbool = WSBoolRecord.Displayguts.SetByteBoolean(this.field_2_wsbool, value);
			}
		}

		// Token: 0x170004E7 RID: 1255
		// (get) Token: 0x06001023 RID: 4131 RVA: 0x0002A8F4 File Offset: 0x00028AF4
		// (set) Token: 0x06001024 RID: 4132 RVA: 0x0002A906 File Offset: 0x00028B06
		public bool AlternateExpression
		{
			get
			{
				return WSBoolRecord.alternateexpression.IsSet((int)this.field_2_wsbool);
			}
			set
			{
				this.field_2_wsbool = WSBoolRecord.alternateexpression.SetByteBoolean(this.field_2_wsbool, value);
			}
		}

		// Token: 0x170004E8 RID: 1256
		// (get) Token: 0x06001025 RID: 4133 RVA: 0x0002A91F File Offset: 0x00028B1F
		// (set) Token: 0x06001026 RID: 4134 RVA: 0x0002A931 File Offset: 0x00028B31
		public bool AlternateFormula
		{
			get
			{
				return WSBoolRecord.alternateformula.IsSet((int)this.field_2_wsbool);
			}
			set
			{
				this.field_2_wsbool = WSBoolRecord.alternateformula.SetByteBoolean(this.field_2_wsbool, value);
			}
		}

		// Token: 0x06001027 RID: 4135 RVA: 0x0002A94C File Offset: 0x00028B4C
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("[WSBOOL]\n");
			stringBuilder.Append("    .wsbool1        = ").Append(StringUtil.ToHexString((short)this.WSBool1)).Append("\n");
			stringBuilder.Append("        .autobreaks = ").Append(this.Autobreaks).Append("\n");
			stringBuilder.Append("        .dialog     = ").Append(this.Dialog).Append("\n");
			stringBuilder.Append("        .rowsumsbelw= ").Append(this.RowSumsBelow).Append("\n");
			stringBuilder.Append("        .rowsumsrigt= ").Append(this.RowSumsRight).Append("\n");
			stringBuilder.Append("    .wsbool2        = ").Append(StringUtil.ToHexString((short)this.WSBool2)).Append("\n");
			stringBuilder.Append("        .fittopage  = ").Append(this.FitToPage).Append("\n");
			stringBuilder.Append("        .Displayguts= ").Append(this.DisplayGuts).Append("\n");
			stringBuilder.Append("        .alternateex= ").Append(this.AlternateExpression).Append("\n");
			stringBuilder.Append("        .alternatefo= ").Append(this.AlternateFormula).Append("\n");
			stringBuilder.Append("[/WSBOOL]\n");
			return stringBuilder.ToString();
		}

		// Token: 0x06001028 RID: 4136 RVA: 0x0002AAD1 File Offset: 0x00028CD1
		public override void Serialize(LittleEndianOutput out1)
		{
			out1.WriteByte((int)this.WSBool2);
			out1.WriteByte((int)this.WSBool1);
		}

		// Token: 0x170004E9 RID: 1257
		// (get) Token: 0x06001029 RID: 4137 RVA: 0x0002AAEB File Offset: 0x00028CEB
		protected override int DataSize
		{
			get
			{
				return 2;
			}
		}

		// Token: 0x170004EA RID: 1258
		// (get) Token: 0x0600102A RID: 4138 RVA: 0x0002AAEE File Offset: 0x00028CEE
		public override short Sid
		{
			get
			{
				return 129;
			}
		}

		// Token: 0x0600102B RID: 4139 RVA: 0x0002AAF8 File Offset: 0x00028CF8
		public override object Clone()
		{
			return new WSBoolRecord
			{
				field_1_wsbool = this.field_1_wsbool,
				field_2_wsbool = this.field_2_wsbool
			};
		}

		// Token: 0x040006F4 RID: 1780
		public const short sid = 129;

		// Token: 0x040006F5 RID: 1781
		private byte field_1_wsbool;

		// Token: 0x040006F6 RID: 1782
		private byte field_2_wsbool;

		// Token: 0x040006F7 RID: 1783
		private static BitField autobreaks = BitFieldFactory.GetInstance(1);

		// Token: 0x040006F8 RID: 1784
		private static BitField dialog = BitFieldFactory.GetInstance(16);

		// Token: 0x040006F9 RID: 1785
		private static BitField applystyles = BitFieldFactory.GetInstance(32);

		// Token: 0x040006FA RID: 1786
		private static BitField rowsumsbelow = BitFieldFactory.GetInstance(64);

		// Token: 0x040006FB RID: 1787
		private static BitField rowsumsright = BitFieldFactory.GetInstance(128);

		// Token: 0x040006FC RID: 1788
		private static BitField fittopage = BitFieldFactory.GetInstance(1);

		// Token: 0x040006FD RID: 1789
		private static BitField Displayguts = BitFieldFactory.GetInstance(6);

		// Token: 0x040006FE RID: 1790
		private static BitField alternateexpression = BitFieldFactory.GetInstance(64);

		// Token: 0x040006FF RID: 1791
		private static BitField alternateformula = BitFieldFactory.GetInstance(128);
	}
}
