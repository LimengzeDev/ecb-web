using System;
using System.Data;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using Newtonsoft.Json;
using YunEdu.BLL;
using YunEdu.Common;
using YunEdu.Model;

namespace YunEdu.Web.Admin
{
	// Token: 0x020000DC RID: 220
	public class UserInfos_ChangeRecords_edit : AdminCommonShare
	{
		// Token: 0x06000608 RID: 1544 RVA: 0x00083D74 File Offset: 0x00081F74
		protected void Page_Load(object sender, EventArgs e)
		{
			if (base.Request.QueryString["type"] != null && base.Request.QueryString["type"] == "ajax")
			{
				base.Response.Write(this.GetDanWei(base.Request.QueryString["data"]));
			}
			if (base.Request.QueryString["id"] != null)
			{
				this.id = base.Request.QueryString["id"].ToString();
			}
			else
			{
				this.id = base.UserId;
			}
			if (!this.Page.IsPostBack)
			{
				this.DefaultDataBound();
			}
		}

		// Token: 0x06000609 RID: 1545 RVA: 0x00083E38 File Offset: 0x00082038
		private string GetDanWei(string data)
		{
			YunEdu.BLL.BM_Areas bm_Areas = new YunEdu.BLL.BM_Areas();
			DataTable value = bm_Areas.GetList(string.Format("AreaName like '%{0}%'", data)).Tables[0];
			return JsonConvert.SerializeObject(value).ToString();
		}

		// Token: 0x0600060A RID: 1546 RVA: 0x00083E73 File Offset: 0x00082073
		private void DefaultDataBound()
		{
			this.modelUserInfos = this.bllUserInfos.GetModelByUserId(new Guid(this.id));
			this.txtName.Text = this.modelUserInfos.TName;
		}

		// Token: 0x0600060B RID: 1547 RVA: 0x00083EA8 File Offset: 0x000820A8
		protected void btnAdd_Click(object sender, EventArgs e)
		{
			this.modelChangeRecords = new YunEdu.Model.UserInfo_ChangeRecords();
			this.modelChangeRecords.UserID = new Guid(this.id);
			this.modelChangeRecords.BeginTime = new DateTime?(DateTime.Parse(this.txtBeginDate.Text));
			this.modelChangeRecords.EndTime = new DateTime?(DateTime.Parse(this.txtEndDate.Text));
			this.modelChangeRecords.DanWei = this.txtDanWei.Text;
			this.modelChangeRecords.Comments = this.txtComments.Text;
			if (this.bllChangeRecords.Add(this.modelChangeRecords))
			{
				MessageBox.Show(this, "添加成功！");
				this.Page.ClientScript.RegisterClientScriptBlock(base.GetType(), "msg1", "<script>Reload();</script>");
				return;
			}
			MessageBox.Show(this, "添加失败！");
			this.Page.ClientScript.RegisterClientScriptBlock(base.GetType(), "msg", "<script>Reload();</script>");
		}

		// Token: 0x04000C1B RID: 3099
		private string id;

		// Token: 0x04000C1C RID: 3100
		private YunEdu.BLL.UserInfo_ChangeRecords bllChangeRecords = new YunEdu.BLL.UserInfo_ChangeRecords();

		// Token: 0x04000C1D RID: 3101
		private YunEdu.Model.UserInfo_ChangeRecords modelChangeRecords = new YunEdu.Model.UserInfo_ChangeRecords();

		// Token: 0x04000C1E RID: 3102
		private YunEdu.BLL.UserInfos bllUserInfos = new YunEdu.BLL.UserInfos();

		// Token: 0x04000C1F RID: 3103
		private YunEdu.Model.UserInfos modelUserInfos = new YunEdu.Model.UserInfos();

		// Token: 0x04000C20 RID: 3104
		protected HtmlForm form1;

		// Token: 0x04000C21 RID: 3105
		protected TextBox txtName;

		// Token: 0x04000C22 RID: 3106
		protected TextBox txtBeginDate;

		// Token: 0x04000C23 RID: 3107
		protected TextBox txtEndDate;

		// Token: 0x04000C24 RID: 3108
		protected TextBox txtDanWei;

		// Token: 0x04000C25 RID: 3109
		protected TextBox txtComments;

		// Token: 0x04000C26 RID: 3110
		protected Button btnAdd;
	}
}
