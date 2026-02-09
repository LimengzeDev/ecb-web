using System;
using System.Data;
using System.IO;
using System.Text;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using NPOI.HSSF.UserModel;
using NPOI.SS.UserModel;
using NPOI.SS.Util;
using Wuqi.Webdiyer;
using XYArea.Class;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Common;
using YunEdu.Model;

namespace YunEdu.Web.Admin.jc_infos
{
	// Token: 0x02000154 RID: 340
	public class JC_Graduates_search : AdminCommonJC
	{
		// Token: 0x06000980 RID: 2432 RVA: 0x000CB967 File Offset: 0x000C9B67
		protected void Page_Load(object sender, EventArgs e)
		{
			if (!base.IsPostBack)
			{
				this.Area_Class1.DefaultColumnPath = base.modelAreaUser.ColumnPath;
				this.Area_Class1.IsTermEnable = true;
				this.BindDropDownList();
				this.BindStudentData();
			}
		}

		// Token: 0x06000981 RID: 2433 RVA: 0x000CB99F File Offset: 0x000C9B9F
		protected override void OnLoadComplete(EventArgs e)
		{
			base.InitControlAuthority(this);
		}

		// Token: 0x06000982 RID: 2434 RVA: 0x000CB9A8 File Offset: 0x000C9BA8
		private void BindDropDownList()
		{
			base.CheckIsHistory(false);
			YunEdu.BLL.Site_Dictionary site_Dictionary = new YunEdu.BLL.Site_Dictionary();
			DataTable dt = site_Dictionary.GetList("DictTypeId in (62,33,27,42,29,43,49,36,19)").Tables[0];
			GetRecordByPageOrder.BindDropDownList(this.ddlAttendSchoolCode, dt, 62, "全部", "");
			GetRecordByPageOrder.BindDropDownList(this.ddlPoliticsCode, dt, 33, "全部", "");
			GetRecordByPageOrder.BindDropDownList(this.ddlSex, dt, 27, "全部", "");
			GetRecordByPageOrder.BindDropDownList(this.ddlToSchoolCode, dt, 42, "全部", "");
			GetRecordByPageOrder.BindDropDownList(this.ddlNationCode, dt, 29, "全部", "");
			GetRecordByPageOrder.BindDropDownList(this.ddlStudentSourceCode, dt, 43, "全部", "");
			GetRecordByPageOrder.BindDropDownList(this.ddlGATQW, dt, 49, "全部", "");
			GetRecordByPageOrder.BindDropDownList(this.ddlBloodTypeCode, dt, 36, "全部", "");
			GetRecordByPageOrder.BindDropDownList(this.ddlWithClassCode, dt, 19, "全部", "");
		}

		// Token: 0x06000983 RID: 2435 RVA: 0x000CBAB4 File Offset: 0x000C9CB4
		private string GetWhere()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("a.IsGraduation=1");
			if (!string.IsNullOrEmpty(this.txtName.Text.Trim()))
			{
				stringBuilder.Append(" and ");
				stringBuilder.AppendFormat("a.StudentName like '{0}%'", DataSecurity.FilteSQLStrAll(this.txtName.Text.Trim()));
			}
			if (!string.IsNullOrEmpty(this.txtStudentCode.Text.Trim()))
			{
				stringBuilder.Append(" and ");
				stringBuilder.AppendFormat("a.StudentCode = '{0}'", DataSecurity.FilteSQLStrAll(this.txtStudentCode.Text.Trim()));
			}
			if (!string.IsNullOrEmpty(this.txtIdCardNo.Text.Trim()))
			{
				stringBuilder.Append(" and ");
				stringBuilder.AppendFormat("a.IdCardNo = '{0}'", DataSecurity.FilteSQLStrAll(this.txtIdCardNo.Text.Trim()));
			}
			if (!string.IsNullOrEmpty(this.ddlAttendSchoolCode.SelectedValue))
			{
				stringBuilder.Append(" and ");
				stringBuilder.AppendFormat("a.AttendSchoolCode = '{0}'", DataSecurity.FilteSQLStrAll(this.ddlAttendSchoolCode.SelectedValue));
			}
			if (!string.IsNullOrEmpty(this.ddlPoliticsCode.SelectedValue))
			{
				stringBuilder.Append(" and ");
				stringBuilder.AppendFormat("a.PoliticsCode = '{0}'", DataSecurity.FilteSQLStrAll(this.ddlPoliticsCode.SelectedValue));
			}
			if (!string.IsNullOrEmpty(this.ddlSex.SelectedValue))
			{
				stringBuilder.Append(" and ");
				stringBuilder.AppendFormat("a.Sex = '{0}'", DataSecurity.FilteSQLStrAll(this.ddlSex.SelectedValue));
			}
			if (!string.IsNullOrEmpty(this.ddlToSchoolCode.SelectedValue))
			{
				stringBuilder.Append(" and ");
				stringBuilder.AppendFormat("a.ToSchoolCode = '{0}'", DataSecurity.FilteSQLStrAll(this.ddlToSchoolCode.SelectedValue));
			}
			if (!string.IsNullOrEmpty(this.ddlIsOnlyChild.SelectedValue))
			{
				stringBuilder.Append(" and ");
				stringBuilder.AppendFormat("a.IsOnlyChild = '{0}'", DataSecurity.FilteSQLStrAll(this.ddlIsOnlyChild.SelectedValue));
			}
			if (!string.IsNullOrEmpty(this.ddlNationCode.SelectedValue))
			{
				stringBuilder.Append(" and ");
				stringBuilder.AppendFormat("a.NationCode = '{0}'", DataSecurity.FilteSQLStrAll(this.ddlNationCode.SelectedValue));
			}
			if (!string.IsNullOrEmpty(this.ddlStudentSourceCode.SelectedValue))
			{
				stringBuilder.Append(" and ");
				stringBuilder.AppendFormat("a.StudentSourceCode = '{0}'", DataSecurity.FilteSQLStrAll(this.ddlStudentSourceCode.SelectedValue));
			}
			if (!string.IsNullOrEmpty(this.txtToSchoolYear.Text.Trim()))
			{
				stringBuilder.Append(" and ");
				stringBuilder.AppendFormat("a.ToSchoolYear = convert(datetime,'{0}')", DataSecurity.FilteSQLStrAll(this.txtToSchoolYear.Text.Trim()));
			}
			if (!string.IsNullOrEmpty(this.ddlGATQW.SelectedValue))
			{
				stringBuilder.Append(" and ");
				stringBuilder.AppendFormat("a.GATQW = '{0}'", DataSecurity.FilteSQLStrAll(this.ddlGATQW.SelectedValue));
			}
			if (!string.IsNullOrEmpty(this.ddlBloodTypeCode.SelectedValue))
			{
				stringBuilder.Append(" and ");
				stringBuilder.AppendFormat("a.BloodTypeCode = '{0}'", DataSecurity.FilteSQLStrAll(this.ddlBloodTypeCode.SelectedValue));
			}
			if (!string.IsNullOrEmpty(this.ddlWithClassCode.SelectedValue))
			{
				stringBuilder.Append(" and ");
				stringBuilder.AppendFormat("a.WithClassCode = '{0}'", DataSecurity.FilteSQLStrAll(this.ddlWithClassCode.SelectedValue));
			}
			if (!string.IsNullOrEmpty(this.ddlIsOrphan.SelectedValue))
			{
				stringBuilder.Append(" and ");
				stringBuilder.AppendFormat("a.IsOrphan = '{0}'", DataSecurity.FilteSQLStrAll(this.ddlIsOrphan.SelectedValue));
			}
			if (!string.IsNullOrEmpty(this.Area_Class1.CurrentColumnPath))
			{
				stringBuilder.AppendFormat(" and a.ColumnPath+'|' like '{0}|%'", this.Area_Class1.CurrentColumnPath);
			}
			if (!string.IsNullOrEmpty(this.Area_Class1.TermId))
			{
				stringBuilder.AppendFormat(" and a.SchoolYear='{0}'", this.Area_Class1.SelectedSchoolYear);
			}
			if (!string.IsNullOrEmpty(this.Area_Class1.GradeId))
			{
				stringBuilder.AppendFormat(" and a.GradeId='{0}'", this.Area_Class1.GradeId);
			}
			if (!string.IsNullOrEmpty(this.Area_Class1.ClassId))
			{
				stringBuilder.AppendFormat(" and a.ClassId='{0}'", this.Area_Class1.ClassId);
			}
			return stringBuilder.ToString();
		}

