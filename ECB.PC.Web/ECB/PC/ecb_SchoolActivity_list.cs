using System;
using System.Data;
using System.Text;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using ECB.PC.BLL;
using ECB.PC.Model;
using Wuqi.Webdiyer;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Common;
using YunEdu.Model;

namespace ECB.PC.Web.ECB.PC
{
	// Token: 0x02000055 RID: 85
	public class ecb_SchoolActivity_list : AdminCommonJC
	{
		// Token: 0x06000227 RID: 551 RVA: 0x00028D5C File Offset: 0x00026F5C
		protected void Page_Load(object sender, EventArgs e)
		{
			bool flag = !base.IsPostBack;
			if (flag)
			{
				this.Bind();
			}
		}

		// Token: 0x06000228 RID: 552 RVA: 0x00028D80 File Offset: 0x00026F80
		private void Bind()
		{
			string where = this.GetWhere();
			string text = "ecb_SchoolActivity ";
			string showField = "*";
			string orderField = " CreateTime Desc";
			this.AspNetPager1.RecordCount = GetRecordByPageOrder.GetCount(text, where, null);
			this.gvData.DataSource = GetRecordByPageOrder.GetList(text, this.AspNetPager1.PageSize, this.AspNetPager1.CurrentPageIndex, showField, where, orderField, null);
			this.gvData.DataBind();
		}

		// Token: 0x06000229 RID: 553 RVA: 0x00028DF4 File Offset: 0x00026FF4
		private string GetWhere()
		{
			StringBuilder stringBuilder = new StringBuilder(" ColumnId='" + base.modelAreaUser.ColumnID.ToString() + "'");
			bool flag = !string.IsNullOrEmpty(this.txtSearch.Text.Trim());
			if (flag)
			{
				stringBuilder.AppendFormat(" AND charindex('{0}',Title)>0 ", DataSecurity.FilteSQLStrAll(this.txtSearch.Text.Trim()));
			}
			return stringBuilder.ToString();
		}

		// Token: 0x0600022A RID: 554 RVA: 0x00028E74 File Offset: 0x00027074
		public string getImage(int Value)
		{
			string result = "false";
			bool flag = Value == 1;
			if (flag)
			{
				result = "true";
			}
			return result;
		}

		// Token: 0x0600022B RID: 555 RVA: 0x00028E9D File Offset: 0x0002709D
		protected void btnSearch_Click(object sender, EventArgs e)
		{
			this.Bind();
		}

		// Token: 0x0600022C RID: 556 RVA: 0x00028EA8 File Offset: 0x000270A8
		protected void gvData_RowCommand(object sender, GridViewCommandEventArgs e)
		{
			int index = Convert.ToInt32(e.CommandArgument);
			Guid id = new Guid(this.gvData.DataKeys[index][0].ToString());
			bool flag = e.CommandName == "Del";
			if (flag)
			{
				this.bllSchoolActivity.Delete(id);
				MessageBox.ResponseScript(this, "layer.msg('删除成功！')");
				this.Bind();
			}
		}

		// Token: 0x0600022D RID: 557 RVA: 0x00028F1C File Offset: 0x0002711C
		protected void gvData_RowDataBound(object sender, GridViewRowEventArgs e)
		{
			bool flag = e.Row.RowType == DataControlRowType.DataRow;
			if (flag)
			{
				DataRowView dataRowView = e.Row.DataItem as DataRowView;
				this.modelSchoolActivity = this.bllSchoolActivity.GetModel(new Guid(dataRowView["Id"].ToString()));
				bool flag2 = this.modelSchoolActivity != null;
				if (flag2)
				{
					YunEdu.Model.aspnet_Membership model = new YunEdu.BLL.aspnet_Membership().GetModel(this.modelSchoolActivity.CreateUserId);
					bool flag3 = model != null;
					if (flag3)
					{
						Label label = (Label)e.Row.FindControl("lblAuthor");
						label.Text = model.CName;
					}
					bool flag4 = !string.IsNullOrEmpty(this.modelSchoolActivity.CreateTime.ToString());
					if (flag4)
					{
						Label label2 = (Label)e.Row.FindControl("lblAddTime");
						label2.Text = this.modelSchoolActivity.CreateTime.ToString("yyyy-MM-dd HH:mm");
					}
					LinkButton linkButton = e.Row.FindControl("lbDel") as LinkButton;
					linkButton.CommandArgument = e.Row.RowIndex.ToString();
					linkButton.Attributes.Add("onclick", "javascript:return Delete('" + this.modelSchoolActivity.ID.ToString() + "');");
				}
			}
		}

		// Token: 0x0600022E RID: 558 RVA: 0x00028E9D File Offset: 0x0002709D
		protected void AspNetPager1_PageChanged(object sender, EventArgs e)
		{
			this.Bind();
		}

		// Token: 0x0600022F RID: 559 RVA: 0x0002909C File Offset: 0x0002729C
		protected void btnDel_Click(object sender, EventArgs e)
		{
			try
			{
				foreach (object obj in this.gvData.Rows)
				{
					GridViewRow gridViewRow = (GridViewRow)obj;
					CheckBox checkBox = (CheckBox)gridViewRow.FindControl("chkItem1");
					bool flag = checkBox != null;
					if (flag)
					{
						bool @checked = checkBox.Checked;
						if (@checked)
						{
							this.bllSchoolActivity.Delete(new Guid(this.gvData.DataKeys[gridViewRow.RowIndex][0].ToString()));
						}
					}
				}
				MessageBox.ResponseScript(this, "layer.msg('删除成功！')");
				this.Bind();
			}
			catch (Exception)
			{
				MessageBox.ResponseScript(this, "layer.msg('删除失败！删除过程中发生未知错误！')");
				this.Bind();
			}
		}

		// Token: 0x040004A7 RID: 1191
		private ECB.PC.Model.ecb_SchoolActivity modelSchoolActivity = new ECB.PC.Model.ecb_SchoolActivity();

		// Token: 0x040004A8 RID: 1192
		private ECB.PC.BLL.ecb_SchoolActivity bllSchoolActivity = new ECB.PC.BLL.ecb_SchoolActivity();

		// Token: 0x040004A9 RID: 1193
		protected HtmlForm form1;

		// Token: 0x040004AA RID: 1194
		protected Panel pnlAdminMB;

		// Token: 0x040004AB RID: 1195
		protected Panel pnlMb;

		// Token: 0x040004AC RID: 1196
		protected TextBox txtSearch;

		// Token: 0x040004AD RID: 1197
		protected Button btnSearch;

		// Token: 0x040004AE RID: 1198
		protected HtmlInputButton btnAdd;

		// Token: 0x040004AF RID: 1199
		protected Button btnDel;

		// Token: 0x040004B0 RID: 1200
		protected GridView gvData;

		// Token: 0x040004B1 RID: 1201
		protected Panel pnlPage;

		// Token: 0x040004B2 RID: 1202
		protected AspNetPager AspNetPager1;
	}
}
