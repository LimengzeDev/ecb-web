using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Text;
using System.Web;
using System.Web.Security;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using Newtonsoft.Json;
using Wuqi.Webdiyer;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Common;
using YunEdu.Common.DEncrypt;
using YunEdu.Model;
using YunEdu.Weixin.Utilities;

namespace YunEdu.Web.Admin.jc_infos
{
	// Token: 0x02000161 RID: 353
	public class JC_OrgManage_main : AdminCommonJC
	{
		// Token: 0x060009F0 RID: 2544 RVA: 0x000DA7E0 File Offset: 0x000D89E0
		protected void Page_Load(object sender, EventArgs e)
		{
			this._purl = base.Request.QueryString["purl"];
			this.deptId = base.Request.QueryString["deptId"];
			if (!string.IsNullOrEmpty(base.Request.QueryString["countyId"]))
			{
				this.CountyId = Convert.ToInt32(base.Request.QueryString["countyId"]);
				this.hidCounty.Value = this.CountyId.ToString();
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
			if (!base.IsPostBack)
			{
				if (this.Session["Message"] != null)
				{
					this.lblMessage.Text = this.Session["Message"].ToString();
					HttpContext.Current.Session.Remove("Message");
				}
				GetRecordByPageOrder.BindColumnList("bm_areas", "areaName,columnId", "areaName", "columnId", "ColumnDepth>=4 and columnpath like '" + base.modelAreaUser.ColumnPath + "|%'  and IsDelete=0", "customOrderId asc,ColumnOrder asc", this.ddlToAreaId, "", true, "请选择目标学校");
				this.BindData(this.deptId);
			}
		}

		// Token: 0x060009F1 RID: 2545 RVA: 0x000DA9A4 File Offset: 0x000D8BA4
		protected override void OnLoadComplete(EventArgs e)
		{
			base.InitControlAuthority(this);
		}

		// Token: 0x060009F2 RID: 2546 RVA: 0x000DA9B0 File Offset: 0x000D8BB0
		private void BindData(string deptId)
		{
			StringBuilder stringBuilder = new StringBuilder();
			if (!string.IsNullOrEmpty(deptId))
			{
				this.modelDept = this.bllDept.GetModel(Convert.ToInt32(deptId));
				stringBuilder.Append(string.Concat(new string[]
				{
					"a.IsOrg=1 and (b.DeptPath like '",
					this.modelDept.DeptPath,
					"|%' or b.DeptId=",
					deptId,
					")"
				}));
			}
			else
			{
				stringBuilder.Append(string.Format(" a.ColumnID= {0} and a.IsOrg=1", this.CountyId));
			}
			DataSet dataSource = new DataSet();
			this.AspNetPager1.PageSize = 10;
			this.AspNetPager1.RecordCount = GetRecordByPageOrder.GetCount("UserInfos a\r\n                                                               LEFT JOIN JC_TeacherDept b\r\n                                                                    ON  a.UserNo = b.TeacherNo\r\n                                                               LEFT JOIN JC_Department c\r\n                                                                    ON  b.DeptId = c.ID", stringBuilder.ToString(), null);
			dataSource = GetRecordByPageOrder.GetList(" UserInfos a\r\n                                                               LEFT JOIN JC_TeacherDept b\r\n                                                                    ON  a.UserNo = b.TeacherNo\r\n                                                               LEFT JOIN JC_Department c\r\n                                                                    ON  b.DeptId = c.ID", this.AspNetPager1.PageSize, this.AspNetPager1.CurrentPageIndex, "a.*,b.DeptId,b.OrderId,b.Id,c.DeptName", stringBuilder.ToString(), "ISNULL(b.OrderId,9999),b.OrderId", null);
			this.gvTeachers.DataSource = dataSource;
			this.gvTeachers.DataBind();
		}

		// Token: 0x060009F3 RID: 2547 RVA: 0x000DAAB8 File Offset: 0x000D8CB8
		protected void btnDel_Click(object sender, EventArgs e)
		{
			int num = 0;
			StringBuilder stringBuilder = new StringBuilder();
			StringBuilder stringBuilder2 = new StringBuilder();
			this.lblMessage.Text = "";
			List<Guid> list = new List<Guid>();
			foreach (object obj in this.gvTeachers.Rows)
			{
				GridViewRow gridViewRow = (GridViewRow)obj;
				CheckBox checkBox = (CheckBox)gridViewRow.FindControl("chkItem1");
				if (checkBox != null && checkBox.Checked)
				{
					num++;
					string g = this.gvTeachers.DataKeys[gridViewRow.RowIndex][0].ToString();
					string str = this.gvTeachers.DataKeys[gridViewRow.RowIndex][1].ToString();
					this.modelUserInfos = this.bllUserInfos.GetModelByUserId(new Guid(g));
					try
					{
						MembershipUser user = Membership.GetUser(this.modelUserInfos.UserID);
						if (user != null && !this.bllUsers.Delete(AdminCommonJC.ApplicationName, this.modelUserInfos.UserID))
						{
							stringBuilder.Append("<li>删除失败【" + this.modelUserInfos.TName + "】！</li>");
							continue;
						}
					}
					catch (Exception)
					{
						stringBuilder.Append("<li>删除失败【" + this.modelUserInfos.TName + "】！</li>");
						continue;
					}
					if (this.bllUsers.DeleteTeacher(this.modelUserInfos.UserID))
					{
						stringBuilder2.Append(str + ",");
						stringBuilder.Append("<li>成功删除【" + this.modelUserInfos.TName + "】！</li>");
						list.Add(this.modelUserInfos.UserID);
					}
				}
			}
			if (num == 0)
			{
				Type type = base.GetType();
				base.ClientScript.RegisterStartupScript(type, "No choose Error", "<script language=JavaScript>alert('请选择要操作的项目!');</script>");
				return;
			}
			int count = list.Count;
			this.lblMessage.Text = stringBuilder.ToString();
			this.BindData(this.deptId);
			stringBuilder2.Remove(stringBuilder2.Length - 1, 1);
			base.ClientScript.RegisterStartupScript(base.GetType(), "refresh", "<script language=JavaScript>refreshTree('" + stringBuilder2.ToString() + "');</script>");
		}

		// Token: 0x060009F4 RID: 2548 RVA: 0x000DAD54 File Offset: 0x000D8F54
		protected void AspNetPager1_PageChanged(object sender, EventArgs e)
		{
			this.BindData(this.deptId);
		}

		// Token: 0x060009F5 RID: 2549 RVA: 0x000DAD62 File Offset: 0x000D8F62
		protected void btnSearch_Click(object sender, EventArgs e)
		{
			this.BindData(this.deptId);
		}

		// Token: 0x060009F6 RID: 2550 RVA: 0x000DAD70 File Offset: 0x000D8F70
		protected void btnImportDept_Click(object sender, EventArgs e)
		{
			if (this.fupScore.FileName.Length == 0)
			{
				this.lblMessage.Text = "你没有选择导入的Excel文件！";
				return;
			}
			if (Path.GetExtension(this.fupScore.FileName) != ".xls" && Path.GetExtension(this.fupScore.FileName) != ".xlsx")
			{
				this.lblMessage.Text = "请选择Excel格式“*.xls,*.xlsx”的文件！";
				return;
			}
			UpLoad upLoad = new UpLoad();
			UpLoad.UploadFileInfo fileInfo = upLoad.UpLoadFileTemp(this.fupScore, base.modelAreaUser.ColumnPath, base.UserName, CodeTable.FileType.files);
			HttpContext.Current.Session["Message"] = this.ImportDept(fileInfo);
			this.Page.ClientScript.RegisterStartupScript(base.GetType(), "a01", "<script>reloadTree();</script>");
		}

		// Token: 0x060009F7 RID: 2551 RVA: 0x000DAE4C File Offset: 0x000D904C
		protected void btnDownloadDept_Click(object sender, EventArgs e)
		{
			string text = base.Server.MapPath("/Admin/jc_infos/templates/职能部门模板.xls");
			if (!File.Exists(text))
			{
				MessageBox.Show(this, "模板不存在，请联系管理员！");
				return;
			}
			base.Response.Clear();
			base.Response.ContentType = "application/x-zip-compressed";
			base.Response.AddHeader("Content-Disposition", "attachment;filename=" + HttpUtility.UrlEncode("职能部门模板.xls", Encoding.UTF8));
			base.Response.TransmitFile(text);
		}

		// Token: 0x060009F8 RID: 2552 RVA: 0x000DAED0 File Offset: 0x000D90D0
		private string ImportDept(UpLoad.UploadFileInfo _fileInfo)
		{
			StringBuilder stringBuilder = new StringBuilder();
			this.iSum = 0;
			int num = 0;
			DataTable excelData = DataToExcel.getExcelData(_fileInfo.AbsolutePath, out num);
			int num2 = num;
			if (num2 != 1)
			{
				if (num2 == 11)
				{
					stringBuilder.Append("<li>文件:" + _fileInfo.FileName + "没有数据!</li>");
				}
			}
			else
			{
				stringBuilder.Append("<li>文件:" + _fileInfo.FileName + "第一个表格不为Sheet1!</li>");
			}
			if (!string.IsNullOrEmpty(stringBuilder.ToString()))
			{
				return stringBuilder.ToString();
			}
			if (!excelData.Columns.Contains(this.strDeptName) || !excelData.Columns.Contains(this.strSortId) || !excelData.Columns.Contains(this.strParent) || !excelData.Columns.Contains(this.strDeptDesc) || !excelData.Columns.Contains(this.strDeptPhone))
			{
				stringBuilder.Append("<li>文件:" + _fileInfo.FileName + " 格式不正确!</li>");
				return stringBuilder.ToString();
			}
			if (num == 0)
			{
				new List<YunEdu.Model.JC_Department>();
				DataTable dataTable = this.bllArea.GetList("ColumnId=" + this.CountyId).Tables[0];
				if (dataTable.Rows.Count == 0 || dataTable.Rows[0]["ColumnPath"] == null)
				{
					return stringBuilder.ToString();
				}
				this.strColumnPath = dataTable.Rows[0]["ColumnPath"].ToString();
				this.ImportDeptData(excelData);
				stringBuilder.Append("<li>共计有:" + this.iSum + "条导入成功！</li>");
				if (excelData.Rows.Count != 0)
				{
					stringBuilder.Append("<li>共计有:" + excelData.Rows.Count + "条导入失败！</li>");
				}
			}
			return stringBuilder.ToString();
		}

		// Token: 0x060009F9 RID: 2553 RVA: 0x000DB0C0 File Offset: 0x000D92C0
		private void ImportDeptData(DataTable dt)
		{
			int count = dt.Rows.Count;
			for (int i = 0; i < dt.Rows.Count; i++)
			{
				if (dt.Rows[i][this.strParent].ToString() == string.Empty)
				{
					this.modeDept.DeptName = dt.Rows[i][this.strDeptName].ToString();
					this.modeDept.DeptDesc = dt.Rows[i][this.strDeptDesc].ToString();
					this.modeDept.DeptPhone = dt.Rows[i][this.strDeptPhone].ToString();
					this.modeDept.ParentId = new int?(0);
					this.modeDept.ColumnId = new int?(this.CountyId);
					this.modeDept.Columnpath = this.strColumnPath;
					this.modeDept.ChildsNum = new int?(0);
					if (this.bllDept.Add(this.modeDept))
					{
						this.iSum++;
						dt.Rows.RemoveAt(i);
						i--;
					}
				}
				else
				{
					DataTable dataTable = this.bllDept.GetList(string.Format("DeptName='{0}' and ColumnId={1}", dt.Rows[i][this.strParent].ToString(), this.CountyId)).Tables[0];
					if (dataTable.Rows.Count != 0)
					{
						this.modeDept.DeptName = dt.Rows[i][this.strDeptName].ToString();
						this.modeDept.DeptDesc = dt.Rows[i][this.strDeptDesc].ToString();
						this.modeDept.DeptPhone = dt.Rows[i][this.strDeptPhone].ToString();
						this.modeDept.ParentId = new int?(Convert.ToInt32(dataTable.Rows[0]["ID"]));
						this.modeDept.ColumnId = new int?(this.CountyId);
						this.modeDept.Columnpath = this.strColumnPath;
						if (this.bllDept.Add(this.modeDept))
						{
							this.iSum++;
							dt.Rows.RemoveAt(i);
							i--;
						}
					}
				}
			}
			if (count == dt.Rows.Count)
			{
				return;
			}
			this.ImportDeptData(dt);
		}

		// Token: 0x060009FA RID: 2554 RVA: 0x000DB380 File Offset: 0x000D9580
		private void SyncAddDeptToOtherSystem(YunEdu.Model.JC_Department model)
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
				string url = this.siteApiUrl + (this.siteApiUrl.EndsWith("/") ? "" : "/") + "api/Dept.ashx?action=add&access_token=" + this.jcjs_access_token;
				Dictionary<string, object> dictionary = new Dictionary<string, object>();
				dictionary.Add("DeptName", model.DeptName);
				dictionary.Add("ParentName", (model.ParentId.Value == 0) ? "0" : this.bllDept.GetModel(model.ParentId.Value).DeptName);
				dictionary.Add("ColumnId", model.ColumnId);
				dictionary.Add("Columnpath", model.Columnpath);
				dictionary.Add("DeptPhone", model.DeptPhone);
				dictionary.Add("DeptDesc", model.DeptDesc);
				dictionary.Add("OrderId", model.OrderId);
				try
				{
					CommonHttpUtility.HttpPost<string>(url, JsonConvert.SerializeObject(dictionary));
				}
				catch (Exception)
				{
				}
			}
		}

