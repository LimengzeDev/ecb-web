using System;
using System.Data;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Common;
using YunEdu.Model;

namespace YunEdu.Web.Admin.jc_infos
{
	// Token: 0x02000165 RID: 357
	public class JC_SchoolCalendar_edit : AdminCommonJC
	{
		// Token: 0x06000A1D RID: 2589 RVA: 0x000DE640 File Offset: 0x000DC840
		protected void Page_Load(object sender, EventArgs e)
		{
			if (!int.TryParse(base.Request.QueryString["ColumnId"], out this.ColumnId))
			{
				throw new Exception("参数错误！");
			}
			if (base.IsPostBack)
			{
				return;
			}
			this.strAreaName = this.bllArea.GetModel(this.ColumnId).AreaName;
			DataSet list = this.bllCalendar.GetList("SchoolColumnID=" + this.ColumnId);
			if (list != null && list.Tables.Count > 0 && list.Tables[0].Rows.Count > 0)
			{
				if (list.Tables[0].Rows[0]["Contents"] != DBNull.Value)
				{
					this.txtContents.Text = list.Tables[0].Rows[0]["Contents"].ToString();
				}
				else
				{
					this.txtContents.Text = string.Empty;
				}
				this.btnSave.Text = "修改";
				return;
			}
			this.btnSave.Text = "添加";
		}

		// Token: 0x06000A1E RID: 2590 RVA: 0x000DE784 File Offset: 0x000DC984
		protected void btnSave_Click(object sender, EventArgs e)
		{
			DataSet list = this.bllCalendar.GetList("SchoolColumnID=" + this.ColumnId);
			if (list != null && list.Tables.Count > 0 && list.Tables[0].Rows.Count > 0)
			{
				this.modelCalendar = this.bllCalendar.GetModel(new Guid(list.Tables[0].Rows[0]["ID"].ToString()));
				this.modelCalendar.Contents = this.txtContents.Text;
				this.modelCalendar.LastEditBy = new Guid(base.UserId);
				this.modelCalendar.LastEditDate = new DateTime?(DateTime.Now);
				if (this.bllCalendar.Update(this.modelCalendar))
				{
					MessageBox.ShowAndRedirect(this, "修改成功！", "JC_SchoolCalendar_show.aspx?ColumnId=" + base.Request.QueryString["ColumnId"] + "&MenuId=" + base.Request.QueryString["MenuId"]);
					return;
				}
			}
			else
			{
				this.modeArea = this.bllArea.GetModel(this.ColumnId);
				this.modelCalendar.SchoolColumnID = new int?(this.modeArea.ColumnID);
				this.modelCalendar.SchoolColumnPath = this.modeArea.ColumnPath;
				this.modelCalendar.Contents = this.txtContents.Text;
				this.modelCalendar.LastEditBy = new Guid(base.UserId);
				this.modelCalendar.LastEditDate = new DateTime?(DateTime.Now);
				if (this.bllCalendar.Add(this.modelCalendar))
				{
					MessageBox.ShowAndRedirect(this, "添加成功！", "JC_SchoolCalendar_show.aspx?ColumnId=" + base.Request.QueryString["ColumnId"] + "&MenuId=" + base.Request.QueryString["MenuId"]);
				}
			}
		}

		// Token: 0x06000A1F RID: 2591 RVA: 0x000DE9A0 File Offset: 0x000DCBA0
		protected void btnCancel_Click(object sender, EventArgs e)
		{
			base.Response.Redirect("JC_SchoolCalendar_show.aspx?ColumnId=" + base.Request.QueryString["ColumnId"] + "&MenuId=" + base.Request.QueryString["MenuId"]);
		}

		// Token: 0x04001445 RID: 5189
		private YunEdu.BLL.BM_Areas bllArea = new YunEdu.BLL.BM_Areas();

		// Token: 0x04001446 RID: 5190
		private YunEdu.Model.BM_Areas modeArea = new YunEdu.Model.BM_Areas();

		// Token: 0x04001447 RID: 5191
		private YunEdu.BLL.JC_SchoolCalendar bllCalendar = new YunEdu.BLL.JC_SchoolCalendar();

		// Token: 0x04001448 RID: 5192
		private YunEdu.Model.JC_SchoolCalendar modelCalendar = new YunEdu.Model.JC_SchoolCalendar();

		// Token: 0x04001449 RID: 5193
		public string strAreaName = "";

		// Token: 0x0400144A RID: 5194
		private int ColumnId;

		// Token: 0x0400144B RID: 5195
		protected HtmlForm form1;

		// Token: 0x0400144C RID: 5196
		protected TextBox txtContents;

		// Token: 0x0400144D RID: 5197
		protected Button btnSave;

		// Token: 0x0400144E RID: 5198
		protected Button btnCancel;
	}
}
