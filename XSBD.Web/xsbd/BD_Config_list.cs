using System;
using System.Text;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using Wuqi.Webdiyer;
using XSBD.BLL;
using XSBD.Model;
using XYArea.Basic;
using YunEdu.Authority;
using YunEdu.Common;

namespace XSBD.Web.xsbd
{
	// Token: 0x0200000E RID: 14
	public class BD_Config_list : AdminCommonJC
	{
		// Token: 0x06000067 RID: 103 RVA: 0x00008E70 File Offset: 0x00007070
		protected void Page_Load(object sender, EventArgs e)
		{
			this.Area_Basic1.DefaultColumnPath = base.modelAreaUser.ColumnPath;
			if (!base.IsPostBack)
			{
				this.BindList();
			}
		}

		// Token: 0x06000068 RID: 104 RVA: 0x00008EA8 File Offset: 0x000070A8
		private void BindList()
		{
			base.CheckIsHistory(false);
			string where = this.GetWhere();
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(" BD_Config a left join Bm_Areas b on a.ColumnId=b.ColumnId ");
			stringBuilder.Append("left join Bm_Areas c on b.ParentID=c.ColumnId ");
			string showField = "  a.Id, b.AreaName as SchoolName,c.AreaName as ColumnName,IsSmsEnable";
			this.AspNetPager1.RecordCount = GetRecordByPageOrder.GetCount(stringBuilder.ToString(), where, null);
			this.gvInfo.DataSource = GetRecordByPageOrder.GetList(stringBuilder.ToString(), this.AspNetPager1.PageSize, this.AspNetPager1.CurrentPageIndex, showField, where, "a.Id", null);
			this.gvInfo.DataBind();
		}

		// Token: 0x06000069 RID: 105 RVA: 0x00008F44 File Offset: 0x00007144
		private string GetWhere()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.AppendFormat("a.ColumnPath='{0}'OR a.ColumnPath LIKE'{0}|%'", this.Area_Basic1.CurrentColumnPath);
			return stringBuilder.ToString();
		}

		// Token: 0x0600006A RID: 106 RVA: 0x00008F79 File Offset: 0x00007179
		protected void AspNetPager1_PageChanged(object sender, EventArgs e)
		{
			this.BindList();
		}

		// Token: 0x0600006B RID: 107 RVA: 0x00008F84 File Offset: 0x00007184
		protected void gvInfo_RowDataBound(object sender, GridViewRowEventArgs e)
		{
			if (e.Row.RowType == DataControlRowType.DataRow)
			{
				LinkButton linkButton = (LinkButton)e.Row.FindControl("btnDelete");
				linkButton.CommandArgument = e.Row.RowIndex.ToString();
				linkButton.Attributes.Add("onclick", "return confirm('删除不可逆，是否确认删除？');");
				bool flag = (bool)DataBinder.Eval(e.Row.DataItem, "IsSmsEnable");
				ImageButton imageButton = (ImageButton)e.Row.FindControl("imgbtnEnable");
				if (imageButton != null)
				{
					if (!flag)
					{
						imageButton.ToolTip = "点击启动短信配置";
						imageButton.OnClientClick = "return confirm('是否启动短信配置?')";
					}
					else
					{
						imageButton.ToolTip = "点击取消短信配置";
						imageButton.OnClientClick = "return confirm('是否取消短信配置?')";
					}
				}
			}
		}

		// Token: 0x0600006C RID: 108 RVA: 0x0000906C File Offset: 0x0000726C
		protected void gvInfo_RowCommand(object sender, GridViewCommandEventArgs e)
		{
			base.CheckIsHistory(false);
			if (e.CommandName == "btnDelete")
			{
				int index = Convert.ToInt32(e.CommandArgument);
				string value = this.gvInfo.DataKeys[index][0].ToString();
				if (this.bllconfig.Delete(Convert.ToInt32(value)))
				{
					base.ClientScript.RegisterClientScriptBlock(base.GetType(), "msg", "<script>alert('删除成功');</script>");
				}
			}
			else if (e.CommandName == "imgbtnEnable")
			{
				this.modelconfig = this.bllconfig.GetModel(int.Parse(e.CommandArgument.ToString()));
				if (this.modelconfig != null && this.modelconfig.IsSmsEnable)
				{
					this.modelconfig.IsSmsEnable = false;
					this.bllconfig.Update(this.modelconfig);
					this.BindList();
				}
				else if (this.modelconfig != null && !this.modelconfig.IsSmsEnable)
				{
					this.modelconfig.IsSmsEnable = true;
					this.bllconfig.Update(this.modelconfig);
				}
			}
			this.BindList();
		}

		// Token: 0x0600006D RID: 109 RVA: 0x000091C7 File Offset: 0x000073C7
		protected void Area_Basic1_SelectChanged(object sender, EventArgs e)
		{
			this.BindList();
		}

		// Token: 0x04000066 RID: 102
		private XSBD.BLL.BD_Config bllconfig = new XSBD.BLL.BD_Config();

		// Token: 0x04000067 RID: 103
		private XSBD.Model.BD_Config modelconfig = new XSBD.Model.BD_Config();

		// Token: 0x04000068 RID: 104
		protected HtmlForm form1;

		// Token: 0x04000069 RID: 105
		protected Panel Panel1;

		// Token: 0x0400006A RID: 106
		protected Area_Basic Area_Basic1;

		// Token: 0x0400006B RID: 107
		protected GridView gvInfo;

		// Token: 0x0400006C RID: 108
		protected AspNetPager AspNetPager1;
	}
}
