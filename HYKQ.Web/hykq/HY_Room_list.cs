using System;
using System.Data;
using System.Text;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using HYKQ.BLL;
using HYKQ.Model;
using Wuqi.Webdiyer;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Common;
using YunEdu.Model;

namespace HYKQ.Web.hykq
{
	// Token: 0x02000008 RID: 8
	public class HY_Room_list : AdminCommonJC
	{
		// Token: 0x0600002C RID: 44 RVA: 0x000068CC File Offset: 0x00004ACC
		protected void Page_Load(object sender, EventArgs e)
		{
			if (!base.IsPostBack)
			{
				this.Bind();
			}
		}

		// Token: 0x0600002D RID: 45 RVA: 0x000068F0 File Offset: 0x00004AF0
		private void Bind()
		{
			string where = this.GetWhere();
			string text = " HY_Room ";
			string showField = " * ";
			string orderField = " OrderId";
			this.AspNetPager1.RecordCount = GetRecordByPageOrder.GetCount(text, where, null);
			DataSet list = GetRecordByPageOrder.GetList(text, this.AspNetPager1.PageSize, this.AspNetPager1.CurrentPageIndex, showField, where, orderField, null);
			this.gvInfo.DataSource = list;
			this.gvInfo.DataBind();
		}

		// Token: 0x0600002E RID: 46 RVA: 0x00006968 File Offset: 0x00004B68
		private string GetWhere()
		{
			StringBuilder stringBuilder = new StringBuilder("ColumnId =" + base.modelAreaUser.ColumnID);
			if (!string.IsNullOrEmpty(this.txtKeywords.Text.Trim()))
			{
				stringBuilder.AppendFormat(" AND ( CHARINDEX('{0}',RoomName)>0  or CHARINDEX('{0}',RoomAddr)>0 or CHARINDEX('{0}',[Desc])>0 )", DataSecurity.FilteSQLStrAll(this.txtKeywords.Text.Trim()));
			}
			return stringBuilder.ToString();
		}

		// Token: 0x0600002F RID: 47 RVA: 0x000069DC File Offset: 0x00004BDC
		protected void btnSearch_Click(object sender, EventArgs e)
		{
			this.Bind();
		}

		// Token: 0x06000030 RID: 48 RVA: 0x000069E8 File Offset: 0x00004BE8
		protected void btnDel_Click(object sender, EventArgs e)
		{
			foreach (object obj in this.gvInfo.Rows)
			{
				GridViewRow gridViewRow = (GridViewRow)obj;
				CheckBox checkBox = (CheckBox)gridViewRow.FindControl("chkItem1");
				if (checkBox != null && checkBox.Checked)
				{
					Guid id = new Guid(this.gvInfo.DataKeys[gridViewRow.RowIndex][0].ToString());
					this.bll_Room.Delete(id);
				}
			}
			this.Bind();
		}

		// Token: 0x06000031 RID: 49 RVA: 0x00006ABC File Offset: 0x00004CBC
		protected void AspNetPager1_PageChanged(object sender, EventArgs e)
		{
			this.Bind();
		}

		// Token: 0x06000032 RID: 50 RVA: 0x00006AC8 File Offset: 0x00004CC8
		protected void gvInfo_RowDataBound(object sender, GridViewRowEventArgs e)
		{
			if (e.Row.RowType == DataControlRowType.DataRow)
			{
				Label label = (Label)e.Row.FindControl("lblCName");
				DataRowView dataRowView = e.Row.DataItem as DataRowView;
				this.model_Room = this.bll_Room.GetModel(new Guid(dataRowView["Id"].ToString()));
				if (this.model_Room != null)
				{
					YunEdu.Model.aspnet_Membership model = new YunEdu.BLL.aspnet_Membership().GetModel(this.model_Room.Creator);
					if (model != null)
					{
						label.Text = model.CName;
					}
					LinkButton linkButton = (LinkButton)e.Row.FindControl("btnDel");
					if (new HYKQ.BLL.HY_MeetingInfo().GetRecordCount("RoomId='" + this.model_Room.Id + "'") <= 0)
					{
						linkButton.CommandArgument = e.Row.RowIndex.ToString();
						linkButton.Attributes.Add("onclick", "return confirm('该操作不可恢复！是否删除?')");
					}
					else
					{
						linkButton.Visible = false;
					}
				}
			}
		}

		// Token: 0x06000033 RID: 51 RVA: 0x00006C0C File Offset: 0x00004E0C
		protected void gvInfo_RowCommand(object sender, GridViewCommandEventArgs e)
		{
			if (e.CommandName == "Del")
			{
				int index = Convert.ToInt32(e.CommandArgument);
				string g = this.gvInfo.DataKeys[index][0].ToString();
				this.bll_Room.Delete(new Guid(g));
				this.Bind();
			}
		}

		// Token: 0x04000050 RID: 80
		private HYKQ.Model.HY_Room model_Room = new HYKQ.Model.HY_Room();

		// Token: 0x04000051 RID: 81
		private HYKQ.BLL.HY_Room bll_Room = new HYKQ.BLL.HY_Room();

		// Token: 0x04000052 RID: 82
		protected HtmlForm form1;

		// Token: 0x04000053 RID: 83
		protected Panel pnlSearch;

		// Token: 0x04000054 RID: 84
		protected TextBox txtKeywords;

		// Token: 0x04000055 RID: 85
		protected Button btnSearch;

		// Token: 0x04000056 RID: 86
		protected HtmlInputButton btnAdd;

		// Token: 0x04000057 RID: 87
		protected GridView gvInfo;

		// Token: 0x04000058 RID: 88
		protected Panel pnlPage;

		// Token: 0x04000059 RID: 89
		protected AspNetPager AspNetPager1;
	}
}
