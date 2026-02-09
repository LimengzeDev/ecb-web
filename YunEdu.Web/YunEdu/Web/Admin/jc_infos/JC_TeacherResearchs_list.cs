using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Text;
using System.Web;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using Wuqi.Webdiyer;
using XYArea.Basic;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Common;
using YunEdu.Common.DEncrypt;
using YunEdu.Model;

namespace YunEdu.Web.Admin.jc_infos
{
	// Token: 0x020001A2 RID: 418
	public class JC_TeacherResearchs_list : AdminCommonJC
	{
		// Token: 0x06000C08 RID: 3080 RVA: 0x00106B14 File Offset: 0x00104D14
		protected void Page_Load(object sender, EventArgs e)
		{
			this._userNo = base.Request.QueryString["userNo"];
			if (base.Request.QueryString["MenuId"] != null)
			{
				this._strMenuId = base.Request.QueryString["MenuId"];
			}
			if (!base.IsPostBack)
			{
				this.DropDictionarye();
				this.Area_Basic1.DefaultColumnPath = base.modelAreaUser.ColumnPath;
				this.Bind();
			}
		}

		// Token: 0x06000C09 RID: 3081 RVA: 0x00106B98 File Offset: 0x00104D98
		public void Bind()
		{
			try
			{
				string where = this.GetWhere();
				this.AspNetPager1.RecordCount = GetRecordByPageOrder.GetCount("JC_TeacherResearchs a left join UserInfos b on a.TeacherNo=b.UserNo", where, null);
				this.gvData.DataSource = GetRecordByPageOrder.GetList("JC_TeacherResearchs a left join UserInfos b on a.TeacherNo=b.UserNo", this.AspNetPager1.PageSize, this.AspNetPager1.CurrentPageIndex, "a.*,b.TName", where, "CreateDate DESC", null);
				this.gvData.DataBind();
			}
			catch (Exception)
			{
				throw;
			}
		}

		// Token: 0x06000C0A RID: 3082 RVA: 0x00106C1C File Offset: 0x00104E1C
		public string GetTeacherName(object obj)
		{
			string result;
			try
			{
				YunEdu.Model.UserInfos modelByUserNo = new YunEdu.BLL.UserInfos().GetModelByUserNo(obj.ToString());
				result = ((modelByUserNo == null) ? "" : modelByUserNo.TName);
			}
			catch (Exception)
			{
				throw;
			}
			return result;
		}

		// Token: 0x06000C0B RID: 3083 RVA: 0x00106C64 File Offset: 0x00104E64
		public string GetType(object obj, string typeName)
		{
			string result;
			try
			{
				string text = string.Empty;
				if (obj != null)
				{
					this.dtType.DefaultView.RowFilter = "DictTypeNo='" + typeName + "'";
					if (this.dtType.DefaultView.Count > 0)
					{
						this.ds.Clear();
						this.ds = new YunEdu.BLL.Site_Dictionary().GetList(string.Concat(new object[]
						{
							"DictTypeId=",
							this.dtType.DefaultView.ToTable().Rows[0]["DictTypeId"],
							" AND DictValue='",
							obj.ToString(),
							"'"
						}));
						if (this.ds.Tables[0].Rows.Count > 0)
						{
							text = this.ds.Tables[0].Rows[0]["DictText"].ToString();
						}
					}
				}
				result = text;
			}
			catch (Exception)
			{
				throw;
			}
			return result;
		}

		// Token: 0x06000C0C RID: 3084 RVA: 0x00106D94 File Offset: 0x00104F94
		private void DropDictionarye()
		{
			DataTable dataTable = new YunEdu.BLL.Site_DictType().GetAllList().Tables[0];
			DataTable dt = new YunEdu.BLL.Site_Dictionary().GetAllList().Tables[0];
			dataTable.DefaultView.RowFilter = "DictTypeNo='CGHJLB'";
			if (dataTable.DefaultView.Count > 0)
			{
				GetRecordByPageOrder.BindDropDownList(this.ddlType, dt, (int)dataTable.DefaultView.ToTable().Rows[0]["DictTypeId"], "请选择类别", "");
			}
			dataTable.DefaultView.RowFilter = "DictTypeNo='JB'";
			if (dataTable.DefaultView.Count > 0)
			{
				GetRecordByPageOrder.BindDropDownList(this.ddlLeve, dt, (int)dataTable.DefaultView.ToTable().Rows[0]["DictTypeId"], "请选择级别", "");
			}
			dataTable.DefaultView.RowFilter = "DictTypeNo='JLDJ'";
			if (dataTable.DefaultView.Count > 0)
			{
				GetRecordByPageOrder.BindDropDownList(this.ddlRank, dt, (int)dataTable.DefaultView.ToTable().Rows[0]["DictTypeId"], "请选择等级", "");
			}
		}

