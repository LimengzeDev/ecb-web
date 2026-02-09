using System;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;

namespace YunEdu.Common
{
	// Token: 0x02000017 RID: 23
	public class ImgHelper
	{
		// Token: 0x060000A0 RID: 160 RVA: 0x0000875C File Offset: 0x0000775C
		public static string ImgToBase64String(string Imagefilename)
		{
			MemoryStream memoryStream = new MemoryStream();
			string result;
			try
			{
				bool flag = !File.Exists(Imagefilename);
				if (flag)
				{
					result = "";
				}
				else
				{
					Bitmap bitmap = new Bitmap(Imagefilename);
					bitmap.Save(memoryStream, ImageFormat.Jpeg);
					byte[] buffer = memoryStream.GetBuffer();
					result = Convert.ToBase64String(buffer);
				}
			}
			finally
			{
				memoryStream.Close();
			}
			return result;
		}
	}
}
