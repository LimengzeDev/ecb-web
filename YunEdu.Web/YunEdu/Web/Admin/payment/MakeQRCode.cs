using System;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Text;
using System.Web.UI;
using ThoughtWorks.QRCode.Codec;

namespace YunEdu.Web.Admin.payment
{
	// Token: 0x02000074 RID: 116
	public class MakeQRCode : Page
	{
		// Token: 0x060002D9 RID: 729 RVA: 0x00034D6C File Offset: 0x00032F6C
		protected void Page_Load(object sender, EventArgs e)
		{
			if (base.User.Identity.IsAuthenticated && !string.IsNullOrEmpty(base.Request.QueryString["data"]))
			{
				string content = base.Request.QueryString["data"];
				Bitmap bitmap = new QRCodeEncoder
				{
					QRCodeEncodeMode = QRCodeEncoder.ENCODE_MODE.BYTE,
					QRCodeErrorCorrect = QRCodeEncoder.ERROR_CORRECTION.M,
					QRCodeVersion = 0,
					QRCodeScale = 4
				}.Encode(content, Encoding.Default);
				MemoryStream memoryStream = new MemoryStream();
				bitmap.Save(memoryStream, ImageFormat.Png);
				base.Response.BinaryWrite(memoryStream.GetBuffer());
				base.Response.End();
			}
		}
	}
}
