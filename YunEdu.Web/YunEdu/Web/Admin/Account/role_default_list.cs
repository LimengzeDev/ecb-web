using System;
using System.IO;
using System.Linq;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Common;
using YunEdu.Common.DEncrypt;
using YunEdu.Model;

namespace YunEdu.Web.Admin.Account
{
	// Token: 0x02000013 RID: 19
	public class role_default_list : AdminCommonJC
	{
		// Token: 0x06000043 RID: 67 RVA: 0x00004C70 File Offset: 0x00002E70
		protected void Page_Load(object sender, EventArgs e)
		{
			if (!base.RoleLevel.Contains(1.ToString()))
			{
				throw new Exception("只有省级以上管理员才有此权限!");
			}
			this._purl = DESEncrypt.Encrypt(base.Request.Url.AbsolutePath);
			if (string.IsNullOrWhiteSpace(AdminCommonJC.ApplicationName))
			{
				this.hid_AppId.Value = Guid.Empty.ToString();
			}
			else
			{
				this.hid_AppId.Value = AdminCommonJC.ApplicationId.ToString();
			}
			if (!base.IsPostBack)
			{
				this.BindRoleLevel();
				this.BindgvData();
				return;
			}
		}

		// Token: 0x06000044 RID: 68 RVA: 0x00004D18 File Offset: 0x00002F18
		protected override void OnLoadComplete(EventArgs e)
		{
			base.InitControlAuthority(this);
		}

		// Token: 0x06000045 RID: 69 RVA: 0x00004D24 File Offset: 0x00002F24
		private void BindRoleLevel()
		{
			CodeTable.BindDropDownList(this.ddlAdminRoleLevel, typeof(CodeTable.AdminRoleLevel));
			CodeTable.BindDropDownList(this.ddlSearchRoleLevel, typeof(CodeTable.AdminRoleLevel));
			this.ddlAdminRoleLevel.Items.Insert(0, new ListItem("==选择级别==", ""));
			this.ddlSearchRoleLevel.Items.Insert(0, new ListItem("==所有级别==", ""));
		}

		// Token: 0x06000046 RID: 70 RVA: 0x00004D9C File Offset: 0x00002F9C
		private string GetStrWhere()
		{
			Guid.Empty.ToString();
			string text = " 1=1 ";
			if (this.ddlSearchRoleLevel.SelectedValue != "")
			{
				text += string.Format(" and RoleDepth={0} ", this.ddlSearchRoleLevel.SelectedValue);
			}
			string text2 = DataSecurity.FilteSQLStr(this.txtKeys.Text.Trim());
			if (!string.IsNullOrEmpty(text2))
			{
				text += string.Format(" and (RoleName like '{0}%' or Description like '{0}%') ", text2);
			}
			this.txtKeys.Text = text2;
			return text;
		}

		// Token: 0x06000047 RID: 71 RVA: 0x00004E3C File Offset: 0x0000303C
		private string SetRecordCount()
		{
			return this.GetStrWhere();
		}

		// Token: 0x06000048 RID: 72 RVA: 0x00004E54 File Offset: 0x00003054
		private void BindgvData()
		{
			string strWhere = this.SetRecordCount();
			this.gvData.DataSource = this.bll_roles_default.GetList(0, strWhere, " RoleDepth,issys desc ");
			this.gvData.DataBind();
		}

		// Token: 0x06000049 RID: 73 RVA: 0x00004E90 File Offset: 0x00003090
		protected void btnDel_Click(object sender, EventArgs e)
		{
			foreach (object obj in this.gvData.Rows)
			{
				GridViewRow gridViewRow = (GridViewRow)obj;
				CheckBox checkBox = (CheckBox)gridViewRow.FindControl("chkItem1");
				if (checkBox != null && checkBox.Checked)
				{
					Guid roleId = new Guid(this.gvData.DataKeys[gridViewRow.RowIndex][0].ToString());
					this.bll_roles_default.Delete(roleId);
				}
			}
			this.BindgvData();
		}

		// Token: 0x0600004A RID: 74 RVA: 0x00004F44 File Offset: 0x00003144
		protected void gvData_RowEditing(object sender, GridViewEditEventArgs e)
		{
			this.gvData.EditIndex = e.NewEditIndex;
			this.BindgvData();
		}

		// Token: 0x0600004B RID: 75 RVA: 0x00004F5D File Offset: 0x0000315D
		protected void gvData_RowCancelingEdit(object sender, GridViewCancelEditEventArgs e)
		{
			this.gvData.EditIndex = -1;
			this.BindgvData();
		}

		// Token: 0x0600004C RID: 76 RVA: 0x00004F74 File Offset: 0x00003174
		protected void gvData_RowUpdating(object sender, GridViewUpdateEventArgs e)
		{
			string g = this.gvData.DataKeys[e.RowIndex].Values[0].ToString();
			string text = ((TextBox)this.gvData.Rows[e.RowIndex].FindControl("txt_edit_description")).Text;
			this.model_roles_default = this.bll_roles_default.GetModel(new Guid(g));
			this.model_roles_default.Description = text;
			this.bll_roles_default.Update(this.model_roles_default);
			this.gvData.EditIndex = -1;
			this.BindgvData();
		}

		// Token: 0x0600004D RID: 77 RVA: 0x0000501C File Offset: 0x0000321C
		protected void gvData_RowCommand(object sender, GridViewCommandEventArgs e)
		{
			if (e.CommandName == "ExportAuthority")
			{
				int index = Convert.ToInt32(e.CommandArgument);
				Guid roleId = new Guid(this.gvData.DataKeys[index][1].ToString());
				int columnId = int.Parse(this.gvData.DataKeys[index][2].ToString());
				string fileName = string.Format("{0}-{1}-角色权限数据-{2}.txt", ((Label)this.gvData.Rows[index].FindControl("lblArea")).Text, ((Label)this.gvData.Rows[index].FindControl("lbl_description")).Text, DateTime.Now.ToString("yyyyMMdd"));
				this.ExportAuthority(roleId, columnId, fileName);
			}
		}

