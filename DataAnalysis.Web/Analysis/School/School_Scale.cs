using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using DataAnalysis.BLL;
using XYArea.Basic;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Common;
using YunEdu.Common.DEncrypt;
using YunEdu.Model;

namespace DataAnalysis.Web.Analysis.School
{
	// Token: 0x02000013 RID: 19
	public class School_Scale : AdminCommonJC
	{
		// Token: 0x0600006D RID: 109 RVA: 0x0000B614 File Offset: 0x00009814
		protected void Page_Load(object sender, EventArgs e)
		{
			if (!base.RoleLevel.Contains(3.ToString()))
			{
				throw new Exception("无访问权限！");
			}
			this._purl = DESEncrypt.Encrypt(base.Request.Url.PathAndQuery);
			this._menuId = base.Request.QueryString["MenuId"];
			if (!base.IsPostBack)
			{
				this.Area_Basic.DefaultColumnPath = base.modelAreaUser.ColumnPath;
				YunEdu.BLL.Site_Dictionary site_Dictionary = new YunEdu.BLL.Site_Dictionary();
				DataTable dt = site_Dictionary.GetList("DictTypeId in (32,92)").Tables[0];
				GetRecordByPageOrder.BindDropDownList(this.ddlEduTypeCode, dt, 32, "请选择", "");
				GetRecordByPageOrder.BindDropDownList(this.ddlEduStageCode, dt, 92, "请选择", "");
				this.BindData();
			}
		}

		// Token: 0x0600006E RID: 110 RVA: 0x0000B6F8 File Offset: 0x000098F8
		private void BindData()
		{
			DataTable dataTable = new DataTable();
			dataTable.Columns.AddRange(new DataColumn[]
			{
				new DataColumn("AreaType"),
				new DataColumn("ColumnId"),
				new DataColumn("AreaName"),
				new DataColumn("StudentCount"),
				new DataColumn("TeacherCount"),
				new DataColumn("SchoolCount")
			});
			this.GetWhere();
			School school = new School();
			StudentCount studentCount = new StudentCount();
			TeacherCount teacherCount = new TeacherCount();
			DataSet underSchools = school.GetUnderSchools(base.modelAreaUser.ColumnID, this._strWhere);
			if (underSchools != null && underSchools.Tables.Count > 0 && underSchools.Tables[0].Rows.Count > 0)
			{
				DataRow dataRow = dataTable.NewRow();
				dataRow["AreaType"] = "2";
				dataRow["ColumnId"] = base.modelAreaUser.ColumnID;
				dataRow["AreaName"] = "县直属";
				dataRow["SchoolCount"] = underSchools.Tables[0].Rows.Count;
				int num = 0;
				int num2 = 0;
				foreach (object obj in underSchools.Tables[0].Rows)
				{
					DataRow dataRow2 = (DataRow)obj;
					string str = dataRow2["ColumnId"].ToString();
					num2 += this.bll_userInfos.GetCountByStr("ColumnId=" + str);
					num += this.bll_student.GetRecordCount("ColumnId=" + str);
				}
				dataRow["TeacherCount"] = num2;
				dataRow["StudentCount"] = num;
				dataTable.Rows.Add(dataRow);
			}
			this.gvAreas.DataSource = dataTable;
			this.gvAreas.DataBind();
		}

