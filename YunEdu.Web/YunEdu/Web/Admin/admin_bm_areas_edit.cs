using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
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

namespace YunEdu.Web.Admin
{
	// Token: 0x020000A8 RID: 168
	public class admin_bm_areas_edit : AdminCommonJC
	{
		// Token: 0x0600040C RID: 1036 RVA: 0x00046F6C File Offset: 0x0004516C
		protected void Page_Load(object sender, EventArgs e)
		{
			if (!base.IsPostBack && base.Request.QueryString["id"] != null && base.Request.QueryString["type"] != null)
			{
				if (!this.CheckUserAuthority(base.Request.QueryString["id"]))
				{
					throw new Exception("您无权查看该信息！");
				}
				if (base.modelAreaUser.ColumnDepth == 1)
				{
					this.ddl_sheng.Enabled = false;
				}
				if (base.modelAreaUser.ColumnDepth == 2)
				{
					this.ddl_sheng.Enabled = false;
					this.ddl_shi.Enabled = false;
				}
				if (base.modelAreaUser.ColumnDepth == 3)
				{
					this.ddl_sheng.Enabled = false;
					this.ddl_shi.Enabled = false;
					this.ddl_xianqu.Enabled = false;
				}
				string cId = base.Request.QueryString["id"];
				string a;
				if ((a = base.Request.QueryString["type"]) != null)
				{
					if (a == "edit")
					{
						this.EditArea(cId);
						return;
					}
					if (a == "addschool")
					{
						this.AddSchool(cId);
						return;
					}
					if (!(a == "addjigou"))
					{
						return;
					}
					this.AddJiGou(cId);
				}
			}
		}

		// Token: 0x0600040D RID: 1037 RVA: 0x000470C0 File Offset: 0x000452C0
		private bool CheckUserAuthority(string id)
		{
			this.modelArea = this.bllArea.GetModel(int.Parse(id));
			return this.modelArea != null && this.modelArea.ColumnPath.Contains(base.modelAreaUser.ColumnPath);
		}

		// Token: 0x0600040E RID: 1038 RVA: 0x00047110 File Offset: 0x00045310
		private void AddJiGou(string cId)
		{
			this.panel_xzdm_xx.Visible = false;
			this.panel_xzdm_jg.Visible = true;
			this.modelArea = this.bllArea.GetModel(int.Parse(cId));
			this.GetDropDownList(this.modelArea);
			if (this.modelArea.ColumnDepth == 2)
			{
				this.ddl_xianqu.Visible = false;
				this.hidAid.Value = "addjigou";
			}
			else if (this.modelArea.ColumnDepth == 3)
			{
				this.ddl_xianqu.Visible = true;
				this.hidAid.Value = "addjigou";
			}
			else if (this.modelArea.ColumnDepth == 1)
			{
				this.ddl_xianqu.Visible = true;
				this.hidAid.Value = "addjigou";
			}
			this.ddl_shi.Enabled = false;
			this.ddl_xianqu.Enabled = false;
			this.txt_code.Enabled = false;
			this.txt_code.Text = this.modelArea.AreaId.Substring(0, 6) + "000000" + this.ddl_xzdm_jg.SelectedValue;
			this.hidDaima.Value = "0";
		}

		// Token: 0x0600040F RID: 1039 RVA: 0x00047240 File Offset: 0x00045440
		protected void ddl_xzdm_jg_SelectedIndexChanged(object sender, EventArgs e)
		{
			this.txt_code.Text = this.txt_code.Text.Substring(0, 12) + this.ddl_xzdm_jg.SelectedValue;
			if (this.ddl_xzdm_jg.SelectedValue == "05")
			{
				IList<YunEdu.Model.BM_Areas> modelList = this.bllArea.GetModelList("UserName='" + this.txt_code.Text + "'");
				if (modelList.Count != 0)
				{
					DataSet listByVW = GetRecordByPageOrder.GetListByVW("BM_Areas", 1, "UserName", "UserName like '" + this.txt_code.Text.Substring(0, 12) + "%'", "UserName DESC", null);
					this.txt_code.Text = (Convert.ToDouble(listByVW.Tables[0].Rows[0][0].ToString()) + 1.0).ToString();
					if (this.txt_code.Text.Substring(12, 2) == "06")
					{
						this.txt_code.Text = this.txt_code.Text.Substring(0, 12) + "50";
					}
				}
			}
		}

