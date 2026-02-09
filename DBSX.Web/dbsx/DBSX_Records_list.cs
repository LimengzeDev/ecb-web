using System;
using System.Data;
using System.Text;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using DBSX.BLL;
using DBSX.Common;
using DBSX.Model;
using Wuqi.Webdiyer;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Common;

namespace DBSX.Web.dbsx
{
	// Token: 0x02000007 RID: 7
	public class DBSX_Records_list : AdminCommonJC
	{
		// Token: 0x0600001F RID: 31 RVA: 0x00004225 File Offset: 0x00002425
		protected void Page_Load(object sender, EventArgs e)
		{
			if (!base.IsPostBack)
			{
				CommonEnum.DropDownList(this.ddlCategory, typeof(CommonEnum.Category));
				CommonEnum.DropDownList(this.ddlLevel, typeof(CommonEnum.Level));
				this.Bind();
			}
		}

		// Token: 0x06000020 RID: 32 RVA: 0x00004260 File Offset: 0x00002460
		public void Bind()
		{
			base.CheckIsHistory(false);
			this.AspNetPager1.PageSize = Convert.ToInt32(this.dorpShowSize.Value);
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("DBSX_Records");
			StringBuilder stringBuilder2 = new StringBuilder();
			stringBuilder2.Append("*");
			this.AspNetPager1.RecordCount = GetRecordByPageOrder.GetCount(stringBuilder.ToString(), this.strWhere(), null);
			this.gvInfo.DataSource = GetRecordByPageOrder.GetList(stringBuilder.ToString(), this.AspNetPager1.PageSize, this.AspNetPager1.CurrentPageIndex, stringBuilder2.ToString(), this.strWhere(), "CreateTime DESC", null);
			this.gvInfo.DataBind();
		}

		// Token: 0x06000021 RID: 33 RVA: 0x0000431C File Offset: 0x0000251C
		private string strWhere()
		{
			StringBuilder stringBuilder = new StringBuilder("1=1");
			stringBuilder.Append(string.Concat(new object[]
			{
				" and (Creator='",
				new Guid(base.UserId),
				"' OR UserId='",
				new Guid(base.UserId),
				"') AND Level !=3"
			}));
			if (Convert.ToInt32(this.ddlCategory.SelectedValue) > 0)
			{
				stringBuilder.AppendFormat(" and Category={0} ", DataSecurity.FilteSQLStrAll(this.ddlCategory.SelectedValue));
			}
			if (Convert.ToInt32(this.ddlLevel.SelectedValue) > 0)
			{
				stringBuilder.AppendFormat(" and Level={0} ", DataSecurity.FilteSQLStrAll(this.ddlLevel.SelectedValue));
			}
			if (!string.IsNullOrEmpty(this.txtKeywords.Text.Trim()))
			{
				stringBuilder.AppendFormat(" and charindex('{0}',Content)>0 ", DataSecurity.FilteSQLStrAll(this.txtKeywords.Text.Trim()));
			}
			return stringBuilder.ToString();
		}

		// Token: 0x06000022 RID: 34 RVA: 0x00004424 File Offset: 0x00002624
		public string Category(Guid Id)
		{
			string result = "";
			this.model_Records = this.bll_Records.GetModel(Id);
			if (this.model_Records != null)
			{
				string category;
				if ((category = this.model_Records.Category) != null)
				{
					if (category == "1")
					{
						return "工作";
					}
					if (category == "2")
					{
						return "会议";
					}
					if (category == "3")
					{
						return "外出事项";
					}
				}
				result = "";
			}
			return result;
		}

		// Token: 0x06000023 RID: 35 RVA: 0x000044A8 File Offset: 0x000026A8
		public string Level(Guid Id)
		{
			string result = "";
			this.model_Records = this.bll_Records.GetModel(Id);
			if (this.model_Records != null)
			{
				string level;
				if ((level = this.model_Records.Level) != null)
				{
					if (level == "1")
					{
						return "下发";
					}
					if (level == "2")
					{
						return "个人";
					}
					if (level == "3")
					{
						return "系统提示";
					}
				}
				result = "";
			}
			return result;
		}

