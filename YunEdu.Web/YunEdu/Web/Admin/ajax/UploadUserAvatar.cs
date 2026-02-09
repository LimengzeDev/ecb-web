using System;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using System.Web;
using YunEdu.BLL;
using YunEdu.Common.DEncrypt;

namespace YunEdu.Web.Admin.ajax
{
	// Token: 0x02000040 RID: 64
	public class UploadUserAvatar : IHttpHandler
	{
		// Token: 0x0600016A RID: 362 RVA: 0x00015988 File Offset: 0x00013B88
		public void ProcessRequest(HttpContext context)
		{
			try
			{
				Guid userId = Guid.Parse(DESEncrypt.Decrypt(context.Request.Cookies["UserId"].Value));
				string arg = DESEncrypt.Decrypt(context.Request.Cookies["UserName"].Value);
				string arg2 = context.Request.Form["ColumnPath"].Replace("|", "/");
				string photo = string.Format("/avatar/{0}/{1}.jpg", arg2, arg);
				string path = context.Server.MapPath(string.Format("/avatar/{0}", arg2));
				string path2 = context.Server.MapPath(string.Format("/avatar/{0}/{1}.jpg", arg2, arg));
				if (!Directory.Exists(path))
				{
					Directory.CreateDirectory(path);
				}
				string input = context.Request.Form["image"];
				byte[] bytes = Convert.FromBase64String(Regex.Split(input, "base64,", RegexOptions.IgnoreCase).Last<string>());
				File.WriteAllBytes(path2, bytes);
				aspnet_Membership aspnet_Membership = new aspnet_Membership();
				aspnet_Membership.UpdatePhoto(photo, userId);
				context.Response.Write("ok");
			}
			catch
			{
			}
		}

		// Token: 0x17000020 RID: 32
		// (get) Token: 0x0600016B RID: 363 RVA: 0x00015ACC File Offset: 0x00013CCC
		public bool IsReusable
		{
			get
			{
				return false;
			}
		}
	}
}
