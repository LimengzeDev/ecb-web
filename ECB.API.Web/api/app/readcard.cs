using System;
using System.Text.RegularExpressions;
using System.Web;
using ECB.API.BLL;

namespace ECB.API.Web.api.app
{
	// Token: 0x02000041 RID: 65
	public class readcard : IHttpHandler
	{
		// Token: 0x060002C9 RID: 713 RVA: 0x00036F60 File Offset: 0x00035160
		public void ProcessRequest(HttpContext context)
		{
			context.Response.ContentType = "application/json";
			string text = context.Request.QueryString["type"];
			string text2 = text;
			if (text2 != null)
			{
				if (text2 == "readcard")
				{
					this.InsertCard(context);
				}
			}
		}

		// Token: 0x060002CA RID: 714 RVA: 0x00036FB8 File Offset: 0x000351B8
		private void InsertCard(HttpContext context)
		{
			string text = context.Request.QueryString["cardNo"];
			text = text.Replace("\u0002", "|");
			string[] array = text.Split(new char[]
			{
				'|'
			}, StringSplitOptions.RemoveEmptyEntries);
			api_kq_inout api_kq_inout = new api_kq_inout();
			foreach (string text2 in array)
			{
				string text3 = text2.Substring(2, text2.Length - 4);
				if (this.IsHexadecimal(text3))
				{
					int num = Convert.ToInt32(text3, 16);
					string strSql = "insert into ReadCard_Record values (NEWID(),'" + num + "',GETDATE())";
					api_kq_inout.Excute(strSql);
				}
			}
		}

		// Token: 0x060002CB RID: 715 RVA: 0x00037080 File Offset: 0x00035280
		public bool IsHexadecimal(string str)
		{
			return Regex.IsMatch(str, "[A-Fa-f0-9]+$");
		}

		// Token: 0x170000AD RID: 173
		// (get) Token: 0x060002CC RID: 716 RVA: 0x000370A0 File Offset: 0x000352A0
		public bool IsReusable
		{
			get
			{
				return false;
			}
		}
	}
}