		// Token: 0x06000984 RID: 2436 RVA: 0x000CBF0C File Offset: 0x000CA10C
		private void BindStudentData()
		{
			base.CheckIsHistory(this.Area_Class1.IsHistory);
			string where = this.GetWhere();
			DataSet dataSource = new DataSet();
			this.AspNetPager1.RecordCount = GetRecordByPageOrder.GetCount("JC_StudentInfos a", where, null);
			dataSource = GetRecordByPageOrder.GetList("JC_StudentInfos a left join Site_Dictionary b on b.DictTypeId=27 and a.Sex=b.DictValue\r\n                 left join Site_Dictionary d on d.DictTypeId=29 and a.NationCode=d.DictValue\r\n                 left join Site_Dictionary e on e.DictTypeId=45 and a.NationalityCode=e.DictValue\r\n                 left join Site_Dictionary f on f.DictTypeId=31 and a.CardTypeCode=f.DictValue\r\n                 left join Site_Dictionary g on g.DictTypeId=33 and a.PoliticsCode=g.DictValue\r\n                 left join Site_Dictionary h on h.DictTypeId=62 and a.AttendSchoolCode=h.DictValue\r\n                 left join Site_Dictionary i on i.DictTypeId=42 and a.ToSchoolCode=i.DictValue\r\n                 left join Site_Dictionary j on j.DictTypeId=49 and a.GATQW=j.DictValue", this.AspNetPager1.PageSize, this.AspNetPager1.CurrentPageIndex, "a.ID,a.ColumnId,a.GradeID,a.ClassID,a.StudentCode,a.StudentName,b.DictText Sex,a.BirthDay,a.Native,h.DictText AttendSchoolCode,i.DictText ToSchoolCode,j.DictText GATQW,a.GraduationDesc,\r\n                 d.DictText NationCode,e.DictText NationalityCode,f.DictText CardTypeCode,a.IdCardNo,g.DictText PoliticsCode,a.RegisteredPlace,a.ToSchoolYear,CASE WHEN a.RegisterDate IS NOT NULL THEN 'true' ELSE 'false' END AS 'pass'", where, "ID desc", null);
			this.gvStudents.DataSource = dataSource;
			this.gvStudents.DataBind();
		}

