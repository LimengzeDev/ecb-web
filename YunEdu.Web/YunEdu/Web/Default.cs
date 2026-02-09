using System;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Xml;
using YunEdu.Common.DEncrypt;

namespace YunEdu.Web
{
	// Token: 0x020001F2 RID: 498
	public class Default : Page
	{
		// Token: 0x06000E8C RID: 3724 RVA: 0x00132A40 File Offset: 0x00130C40
		protected void Page_Load(object sender, EventArgs e)
		{
			this.InitPageView();
		}

		// Token: 0x06000E8D RID: 3725 RVA: 0x00132A48 File Offset: 0x00130C48
		private void InitPageView()
		{
			XmlDocument xmlDocument = new XmlDocument();
			xmlDocument.Load(base.Server.MapPath("/config/site.config.xml"));
			if (xmlDocument != null)
			{
				string arg = DESEncrypt.Encrypt(base.Request.Url.Authority.ToLower(), "Xue@Yun%66");
				XmlNode xmlNode = xmlDocument.SelectSingleNode(string.Format("/config/Area[@domain='{0}']", arg));
				if (xmlNode == null)
				{
					xmlNode = xmlDocument.SelectSingleNode(string.Format("/config/Area[@configId='{0}']", "00000000-0000-0000-0000-000000000000"));
				}
				if (xmlNode != null)
				{
					string url = "/login.aspx";
					if (!string.IsNullOrEmpty(xmlNode.Attributes["defaultIndex"].Value))
					{
						url = DESEncrypt.Decrypt(xmlNode.Attributes["defaultIndex"].Value, "Xue@Yun%66");
					}
					base.Response.Redirect(url);
				}
			}
		}

		// Token: 0x04001EEC RID: 7916
		protected HtmlForm form1;
	}
}
