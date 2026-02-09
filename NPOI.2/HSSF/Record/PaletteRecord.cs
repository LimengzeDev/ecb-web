using System;
using System.Collections.Generic;
using System.Text;
using NPOI.Util;

namespace NPOI.HSSF.Record
{
	// Token: 0x0200020B RID: 523
	public class PaletteRecord : Record
	{
		// Token: 0x060012C8 RID: 4808 RVA: 0x000308D0 File Offset: 0x0002EAD0
		public PaletteRecord()
		{
			PColor[] array = PaletteRecord.CreateDefaultPalette();
			this.field_2_colors = new List<PColor>(array.Length);
			for (int i = 0; i < array.Length; i++)
			{
				this.field_2_colors.Add(array[i]);
			}
		}

		// Token: 0x060012C9 RID: 4809 RVA: 0x00030914 File Offset: 0x0002EB14
		public PaletteRecord(RecordInputStream in1)
		{
			short num = in1.ReadShort();
			this.field_2_colors = new List<PColor>((int)num);
			for (int i = 0; i < (int)num; i++)
			{
				this.field_2_colors.Add(new PColor(in1));
			}
		}

		// Token: 0x060012CA RID: 4810 RVA: 0x00030958 File Offset: 0x0002EB58
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("[PALETTE]\n");
			stringBuilder.Append("  numcolors     = ").Append(this.field_2_colors.Count).Append('\n');
			for (int i = 0; i < this.field_2_colors.Count; i++)
			{
				PColor pcolor = this.field_2_colors[i];
				stringBuilder.Append("* colornum      = ").Append(i).Append('\n');
				stringBuilder.Append(pcolor.ToString());
				stringBuilder.Append("/*colornum      = ").Append(i).Append('\n');
			}
			stringBuilder.Append("[/PALETTE]\n");
			return stringBuilder.ToString();
		}

		// Token: 0x060012CB RID: 4811 RVA: 0x00030A10 File Offset: 0x0002EC10
		public override int Serialize(int offset, byte[] data)
		{
			LittleEndian.PutShort(data, offset, 146);
			LittleEndian.PutShort(data, 2 + offset, (short)(this.RecordSize - 4));
			LittleEndian.PutShort(data, 4 + offset, (short)this.field_2_colors.Count);
			for (int i = 0; i < this.field_2_colors.Count; i++)
			{
				PColor pcolor = this.field_2_colors[i];
				pcolor.Serialize(data, 6 + offset + i * 4);
			}
			return this.RecordSize;
		}

		// Token: 0x17000568 RID: 1384
		// (get) Token: 0x060012CC RID: 4812 RVA: 0x00030A87 File Offset: 0x0002EC87
		public override int RecordSize
		{
			get
			{
				return 6 + this.field_2_colors.Count * 4;
			}
		}

		// Token: 0x17000569 RID: 1385
		// (get) Token: 0x060012CD RID: 4813 RVA: 0x00030A98 File Offset: 0x0002EC98
		public override short Sid
		{
			get
			{
				return 146;
			}
		}

		// Token: 0x060012CE RID: 4814 RVA: 0x00030AA0 File Offset: 0x0002ECA0
		public byte[] GetColor(short byteIndex)
		{
			int num = (int)(byteIndex - PaletteRecord.FIRST_COLOR_INDEX);
			if (num < 0 || num >= this.field_2_colors.Count)
			{
				return null;
			}
			PColor pcolor = this.field_2_colors[num];
			return new byte[]
			{
				pcolor.red,
				pcolor.green,
				pcolor.blue
			};
		}

		// Token: 0x060012CF RID: 4815 RVA: 0x00030AFC File Offset: 0x0002ECFC
		public void SetColor(short byteIndex, byte red, byte green, byte blue)
		{
			int num = (int)(byteIndex - PaletteRecord.FIRST_COLOR_INDEX);
			if (num < 0 || num >= (int)PaletteRecord.STANDARD_PALETTE_SIZE)
			{
				return;
			}
			while (this.field_2_colors.Count <= num)
			{
				this.field_2_colors.Add(new PColor(0, 0, 0));
			}
			PColor value = new PColor((int)red, (int)green, (int)blue);
			this.field_2_colors[num] = value;
		}

