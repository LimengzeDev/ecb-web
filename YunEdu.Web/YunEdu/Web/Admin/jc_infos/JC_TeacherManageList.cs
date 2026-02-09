using System;
using System.Collections.Generic;
using System.Data;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using Newtonsoft.Json;
using XYArea.Basic;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Common;
using YunEdu.Common.DEncrypt;
using YunEdu.Model;
using YunEdu.Weixin.Utilities;

namespace YunEdu.Web.Admin.jc_infos
{
	// Token: 0x0200019D RID: 413
	public class JC_TeacherManageList : AdminCommonJC
	{
		// Token: 0x06000BD7 RID: 3031 RVA: 0x00102720 File Offset: 0x00100920
		protected void Page_Load(object sender, EventArgs e)
		{
			this._purl = DESEncrypt.Encrypt(base.Request.Url.AbsolutePath);
			if (!base.IsPostBack)
			{
				this.Area_Basic.DefaultColumnPath = base.modelAreaUser.ColumnPath;
			}
			if (!string.IsNullOrEmpty(base.Request["type"]))
			{
				string a = base.Request["type"];
				if (a == "addTeacher")
				{
					this.AddTeacher(base.Request["teacherNo"], base.Request["deptId"]);
				}
			}
		}

		// Token: 0x06000BD8 RID: 3032 RVA: 0x001027C1 File Offset: 0x001009C1
		protected override void OnLoadComplete(EventArgs e)
		{
			base.InitControlAuthority(this);
		}

		// Token: 0x06000BD9 RID: 3033 RVA: 0x001027CC File Offset: 0x001009CC
		public string GetDepth(string ColumnId)
		{
			int num;
			if (int.TryParse(ColumnId, out num))
			{
				return this.bllArea.GetModel(Convert.ToInt32(ColumnId)).ColumnDepth.ToString();
			}
			return "";
		}

		// Token: 0x06000BDA RID: 3034 RVA: 0x00102808 File Offset: 0x00100A08
		private void AddTeacher(string teacherNo, string deptId)
		{
			YunEdu.BLL.JC_Department jc_Department = new YunEdu.BLL.JC_Department();
			YunEdu.Model.JC_Department model = jc_Department.GetModel(Convert.ToInt32(deptId));
			YunEdu.BLL.JC_TeacherDept jc_TeacherDept = new YunEdu.BLL.JC_TeacherDept();
			YunEdu.Model.JC_TeacherDept jc_TeacherDept2 = new YunEdu.Model.JC_TeacherDept();
			new YunEdu.BLL.aspnet_Membership();
			int num = 0;
			int num2 = 0;
			if (!string.IsNullOrEmpty(teacherNo))
			{
				string[] array = teacherNo.Split(new char[]
				{
					','
				});
				foreach (string text in array)
				{
					if (jc_TeacherDept.GetRecordCount(string.Format("TeacherNo='{0}' and DeptId={1}", text, deptId)) == 0)
					{
						jc_TeacherDept2.TeacherNo = text;
						jc_TeacherDept2.DeptId = new int?(model.ID);
						jc_TeacherDept2.LastEditBy = new Guid(base.UserId);
						jc_TeacherDept2.LastEditDate = new DateTime?(DateTime.Now);
						jc_TeacherDept2.DeptPath = model.DeptPath;
						jc_TeacherDept2.SchoolColumnID = new int?(base.modelAreaUser.ColumnID);
						jc_TeacherDept2.SchoolColumnPath = base.modelAreaUser.ColumnPath;
						if (!jc_TeacherDept.Add(jc_TeacherDept2))
						{
							num++;
						}
						else
						{
							num2++;
						}
					}
				}
			}
			string s = string.Empty;
			if (num == 0 && num2 > 0)
			{
				s = "true";
			}
			base.Response.Clear();
			base.Response.Write(s);
			base.Response.End();
		}