		// Token: 0x060009FB RID: 2555 RVA: 0x000DB590 File Offset: 0x000D9790
		protected void btnDownloadTeacher_Click(object sender, EventArgs e)
		{
			string text = base.Server.MapPath("/Admin/jc_infos/templates/局机关人员模板.xls");
			if (!File.Exists(text))
			{
				MessageBox.Show(this, "模板不存在，请联系管理员！");
				return;
			}
			base.Response.Clear();
			base.Response.ContentType = "application/x-zip-compressed";
			base.Response.AddHeader("Content-Disposition", "attachment;filename=" + HttpUtility.UrlEncode("局机关人员模板.xls", Encoding.UTF8));
			base.Response.TransmitFile(text);
		}

		// Token: 0x060009FC RID: 2556 RVA: 0x000DB614 File Offset: 0x000D9814
		protected void btnImportTeacher_Click(object sender, EventArgs e)
		{
			if (this.fupScore.FileName.Length == 0)
			{
				this.lblMessage.Text = "你没有选择导入的Excel文件！";
				return;
			}
			if (Path.GetExtension(this.fupScore.FileName) != ".xls" && Path.GetExtension(this.fupScore.FileName) != ".xlsx")
			{
				this.lblMessage.Text = "请选择Excel格式“*.xls,*.xlsx”的文件！";
				return;
			}
			UpLoad upLoad = new UpLoad();
			UpLoad.UploadFileInfo fileInfo = upLoad.UpLoadFileTemp(this.fupScore, base.modelAreaUser.ColumnPath, base.UserName, CodeTable.FileType.files);
			this.Session["Message"] = this.ImportTeacher(fileInfo);
			this.Page.ClientScript.RegisterStartupScript(base.GetType(), "a01", "<script>reloadTree();</script>");
		}

