using System;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Common;
using YunEdu.Common.DEncrypt;
using YunEdu.Model;
using YunEdu.Web.Admin.UserControls;

namespace YunEdu.Web.Admin.jk_manage
{
	// Token: 0x020001BD RID: 445
	public class JK_UserAuthority_edit : AdminCommonJC
	{
		// Token: 0x06000CE2 RID: 3298 RVA: 0x00119EA0 File Offset: 0x001180A0
		protected void Page_Load(object sender, EventArgs e)
		{
			if (base.Request.QueryString["id"] != null)
			{
				this.id = base.Request.QueryString["id"];
			}
			if (base.Request.QueryString["uid"] != null)
			{
				this.userId = base.Request.QueryString["uid"];
			}
			if (!base.IsPostBack)
			{
				if (!string.IsNullOrEmpty(this.id) && !string.IsNullOrEmpty(this.userId))
				{
					this.Show();
					return;
				}
				this.btnClose.Visible = false;
				if (base.modelAreaUser.ColumnDepth > 3)
				{
					this.UC_GetAreaList.SchoolValue = base.modelAreaUser.ColumnID.ToString();
					this.areasBind();
				}
			}
		}

		// Token: 0x06000CE3 RID: 3299 RVA: 0x00119F78 File Offset: 0x00118178
		private void Show()
		{
			YunEdu.Model.JK_UserAuthority model = new YunEdu.BLL.JK_UserAuthority().GetModel(new Guid(this.userId), new Guid(this.id));
			if (model != null)
			{
				this.UC_GetAreaList.SchoolValue = model.ColumnId.ToString();
				this.areasBind();
				this.txtUserName.Text = model.UserName;
				this.txtPwd.Attributes["value"] = DESEncrypt.Decrypt(model.UserPwd);
				this.hfldUser.Value = model.UserId.ToString();
				this.lblUser.Text = new YunEdu.BLL.UserInfos().GetModelByUserId(model.UserId).TName;
				this.ddlAreas.SelectedValue = new YunEdu.BLL.JK_Manages().GetModel(model.JK_ID).JK_AreaId.ToString();
				this.managesBind();
				this.ddlManages.SelectedValue = model.JK_ID.ToString();
				this.aUser.Visible = false;
				this.btnCancel.Visible = false;
			}
		}

		// Token: 0x06000CE4 RID: 3300 RVA: 0x0011A0B0 File Offset: 0x001182B0
		protected void btnSubmit_Click(object sender, EventArgs e)
		{
			YunEdu.Model.JK_UserAuthority jk_UserAuthority = new YunEdu.Model.JK_UserAuthority();
			jk_UserAuthority.JK_ID = new Guid(this.ddlManages.SelectedValue);
			jk_UserAuthority.ColumnId = new int?(int.Parse(this.UC_GetAreaList.SchoolValue));
			jk_UserAuthority.ColumnPath = new YunEdu.BLL.BM_Areas().GetModel(jk_UserAuthority.ColumnId.Value).ColumnPath;
			jk_UserAuthority.UserName = this.txtUserName.Text.Trim();
			jk_UserAuthority.UserPwd = DESEncrypt.Encrypt(this.txtPwd.Text.Trim());
			jk_UserAuthority.CreateTime = new DateTime?(DateTime.Now);
			jk_UserAuthority.CreateUserId = new Guid(base.UserId);
			if (!string.IsNullOrEmpty(this.userId))
			{
				jk_UserAuthority.UserId = new Guid(this.userId);
				new YunEdu.BLL.JK_UserAuthority().Update(jk_UserAuthority);
				this.Page.ClientScript.RegisterClientScriptBlock(base.GetType(), "msg1", "<script>alert('保存成功！');CloseBox();</script>");
				return;
			}
			string[] array = this.hfldUser.Value.Split(new char[]
			{
				','
			});
			for (int i = 0; i < array.Length; i++)
			{
				if (!string.IsNullOrEmpty(array[i]))
				{
					jk_UserAuthority.UserId = new Guid(array[i]);
					new YunEdu.BLL.JK_UserAuthority().Add(jk_UserAuthority);
				}
			}
			MessageBox.ShowAndRedirect(this, "保存成功！", "JK_UserAuthority_list.aspx?MenuId=" + base.Request.QueryString["MenuId"]);
		}

