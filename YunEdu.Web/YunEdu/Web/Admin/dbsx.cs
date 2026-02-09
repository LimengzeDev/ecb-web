using System;
using System.Data;
using System.Web;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using YunEdu.Authority;
using YunEdu.Common;

namespace YunEdu.Web.Admin
{
	// Token: 0x0200004A RID: 74
	public class dbsx : Page
	{
		// Token: 0x060001A6 RID: 422 RVA: 0x0001B374 File Offset: 0x00019574
		protected void Page_Load(object sender, EventArgs e)
		{
			if (!base.IsPostBack)
			{
				if (!string.IsNullOrEmpty(base.Request.QueryString["getdata"]) && base.Request.QueryString["getdata"] == "1")
				{
					if (base.Request.Cookies["_dbsx_IsHide"] != null && base.Request.Cookies["_dbsx_IsHide"].Value == "true")
					{
						base.Response.Write("hide");
						base.Response.End();
						return;
					}
					try
					{
						DataTable dataTable = GetRecordByPageOrder.GetModel("DBSX_Config", "*", "ColumnId=" + this.adminJC.modelAreaUser.ColumnID + " AND IsRemindEnable=1", null).Tables[0];
						if (dataTable.Rows.Count > 0)
						{
							base.Response.Write(GetRecordByPageOrder.GetCount("DBSX_Records", string.Concat(new object[]
							{
								"UserId='",
								this.adminJC.UserId,
								"' AND IsRemindedZN=0 AND (StartTime<='",
								DateTime.Now.AddMinutes(-double.Parse(dataTable.Rows[0]["RemindTimeSpan"].ToString())),
								"')"
							}), null));
							base.Response.End();
						}
						return;
					}
					catch
					{
						HttpCookie httpCookie = new HttpCookie("_dbsx_IsHide");
						httpCookie.Value = "true";
						httpCookie.Expires = DateTime.Now.AddDays(1.0);
						base.Response.Cookies.Add(httpCookie);
						return;
					}
				}
				if (!string.IsNullOrEmpty(base.Request.QueryString["getdata"]) && base.Request.QueryString["getdata"] == "2")
				{
					HttpCookie httpCookie2 = new HttpCookie("_dbsx_IsHide");
					httpCookie2.Value = "true";
					httpCookie2.Expires = DateTime.Now.AddDays(1.0);
					base.Response.Cookies.Add(httpCookie2);
					return;
				}
				this.Bind();
			}
		}

		// Token: 0x060001A7 RID: 423 RVA: 0x0001B5F0 File Offset: 0x000197F0
		private void Bind()
		{
			try
			{
				DataTable dataTable = GetRecordByPageOrder.GetModel("DBSX_Config", "*", "ColumnId=" + this.adminJC.modelAreaUser.ColumnID + " AND IsRemindEnable=1", null).Tables[0];
				if (dataTable.Rows.Count > 0)
				{
					this.GridView1.DataSource = GetRecordByPageOrder.GetModel("DBSX_Records", "top 7 *", string.Concat(new object[]
					{
						"UserId='",
						this.adminJC.UserId,
						"' AND IsRemindedZN=0 AND (StartTime<='",
						DateTime.Now.AddMinutes(-double.Parse(dataTable.Rows[0]["RemindTimeSpan"].ToString())),
						"') ORDER BY StartTime"
					}), null).Tables[0];
					this.GridView1.DataBind();
				}
			}
			catch (Exception)
			{
				base.Response.Write("待办事项数据库表不存在!");
			}
			if (this.GridView1.Rows.Count == 0)
			{
				MessageBox.ResponseScript(this, "parent.clearInterval(parent._timer);parent.layer.close(parent.layer.getFrameIndex(window.name));");
			}
		}

		// Token: 0x060001A8 RID: 424 RVA: 0x0001B72C File Offset: 0x0001992C
		protected void LinkButton1_Command(object sender, CommandEventArgs e)
		{
			if (!string.IsNullOrEmpty(e.CommandArgument.ToString()))
			{
				MessageBox.ResponseScript(this, "_click(\"" + e.CommandArgument.ToString() + "\");");
				GetRecordByPageOrder.Update("DBSX_Records", "IsRemindedZN=1", "id='" + e.CommandArgument.ToString() + "'", null);
				this.Bind();
			}
		}

		// Token: 0x040002E7 RID: 743
		private AdminCommonJC adminJC = new AdminCommonJC();

		// Token: 0x040002E8 RID: 744
		protected HtmlForm form1;

		// Token: 0x040002E9 RID: 745
		protected GridView GridView1;
	}
}
