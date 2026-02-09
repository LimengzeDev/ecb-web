using System;

namespace NPOI.DDF
{
	// Token: 0x020003D9 RID: 985
	public class EscherRGBProperty : EscherSimpleProperty
	{
		// Token: 0x060023B0 RID: 9136 RVA: 0x00068E20 File Offset: 0x00067020
		public EscherRGBProperty(short propertyNumber, int rgbColor) : base(propertyNumber, rgbColor)
		{
		}

		// Token: 0x170009E4 RID: 2532
		// (get) Token: 0x060023B1 RID: 9137 RVA: 0x00068E2A File Offset: 0x0006702A
		public int RgbColor
		{
			get
			{
				return this.propertyValue;
			}
		}

		// Token: 0x170009E5 RID: 2533
		// (get) Token: 0x060023B2 RID: 9138 RVA: 0x00068E32 File Offset: 0x00067032
		public byte Red
		{
			get
			{
				return (byte)(this.propertyValue & 255);
			}
		}

		// Token: 0x170009E6 RID: 2534
		// (get) Token: 0x060023B3 RID: 9139 RVA: 0x00068E41 File Offset: 0x00067041
		public byte Green
		{
			get
			{
				return (byte)(this.propertyValue >> 8 & 255);
			}
		}

		// Token: 0x170009E7 RID: 2535
		// (get) Token: 0x060023B4 RID: 9140 RVA: 0x00068E52 File Offset: 0x00067052
		public byte Blue
		{
			get
			{
				return (byte)(this.propertyValue >> 16 & 255);
			}
		}
	}
}
