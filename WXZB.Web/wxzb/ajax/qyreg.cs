using System;
using System.Data;
using System.Text;
using System.Web;
using WXZB.BLL;
using YunEdu.BLL;
using YunEdu.Common.DEncrypt;

namespace WXZB.Web.wxzb.ajax
{
	// Token: 0x02000005 RID: 5
	public class qyreg : IHttpHandler
	{
		// Token: 0x0600000E RID: 14 RVA: 0x00003FE4 File Offset: 0x000021E4
		public void ProcessRequest(HttpContext context)
		{
			context.Response.ContentType = "text/plain";
			if (context.Request.QueryString["textvalue"] != null)
			{
				this.textValue = context.Request.QueryString["textvalue"];
			}
			string text = context.Request.QueryString["action"];
			string text2 = text;
			if (text2 != null)
			{
				if (!(text2 == "FindUserName"))
				{
					if (!(text2 == "FindCompanyName"))
					{
						if (!(text2 == "FindOrganizationCode"))
						{
							if (!(text2 == "FindMoblie"))
							{
								if (text2 == "County")
								{
									this.County(context);
								}
							}
							else
							{
								this.FindMoblie(context);
							}
						}
						else
						{
							this.FindOrganizationCode(context);
						}
					}
					else
					{
						this.FindCompanyName(context);
					}
				}
				else
				{
					this.FindUserName(context);
				}
			}
		}

		// Token: 0x0600000F RID: 15 RVA: 0x000040CA File Offset: 0x000022CA
		private void FindMoblie(HttpContext context)
		{
			context.Response.Write(new aspnet_Membership().GetRecordCount("MobilePhone='" + DESEncrypt.Encrypt(this.textValue) + "'"));
		}

		// Token: 0x06000010 RID: 16 RVA: 0x00004102 File Offset: 0x00002302
		private void FindUserName(HttpContext context)
		{
			context.Response.Write(new aspnet_Users().GetListCount("UserName='" + this.textValue + "'"));
		}

		// Token: 0x06000011 RID: 17 RVA: 0x00004135 File Offset: 0x00002335
		private void FindCompanyName(HttpContext context)
		{
			context.Response.Write(new ZB_Companiess().GetRecordCount("Name='" + this.textValue + "'"));
		}

		// Token: 0x06000012 RID: 18 RVA: 0x00004168 File Offset: 0x00002368
		private void FindOrganizationCode(HttpContext context)
		{
			context.Response.Write(new ZB_Companiess().GetRecordCount("OrgCode='" + this.textValue + "'"));
		}

		// Token: 0x06000013 RID: 19 RVA: 0x0000419C File Offset: 0x0000239C
		private void County(HttpContext context)
		{
			StringBuilder stringBuilder = new StringBuilder();
			DataTable dataTable = new BM_Areas().GetList(0, "ParentID='" + this.textValue + "' AND IsSub=0", "ColumnOrder").Tables[0];
			foreach (object obj in dataTable.Rows)
			{
				DataRow dataRow = (DataRow)obj;
				stringBuilder.Append(string.Concat(new object[]
				{
					"{\"text\":\"",
					dataRow["AreaName"],
					"\",\"value\":\"",
					dataRow["ColumnID"],
					"\"},"
				}));
			}
			if (stringBuilder.Length > 0)
			{
				stringBuilder.Remove(stringBuilder.Length - 1, 1);
			}
			context.Response.Write("[" + stringBuilder.ToString() + "]");
		}

		// Token: 0x17000001 RID: 1
		// (get) Token: 0x06000014 RID: 20 RVA: 0x000042CC File Offset: 0x000024CC
		public bool IsReusable
		{
			get
			{
				return false;
			}
		}

		// Token: 0x04000034 RID: 52
		private string textValue = string.Empty;
	}
}
