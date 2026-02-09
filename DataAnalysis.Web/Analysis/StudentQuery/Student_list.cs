using System;
using System.Data;
using System.Linq;
using System.Text;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using Wuqi.Webdiyer;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Common;

namespace DataAnalysis.Web.Analysis.StudentQuery
{
	// Token: 0x02000019 RID: 25
	public class Student_list : AdminCommonJC
	{
		// Token: 0x06000093 RID: 147 RVA: 0x0000DC6C File Offset: 0x0000BE6C
		protected void Page_Load(object sender, EventArgs e)
		{
			this._schoolId = base.Request.QueryString["schoolId"];
			this._gradeId = base.Request.QueryString["gradeId"];
			this._classId = base.Request.QueryString["classId"];
			this._purl = base.Request.QueryString["purl"];
			this._menuId = base.Request.QueryString["MenuId"];
			if (!string.IsNullOrEmpty(this._schoolId))
			{
				this.hidSchool.Value = this._schoolId;
				if (!base.IsPostBack)
				{
					this.BindData();
				}
				return;
			}
			throw new Exception("参数错误！");
		}

		// Token: 0x06000094 RID: 148 RVA: 0x0000DD45 File Offset: 0x0000BF45
		protected override void OnLoadComplete(EventArgs e)
		{
			base.InitControlAuthority(this);
		}

		// Token: 0x06000095 RID: 149 RVA: 0x0000DD50 File Offset: 0x0000BF50
		private void BindData()
		{
			string where = this.GetWhere();
			DataSet dataSource = new DataSet();
			int num = 0;
			int.TryParse(this.hidPageCount.Value.Trim(), out num);
			if (num < 10)
			{
				num = 10;
			}
			this.AspNetPager1.PageSize = num;
			this.AspNetPager1.RecordCount = GetRecordByPageOrder.GetCount("JC_StudentInfos a", where, null);
			dataSource = GetRecordByPageOrder.GetList("JC_StudentInfos a left join Site_Dictionary b on b.DictTypeId=27 and a.Sex=b.DictValue\r\n                 left join Site_Dictionary d on d.DictTypeId=29 and a.NationCode=d.DictValue\r\n                 left join Site_Dictionary e on e.DictTypeId=45 and a.NationalityCode=e.DictValue\r\n                 left join Site_Dictionary f on f.DictTypeId=31 and a.CardTypeCode=f.DictValue\r\n                 left join Site_Dictionary g on g.DictTypeId=33 and a.PoliticsCode=g.DictValue\r\n                 left join Site_Dictionary h on h.DictTypeId=62 and a.AttendSchoolCode=h.DictValue\r\n                 left join Site_Dictionary i on i.DictTypeId=72 and a.StatusCode=i.DictValue", this.AspNetPager1.PageSize, this.AspNetPager1.CurrentPageIndex, "a.ID,a.ColumnId,a.GradeID,a.ClassID,a.StudentCode,a.StudentName,b.DictText Sex,a.BirthDay,a.TelPhone,a.Native,h.DictText AttendSchoolCode,\r\n                 d.DictText NationCode,e.DictText NationalityCode,f.DictText CardTypeCode,a.IdCardNo,g.DictText PoliticsCode,a.RegisteredPlace,a.ToSchoolYear,CASE WHEN a.RegisterDate IS NOT NULL THEN 'true' ELSE 'false' END AS 'pass',i.DictText Status,a.StuInClassNo,a.StuInSchoolNo", where, "ID desc", null);
			this.gvStudents.DataSource = dataSource;
			this.gvStudents.DataBind();
		}

		// Token: 0x06000096 RID: 150 RVA: 0x0000DE04 File Offset: 0x0000C004
		private string GetWhere()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(string.Format(" a.ColumnPath+'|' like '{0}|%'", base.modelAreaUser.ColumnPath));
			stringBuilder.Append(" and a.ColumnId=" + this.bllArea.GetModel(int.Parse(this._schoolId)).ColumnID.ToString());
			if (!string.IsNullOrEmpty(this.hidName.Value.Trim()))
			{
				stringBuilder.AppendFormat(" and StudentName like '{0}%'", DataSecurity.FilteSQLStr(this.hidName.Value.Trim()));
			}
			if (!string.IsNullOrEmpty(this.hidStudentCode.Value.Trim()))
			{
				stringBuilder.AppendFormat(" and StudentCode='{0}'", DataSecurity.FilteSQLStr(this.hidStudentCode.Value.Trim()));
			}
			if (!string.IsNullOrEmpty(this.hidIdCardNo.Value.Trim()))
			{
				stringBuilder.AppendFormat(" and IdCardNo='{0}'", DataSecurity.FilteSQLStr(this.hidIdCardNo.Value.Trim()));
			}
			if (!string.IsNullOrEmpty(this.hidAttentSchoolCode.Value.Trim()))
			{
				stringBuilder.AppendFormat(" and AttendSchoolCode='{0}'", DataSecurity.FilteSQLStr(this.hidAttentSchoolCode.Value.Trim()));
			}
			if (!string.IsNullOrEmpty(this.hidPoliticsCode.Value.Trim()))
			{
				stringBuilder.AppendFormat(" and PoliticsCode='{0}'", DataSecurity.FilteSQLStr(this.hidPoliticsCode.Value.Trim()));
			}
			if (!string.IsNullOrEmpty(this.hidSex.Value.Trim()))
			{
				stringBuilder.AppendFormat(" and Sex='{0}'", DataSecurity.FilteSQLStr(this.hidSex.Value.Trim()));
			}
			if (!string.IsNullOrEmpty(this.hidToSchoolCode.Value.Trim()))
			{
				stringBuilder.AppendFormat(" and ToSchoolCode='{0}'", DataSecurity.FilteSQLStr(this.hidToSchoolCode.Value.Trim()));
			}
			if (!string.IsNullOrEmpty(this.hidIsOnlyChild.Value.Trim()))
			{
				stringBuilder.AppendFormat(" and IsOnlyChild={0}", DataSecurity.FilteSQLStr(this.hidIsOnlyChild.Value.Trim()));
			}
			return stringBuilder.ToString();
		}