		// Token: 0x060009FD RID: 2557 RVA: 0x000DB6EC File Offset: 0x000D98EC
		private string GetUserName()
		{
			string result = string.Empty;
			string text = string.Empty;
			DataSet list = this.bllUserInfos.GetList("ColumnID=" + this.CountyId + "and IsOrg=1");
			if (list != null && list.Tables.Count > 0 && list.Tables[0].Rows.Count > 0)
			{
				DataView defaultView = list.Tables[0].DefaultView;
				defaultView.Sort = "UserNo DESC";
				text = defaultView.ToTable().Rows[0]["UserNo"].ToString();
				if (!string.IsNullOrEmpty(text))
				{
					result = (long.Parse(text) + 1L).ToString();
				}
			}
			else
			{
				text = this.bllArea.GetModel(this.CountyId).UserName;
				result = (long.Parse(text) * 1000L + 1L).ToString();
			}
			return result;
		}

		// Token: 0x060009FE RID: 2558 RVA: 0x000DB7E8 File Offset: 0x000D99E8
		private string ImportTeacher(UpLoad.UploadFileInfo _fileInfo)
		{
			StringBuilder stringBuilder = new StringBuilder();
			int num = 0;
			this.iSum = 0;
			DataTable excelData = DataToExcel.getExcelData(_fileInfo.AbsolutePath, out num);
			int num2 = num;
			if (num2 != 1)
			{
				if (num2 == 11)
				{
					stringBuilder.Append("<li>文件:" + _fileInfo.FileName + "没有数据!</li>");
				}
			}
			else
			{
				stringBuilder.Append("<li>文件:" + _fileInfo.FileName + "第一个表格不为Sheet1!</li>");
			}
			if (!string.IsNullOrEmpty(stringBuilder.ToString()))
			{
				return stringBuilder.ToString();
			}
			if (!excelData.Columns.Contains(this.strOrgName) || !excelData.Columns.Contains(this.strDept) || !excelData.Columns.Contains(this._colTelPhone) || !excelData.Columns.Contains(this._colIdCardNo))
			{
				stringBuilder.Append("<li>文件:" + _fileInfo.FileName + " 格式不正确!</li>");
				return stringBuilder.ToString();
			}
			if (num == 0)
			{
				string str = "ColumnId=" + this.CountyId;
				List<string> list = new List<string>();
				new List<YunEdu.Model.UserInfos>();
				foreach (object obj in excelData.Rows)
				{
					DataRow dataRow = (DataRow)obj;
					string text = dataRow[this._colIdCardNo].ToString().ToUpper();
					if (!string.IsNullOrEmpty(text) && PageValidate.CheckIDCard(text))
					{
						if (dataRow[this.strOrgName].ToString() != string.Empty && dataRow[this.strDept].ToString() != string.Empty)
						{
							if (this.bllDept.GetList(str + string.Format(" and DeptName='{0}'", dataRow[this.strDept])).Tables[0].Rows.Count > 0)
							{
								this.modeDept = this.bllDept.GetModelList(str + string.Format(" and DeptName='{0}'", dataRow[this.strDept]))[0];
								if (dataRow[this._colTelPhone].ToString() != "")
								{
									this.modelUserInfos = this.bllUserInfos.GetModelByNewCardId(text);
									if (this.modelUserInfos != null && this.modelUserInfos.isOrg == "1")
									{
										this.modelUserInfos.MobilePhone = DESEncrypt.Encrypt(dataRow[this._colTelPhone].ToString());
										this.bllUserInfos.Update(this.modelUserInfos);
										continue;
									}
								}
								if (this.bllMembership.GetRecordCount("IDCardNo='" + text + "'") > 0)
								{
									stringBuilder.Append(string.Format("<li>身份证号:{0}已存在!</li>", text));
									continue;
								}
								this.modelUserInfos = new YunEdu.Model.UserInfos();
								this.GetModel(dataRow[this.strOrgName].ToString());
								this.modelUserInfos.MobilePhone = DESEncrypt.Encrypt(dataRow[this._colTelPhone].ToString());
								this.modelUserInfos.IdCard = DESEncrypt.Encrypt(dataRow[this._colIdCardNo].ToString());
								this.modelUserInfos.NewCardId = dataRow[this._colIdCardNo].ToString();
								MembershipUser membershipUser = Membership.GetUser(this.modelUserInfos.UserNo);
								if (membershipUser != null)
								{
									this.bllUsers.Delete(AdminCommonJC.ApplicationName, new Guid(membershipUser.ProviderUserKey.ToString()));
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
									this.modelUserInfos_Teacher.GetZGZTime = null;
									this.modelUserInfos_Teacher.ZGZNo = "";
									this.modelUserInfos_Teacher.IsHeadteacher = false;
									this.modelUserInfos_Teacher.AsHeadteacherTime = null;
									this.modelUserInfos_Teacher.IsSuperTeacher = false;
									this.modelUserInfos_Teacher.AsSuperTeacherTime = null;
									this.modelUserInfos_Teacher.CurrentTeachingPeriod = "";
									this.modelUserInfos_Teacher.MainTeachingSubject = "";
									this.modelUserInfos_Teacher.OtherTeachingSubject = "";
									this.modelUserInfos_Teacher.JobTitleID = 0;
									this.modelUserInfos_Teacher.JobEmployTime = null;
									this.modelUserInfos_Teacher.ComputerRank = "";
									this.modelUserInfos_Teacher.IsDelete = false;
									this.modelUserInfos_Teacher.LastEditDate = DateTime.Now;
									this.modelUserInfos_Teacher.PinJobTitleTime = null;
									this.modelUserInfos_Teacher.PinJobTtileId = new int?(0);
									this.modelUserInfos_Teacher.JobTitleTime = null;
									this.bllUserInfos_Teacher.Add(this.modelUserInfos_Teacher);
									this.modelTeacherDept.DeptId = new int?(this.modeDept.ID);
									this.modelTeacherDept.DeptPath = this.modeDept.Columnpath;
									this.modelTeacherDept.ID = Guid.NewGuid();
									this.modelTeacherDept.LastEditBy = new Guid(base.UserId);
									this.modelTeacherDept.LastEditDate = new DateTime?(DateTime.Now);
									this.modelTeacherDept.OrderId = 99;
									this.modelTeacherDept.SchoolColumnID = new int?(this.modelUserInfos.ColumnId);
									this.modelTeacherDept.SchoolColumnPath = this.modelUserInfos.ColumnPath;
									this.modelTeacherDept.TeacherNo = this.modelUserInfos.UserNo;
									this.bllTeacherDept.Add(this.modelTeacherDept);
									this.iSum++;
									continue;
								}
								catch (Exception)
								{
									this.bllUsers.Delete(AdminCommonJC.ApplicationName, new Guid(membershipUser.ProviderUserKey.ToString()));
									this.bllUserInfos.DeleteByUserId(new Guid(membershipUser.ProviderUserKey.ToString()), base.Request.UserHostAddress);
									continue;
								}
							}
							if (!list.Contains(dataRow[this.strDept].ToString()))
							{
								list.Add(dataRow[this.strDept].ToString());
								stringBuilder.Append(string.Format("<li>部门名:{0}不存在!</li>", dataRow[this.strDept]));
							}
						}
					}
					else
					{
						stringBuilder.Append(string.Format("<li>身份证号:{0}非法</li>", text));
					}
				}
				this.hidSum.Value = this.iSum.ToString();
			}
			stringBuilder.Append("<li>导入成功:" + this.iSum + "条数据!</li>");
			return stringBuilder.ToString();
		}