		// Token: 0x06000985 RID: 2437 RVA: 0x000CBF94 File Offset: 0x000CA194
		public static void ExportEasy(DataTable dtSource, string strFileName, string rootPath, DataTable dict)
		{
			YunEdu.BLL.JC_GradeInfos jc_GradeInfos = new YunEdu.BLL.JC_GradeInfos();
			YunEdu.Model.JC_GradeInfos jc_GradeInfos2 = new YunEdu.Model.JC_GradeInfos();
			YunEdu.BLL.JC_ClassInfos jc_ClassInfos = new YunEdu.BLL.JC_ClassInfos();
			YunEdu.Model.JC_ClassInfos jc_ClassInfos2 = new YunEdu.Model.JC_ClassInfos();
			HSSFWorkbook hssfworkbook = new HSSFWorkbook();
			HSSFCellStyle hssfcellStyle = (HSSFCellStyle)hssfworkbook.CreateCellStyle();
			hssfcellStyle.BorderBottom = NPOI.SS.UserModel.BorderStyle.THIN;
			hssfcellStyle.BorderLeft = NPOI.SS.UserModel.BorderStyle.THIN;
			hssfcellStyle.BorderRight = NPOI.SS.UserModel.BorderStyle.THIN;
			hssfcellStyle.BorderTop = NPOI.SS.UserModel.BorderStyle.THIN;
			hssfcellStyle.VerticalAlignment = VerticalAlignment.CENTER;
			hssfcellStyle.Alignment = HorizontalAlignment.CENTER;
			HSSFCellStyle hssfcellStyle2 = (HSSFCellStyle)hssfworkbook.CreateCellStyle();
			hssfcellStyle2.BorderBottom = NPOI.SS.UserModel.BorderStyle.THIN;
			hssfcellStyle2.BorderLeft = NPOI.SS.UserModel.BorderStyle.THIN;
			hssfcellStyle2.BorderRight = NPOI.SS.UserModel.BorderStyle.THIN;
			hssfcellStyle2.BorderTop = NPOI.SS.UserModel.BorderStyle.THIN;
			hssfcellStyle2.VerticalAlignment = VerticalAlignment.CENTER;
			hssfcellStyle2.Alignment = HorizontalAlignment.LEFT;
			for (int i = 0; i < dtSource.Rows.Count; i++)
			{
				HSSFSheet hssfsheet = (HSSFSheet)hssfworkbook.CreateSheet("Sheet" + (i + 1).ToString());
				hssfsheet.SetColumnWidth(0, 2048);
				hssfsheet.SetColumnWidth(1, 7424);
				hssfsheet.SetColumnWidth(2, 2048);
				hssfsheet.SetColumnWidth(3, 6912);
				hssfsheet.SetColumnWidth(4, 2048);
				hssfsheet.SetColumnWidth(5, 7424);
				hssfsheet.SetColumnWidth(6, 2048);
				hssfsheet.SetColumnWidth(7, 6912);
				HSSFRow hssfrow = (HSSFRow)hssfsheet.CreateRow(0);
				HSSFRow hssfrow2 = (HSSFRow)hssfsheet.CreateRow(1);
				JC_Graduates_search.CreateCellCustom(hssfrow, hssfcellStyle, hssfcellStyle2, true, true);
				JC_Graduates_search.CreateCellCustom(hssfrow2, hssfcellStyle, hssfcellStyle2, true, true);
				hssfrow.GetCell(0).SetCellValue("学生信息表");
				hssfrow.Height = 440;
				hssfsheet.AddMergedRegion(new CellRangeAddress(0, 0, 0, 7));
				hssfrow2.GetCell(0).SetCellValue("学校名称：");
				hssfsheet.AddMergedRegion(new CellRangeAddress(1, 1, 0, 7));
				HSSFCellStyle hssfcellStyle3 = (HSSFCellStyle)hssfworkbook.CreateCellStyle();
				hssfcellStyle3.VerticalAlignment = VerticalAlignment.CENTER;
				hssfcellStyle3.Alignment = HorizontalAlignment.CENTER;
				HSSFFont hssffont = (HSSFFont)hssfworkbook.CreateFont();
				hssffont.FontHeight = 400.0;
				hssffont.Boldweight = 700;
				hssfcellStyle3.SetFont(hssffont);
				hssfrow.GetCell(0).CellStyle = hssfcellStyle3;
				HSSFCellStyle hssfcellStyle4 = (HSSFCellStyle)hssfworkbook.CreateCellStyle();
				hssfcellStyle4.VerticalAlignment = VerticalAlignment.CENTER;
				hssfcellStyle4.Alignment = HorizontalAlignment.CENTER;
				hssfcellStyle4.Alignment = HorizontalAlignment.LEFT;
				hssfrow2.GetCell(0).CellStyle = hssfcellStyle4;
				HSSFRow hssfrow3 = (HSSFRow)hssfsheet.CreateRow(2);
				HSSFCell hssfcell = (HSSFCell)hssfrow3.CreateCell(0);
				hssfcell.SetCellValue("编号");
				HSSFCell hssfcell2 = (HSSFCell)hssfrow3.CreateCell(1);
				hssfcell2.SetCellValue("项目名称");
				HSSFCell hssfcell3 = (HSSFCell)hssfrow3.CreateCell(2);
				hssfcell3.SetCellValue("单位");
				HSSFCell hssfcell4 = (HSSFCell)hssfrow3.CreateCell(3);
				hssfcell4.SetCellValue("基础数据");
				HSSFCell hssfcell5 = (HSSFCell)hssfrow3.CreateCell(4);
				hssfcell5.SetCellValue("编号");
				HSSFCell hssfcell6 = (HSSFCell)hssfrow3.CreateCell(5);
				hssfcell6.SetCellValue("项目名称");
				HSSFCell hssfcell7 = (HSSFCell)hssfrow3.CreateCell(6);
				hssfcell7.SetCellValue("单位");
				HSSFCell hssfcell8 = (HSSFCell)hssfrow3.CreateCell(7);
				hssfcell8.SetCellValue("基础数据");
				hssfcell.CellStyle = (hssfcell2.CellStyle = (hssfcell3.CellStyle = (hssfcell4.CellStyle = (hssfcell5.CellStyle = (hssfcell6.CellStyle = (hssfcell7.CellStyle = (hssfcell8.CellStyle = hssfcellStyle)))))));
				HSSFRow hssfrow4 = (HSSFRow)hssfsheet.CreateRow(3);
				JC_Graduates_search.CreateCellCustom(hssfrow4, hssfcellStyle, hssfcellStyle2, false, false);
				hssfsheet.AddMergedRegion(new CellRangeAddress(3, 3, 0, 7));
				hssfrow4.GetCell(0).SetCellValue("学生个人基础信息");
				HSSFRow hssfrow5 = (HSSFRow)hssfsheet.CreateRow(4);
				JC_Graduates_search.CreateCellCustom(hssfrow5, hssfcellStyle, hssfcellStyle2, false, false);
				hssfrow5.GetCell(0).SetCellValue("1");
				hssfrow5.GetCell(1).SetCellValue("姓名★");
				hssfrow5.GetCell(3).SetCellValue(dtSource.Rows[i]["StudentName"].ToString());
				hssfrow5.GetCell(4).SetCellValue("8");
				hssfrow5.GetCell(5).SetCellValue("身份证件类型★");
				hssfrow5.GetCell(7).SetCellValue(JC_Graduates_search.TranslateCode(dict, "31", dtSource.Rows[i]["CardTypeCode"].ToString()));
				HSSFRow hssfrow6 = (HSSFRow)hssfsheet.CreateRow(5);
				JC_Graduates_search.CreateCellCustom(hssfrow6, hssfcellStyle, hssfcellStyle2, false, false);
				hssfrow6.GetCell(0).SetCellValue("2");
				hssfrow6.GetCell(1).SetCellValue("性别★");
				hssfrow6.GetCell(3).SetCellValue(JC_Graduates_search.TranslateCode(dict, "27", dtSource.Rows[i]["Sex"].ToString()));
				hssfrow6.GetCell(4).SetCellValue("9");
				hssfrow6.GetCell(5).SetCellValue("身份证件号");
				hssfrow6.GetCell(7).SetCellValue(dtSource.Rows[i]["IdCardNo"].ToString());
				HSSFRow hssfrow7 = (HSSFRow)hssfsheet.CreateRow(6);
				JC_Graduates_search.CreateCellCustom(hssfrow7, hssfcellStyle, hssfcellStyle2, false, false);
				hssfrow7.GetCell(0).SetCellValue("3");
				hssfrow7.GetCell(1).SetCellValue("出生日期★");
				if (!string.IsNullOrEmpty(dtSource.Rows[i]["BirthDay"].ToString()))
				{
					hssfrow7.GetCell(3).SetCellValue(Convert.ToDateTime(dtSource.Rows[i]["BirthDay"].ToString()).ToString("yyyy-MM-dd"));
				}
				hssfrow7.GetCell(4).SetCellValue("10");
				hssfrow7.GetCell(5).SetCellValue("港澳台侨外★");
				hssfrow7.GetCell(7).SetCellValue(JC_Graduates_search.TranslateCode(dict, "49", dtSource.Rows[i]["GATQW"].ToString()));
				HSSFRow hssfrow8 = (HSSFRow)hssfsheet.CreateRow(7);
				JC_Graduates_search.CreateCellCustom(hssfrow8, hssfcellStyle, hssfcellStyle2, false, false);
				hssfrow8.GetCell(0).SetCellValue("4");
				hssfrow8.GetCell(1).SetCellValue("出生地★");
				hssfrow8.GetCell(3).SetCellValue(JC_Graduates_search.TranslateCode(dict, "50", dtSource.Rows[i]["AreaCode"].ToString()));
				hssfrow8.GetCell(4).SetCellValue("11");
				hssfrow8.GetCell(5).SetCellValue("政治面貌");
				hssfrow8.GetCell(7).SetCellValue(JC_Graduates_search.TranslateCode(dict, "33", dtSource.Rows[i]["PoliticsCode"].ToString()));
				HSSFRow hssfrow9 = (HSSFRow)hssfsheet.CreateRow(8);
				JC_Graduates_search.CreateCellCustom(hssfrow9, hssfcellStyle, hssfcellStyle2, false, false);
				hssfrow9.GetCell(0).SetCellValue("5");
				hssfrow9.GetCell(1).SetCellValue("籍贯★");
				hssfrow9.GetCell(3).SetCellValue(dtSource.Rows[i]["Native"].ToString());
				hssfrow9.GetCell(4).SetCellValue("12");
				hssfrow9.GetCell(5).SetCellValue("健康状况★");
				hssfrow9.GetCell(7).SetCellValue(JC_Graduates_search.TranslateCode(dict, "35", dtSource.Rows[i]["HealthStatusCode"].ToString()));
				HSSFRow hssfrow10 = (HSSFRow)hssfsheet.CreateRow(9);
				JC_Graduates_search.CreateCellCustom(hssfrow10, hssfcellStyle, hssfcellStyle2, false, false);
				hssfrow10.GetCell(0).SetCellValue("6");
				hssfrow10.GetCell(1).SetCellValue("民族★");
				hssfrow10.GetCell(3).SetCellValue(JC_Graduates_search.TranslateCode(dict, "29", dtSource.Rows[i]["NationCode"].ToString()));
				hssfrow10.GetCell(4).SetCellValue("13");
				hssfrow10.GetCell(5).SetCellValue("血型");
				hssfrow10.GetCell(7).SetCellValue(JC_Graduates_search.TranslateCode(dict, "36", dtSource.Rows[i]["BloodTypeCode"].ToString()));
				HSSFRow hssfrow11 = (HSSFRow)hssfsheet.CreateRow(10);
				JC_Graduates_search.CreateCellCustom(hssfrow11, hssfcellStyle, hssfcellStyle2, false, false);
				hssfrow11.GetCell(0).SetCellValue("7");
				hssfrow11.GetCell(1).SetCellValue("国籍/地区★");
				hssfrow11.GetCell(3).SetCellValue(JC_Graduates_search.TranslateCode(dict, "45", dtSource.Rows[i]["NationalityCode"].ToString()));
				hssfrow11.GetCell(4).SetCellValue("14");
				hssfrow11.GetCell(5).SetCellValue("照片★");
				HSSFRow hssfrow12 = (HSSFRow)hssfsheet.CreateRow(11);
				JC_Graduates_search.CreateCellCustom(hssfrow12, hssfcellStyle, hssfcellStyle2, false, false);
				hssfsheet.AddMergedRegion(new CellRangeAddress(11, 11, 0, 7));
				hssfrow12.GetCell(0).SetCellValue("学生个人辅助信息");
				HSSFRow hssfrow13 = (HSSFRow)hssfsheet.CreateRow(12);
				JC_Graduates_search.CreateCellCustom(hssfrow13, hssfcellStyle, hssfcellStyle2, false, false);
				hssfrow13.GetCell(0).SetCellValue("15");
				hssfrow13.GetCell(1).SetCellValue("姓名拼音");
				hssfrow13.GetCell(3).SetCellValue(dtSource.Rows[i]["NamePY"].ToString());
				hssfrow13.GetCell(4).SetCellValue("18");
				hssfrow13.GetCell(5).SetCellValue("户口所在地★");
				hssfrow13.GetCell(7).SetCellValue(dtSource.Rows[i]["RegisteredPlace"].ToString());
				HSSFRow hssfrow14 = (HSSFRow)hssfsheet.CreateRow(13);
				JC_Graduates_search.CreateCellCustom(hssfrow14, hssfcellStyle, hssfcellStyle2, false, false);
				hssfrow14.GetCell(0).SetCellValue("16");
				hssfrow14.GetCell(1).SetCellValue("曾用名");
				hssfrow14.GetCell(3).SetCellValue(dtSource.Rows[i]["UsedName"].ToString());
				hssfrow14.GetCell(4).SetCellValue("19");
				hssfrow14.GetCell(5).SetCellValue("户口性质★");
				hssfrow14.GetCell(7).SetCellValue(JC_Graduates_search.TranslateCode(dict, "38", dtSource.Rows[i]["RegisteredTypeCode"].ToString()));
				HSSFRow hssfrow15 = (HSSFRow)hssfsheet.CreateRow(14);
				JC_Graduates_search.CreateCellCustom(hssfrow15, hssfcellStyle, hssfcellStyle2, false, false);
				hssfrow15.GetCell(0).SetCellValue("17");
				hssfrow15.GetCell(1).SetCellValue("身份证件有效期");
				hssfrow15.GetCell(3).SetCellValue(dtSource.Rows[i]["IdCardIndate"].ToString());
				hssfrow15.GetCell(4).SetCellValue("20");
				hssfrow15.GetCell(5).SetCellValue("特长");
				hssfrow15.GetCell(7).SetCellValue(dtSource.Rows[i]["Specialty"].ToString());
				HSSFRow hssfrow16 = (HSSFRow)hssfsheet.CreateRow(15);
				JC_Graduates_search.CreateCellCustom(hssfrow16, hssfcellStyle, hssfcellStyle2, false, false);
				hssfsheet.AddMergedRegion(new CellRangeAddress(15, 15, 0, 7));
				hssfrow16.GetCell(0).SetCellValue("学生学籍基本信息");
				HSSFRow hssfrow17 = (HSSFRow)hssfsheet.CreateRow(16);
				JC_Graduates_search.CreateCellCustom(hssfrow17, hssfcellStyle, hssfcellStyle2, false, false);
				hssfrow17.GetCell(0).SetCellValue("21");
				hssfrow17.GetCell(1).SetCellValue("学籍辅号");
				hssfrow17.GetCell(3).SetCellValue(dtSource.Rows[i]["StuAssistNo"].ToString());
				hssfrow17.GetCell(4).SetCellValue("25");
				hssfrow17.GetCell(5).SetCellValue("入学年月★");
				hssfrow17.GetCell(6).SetCellValue("年/月");
				if (!string.IsNullOrEmpty(dtSource.Rows[i]["ToSchoolYear"].ToString()))
				{
					hssfrow17.GetCell(7).SetCellValue(Convert.ToDateTime(dtSource.Rows[i]["ToSchoolYear"].ToString()).ToString("yyyy/MM"));
				}
				HSSFRow hssfrow18 = (HSSFRow)hssfsheet.CreateRow(17);
				JC_Graduates_search.CreateCellCustom(hssfrow18, hssfcellStyle, hssfcellStyle2, false, false);
				hssfrow18.GetCell(0).SetCellValue("22");
				hssfrow18.GetCell(1).SetCellValue("班内学号");
				hssfrow18.GetCell(3).SetCellValue(dtSource.Rows[i]["StuInClassNo"].ToString());
				hssfrow18.GetCell(4).SetCellValue("26");
				hssfrow18.GetCell(5).SetCellValue("入学方式★");
				hssfrow18.GetCell(7).SetCellValue(JC_Graduates_search.TranslateCode(dict, "42", dtSource.Rows[i]["ToSchoolCode"].ToString()));
				HSSFRow hssfrow19 = (HSSFRow)hssfsheet.CreateRow(18);
				JC_Graduates_search.CreateCellCustom(hssfrow19, hssfcellStyle, hssfcellStyle2, false, false);
				hssfrow19.GetCell(0).SetCellValue("23");
				hssfrow19.GetCell(1).SetCellValue("年级");
				if (!string.IsNullOrEmpty(dtSource.Rows[i]["GradeID"].ToString()))
				{
					jc_GradeInfos2 = jc_GradeInfos.GetModel(new Guid(dtSource.Rows[i]["GradeID"].ToString()));
					if (jc_GradeInfos2 != null)
					{
						hssfrow19.GetCell(3).SetCellValue(jc_GradeInfos2.GradeName);
					}
				}
				hssfrow19.GetCell(4).SetCellValue("27");
				hssfrow19.GetCell(5).SetCellValue("就读方式★");
				hssfrow19.GetCell(7).SetCellValue(JC_Graduates_search.TranslateCode(dict, "62", dtSource.Rows[i]["AttendSchoolCode"].ToString()));
				HSSFRow hssfrow20 = (HSSFRow)hssfsheet.CreateRow(19);
				JC_Graduates_search.CreateCellCustom(hssfrow20, hssfcellStyle, hssfcellStyle2, false, false);
				hssfrow20.GetCell(0).SetCellValue("24");
				hssfrow20.GetCell(1).SetCellValue("班级");
				if (!string.IsNullOrEmpty(dtSource.Rows[i]["ClassID"].ToString()))
				{
					jc_ClassInfos2 = jc_ClassInfos.GetModel(new Guid(dtSource.Rows[i]["ClassID"].ToString()));
					if (jc_GradeInfos2 != null)
					{
						hssfrow20.GetCell(3).SetCellValue(jc_ClassInfos2.ClassName);
					}
				}
				hssfrow20.GetCell(4).SetCellValue("28");
				hssfrow20.GetCell(5).SetCellValue("学生来源");
				hssfrow20.GetCell(7).SetCellValue(JC_Graduates_search.TranslateCode(dict, "43", dtSource.Rows[i]["StudentSourceCode"].ToString()));
				HSSFRow hssfrow21 = (HSSFRow)hssfsheet.CreateRow(20);
				JC_Graduates_search.CreateCellCustom(hssfrow21, hssfcellStyle, hssfcellStyle2, false, false);
				hssfsheet.AddMergedRegion(new CellRangeAddress(20, 20, 0, 7));
				hssfrow21.GetCell(0).SetCellValue("学生个人联系信息");
				HSSFRow hssfrow22 = (HSSFRow)hssfsheet.CreateRow(21);
				JC_Graduates_search.CreateCellCustom(hssfrow22, hssfcellStyle, hssfcellStyle2, false, false);
				hssfrow22.GetCell(0).SetCellValue("29");
				hssfrow22.GetCell(1).SetCellValue("现住址★");
				hssfrow22.GetCell(3).SetCellValue(dtSource.Rows[i]["CurrentAddress"].ToString());
				hssfrow22.GetCell(4).SetCellValue("33");
				hssfrow22.GetCell(5).SetCellValue("邮政编码★");
				hssfrow22.GetCell(7).SetCellValue(dtSource.Rows[i]["PostalCode"].ToString());
				HSSFRow hssfrow23 = (HSSFRow)hssfsheet.CreateRow(22);
				JC_Graduates_search.CreateCellCustom(hssfrow23, hssfcellStyle, hssfcellStyle2, false, false);
				hssfrow23.GetCell(0).SetCellValue("30");
				hssfrow23.GetCell(1).SetCellValue("通信地址★");
				hssfrow23.GetCell(3).SetCellValue(dtSource.Rows[i]["CommunicateAddress"].ToString());
				hssfrow23.GetCell(4).SetCellValue("34");
				hssfrow23.GetCell(5).SetCellValue("电子信箱");
				hssfrow23.GetCell(7).SetCellValue(dtSource.Rows[i]["Email"].ToString());
				HSSFRow hssfrow24 = (HSSFRow)hssfsheet.CreateRow(23);
				JC_Graduates_search.CreateCellCustom(hssfrow24, hssfcellStyle, hssfcellStyle2, false, false);
				hssfrow24.GetCell(0).SetCellValue("31");
				hssfrow24.GetCell(1).SetCellValue("家庭地址★");
				hssfrow24.GetCell(3).SetCellValue(dtSource.Rows[i]["HomeAddress"].ToString());
				hssfrow24.GetCell(4).SetCellValue("35");
				hssfrow24.GetCell(5).SetCellValue("主页地址");
				hssfrow24.GetCell(7).SetCellValue(dtSource.Rows[i]["HomePage"].ToString());
				HSSFRow hssfrow25 = (HSSFRow)hssfsheet.CreateRow(24);
				JC_Graduates_search.CreateCellCustom(hssfrow25, hssfcellStyle, hssfcellStyle2, false, false);
				hssfrow25.GetCell(0).SetCellValue("32");
				hssfrow25.GetCell(1).SetCellValue("联系电话★");
				hssfrow25.GetCell(3).SetCellValue(dtSource.Rows[i]["TelPhone"].ToString());
				HSSFRow hssfrow26 = (HSSFRow)hssfsheet.CreateRow(25);
				JC_Graduates_search.CreateCellCustom(hssfrow26, hssfcellStyle, hssfcellStyle2, false, false);
				hssfsheet.AddMergedRegion(new CellRangeAddress(25, 25, 0, 7));
				hssfrow26.GetCell(0).SetCellValue("学生个人扩展信息");
				HSSFRow hssfrow27 = (HSSFRow)hssfsheet.CreateRow(26);
				JC_Graduates_search.CreateCellCustom(hssfrow27, hssfcellStyle, hssfcellStyle2, false, false);
				hssfrow27.GetCell(0).SetCellValue("36");
				hssfrow27.GetCell(1).SetCellValue("是否独生子女★");
				hssfrow27.GetCell(3).SetCellValue(((bool)dtSource.Rows[i]["IsOnlyChild"]) ? "是" : "否");
				hssfrow27.GetCell(4).SetCellValue("42");
				hssfrow27.GetCell(5).SetCellValue("随班就读");
				hssfrow27.GetCell(7).SetCellValue(JC_Graduates_search.TranslateCode(dict, "19", dtSource.Rows[i]["WithClassCode"].ToString()));
				HSSFRow hssfrow28 = (HSSFRow)hssfsheet.CreateRow(27);
				JC_Graduates_search.CreateCellCustom(hssfrow28, hssfcellStyle, hssfcellStyle2, false, false);
				hssfrow28.GetCell(0).SetCellValue("37");
				hssfrow28.GetCell(1).SetCellValue("是否受过学前教育★");
				hssfrow28.GetCell(3).SetCellValue(((bool)dtSource.Rows[i]["IsPreschoolEdu"]) ? "是" : "否");
				hssfrow28.GetCell(4).SetCellValue("43");
				hssfrow28.GetCell(5).SetCellValue("残疾人类型");
				hssfrow28.GetCell(7).SetCellValue(JC_Graduates_search.TranslateCode(dict, "21", dtSource.Rows[i]["DisabilityTypeCode"].ToString()));
				HSSFRow hssfrow29 = (HSSFRow)hssfsheet.CreateRow(28);
				JC_Graduates_search.CreateCellCustom(hssfrow29, hssfcellStyle, hssfcellStyle2, false, false);
				hssfrow29.GetCell(0).SetCellValue("38");
				hssfrow29.GetCell(1).SetCellValue("是否留守儿童★");
				hssfrow29.GetCell(3).SetCellValue(JC_Graduates_search.TranslateCode(dict, "44", dtSource.Rows[i]["IsLeftChildrenCode"].ToString()));
				hssfrow29.GetCell(4).SetCellValue("44");
				hssfrow29.GetCell(5).SetCellValue("是否由政府购买学位");
				hssfrow29.GetCell(7).SetCellValue(((bool)dtSource.Rows[i]["IsGovBuyDegree"]) ? "是" : "否");
				HSSFRow hssfrow30 = (HSSFRow)hssfsheet.CreateRow(29);
				JC_Graduates_search.CreateCellCustom(hssfrow30, hssfcellStyle, hssfcellStyle2, false, false);
				hssfrow30.GetCell(0).SetCellValue("39");
				hssfrow30.GetCell(1).SetCellValue("是否进城务工人员随迁子女★");
				hssfrow30.GetCell(3).SetCellValue(((bool)dtSource.Rows[i]["IsAccompanyingChildren"]) ? "是" : "否");
				hssfrow30.GetCell(4).SetCellValue("45");
				hssfrow30.GetCell(5).SetCellValue("是否需要申请资助★");
				hssfrow30.GetCell(7).SetCellValue(((bool)dtSource.Rows[i]["IsApplySupport"]) ? "是" : "否");
				HSSFRow hssfrow31 = (HSSFRow)hssfsheet.CreateRow(30);
				JC_Graduates_search.CreateCellCustom(hssfrow31, hssfcellStyle, hssfcellStyle2, false, false);
				hssfrow31.GetCell(0).SetCellValue("40");
				hssfrow31.GetCell(1).SetCellValue("是否孤儿★");
				hssfrow31.GetCell(3).SetCellValue(((bool)dtSource.Rows[i]["IsOrphan"]) ? "是" : "否");
				hssfrow31.GetCell(4).SetCellValue("46");
				hssfrow31.GetCell(5).SetCellValue("是否享受一补★");
				hssfrow31.GetCell(7).SetCellValue(((bool)dtSource.Rows[i]["IsHaveSubsidy"]) ? "是" : "否");
				HSSFRow hssfrow32 = (HSSFRow)hssfsheet.CreateRow(31);
				JC_Graduates_search.CreateCellCustom(hssfrow32, hssfcellStyle, hssfcellStyle2, false, false);
				hssfrow32.GetCell(0).SetCellValue("41");
				hssfrow32.GetCell(1).SetCellValue("是否烈士或优抚子女★");
				hssfrow32.GetCell(3).SetCellValue(((bool)dtSource.Rows[i]["IsMartyr"]) ? "是" : "否");
				HSSFRow hssfrow33 = (HSSFRow)hssfsheet.CreateRow(32);
				JC_Graduates_search.CreateCellCustom(hssfrow33, hssfcellStyle, hssfcellStyle2, false, false);
				hssfsheet.AddMergedRegion(new CellRangeAddress(32, 32, 0, 7));
				hssfrow33.GetCell(0).SetCellValue("学生上下学交通方式");
				HSSFRow hssfrow34 = (HSSFRow)hssfsheet.CreateRow(33);
				JC_Graduates_search.CreateCellCustom(hssfrow34, hssfcellStyle, hssfcellStyle2, false, false);
				hssfrow34.GetCell(0).SetCellValue("47");
				hssfrow34.GetCell(1).SetCellValue("上下学距离");
				hssfrow34.GetCell(2).SetCellValue("公里");
				hssfrow34.GetCell(3).SetCellValue(dtSource.Rows[i]["SchoolDistance"].ToString());
				hssfrow34.GetCell(4).SetCellValue("49");
				hssfrow34.GetCell(5).SetCellValue("是否需要乘坐校车");
				hssfrow34.GetCell(7).SetCellValue(((bool)dtSource.Rows[i]["IsBySchoolBus"]) ? "是" : "否");
				HSSFRow hssfrow35 = (HSSFRow)hssfsheet.CreateRow(34);
				JC_Graduates_search.CreateCellCustom(hssfrow35, hssfcellStyle, hssfcellStyle2, false, false);
				hssfrow35.GetCell(0).SetCellValue("48");
				hssfrow35.GetCell(1).SetCellValue("上下学交通方式");
				hssfrow35.GetCell(3).SetCellValue(JC_Graduates_search.TranslateCode(dict, "24", dtSource.Rows[i]["TrafficModesCode"].ToString()));
				HSSFRow hssfrow36 = (HSSFRow)hssfsheet.CreateRow(35);
				JC_Graduates_search.CreateCellCustom(hssfrow36, hssfcellStyle, hssfcellStyle2, false, false);
				hssfsheet.AddMergedRegion(new CellRangeAddress(35, 35, 0, 7));
				hssfrow36.GetCell(0).SetCellValue("学生家庭成员或监护人信息一");
				HSSFRow hssfrow37 = (HSSFRow)hssfsheet.CreateRow(36);
				JC_Graduates_search.CreateCellCustom(hssfrow37, hssfcellStyle, hssfcellStyle2, false, false);
				hssfrow37.GetCell(0).SetCellValue("50");
				hssfrow37.GetCell(1).SetCellValue("家庭成员或监护人姓名★");
				hssfrow37.GetCell(4).SetCellValue("56");
				hssfrow37.GetCell(5).SetCellValue("户口所在地★");
				HSSFRow hssfrow38 = (HSSFRow)hssfsheet.CreateRow(37);
				JC_Graduates_search.CreateCellCustom(hssfrow38, hssfcellStyle, hssfcellStyle2, false, false);
				hssfrow38.GetCell(0).SetCellValue("51");
				hssfrow38.GetCell(1).SetCellValue("关系★");
				hssfrow38.GetCell(4).SetCellValue("57");
				hssfrow38.GetCell(5).SetCellValue("联系电话★");
				HSSFRow hssfrow39 = (HSSFRow)hssfsheet.CreateRow(38);
				JC_Graduates_search.CreateCellCustom(hssfrow39, hssfcellStyle, hssfcellStyle2, false, false);
				hssfrow39.GetCell(0).SetCellValue("52");
				hssfrow39.GetCell(1).SetCellValue("关系说明");
				hssfrow39.GetCell(4).SetCellValue("58");
				hssfrow39.GetCell(5).SetCellValue("是否监护人★");
				HSSFRow hssfrow40 = (HSSFRow)hssfsheet.CreateRow(39);
				JC_Graduates_search.CreateCellCustom(hssfrow40, hssfcellStyle, hssfcellStyle2, false, false);
				hssfrow40.GetCell(0).SetCellValue("53");
				hssfrow40.GetCell(1).SetCellValue("民族");
				hssfrow40.GetCell(4).SetCellValue("59");
				hssfrow40.GetCell(5).SetCellValue("身份证件类型");
				HSSFRow hssfrow41 = (HSSFRow)hssfsheet.CreateRow(40);
				JC_Graduates_search.CreateCellCustom(hssfrow41, hssfcellStyle, hssfcellStyle2, false, false);
				hssfrow41.GetCell(0).SetCellValue("54");
				hssfrow41.GetCell(1).SetCellValue("工作单位");
				hssfrow41.GetCell(4).SetCellValue("60");
				hssfrow41.GetCell(5).SetCellValue("身份证件号");
				HSSFRow hssfrow42 = (HSSFRow)hssfsheet.CreateRow(41);
				JC_Graduates_search.CreateCellCustom(hssfrow42, hssfcellStyle, hssfcellStyle2, false, false);
				hssfrow42.GetCell(0).SetCellValue("55");
				hssfrow42.GetCell(1).SetCellValue("现住址★");
				hssfrow42.GetCell(4).SetCellValue("61");
				hssfrow42.GetCell(5).SetCellValue("职务");
				HSSFRow hssfrow43 = (HSSFRow)hssfsheet.CreateRow(42);
				JC_Graduates_search.CreateCellCustom(hssfrow43, hssfcellStyle, hssfcellStyle2, false, false);
				hssfsheet.AddMergedRegion(new CellRangeAddress(42, 42, 0, 7));
				hssfrow43.GetCell(0).SetCellValue("学生家庭成员或监护人信息二");
				HSSFRow hssfrow44 = (HSSFRow)hssfsheet.CreateRow(43);
				JC_Graduates_search.CreateCellCustom(hssfrow44, hssfcellStyle, hssfcellStyle2, false, false);
				hssfrow44.GetCell(0).SetCellValue("62");
				hssfrow44.GetCell(1).SetCellValue("家庭成员或监护人姓名★");
				hssfrow44.GetCell(4).SetCellValue("68");
				hssfrow44.GetCell(5).SetCellValue("户口所在地★");
				HSSFRow hssfrow45 = (HSSFRow)hssfsheet.CreateRow(44);
				JC_Graduates_search.CreateCellCustom(hssfrow45, hssfcellStyle, hssfcellStyle2, false, false);
				hssfrow45.GetCell(0).SetCellValue("63");
				hssfrow45.GetCell(1).SetCellValue("关系★");
				hssfrow45.GetCell(4).SetCellValue("69");
				hssfrow45.GetCell(5).SetCellValue("联系电话★");
				HSSFRow hssfrow46 = (HSSFRow)hssfsheet.CreateRow(45);
				JC_Graduates_search.CreateCellCustom(hssfrow46, hssfcellStyle, hssfcellStyle2, false, false);
				hssfrow46.GetCell(0).SetCellValue("64");
				hssfrow46.GetCell(1).SetCellValue("关系说明");
				hssfrow46.GetCell(4).SetCellValue("70");
				hssfrow46.GetCell(5).SetCellValue("是否监护人★");
				HSSFRow hssfrow47 = (HSSFRow)hssfsheet.CreateRow(46);
				JC_Graduates_search.CreateCellCustom(hssfrow47, hssfcellStyle, hssfcellStyle2, false, false);
				hssfrow47.GetCell(0).SetCellValue("65");
				hssfrow47.GetCell(1).SetCellValue("民族");
				hssfrow47.GetCell(4).SetCellValue("71");
				hssfrow47.GetCell(5).SetCellValue("身份证件类型");
				HSSFRow hssfrow48 = (HSSFRow)hssfsheet.CreateRow(47);
				JC_Graduates_search.CreateCellCustom(hssfrow48, hssfcellStyle, hssfcellStyle2, false, false);
				hssfrow48.GetCell(0).SetCellValue("66");
				hssfrow48.GetCell(1).SetCellValue("工作单位");
				hssfrow48.GetCell(4).SetCellValue("72");
				hssfrow48.GetCell(5).SetCellValue("身份证件号");
				HSSFRow hssfrow49 = (HSSFRow)hssfsheet.CreateRow(48);
				JC_Graduates_search.CreateCellCustom(hssfrow49, hssfcellStyle, hssfcellStyle2, false, false);
				hssfrow49.GetCell(0).SetCellValue("67");
				hssfrow49.GetCell(1).SetCellValue("现住址★");
				hssfrow49.GetCell(4).SetCellValue("73");
				hssfrow49.GetCell(5).SetCellValue("职务");
			}
			string text = rootPath;
			foreach (string text2 in strFileName.Split(new char[]
			{
				'/'
			}))
			{
				if (!text2.Equals("") && !text2.Contains(".") && !text2.Contains(":"))
				{
					text = text + "\\" + text2;
					if (!Directory.Exists(text.Replace("\\\\", "\\")))
					{
						Directory.CreateDirectory(text);
					}
				}
			}
			using (new MemoryStream())
			{
				using (FileStream fileStream = new FileStream((rootPath + strFileName.Replace("/", "\\")).Replace("\\\\", "\\"), FileMode.Create, FileAccess.Write))
				{
					hssfworkbook.Write(fileStream);
				}
			}
		}