		// Token: 0x06000410 RID: 1040 RVA: 0x0004738C File Offset: 0x0004558C
		private void AddSchool(string cId)
		{
			this.panel_xzdm_jg.Visible = false;
			this.modelArea = this.bllArea.GetModel(int.Parse(cId));
			this._pId = this.modelArea.ColumnID.ToString();
			if (this.modelArea.ColumnDepth >= 4)
			{
				string strWhere = string.Format("ColumnPath like '{0}%'", this.modelArea.ColumnPath.Replace(this.modelArea.ColumnID.ToString(), ""));
				DataTable dataTable = this.bllArea.GetList(1, strWhere, "AreaId desc").Tables[0];
				this.txt_code.Text = (long.Parse(dataTable.Rows[0]["AreaId"].ToString()) + 1L).ToString();
			}
			else
			{
				DataTable dataTable2 = this.bllArea.GetList(1, "ColumnPath like '" + this.modelArea.ColumnPath + "|%'", "AreaId desc").Tables[0];
				if (dataTable2.Rows.Count != 0 && this.modelArea.ColumnDepth == 2)
				{
					this.txt_code.Text = (long.Parse(dataTable2.Rows[0]["AreaId"].ToString().Substring(0, 6)) + 1L).ToString() + "000000";
				}
				else if (dataTable2.Rows.Count != 0 && this.modelArea.ColumnDepth == 3)
				{
					this.txt_code.Text = (long.Parse(dataTable2.Rows[0]["AreaId"].ToString()) + 1L).ToString();
				}
				else
				{
					this.txt_code.Text = this.modelArea.AreaId.Substring(0, 6) + "000001";
				}
			}
			this.GetDropDownList(this.modelArea);
			this.ddl_xianqu.Visible = true;
			this.panel_xzdm_xx.Visible = true;
			this.hidAid.Value = "addXuexiao";
			this.ddl_shi.Enabled = false;
			this.ddl_xianqu.Enabled = false;
			this.txt_code.Enabled = false;
		}