		// Token: 0x06000097 RID: 151 RVA: 0x0000E054 File Offset: 0x0000C254
		private static string TranslateCode(DataTable dict, string typeId, string code)
		{
			string result = string.Empty;
			try
			{
				dict.DefaultView.RowFilter = string.Format("DictTypeId={0} and DictValue='{1}'", typeId, code);
				if (dict.DefaultView.Count > 0)
				{
					result = dict.DefaultView.ToTable().Rows[0]["DictText"].ToString();
				}
			}
			catch (Exception ex)
			{
				throw ex;
			}
			return result;
		}

		// Token: 0x06000098 RID: 152 RVA: 0x0000E0DC File Offset: 0x0000C2DC
		private static string TranslateText(DataTable dict, string typeId, string text)
		{
			dict.DefaultView.RowFilter = string.Format("DictTypeId={0} and DictText='{1}'", typeId, text);
			string result = string.Empty;
			if (dict.DefaultView.Count > 0)
			{
				result = dict.DefaultView.ToTable().Rows[0]["DictValue"].ToString();
			}
			return result;
		}

		// Token: 0x06000099 RID: 153 RVA: 0x0000E14C File Offset: 0x0000C34C
		private string GetViewStr(DataRowView data, string ColumnName)
		{
			string result = string.Empty;
			if (base.RoleLevel.Contains(1.ToString()) || base.RoleLevel.Contains(2.ToString()) || base.RoleLevel.Contains(3.ToString()) || base.RoleLevel.Contains(4.ToString()))
			{
				result = ((data[ColumnName] == null) ? "" : data[ColumnName].ToString());
			}
			else
			{
				result = "保密";
			}
			return result;
		}

		// Token: 0x0600009A RID: 154 RVA: 0x0000E1F0 File Offset: 0x0000C3F0
		protected void btnSearch_Click(object sender, EventArgs e)
		{
			this.AspNetPager1.CurrentPageIndex = 1;
			this.BindData();
		}

		// Token: 0x0600009B RID: 155 RVA: 0x0000E207 File Offset: 0x0000C407
		protected void AspNetPager1_PageChanged(object sender, EventArgs e)
		{
			this.BindData();
		}

		// Token: 0x0600009C RID: 156 RVA: 0x0000E214 File Offset: 0x0000C414
		protected void gvStudents_RowDataBound(object sender, GridViewRowEventArgs e)
		{
			if (e.Row.RowType == DataControlRowType.DataRow)
			{
				DataRowView data = (DataRowView)e.Row.DataItem;
				Label label = e.Row.FindControl("lblStudentCode") as Label;
				Label label2 = e.Row.FindControl("lblIdCardNo") as Label;
				label.Text = this.GetViewStr(data, "StudentCode");
				label2.Text = this.GetViewStr(data, "IdCardNo");
			}
		}

		// Token: 0x04000124 RID: 292
		private BM_Areas bllArea = new BM_Areas();

		// Token: 0x04000125 RID: 293
		public string _id = string.Empty;

		// Token: 0x04000126 RID: 294
		private string _schoolId = string.Empty;

		// Token: 0x04000127 RID: 295
		private string _gradeId = string.Empty;

		// Token: 0x04000128 RID: 296
		private string _classId = string.Empty;

		// Token: 0x04000129 RID: 297
		public string _purl = string.Empty;

		// Token: 0x0400012A RID: 298
		public string _menuId = string.Empty;

		// Token: 0x0400012B RID: 299
		protected HtmlForm form1;

		// Token: 0x0400012C RID: 300
		protected Panel pnlButtons;

		// Token: 0x0400012D RID: 301
		protected Button btnOpen;

		// Token: 0x0400012E RID: 302
		protected Button btnSearch;

		// Token: 0x0400012F RID: 303
		protected GridView gvStudents;

		// Token: 0x04000130 RID: 304
		protected AspNetPager AspNetPager1;

		// Token: 0x04000131 RID: 305
		protected Label lblMessage;

		// Token: 0x04000132 RID: 306
		protected HiddenField hidSchool;

		// Token: 0x04000133 RID: 307
		protected HiddenField hidName;

		// Token: 0x04000134 RID: 308
		protected HiddenField hidStudentCode;

		// Token: 0x04000135 RID: 309
		protected HiddenField hidIdCardNo;

		// Token: 0x04000136 RID: 310
		protected HiddenField hidAttentSchoolCode;

		// Token: 0x04000137 RID: 311
		protected HiddenField hidPoliticsCode;

		// Token: 0x04000138 RID: 312
		protected HiddenField hidSex;

		// Token: 0x04000139 RID: 313
		protected HiddenField hidToSchoolCode;

		// Token: 0x0400013A RID: 314
		protected HiddenField hidIsOnlyChild;

		// Token: 0x0400013B RID: 315
		protected HiddenField hidPageCount;
	}
}