		// Token: 0x06000986 RID: 2438 RVA: 0x000CDED4 File Offset: 0x000CC0D4
		private static void CreateCellCustom(HSSFRow dr, HSSFCellStyle titleStyle, HSSFCellStyle cellStyle, bool isTitle = false, bool isExeclTitle = false)
		{
			for (int i = 0; i < 8; i++)
			{
				HSSFCell hssfcell = (HSSFCell)dr.CreateCell(i);
				if (!isExeclTitle)
				{
					if (isTitle)
					{
						hssfcell.CellStyle = titleStyle;
					}
					else if (i == 0 || i == 2 || i == 4 || i == 6)
					{
						hssfcell.CellStyle = titleStyle;
					}
					else
					{
						hssfcell.CellStyle = cellStyle;
					}
				}
			}
		}

		// Token: 0x06000987 RID: 2439 RVA: 0x000CDF2C File Offset: 0x000CC12C
		private static string TranslateCode(DataTable dict, string typeId, string code)
		{
			dict.DefaultView.RowFilter = string.Format("DictTypeId={0} and DictValue='{1}'", typeId, code);
			string result = string.Empty;
			if (dict.DefaultView.Count > 0)
			{
				result = dict.DefaultView.ToTable().Rows[0]["DictText"].ToString();
			}
			return result;
		}