		// Token: 0x06000C0D RID: 3085 RVA: 0x00106ED8 File Offset: 0x001050D8
		protected void btnSearch_Click(object sender, EventArgs e)
		{
			this.AspNetPager1.CurrentPageIndex = 1;
			this.Bind();
		}

		// Token: 0x06000C0E RID: 3086 RVA: 0x00106EEC File Offset: 0x001050EC
		private string GetWhere()
		{
			base.CheckIsHistory(false);
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.AppendFormat("(CHARINDEX('{0}|',a.ColumnPath)>0 OR a.ColumnID={1}) ", this.Area_Basic1.CurrentColumnPath, this.Area_Basic1.CurrentColumnId);
			if (!string.IsNullOrEmpty(this.txtKeywords.Text.Trim()))
			{
				stringBuilder.AppendFormat(" and(a.ResearchName like '%{0}%' or a.AwardsName like '%{0}%' or a.ToAwardsUnit like '%{0}%' or b.TName like '%{0}%')", DataSecurity.FilteSQLStrAll(this.txtKeywords.Text.Trim()));
			}
			if (base.Request.QueryString["module"] != null && base.Request.QueryString["module"].ToLower() == "teacher")
			{
				stringBuilder.AppendFormat(" and a.TeacherNo='{0}'", base.UserName);
			}
			if (!string.IsNullOrEmpty(this._userNo))
			{
				stringBuilder.AppendFormat(" and a.TeacherNo='{0}'", this._userNo);
			}
			if (!string.IsNullOrEmpty(this.txtStart.Text))
			{
				stringBuilder.Append(" and a.AwardsDate>='" + this.txtStart.Text + " 0:0:0'");
			}
			if (!string.IsNullOrEmpty(this.txtEnd.Text))
			{
				stringBuilder.Append(" and a.AwardsDate<='" + this.txtEnd.Text + " 23:59:59'");
			}
			if (!string.IsNullOrEmpty(this.ddlRank.SelectedValue))
			{
				stringBuilder.Append(" and a.RankCode='" + this.ddlRank.SelectedValue + "'");
			}
			if (!string.IsNullOrEmpty(this.ddlLeve.SelectedValue))
			{
				stringBuilder.Append(" and a.LeveCode='" + this.ddlLeve.SelectedValue + "'");
			}
			if (!string.IsNullOrEmpty(this.ddlType.SelectedValue))
			{
				stringBuilder.Append(" and a.TypeCode='" + this.ddlType.SelectedValue + "'");
			}
			return stringBuilder.ToString();
		}

		// Token: 0x06000C0F RID: 3087 RVA: 0x001070D8 File Offset: 0x001052D8
		public string GetSchoolName(string SchoolId)
		{
			string result = string.Empty;
			if (!string.IsNullOrEmpty(SchoolId))
			{
				YunEdu.Model.BM_Areas model = new YunEdu.BLL.BM_Areas().GetModel(int.Parse(SchoolId));
				if (model != null)
				{
					result = model.AreaName;
				}
			}
			return result;
		}

		// Token: 0x06000C10 RID: 3088 RVA: 0x0010710F File Offset: 0x0010530F
		protected void AspNetPager1_PageChanged(object sender, EventArgs e)
		{
			this.Bind();
		}