		// Token: 0x0600004E RID: 78 RVA: 0x00005100 File Offset: 0x00003300
		private void ExportAuthority(Guid roleId, int columnId, string fileName)
		{
			try
			{
				string text = "";
				YunEdu.BLL.aspnet_RolesAuthority aspnet_RolesAuthority = new YunEdu.BLL.aspnet_RolesAuthority();
				YunEdu.Model.aspnet_RolesAuthority aspnet_RolesAuthority2 = new YunEdu.Model.aspnet_RolesAuthority();
				aspnet_RolesAuthority2 = aspnet_RolesAuthority.GetModel(roleId, columnId);
				if (!object.Equals(aspnet_RolesAuthority2, null))
				{
					text = aspnet_RolesAuthority2.AppStr + "&" + aspnet_RolesAuthority2.ModuleStr;
				}
				string value = DESEncrypt.Encrypt(text);
				string directoryTemp = CodeTable.GetDirectoryTemp(base.modelAreaUser.ColumnPath, base.UserName, CodeTable.FileType.files);
				string text2 = base.Server.MapPath(directoryTemp);
				new Random();
				string text3 = text2 + fileName;
				if (!Directory.Exists(text2))
				{
					Directory.CreateDirectory(text2);
				}
				FileStream fileStream = new FileStream(text3, FileMode.Create, FileAccess.Write);
				StreamWriter streamWriter = new StreamWriter(fileStream);
				streamWriter.WriteLine(value);
				streamWriter.Close();
				fileStream.Close();
				FileInfo fileInfo = new FileInfo(text3);
				base.Response.Clear();
				base.Response.ClearContent();
				base.Response.ClearHeaders();
				base.Response.AddHeader("Content-Disposition", "attachment;filename=" + HttpUtility.UrlEncode(fileName, Encoding.UTF8));
				base.Response.AddHeader("Content-Length", fileInfo.Length.ToString());
				base.Response.AddHeader("Content-Transfer-Encoding", "binary");
				base.Response.ContentType = "application/octet-stream";
				base.Response.ContentEncoding = Encoding.GetEncoding("utf-8");
				base.Response.WriteFile(fileInfo.FullName);
				base.Response.Flush();
				base.Response.End();
			}
			catch (Exception ex)
			{
				ScriptManager.RegisterStartupScript(this.UpdatePanel1, base.GetType(), "MyScript", string.Format("alert(\"错误：{0}\");", ex.Message), true);
			}
		}

		// Token: 0x0600004F RID: 79 RVA: 0x000052E8 File Offset: 0x000034E8
		protected void lnkbtn_ExportAuthority_Init(object sender, EventArgs e)
		{
			this.ScriptManager1.RegisterPostBackControl((Control)sender);
		}

		// Token: 0x06000050 RID: 80 RVA: 0x000052FB File Offset: 0x000034FB
		protected void btnQuery_Click(object sender, EventArgs e)
		{
			this.BindgvData();
		}

		// Token: 0x06000051 RID: 81 RVA: 0x00005303 File Offset: 0x00003503
		protected void btnSearch_Click(object sender, EventArgs e)
		{
			this.BindgvData();
		}

		// Token: 0x040000CE RID: 206
		public string _purl = string.Empty;

		// Token: 0x040000CF RID: 207
		private YunEdu.BLL.aspnet_RolesAuthorityDefault bll_roles_default = new YunEdu.BLL.aspnet_RolesAuthorityDefault();

		// Token: 0x040000D0 RID: 208
		private YunEdu.Model.aspnet_RolesAuthorityDefault model_roles_default = new YunEdu.Model.aspnet_RolesAuthorityDefault();

		// Token: 0x040000D1 RID: 209
		protected HtmlForm form1;

		// Token: 0x040000D2 RID: 210
		protected Panel pnlAdminTop;

		// Token: 0x040000D3 RID: 211
		protected DropDownList ddlAdminRoleLevel;

		// Token: 0x040000D4 RID: 212
		protected TextBox txtDescription;

		// Token: 0x040000D5 RID: 213
		protected TextBox txtRoleName;

		// Token: 0x040000D6 RID: 214
		protected HtmlInputButton btnAddSys;

		// Token: 0x040000D7 RID: 215
		protected Panel pnSearch;

		// Token: 0x040000D8 RID: 216
		protected DropDownList ddlSearchRoleLevel;

		// Token: 0x040000D9 RID: 217
		protected TextBox txtKeys;

		// Token: 0x040000DA RID: 218
		protected Button btnSearch;

		// Token: 0x040000DB RID: 219
		protected ScriptManager ScriptManager1;

		// Token: 0x040000DC RID: 220
		protected UpdatePanel UpdatePanel1;

		// Token: 0x040000DD RID: 221
		protected Panel PnlList;

		// Token: 0x040000DE RID: 222
		protected GridView gvData;

		// Token: 0x040000DF RID: 223
		protected Panel pnlButtons;

		// Token: 0x040000E0 RID: 224
		protected Button btnDel;

		// Token: 0x040000E1 RID: 225
		protected Label lbl_msg;

		// Token: 0x040000E2 RID: 226
		protected Button btnQuery;

		// Token: 0x040000E3 RID: 227
		protected HiddenField hid_AppId;

		// Token: 0x040000E4 RID: 228
		protected HiddenField hid_AppName;
	}
}
