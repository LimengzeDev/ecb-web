using System;
using System.Collections.Generic;
using System.Text;
using NPOI.Util;

namespace NPOI.HSSF.Record
{
	// Token: 0x02000287 RID: 647
	public class PaletteRecord : StandardRecord
	{
		// Token: 0x0600185A RID: 6234 RVA: 0x00055E50 File Offset: 0x00054050
		public PaletteRecord()
		{
			PColor[] array = PaletteRecord.CreateDefaultPalette();
			this.field_2_colors = new List<PColor>(array.Length);
			for (int i = 0; i < array.Length; i++)
			{
				this.field_2_colors.Add(array[i]);
			}
		}

		// Token: 0x0600185B RID: 6235 RVA: 0x00055E94 File Offset: 0x00054094
		public PaletteRecord(RecordInputStream in1)
		{
			short num = in1.ReadShort();
			this.field_2_colors = new List<PColor>((int)num);
			for (int i = 0; i < (int)num; i++)
			{
				this.field_2_colors.Add(new PColor(in1));
			}
		}

		// Token: 0x170006FC RID: 1788
		// (get) Token: 0x0600185C RID: 6236 RVA: 0x00055ED7 File Offset: 0x000540D7
		public short NumColors
		{
			get
			{
				return (short)this.field_2_colors.Count;
			}
		}

		// Token: 0x0600185D RID: 6237 RVA: 0x00055EE5 File Offset: 0x000540E5
		public void ClearColors()
		{
			this.field_2_colors.Clear();
		}

		// Token: 0x0600185E RID: 6238 RVA: 0x00055EF4 File Offset: 0x000540F4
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

		// Token: 0x0600185F RID: 6239 RVA: 0x00055FAC File Offset: 0x000541AC
		public override void Serialize(ILittleEndianOutput out1)
		{
			out1.WriteShort(this.field_2_colors.Count);
			for (int i = 0; i < this.field_2_colors.Count; i++)
			{
				this.field_2_colors[i].Serialize(out1);
			}
		}

		// Token: 0x170006FD RID: 1789
		// (get) Token: 0x06001860 RID: 6240 RVA: 0x00055FF2 File Offset: 0x000541F2
		protected override int DataSize
		{
			get
			{
				return 2 + this.field_2_colors.Count * 4;
			}
		}

		// Token: 0x170006FE RID: 1790
		// (get) Token: 0x06001861 RID: 6241 RVA: 0x00056003 File Offset: 0x00054203
		public override short Sid
		{
			get
			{
				return 146;
			}
		}

		// Token: 0x06001862 RID: 6242 RVA: 0x0005600C File Offset: 0x0005420C
		public byte[] GetColor(short byteIndex)
		{
			int num = (int)(byteIndex - 8);
			if (num < 0 || num >= this.field_2_colors.Count)
			{
				return null;
			}
			PColor pcolor = this.field_2_colors[num];
			return new byte[]
			{
				pcolor._red,
				pcolor._green,
				pcolor._blue
			};
		}

		// Token: 0x06001863 RID: 6243 RVA: 0x00056064 File Offset: 0x00054264
		public void SetColor(short byteIndex, byte red, byte green, byte blue)
		{
			int num = (int)(byteIndex - 8);
			if (num < 0 || num >= 56)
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

		// Token: 0x06001864 RID: 6244 RVA: 0x000560B8 File Offset: 0x000542B8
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

		// Token: 0x06001865 RID: 6245 RVA: 0x00056507 File Offset: 0x00054707
		private static PColor pc(int r, int g, int b)
		{
			return new PColor(r, g, b);
		}

		// Token: 0x04000E2C RID: 3628
		public const short sid = 146;

		// Token: 0x04000E2D RID: 3629
		public const byte STANDARD_PALETTE_SIZE = 56;

		// Token: 0x04000E2E RID: 3630
		public const short FIRST_COLOR_INDEX = 8;

		// Token: 0x04000E2F RID: 3631
		private List<PColor> field_2_colors;
	}
}