		// Token: 0x06000C11 RID: 3089 RVA: 0x00107118 File Offset: 0x00105318
		protected void btnDelete_Click(object sender, EventArgs e)
		{
			for (int i = 0; i < this.gvData.Rows.Count; i++)
			{
				string value = ((HiddenField)this.gvData.Rows[i].FindControl("hfldId")).Value;
				CheckBox checkBox = (CheckBox)this.gvData.Rows[i].FindControl("chkItem1");
				if (checkBox.Checked)
				{
					new YunEdu.BLL.JC_AwardsAttachment().Delete(new Guid(value), "");
					new YunEdu.BLL.JC_TeacherResearchs().Delete(new Guid(value));
				}
			}
			this.Bind();
		}

		// Token: 0x06000C12 RID: 3090 RVA: 0x001071C0 File Offset: 0x001053C0
		protected void btnAdd_Click(object sender, EventArgs e)
		{
			if (!string.IsNullOrEmpty(base.Request.QueryString["module"]))
			{
				base.Response.Redirect(string.Concat(new string[]
				{
					"JC_TeacherResearchs_edit.ASPX?t=",
					DESEncrypt.Decrypt(this._strMenuId),
					"&CtlId=btnAdd&MenuId=",
					this._strMenuId,
					"&module=",
					base.Request.QueryString["module"]
				}));
				return;
			}
			base.Response.Redirect("JC_TeacherResearchs_edit.ASPX?t=" + DESEncrypt.Decrypt(this._strMenuId) + "&CtlId=btnAdd&MenuId=" + this._strMenuId);
		}

		// Token: 0x06000C13 RID: 3091 RVA: 0x00107274 File Offset: 0x00105474
		public string FormatTime(object time)
		{
			string empty;
			try
			{
				if (time != null && time.ToString() != string.Empty)
				{
					DateTime dateTime = default(DateTime);
					if (DateTime.TryParse(time.ToString(), out dateTime))
					{
						return dateTime.ToString("yyyy-MM-dd");
					}
				}
				empty = string.Empty;
			}
			catch (Exception)
			{
				throw;
			}
			return empty;
		}

		// Token: 0x06000C14 RID: 3092 RVA: 0x001072D8 File Offset: 0x001054D8
		protected override void OnLoadComplete(EventArgs e)
		{
			base.InitControlAuthority(this);
			if (base.RoleLevel.Contains(6.ToString()) && base.Request.QueryString["module"] != null && base.Request.QueryString["module"].ToLower() == "teacher")
			{
				this.gvData.Columns[1].Visible = (this.gvData.Columns[2].Visible = false);
			}
			else if (base.RoleLevel.Contains(4.ToString()))
			{
				this.gvData.Columns[1].Visible = false;
			}
			if (!this.btnCheck.Visible && !this.btnDelete.Visible)
			{
				this.gvData.Columns[0].Visible = false;
			}
		}

		// Token: 0x06000C15 RID: 3093 RVA: 0x001073D0 File Offset: 0x001055D0
		protected void btnImportResearchs_Click(object sender, EventArgs e)
		{
			if (this.Area_Basic1.CurrentLevel < 4)
			{
				this.lblMessage.Text = "请选择学校!";
				return;
			}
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
			string str = this.ImportResearchs(fileInfo);
			if (this.dtRepeat.Rows.Count > 0)
			{
				this.BindReapter();
				return;
			}
			this.lblMessage.Text = str + string.Format("<li>导入成功:{0}条数据!</li>", this.iSum);
			this.Bind();
		}

