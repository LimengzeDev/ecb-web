using System;
using System.Text;
using NPOI.Util;

namespace NPOI.HSSF.Record
{
	// Token: 0x020002D1 RID: 721
	public class WSBoolRecord : StandardRecord
	{
		// Token: 0x06001BAE RID: 7086 RVA: 0x00061001 File Offset: 0x0005F201
		public WSBoolRecord()
		{
		}

		// Token: 0x06001BAF RID: 7087 RVA: 0x0006100C File Offset: 0x0005F20C
		public WSBoolRecord(RecordInputStream in1)
		{
			byte[] array = in1.ReadRemainder();
			this.field_1_wsbool = array[0];
			this.field_2_wsbool = array[1];
		}

		// Token: 0x17000829 RID: 2089
		// (get) Token: 0x06001BB0 RID: 7088 RVA: 0x00061038 File Offset: 0x0005F238
		// (set) Token: 0x06001BB1 RID: 7089 RVA: 0x00061040 File Offset: 0x0005F240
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

		// Token: 0x1700082A RID: 2090
		// (get) Token: 0x06001BB2 RID: 7090 RVA: 0x00061049 File Offset: 0x0005F249
		// (set) Token: 0x06001BB3 RID: 7091 RVA: 0x0006105B File Offset: 0x0005F25B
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

		// Token: 0x1700082B RID: 2091
		// (get) Token: 0x06001BB4 RID: 7092 RVA: 0x00061074 File Offset: 0x0005F274
		// (set) Token: 0x06001BB5 RID: 7093 RVA: 0x00061086 File Offset: 0x0005F286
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

		// Token: 0x1700082C RID: 2092
		// (get) Token: 0x06001BB6 RID: 7094 RVA: 0x0006109F File Offset: 0x0005F29F
		// (set) Token: 0x06001BB7 RID: 7095 RVA: 0x000610B1 File Offset: 0x0005F2B1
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

		// Token: 0x1700082D RID: 2093
		// (get) Token: 0x06001BB8 RID: 7096 RVA: 0x000610CA File Offset: 0x0005F2CA
		// (set) Token: 0x06001BB9 RID: 7097 RVA: 0x000610DC File Offset: 0x0005F2DC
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

		// Token: 0x1700082E RID: 2094
		// (get) Token: 0x06001BBA RID: 7098 RVA: 0x000610F5 File Offset: 0x0005F2F5
		// (set) Token: 0x06001BBB RID: 7099 RVA: 0x000610FD File Offset: 0x0005F2FD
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

		// Token: 0x1700082F RID: 2095
		// (get) Token: 0x06001BBC RID: 7100 RVA: 0x00061106 File Offset: 0x0005F306
		// (set) Token: 0x06001BBD RID: 7101 RVA: 0x00061118 File Offset: 0x0005F318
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

		// Token: 0x17000830 RID: 2096
		// (get) Token: 0x06001BBE RID: 7102 RVA: 0x00061131 File Offset: 0x0005F331
		// (set) Token: 0x06001BBF RID: 7103 RVA: 0x00061143 File Offset: 0x0005F343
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

		// Token: 0x17000831 RID: 2097
		// (get) Token: 0x06001BC0 RID: 7104 RVA: 0x0006115C File Offset: 0x0005F35C
		// (set) Token: 0x06001BC1 RID: 7105 RVA: 0x0006116E File Offset: 0x0005F36E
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

		// Token: 0x17000832 RID: 2098
		// (get) Token: 0x06001BC2 RID: 7106 RVA: 0x00061187 File Offset: 0x0005F387
		// (set) Token: 0x06001BC3 RID: 7107 RVA: 0x00061199 File Offset: 0x0005F399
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

		// Token: 0x06001BC4 RID: 7108 RVA: 0x000611B4 File Offset: 0x0005F3B4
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

		// Token: 0x06001BC5 RID: 7109 RVA: 0x00061339 File Offset: 0x0005F539
		public override void Serialize(ILittleEndianOutput out1)
		{
			out1.WriteByte((int)this.WSBool1);
			out1.WriteByte((int)this.WSBool2);
		}

		// Token: 0x17000833 RID: 2099
		// (get) Token: 0x06001BC6 RID: 7110 RVA: 0x00061353 File Offset: 0x0005F553
		protected override int DataSize
		{
			get
			{
				return 2;
			}
		}

		// Token: 0x17000834 RID: 2100
		// (get) Token: 0x06001BC7 RID: 7111 RVA: 0x00061356 File Offset: 0x0005F556
		public override short Sid
		{
			get
			{
				return 129;
			}
		}

		// Token: 0x06001BC8 RID: 7112 RVA: 0x00061360 File Offset: 0x0005F560
		public override object Clone()
		{
			return new WSBoolRecord
			{
				field_1_wsbool = this.field_1_wsbool,
				field_2_wsbool = this.field_2_wsbool
			};
		}

		// Token: 0x04000FFB RID: 4091
		public const short sid = 129;

		// Token: 0x04000FFC RID: 4092
		private byte field_1_wsbool;

		// Token: 0x04000FFD RID: 4093
		private byte field_2_wsbool;

		// Token: 0x04000FFE RID: 4094
		private static BitField autobreaks = BitFieldFactory.GetInstance(1);

		// Token: 0x04000FFF RID: 4095
		private static BitField dialog = BitFieldFactory.GetInstance(16);

		// Token: 0x04001000 RID: 4096
		private static BitField applystyles = BitFieldFactory.GetInstance(32);

		// Token: 0x04001001 RID: 4097
		private static BitField rowsumsbelow = BitFieldFactory.GetInstance(64);

		// Token: 0x04001002 RID: 4098
		private static BitField rowsumsright = BitFieldFactory.GetInstance(128);

		// Token: 0x04001003 RID: 4099
		private static BitField fittopage = BitFieldFactory.GetInstance(1);

		// Token: 0x04001004 RID: 4100
		private static BitField Displayguts = BitFieldFactory.GetInstance(6);

		// Token: 0x04001005 RID: 4101
		private static BitField alternateexpression = BitFieldFactory.GetInstance(64);

		// Token: 0x04001006 RID: 4102
		private static BitField alternateformula = BitFieldFactory.GetInstance(128);
	}
}
