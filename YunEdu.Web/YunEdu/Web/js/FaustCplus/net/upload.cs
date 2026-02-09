using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Web;
using YunEdu.BLL;
using YunEdu.Common.DEncrypt;

namespace YunEdu.Web.js.FaustCplus.net
{
	// Token: 0x02000210 RID: 528
	public class upload : IHttpHandler
	{
		// Token: 0x06000F75 RID: 3957 RVA: 0x00143B90 File Offset: 0x00141D90
		public void ProcessRequest(HttpContext context)
		{
			try
			{
				Stream inputStream = context.Request.InputStream;
				byte[] array = new byte[inputStream.Length];
				inputStream.Read(array, 0, array.Length);
				byte[] bytes = Encoding.UTF8.GetBytes("--------------------");
				IList<int> list = new List<int>();
				for (int i = 0; i < array.Length - bytes.Length; i++)
				{
					inputStream.Position = (long)i;
					byte[] array2 = new byte[bytes.Length];
					inputStream.Read(array2, 0, bytes.Length);
					if (array2.SequenceEqual(bytes))
					{
						list.Add(i);
					}
				}
				list.Add(array.Length);
				int num = 0;
				foreach (int num2 in list)
				{
					Guid userId = Guid.Parse(DESEncrypt.Decrypt(context.Request.Cookies["UserId"].Value));
					string arg = DESEncrypt.Decrypt(context.Request.Cookies["UserName"].Value);
					string arg2 = context.Request.QueryString["ColumnPath"].Replace("|", "/");
					string photo = string.Format("/avatar/{0}/{1}.jpg", arg2, arg);
					string path = context.Server.MapPath(string.Format("/avatar/{0}", arg2));
					string path2 = context.Server.MapPath(string.Format("/avatar/{0}/{1}.jpg", arg2, arg));
					if (!Directory.Exists(path))
					{
						Directory.CreateDirectory(path);
					}
					using (FileStream fileStream = new FileStream(path2, FileMode.Create, FileAccess.Write, FileShare.ReadWrite))
					{
						fileStream.Write(array, num, num2 - num);
						num += bytes.Length + num2;
						aspnet_Membership aspnet_Membership = new aspnet_Membership();
						aspnet_Membership.UpdatePhoto(photo, userId);
					}
				}
			}
			catch
			{
			}
		}

		// Token: 0x170000BA RID: 186
		// (get) Token: 0x06000F76 RID: 3958 RVA: 0x00143DB8 File Offset: 0x00141FB8
		public bool IsReusable
		{
			get
			{
				return false;
			}
		}
	}
}