		// Token: 0x06000C16 RID: 3094 RVA: 0x001074F0 File Offset: 0x001056F0
		private string ImportResearchs(UpLoad.UploadFileInfo _fileInfo)
		{
			StringBuilder stringBuilder = new StringBuilder();
			int num = 0;
			this.iSum = 0;
			if (this.dtRepeat.Columns.Count <= 0)
			{
				this.dtRepeat.Columns.Add("ColumnID");
				this.dtRepeat.Columns.Add("AreaName");
				this.dtRepeat.Columns.Add("TName");
				this.dtRepeat.Columns.Add("TeacherNo");
				this.dtRepeat.Columns.Add("AwardsName");
				this.dtRepeat.Columns.Add("ResearchName");
				this.dtRepeat.Columns.Add("TypeCode");
				this.dtRepeat.Columns.Add("LeveCode");
				this.dtRepeat.Columns.Add("RankCode");
				this.dtRepeat.Columns.Add("PublishUnit");
				this.dtRepeat.Columns.Add("PublishDate");
				this.dtRepeat.Columns.Add("IsFirstAuthor", typeof(bool));
				this.dtRepeat.Columns.Add("AwardsDate");
				this.dtRepeat.Columns.Add("AwardsDesc");
				this.dtRepeat.Columns.Add("ToAwardsUnit");
			}
			DataTable excelData = DataToExcel.GetExcelData(_fileInfo.AbsolutePath);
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
			if (!excelData.Columns.Contains(this.strTName) || !excelData.Columns.Contains(this.strResearchName) || !excelData.Columns.Contains(this.strPublishUnit) || !excelData.Columns.Contains(this.strPublishDate) || !excelData.Columns.Contains(this.strAwardsName) || !excelData.Columns.Contains(this.strIsFirstAuthor) || !excelData.Columns.Contains(this.strAwardsDate) || !excelData.Columns.Contains(this.strAwardsDesc) || !excelData.Columns.Contains(this.strToAwardsUnit) || !excelData.Columns.Contains(this.strRank) || !excelData.Columns.Contains(this.strLeve) || !excelData.Columns.Contains(this.strType))
			{
				stringBuilder.Append("<li>文件:" + _fileInfo.FileName + " 格式不正确!</li>");
				return stringBuilder.ToString();
			}
			if (num == 0)
			{
				this.strWhere = "ColumnId=" + this.Area_Basic1.CurrentColumnId;
			}
			List<YunEdu.Model.UserInfos> list = new List<YunEdu.Model.UserInfos>();
			DataTable dict = new YunEdu.BLL.Site_Dictionary().GetList("DictTypeId in (66,22,23)").Tables[0];
			foreach (object obj in excelData.Rows)
			{
				DataRow dataRow = (DataRow)obj;
				if (dataRow[this.strTName].ToString() != string.Empty)
				{
					if (base.RoleLevel.Contains(6.ToString()) && !base.RoleLevel.Contains(4.ToString()))
					{
						if (this.bllUserInfos.GetCountByStr(string.Concat(new object[]
						{
							"userno='",
							base.UserName,
							"' and tname='",
							dataRow[this.strTName],
							"'"
						})) == 0)
						{
							stringBuilder.Append("<li>你没有权限导入其他教师科研成果</li>");
						}
						else
						{
							list = this.bllUserInfos.GetModelList("userno='" + base.UserName + "'");
						}
					}
					else
					{
						list = this.bllUserInfos.GetModelList(this.strWhere + string.Format(" and TName='{0}'", dataRow[this.strTName]));
						if (list.Count < 1)
						{
							stringBuilder.Append(string.Format("<li>教师:{0}不存在!</li>", dataRow[this.strTName]));
						}
					}
					if (list.Count == 1)
					{
						this.modeResearchs.ID = Guid.NewGuid();
						this.modeResearchs.TeacherNo = list[0].UserNo;
						this.modeResearchs.ColumnID = this.Area_Basic1.CurrentColumnId;
						this.modeResearchs.ColumnPath = this.Area_Basic1.CurrentColumnPath;
						this.modeResearchs.AwardsName = dataRow[this.strAwardsName].ToString();
						this.modeResearchs.ResearchName = dataRow[this.strResearchName].ToString();
						this.modeResearchs.PublishUnit = dataRow[this.strPublishUnit].ToString();
						DateTime value = default(DateTime);
						if (!DateTime.TryParse(dataRow[this.strPublishDate].ToString(), out value))
						{
							stringBuilder.Append(string.Format("<li>教师:{0}  {1}错误!</li>", dataRow[this.strTName], this.strPublishDate));
						}
						else
						{
							this.modeResearchs.PublishDate = new DateTime?(value);
							this.modeResearchs.IsFirstAuthor = (dataRow[this.strIsFirstAuthor].ToString() == "是");
							DateTime value2 = default(DateTime);
							if (!DateTime.TryParse(dataRow[this.strAwardsDate].ToString(), out value2))
							{
								stringBuilder.Append(string.Format("<li>教师:{0}  {1}错误!</li>", dataRow[this.strTName], this.strAwardsDate));
							}
							else
							{
								this.modeResearchs.AwardsDate = new DateTime?(value2);
								this.modeResearchs.AwardsDesc = dataRow[this.strAwardsDesc].ToString();
								this.modeResearchs.ToAwardsUnit = dataRow[this.strToAwardsUnit].ToString();
								this.modeResearchs.CreateDate = new DateTime?(DateTime.Now);
								this.modeResearchs.LastEditDate = new DateTime?(DateTime.Now);
								this.modeResearchs.LastEditBy = new Guid(base.UserId);
								this.modeResearchs.IsPassCity = false;
								this.modeResearchs.IsPassCounty = false;
								this.modeResearchs.IsPassProvince = false;
								this.modeResearchs.IsPassSchool = false;
								this.modeResearchs.TypeCode = JC_TeacherResearchs_list.TranslateText(dict, "66", dataRow[this.strType].ToString());
								this.modeResearchs.LeveCode = JC_TeacherResearchs_list.TranslateText(dict, "22", dataRow[this.strLeve].ToString());
								this.modeResearchs.RankCode = JC_TeacherResearchs_list.TranslateText(dict, "23", dataRow[this.strRank].ToString());
								this.modeResearchs.ID = Guid.NewGuid();
								if (this.bllResearchs.Add(this.modeResearchs))
								{
									this.iSum++;
								}
							}
						}
					}
					else if (list.Count > 1)
					{
						string text = "";
						DataRow dataRow2 = this.dtRepeat.NewRow();
						dataRow2["TName"] = list[0].TName;
						dataRow2["ColumnID"] = this.Area_Basic1.CurrentColumnId;
						dataRow2["AreaName"] = this.Area_Basic1.CurrentAreaName;
						dataRow2["AwardsName"] = dataRow[this.strAwardsName].ToString();
						dataRow2["ResearchName"] = dataRow[this.strResearchName].ToString();
						dataRow2["TypeCode"] = JC_TeacherResearchs_list.TranslateText(dict, "66", dataRow[this.strType].ToString());
						dataRow2["LeveCode"] = JC_TeacherResearchs_list.TranslateText(dict, "22", dataRow[this.strLeve].ToString());
						dataRow2["RankCode"] = (this.modeResearchs.RankCode = JC_TeacherResearchs_list.TranslateText(dict, "23", dataRow[this.strRank].ToString()));
						dataRow2["PublishUnit"] = dataRow[this.strPublishUnit].ToString();
						dataRow2["PublishDate"] = dataRow[this.strPublishDate].ToString();
						dataRow2["IsFirstAuthor"] = (dataRow[this.strIsFirstAuthor].ToString() == "是");
						dataRow2["AwardsDate"] = dataRow[this.strAwardsDate].ToString();
						dataRow2["AwardsDesc"] = dataRow[this.strAwardsDesc].ToString();
						dataRow2["ToAwardsUnit"] = dataRow[this.strToAwardsUnit].ToString();
						foreach (YunEdu.Model.UserInfos userInfos in list)
						{
							text = text + userInfos.UserNo + ",";
						}
						text = text.Substring(0, text.LastIndexOf(","));
						dataRow2["TeacherNo"] = text;
						this.dtRepeat.Rows.Add(dataRow2);
					}
				}
			}
			if (this.dtRepeat.Rows.Count > 0)
			{
				this.ViewState["Repeat"] = this.dtRepeat;
				this.ViewState["Message"] = stringBuilder.ToString();
				this.ViewState["iSum"] = this.iSum;
			}
			return stringBuilder.ToString();
		}