		// Token: 0x06000988 RID: 2440 RVA: 0x000CDF8B File Offset: 0x000CC18B
		protected void btnSearch_Click(object sender, EventArgs e)
		{
			this.BindStudentData();
		}

		// Token: 0x06000989 RID: 2441 RVA: 0x000CDF94 File Offset: 0x000CC194
		protected void btnExport_Click(object sender, EventArgs e)
		{
			try
			{
				YunEdu.BLL.Site_Dictionary site_Dictionary = new YunEdu.BLL.Site_Dictionary();
				DataTable dict = site_Dictionary.GetList("DictTypeId in (31,27,49,33,35,29,36,45,38,42,62,43,50,44)").Tables[0];
				string text = string.Empty;
				foreach (object obj in this.gvStudents.Rows)
				{
					GridViewRow gridViewRow = (GridViewRow)obj;
					CheckBox checkBox = (CheckBox)gridViewRow.FindControl("chkItem1");
					if (checkBox != null && checkBox.Checked)
					{
						text = text + "'" + this.gvStudents.DataKeys[gridViewRow.RowIndex][0].ToString() + "',";
					}
				}
				if (!string.IsNullOrEmpty(text))
				{
					text = text.Substring(0, text.LastIndexOf(","));
					string strWhere = "ID in (" + text + ")";
					DataSet list = this.bllStudent.GetList(strWhere);
					string text2 = CodeTable.GetDirectoryTemp(base.modelAreaUser.ColumnPath, base.UserName, CodeTable.FileType.files) + "学生信息" + DateTime.Now.ToString("yyyyMMddHHmmss") + ".xls";
					if (list.Tables.Count > 0 && list.Tables[0].Rows.Count > 0)
					{
						JC_Graduates_search.ExportEasy(list.Tables[0], text2, base.Server.MapPath("/"), dict);
						base.Response.ContentType = "application/x-zip-compressed";
						base.Response.AddHeader("Content-Disposition", "attachment;filename=" + base.Server.UrlEncode("学生信息.xls"));
						string filename = base.Server.MapPath(text2);
						base.Response.TransmitFile(filename);
					}
				}
				else
				{
					MessageBox.Show(this, "请勾选要到导出的学生！");
				}
			}
			catch (Exception)
			{
				throw;
			}
		}

