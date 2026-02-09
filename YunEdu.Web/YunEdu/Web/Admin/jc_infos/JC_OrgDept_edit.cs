using System;
using System.Collections.Generic;
using System.Data;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using Newtonsoft.Json;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Common;
using YunEdu.Common.DEncrypt;
using YunEdu.Model;
using YunEdu.Weixin.Utilities;

namespace YunEdu.Web.Admin.jc_infos
{
	// Token: 0x0200015F RID: 351
	public class JC_OrgDept_edit : AdminCommonJC
	{
		// Token: 0x060009E7 RID: 2535 RVA: 0x000D9D08 File Offset: 0x000D7F08
		protected void Page_Load(object sender, EventArgs e)
		{
			if (string.IsNullOrEmpty(base.Request.QueryString["CountyId"]) || base.Request["action"] == null)
			{
				return;
			}
			this.CountyId = Convert.ToInt32(base.Request.QueryString["CountyId"].ToString());
			this._action = base.Request["action"];
			this.modelArea = this.bllArea.GetModel(this.CountyId);
			this.strCountyName = this.modelArea.AreaName;
			this.lblCounty.Text = this.bllArea.GetModel(this.modelArea.ParentID.Value).AreaName + " " + this.strCountyName;
			if (string.IsNullOrEmpty(base.Request.QueryString["parentId"]) || !(this._action == CodeTable.ActionType.Add.ToString()))
			{
				if (!string.IsNullOrEmpty(base.Request["ID"]) && this._action == CodeTable.ActionType.Edit.ToString() && !base.IsPostBack)
				{
					this.LoadDeptData(Convert.ToInt32(base.Request["ID"]));
				}
				return;
			}
			int num = Convert.ToInt32(base.Request.QueryString["parentId"]);
			if (num == 0)
			{
				this.lblDept.Text = this.strCountyName;
				return;
			}
			YunEdu.Model.JC_Department model = this.bllDept.GetModel(num);
			this.lblDept.Text = model.DeptName;
		}

		// Token: 0x060009E8 RID: 2536 RVA: 0x000D9EBC File Offset: 0x000D80BC
		protected override void OnLoadComplete(EventArgs e)
		{
			base.InitControlAuthority(this);
		}

		// Token: 0x060009E9 RID: 2537 RVA: 0x000D9EC8 File Offset: 0x000D80C8
		private void LoadDeptData(int id)
		{
			this.modelDept = this.bllDept.GetModel(id);
			this.txtDeptName.Text = this.modelDept.DeptName;
			this.txtDeptDesc.Text = this.modelDept.DeptDesc;
			this.txtDeptPhone.Text = this.modelDept.DeptPhone;
			if (this.modelDept.ParentId.Value == 0)
			{
				this.lblDept.Text = this.strCountyName;
			}
			else
			{
				this.lblDept.Text = this.bllDept.GetModel(this.modelDept.ParentId.Value).DeptName;
			}
			if (this.modelDept.OrderId != null)
			{
				this.txtOrder.Text = this.modelDept.OrderId.ToString();
			}
		}

		// Token: 0x060009EA RID: 2538 RVA: 0x000D9FB8 File Offset: 0x000D81B8
		private void SyncDeptToOtherSystem(string action, string preDeptName, YunEdu.Model.JC_Department model)
		{
			if (string.IsNullOrEmpty(this.siteApiUrl))
			{
				this.model_oauth_config = this.bll_oauth_config.GetModelByDomain(base.Request.Url.Authority.ToLower());
				if (this.model_oauth_config != null)
				{
					YunEdu.BLL.OAuth_WebSites oauth_WebSites = new YunEdu.BLL.OAuth_WebSites();
					DataSet list = oauth_WebSites.GetList("ConfigID='" + this.model_oauth_config.ConfigID + "' and SiteName='JCJS'");
					if (list.Tables[0].Rows.Count > 0)
					{
						YunEdu.Model.OAuth_WebSites oauth_WebSites2 = oauth_WebSites.DataTableToList(list.Tables[0])[0];
						var value = new
						{
							oauth_WebSites2.AppKey,
							oauth_WebSites2.AppSecret
						};
						this.jcjs_access_token = DESEncrypt.Encrypt(JsonConvert.SerializeObject(value), "Xue@Yun%66");
						this.siteApiUrl = oauth_WebSites2.SiteDomain;
					}
				}
			}
			if (this.siteApiUrl != "")
			{
				string url = string.Concat(new string[]
				{
					this.siteApiUrl,
					this.siteApiUrl.EndsWith("/") ? "" : "/",
					"api/Dept.ashx?action=",
					action,
					"&access_token=",
					this.jcjs_access_token
				});
				Dictionary<string, object> dictionary = new Dictionary<string, object>();
				dictionary.Add("DeptName", model.DeptName);
				dictionary.Add("ParentName", (model.ParentId.Value == 0) ? "0" : this.bllDept.GetModel(model.ParentId.Value).DeptName);
				dictionary.Add("ColumnId", model.ColumnId);
				dictionary.Add("Columnpath", model.Columnpath);
				dictionary.Add("DeptPhone", model.DeptPhone);
				dictionary.Add("DeptDesc", model.DeptDesc);
				dictionary.Add("OrderId", model.OrderId);
				dictionary.Add("PreDeptName", preDeptName);
				try
				{
					CommonHttpUtility.HttpPost<string>(url, JsonConvert.SerializeObject(dictionary));
				}
				catch (Exception)
				{
				}
			}
		}