		// Token: 0x06000C17 RID: 3095 RVA: 0x00107FB4 File Offset: 0x001061B4
		private static string TranslateText(DataTable dict, string typeId, string text)
		{
			dict.DefaultView.RowFilter = string.Format("DictTypeId={0} and DictText='{1}'", typeId, text);
			string result = string.Empty;
			if (dict.DefaultView.Count > 0)
			{
				result = dict.DefaultView.ToTable().Rows[0]["DictValue"].ToString();
			}
			else
			{
				result = text;
			}
			return result;
		}

		// Token: 0x06000C18 RID: 3096 RVA: 0x00108018 File Offset: 0x00106218
		private void BindReapter()
		{
			if (this.dtRepeat != null && this.dtRepeat.Rows.Count > 0)
			{
				this.gvRepeat.DataSource = this.dtRepeat;
				this.gvRepeat.DataBind();
				this.tname_repeat.Visible = true;
			}
		}

		// Token: 0x06000C19 RID: 3097 RVA: 0x00108068 File Offset: 0x00106268
		protected void btnConfirm_Click(object sender, EventArgs e)
		{
			StringBuilder stringBuilder = new StringBuilder();
			if (this.ViewState["Repeat"] != null)
			{
				this.dtRepeat = (this.ViewState["Repeat"] as DataTable);
			}
			if (this.Area_Basic1.CurrentLevel < 4)
			{
				this.lblMessage.Text = "请选择学校!";
				return;
			}
			foreach (object obj in this.gvRepeat.Rows)
			{
				GridViewRow gridViewRow = (GridViewRow)obj;
				DropDownList dropDownList = gridViewRow.FindControl("ddlRepeatTeacher") as DropDownList;
				string selectedValue = dropDownList.SelectedValue;
				DataRow dataRow = this.dtRepeat.Select(string.Format("TeacherNo like '%{0}%'", selectedValue))[0];
				this.modeResearchs.ID = Guid.NewGuid();
				this.modeResearchs.TeacherNo = selectedValue;
				this.modeResearchs.ColumnID = this.Area_Basic1.CurrentColumnId;
				this.modeResearchs.ColumnPath = this.Area_Basic1.CurrentColumnPath;
				this.modeResearchs.AwardsName = dataRow["AwardsName"].ToString();
				this.modeResearchs.ResearchName = dataRow["ResearchName"].ToString();
				this.modeResearchs.PublishUnit = dataRow["PublishUnit"].ToString();
				DateTime value = default(DateTime);
				if (!DateTime.TryParse(dataRow["PublishDate"].ToString(), out value))
				{
					stringBuilder.Append(string.Format("<li>教师:{0}{1}错误!</li>", dataRow["TName"], this.strPublishDate));
				}
				else
				{
					this.modeResearchs.PublishDate = new DateTime?(value);
					this.modeResearchs.IsFirstAuthor = Convert.ToBoolean(dataRow["IsFirstAuthor"]);
					DateTime value2 = default(DateTime);
					if (!DateTime.TryParse(dataRow["PublishDate"].ToString(), out value2))
					{
						stringBuilder.Append(string.Format("<li>教师:{0}{1}错误!</li>", dataRow["TName"], this.strAwardsDate));
					}
					else
					{
						this.modeResearchs.AwardsDate = new DateTime?(value2);
						this.modeResearchs.AwardsDesc = dataRow["AwardsDesc"].ToString();
						this.modeResearchs.ToAwardsUnit = dataRow["ToAwardsUnit"].ToString();
						this.modeResearchs.CreateDate = new DateTime?(DateTime.Now);
						this.modeResearchs.LastEditDate = new DateTime?(DateTime.Now);
						this.modeResearchs.LastEditBy = new Guid(base.UserId);
						this.modeResearchs.IsPassCity = false;
						this.modeResearchs.IsPassCounty = false;
						this.modeResearchs.IsPassProvince = false;
						this.modeResearchs.IsPassSchool = false;
						this.modeResearchs.TypeCode = dataRow["TypeCode"].ToString();
						this.modeResearchs.LeveCode = dataRow["LeveCode"].ToString();
						this.modeResearchs.RankCode = dataRow["RankCode"].ToString();
						this.modeResearchs.ID = Guid.NewGuid();
						if (this.bllResearchs.Add(this.modeResearchs))
						{
							this.iSum++;
						}
					}
				}
			}
			if (this.gvRepeat.Rows.Count > 0)
			{
				if (this.ViewState["iSum"] != null)
				{
					this.iSum = Convert.ToInt32(this.ViewState["iSum"]) + this.iSum;
				}
				if (this.ViewState["Message"] != null)
				{
					this.lblMessage.Text = this.ViewState["Message"] + string.Format("<li>导入成功:{0}条数据!", this.iSum);
					return;
				}
				this.lblMessage.Text = string.Format("<li>导入成功:{0}条数据!", this.iSum);
			}
		}