		// Token: 0x060012D0 RID: 4816 RVA: 0x00030B58 File Offset: 0x0002ED58
		private static PColor[] CreateDefaultPalette()
		{
			return new PColor[]
			{
				PaletteRecord.pc(0, 0, 0),
				PaletteRecord.pc(255, 255, 255),
				PaletteRecord.pc(255, 0, 0),
				PaletteRecord.pc(0, 255, 0),
				PaletteRecord.pc(0, 0, 255),
				PaletteRecord.pc(255, 255, 0),
				PaletteRecord.pc(255, 0, 255),
				PaletteRecord.pc(0, 255, 255),
				PaletteRecord.pc(128, 0, 0),
				PaletteRecord.pc(0, 128, 0),
				PaletteRecord.pc(0, 0, 128),
				PaletteRecord.pc(128, 128, 0),
				PaletteRecord.pc(128, 0, 128),
				PaletteRecord.pc(0, 128, 128),
				PaletteRecord.pc(192, 192, 192),
				PaletteRecord.pc(128, 128, 128),
				PaletteRecord.pc(153, 153, 255),
				PaletteRecord.pc(153, 51, 102),
				PaletteRecord.pc(255, 255, 204),
				PaletteRecord.pc(204, 255, 255),
				PaletteRecord.pc(102, 0, 102),
				PaletteRecord.pc(255, 128, 128),
				PaletteRecord.pc(0, 102, 204),
				PaletteRecord.pc(204, 204, 255),
				PaletteRecord.pc(0, 0, 128),
				PaletteRecord.pc(255, 0, 255),
				PaletteRecord.pc(255, 255, 0),
				PaletteRecord.pc(0, 255, 255),
				PaletteRecord.pc(128, 0, 128),
				PaletteRecord.pc(128, 0, 0),
				PaletteRecord.pc(0, 128, 128),
				PaletteRecord.pc(0, 0, 255),
				PaletteRecord.pc(0, 204, 255),
				PaletteRecord.pc(204, 255, 255),
				PaletteRecord.pc(204, 255, 204),
				PaletteRecord.pc(255, 255, 153),
				PaletteRecord.pc(153, 204, 255),
				PaletteRecord.pc(255, 153, 204),
				PaletteRecord.pc(204, 153, 255),
				PaletteRecord.pc(255, 204, 153),
				PaletteRecord.pc(51, 102, 255),
				PaletteRecord.pc(51, 204, 204),
				PaletteRecord.pc(153, 204, 0),
				PaletteRecord.pc(255, 204, 0),
				PaletteRecord.pc(255, 153, 0),
				PaletteRecord.pc(255, 102, 0),
				PaletteRecord.pc(102, 102, 153),
				PaletteRecord.pc(150, 150, 150),
				PaletteRecord.pc(0, 51, 102),
				PaletteRecord.pc(51, 153, 102),
				PaletteRecord.pc(0, 51, 0),
				PaletteRecord.pc(51, 51, 0),
				PaletteRecord.pc(153, 51, 0),
				PaletteRecord.pc(153, 51, 102),
				PaletteRecord.pc(51, 51, 153),
				PaletteRecord.pc(51, 51, 51)
			};
		}

		// Token: 0x060012D1 RID: 4817 RVA: 0x00030FA7 File Offset: 0x0002F1A7
		private static PColor pc(int r, int g, int b)
		{
			return new PColor(r, g, b);
		}

		// Token: 0x0400085B RID: 2139
		public const short sid = 146;

		// Token: 0x0400085C RID: 2140
		public static byte STANDARD_PALETTE_SIZE = 56;

		// Token: 0x0400085D RID: 2141
		public static short FIRST_COLOR_INDEX = 8;

		// Token: 0x0400085E RID: 2142
		private List<PColor> field_2_colors;
	}
}