		// Token: 0x0600098A RID: 2442 RVA: 0x000CE1C0 File Offset: 0x000CC3C0
		protected void AspNetPager1_PageChanged(object sender, EventArgs e)
		{
			this.BindStudentData();
		}

		// Token: 0x04001228 RID: 4648
		private YunEdu.BLL.JC_StudentInfos bllStudent = new YunEdu.BLL.JC_StudentInfos();

		// Token: 0x04001229 RID: 4649
		protected HtmlForm form1;

		// Token: 0x0400122A RID: 4650
		protected Panel pnlButtons;

		// Token: 0x0400122B RID: 4651
		protected Button btnOpen;

		// Token: 0x0400122C RID: 4652
		protected Button btnExport;

		// Token: 0x0400122D RID: 4653
		protected Panel pnlSearch;

		// Token: 0x0400122E RID: 4654
		protected Area_Class Area_Class1;

		// Token: 0x0400122F RID: 4655
		protected TextBox txtAreaName;

		// Token: 0x04001230 RID: 4656
		protected TextBox txtName;

		// Token: 0x04001231 RID: 4657
		protected TextBox txtStudentCode;

		// Token: 0x04001232 RID: 4658
		protected TextBox txtIdCardNo;

		// Token: 0x04001233 RID: 4659
		protected DropDownList ddlAttendSchoolCode;