		// Token: 0x06000C1A RID: 3098 RVA: 0x001084C0 File Offset: 0x001066C0
		protected void gvRepeat_RowDataBound(object sender, GridViewRowEventArgs e)
		{
			try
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
			catch (Exception)
			{
				throw;
			}
		}

		// Token: 0x06000C1B RID: 3099 RVA: 0x00108564 File Offset: 0x00106764
		protected void btnDownloadResearchs_Click(object sender, EventArgs e)
		{
			base.Response.Clear();
			base.Response.ContentType = "application/x-zip-compressed";
			base.Response.AddHeader("Content-Disposition", "attachment;filename=" + HttpUtility.UrlEncode("教师科研模板.xls", Encoding.UTF8));
			string filename = base.Server.MapPath("/Admin/jc_infos/templates/教师科研模板.xls");
			base.Response.TransmitFile(filename);
		}

		// Token: 0x06000C1C RID: 3100 RVA: 0x001085D4 File Offset: 0x001067D4
		protected void btnCheck_Click(object sender, EventArgs e)
		{
			int num = 0;
			int num2 = 0;
			string empty = string.Empty;
			for (int i = 0; i < this.gvData.Rows.Count; i++)
			{
				string value = ((HiddenField)this.gvData.Rows[i].FindControl("hfldId")).Value;
				CheckBox checkBox = (CheckBox)this.gvData.Rows[i].FindControl("chkItem1");
				if (checkBox.Checked)
				{
					YunEdu.Model.JC_TeacherResearchs model = this.bllResearchs.GetModel(new Guid(value));
					if (model != null)
					{
						if (base.RoleLevel.Contains(4.ToString()))
						{
							model.IsPassSchool = true;
							model.SchoolPassTime = new DateTime?(DateTime.Now);
						}
						else if (base.RoleLevel.Contains(3.ToString()))
						{
							if (model.IsPassSchool)
							{
								model.IsPassCounty = true;
								model.CountyPassTime = new DateTime?(DateTime.Now);
							}
							else
							{
								num2 = 1;
							}
						}
						else if (base.RoleLevel.Contains(2.ToString()))
						{
							if (model.IsPassCounty)
							{
								model.IsPassCity = true;
								model.CitylPassTime = new DateTime?(DateTime.Now);
							}
							else
							{
								num2 = 1;
							}
						}
						else if (base.RoleLevel.Contains(1.ToString()))
						{
							if (model.IsPassCity)
							{
								model.IsPassProvince = true;
								model.ProvincePassTime = new DateTime?(DateTime.Now);
							}
							else
							{
								num2 = 1;
							}
						}
						if ((base.RoleLevel.Contains(4.ToString()) || base.RoleLevel.Contains(3.ToString()) || base.RoleLevel.Contains(2.ToString()) || base.RoleLevel.Contains(1.ToString())) && this.bllResearchs.Update(model))
						{
							if (num2 == 0)
							{
								num++;
								num2 = 0;
							}
						}
						else
						{
							MessageBox.Show(this, "审核失败!");
						}
					}
				}
			}
			this.lblMessage.Text = "审核成功" + num + "条";
			this.Bind();
		}

