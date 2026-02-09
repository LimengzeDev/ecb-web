using System;
using System.Drawing;
using ThoughtWorks.QRCode.Codec;

namespace ECB.PC.Web.ECB.PC
{
	// Token: 0x02000063 RID: 99
	public class QRCodeHelper
	{
		// Token: 0x0600027C RID: 636 RVA: 0x0002F6E0 File Offset: 0x0002D8E0
		public static Bitmap Create(string content)
		{
			Bitmap result;
			try
			{
				Bitmap bitmap = new QRCodeEncoder
				{
					QRCodeEncodeMode = QRCodeEncoder.ENCODE_MODE.BYTE,
					QRCodeScale = 4,
					QRCodeVersion = 0,
					QRCodeErrorCorrect = QRCodeEncoder.ERROR_CORRECTION.M
				}.Encode(content);
				result = bitmap;
			}
			catch (Exception ex)
			{
				result = null;
			}
			return result;
		}

		// Token: 0x0600027D RID: 637 RVA: 0x0002F738 File Offset: 0x0002D938
		private static Bitmap GetLocalLog(string fileName)
		{
			return new Bitmap(fileName);
		}

		// Token: 0x0600027E RID: 638 RVA: 0x0002F754 File Offset: 0x0002D954
		public static Bitmap CreateQRCodeWithLogo(string content, string logopath)
		{
			Bitmap qrImg = QRCodeHelper.Create(content);
			Bitmap localLog = QRCodeHelper.GetLocalLog(logopath);
			ImageUtility imageUtility = new ImageUtility();
			return imageUtility.MergeQrImg(qrImg, localLog, 0.23);
		}
	}
}