		// Token: 0x06000BDB RID: 3035 RVA: 0x00102960 File Offset: 0x00100B60
		private void SyncUpdateUserToOtherSystem(string deptName, YunEdu.Model.aspnet_Membership model)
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
						this.siteApiUrl = oauth_WebSites2.SiteDomain;
						this.siteId = oauth_WebSites2.WebSiteID;
						var value = new
						{
							oauth_WebSites2.AppKey,
							oauth_WebSites2.AppSecret
						};
						this.jcjs_access_token = DESEncrypt.Encrypt(JsonConvert.SerializeObject(value), "Xue@Yun%66");
					}
				}
			}
			if (this.siteApiUrl != "")
			{
				YunEdu.BLL.UserMapping userMapping = new YunEdu.BLL.UserMapping();
				YunEdu.Model.UserMapping modelByUserId = userMapping.GetModelByUserId(model.UserId, this.siteId);
				if (modelByUserId != null)
				{
					string url = this.siteApiUrl + (this.siteApiUrl.EndsWith("/") ? "" : "/") + "api/User.ashx?action=modify&access_token=" + this.jcjs_access_token;
					Dictionary<string, object> dictionary = new Dictionary<string, object>();
					dictionary.Add("UnionUserId", modelByUserId.MapUserId);
					dictionary.Add("ColumnId", model.ColumnID);
					dictionary.Add("ColumnPath", model.ColumnPath);
					dictionary.Add("DeptName", deptName);
					dictionary.Add("CName", model.CName);
					dictionary.Add("MobilePhone", (!string.IsNullOrEmpty(model.MobilePhone)) ? DESEncrypt.Decrypt(model.MobilePhone) : "");
					dictionary.Add("Role", CodeTable.AdminRoleLevel.Teacher);
					try
					{
						CommonHttpUtility.HttpPost<ApiResult>(url, JsonConvert.SerializeObject(dictionary));
					}
					catch (Exception)
					{
					}
				}
			}
		}

		// Token: 0x04001911 RID: 6417
		private YunEdu.BLL.JC_Department bllDept = new YunEdu.BLL.JC_Department();

		// Token: 0x04001912 RID: 6418
		private YunEdu.Model.JC_Department modeDept = new YunEdu.Model.JC_Department();

		// Token: 0x04001913 RID: 6419
		private AdminCommon ac = new AdminCommon();

		// Token: 0x04001914 RID: 6420
		private YunEdu.BLL.BM_Areas bllArea = new YunEdu.BLL.BM_Areas();

		// Token: 0x04001915 RID: 6421
		private YunEdu.Model.BM_Areas modelArea = new YunEdu.Model.BM_Areas();

		// Token: 0x04001916 RID: 6422
		public string _purl = string.Empty;

		// Token: 0x04001917 RID: 6423
		private YunEdu.BLL.OAuth_Config bll_oauth_config = new YunEdu.BLL.OAuth_Config();

		// Token: 0x04001918 RID: 6424
		private YunEdu.Model.OAuth_Config model_oauth_config;

		// Token: 0x04001919 RID: 6425
		private string siteApiUrl = string.Empty;

		// Token: 0x0400191A RID: 6426
		private string jcjs_access_token = string.Empty;

		// Token: 0x0400191B RID: 6427
		private int siteId;

		// Token: 0x0400191C RID: 6428
		protected HtmlForm form1;

		// Token: 0x0400191D RID: 6429
		protected Panel pnlAdminTop;

		// Token: 0x0400191E RID: 6430
		protected Area_Basic Area_Basic;

		// Token: 0x0400191F RID: 6431
		protected TextBox txtAreaName;

		// Token: 0x04001920 RID: 6432
		protected HtmlAnchor colorbox;

		// Token: 0x04001921 RID: 6433
		protected HiddenField hidSchoolId;

		// Token: 0x04001922 RID: 6434
		protected HiddenField hidTName;

		// Token: 0x04001923 RID: 6435
		protected HiddenField hidTeacherNo;

		// Token: 0x04001924 RID: 6436
		protected HiddenField hidDeptName;

		// Token: 0x04001925 RID: 6437
		protected HiddenField hidAddDeptSuccess;
	}
}
