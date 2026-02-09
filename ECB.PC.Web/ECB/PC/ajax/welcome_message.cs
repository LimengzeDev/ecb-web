using System;
using System.Data;
using System.Web;
using ECB.PC.BLL;
using ECB.PC.Model;
using Newtonsoft.Json;
using YunEdu.Authority;

namespace ECB.PC.Web.ECB.PC.ajax
{
	// Token: 0x020000AC RID: 172
	public class welcome_message : IHttpHandler
	{
		// Token: 0x060004A6 RID: 1190 RVA: 0x00068284 File Offset: 0x00066484
		public void ProcessRequest(HttpContext context)
		{
			string text = context.Request.QueryString["action"];
			string text2 = text;
			string a = text2;
			if (!(a == "ShowContent"))
			{
				if (!(a == "classbrands"))
				{
					if (!(a == "functionroom"))
					{
						if (!(a == "loupai"))
						{
							if (a == "brandesClass")
							{
								this.brandesClass(context);
							}
						}
						else
						{
							this.loupai(context);
						}
					}
					else
					{
						this.functionroom(context);
					}
				}
				else
				{
					this.classbrand(context);
				}
			}
			else
			{
				this.ShowContent(context);
			}
		}

		// Token: 0x060004A7 RID: 1191 RVA: 0x00068324 File Offset: 0x00066524
		private void ShowContent(HttpContext context)
		{
			string text = context.Request.Form["id"];
			bool flag = !string.IsNullOrEmpty(text);
			string s;
			if (flag)
			{
				this.model_message = this.bll_message.GetModel(new Guid(text));
				s = this.model_message.MessageContent;
			}
			else
			{
				s = null;
			}
			context.Response.Write(s);
		}

		// Token: 0x060004A8 RID: 1192 RVA: 0x00068394 File Offset: 0x00066594
		private void classbrand(HttpContext context)
		{
			try
			{
				string gradeId = context.Request.QueryString["GradeId"];
				DataSet brandsList = new ECB.PC.BLL.ecb_ClassBrands().GetBrandsList(this._ac.modelAreaUser.ColumnID, gradeId);
				DataTable value = brandsList.Tables[0];
				context.Response.Write(JsonConvert.SerializeObject(value));
			}
			catch (Exception ex)
			{
				context.Response.Write(ex.Message);
			}
			context.Response.End();
		}

		// Token: 0x060004A9 RID: 1193 RVA: 0x0006842C File Offset: 0x0006662C
		private void functionroom(HttpContext context)
		{
			try
			{
				DataSet list = new ECB.PC.BLL.ecb_FunctionRoom().GetList("ColumnId='" + this._ac.modelAreaUser.ColumnID.ToString() + "'");
				DataTable value = list.Tables[0];
				context.Response.Write(JsonConvert.SerializeObject(value));
			}
			catch (Exception ex)
			{
				context.Response.Write(ex.Message);
			}
			context.Response.End();
		}

		// Token: 0x060004AA RID: 1194 RVA: 0x000684C4 File Offset: 0x000666C4
		private void loupai(HttpContext context)
		{
			try
			{
				DataSet list = new ECB.PC.BLL.ecb_loupai_info().GetList("ColumnId='" + this._ac.modelAreaUser.ColumnID.ToString() + "'");
				DataTable value = list.Tables[0];
				context.Response.Write(JsonConvert.SerializeObject(value));
			}
			catch (Exception ex)
			{
				context.Response.Write(ex.Message);
			}
			context.Response.End();
		}

		// Token: 0x060004AB RID: 1195 RVA: 0x0006855C File Offset: 0x0006675C
		private void brandesClass(HttpContext context)
		{
			try
			{
				string text = context.Request.Form["classIds"];
				DataSet list = new ECB.PC.BLL.ecb_reboot_rule().GetList("dbo.JC_ClassInfos a LEFT JOIN dbo.JC_GradeInfos b ON a.GradeId=b.ID", "a.*", " A.ID IN('" + text.Replace("|", "','") + "')", "B.OrderId,A.OrderId");
				DataTable value = list.Tables[0];
				context.Response.Write(JsonConvert.SerializeObject(value));
			}
			catch (Exception ex)
			{
				context.Response.Write(ex.Message);
			}
			context.Response.End();
		}

		// Token: 0x17000010 RID: 16
		// (get) Token: 0x060004AC RID: 1196 RVA: 0x00068610 File Offset: 0x00066810
		public bool IsReusable
		{
			get
			{
				return false;
			}
		}

		// Token: 0x0400096D RID: 2413
		private ECB.PC.Model.ecb_welcome_message model_message = new ECB.PC.Model.ecb_welcome_message();

		// Token: 0x0400096E RID: 2414
		private ECB.PC.BLL.ecb_welcome_message bll_message = new ECB.PC.BLL.ecb_welcome_message();

		// Token: 0x0400096F RID: 2415
		private ECB.PC.BLL.ecb_ClassBrands bll_ClassBrands = new ECB.PC.BLL.ecb_ClassBrands();

		// Token: 0x04000970 RID: 2416
		private AdminCommonJC _ac = new AdminCommonJC();
	}
}
