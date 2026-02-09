using System;
using System.Text;
using NPOI.Util;

namespace NPOI.HSSF.Record.PivotTable
{
	// Token: 0x02000292 RID: 658
	public class ViewFieldsRecord : StandardRecord
	{
		// Token: 0x060018A8 RID: 6312 RVA: 0x00057784 File Offset: 0x00055984
		public ViewFieldsRecord(RecordInputStream in1)
		{
			this.sxaxis = (int)in1.ReadShort();
			this.cSub = (int)in1.ReadShort();
			this.grbitSub = (int)in1.ReadShort();
			this.cItm = (int)in1.ReadShort();
			int num = in1.ReadUShort();
			if (num != 65535)
			{
				int num2 = in1.ReadByte();
				if ((num2 & 1) != 0)
				{
					this._name = in1.ReadUnicodeLEString(num);
					return;
				}
				this._name = in1.ReadCompressedUnicode(num);
			}
		}

		// Token: 0x060018A9 RID: 6313 RVA: 0x00057800 File Offset: 0x00055A00
		public override void Serialize(ILittleEndianOutput out1)
		{
			out1.WriteShort(this.sxaxis);
			out1.WriteShort(this.cSub);
			out1.WriteShort(this.grbitSub);
			out1.WriteShort(this.cItm);
			if (this._name != null)
			{
				StringUtil.WriteUnicodeString(out1, this._name);
				return;
			}
			out1.WriteShort(65535);
		}

		// Token: 0x17000715 RID: 1813
		// (get) Token: 0x060018AA RID: 6314 RVA: 0x0005785D File Offset: 0x00055A5D
		protected override int DataSize
		{
			get
			{
				if (this._name == null)
				{
					return 10;
				}
				return 11 + this._name.Length * (StringUtil.HasMultibyte(this._name) ? 2 : 1);
			}
		}

		// Token: 0x17000716 RID: 1814
		// (get) Token: 0x060018AB RID: 6315 RVA: 0x0005788A File Offset: 0x00055A8A
		public override short Sid
		{
			get
			{
				return 177;
			}
		}

		// Token: 0x060018AC RID: 6316 RVA: 0x00057894 File Offset: 0x00055A94
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("[SXVD]\n");
			stringBuilder.Append("    .sxaxis    = ").Append(HexDump.ShortToHex(this.sxaxis)).Append('\n');
			stringBuilder.Append("    .cSub      = ").Append(HexDump.ShortToHex(this.cSub)).Append('\n');
			stringBuilder.Append("    .grbitSub  = ").Append(HexDump.ShortToHex(this.grbitSub)).Append('\n');
			stringBuilder.Append("    .cItm      = ").Append(HexDump.ShortToHex(this.cItm)).Append('\n');
			stringBuilder.Append("    .name      = ").Append(this._name).Append('\n');
			stringBuilder.Append("[/SXVD]\n");
			return stringBuilder.ToString();
		}

		// Token: 0x04000E73 RID: 3699
		public const short sid = 177;

		// Token: 0x04000E74 RID: 3700
		private const int STRING_NOT_PRESENT_LEN = 65535;

		// Token: 0x04000E75 RID: 3701
		private const int BASE_SIZE = 10;

		// Token: 0x04000E76 RID: 3702
		private int sxaxis;

		// Token: 0x04000E77 RID: 3703
		private int cSub;

		// Token: 0x04000E78 RID: 3704
		private int grbitSub;

		// Token: 0x04000E79 RID: 3705
		private int cItm;

		// Token: 0x04000E7A RID: 3706
		private string _name;

		// Token: 0x02000293 RID: 659
		private enum Axis
		{
			// Token: 0x04000E7C RID: 3708
			NoAxis,
			// Token: 0x04000E7D RID: 3709
			Row,
			// Token: 0x04000E7E RID: 3710
			Column,
			// Token: 0x04000E7F RID: 3711
			Page = 4,
			// Token: 0x04000E80 RID: 3712
			Data = 8
		}
	}
}
