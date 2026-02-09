using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Text;
using System.Web;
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
	// Token: 0x0200019E RID: 414
	public class JC_TeacherManageList_main : AdminCommonJC
	{
		// Token: 0x06000BDD RID: 3037 RVA: 0x00102BF8 File Offset: 0x00100DF8
		protected void Page_Load(object sender, EventArgs e)
		{
			this._purl = base.Request.QueryString["purl"];
			this.deptId = base.Request.QueryString["deptId"];
			if (!string.IsNullOrEmpty(base.Request.QueryString["schoolId"]))
			{
				this.SchoolId = Convert.ToInt32(base.Request.QueryString["schoolId"]);
				this.hidSchool.Value = this.SchoolId.ToString();
			}
			if (!base.IsPostBack)
			{
				if (this.Session["Message"] != null)
				{
					this.lblMessage.Text = this.Session["Message"].ToString();
					HttpContext.Current.Session.Remove("Message");
				}
				this.BindData(this.deptId);
			}
		}

		// Token: 0x06000BDE RID: 3038 RVA: 0x00102CE7 File Offset: 0x00100EE7
		protected override void OnLoadComplete(EventArgs e)
		{
			base.InitControlAuthority(this);
		}

		// Token: 0x06000BDF RID: 3039 RVA: 0x00102CF0 File Offset: 0x00100EF0
		private void BindData(string deptId)
		{
			StringBuilder stringBuilder = new StringBuilder("1=1");
			if (!string.IsNullOrEmpty(this.txtPhone.Text.Trim()))
			{
				stringBuilder.AppendFormat(" and b.MobilePhone = '{0}'", DESEncrypt.Encrypt(this.txtPhone.Text.Trim()));
			}
			if (!string.IsNullOrEmpty(this.txtSubject.Text.Trim()))
			{
				stringBuilder.AppendFormat(" and b.TeachingSubject like '%{0}%'", DataSecurity.FilteSQLStrAll(this.txtSubject.Text.Trim()));
			}
			if (!string.IsNullOrEmpty(this.txtUserNo.Text.Trim()))
			{
				stringBuilder.AppendFormat(" and b.UserNo = '{0}'", DataSecurity.FilteSQLStrAll(this.txtUserNo.Text.Trim()));
			}
			if (!string.IsNullOrEmpty(this.txtKeyword.Text.Trim()))
			{
				stringBuilder.AppendFormat(" and b.TName like '%{0}%'", this.txtKeyword.Text.Trim());
				if (!string.IsNullOrEmpty(deptId))
				{
					this.modelDept = this.bllDept.GetModel(int.Parse(deptId));
					if (this.modelDept != null && (base.RoleLevel.Contains(1.ToString()) || base.RoleLevel.Contains(2.ToString()) || base.RoleLevel.Contains(3.ToString()) || base.RoleLevel.Contains(4.ToString())))
					{
						stringBuilder.Append(string.Format(" and (c.Columnpath like '{0}|%' or c.Columnpath='{0}')", this.modelDept.Columnpath));
					}
				}
				else if (base.RoleLevel.Contains(1.ToString()) || base.RoleLevel.Contains(2.ToString()) || base.RoleLevel.Contains(3.ToString()) || base.RoleLevel.Contains(4.ToString()))
				{
					stringBuilder.Append(string.Format(" and (c.Columnpath like '{0}|%' or c.Columnpath='{0}')", base.modelAreaUser.ColumnPath));
				}
				else
				{
					stringBuilder.Append(string.Format(" and (c.Columnpath='{0}|')", base.modelAreaUser.ColumnPath));
				}
			}
			else if (!string.IsNullOrEmpty(deptId))
			{
				this.modelDept = this.bllDept.GetModel(Convert.ToInt32(deptId));
				stringBuilder.Append(string.Concat(new string[]
				{
					" and (a.DeptPath like '",
					this.modelDept.DeptPath,
					"|%' or a.DeptId=",
					deptId,
					")"
				}));
			}
			else
			{
				this.modelArea = this.bllArea.GetModel(this.SchoolId);
				if (this.modelArea != null)
				{
					stringBuilder.Append(string.Format(" and (c.Columnpath like '{0}|%'  or c.Columnpath='{0}')", this.modelArea.ColumnPath));
				}
			}
			DataSet dataSource = new DataSet();
			this.AspNetPager1.PageSize = 10;
			this.AspNetPager1.RecordCount = GetRecordByPageOrder.GetCount("JC_TeacherDept a LEFT JOIN UserInfos b ON a.TeacherNo=b.UserNo left join  JC_Department c on a.DeptId=c.ID", stringBuilder.ToString(), null);
			dataSource = GetRecordByPageOrder.GetList("JC_TeacherDept a LEFT JOIN UserInfos b ON a.TeacherNo=b.UserNo left join  JC_Department c on a.DeptId=c.ID", this.AspNetPager1.PageSize, this.AspNetPager1.CurrentPageIndex, "a.ID,a.DeptId,a.OrderId,b.UserID,b.TName,b.Sex,b.TeachingSubject,b.MobilePhone,b.UserTypeName,a.TeacherNo,b.IdCard", stringBuilder.ToString(), "ISNULL(a.OrderId,9999),a.OrderId,b.TName", null);
			this.gvTeachers.DataSource = dataSource;
			this.gvTeachers.DataBind();
		}

		// Token: 0x06000BE0 RID: 3040 RVA: 0x00103048 File Offset: 0x00101248
		protected void btnDel_Click(object sender, EventArgs e)
		{
			int num = 0;
			StringBuilder stringBuilder = new StringBuilder();
			StringBuilder stringBuilder2 = new StringBuilder();
			this.lblMessage.Text = "";
			new YunEdu.BLL.JC_TestScores();
			foreach (object obj in this.gvTeachers.Rows)
			{
				GridViewRow gridViewRow = (GridViewRow)obj;
				CheckBox checkBox = (CheckBox)gridViewRow.FindControl("chkItem1");
				if (checkBox != null && checkBox.Checked)
				{
					num++;
					string teacherNo = this.gvTeachers.DataKeys[gridViewRow.RowIndex][0].ToString();
					string str = this.gvTeachers.DataKeys[gridViewRow.RowIndex][1].ToString();
					if (this.bllTeacherDept.DeleteByTeacherNo(teacherNo, str))
					{
						stringBuilder2.Append(str + ",");
						stringBuilder.Append("<li>成功删除【" + gridViewRow.Cells[2].Text + "】！</li>");
					}
				}
			}
			if (num == 0)
			{
				Type type = base.GetType();
				base.ClientScript.RegisterStartupScript(type, "No choose Error", "<script language=JavaScript>alert('请选择要操作的项目!');</script>");
				return;
			}
			this.lblMessage.Text = stringBuilder.ToString();
			this.BindData(this.deptId);
			stringBuilder2.Remove(stringBuilder2.Length - 1, 1);
			base.ClientScript.RegisterStartupScript(base.GetType(), "refresh", "<script language=JavaScript>refreshTree('" + stringBuilder2.ToString() + "');</script>");
		}

		// Token: 0x06000BE1 RID: 3041 RVA: 0x00103208 File Offset: 0x00101408
		protected void AspNetPager1_PageChanged(object sender, EventArgs e)
		{
			this.BindData(this.deptId);
		}

		// Token: 0x06000BE2 RID: 3042 RVA: 0x00103216 File Offset: 0x00101416
		protected void btnSearch_Click(object sender, EventArgs e)
		{
			this.BindData(this.deptId);
		}

		// Token: 0x06000BE3 RID: 3043 RVA: 0x00103224 File Offset: 0x00101424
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

		// Token: 0x06000BE4 RID: 3044 RVA: 0x00103300 File Offset: 0x00101500
		protected void btnDownloadDept_Click(object sender, EventArgs e)
		{
			base.Response.Clear();
			base.Response.ContentType = "application/x-zip-compressed";
			base.Response.AddHeader("Content-Disposition", "attachment;filename=" + HttpUtility.UrlEncode("职能部门模板.xls", Encoding.UTF8));
			string filename = base.Server.MapPath("/Admin/jc_infos/templates/职能部门模板.xls");
			base.Response.TransmitFile(filename);
		}

		// Token: 0x06000BE5 RID: 3045 RVA: 0x00103370 File Offset: 0x00101570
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
				DataTable dataTable = this.bllArea.GetList("ColumnId=" + this.SchoolId).Tables[0];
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

		// Token: 0x06000BE6 RID: 3046 RVA: 0x00103560 File Offset: 0x00101760
		private void ImportDeptData(DataTable dt)
		{
			int count = dt.Rows.Count;
			for (int i = 0; i < dt.Rows.Count; i++)
			{
				if (dt.Rows[i][this.strParent].ToString() == string.Empty)
				{
					if (this.bllDept.GetRecordCount(string.Format("DeptName='{0}' and ColumnId={1}", dt.Rows[i][this.strDeptName].ToString(), this.SchoolId)) == 0)
					{
						this.modeDept.DeptName = dt.Rows[i][this.strDeptName].ToString();
						this.modeDept.DeptDesc = dt.Rows[i][this.strDeptDesc].ToString();
						this.modeDept.DeptPhone = dt.Rows[i][this.strDeptPhone].ToString();
						this.modeDept.ParentId = new int?(0);
						this.modeDept.ColumnId = new int?(this.SchoolId);
						this.modeDept.Columnpath = this.strColumnPath;
						this.modeDept.ChildsNum = new int?(0);
						if (this.bllDept.Add(this.modeDept))
						{
							this.iSum++;
							dt.Rows.RemoveAt(i);
							i--;
						}
					}
				}
				else
				{
					DataTable dataTable = this.bllDept.GetList(string.Format("DeptName='{0}' and ColumnId={1}", dt.Rows[i][this.strParent].ToString(), this.SchoolId)).Tables[0];
					if (dataTable.Rows.Count != 0 && this.bllDept.GetRecordCount(string.Format("DeptName='{0}' and ColumnId={1}", dt.Rows[i][this.strDeptName].ToString(), this.SchoolId)) == 0)
					{
						this.modeDept.DeptName = dt.Rows[i][this.strDeptName].ToString();
						this.modeDept.DeptDesc = dt.Rows[i][this.strDeptDesc].ToString();
						this.modeDept.DeptPhone = dt.Rows[i][this.strDeptPhone].ToString();
						this.modeDept.ParentId = new int?(Convert.ToInt32(dataTable.Rows[0]["ID"]));
						this.modeDept.ColumnId = new int?(this.SchoolId);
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

		// Token: 0x06000BE7 RID: 3047 RVA: 0x001038A8 File Offset: 0x00101AA8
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

		// Token: 0x06000BE8 RID: 3048 RVA: 0x00103AB8 File Offset: 0x00101CB8
		protected void btnDownloadTeacher_Click(object sender, EventArgs e)
		{
			base.Response.Clear();
			base.Response.ContentType = "application/x-zip-compressed";
			base.Response.AddHeader("Content-Disposition", "attachment;filename=" + HttpUtility.UrlEncode("教师表模板.xls", Encoding.UTF8));
			string filename = base.Server.MapPath("/Admin/jc_infos/templates/教师表模板.xls");
			base.Response.TransmitFile(filename);
		}

		// Token: 0x06000BE9 RID: 3049 RVA: 0x00103B28 File Offset: 0x00101D28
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
			if (this.gvRepeat.Rows.Count == 0)
			{
				this.Session["Message"] = this.Session["Message"] + string.Format("<li>导入成功:{0}条数据!", this.iSum);
				this.Page.ClientScript.RegisterStartupScript(base.GetType(), "a01", "<script>reloadTree();</script>");
			}
		}

		// Token: 0x06000BEA RID: 3050 RVA: 0x00103C4C File Offset: 0x00101E4C
		private string ImportTeacher(UpLoad.UploadFileInfo _fileInfo)
		{
			StringBuilder stringBuilder = new StringBuilder();
			int num = 0;
			this.iSum = 0;
			if (this.dtRepeat.Columns.Count <= 0)
			{
				this.dtRepeat.Columns.Add("ColumnId");
				this.dtRepeat.Columns.Add("DeptID");
				this.dtRepeat.Columns.Add("DeptPath");
				this.dtRepeat.Columns.Add("AreaName");
				this.dtRepeat.Columns.Add("TName");
				this.dtRepeat.Columns.Add("TeacherNo");
			}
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
			if (!excelData.Columns.Contains(this.strTName) || !excelData.Columns.Contains(this.strDept))
			{
				stringBuilder.Append("<li>文件:" + _fileInfo.FileName + " 格式不正确!</li>");
				return stringBuilder.ToString();
			}
			if (num == 0)
			{
				string str = "ColumnId=" + this.SchoolId;
				List<string> list = new List<string>();
				List<YunEdu.Model.UserInfos> list2 = new List<YunEdu.Model.UserInfos>();
				foreach (object obj in excelData.Rows)
				{
					DataRow dataRow = (DataRow)obj;
					if (dataRow[this.strTName].ToString() != string.Empty && dataRow[this.strDept].ToString() != string.Empty)
					{
						if (this.bllDept.GetList(str + string.Format(" and DeptName='{0}'", dataRow[this.strDept])).Tables[0].Rows.Count > 0)
						{
							this.modeDept = this.bllDept.GetModelList(str + string.Format(" and DeptName='{0}'", dataRow[this.strDept]))[0];
							list2 = this.bllUserInfos.GetModelList(str + string.Format(" and TName='{0}'", dataRow[this.strTName]));
							if (list2.Count < 1)
							{
								stringBuilder.Append(string.Format("<li>{0}教师:{1}不存在!</li>", dataRow[this.strDept], dataRow[this.strTName]));
							}
							else if (list2.Count == 1)
							{
								this.modelTeacherDept.DeptId = new int?(this.modeDept.ID);
								this.modelTeacherDept.DeptPath = this.modeDept.DeptPath;
								this.modelTeacherDept.TeacherNo = list2[0].UserNo;
								this.modelTeacherDept.LastEditBy = new Guid(base.UserId);
								this.modelTeacherDept.LastEditDate = new DateTime?(DateTime.Now);
								this.modelTeacherDept.SchoolColumnID = new int?(base.modelAreaUser.ColumnID);
								this.modelTeacherDept.SchoolColumnPath = base.modelAreaUser.ColumnPath;
								if (this.bllTeacherDept.GetList(string.Format(" DeptId={0} and TeacherNo='{1}'", this.modeDept.ID, list2[0].UserNo)).Tables[0].Rows.Count > 0)
								{
									this.iSum++;
								}
								else if (this.bllTeacherDept.Add(this.modelTeacherDept))
								{
									this.iSum++;
								}
							}
							else
							{
								string text = "";
								DataRow dataRow2 = this.dtRepeat.NewRow();
								dataRow2["ColumnId"] = this.SchoolId;
								dataRow2["TName"] = list2[0].TName;
								dataRow2["DeptID"] = this.modeDept.ID;
								dataRow2["AreaName"] = this.modeDept.DeptName;
								dataRow2["DeptPath"] = this.modeDept.DeptPath;
								foreach (YunEdu.Model.UserInfos userInfos in list2)
								{
									text = text + userInfos.UserNo + ",";
								}
								text = text.Substring(0, text.LastIndexOf(","));
								dataRow2["TeacherNo"] = text;
								this.dtRepeat.Rows.Add(dataRow2);
							}
						}
						else if (!list.Contains(dataRow[this.strDept].ToString()))
						{
							list.Add(dataRow[this.strDept].ToString());
							stringBuilder.Append(string.Format("<li>部门名:{0}不存在!</li>", dataRow[this.strDept]));
						}
					}
				}
				this.hidSum.Value = this.iSum.ToString();
				this.BindReapter();
			}
			return stringBuilder.ToString();
		}

		// Token: 0x06000BEB RID: 3051 RVA: 0x0010422C File Offset: 0x0010242C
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
					if (deptName != null)
					{
						dictionary.Add("DeptName", deptName);
					}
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

		// Token: 0x06000BEC RID: 3052 RVA: 0x0010444C File Offset: 0x0010264C
		private void BindReapter()
		{
			if (this.dtRepeat != null && this.dtRepeat.Rows.Count > 0)
			{
				this.gvRepeat.DataSource = this.dtRepeat;
				this.gvRepeat.DataBind();
				this.tname_repeat.Visible = true;
			}
		}

		// Token: 0x06000BED RID: 3053 RVA: 0x0010449C File Offset: 0x0010269C
		protected void btnConfirm_Click(object sender, EventArgs e)
		{
			foreach (object obj in this.gvRepeat.Rows)
			{
				GridViewRow gridViewRow = (GridViewRow)obj;
				DropDownList dropDownList = gridViewRow.FindControl("ddlRepeatTeacher") as DropDownList;
				this.modelTeacherDept.DeptPath = this.gvRepeat.DataKeys[gridViewRow.RowIndex]["DeptPath"].ToString();
				this.modelTeacherDept.DeptId = new int?(Convert.ToInt32(this.gvRepeat.DataKeys[gridViewRow.RowIndex]["DeptID"].ToString()));
				this.modelTeacherDept.LastEditDate = new DateTime?(DateTime.Now);
				this.modelTeacherDept.TeacherNo = dropDownList.SelectedValue;
				this.modelTeacherDept.LastEditBy = new Guid(base.UserId);
				this.modelTeacherDept.SchoolColumnID = new int?(base.modelAreaUser.ColumnID);
				this.modelTeacherDept.SchoolColumnPath = base.modelAreaUser.ColumnPath;
				if (this.bllTeacherDept.Add(this.modelTeacherDept))
				{
					this.iSum++;
				}
			}
			if (this.gvRepeat.Rows.Count > 0)
			{
				if (this.hidSum.Value != "")
				{
					this.iSum = Convert.ToInt32(this.hidSum.Value) + this.iSum;
				}
				if (HttpContext.Current.Session["Message"] != null)
				{
					this.Session["Message"] = this.Session["Message"].ToString() + string.Format("<li>导入成功:{0}条数据!", this.iSum);
				}
				else
				{
					this.Session["Message"] = string.Format("<li>导入成功:{0}条数据!", this.iSum);
				}
				this.Page.ClientScript.RegisterStartupScript(base.GetType(), "a02", "<script>reloadTree();</script>");
			}
		}

		// Token: 0x06000BEE RID: 3054 RVA: 0x001046F4 File Offset: 0x001028F4
		protected void gvRepeat_RowDataBound(object sender, GridViewRowEventArgs e)
		{
			if (e.Row.RowType == DataControlRowType.DataRow)
			{
				DropDownList dropDownList = e.Row.FindControl("ddlRepeatTeacher") as DropDownList;
				DataRowView dataRowView = (DataRowView)e.Row.DataItem;
				string[] array = dataRowView["TeacherNo"].ToString().Split(new char[]
				{
					','
				});
				for (int i = 0; i < array.Length; i++)
				{
					dropDownList.Items.Add(new ListItem(array[i], array[i]));
				}
			}
		}

		// Token: 0x06000BEF RID: 3055 RVA: 0x00104780 File Offset: 0x00102980
		protected void btnImportMobilePhone_Click(object sender, EventArgs e)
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
			string str = this.ImportTeacherPhone(fileInfo);
			this.lblMessage.Text = "<li>成功导入：" + this.hidSum.Value + "行数据！</li>" + str;
			this.BindData(this.deptId);
		}

		// Token: 0x06000BF0 RID: 3056 RVA: 0x00104858 File Offset: 0x00102A58
		private string ImportTeacherPhone(UpLoad.UploadFileInfo _fileInfo)
		{
			StringBuilder stringBuilder = new StringBuilder();
			int num = 0;
			int num2 = 0;
			int num3 = 1;
			string text = "姓名";
			string text2 = "教师编号";
			string text3 = "手机号";
			DataTable excelData = DataToExcel.getExcelData(_fileInfo.AbsolutePath, out num);
			int num4 = num;
			if (num4 != 1)
			{
				if (num4 == 11)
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
			if (!excelData.Columns.Contains(text) || !excelData.Columns.Contains(text2) || !excelData.Columns.Contains(text3))
			{
				stringBuilder.Append("<li>文件:" + _fileInfo.FileName + " 格式不正确，请确认姓名、教师编号、手机号是否存在!</li>");
				return stringBuilder.ToString();
			}
			if (num == 0)
			{
				YunEdu.BLL.UserInfos userInfos = new YunEdu.BLL.UserInfos();
				"ColumnId=" + this.SchoolId;
				foreach (object obj in excelData.Rows)
				{
					DataRow dataRow = (DataRow)obj;
					num3++;
					if (dataRow[text2] != null && !string.IsNullOrEmpty(dataRow[text2].ToString()) && dataRow[text3] != null && !string.IsNullOrEmpty(dataRow[text3].ToString()))
					{
						if (PageValidate.IsMobilePhone(dataRow[text3].ToString()))
						{
							YunEdu.Model.UserInfos modelByUserNo = userInfos.GetModelByUserNo(dataRow[text2].ToString());
							if (modelByUserNo != null)
							{
								string text4 = DESEncrypt.Encrypt(dataRow[text3].ToString());
								modelByUserNo.MobilePhone = text4;
								userInfos.Update(modelByUserNo);
								YunEdu.Model.aspnet_Membership model = this.bll_membership.GetModel(modelByUserNo.UserID);
								if (model != null)
								{
									DataTable dataTable = new YunEdu.BLL.aspnet_Membership().GetList(string.Concat(new object[]
									{
										"MobilePhone='",
										text4,
										"' and UserId<>'",
										model.UserId,
										"'"
									})).Tables[0];
									if (dataTable.Rows.Count > 0)
									{
										stringBuilder.Append(string.Concat(new object[]
										{
											"<li>第",
											num3.ToString(),
											"行，[",
											dataRow[text],
											",",
											dataRow[text2],
											",",
											dataRow[text3],
											"]数据存在问题，手机号已存在！</li>"
										}));
										continue;
									}
									model.MobilePhone = text4;
									this.bll_membership.Update(model);
								}
								num2++;
							}
							else
							{
								stringBuilder.Append(string.Concat(new object[]
								{
									"<li>第",
									num3.ToString(),
									"行，[",
									dataRow[text],
									",",
									dataRow[text2],
									",",
									dataRow[text3],
									"]数据存在问题，教师编号不存在！</li>"
								}));
							}
						}
						else
						{
							stringBuilder.Append(string.Concat(new object[]
							{
								"<li>第",
								num3.ToString(),
								"行，[",
								dataRow[text],
								",",
								dataRow[text2],
								",",
								dataRow[text3],
								"]数据存在问题，手机号不符合规范！</li>"
							}));
						}
					}
					else
					{
						stringBuilder.Append(string.Concat(new object[]
						{
							"<li>第",
							num3.ToString(),
							"行，[",
							dataRow[text],
							",",
							dataRow[text2],
							",",
							dataRow[text3],
							"]数据存在问题，教师编号和手机号不能为空！</li>"
						}));
					}
				}
				this.hidSum.Value = num2.ToString();
			}
			return stringBuilder.ToString();
		}

		// Token: 0x06000BF1 RID: 3057 RVA: 0x00104D14 File Offset: 0x00102F14
		protected void btnDownloadPhone_Click(object sender, EventArgs e)
		{
			DataSet listByDept = this.bllUserInfos.GetListByDept("ColumnId=" + this.SchoolId);
			DataTable dataTable = new DataTable();
			dataTable.Columns.Add("姓名");
			dataTable.Columns.Add("教师编号");
			dataTable.Columns.Add("手机号");
			dataTable.Columns.Add("部门");
			if (listByDept != null && listByDept.Tables.Count > 0 && listByDept.Tables[0].Rows.Count > 0)
			{
				foreach (object obj in listByDept.Tables[0].Rows)
				{
					DataRow dataRow = (DataRow)obj;
					DataRow dataRow2 = dataTable.NewRow();
					dataRow2["姓名"] = dataRow["TName"];
					if (dataRow["UserNo"] != null && !string.IsNullOrEmpty(dataRow["UserNo"].ToString()))
					{
						dataRow2["教师编号"] = dataRow["UserNo"].ToString();
					}
					if (dataRow["MobilePhone"] != null && !string.IsNullOrEmpty(dataRow["MobilePhone"].ToString()))
					{
						dataRow2["手机号"] = DESEncrypt.Decrypt(dataRow["MobilePhone"].ToString());
					}
					dataRow2["部门"] = dataRow["DeptName"];
					dataTable.Rows.Add(dataRow2);
				}
			}
			string text = CodeTable.GetDirectoryTemp(base.modelAreaUser.ColumnPath, base.UserName, CodeTable.FileType.files) + "教师手机号导入模板.xls";
			DataToExcel.ExportEasy(dataTable, "", text, base.Server.MapPath("/"));
			base.Response.Clear();
			base.Response.ContentType = "application/x-zip-compressed";
			base.Response.AddHeader("Content-Disposition", "attachment;filename=" + HttpUtility.UrlEncode("教师表模板.xls", Encoding.UTF8));
			string filename = base.Server.MapPath(text);
			base.Response.TransmitFile(filename);
		}

		// Token: 0x06000BF2 RID: 3058 RVA: 0x00104F80 File Offset: 0x00103180
		protected void gvTeachers_RowEditing(object sender, GridViewEditEventArgs e)
		{
			this.gvTeachers.EditIndex = e.NewEditIndex;
			this.BindData(this.deptId);
		}

		// Token: 0x06000BF3 RID: 3059 RVA: 0x00104FA0 File Offset: 0x001031A0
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

		// Token: 0x06000BF4 RID: 3060 RVA: 0x0010505E File Offset: 0x0010325E
		protected void gvTeachers_RowCancelingEdit(object sender, GridViewCancelEditEventArgs e)
		{
			this.gvTeachers.EditIndex = -1;
			this.BindData(this.deptId);
		}

		// Token: 0x04001926 RID: 6438
		private AdminCommon ac = new AdminCommon();

		// Token: 0x04001927 RID: 6439
		private string deptId = string.Empty;

		// Token: 0x04001928 RID: 6440
		private YunEdu.BLL.JC_TeacherDept bllTeacherDept = new YunEdu.BLL.JC_TeacherDept();

		// Token: 0x04001929 RID: 6441
		private YunEdu.Model.JC_TeacherDept modelTeacherDept = new YunEdu.Model.JC_TeacherDept();

		// Token: 0x0400192A RID: 6442
		private YunEdu.BLL.aspnet_Membership bll_membership = new YunEdu.BLL.aspnet_Membership();

		// Token: 0x0400192B RID: 6443
		private YunEdu.Model.JC_Department modeDept = new YunEdu.Model.JC_Department();

		// Token: 0x0400192C RID: 6444
		private YunEdu.BLL.BM_Areas bllArea = new YunEdu.BLL.BM_Areas();

		// Token: 0x0400192D RID: 6445
		private YunEdu.Model.BM_Areas modelArea = new YunEdu.Model.BM_Areas();

		// Token: 0x0400192E RID: 6446
		private YunEdu.BLL.JC_Department bllDept = new YunEdu.BLL.JC_Department();

		// Token: 0x0400192F RID: 6447
		private YunEdu.Model.JC_Department modelDept = new YunEdu.Model.JC_Department();

		// Token: 0x04001930 RID: 6448
		private YunEdu.BLL.UserInfos bllUserInfos = new YunEdu.BLL.UserInfos();

		// Token: 0x04001931 RID: 6449
		private YunEdu.BLL.OAuth_Config bll_oauth_config = new YunEdu.BLL.OAuth_Config();

		// Token: 0x04001932 RID: 6450
		private YunEdu.Model.OAuth_Config model_oauth_config;

		// Token: 0x04001933 RID: 6451
		private string siteApiUrl = string.Empty;

		// Token: 0x04001934 RID: 6452
		private string jcjs_access_token = string.Empty;

		// Token: 0x04001935 RID: 6453
		private int siteId;

		// Token: 0x04001936 RID: 6454
		private DataTable dtRepeat = new DataTable();

		// Token: 0x04001937 RID: 6455
		public string _purl = string.Empty;

		// Token: 0x04001938 RID: 6456
		private string strDeptName = "部门名称";

		// Token: 0x04001939 RID: 6457
		private string strSortId = "部门排序号";

		// Token: 0x0400193A RID: 6458
		private string strParent = "上级部门";

		// Token: 0x0400193B RID: 6459
		private string strDeptDesc = "部门职能";

		// Token: 0x0400193C RID: 6460
		private string strDeptPhone = "部门电话";

		// Token: 0x0400193D RID: 6461
		private string strTName = "姓名";

		// Token: 0x0400193E RID: 6462
		private string strDept = "部门";

		// Token: 0x0400193F RID: 6463
		private int iSum;

		// Token: 0x04001940 RID: 6464
		public int SchoolId;

		// Token: 0x04001941 RID: 6465
		private string strColumnPath = string.Empty;

		// Token: 0x04001942 RID: 6466
		protected HtmlForm form1;

		// Token: 0x04001943 RID: 6467
		protected Panel pnlAdminTop;

		// Token: 0x04001944 RID: 6468
		protected TextBox txtKeyword;

		// Token: 0x04001945 RID: 6469
		protected TextBox txtSubject;

		// Token: 0x04001946 RID: 6470
		protected TextBox txtPhone;

		// Token: 0x04001947 RID: 6471
		protected TextBox txtUserNo;

		// Token: 0x04001948 RID: 6472
		protected Button btnSearch;

		// Token: 0x04001949 RID: 6473
		protected GridView gvTeachers;

		// Token: 0x0400194A RID: 6474
		protected AspNetPager AspNetPager1;

		// Token: 0x0400194B RID: 6475
		protected Panel pnlButtons;

		// Token: 0x0400194C RID: 6476
		protected Button btnDel;

		// Token: 0x0400194D RID: 6477
		protected Panel pnlSelFile;

		// Token: 0x0400194E RID: 6478
		protected FileUpload fupScore;

		// Token: 0x0400194F RID: 6479
		protected Panel pnlImportDept;

		// Token: 0x04001950 RID: 6480
		protected Button btnDownloadDept;

		// Token: 0x04001951 RID: 6481
		protected Button btnImportDept;

		// Token: 0x04001952 RID: 6482
		protected Panel pnlImportTeacher;

		// Token: 0x04001953 RID: 6483
		protected Button btnDownloadTeacher;

		// Token: 0x04001954 RID: 6484
		protected Button btnImopotTeacher;

		// Token: 0x04001955 RID: 6485
		protected Button btnImportMobilePhone;

		// Token: 0x04001956 RID: 6486
		protected Button btnDownloadPhone;

		// Token: 0x04001957 RID: 6487
		protected HtmlGenericControl tname_repeat;

		// Token: 0x04001958 RID: 6488
		protected GridView gvRepeat;

		// Token: 0x04001959 RID: 6489
		protected Button btnConfirm;

		// Token: 0x0400195A RID: 6490
		protected Label lblMessage;

		// Token: 0x0400195B RID: 6491
		protected HiddenField hidSchool;

		// Token: 0x0400195C RID: 6492
		protected HiddenField hidSum;
	}
}
