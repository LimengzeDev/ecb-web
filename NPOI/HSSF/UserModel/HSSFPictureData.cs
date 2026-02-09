using System;
using NPOI.DDF;
using NPOI.SS.UserModel;
using NPOI.Util;

namespace NPOI.HSSF.UserModel
{
	// Token: 0x020003AD RID: 941
	public class HSSFPictureData : IPictureData
	{
		// Token: 0x06002408 RID: 9224 RVA: 0x00074F1E File Offset: 0x0007311E
		public HSSFPictureData(EscherBlipRecord blip)
		{
			this.blip = blip;
		}

		// Token: 0x17000ABC RID: 2748
		// (get) Token: 0x06002409 RID: 9225 RVA: 0x00074F30 File Offset: 0x00073130
		public byte[] Data
		{
			get
			{
				byte[] array = this.blip.PictureData;
				if (PngUtils.MatchesPngHeader(array, 16))
				{
					byte[] array2 = new byte[array.Length - 16];
					Array.Copy(array, 16, array2, 0, array2.Length);
					array = array2;
				}
				return array;
			}
		}

		// Token: 0x17000ABD RID: 2749
		// (get) Token: 0x0600240A RID: 9226 RVA: 0x00074F6F File Offset: 0x0007316F
		public int Format
		{
			get
			{
				return (int)(this.blip.RecordId - -4072);
			}
		}

		// Token: 0x0600240B RID: 9227 RVA: 0x00074F84 File Offset: 0x00073184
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

		// Token: 0x17000ABE RID: 2750
		// (get) Token: 0x0600240C RID: 9228 RVA: 0x00074FEC File Offset: 0x000731EC
		public string MimeType
		{
			get
			{
				switch (this.blip.RecordId)
				{
				case -4070:
					return "image/x-emf";
				case -4069:
					return "image/x-wmf";
				case -4068:
					return "image/x-pict";
				case -4067:
					return "image/jpeg";
				case -4066:
					return "image/png";
				case -4065:
					return "image/bmp";
				default:
					return "image/unknown";
				}
			}
		}

		// Token: 0x17000ABF RID: 2751
		// (get) Token: 0x0600240D RID: 9229 RVA: 0x00075054 File Offset: 0x00073254
		public PictureType PictureType
		{
			get
			{
				switch (this.blip.RecordId)
				{
				case -4070:
					return PictureType.EMF;
				case -4069:
					return PictureType.WMF;
				case -4068:
					return PictureType.PICT;
				case -4067:
					return PictureType.JPEG;
				case -4066:
					return PictureType.PNG;
				case -4065:
					return PictureType.DIB;
				default:
					return PictureType.Unknown;
				}
			}
		}

		// Token: 0x04001264 RID: 4708
		public const short MSOBI_WMF = 8544;

		// Token: 0x04001265 RID: 4709
		public const short MSOBI_EMF = 15680;

		// Token: 0x04001266 RID: 4710
		public const short MSOBI_PICT = 21536;

		// Token: 0x04001267 RID: 4711
		public const short MSOBI_PNG = 28160;

		// Token: 0x04001268 RID: 4712
		public const short MSOBI_JPEG = 18080;

		// Token: 0x04001269 RID: 4713
		public const short MSOBI_DIB = 31360;

		// Token: 0x0400126A RID: 4714
		public const short FORMAT_MASK = -16;

		// Token: 0x0400126B RID: 4715
		private EscherBlipRecord blip;
	}
}