		// Token: 0x04001234 RID: 4660
		protected DropDownList ddlPoliticsCode;

		// Token: 0x04001235 RID: 4661
		protected DropDownList ddlSex;

		// Token: 0x04001236 RID: 4662
		protected DropDownList ddlToSchoolCode;

		// Token: 0x04001237 RID: 4663
		protected DropDownList ddlIsOnlyChild;

		// Token: 0x04001238 RID: 4664
		protected DropDownList ddlNationCode;

		// Token: 0x04001239 RID: 4665
		protected DropDownList ddlStudentSourceCode;

		// Token: 0x0400123A RID: 4666
		protected TextBox txtToSchoolYear;

		// Token: 0x0400123B RID: 4667
		protected DropDownList ddlGATQW;

		// Token: 0x0400123C RID: 4668
		protected DropDownList ddlBloodTypeCode;

		// Token: 0x0400123D RID: 4669
		protected DropDownList ddlWithClassCode;

		// Token: 0x0400123E RID: 4670
		protected DropDownList ddlIsOrphan;

		// Token: 0x0400123F RID: 4671
		protected Button btnSearch;

		// Token: 0x04001240 RID: 4672
		protected GridView gvStudents;

		// Token: 0x04001241 RID: 4673
		protected AspNetPager AspNetPager1;
	}
}
