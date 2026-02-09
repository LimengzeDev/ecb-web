using System;
using System.Web;
using ECB.PC.BLL;
using ECB.PC.Model;

namespace ECB.PC.Web.ajax
{
	// Token: 0x020000B1 RID: 177
	public class qrcodescan : IHttpHandler
	{
		// Token: 0x060004BF RID: 1215 RVA: 0x0006B02C File Offset: 0x0006922C
		public void ProcessRequest(HttpContext context)
		{
			string text = context.Request.QueryString["action"];
			string text2 = text;
			string a = text2;
			if (a == "ScanCheck")
			{
				this.ScanCheck(context);
			}
		}

		// Token: 0x060004C0 RID: 1216 RVA: 0x0006B070 File Offset: 0x00069270
		private void ScanCheck(HttpContext context)
		{
			string arg = "200";
			string arg2 = "登录成功！";
			try
			{
				Guid sid = new Guid(context.Request.Form["sid"]);
				DateTime now = DateTime.Now;
				this.model_scan = this.bll_scan.GetModel(sid);
				bool flag = this.model_scan != null;
				if (flag)
				{
					this.model_scan.c_time = new DateTime?(now);
					this.model_scan.isok = new int?(1);
					bool flag2 = !this.bll_scan.Update(this.model_scan);
					if (flag2)
					{
						arg = "401";
						arg2 = "操作失败，请重新扫码！";
					}
				}
				else
				{
					arg = "402";
					arg2 = "操作失败，请重新扫码！";
				}
			}
			catch (Exception ex)
			{
				arg = "403";
				arg2 = ex.Message + " 操作失败，请重新扫码！";
			}
			finally
			{
				string s = string.Format("{{\"code\":\"{0}\",\"msg\":\"{1}\"}}", arg, arg2);
				context.Response.Write(s);
			}
		}

		// Token: 0x17000014 RID: 20
		// (get) Token: 0x060004C1 RID: 1217 RVA: 0x0006B190 File Offset: 0x00069390
		public bool IsReusable
		{
			get
			{
				return false;
			}
		}

		// Token: 0x0400097D RID: 2429
		private ECB.PC.BLL.xy_scan bll_scan = new ECB.PC.BLL.xy_scan();

		// Token: 0x0400097E RID: 2430
		private ECB.PC.Model.xy_scan model_scan = new ECB.PC.Model.xy_scan();
	}
}
