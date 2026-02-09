using System;
using System.IO;
using System.Text;
using System.Web;
using System.Web.UI;
using YunEdu.Common;
using YunEdu.Common.DEncrypt;

namespace YunEdu.Web.Admin
{
	// Token: 0x020000CC RID: 204
	public class download : Page
	{
		// Token: 0x06000595 RID: 1429 RVA: 0x0007C1F4 File Offset: 0x0007A3F4
		protected void Page_Load(object sender, EventArgs e)
		{
			if (!base.IsPostBack)
			{
				try
				{
					string filePath = "";
					string fileName = "";
					if (base.Request.QueryString["path"] != null)
					{
						filePath = DESEncrypt.Decrypt(base.Request.QueryString["path"]);
					}
					if (base.Request.QueryString["name"] != null)
					{
						fileName = DESEncrypt.Decrypt(base.Request.QueryString["name"]);
					}
					this.downloadfile(filePath, fileName);
				}
				catch
				{
					MessageBox.Show(this, "资源不存在！");
				}
			}
		}

		// Token: 0x06000596 RID: 1430 RVA: 0x0007C2A4 File Offset: 0x0007A4A4
		protected void downloadfile(string filePath, string fileName)
		{
			FileInfo fileInfo = new FileInfo(base.Server.MapPath(filePath));
			if (fileInfo.Exists)
			{
				base.Response.Clear();
				base.Response.ClearContent();
				base.Response.ClearHeaders();
				base.Response.AddHeader("Content-Disposition", "attachment;filename=" + HttpUtility.UrlEncode(fileName, Encoding.UTF8));
				base.Response.AddHeader("Content-Length", fileInfo.Length.ToString());
				base.Response.AddHeader("Content-Transfer-Encoding", "binary");
				base.Response.ContentType = "application/octet-stream";
				base.Response.ContentEncoding = Encoding.GetEncoding("utf-8");
				base.Response.WriteFile(fileInfo.FullName);
				base.Response.Flush();
				base.Response.End();
				return;
			}
			MessageBox.Show(this, "资源不存在！");
		}
	}
}