		// Token: 0x06000411 RID: 1041 RVA: 0x00047758 File Offset: 0x00045958
		private void EditArea(string cId)
		{
			this.modelArea = this.bllArea.GetModel(int.Parse(cId));
			if (this.modelArea == null)
			{
				base.Response.Redirect("index.aspx");
				return;
			}
			this._editId = this.modelArea.ColumnID.ToString();
			this.ViewState["_areaName"] = this.modelArea.AreaName;
			this.hidAid.Value = this.modelArea.ColumnID.ToString();
			this.txt_name.Text = this.modelArea.AreaName;
			this.txt_code.Text = this.modelArea.AreaId.ToString();
			this.hidDaima.Value = this.modelArea.PropeCode.ToString();
			this.txt_parent_jg.Text = this.modelArea.HigherDepartments;
			this.txt_address.Text = this.modelArea.Address;
			this.txt_postcode.Text = this.modelArea.Postcode;
			this.txt_telphone.Text = this.modelArea.Phone;
			this.txt_memo.Text = this.modelArea.AreaComment;
			this.ddlIsSchool.SelectedValue = this.modelArea.IsSchool.ToString();
			this.chkIsDirectlyUnder.Checked = this.modelArea.IsDirectlyUnder;
			this.txt_code.Enabled = false;
			this.ddl_xzdm_jg.Enabled = false;
			this.GetDropDownList(this.modelArea);
			if (this.modelArea.AreaId.Length == 12 && this.modelArea.AreaId.Substring(6, 6).Equals("000000"))
			{
				this.ddl_xzdm_jg.Visible = false;
				this.panel_xzdm_jg.Visible = false;
			}
			else if (this.modelArea.AreaId.Length == 14 && this.modelArea.AreaId.Substring(6, 6).Equals("000000"))
			{
				this.ddl_xzdm_jg.Visible = true;
				int.Parse(this.modelArea.AreaId.Substring(12, 2));
				if (int.Parse(this.modelArea.AreaId.Substring(12, 2)) >= 50)
				{
					this.ddl_xzdm_jg.SelectedValue = "05";
				}
				else
				{
					this.ddl_xzdm_jg.SelectedValue = this.modelArea.AreaId.Substring(12, 2);
				}
			}
			else
			{
				this.ddl_xzdm_jg.Visible = false;
				this.panel_xzdm_jg.Visible = false;
			}
			if (this.modelArea.IsSchool.ToString().Equals("2"))
			{
				DataSet groupSchools = this.bllArea.GetGroupSchools(this.modelArea.ColumnID);
				if (groupSchools != null && groupSchools.Tables.Count > 0 && groupSchools.Tables[0].Rows.Count > 0)
				{
					Dictionary<string, object> dictionary = new Dictionary<string, object>();
					foreach (object obj in groupSchools.Tables[0].Rows)
					{
						DataRow dataRow = (DataRow)obj;
						dictionary.Add(dataRow["ColumnId"].ToString(), new
						{
							AreaName = dataRow["AreaName"],
							ColumnId = dataRow["ColumnId"],
							GroupId = ((dataRow["GroupId"] == null) ? "" : dataRow["GroupId"].ToString())
						});
					}
					this.hidInitGroupSchools.Value = JsonConvert.SerializeObject(dictionary);
				}
			}
			if (this.modelArea.IsSchool == 0)
			{
				this.trSchoolProp.Visible = false;
			}
			if (this.modelArea.PropeCode == 0)
			{
				this.panel_xzdm_xx.Visible = false;
			}
			if (this.modelArea.ColumnDepth == 4 || this.modelArea.ColumnDepth == 5)
			{
				this.ddl_xianqu.Visible = true;
				this._pId = this.modelArea.ParentID.ToString();
				return;
			}
			if (this.modelArea.ColumnDepth == 3)
			{
				this.ddl_xianqu.Visible = true;
				return;
			}
			if (this.modelArea.ColumnDepth == 2)
			{
				this.ddl_xianqu.Visible = false;
				return;
			}
			this.ddl_xianqu.Visible = true;
		}

		// Token: 0x06000412 RID: 1042 RVA: 0x00047C00 File Offset: 0x00045E00
		private void GetDropDownList(YunEdu.Model.BM_Areas modelareas)
		{
			if (modelareas.ParentID == 0)
			{
				this.panel_dqsx.Visible = false;
				return;
			}
			string[] array = modelareas.ColumnPath.Split(new char[]
			{
				'|'
			});
			this.ddl_sheng.DataSource = this.bllArea.GetList("ParentId=0" + this.nomalStr);
			this.ddl_sheng.DataTextField = "AreaName";
			this.ddl_sheng.DataValueField = "ColumnID";
			this.ddl_sheng.DataBind();
			this.ddl_shi.DataSource = this.bllArea.GetList("ParentId=" + array[0] + this.nomalStr);
			this.ddl_shi.DataTextField = "AreaName";
			this.ddl_shi.DataValueField = "ColumnID";
			this.ddl_shi.DataBind();
			this.ddl_xianqu.DataSource = this.bllArea.GetList("ParentId=" + array[1] + this.nomalStr);
			this.ddl_xianqu.DataTextField = "AreaName";
			this.ddl_xianqu.DataValueField = "ColumnID";
			this.ddl_xianqu.DataBind();
			this.ddl_shi.SelectedValue = array[1].ToString();
			if (modelareas.ColumnDepth == 3)
			{
				this.ddl_xianqu.SelectedValue = modelareas.ColumnID.ToString();
				return;
			}
			this.ddl_xianqu.SelectedValue = modelareas.ParentID.ToString();
		}

