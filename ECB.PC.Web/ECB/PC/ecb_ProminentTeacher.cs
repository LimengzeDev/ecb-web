using System;
using System.Data;
using System.Text;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using ECB.PC.BLL;
using ECB.PC.Model;
using JsonHelper;
using Wuqi.Webdiyer;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Common;
using YunEdu.Model;

namespace ECB.PC.Web.ECB.PC
{
	// Token: 0x0200004B RID: 75
	public class ecb_ProminentTeacher : AdminCommonJC
	{
		// Token: 0x060001DA RID: 474 RVA: 0x00023534 File Offset: 0x00021734
		protected void Page_Load(object sender, EventArgs e)
		{
			bool flag = !base.IsPostBack;
			if (flag)
			{
				this.Bind();
			}
		}

		// Token: 0x060001DB RID: 475 RVA: 0x00023558 File Offset: 0x00021758
		private void Bind()
		{
			string where = this.GetWhere();
			string text = "ecb_ProminentTeacher ";
			string showField = "*";
			string orderField = " CreateTime Desc,TeacherName";
			this.AspNetPager1.RecordCount = GetRecordByPageOrder.GetCount(text, where, null);
			this.gvData.DataSource = GetRecordByPageOrder.GetList(text, this.AspNetPager1.PageSize, this.AspNetPager1.CurrentPageIndex, showField, where, orderField, null);
			this.gvData.DataBind();
		}

		// Token: 0x060001DC RID: 476 RVA: 0x000235CC File Offset: 0x000217CC
		private string GetWhere()
		{
			StringBuilder stringBuilder = new StringBuilder(" ColumnId='" + base.modelAreaUser.ColumnID.ToString() + "'");
			bool flag = !string.IsNullOrEmpty(this.txtSearch.Text.Trim());
			if (flag)
			{
				stringBuilder.AppendFormat(" AND charindex('{0}',TeacherName)>0 ", DataSecurity.FilteSQLStrAll(this.txtSearch.Text.Trim()));
			}
			return stringBuilder.ToString();
		}

		// Token: 0x060001DD RID: 477 RVA: 0x0002364B File Offset: 0x0002184B
		protected void btnSearch_Click(object sender, EventArgs e)
		{
			this.Bind();
		}

		// Token: 0x060001DE RID: 478 RVA: 0x00023658 File Offset: 0x00021858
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
							this.bllProminentTeacher.Delete(new Guid(this.gvData.DataKeys[gridViewRow.RowIndex][0].ToString()));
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

		// Token: 0x060001DF RID: 479 RVA: 0x00023750 File Offset: 0x00021950
		protected void gvData_RowDataBound(object sender, GridViewRowEventArgs e)
		{
			bool flag = e.Row.RowType == DataControlRowType.DataRow;
			if (flag)
			{
				DataRowView dataRowView = e.Row.DataItem as DataRowView;
				this.modelProminentTeacher = this.bllProminentTeacher.GetModel(new Guid(dataRowView["Id"].ToString()));
				bool flag2 = this.modelProminentTeacher != null;
				if (flag2)
				{
					YunEdu.Model.aspnet_Membership model = new YunEdu.BLL.aspnet_Membership().GetModel(this.modelProminentTeacher.CreateUserId);
					bool flag3 = model != null;
					if (flag3)
					{
						Label label = (Label)e.Row.FindControl("lblAuthor");
						label.Text = model.CName;
					}
					bool flag4 = !string.IsNullOrEmpty(this.modelProminentTeacher.CreateTime.ToString());
					if (flag4)
					{
						Label label2 = (Label)e.Row.FindControl("lblAddTime");
						label2.Text = this.modelProminentTeacher.CreateTime.ToString("yyyy-MM-dd HH:mm");
					}
				}
			}
		}

		// Token: 0x060001E0 RID: 480 RVA: 0x0002364B File Offset: 0x0002184B
		protected void AspNetPager1_PageChanged(object sender, EventArgs e)
		{
			this.Bind();
		}

		// Token: 0x060001E1 RID: 481 RVA: 0x00023864 File Offset: 0x00021A64
		protected void btnSave_Click(object sender, EventArgs e)
		{
			bool flag = !string.IsNullOrEmpty(this.hidUser.Value) && this.hidUser.Value.Length > 0;
			if (flag)
			{
				try
				{
					DateTime now = DateTime.Now;
					DataTable dataTable = Json.JsonToDataTable("[" + this.hidUser.Value.Substring(0, this.hidUser.Value.Length - 1) + "]");
					foreach (object obj in dataTable.Rows)
					{
						DataRow dataRow = (DataRow)obj;
						this.bllProminentTeacher.Delete(base.modelAreaUser.ColumnID, new Guid(dataRow["UserId"].ToString()));
						this.modelProminentTeacher = new ECB.PC.Model.ecb_ProminentTeacher();
						this.modelProminentTeacher.ColumnId = base.modelAreaUser.ColumnID;
						this.modelProminentTeacher.ColumnPath = base.modelAreaUser.ColumnPath;
						this.modelProminentTeacher.TeacherID = new Guid(dataRow["UserId"].ToString());
						this.modelProminentTeacher.TeacherName = dataRow["Name"].ToString();
						this.modelProminentTeacher.CreateUserId = new Guid(base.UserId);
						this.modelProminentTeacher.CreateTime = now;
						this.bllProminentTeacher.Add(this.modelProminentTeacher);
					}
					MessageBox.ResponseScript(this, "layer.msg('新增成功！')");
					this.Bind();
				}
				catch (Exception)
				{
					MessageBox.ResponseScript(this, "layer.msg('新增失败！新增过程中发生未知错误！')");
					this.Bind();
				}
			}
			else
			{
				MessageBox.ResponseScript(this, "layer.msg('请选择教师！')");
			}
		}

		// Token: 0x0400041E RID: 1054
		private ECB.PC.Model.ecb_ProminentTeacher modelProminentTeacher = new ECB.PC.Model.ecb_ProminentTeacher();

		// Token: 0x0400041F RID: 1055
		private ECB.PC.BLL.ecb_ProminentTeacher bllProminentTeacher = new ECB.PC.BLL.ecb_ProminentTeacher();

		// Token: 0x04000420 RID: 1056
		protected HtmlForm form1;

		// Token: 0x04000421 RID: 1057
		protected Panel pnlAdminMB;

		// Token: 0x04000422 RID: 1058
		protected Panel pnlMb;

		// Token: 0x04000423 RID: 1059
		protected TextBox txtSearch;

		// Token: 0x04000424 RID: 1060
		protected Button btnSearch;

		// Token: 0x04000425 RID: 1061
		protected HtmlInputButton btnAdd;

		// Token: 0x04000426 RID: 1062
		protected Button btnSave;

		// Token: 0x04000427 RID: 1063
		protected Button btnDel;

		// Token: 0x04000428 RID: 1064
		protected GridView gvData;

		// Token: 0x04000429 RID: 1065
		protected Panel pnlPage;

		// Token: 0x0400042A RID: 1066
		protected AspNetPager AspNetPager1;

		// Token: 0x0400042B RID: 1067
		protected HiddenField hidUser;
	}
}