		// Token: 0x060009EB RID: 2539 RVA: 0x000DA1FC File Offset: 0x000D83FC
		protected void btnSubmit_Click(object sender, EventArgs e)
		{
			string empty = string.Empty;
			bool flag = false;
			int value = 99;
			int.TryParse(this.txtOrder.Text, out value);
			if (this._action == CodeTable.ActionType.Edit.ToString())
			{
				this.modelDept = this.bllDept.GetModel(Convert.ToInt32(base.Request["ID"]));
				string deptName = this.modelDept.DeptName;
				this.modelDept.DeptName = this.txtDeptName.Text.Trim();
				this.modelDept.DeptPhone = this.txtDeptPhone.Text.Trim();
				this.modelDept.DeptDesc = this.txtDeptDesc.Text.Trim();
				this.modelDept.OrderId = new int?(value);
				flag = this.bllDept.Update(this.modelDept);
			}
			if (this._action == CodeTable.ActionType.Add.ToString())
			{
				this.modelDept.DeptName = this.txtDeptName.Text.Trim();
				this.modelDept.DeptPhone = this.txtDeptPhone.Text.Trim();
				this.modelDept.DeptDesc = this.txtDeptDesc.Text.Trim();
				this.modelDept.ColumnId = new int?(this.modelArea.ColumnID);
				this.modelDept.Columnpath = this.modelArea.ColumnPath;
				this.modelDept.ChildsNum = new int?(0);
				this.modelDept.ParentId = new int?(Convert.ToInt32(base.Request.QueryString["parentId"]));
				this.modelDept.OrderId = new int?(value);
				flag = this.bllDept.Add(this.modelDept);
			}
			if (flag)
			{
				string text = "true";
				MessageBox.Show(this, "保存成功!");
				this.Page.ClientScript.RegisterClientScriptBlock(base.GetType(), "a01", string.Concat(new string[]
				{
					"<script>CloseWindow('",
					this.modelDept.DeptName,
					"','",
					text,
					"');</script>"
				}));
				return;
			}
			MessageBox.Show(this.Page, "保存失败!");
		}

		// Token: 0x040013B2 RID: 5042
		private YunEdu.BLL.JC_Department bllDept = new YunEdu.BLL.JC_Department();

		// Token: 0x040013B3 RID: 5043
		private YunEdu.BLL.JC_SchoolInfos bllSchool = new YunEdu.BLL.JC_SchoolInfos();

		// Token: 0x040013B4 RID: 5044
		private YunEdu.BLL.BM_Areas bllArea = new YunEdu.BLL.BM_Areas();

		// Token: 0x040013B5 RID: 5045
		private string _action = CodeTable.ActionType.Add.ToString();

		// Token: 0x040013B6 RID: 5046
		private YunEdu.Model.JC_Department modelDept = new YunEdu.Model.JC_Department();

		// Token: 0x040013B7 RID: 5047
		private YunEdu.Model.BM_Areas modelArea = new YunEdu.Model.BM_Areas();

		// Token: 0x040013B8 RID: 5048
		private YunEdu.BLL.OAuth_Config bll_oauth_config = new YunEdu.BLL.OAuth_Config();

		// Token: 0x040013B9 RID: 5049
		private YunEdu.Model.OAuth_Config model_oauth_config;

		// Token: 0x040013BA RID: 5050
		private string siteApiUrl = string.Empty;

		// Token: 0x040013BB RID: 5051
		private string jcjs_access_token = string.Empty;

		// Token: 0x040013BC RID: 5052
		private int siteId;

		// Token: 0x040013BD RID: 5053
		private AdminCommon ac = new AdminCommon();

		// Token: 0x040013BE RID: 5054
		private int CountyId;

		// Token: 0x040013BF RID: 5055
		private string strCountyName = string.Empty;

		// Token: 0x040013C0 RID: 5056
		protected HtmlForm form1;

		// Token: 0x040013C1 RID: 5057
		protected Label lblCounty;

		// Token: 0x040013C2 RID: 5058
		protected TextBox txtDeptName;

		// Token: 0x040013C3 RID: 5059
		protected RequiredFieldValidator RequiredFieldValidator4;

		// Token: 0x040013C4 RID: 5060
		protected Label lblDept;

		// Token: 0x040013C5 RID: 5061
		protected TextBox txtDeptPhone;

		// Token: 0x040013C6 RID: 5062
		protected TextBox txtDeptDesc;

		// Token: 0x040013C7 RID: 5063
		protected TextBox txtOrder;

		// Token: 0x040013C8 RID: 5064
		protected HiddenField hidParentId;

		// Token: 0x040013C9 RID: 5065
		protected HiddenField hidDeptId;

		// Token: 0x040013CA RID: 5066
		protected HiddenField hidChildsNum;

		// Token: 0x040013CB RID: 5067
		protected Button btnSubmit;
	}
}