		// Token: 0x0600006F RID: 111 RVA: 0x0000B964 File Offset: 0x00009B64
		private void GetWhere()
		{
			List<string> list = new List<string>();
			this._strWhere += " and a.IsDelete=0";
			if (this.Area_Basic.CurrentColumnId != null)
			{
				this.modelArea = this.bllArea.GetModel(this.Area_Basic.CurrentColumnId.Value);
				if (this.modelArea != null)
				{
					this._strWhere = this._strWhere + " and ( a.columnpath+'|' like '" + this.modelArea.ColumnPath + "|%' ) ";
					list.Add(this.modelArea.AreaName);
					this.hidCurrentColumnId.Value = this.modelArea.ColumnID.ToString();
				}
			}
			if (!string.IsNullOrEmpty(this.ddlEduTypeCode.SelectedValue))
			{
				this._strWhere = this._strWhere + " and b.EduTypeCode='" + this.ddlEduTypeCode.SelectedValue + "'";
				list.Add(this.ddlEduTypeCode.SelectedItem.Text);
				this.hidEduTypeCode.Value = this.ddlEduTypeCode.SelectedValue;
			}
			if (!string.IsNullOrEmpty(this.ddlEduStageCode.SelectedValue))
			{
				this._strWhere = this._strWhere + " and charindex('|'+'" + this.ddlEduStageCode.SelectedValue + "'+'|','|'+a.StageTypeCode+'|')>0";
				list.Add(this.ddlEduStageCode.SelectedItem.Text);
				this.hidEduStageCode.Value = this.ddlEduStageCode.SelectedValue;
			}
			if (!this.txtKeyword.Text.Trim().Equals(""))
			{
				this._strWhere = this._strWhere + " and a.areaName like '%" + DataSecurity.FilteSQLStrAll(this.txtKeyword.Text.Trim()) + "%'";
				list.Add("\"" + this.txtKeyword.Text.Trim() + "\"");
				this.hidKeyword.Value = HttpUtility.UrlEncode(this.txtKeyword.Text.Trim());
			}
			if (list.Count > 0)
			{
				this.lblTitle.Text = "按" + string.Join("、", list) + "查询结果如下";
			}
		}

		// Token: 0x06000070 RID: 112 RVA: 0x0000BBDA File Offset: 0x00009DDA
		protected void btnSearch_Click(object sender, EventArgs e)
		{
			this.BindData();
		}

		// Token: 0x0400009D RID: 157
		private YunEdu.BLL.BM_Areas bllArea = new YunEdu.BLL.BM_Areas();

		// Token: 0x0400009E RID: 158
		private YunEdu.Model.BM_Areas modelArea = new YunEdu.Model.BM_Areas();

		// Token: 0x0400009F RID: 159
		private YunEdu.BLL.JC_StudentInfos bll_student = new YunEdu.BLL.JC_StudentInfos();

		// Token: 0x040000A0 RID: 160
		private YunEdu.BLL.UserInfos bll_userInfos = new YunEdu.BLL.UserInfos();

		// Token: 0x040000A1 RID: 161
		private YunEdu.BLL.JC_ClassInfos bll_class = new YunEdu.BLL.JC_ClassInfos();

		// Token: 0x040000A2 RID: 162
		private YunEdu.BLL.Site_Dictionary bll_dictionary = new YunEdu.BLL.Site_Dictionary();

		// Token: 0x040000A3 RID: 163
		public string _purl = string.Empty;

		// Token: 0x040000A4 RID: 164
		public string _menuId = string.Empty;

		// Token: 0x040000A5 RID: 165
		private DataTable _dtStageDict = new DataTable();

		// Token: 0x040000A6 RID: 166
		private string _strWhere = " a.issub=0 and a.IsSchool=1";

		// Token: 0x040000A7 RID: 167
		protected HtmlForm form1;

		// Token: 0x040000A8 RID: 168
		protected Panel pnlSearch;

		// Token: 0x040000A9 RID: 169
		protected Area_Basic Area_Basic;

		// Token: 0x040000AA RID: 170
		protected DropDownList ddlEduTypeCode;

		// Token: 0x040000AB RID: 171
		protected DropDownList ddlEduStageCode;

		// Token: 0x040000AC RID: 172
		protected TextBox txtKeyword;

		// Token: 0x040000AD RID: 173
		protected Button btnSearch;

		// Token: 0x040000AE RID: 174
		protected Label lblTitle;

		// Token: 0x040000AF RID: 175
		protected GridView gvAreas;

		// Token: 0x040000B0 RID: 176
		protected HiddenField hidCurrentColumnId;

		// Token: 0x040000B1 RID: 177
		protected HiddenField hidEduTypeCode;

		// Token: 0x040000B2 RID: 178
		protected HiddenField hidEduStageCode;

		// Token: 0x040000B3 RID: 179
		protected HiddenField hidKeyword;
	}
}