		// Token: 0x0400199E RID: 6558
		private DataSet ds = new DataSet();

		// Token: 0x0400199F RID: 6559
		private string strWhere = string.Empty;

		// Token: 0x040019A0 RID: 6560
		private AdminCommon ac = new AdminCommon();

		// Token: 0x040019A1 RID: 6561
		private YunEdu.BLL.UserInfos bllUserInfos = new YunEdu.BLL.UserInfos();

		// Token: 0x040019A2 RID: 6562
		private YunEdu.Model.JC_TeacherResearchs modeResearchs = new YunEdu.Model.JC_TeacherResearchs();

		// Token: 0x040019A3 RID: 6563
		private YunEdu.BLL.JC_TeacherResearchs bllResearchs = new YunEdu.BLL.JC_TeacherResearchs();

		// Token: 0x040019A4 RID: 6564
		private YunEdu.BLL.BM_Areas bllArea = new YunEdu.BLL.BM_Areas();

		// Token: 0x040019A5 RID: 6565
		private YunEdu.Model.BM_Areas modelArea = new YunEdu.Model.BM_Areas();

		// Token: 0x040019A6 RID: 6566
		private int iSum;

		// Token: 0x040019A7 RID: 6567
		private DataTable dtRepeat = new DataTable();

		// Token: 0x040019A8 RID: 6568
		public string _strMenuId;