		// Token: 0x06000CE5 RID: 3301 RVA: 0x0011A231 File Offset: 0x00118431
		protected void UC_GetAreaList_SchoolSelectIndexChanged(object sender, EventArgs e)
		{
			this.areasBind();
		}

		// Token: 0x06000CE6 RID: 3302 RVA: 0x0011A23C File Offset: 0x0011843C
		private void areasBind()
		{
			if (!string.IsNullOrEmpty(this.UC_GetAreaList.SchoolValue))
			{
				this.ddlAreas.DataSource = new YunEdu.BLL.JK_Areas().GetList("ColumnId=" + this.UC_GetAreaList.SchoolValue);
				this.ddlAreas.DataTextField = "Area_Name";
				this.ddlAreas.DataValueField = "Area_ID";
				this.ddlAreas.DataBind();
				this.ddlAreas.Items.Insert(0, new ListItem("==请选择区域==", ""));
				return;
			}
			this.ddlAreas.Items.Clear();
			this.ddlAreas.Items.Insert(0, new ListItem("==所在区域==", ""));
		}

		// Token: 0x06000CE7 RID: 3303 RVA: 0x0011A301 File Offset: 0x00118501
		protected void ddlAreas_SelectedIndexChanged(object sender, EventArgs e)
		{
			this.managesBind();
		}

		// Token: 0x06000CE8 RID: 3304 RVA: 0x0011A30C File Offset: 0x0011850C
		private void managesBind()
		{
			if (!string.IsNullOrEmpty(this.ddlAreas.SelectedValue))
			{
				this.ddlManages.DataSource = new YunEdu.BLL.JK_Manages().GetList("JK_AreaId='" + this.ddlAreas.SelectedValue + "'");
				this.ddlManages.DataTextField = "JK_Name";
				this.ddlManages.DataValueField = "JK_ID";
				this.ddlManages.DataBind();
				this.ddlManages.Items.Insert(0, new ListItem("==请选择监控==", ""));
				return;
			}
			this.ddlManages.Items.Clear();
			this.ddlManages.Items.Insert(0, new ListItem("==监控==", ""));
		}

		// Token: 0x06000CE9 RID: 3305 RVA: 0x0011A3D6 File Offset: 0x001185D6
		protected void btnCancel_Click(object sender, EventArgs e)
		{
			base.Response.Redirect("JK_UserAuthority_list.aspx?MenuId=" + base.Request.QueryString["MenuId"]);
		}

		// Token: 0x04001BDF RID: 7135
		private string id = string.Empty;

		// Token: 0x04001BE0 RID: 7136
		private string userId = string.Empty;

		// Token: 0x04001BE1 RID: 7137
		protected HtmlForm form1;

		// Token: 0x04001BE2 RID: 7138
		protected UC_GetAreaList UC_GetAreaList;

		// Token: 0x04001BE3 RID: 7139
		protected CustomValidator CustomValidator3;

		// Token: 0x04001BE4 RID: 7140
		protected DropDownList ddlAreas;

		// Token: 0x04001BE5 RID: 7141
		protected DropDownList ddlManages;

		// Token: 0x04001BE6 RID: 7142
		protected CustomValidator CustomValidator1;

		// Token: 0x04001BE7 RID: 7143
		protected Label lblUser;

		// Token: 0x04001BE8 RID: 7144
		protected HtmlAnchor aUser;

		// Token: 0x04001BE9 RID: 7145
		protected HiddenField hfldUser;

		// Token: 0x04001BEA RID: 7146
		protected CustomValidator CustomValidator2;

		// Token: 0x04001BEB RID: 7147
		protected TextBox txtUserName;

		// Token: 0x04001BEC RID: 7148
		protected RequiredFieldValidator RequiredFieldValidator4;

		// Token: 0x04001BED RID: 7149
		protected TextBox txtPwd;

		// Token: 0x04001BEE RID: 7150
		protected RequiredFieldValidator RequiredFieldValidator5;

		// Token: 0x04001BEF RID: 7151
		protected Button btnSubmit;

		// Token: 0x04001BF0 RID: 7152
		protected HtmlInputButton btnClose;

		// Token: 0x04001BF1 RID: 7153
		protected Button btnCancel;
	}
}