		// Token: 0x060009FF RID: 2559 RVA: 0x000DC050 File Offset: 0x000DA250
		private void GetModel(string AreaName)
		{
			string userName = this.GetUserName();
			this.modelUserInfos.TName = AreaName;
			this.modelUserInfos.UserNo = userName;
			this.modelUserInfos.ColumnId = this.CountyId;
			this.modelUserInfos.ColumnPath = this.bllArea.GetModel(this.CountyId).ColumnPath;
			this.modelUserInfos.isOrg = "1";
			this.modelUserInfos.IsDeleted = false;
			this.modelUserInfos.UserStatus = new int?(0);
			this.modelUserInfos.LastEditBy = new Guid(base.UserId);
			this.modelUserInfos.LastEditDate = DateTime.Now;
		}

		// Token: 0x06000A00 RID: 2560 RVA: 0x000DC104 File Offset: 0x000DA304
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

		// Token: 0x06000A01 RID: 2561 RVA: 0x000DC348 File Offset: 0x000DA548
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

		// Token: 0x06000A02 RID: 2562 RVA: 0x000DC568 File Offset: 0x000DA768
		private void SyncDeleteUserToOtherSystem(List<Guid> idList)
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
				string url = this.siteApiUrl + (this.siteApiUrl.EndsWith("/") ? "" : "/") + "api/User.ashx?action=delete&access_token=" + this.jcjs_access_token;
				YunEdu.BLL.UserMapping userMapping = new YunEdu.BLL.UserMapping();
				List<string> list2 = new List<string>();
				foreach (Guid userId in idList)
				{
					YunEdu.Model.UserMapping modelByUserId = userMapping.GetModelByUserId(userId, this.siteId);
					if (modelByUserId != null)
					{
						list2.Add(modelByUserId.MapUserId);
						userMapping.Delete(this.siteId, modelByUserId.UserId);
					}
				}
				if (list2.Count > 0)
				{
					try
					{
						CommonHttpUtility.HttpPost<ApiResult>(url, JsonConvert.SerializeObject(list2));
					}
					catch (Exception)
					{
					}
				}
			}
		}

		// Token: 0x06000A03 RID: 2563 RVA: 0x000DC74C File Offset: 0x000DA94C
		protected void gvTeachers_RowDataBound(object sender, GridViewRowEventArgs e)
		{
			if (e.Row.RowType == DataControlRowType.DataRow)
			{
				DataRowView dataRowView = (DataRowView)e.Row.DataItem;
				Image image = (Image)e.Row.FindControl("imgUserPhoto");
				Label label = (Label)e.Row.FindControl("lblMobilePhone");
				LinkButton linkButton = (LinkButton)e.Row.FindControl("lbEditOrg");
				if (linkButton != null)
				{
					linkButton.Attributes.Add("onclick", string.Concat(new string[]
					{
						"EditOrg(\"",
						dataRowView["UserID"].ToString(),
						"\",\"",
						dataRowView["DeptId"].ToString(),
						"\")"
					}));
				}
				try
				{
					label.Text = DESEncrypt.Decrypt(dataRowView["MobilePhone"].ToString());
				}
				catch (Exception)
				{
					GetRecordByPageOrder.ExeSql(string.Concat(new string[]
					{
						"update userinfos set MobilePhone='",
						DESEncrypt.Encrypt(dataRowView["MobilePhone"].ToString()),
						"' where userid='",
						dataRowView["userid"].ToString(),
						"'"
					}), null);
					label.Text = dataRowView["MobilePhone"].ToString();
				}
			}
		}

		// Token: 0x06000A04 RID: 2564 RVA: 0x000DC8C0 File Offset: 0x000DAAC0
		protected void gvTeachers_RowEditing(object sender, GridViewEditEventArgs e)
		{
			this.gvTeachers.EditIndex = e.NewEditIndex;
			this.BindData(this.deptId);
		}

		// Token: 0x06000A05 RID: 2565 RVA: 0x000DC8E0 File Offset: 0x000DAAE0
		protected void gvTeachers_RowUpdating(object sender, GridViewUpdateEventArgs e)
		{
			string g = this.gvTeachers.DataKeys[e.RowIndex].Values[2].ToString();
			this.modelTeacherDept = this.bllTeacherDept.GetModel(new Guid(g));
			int orderId = 0;
			if (this.modelTeacherDept != null && int.TryParse(((TextBox)this.gvTeachers.Rows[e.RowIndex].FindControl("txtOrder")).Text, out orderId))
			{
				this.modelTeacherDept.OrderId = orderId;
				this.bllTeacherDept.Update(this.modelTeacherDept);
			}
			this.gvTeachers.EditIndex = -1;
			this.BindData(this.deptId);
		}

		// Token: 0x06000A06 RID: 2566 RVA: 0x000DC99E File Offset: 0x000DAB9E
		protected void gvTeachers_RowCancelingEdit(object sender, GridViewCancelEditEventArgs e)
		{
			this.gvTeachers.EditIndex = -1;
			this.BindData(this.deptId);
		}

		// Token: 0x06000A07 RID: 2567 RVA: 0x000DC9B8 File Offset: 0x000DABB8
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

		// Token: 0x06000A08 RID: 2568 RVA: 0x000DCA80 File Offset: 0x000DAC80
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

		// Token: 0x06000A09 RID: 2569 RVA: 0x000DCABC File Offset: 0x000DACBC
		protected void btnDeptChange_Click(object sender, EventArgs e)
		{
			int id;
			if (!int.TryParse(this.hidDeptId.Value, out id))
			{
				this.lblMessage.Text = "请选择部门";
				return;
			}
			int num = 0;
			new StringBuilder();
			foreach (object obj in this.gvTeachers.Rows)
			{
				GridViewRow gridViewRow = (GridViewRow)obj;
				CheckBox checkBox = (CheckBox)gridViewRow.FindControl("chkItem1");
				if (checkBox != null && checkBox.Checked)
				{
					num++;
					string text = this.gvTeachers.DataKeys[gridViewRow.RowIndex].Values[2].ToString();
					Guid empty = Guid.Empty;
					if (Guid.TryParse(text, out empty))
					{
						this.modelTeacherDept = this.bllTeacherDept.GetModel(new Guid(text));
						this.modelDept = this.bllDepartment.GetModel(id);
						if (this.modelTeacherDept != null)
						{
							this.modelTeacherDept.DeptId = new int?(this.modelDept.ID);
							this.modelTeacherDept.DeptPath = this.modelDept.DeptPath;
							this.bllTeacherDept.Update(this.modelTeacherDept);
						}
					}
					else
					{
						this.modelDept = this.bllDepartment.GetModel(id);
						this.modelTeacherDept.DeptId = new int?(this.modelDept.ID);
						this.modelTeacherDept.DeptPath = this.modelDept.Columnpath;
						this.modelTeacherDept.ID = Guid.NewGuid();
						this.modelTeacherDept.LastEditBy = new Guid(base.UserId);
						this.modelTeacherDept.LastEditDate = new DateTime?(DateTime.Now);
						this.modelTeacherDept.OrderId = 99;
						this.modelTeacherDept.SchoolColumnID = this.modelDept.ColumnId;
						this.modelTeacherDept.SchoolColumnPath = this.modelDept.Columnpath;
						this.modelTeacherDept.TeacherNo = this.modelUserInfos.UserNo;
						this.bllTeacherDept.Add(this.modelTeacherDept);
					}
				}
			}
			if (num == 0)
			{
				Type type = base.GetType();
				base.ClientScript.RegisterStartupScript(type, "No choose Error", "<script language=JavaScript>alert('请选择要操作的项目!');</script>");
				return;
			}
			this.lblMessage.Text = "调动成功";
			this.BindData(this.deptId);
		}

		// Token: 0x06000A0A RID: 2570 RVA: 0x000DCD54 File Offset: 0x000DAF54
		protected void btnChangeTeacher_Click(object sender, EventArgs e)
		{
			int num = 0;
			if (!(this.ddlToAreaId.SelectedValue != "") || !int.TryParse(this.ddlToAreaId.SelectedValue, out num))
			{
				this.lblMessage.Text = "请选择学校";
				return;
			}
			this.modelArea = this.bllArea.GetModel(num);
			if (this.modelArea == null)
			{
				this.lblMessage.Text = "选择学校有误";
				return;
			}
			int num2 = 0;
			new StringBuilder();
			foreach (object obj in this.gvTeachers.Rows)
			{
				GridViewRow gridViewRow = (GridViewRow)obj;
				CheckBox checkBox = (CheckBox)gridViewRow.FindControl("chkItem1");
				if (checkBox != null && checkBox.Checked)
				{
					num2++;
					string g = this.gvTeachers.DataKeys[gridViewRow.RowIndex][0].ToString();
					string g2 = this.gvTeachers.DataKeys[gridViewRow.RowIndex].Values[2].ToString();
					this.bllTeacherDept.Delete(new Guid(g2));
					this.modelUserInfos = this.bllUserInfos.GetModelByUserId(new Guid(g));
					if (this.modelUserInfos != null)
					{
						this.modelUserInfos.ColumnId = this.modelArea.ColumnID;
						this.modelUserInfos.ColumnPath = this.modelArea.ColumnPath;
						this.modelUserInfos.isOrg = "0";
						this.bllUserInfos.Update(this.modelUserInfos);
					}
					YunEdu.BLL.aspnet_UsersInRoles aspnet_UsersInRoles = new YunEdu.BLL.aspnet_UsersInRoles();
					YunEdu.BLL.aspnet_Roles aspnet_Roles = new YunEdu.BLL.aspnet_Roles();
					aspnet_UsersInRoles.DeleteSchoolRoles(this.modelUserInfos.UserID, this.CountyId);
					YunEdu.Model.aspnet_Roles model = aspnet_Roles.GetModel(AdminCommonJC.ApplicationId, "Teacher", num);
					if (model == null)
					{
						this.lblMessage.Text = "<li>当前导入学校教师角色不存在，请创建后再导入调动人员！</li>";
						return;
					}
					aspnet_UsersInRoles.Add(new YunEdu.Model.aspnet_UsersInRoles
					{
						RoleId = model.RoleId,
						UserId = this.modelUserInfos.UserID,
						ColumnID = model.ColumnID,
						ColumnDepth = model.ColumnDepth,
						ColumnPath = model.ColumnPath
					});
					this.modelMembership = this.bllMembership.GetModel(this.modelUserInfos.UserID);
					this.modelMembership.ColumnID = this.modelUserInfos.ColumnId;
					this.modelMembership.ColumnPath = this.modelUserInfos.ColumnPath;
					this.modelMembership.IDCardNo = this.modelUserInfos.NewCardId;
					this.modelMembership.CName = this.modelUserInfos.TName;
					this.modelMembership.MobilePhone = this.modelUserInfos.Telephone;
					this.modelMembership.TeacherNo = this.modelUserInfos.UserNo;
					this.bllMembership.Update(this.modelMembership);
				}
			}
			if (num2 != 0)
			{
				this.lblMessage.Text = "调动成功";
				this.BindData(this.deptId);
				return;
			}
			Type type = base.GetType();
			base.ClientScript.RegisterStartupScript(type, "No choose Error", "<script language=JavaScript>alert('请选择要操作的项目!');</script>");
		}

		// Token: 0x06000A0B RID: 2571 RVA: 0x000DD0C8 File Offset: 0x000DB2C8
		protected void btnResetAll_Click(object sender, EventArgs e)
		{
			StringBuilder stringBuilder = new StringBuilder();
			int num = 0;
			foreach (object obj in this.gvTeachers.Rows)
			{
				GridViewRow gridViewRow = (GridViewRow)obj;
				CheckBox checkBox = (CheckBox)gridViewRow.FindControl("chkItem1");
				if (checkBox != null && checkBox.Checked)
				{
					num++;
					this.modelUserInfos = this.bllUserInfos.GetModelByUserId(new Guid(this.gvTeachers.DataKeys[gridViewRow.RowIndex][0].ToString()));
					if (this.modelUserInfos != null)
					{
						this.modelUserInfos.IsPassSchool = false;
						this.modelUserInfos.IsPassCounty = false;
						this.modelUserInfos.IsPassCity = false;
						this.modelUserInfos.IsPassProvince = false;
						this.bllUserInfos.Update(this.modelUserInfos);
					}
				}
			}
			if (num == 0)
			{
				Type type = base.GetType();
				base.ClientScript.RegisterStartupScript(type, "No choose Error", "<script language=JavaScript>alert('请选择要操作的项目!');</script>");
			}
			this.lblMessage.Text = "";
			this.lblMessage.Text = stringBuilder.ToString();
			this.BindData(this.deptId);
		}

		// Token: 0x040013DC RID: 5084
		private AdminCommon ac = new AdminCommon();

		// Token: 0x040013DD RID: 5085
		private string deptId = string.Empty;

		// Token: 0x040013DE RID: 5086
		private YunEdu.BLL.JC_TeacherDept bllTeacherDept = new YunEdu.BLL.JC_TeacherDept();

		// Token: 0x040013DF RID: 5087
		private YunEdu.Model.JC_TeacherDept modelTeacherDept = new YunEdu.Model.JC_TeacherDept();

		// Token: 0x040013E0 RID: 5088
		private YunEdu.BLL.UserInfos_Teacher bllUserInfos_Teacher = new YunEdu.BLL.UserInfos_Teacher();

		// Token: 0x040013E1 RID: 5089
		private YunEdu.Model.UserInfos_Teacher modelUserInfos_Teacher = new YunEdu.Model.UserInfos_Teacher();

		// Token: 0x040013E2 RID: 5090
		private YunEdu.Model.JC_Department modeDept = new YunEdu.Model.JC_Department();

		// Token: 0x040013E3 RID: 5091
		private YunEdu.BLL.BM_Areas bllArea = new YunEdu.BLL.BM_Areas();

		// Token: 0x040013E4 RID: 5092
		private YunEdu.Model.BM_Areas modelArea = new YunEdu.Model.BM_Areas();

		// Token: 0x040013E5 RID: 5093
		private YunEdu.BLL.JC_Department bllDept = new YunEdu.BLL.JC_Department();

		// Token: 0x040013E6 RID: 5094
		private YunEdu.Model.JC_Department modelDept = new YunEdu.Model.JC_Department();

		// Token: 0x040013E7 RID: 5095
		private YunEdu.BLL.UserInfos bllUserInfos = new YunEdu.BLL.UserInfos();

		// Token: 0x040013E8 RID: 5096
		private YunEdu.Model.UserInfos modelUserInfos = new YunEdu.Model.UserInfos();

		// Token: 0x040013E9 RID: 5097
		private YunEdu.BLL.aspnet_Membership bllMembership = new YunEdu.BLL.aspnet_Membership();

		// Token: 0x040013EA RID: 5098
		private YunEdu.Model.aspnet_Membership modelMembership = new YunEdu.Model.aspnet_Membership();

		// Token: 0x040013EB RID: 5099
		private YunEdu.BLL.aspnet_Users bllUsers = new YunEdu.BLL.aspnet_Users();

		// Token: 0x040013EC RID: 5100
		private YunEdu.BLL.JC_Department bllDepartment = new YunEdu.BLL.JC_Department();

		// Token: 0x040013ED RID: 5101
		private YunEdu.BLL.OAuth_Config bll_oauth_config = new YunEdu.BLL.OAuth_Config();

		// Token: 0x040013EE RID: 5102
		private YunEdu.Model.OAuth_Config model_oauth_config;

		// Token: 0x040013EF RID: 5103
		private string siteApiUrl = string.Empty;

		// Token: 0x040013F0 RID: 5104
		private string jcjs_access_token = string.Empty;

		// Token: 0x040013F1 RID: 5105
		private int siteId;

		// Token: 0x040013F2 RID: 5106
		private DataTable dtRepeat = new DataTable();

		// Token: 0x040013F3 RID: 5107
		public string _purl = string.Empty;

		// Token: 0x040013F4 RID: 5108
		private string strDeptName = "部门名称";

		// Token: 0x040013F5 RID: 5109
		private string strSortId = "部门排序号";

		// Token: 0x040013F6 RID: 5110
		private string strParent = "上级部门";

		// Token: 0x040013F7 RID: 5111
		private string strDeptDesc = "部门职能";

		// Token: 0x040013F8 RID: 5112
		private string strDeptPhone = "部门电话";

		// Token: 0x040013F9 RID: 5113
		private string strOrgName = "姓名";

		// Token: 0x040013FA RID: 5114
		private string strDept = "部门";

		// Token: 0x040013FB RID: 5115
		private string _colTelPhone = "联系电话";

		// Token: 0x040013FC RID: 5116
		private string _colIdCardNo = "身份证";

		// Token: 0x040013FD RID: 5117
		private int iSum;

		// Token: 0x040013FE RID: 5118
		public int CountyId;

		// Token: 0x040013FF RID: 5119
		private string strColumnPath = string.Empty;

		// Token: 0x04001400 RID: 5120
		public string strNodes = "";

		// Token: 0x04001401 RID: 5121
		protected HtmlForm form1;

		// Token: 0x04001402 RID: 5122
		protected Button btnSearch;

		// Token: 0x04001403 RID: 5123
		protected GridView gvTeachers;

		// Token: 0x04001404 RID: 5124
		protected AspNetPager AspNetPager1;

		// Token: 0x04001405 RID: 5125
		protected Panel pnlButtons;

		// Token: 0x04001406 RID: 5126
		protected Button btnDel;

		// Token: 0x04001407 RID: 5127
		protected Button btnResetAll;

		// Token: 0x04001408 RID: 5128
		protected FileUpload fupScore;

		// Token: 0x04001409 RID: 5129
		protected Button btnImportDept;

		// Token: 0x0400140A RID: 5130
		protected Button btnDownloadDept;

		// Token: 0x0400140B RID: 5131
		protected Button btnImopotTeacher;

		// Token: 0x0400140C RID: 5132
		protected Button btnDownloadTeacher;

		// Token: 0x0400140D RID: 5133
		protected HtmlInputText DeptSel;

		// Token: 0x0400140E RID: 5134
		protected Button btnDeptChange;

		// Token: 0x0400140F RID: 5135
		protected Panel pnlChangeTeacher;

		// Token: 0x04001410 RID: 5136
		protected DropDownList ddlToAreaId;

		// Token: 0x04001411 RID: 5137
		protected Button btnChangeTeacher;

		// Token: 0x04001412 RID: 5138
		protected Label lblMessage;

		// Token: 0x04001413 RID: 5139
		protected HiddenField hidCounty;

		// Token: 0x04001414 RID: 5140
		protected HiddenField hidDeptId;

		// Token: 0x04001415 RID: 5141
		protected HiddenField hidSum;
	}
}