		// Token: 0x040019A9 RID: 6569
		private string strTName = "姓名";

		// Token: 0x040019AA RID: 6570
		private string strResearchName = "科研名称";

		// Token: 0x040019AB RID: 6571
		private string strType = "教师获奖类别";

		// Token: 0x040019AC RID: 6572
		private string strLeve = "获奖级别";

		// Token: 0x040019AD RID: 6573
		private string strRank = "获奖等级";

		// Token: 0x040019AE RID: 6574
		private string strPublishUnit = "发表单位";

		// Token: 0x040019AF RID: 6575
		private string strPublishDate = "发表时间";

		// Token: 0x040019B0 RID: 6576
		private string strAwardsName = "获奖名称";

		// Token: 0x040019B1 RID: 6577
		private string strIsFirstAuthor = "是否第一作者";

		// Token: 0x040019B2 RID: 6578
		private string strAwardsDate = "获奖日期";

		// Token: 0x040019B3 RID: 6579
		private string strAwardsDesc = "获奖概要";

		// Token: 0x040019B4 RID: 6580
		private string strToAwardsUnit = "授奖单位";

		// Token: 0x040019B5 RID: 6581
		private DataTable dtType = new YunEdu.BLL.Site_DictType().GetAllList().Tables[0];

		// Token: 0x040019B6 RID: 6582
		protected HtmlForm form1;

		// Token: 0x040019B7 RID: 6583
		protected Panel pnlButtons;

		// Token: 0x040019B8 RID: 6584
		protected Panel pnlAdminTop;

		// Token: 0x040019B9 RID: 6585
		protected Area_Basic Area_Basic1;

		// Token: 0x040019BA RID: 6586
		protected TextBox txtAreaName;

		// Token: 0x040019BB RID: 6587
		protected TextBox txtStart;

		// Token: 0x040019BC RID: 6588
		protected TextBox txtEnd;

		// Token: 0x040019BD RID: 6589
		protected DropDownList ddlLeve;

		// Token: 0x040019BE RID: 6590
		protected DropDownList ddlType;

		// Token: 0x040019BF RID: 6591
		protected DropDownList ddlRank;

		// Token: 0x040019C0 RID: 6592
		protected TextBox txtKeywords;

		// Token: 0x040019C1 RID: 6593
		protected Button btnSearch;

		// Token: 0x040019C2 RID: 6594
		protected Button btnOpen;

		// Token: 0x040019C3 RID: 6595
		protected Button btnDelete;

		// Token: 0x040019C4 RID: 6596
		protected Button btnAdd;

		// Token: 0x040019C5 RID: 6597
		protected Button btnCheck;

		// Token: 0x040019C6 RID: 6598
		protected Panel pnlImpotResearchs;

		// Token: 0x040019C7 RID: 6599
		protected FileUpload fupScore;

		// Token: 0x040019C8 RID: 6600
		protected Button btnImpotResearchs;

		// Token: 0x040019C9 RID: 6601
		protected Button btnDownloadTeacher;

		// Token: 0x040019CA RID: 6602
		protected HtmlGenericControl tname_repeat;

		// Token: 0x040019CB RID: 6603
		protected GridView gvRepeat;

		// Token: 0x040019CC RID: 6604
		protected Button btnConfirm;

		// Token: 0x040019CD RID: 6605
		protected GridView gvData;

		// Token: 0x040019CE RID: 6606
		protected Panel pnlPage;

		// Token: 0x040019CF RID: 6607
		protected AspNetPager AspNetPager1;

		// Token: 0x040019D0 RID: 6608
		protected Label lblMessage;
	}
}
