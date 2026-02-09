using System;
using NPOI.DDF;

namespace NPOI.HSSF.UserModel
{
	// Token: 0x02000197 RID: 407
	public class HSSFPictureData
	{
		// Token: 0x06000F9D RID: 3997 RVA: 0x00029C65 File Offset: 0x00027E65
		public HSSFPictureData(EscherBlipRecord blip)
		{
			this.blip = blip;
		}

		// Token: 0x170004A7 RID: 1191
		// (get) Token: 0x06000F9E RID: 3998 RVA: 0x00029C74 File Offset: 0x00027E74
		public byte[] Data
		{
			get
			{
				return this.blip.PictureData;
			}
		}

		// Token: 0x170004A8 RID: 1192
		// (get) Token: 0x06000F9F RID: 3999 RVA: 0x00029C81 File Offset: 0x00027E81
		public int Format
		{
			get
			{
				return (int)(this.blip.RecordId - -4072);
			}
		}

		// Token: 0x06000FA0 RID: 4000 RVA: 0x00029C94 File Offset: 0x00027E94
		public string SuggestFileExtension()
		{
			switch (this.blip.RecordId)
			{
			case -4070:
				return "emf";
			case -4069:
				return "wmf";
			case -4068:
				return "pict";
			case -4067:
				return "jpeg";
			case -4066:
				return "png";
			case -4065:
				return "dib";
			default:
				return "";
			}
		}

		// Token: 0x040006BD RID: 1725
		public const short MSOBI_WMF = 8544;

		// Token: 0x040006BE RID: 1726
		public const short MSOBI_EMF = 15680;

		// Token: 0x040006BF RID: 1727
		public const short MSOBI_PICT = 21536;

		// Token: 0x040006C0 RID: 1728
		public const short MSOBI_PNG = 28160;

		// Token: 0x040006C1 RID: 1729
		public const short MSOBI_JPEG = 18080;

		// Token: 0x040006C2 RID: 1730
		public const short MSOBI_DIB = 31360;

		// Token: 0x040006C3 RID: 1731
		public static short FORMAT_MASK = -16;

		// Token: 0x040006C4 RID: 1732
		private EscherBlipRecord blip;
	}
}
