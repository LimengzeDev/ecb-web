using System;
using System.Data;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Model;
using YunEdu.Web.Admin.UserControls;

namespace YunEdu.Web.Admin.jk_manage
{
	// Token: 0x020001B9 RID: 441
	public class JK_Areas_edit : AdminCommonJC
	{
		// Token: 0x06000CBE RID: 3262 RVA: 0x00119038 File Offset: 0x00117238
		protected void Page_Load(object sender, EventArgs e)
		{
			if (base.Request.QueryString["ID"] != null)
			{
				this.id = base.Request.QueryString["ID"];
			}
			if (!base.IsPostBack && !string.IsNullOrEmpty(this.id))
			{
				this.Show();
			}
		}

		// Token: 0x06000CBF RID: 3263 RVA: 0x00119094 File Offset: 0x00117294
		private void Show()
		{
			YunEdu.Model.JK_Areas model = new YunEdu.BLL.JK_Areas().GetModel(new Guid(this.id));
			if (model != null)
			{
				this.UC_GetAreaList.SchoolValue = model.ColumnId.ToString();
				this.txtName.Text = model.Area_Name;
				this.txtComment.Text = model.Area_Comment;
			}
		}

		// Token: 0x06000CC0 RID: 3264 RVA: 0x001190FC File Offset: 0x001172FC
		protected void btnSubmit_Click(object sender, EventArgs e)
		{
			YunEdu.Model.JK_Areas jk_Areas = new YunEdu.Model.JK_Areas();
			jk_Areas.ColumnId = new int?(int.Parse(this.UC_GetAreaList.SchoolValue));
			jk_Areas.ColumnPath = new YunEdu.BLL.BM_Areas().GetModel(jk_Areas.ColumnId.Value).ColumnPath;
			jk_Areas.Area_Name = this.txtName.Text.Trim();
			jk_Areas.Area_Comment = this.txtComment.Text;
			if (!string.IsNullOrEmpty(this.id))
			{
				jk_Areas.Area_ID = new Guid(this.id);
				new YunEdu.BLL.JK_Areas().Update(jk_Areas);
			}
			else
			{
				new YunEdu.BLL.JK_Areas().Add(jk_Areas);
			}
			this.Page.ClientScript.RegisterClientScriptBlock(base.GetType(), "msg1", "<script>alert('保存成功！');CloseBox();</script>");
		}

		// Token: 0x06000CC1 RID: 3265 RVA: 0x001191CC File Offset: 0x001173CC
		protected void CustomValidator2_ServerValidate(object source, ServerValidateEventArgs args)
		{
			DataSet list = new YunEdu.BLL.JK_Areas().GetList(string.Format("ColumnId={0} and Area_Name='{1}'", this.UC_GetAreaList.SchoolValue, this.txtName.Text.Trim()));
			if (list.Tables[0].Rows.Count > 0)
			{
				args.IsValid = false;
				return;
			}
			args.IsValid = true;
		}

		// Token: 0x04001BAF RID: 7087
		private string id = string.Empty;

		// Token: 0x04001BB0 RID: 7088
		protected HtmlForm form1;

		// Token: 0x04001BB1 RID: 7089
		protected UC_GetAreaList UC_GetAreaList;

		// Token: 0x04001BB2 RID: 7090
		protected CustomValidator CustomValidator1;

		// Token: 0x04001BB3 RID: 7091
		protected TextBox txtName;

		// Token: 0x04001BB4 RID: 7092
		protected RequiredFieldValidator RequiredFieldValidator1;

		// Token: 0x04001BB5 RID: 7093
		protected CustomValidator CustomValidator2;

		// Token: 0x04001BB6 RID: 7094
		protected TextBox txtComment;

		// Token: 0x04001BB7 RID: 7095
		protected Button btnSubmit;
	}
}