		// Token: 0x06000413 RID: 1043 RVA: 0x00047DA0 File Offset: 0x00045FA0
		private YunEdu.Model.BM_Areas SetModelQuery(YunEdu.Model.BM_Areas modelareas)
		{
			modelareas.AreaName = this.txt_name.Text;
			modelareas.AreaId = this.txt_code.Text;
			string type = "";
			string a;
			if ((a = this.hidDaima.Value.Substring(0, 1)) != null)
			{
				if (!(a == "1"))
				{
					if (!(a == "2") && !(a == "3"))
					{
						if (!(a == "6"))
						{
							if (a == "7")
							{
								type = "tsjy";
							}
						}
						else
						{
							type = "yey";
						}
					}
					else
					{
						type = "ptzx";
					}
				}
				else
				{
					type = "xx";
				}
			}
			modelareas = this.bllArea.GetPropeCode(type, this.hidDaima.Value, modelareas);
			modelareas.PropeCode = int.Parse(this.hidDaima.Value);
			modelareas.HigherDepartments = this.txt_parent_jg.Text;
			modelareas.Address = this.txt_address.Text;
			modelareas.Postcode = this.txt_postcode.Text;
			modelareas.Phone = this.txt_telphone.Text;
			modelareas.IsSchool = int.Parse(this.ddlIsSchool.SelectedValue);
			modelareas.IsDirectlyUnder = this.chkIsDirectlyUnder.Checked;
			modelareas.AreaComment = this.txt_memo.Text;
			return modelareas;
		}

		// Token: 0x06000414 RID: 1044 RVA: 0x00047EFC File Offset: 0x000460FC
		public bool CheckLabelDisplay(string role, string depth)
		{
			if (role.Equals("SchoolAdmin"))
			{
				if (depth != null)
				{
					if (depth == "1")
					{
						return false;
					}
					if (depth == "2")
					{
						return false;
					}
					if (depth == "3")
					{
						return false;
					}
				}
				return false;
			}
			if (role.Equals("CountyAdmin"))
			{
				if (depth != null)
				{
					if (depth == "1")
					{
						return false;
					}
					if (depth == "2")
					{
						return false;
					}
					if (depth == "3")
					{
						return false;
					}
				}
				return false;
			}
			if (role.Equals("CityAdmin"))
			{
				if (depth != null)
				{
					if (depth == "1")
					{
						return false;
					}
					if (depth == "2")
					{
						return false;
					}
					if (depth == "3")
					{
						return true;
					}
				}
				return false;
			}
			return !role.Equals("Teacher");
		}

		// Token: 0x06000415 RID: 1045 RVA: 0x00047FE4 File Offset: 0x000461E4
		private string GetUserRole()
		{
			string result = "";
			if (base.RoleLevel.Contains(6.ToString()))
			{
				result = "Teacher";
			}
			if (base.RoleLevel.Contains(4.ToString()))
			{
				result = "SchoolAdmin";
			}
			if (base.RoleLevel.Contains(3.ToString()))
			{
				result = "CountyAdmin";
			}
			if (base.RoleLevel.Contains(2.ToString()))
			{
				result = "CityAdmin";
			}
			if (base.RoleLevel.Contains(1.ToString()))
			{
				result = "ProvinceAdmin";
			}
			if (base.RoleLevel.Contains(0.ToString()))
			{
				result = "Administrator";
			}
			return result;
		}

