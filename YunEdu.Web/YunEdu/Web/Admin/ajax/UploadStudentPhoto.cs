using System;
using System.IO;
using System.Web;

namespace YunEdu.Web.Admin.ajax
{
	// Token: 0x0200010E RID: 270
	public class UploadStudentPhoto : IHttpHandler
	{
		// Token: 0x0600072E RID: 1838 RVA: 0x0009B2A8 File Offset: 0x000994A8
		public void ProcessRequest(HttpContext context)
		{
			context.Response.ContentType = "text/plain";
			context.Response.Charset = "utf-8";
			HttpPostedFile httpPostedFile = context.Request.Files["Filedata"];
			string text = context.Request["photoName"];
			string text2 = context.Request["folder"].ToString();
			string text3 = HttpContext.Current.Server.MapPath(text2) + "\\";
			if (httpPostedFile != null)
			{
				if (!Directory.Exists(text3))
				{
					Directory.CreateDirectory(text3);
				}
				if (string.IsNullOrEmpty(text))
				{
					text = DateTime.Now.ToString("yyyyMMddmmhhssfff");
				}
				string str = httpPostedFile.FileName.Substring(httpPostedFile.FileName.LastIndexOf(".") + 1);
				string text4 = text3 + text + "." + str;
				httpPostedFile.SaveAs(text4);
				if (text4.ToLower().LastIndexOf("\\userfiles") >= 0)
				{
					text4.Substring(text4.ToLower().LastIndexOf("\\userfiles"));
				}
				if (text4.ToLower().LastIndexOf("\\upload") >= 0)
				{
					text4.Substring(text4.ToLower().LastIndexOf("\\upload"));
				}
				text4.Replace("\\", "/");
				context.Response.Write(text2 + text + "." + str);
			}
		}

		// Token: 0x17000065 RID: 101
		// (get) Token: 0x0600072F RID: 1839 RVA: 0x0009B41A File Offset: 0x0009961A
		public bool IsReusable
		{
			get
			{
				return false;
			}
		}
	}
}
