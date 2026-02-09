using System;
using System.Data;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using WXZB.BLL;
using YunEdu.Authority;
using YunEdu.Common;

namespace WXZB.Web.wxzb.wx
{
	// Token: 0x0200003C RID: 60
	public class WX_DivisionAdmin_list : AdminCommonJC
	{
		// Token: 0x06000152 RID: 338 RVA: 0x00017818 File Offset: 0x00015A18
		protected void Page_Load(object sender, EventArgs e)
		{
			base.CheckIsHistory(false);
			if (!base.IsPostBack)
			{
				this.Bind();
			}
		}

		// Token: 0x06000153 RID: 339 RVA: 0x00017844 File Offset: 0x00015A44
		public void Bind()
		{
			if (this.txtName.Text != "")
			{
				this.strWhere = this.strWhere + " and GroupName like '%" + DataSecurity.FilteSQLStr(this.txtName.Text) + "%'";
			}
			if (base.modelAreaUser.IsSub == 1)
			{
				this.strWhere = this.strWhere + " and ColumnId=" + base.modelAreaUser.ParentID;
			}
			else
			{
				this.strWhere = this.strWhere + " and ColumnId=" + base.modelAreaUser.ColumnID;
			}
			DataTable dataSource = this.bllGroup.GetList(this.strWhere).Tables[0];
			this.gvInfo.DataSource = dataSource;
			this.gvInfo.DataBind();
		}

		// Token: 0x06000154 RID: 340 RVA: 0x0001794C File Offset: 0x00015B4C
		protected void gvInfo_RowCommand(object sender, GridViewCommandEventArgs e)
		{
			if (e.CommandName == "Del")
			{
				int index = Convert.ToInt32(e.CommandArgument);
				string text = this.gvInfo.DataKeys[index][0].ToString();
				if (this.bllDevisionUser.GetList("GroupId = '" + text + "'").Tables[0].Rows.Count > 0)
				{
					MessageBox.Show(this, "存在人员使用该分组，请删除人员分配中的数据后再删除类型！");
				}
				else if (this.bllGroup.DeleteAll(new Guid(text)))
				{
					MessageBox.Show(this, "删除成功!");
					this.Bind();
				}
				else
				{
					MessageBox.Show(this, "删除失败!");
				}
			}
		}

		// Token: 0x06000155 RID: 341 RVA: 0x00017A28 File Offset: 0x00015C28
		protected void gvInfo_RowDataBound(object sender, GridViewRowEventArgs e)
		{
			if (e.Row.RowType == DataControlRowType.DataRow)
			{
				LinkButton linkButton = (LinkButton)e.Row.FindControl("lbDel");
				linkButton.CommandArgument = e.Row.RowIndex.ToString();
				linkButton.Attributes.Add("onclick", "javascript:    confirm('该操作不可恢复!是否真的要删除该类型！');");
			}
		}

		// Token: 0x06000156 RID: 342 RVA: 0x00017A94 File Offset: 0x00015C94
		public string GetDicision(string id)
		{
			string text = "";
			if (!string.IsNullOrEmpty(id))
			{
				DataTable dataTable = this.bllType.GetList(string.Format("Id in ( select TypeId from ZB_DivisionDetail where GroupId='{0}')", id)).Tables[0];
				foreach (object obj in dataTable.Rows)
				{
					DataRow dataRow = (DataRow)obj;
					if (text.Length >= 35)
					{
						text += "...";
						return text;
					}
					text = text + dataRow["TypeName"].ToString() + ",";
				}
			}
			if (text.Length > 0)
			{
				text = text.Substring(0, text.Length - 1);
			}
			return text;
		}

		// Token: 0x06000157 RID: 343 RVA: 0x00017BA8 File Offset: 0x00015DA8
		protected void btnSearch_Click(object sender, EventArgs e)
		{
			this.Bind();
		}

		// Token: 0x04000305 RID: 773
		private string strWhere = "1=1";

		// Token: 0x04000306 RID: 774
		private ZB_DivisionGroup bllGroup = new ZB_DivisionGroup();

		// Token: 0x04000307 RID: 775
		private ZB_DivisionDetail bllDetail = new ZB_DivisionDetail();

		// Token: 0x04000308 RID: 776
		private ZB_TypeInfo bllType = new ZB_TypeInfo();

		// Token: 0x04000309 RID: 777
		private ZB_DivisionUser bllDevisionUser = new ZB_DivisionUser();

		// Token: 0x0400030A RID: 778
		protected HtmlForm form1;

		// Token: 0x0400030B RID: 779
		protected HtmlGenericControl container;

		// Token: 0x0400030C RID: 780
		protected Panel pnlSelect;

		// Token: 0x0400030D RID: 781
		protected TextBox txtName;

		// Token: 0x0400030E RID: 782
		protected Button btnSearch;

		// Token: 0x0400030F RID: 783
		protected Label btnAdd;

		// Token: 0x04000310 RID: 784
		protected GridView gvInfo;
	}
}