		// Token: 0x06000416 RID: 1046 RVA: 0x000480A4 File Offset: 0x000462A4
		private void SyncAreaToOtherSystem(string action, YunEdu.Model.BM_Areas model)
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
				string url = string.Concat(new string[]
				{
					this.siteApiUrl,
					this.siteApiUrl.EndsWith("/") ? "" : "/",
					"api/Area.ashx?action=",
					action,
					"&access_token=",
					this.jcjs_access_token
				});
				Dictionary<string, object> dictionary = new Dictionary<string, object>();
				dictionary.Add("AreaName", model.AreaName);
				dictionary.Add("AreaCode", model.AreaCode);
				dictionary.Add("ColumnID", model.ColumnID.ToString());
				dictionary.Add("ColumnPath", model.ColumnPath);
				dictionary.Add("ColumnDepth", model.ColumnDepth.ToString());
				dictionary.Add("ColumnOrder", model.ColumnOrder.ToString());
				dictionary.Add("ParentID", model.ParentID.Value.ToString());
				if (model.IsSchool > 0)
				{
					YunEdu.Model.BM_Areas model2 = this.bllArea.GetModel(int.Parse(model.ColumnPath.Split(new char[]
					{
						'|'
					})[2]));
					dictionary["AreaCode"] = model2.AreaCode;
					dictionary.Add("IsSchool", model.IsSchool > 0);
					dictionary.Add("IsChild", this.bllArea.GetModel(model.ParentID.Value).IsSchool > 0);
					dictionary.Add("SchoolProperties", model.PropeCode.ToString().Substring(3, 1));
					string text = model.PropeCode.ToString().Substring(0, 1);
					string a;
					if ((a = text) != null)
					{
						if (!(a == "1"))
						{
							if (!(a == "2"))
							{
								if (!(a == "6"))
								{
									if (a == "7")
									{
										text = "99";
									}
								}
								else
								{
									text = "61";
								}
							}
							else
							{
								text = model.PropeCode.ToString().Substring(0, 2);
								string a2;
								if ((a2 = text) != null)
								{
									if (!(a2 == "22"))
									{
										if (!(a2 == "21"))
										{
											if (a2 == "24")
											{
												text = "51";
											}
										}
										else
										{
											text = "41";
										}
									}
									else
									{
										text = "31";
									}
								}
							}
						}
						else
						{
							text = "11";
						}
					}
					dictionary.Add("PropeCode", text);
				}
				try
				{
					ApiResult apiResult = CommonHttpUtility.HttpPost<ApiResult>(url, JsonConvert.SerializeObject(dictionary));
					if (action == "add" && apiResult.code == 0)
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

		// Token: 0x06000417 RID: 1047 RVA: 0x000484F0 File Offset: 0x000466F0
		protected void btn_save_Click(object sender, EventArgs e)
		{
			int columnID = 0;
			string text = "123456";
			YunEdu.BLL.aspnet_Membership aspnet_Membership = new YunEdu.BLL.aspnet_Membership();
			YunEdu.Model.aspnet_Membership aspnet_Membership2 = new YunEdu.Model.aspnet_Membership();
			YunEdu.BLL.aspnet_Users aspnet_Users = new YunEdu.BLL.aspnet_Users();
			if (this.hidAid.Value != "" && base.Request.QueryString["type"] == "edit")
			{
				this.modelArea = this.bllArea.GetModel(int.Parse(this.hidAid.Value));
				this.modelArea = this.SetModelQuery(this.modelArea);
				this.bllArea.Update(this.modelArea);
				if (this.modelArea.IsSchool > 0)
				{
					string[] groupSchools = this.hidGroupSchools.Value.Split(new char[]
					{
						','
					}, StringSplitOptions.RemoveEmptyEntries);
					this.bllArea.SetGroupSchool(this.modelArea.ColumnID, groupSchools);
				}
				MessageBox.ResponseScript(this, "ShowMessage(true,'修改成功！','/admin/jc_infos/JC_SchoolInfos_list.aspx?MenuId=" + base.Request.QueryString["MenuId"] + "')");
				return;
			}
			if (this.hidAid.Value == "addXuexiao" && base.Request.QueryString["type"] == "addschool")
			{
				if (this.hidDaima.Value == "0" || this.hidDaima.Value == "0000" || this.hidDaima.Value == null || this.hidDaima.Value == "")
				{
					MessageBox.Show(this, "性质代码有误");
					return;
				}
				YunEdu.Model.BM_Areas bm_Areas = new YunEdu.Model.BM_Areas();
				List<YunEdu.Model.BM_Areas> modelList = this.bllArea.GetModelList(string.Concat(new string[]
				{
					"AreaId='",
					this.txt_code.Text,
					"' or UserName='",
					this.txt_code.Text,
					"'"
				}));
				if (modelList != null && modelList.Count != 0)
				{
					bm_Areas = modelList[0];
					MessageBox.Show(this, "存在相同的设区市代码,该地区为:" + bm_Areas.AreaName);
					return;
				}
				this.modelArea = this.SetModelQuery(new YunEdu.Model.BM_Areas());
				string s = base.Request.QueryString["id"];
				YunEdu.Model.BM_Areas model = this.bllArea.GetModel(int.Parse(s));
				if (model.ColumnDepth >= 4)
				{
					this.modelArea.ParentID = new int?(model.ColumnID);
				}
				else
				{
					this.modelArea.ParentID = new int?(int.Parse(this.ddl_xianqu.SelectedValue));
				}
				this.modelArea.ColumnID = 0;
				this.modelArea.IsSub = new int?(0);
				this.modelArea.AreaPwd = text;
				this.modelArea.UserName = this.txt_code.Text + this.hidDaima.Value.Substring(0, 2);
				if (this.modelArea.SchoolPeriod == "" || this.modelArea.SchoolProperties == "" || this.modelArea.Location == "" || this.modelArea.SchoolPeriod == null || this.modelArea.SchoolProperties == null || this.modelArea.Location == null)
				{
					MessageBox.Show(this, "您输入的性质代码有误!");
					return;
				}
				try
				{
					MembershipUser membershipUser = Membership.CreateUser(this.modelArea.UserName, text);
					this.modelArea.UserId = (Guid)membershipUser.ProviderUserKey;
					columnID = this.bllArea.Add(this.modelArea);
					this.modelArea = this.bllArea.GetModel(columnID);
					aspnet_Membership2 = aspnet_Membership.GetModel((Guid)membershipUser.ProviderUserKey);
					aspnet_Membership2.ColumnID = this.modelArea.ColumnID;
					aspnet_Membership2.ColumnPath = this.modelArea.ColumnPath;
					aspnet_Membership2.DPassword = DESEncrypt.Encrypt(text, "t@oZh1#888~");
					aspnet_Membership2.CName = this.modelArea.AreaName;
					aspnet_Membership2.UserName = this.modelArea.UserName;
					aspnet_Membership.Update(aspnet_Membership2);
					if (this.modelArea.IsSchool.ToString() == "2" && !string.IsNullOrEmpty(this.hidGroupSchools.Value))
					{
						string[] array = this.hidGroupSchools.Value.Split(new char[]
						{
							','
						}, StringSplitOptions.RemoveEmptyEntries);
						if (array.Length > 0)
						{
							this.bllArea.SetGroupSchool(this.modelArea.ColumnID, array);
						}
					}
					MessageBox.ResponseScript(this, "ShowMessage(true,'添加成功！','/admin/jc_infos/JC_SchoolInfos_list.aspx?MenuId=" + base.Request.QueryString["MenuId"] + "')");
					return;
				}
				catch (Exception ex)
				{
					MessageBox.Show(this.Page, ex.Message);
					this.bllArea.Delete(columnID);
					aspnet_Users.Delete(AdminCommonJC.ApplicationName, this.modelArea.UserId);
					return;
				}
			}
			if (this.hidAid.Value == "addXian")
			{
				try
				{
					this.hidDaima.Value = "0000";
					this.modelArea = this.SetModelQuery(new YunEdu.Model.BM_Areas());
					this.modelArea.ParentID = new int?(int.Parse(this.ddl_shi.SelectedValue));
					this.modelArea.ColumnID = 0;
					this.modelArea.AreaPwd = text;
					this.modelArea.UserName = this.txt_code.Text;
					this.modelArea.SchoolPeriod = "";
					this.modelArea.SchoolProperties = "";
					this.modelArea.PropeCode = 0;
					this.modelArea.Location = "";
					MembershipUser membershipUser2 = Membership.CreateUser(this.modelArea.UserName.ToString(), this.modelArea.AreaPwd);
					this.modelArea.UserId = (Guid)membershipUser2.ProviderUserKey;
					Roles.AddUserToRole(membershipUser2.UserName.ToString(), "CountyAdmin");
					columnID = this.bllArea.Add(this.modelArea);
					this.modelArea = this.bllArea.GetModel(columnID);
					aspnet_Membership2 = aspnet_Membership.GetModel((Guid)membershipUser2.ProviderUserKey);
					aspnet_Membership2.ColumnID = this.modelArea.ColumnID;
					aspnet_Membership2.ColumnPath = this.modelArea.ColumnPath;
					aspnet_Membership2.DPassword = DESEncrypt.Encrypt(text, "t@oZh1#888~");
					aspnet_Membership2.CName = this.modelArea.AreaName;
					aspnet_Membership2.UserName = this.modelArea.UserName;
					aspnet_Membership.Update(aspnet_Membership2);
					MessageBox.ResponseScript(this, "ShowMessage(true,'添加成功！','/admin/jc_infos/JC_SchoolInfos_list.aspx?MenuId=" + base.Request.QueryString["MenuId"] + "')");
					return;
				}
				catch (Exception ex2)
				{
					MessageBox.Show(this.Page, ex2.Message);
					this.bllArea.Delete(columnID);
					aspnet_Users.Delete(AdminCommonJC.ApplicationName, this.modelArea.UserId);
					return;
				}
			}
			if (this.hidAid.Value == "addShi")
			{
				return;
			}
			if (this.hidAid.Value == "addjigou")
			{
				try
				{
					int count = this.bllArea.GetModelList(string.Concat(new string[]
					{
						"AreaId='",
						this.txt_code.Text,
						"' or UserName='",
						this.txt_code.Text,
						"'"
					})).Count;
					if (count > 0)
					{
						MessageBox.ShowAndRedirect(this, "已存在该机构信息，每个机构仅能添加一个，如有疑问，请与管理员联系", "index.aspx");
					}
					else
					{
						this.modelArea = this.SetModelQuery(new YunEdu.Model.BM_Areas());
						string text2 = DESEncrypt.Decrypt(base.Request.Cookies["RolesName"].Value);
						if (text2.Contains("CountyAdmin"))
						{
							this.modelArea.ParentID = new int?(int.Parse(this.ddl_xianqu.SelectedValue));
						}
						else if (text2.Contains("CityAdmin"))
						{
							this.modelArea.ParentID = new int?(int.Parse(this.ddl_xianqu.SelectedValue));
						}
						else if (text2.Contains("ProvinceAdmin"))
						{
							string s2 = GetRecordByPageOrder.GetListByVW("BM_Areas", 1, "ColumnID", "ColumnDepth=3", "ColumnOrder asc", null).Tables[0].Rows[0][0].ToString();
							this.modelArea.ParentID = new int?(int.Parse(s2));
						}
						this.modelArea.ColumnID = 0;
						this.modelArea.AreaPwd = text;
						this.modelArea.UserName = this.txt_code.Text;
						this.modelArea.SchoolPeriod = "";
						this.modelArea.SchoolProperties = "";
						this.modelArea.PropeCode = 0;
						this.modelArea.Location = "";
						MembershipUser membershipUser3 = Membership.CreateUser(this.modelArea.UserName.ToString(), this.modelArea.AreaPwd);
						Roles.AddUserToRole(membershipUser3.UserName.ToString(), "SchoolAdmin");
						this.modelArea.UserId = (Guid)membershipUser3.ProviderUserKey;
						columnID = this.bllArea.Add(this.modelArea);
						this.modelArea = this.bllArea.GetModel(columnID);
						aspnet_Membership2 = aspnet_Membership.GetModel((Guid)membershipUser3.ProviderUserKey);
						aspnet_Membership2.ColumnID = this.modelArea.ColumnID;
						aspnet_Membership2.ColumnPath = this.modelArea.ColumnPath;
						aspnet_Membership2.DPassword = DESEncrypt.Encrypt(text, "t@oZh1#888~");
						aspnet_Membership2.CName = this.modelArea.AreaName;
						aspnet_Membership2.UserName = this.modelArea.UserName;
						aspnet_Membership.Update(aspnet_Membership2);
						MessageBox.ResponseScript(this, "ShowMessage(true,'添加成功！如是民办学校，请到“地区学校管理”中设置单位的公办和民办属性！','/admin/jc_infos/JC_SchoolInfos_list.aspx?MenuId=" + base.Request.QueryString["MenuId"] + "')");
					}
				}
				catch (Exception ex3)
				{
					MessageBox.Show(this.Page, ex3.Message);
					this.bllArea.Delete(columnID);
					aspnet_Users.Delete(AdminCommonJC.ApplicationName, this.modelArea.UserId);
				}
			}
		}

		// Token: 0x06000418 RID: 1048 RVA: 0x00048FD8 File Offset: 0x000471D8
		protected void btn_zhuanyi_Click(object sender, EventArgs e)
		{
			this.modelArea = this.bllArea.GetModel(int.Parse(this.hidAid.Value));
			if (this.modelArea != null)
			{
				this.modelArea.AreaId = this.txt_code.Text;
				this.modelArea.AreaName = this.txt_name.Text;
				this.modelArea.ParentID = new int?(int.Parse(this.ddl_xianqu.SelectedValue));
				this.bllArea.UpdateColumn(this.modelArea);
				MessageBox.Show(this, "修改成功");
				return;
			}
			MessageBox.Show(this, "数据有误,请重新尝试");
		}

		// Token: 0x04000817 RID: 2071
		private YunEdu.BLL.BM_Areas bllArea = new YunEdu.BLL.BM_Areas();

		// Token: 0x04000818 RID: 2072
		private YunEdu.Model.BM_Areas modelArea = new YunEdu.Model.BM_Areas();

		// Token: 0x04000819 RID: 2073
		private YunEdu.BLL.OAuth_Config bll_oauth_config = new YunEdu.BLL.OAuth_Config();

		// Token: 0x0400081A RID: 2074
		private YunEdu.Model.OAuth_Config model_oauth_config;

		// Token: 0x0400081B RID: 2075
		private string siteApiUrl = string.Empty;

		// Token: 0x0400081C RID: 2076
		private string jcjs_access_token = string.Empty;

		// Token: 0x0400081D RID: 2077
		private int siteId;

		// Token: 0x0400081E RID: 2078
		public string nomalStr = " and IsDelete=0";

		// Token: 0x0400081F RID: 2079
		protected string _pId = "";

		// Token: 0x04000820 RID: 2080
		protected string _editId = "";

		// Token: 0x04000821 RID: 2081
		protected HtmlForm form1;

		// Token: 0x04000822 RID: 2082
		protected Panel panel_dqsx;

		// Token: 0x04000823 RID: 2083
		protected DropDownList ddl_sheng;

		// Token: 0x04000824 RID: 2084
		protected DropDownList ddl_shi;

		// Token: 0x04000825 RID: 2085
		protected DropDownList ddl_xianqu;

		// Token: 0x04000826 RID: 2086
		protected Button btn_zhuanyi;

		// Token: 0x04000827 RID: 2087
		protected TextBox txt_name;

		// Token: 0x04000828 RID: 2088
		protected RequiredFieldValidator RequiredFieldValidator1;

		// Token: 0x04000829 RID: 2089
		protected TextBox txt_code;

		// Token: 0x0400082A RID: 2090
		protected RequiredFieldValidator RequiredFieldValidator2;

		// Token: 0x0400082B RID: 2091
		protected Panel panel_xzdm_xx;

		// Token: 0x0400082C RID: 2092
		protected HiddenField hidDaima;

		// Token: 0x0400082D RID: 2093
		protected Panel panel_xzdm_jg;

		// Token: 0x0400082E RID: 2094
		protected DropDownList ddl_xzdm_jg;

		// Token: 0x0400082F RID: 2095
		protected TextBox txt_parent_jg;

		// Token: 0x04000830 RID: 2096
		protected TextBox txt_address;

		// Token: 0x04000831 RID: 2097
		protected TextBox txt_postcode;

		// Token: 0x04000832 RID: 2098
		protected TextBox txt_telphone;

		// Token: 0x04000833 RID: 2099
		protected TextBox txt_memo;

		// Token: 0x04000834 RID: 2100
		protected HtmlTableRow trSchoolProp;

		// Token: 0x04000835 RID: 2101
		protected DropDownList ddlIsSchool;

		// Token: 0x04000836 RID: 2102
		protected CheckBox chkIsDirectlyUnder;

		// Token: 0x04000837 RID: 2103
		protected HiddenField hidGroupSchools;

		// Token: 0x04000838 RID: 2104
		protected HiddenField hidInitGroupSchools;

		// Token: 0x04000839 RID: 2105
		protected HiddenField hidAid;

		// Token: 0x0400083A RID: 2106
		protected HiddenField hid_parentId;

		// Token: 0x0400083B RID: 2107
		protected Button btn_save;
	}
}
