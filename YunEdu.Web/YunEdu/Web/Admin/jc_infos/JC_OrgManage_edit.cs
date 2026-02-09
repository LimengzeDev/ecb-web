using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlTypes;
using System.Web.Security;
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
	// Token: 0x02000163 RID: 355
	public class JC_OrgManage_edit : AdminCommonJC
	{
		// Token: 0x06000A0F RID: 2575 RVA: 0x000DD3DC File Offset: 0x000DB5DC
		protected void Page_Load(object sender, EventArgs e)
		{
			if (base.Request.QueryString["Action"] != null)
			{
				this._act = base.Request.QueryString["Action"].ToString();
				if (this._act == CodeTable.ActionType.Add.ToString() && !string.IsNullOrEmpty(base.Request.QueryString["DeptId"]) && !string.IsNullOrEmpty(base.Request.QueryString["CountyId"]))
				{
					this.CountyId = Convert.ToInt32(base.Request.QueryString["CountyId"].ToString());
					this.hidDeptId.Value = base.Request.QueryString["DeptId"].ToString();
				}
				else
				{
					if (!(this._act == CodeTable.ActionType.Edit.ToString()) || string.IsNullOrEmpty(base.Request.QueryString["id"]))
					{
						return;
					}
					this.ColumnId = Convert.ToInt32(base.Request.QueryString["id"]);
					if (!base.IsPostBack)
					{
						this.Show(this.ColumnId);
					}
				}
				new List<object>();
				try
				{
					string strWhere = "ColumnId=" + this.CountyId;
					DataSet list = this.bllDepartment.GetList(0, strWhere, "ISNULL(OrderId,9999),OrderId");
					if (list != null && list.Tables.Count > 0)
					{
						List<object> list2 = this.GetList(list.Tables[0], "ID", "DeptName", "", "Dept");
						this.strNodes = JsonConvert.SerializeObject(list2);
					}
				}
				catch (Exception)
				{
					throw;
				}
				return;
			}
		}

		// Token: 0x06000A10 RID: 2576 RVA: 0x000DD5B8 File Offset: 0x000DB7B8
		private void Show(int ColumnId)
		{
			this.modelareas = this.bllArea.GetModel(ColumnId);
			if (this.modelareas != null)
			{
				this.txt_name.Text = this.modelareas.AreaName;
				this.txt_address.Text = this.modelareas.Address;
				this.txt_telphone.Text = this.modelareas.Phone;
				this.txt_memo.Text = this.modelareas.AreaComment;
				this.CountyId = this.modelareas.ParentID.Value;
				if (this.modelareas.OrderId != null)
				{
					this.txtOrder.Text = this.modelareas.OrderId.ToString();
				}
				YunEdu.Model.JC_Department model = this.bllDepartment.GetModel(this.modelareas.DeptId.Value);
				if (model != null)
				{
					this.DeptSel.Value = model.DeptName;
				}
				this.hidDeptId.Value = this.modelareas.DeptId.ToString();
				try
				{
					this.txtIdCardNo.Text = this.bll_membership.GetModel(this.modelareas.UserId).IDCardNo;
				}
				catch (Exception ex)
				{
					MessageBox.Show(this, ex.Message + ex.StackTrace);
				}
			}
		}

		// Token: 0x06000A11 RID: 2577 RVA: 0x000DD738 File Offset: 0x000DB938
		protected void btn_save_Click(object sender, EventArgs e)
		{
			YunEdu.BLL.aspnet_Users aspnet_Users = new YunEdu.BLL.aspnet_Users();
			string text = this.txtIdCardNo.Text.Trim().ToUpper();
			int id = 0;
			if (!string.IsNullOrEmpty(text) && PageValidate.CheckIDCard(text))
			{
				if (!int.TryParse(this.hidDeptId.Value, out id))
				{
					MessageBox.Show(this, "请选择所在部门!");
					return;
				}
				if (this._act == CodeTable.ActionType.Add.ToString())
				{
					if (this.bll_membership.GetRecordCount("IDCardNo='" + text + "'") == 0)
					{
						this.GetModel();
						this.modelDept = this.bllDepartment.GetModel(id);
						this.modelUserInfos.MobilePhone = DESEncrypt.Encrypt(this.txt_telphone.Text);
						this.modelUserInfos.IdCard = DESEncrypt.Encrypt(this.txtIdCardNo.Text);
						this.modelUserInfos.NewCardId = this.txtIdCardNo.Text;
						MembershipUser membershipUser = Membership.GetUser(this.modelUserInfos.UserNo);
						if (membershipUser != null)
						{
							aspnet_Users.Delete(AdminCommonJC.ApplicationName, new Guid(membershipUser.ProviderUserKey.ToString()));
						}
						membershipUser = Membership.CreateUser(this.modelUserInfos.UserNo, "123456");
						try
						{
							Guid userID = new Guid(membershipUser.ProviderUserKey.ToString());
							new YunEdu.BLL.aspnet_UsersInRoles();
							new YunEdu.BLL.aspnet_Roles();
							this.modelMembership = this.bllMembership.GetModel(new Guid(membershipUser.ProviderUserKey.ToString()));
							this.modelMembership.ColumnID = this.modelUserInfos.ColumnId;
							this.modelMembership.ColumnPath = this.modelUserInfos.ColumnPath;
							this.modelMembership.DPassword = DESEncrypt.Encrypt("123456", "t@oZh1#888~");
							this.modelMembership.IDCardNo = this.modelUserInfos.NewCardId;
							this.modelMembership.CName = this.modelUserInfos.TName;
							this.modelMembership.MobilePhone = this.modelUserInfos.Telephone;
							this.modelMembership.TeacherNo = this.modelUserInfos.UserNo;
							this.modelMembership.UserName = this.modelUserInfos.UserNo;
							this.bllMembership.Update(this.modelMembership);
							this.modelUserInfos.UserID = (Guid)membershipUser.ProviderUserKey;
							this.modelUserInfos.UserInfoID = Guid.NewGuid();
							this.bllUserInfos.Add(this.modelUserInfos);
							this.modelUserInfos_Teacher.UserID = userID;
							this.modelUserInfos_Teacher.IsGetZGZ = false;
							this.modelUserInfos_Teacher.GetZGZTime = SqlDateTime.MinValue.Value.ToString();
							this.modelUserInfos_Teacher.ZGZNo = "";
							this.modelUserInfos_Teacher.IsHeadteacher = false;
							this.modelUserInfos_Teacher.AsHeadteacherTime = new DateTime?(SqlDateTime.MinValue.Value);
							this.modelUserInfos_Teacher.IsSuperTeacher = false;
							this.modelUserInfos_Teacher.AsSuperTeacherTime = new DateTime?(SqlDateTime.MinValue.Value);
							this.modelUserInfos_Teacher.CurrentTeachingPeriod = "";
							this.modelUserInfos_Teacher.MainTeachingSubject = "";
							this.modelUserInfos_Teacher.OtherTeachingSubject = "";
							this.modelUserInfos_Teacher.JobTitleID = 0;
							this.modelUserInfos_Teacher.JobEmployTime = new DateTime?(SqlDateTime.MinValue.Value);
							this.modelUserInfos_Teacher.ComputerRank = "";
							this.modelUserInfos_Teacher.IsDelete = false;
							this.modelUserInfos_Teacher.LastEditDate = DateTime.Now;
							this.modelUserInfos_Teacher.PinJobTitleTime = new DateTime?(SqlDateTime.MinValue.Value);
							this.modelUserInfos_Teacher.PinJobTtileId = new int?(0);
							this.modelUserInfos_Teacher.JobTitleTime = new DateTime?(SqlDateTime.MinValue.Value);
							this.bllUserInfos_Teacher.Add(this.modelUserInfos_Teacher);
							this.modelTeacherDept.DeptId = new int?(this.modelDept.ID);
							this.modelTeacherDept.DeptPath = this.modelDept.DeptPath;
							this.modelTeacherDept.ID = Guid.NewGuid();
							this.modelTeacherDept.LastEditBy = new Guid(base.UserId);
							this.modelTeacherDept.LastEditDate = new DateTime?(DateTime.Now);
							this.modelTeacherDept.OrderId = 99;
							this.modelTeacherDept.SchoolColumnID = this.modelDept.ColumnId;
							this.modelTeacherDept.SchoolColumnPath = this.modelDept.Columnpath;
							this.modelTeacherDept.TeacherNo = this.modelUserInfos.UserNo;
							this.bllTeacherDept.Add(this.modelTeacherDept);
							this.Page.ClientScript.RegisterClientScriptBlock(this.Page.GetType(), "Close", "<script>CloseWindow('" + this.modelUserInfos.TName + "','true')</script>");
							return;
						}
						catch (Exception)
						{
							aspnet_Users.Delete(AdminCommonJC.ApplicationName, new Guid(membershipUser.ProviderUserKey.ToString()));
							this.bllUserInfos.DeleteByUserId(new Guid(membershipUser.ProviderUserKey.ToString()), base.Request.UserHostAddress);
							return;
						}
					}
					MessageBox.Show(this, "身份证已存在!");
					return;
				}
			}
			else
			{
				MessageBox.Show(this, "身份证非法！");
			}
		}

		// Token: 0x06000A12 RID: 2578 RVA: 0x000DDCC4 File Offset: 0x000DBEC4
		public List<object> GetList(DataTable table, string colId, string colName, string parentId, string curType)
		{
			List<object> result;
			try
			{
				int num = 0;
				List<object> list = new List<object>();
				foreach (object obj in table.Rows)
				{
					DataRow dataRow = (DataRow)obj;
					string empty = string.Empty;
					bool isParent = this.HasChild(dataRow[colId].ToString(), curType);
					var item = new
					{
						id = dataRow[colId],
						pId = dataRow["ParentId"],
						name = dataRow[colName],
						isParent = isParent,
						curType = curType,
						icon = "/admin/images/Dept.png"
					};
					list.Add(item);
					num++;
				}
				result = list;
			}
			catch (Exception)
			{
				throw;
			}
			return result;
		}

		// Token: 0x06000A13 RID: 2579 RVA: 0x000DDD8C File Offset: 0x000DBF8C
		private bool HasChild(string currentId, string curType)
		{
			int num = 0;
			if (curType == "Dept")
			{
				string strWhere = "ParentId=" + currentId;
				num = this.bllDepartment.GetRecordCount(strWhere);
			}
			return num > 0;
		}

		// Token: 0x06000A14 RID: 2580 RVA: 0x000DDDC8 File Offset: 0x000DBFC8
		private void GetModel()
		{
			string userName = this.GetUserName();
			this.modelUserInfos.TName = this.txt_name.Text;
			this.modelUserInfos.UserNo = userName;
			this.modelUserInfos.ColumnId = this.CountyId;
			this.modelUserInfos.ColumnPath = this.bllArea.GetModel(this.CountyId).ColumnPath;
			this.modelUserInfos.isOrg = "1";
			this.modelUserInfos.IsDeleted = false;
			this.modelUserInfos.UserStatus = new int?(0);
			this.modelUserInfos.LastEditBy = new Guid(base.UserId);
			this.modelUserInfos.LastEditDate = DateTime.Now;
		}

		// Token: 0x06000A15 RID: 2581 RVA: 0x000DDE84 File Offset: 0x000DC084
		private string GetUserName()
		{
			string result = string.Empty;
			string text = this.bllArea.GetModel(this.CountyId).UserName;
			DataSet list = this.bllUserInfos.GetList(1, "UserNo like '" + text + "%'", "UserNo DESC");
			if (list != null && list.Tables.Count > 0 && list.Tables[0].Rows.Count > 0)
			{
				text = list.Tables[0].Rows[0]["UserNo"].ToString();
				if (!string.IsNullOrEmpty(text))
				{
					result = (long.Parse(text) + 1L).ToString();
				}
			}
			else
			{
				result = (long.Parse(text) * 1000L + 1L).ToString();
			}
			return result;
		}

		// Token: 0x06000A16 RID: 2582 RVA: 0x000DDF58 File Offset: 0x000DC158
		private void SyncAddUserToOtherSystem(string deptName, YunEdu.Model.aspnet_Membership model)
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
				string url = this.siteApiUrl + (this.siteApiUrl.EndsWith("/") ? "" : "/") + "api/User.ashx?action=add&access_token=" + this.jcjs_access_token;
				Dictionary<string, object> dictionary = new Dictionary<string, object>();
				dictionary.Add("ColumnId", model.ColumnID);
				dictionary.Add("ColumnPath", model.ColumnPath);
				dictionary.Add("DeptName", deptName);
				dictionary.Add("CName", model.CName);
				dictionary.Add("MobilePhone", (!string.IsNullOrEmpty(model.MobilePhone)) ? DESEncrypt.Decrypt(model.MobilePhone) : "");
				dictionary.Add("Role", CodeTable.AdminRoleLevel.Teacher);
				try
				{
					ApiResult apiResult = CommonHttpUtility.HttpPost<ApiResult>(url, JsonConvert.SerializeObject(dictionary));
					if (apiResult.code == 0)
					{
						YunEdu.BLL.UserMapping userMapping = new YunEdu.BLL.UserMapping();
						userMapping.Add(new YunEdu.Model.UserMapping
						{
							UserId = model.UserId,
							MapUserId = apiResult.data,
							WebSiteID = this.siteId,
							CreateTime = new DateTime?(DateTime.Now)
						});
					}
				}
				catch (Exception)
				{
				}
			}
		}

		// Token: 0x04001418 RID: 5144
		private YunEdu.Model.BM_Areas modelareas = new YunEdu.Model.BM_Areas();

		// Token: 0x04001419 RID: 5145
		private YunEdu.BLL.BM_Areas bllArea = new YunEdu.BLL.BM_Areas();

		// Token: 0x0400141A RID: 5146
		private YunEdu.BLL.aspnet_Membership bll_membership = new YunEdu.BLL.aspnet_Membership();

		// Token: 0x0400141B RID: 5147
		private YunEdu.Model.aspnet_Membership model_membership = new YunEdu.Model.aspnet_Membership();

		// Token: 0x0400141C RID: 5148
		private YunEdu.BLL.JC_Department bllDepartment = new YunEdu.BLL.JC_Department();

		// Token: 0x0400141D RID: 5149
		private YunEdu.Model.JC_Department modelDept = new YunEdu.Model.JC_Department();

		// Token: 0x0400141E RID: 5150
		private YunEdu.BLL.UserInfos_Teacher bllUserInfos_Teacher = new YunEdu.BLL.UserInfos_Teacher();

		// Token: 0x0400141F RID: 5151
		private YunEdu.Model.UserInfos_Teacher modelUserInfos_Teacher = new YunEdu.Model.UserInfos_Teacher();

		// Token: 0x04001420 RID: 5152
		private YunEdu.BLL.JC_TeacherDept bllTeacherDept = new YunEdu.BLL.JC_TeacherDept();

		// Token: 0x04001421 RID: 5153
		private YunEdu.Model.JC_TeacherDept modelTeacherDept = new YunEdu.Model.JC_TeacherDept();

		// Token: 0x04001422 RID: 5154
		private YunEdu.BLL.OAuth_Config bll_oauth_config = new YunEdu.BLL.OAuth_Config();

		// Token: 0x04001423 RID: 5155
		private YunEdu.Model.OAuth_Config model_oauth_config;

		// Token: 0x04001424 RID: 5156
		private string siteApiUrl = string.Empty;

		// Token: 0x04001425 RID: 5157
		private string jcjs_access_token = string.Empty;

		// Token: 0x04001426 RID: 5158
		private int siteId;

		// Token: 0x04001427 RID: 5159
		private string _act = "";

		// Token: 0x04001428 RID: 5160
		public int CountyId;

		// Token: 0x04001429 RID: 5161
		private int ColumnId;

		// Token: 0x0400142A RID: 5162
		public string strNodes = "";

		// Token: 0x0400142B RID: 5163
		private YunEdu.BLL.UserInfos bllUserInfos = new YunEdu.BLL.UserInfos();

		// Token: 0x0400142C RID: 5164
		private YunEdu.Model.UserInfos modelUserInfos = new YunEdu.Model.UserInfos();

		// Token: 0x0400142D RID: 5165
		private YunEdu.BLL.aspnet_Membership bllMembership = new YunEdu.BLL.aspnet_Membership();

		// Token: 0x0400142E RID: 5166
		private YunEdu.Model.aspnet_Membership modelMembership = new YunEdu.Model.aspnet_Membership();

		// Token: 0x0400142F RID: 5167
		protected HtmlForm form1;

		// Token: 0x04001430 RID: 5168
		protected TextBox txt_name;

		// Token: 0x04001431 RID: 5169
		protected RequiredFieldValidator RequiredFieldValidator1;

		// Token: 0x04001432 RID: 5170
		protected HtmlTableRow Tr1;

		// Token: 0x04001433 RID: 5171
		protected TextBox txtIdCardNo;

		// Token: 0x04001434 RID: 5172
		protected RequiredFieldValidator RequiredFieldValidator2;

		// Token: 0x04001435 RID: 5173
		protected TextBox txt_address;

		// Token: 0x04001436 RID: 5174
		protected HtmlTableRow mobilePhone;

		// Token: 0x04001437 RID: 5175
		protected TextBox txt_telphone;

		// Token: 0x04001438 RID: 5176
		protected HtmlInputText DeptSel;

		// Token: 0x04001439 RID: 5177
		protected HiddenField hidDeptId;

		// Token: 0x0400143A RID: 5178
		protected TextBox txt_memo;

		// Token: 0x0400143B RID: 5179
		protected TextBox txtOrder;

		// Token: 0x0400143C RID: 5180
		protected HiddenField hid_parentId;

		// Token: 0x0400143D RID: 5181
		protected Button btn_save;
	}
}
