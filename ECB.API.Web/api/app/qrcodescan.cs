using System;
using System.Web;
using ECB.API.BLL;
using ECB.API.Model;

namespace ECB.API.Web.api.app
{
	// Token: 0x02000040 RID: 64
	public class qrcodescan : IHttpHandler
	{
		// Token: 0x060002C2 RID: 706 RVA: 0x00036950 File Offset: 0x00034B50
		public void ProcessRequest(HttpContext context)
		{
			string text = context.Request.QueryString["action"];
			string text2 = text;
			if (text2 != null)
			{
				if (!(text2 == "ScanSuccess"))
				{
					if (!(text2 == "GetScan"))
					{
						if (!(text2 == "ScanCheck"))
						{
							if (text2 == "ClearScan")
							{
								this.ClearScan(context);
							}
						}
						else
						{
							this.ScanCheck(context);
						}
					}
					else
					{
						this.GetScan(context);
					}
				}
				else
				{
					this.ScanSuccess(context);
				}
			}
		}

		// Token: 0x060002C3 RID: 707 RVA: 0x000369DC File Offset: 0x00034BDC
		private void ScanSuccess(HttpContext context)
		{
			string arg = "200";
			string arg2 = "扫码成功！";
			try
			{
				string stype = context.Request.Form["type"];
				Guid user_id = new Guid(context.Request.Form["userid"]);
				Guid sid = new Guid(context.Request.Form["sid"]);
				long num = long.Parse(context.Request.Form["s_time"]);
				DateTime s_time = DateTime.Parse(TimeZone.CurrentTimeZone.ToLocalTime(new DateTime(1970, 1, 1)).AddMilliseconds((double)num).ToString("yyyy-MM-dd HH:mm:ss.ffff"));
				if (this.bll_scan.ExistsCheck(sid))
				{
					this.model_scan = this.bll_scan.GetModel(sid);
					this.model_scan.s_time = s_time;
					if (!this.bll_scan.Update(this.model_scan))
					{
						arg = "401";
						arg2 = "扫码失败，请重新扫码！";
					}
				}
				else if (!this.bll_scan.Exists(sid))
				{
					this.model_scan.sid = sid;
					this.model_scan.user_id = user_id;
					this.model_scan.stype = stype;
					this.model_scan.isok = 0;
					this.model_scan.s_time = s_time;
					this.model_scan.memo = "扫码登录 ";
					if (!this.bll_scan.Add(this.model_scan))
					{
						arg = "402";
						arg2 = "扫码失败，请重新扫码！";
					}
				}
				else
				{
					arg = "403";
					arg2 = "扫码失效，请重新扫码！";
				}
			}
			catch (Exception ex)
			{
				arg = "403";
				arg2 = ex.Message + " 扫码失败，请重新扫码！";
			}
			finally
			{
				string s = string.Format("{{\"code\":\"{0}\",\"msg\":\"{1}\"}}", arg, arg2);
				context.Response.Write(s);
			}
		}

		// Token: 0x060002C4 RID: 708 RVA: 0x00036C18 File Offset: 0x00034E18
		private void ScanCheck(HttpContext context)
		{
			string arg = "200";
			string arg2 = "登录成功！";
			try
			{
				Guid sid = new Guid(context.Request.Form["sid"]);
				DateTime now = DateTime.Now;
				this.model_scan = this.bll_scan.GetModel(sid);
				if (this.model_scan != null)
				{
					this.model_scan.c_time = new DateTime?(now);
					this.model_scan.isok = 1;
					if (!this.bll_scan.Update(this.model_scan))
					{
						arg = "401";
						arg2 = "登录失败，请重新扫码！";
					}
				}
				else
				{
					arg = "402";
					arg2 = "登录失败，请重新扫码！";
				}
			}
			catch (Exception ex)
			{
				arg = "403";
				arg2 = ex.Message + " 登录失败，请重新扫码！";
			}
			finally
			{
				string s = string.Format("{{\"code\":\"{0}\",\"msg\":\"{1}\"}}", arg, arg2);
				context.Response.Write(s);
			}
		}

		// Token: 0x060002C5 RID: 709 RVA: 0x00036D34 File Offset: 0x00034F34
		private void GetScan(HttpContext context)
		{
			string arg = "200";
			string arg2 = "成功！";
			try
			{
				Guid sid = new Guid(context.Request.QueryString["sid"]);
				this.model_scan = this.bll_scan.GetModel(sid);
				if (this.model_scan != null)
				{
					if (this.model_scan.isok == 0)
					{
						arg = "201";
						arg2 = "扫码成功！";
					}
					else if (this.model_scan.isok == 1)
					{
						arg = "202";
						arg2 = this.model_scan.user_id.ToString();
					}
					else
					{
						arg = "401";
						arg2 = "请扫码！";
					}
				}
				else
				{
					arg = "402";
					arg2 = "请扫码！";
				}
			}
			catch (Exception ex)
			{
				arg = "403";
				arg2 = "请扫码！";
			}
			finally
			{
				string s = string.Format("{{\"code\":\"{0}\",\"msg\":\"{1}\"}}", arg, arg2);
				context.Response.Write(s);
			}
		}

		// Token: 0x060002C6 RID: 710 RVA: 0x00036E68 File Offset: 0x00035068
		private void ClearScan(HttpContext context)
		{
			string arg = "200";
			string arg2 = "成功！";
			try
			{
				Guid sid = new Guid(context.Request.Form["sid"]);
				if (this.bll_scan.Delete(sid, 0))
				{
					arg = "201";
					arg2 = "成功！";
				}
				else
				{
					arg = "202";
					arg2 = "失败！";
				}
			}
			catch (Exception ex)
			{
				arg = "403";
				arg2 = "失败！";
			}
			finally
			{
				string s = string.Format("{{\"code\":\"{0}\",\"msg\":\"{1}\"}}", arg, arg2);
				context.Response.Write(s);
			}
		}

		// Token: 0x170000AC RID: 172
		// (get) Token: 0x060002C7 RID: 711 RVA: 0x00036F2C File Offset: 0x0003512C
		public bool IsReusable
		{
			get
			{
				return false;
			}
		}

		// Token: 0x04000140 RID: 320
		private ECB.API.BLL.xy_scan bll_scan = new ECB.API.BLL.xy_scan();

		// Token: 0x04000141 RID: 321
		private ECB.API.Model.xy_scan model_scan = new ECB.API.Model.xy_scan();
	}
}
