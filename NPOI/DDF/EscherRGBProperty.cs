using System;
using System.Text;
using NPOI.Util;

namespace NPOI.DDF
{
	// Token: 0x02000135 RID: 309
	public class EscherRGBProperty : EscherSimpleProperty
	{
		// Token: 0x0600087D RID: 2173 RVA: 0x000228A4 File Offset: 0x00020AA4
		public EscherRGBProperty(short propertyNumber, int rgbColor) : base(propertyNumber, rgbColor)
		{
		}

		// Token: 0x17000278 RID: 632
		// (get) Token: 0x0600087E RID: 2174 RVA: 0x000228AE File Offset: 0x00020AAE
		public int RgbColor
		{
			get
			{
				return this.propertyValue;
			}
		}

		// Token: 0x17000279 RID: 633
		// (get) Token: 0x0600087F RID: 2175 RVA: 0x000228B6 File Offset: 0x00020AB6
		public byte Red
		{
			get
			{
				return (byte)(this.propertyValue & 255);
			}
		}

		// Token: 0x1700027A RID: 634
		// (get) Token: 0x06000880 RID: 2176 RVA: 0x000228C5 File Offset: 0x00020AC5
		public byte Green
		{
			get
			{
				return (byte)(this.propertyValue >> 8 & 255);
			}
		}

		// Token: 0x1700027B RID: 635
		// (get) Token: 0x06000881 RID: 2177 RVA: 0x000228D6 File Offset: 0x00020AD6
		public byte Blue
		{
			get
			{
				return (byte)(this.propertyValue >> 16 & 255);
			}
		}

		// Token: 0x06000882 RID: 2178 RVA: 0x000228E8 File Offset: 0x00020AE8
		public override string ToXml(string tab)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(tab).Append("<").Append(base.GetType().Name).Append(" id=\"0x").Append(HexDump.ToHex(this.Id)).Append("\" name=\"").Append(this.Name).Append("\" blipId=\"").Append(this.IsBlipId).Append("\" value=\"0x").Append(HexDump.ToHex(this.propertyValue)).Append("\"/>\n");
			return stringBuilder.ToString();
		}
	}
}