		// Token: 0x06000024 RID: 36 RVA: 0x0000452C File Offset: 0x0000272C
		public string GetName(Guid UserId)
		{
			string result = "";
			if (!string.IsNullOrEmpty(new aspnet_Users().GetCName(UserId)))
			{
				result = new aspnet_Users().GetCName(UserId);
			}
			return result;
		}

		// Token: 0x06000025 RID: 37 RVA: 0x0000455E File Offset: 0x0000275E
		protected void btnSearch_Click(object sender, EventArgs e)
		{
			this.Bind();
		}

		// Token: 0x06000026 RID: 38 RVA: 0x00004566 File Offset: 0x00002766
		protected void AspNetPager1_PageChanged(object sender, EventArgs e)
		{
			this.Bind();
		}

		// Token: 0x06000027 RID: 39 RVA: 0x00004570 File Offset: 0x00002770
		protected void gvInfo_RowDataBound(object sender, GridViewRowEventArgs e)
		{
			if (e.Row.RowType == DataControlRowType.DataRow)
			{
				LinkButton linkButton = e.Row.FindControl("btnEdit") as LinkButton;
				LinkButton linkButton2 = e.Row.FindControl("btnDel") as LinkButton;
				linkButton2.Attributes.Add("onclick", "javascript:return confirm('该操作不可恢复!是否真的要删除该事项！');");
				DataRowView dataRowView = e.Row.DataItem as DataRowView;
				this.model_Records = this.bll_Records.GetModel(new Guid(dataRowView["Id"].ToString()));
				if (this.model_Records.Creator != new Guid(base.UserId))
				{
					linkButton.Visible = false;
					linkButton2.Visible = false;
				}
			}
		}

		// Token: 0x06000028 RID: 40 RVA: 0x00004634 File Offset: 0x00002834
		protected void gvInfo_RowCommand(object sender, GridViewCommandEventArgs e)
		{
			if (e.CommandName == "Del")
			{
				base.CheckIsHistory(false);
				GridViewRow gridViewRow = (GridViewRow)((LinkButton)e.CommandSource).Parent.Parent;
				Guid id = new Guid(this.gvInfo.DataKeys[gridViewRow.RowIndex].Value.ToString());
				if (this.bll_Records.Delete(id))
				{
					base.ClientScript.RegisterClientScriptBlock(base.GetType(), "msg", "<script>alert('删除成功！');ParentLoad();</script>");
					this.Bind();
					return;
				}
				MessageBox.Show(this, "删除失败！");
			}
		}

		// Token: 0x0400004A RID: 74
		private DBSX.BLL.DBSX_Records bll_Records = new DBSX.BLL.DBSX_Records();

		// Token: 0x0400004B RID: 75
		private DBSX.Model.DBSX_Records model_Records = new DBSX.Model.DBSX_Records();

		// Token: 0x0400004C RID: 76
		protected HtmlForm form1;

		// Token: 0x0400004D RID: 77
		protected Panel pnlSearch;

		// Token: 0x0400004E RID: 78
		protected HtmlSelect dorpShowSize;

		// Token: 0x0400004F RID: 79
		protected DropDownList ddlCategory;

		// Token: 0x04000050 RID: 80
		protected DropDownList ddlLevel;

		// Token: 0x04000051 RID: 81
		protected TextBox txtKeywords;

		// Token: 0x04000052 RID: 82
		protected Button btnSearch;

		// Token: 0x04000053 RID: 83
		protected HtmlInputButton btnAdd;

		// Token: 0x04000054 RID: 84
		protected GridView gvInfo;

		// Token: 0x04000055 RID: 85
		protected AspNetPager AspNetPager1;
	}
}
