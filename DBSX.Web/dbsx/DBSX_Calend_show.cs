using System;
using System.Collections.Generic;
using System.Data;
using System.Web.Script.Serialization;
using System.Web.UI.HtmlControls;
using DBSX.BLL;
using DBSX.Common;
using DBSX.Model;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Common;
using YunEdu.DBUtility;

namespace DBSX.Web.dbsx
{
	// Token: 0x02000002 RID: 2
	public class DBSX_Calend_show : AdminCommonJC
	{
		// Token: 0x06000001 RID: 1 RVA: 0x00002050 File Offset: 0x00000250
		protected void Page_Load(object sender, EventArgs e)
		{
			if (!base.IsPostBack)
			{
				try
				{
					if (!string.IsNullOrEmpty(base.Request.QueryString["start"]) && !string.IsNullOrEmpty(base.Request.QueryString["end"]))
					{
						this.modelConfig = new DBSX.BLL.DBSX_Config().GetModelByColumnId(base.modelAreaUser.ColumnID);
						if (this.modelConfig == null)
						{
							this.modelConfig = new DBSX.Model.DBSX_Config();
						}
						DateTime.TryParse(base.Request.QueryString["start"], out this.start);
						DateTime.TryParse(base.Request.QueryString["end"], out this.end);
						this.Bind();
					}
				}
				catch (Exception ex)
				{
					LogHelper.AddErrorLog(ex.Message);
				}
			}
		}

		// Token: 0x06000002 RID: 2 RVA: 0x0000213C File Offset: 0x0000033C
		private void Bind()
		{
			base.CheckIsHistory(false);
			this.TeacherTimetable();
			DataTable dataTable = new DBSX.BLL.DBSX_Records().GetList(string.Concat(new object[]
			{
				"((StartTime<='",
				this.start,
				"'AND EndTime>='",
				this.start,
				"')OR(StartTime<='",
				this.end,
				"'AND EndTime>='",
				this.end,
				"')OR(StartTime>='",
				this.start,
				"' AND EndTime<='",
				this.end,
				"'))AND UserId='",
				base.UserId,
				"'"
			})).Tables[0];
			foreach (object obj in dataTable.Rows)
			{
				DataRow dataRow = (DataRow)obj;
				DBSX_Calend_show.DBSXInfo dbsxinfo = new DBSX_Calend_show.DBSXInfo();
				dbsxinfo.title = dataRow["Content"].ToString();
				dbsxinfo.start = DateTime.Parse(dataRow["StartTime"].ToString()).ToString("yyyy-MM-dd HH:mm:ss");
				dbsxinfo.end = DateTime.Parse(dataRow["EndTime"].ToString()).ToString("yyyy-MM-dd HH:mm:ss");
				if (dataRow["Level"].ToString() == 2.ToString())
				{
					dbsxinfo.backgroundColor = this.modelConfig.GRBackGroudColor;
					dbsxinfo.textColor = this.modelConfig.GRFontColor;
				}
				else if (dataRow["Level"].ToString() == 1.ToString())
				{
					dbsxinfo.backgroundColor = this.modelConfig.XFBackGroudColor;
					dbsxinfo.textColor = this.modelConfig.XFFontColor;
				}
				else if (dataRow["Level"].ToString() == 3.ToString())
				{
					dbsxinfo.backgroundColor = this.modelConfig.SysBackGroudColor;
					dbsxinfo.textColor = this.modelConfig.SysFontColor;
				}
				dbsxinfo.borderColor = dbsxinfo.textColor;
				dbsxinfo.category = this.DBSX_Category(dataRow["Category"].ToString());
				this.listDBSXInfo.Add(dbsxinfo);
			}
			base.Response.Clear();
			base.Response.Write(new JavaScriptSerializer().Serialize(this.listDBSXInfo));
			base.Response.End();
		}

		// Token: 0x06000003 RID: 3 RVA: 0x00002420 File Offset: 0x00000620
		public void TeacherTimetable()
		{
			DataTable dataTable = new JC_TermInfos().GetList(string.Concat(new object[]
			{
				"SchoolColumnId=",
				base.modelAreaUser.ColumnID,
				" AND((BeginDate<='",
				this.start,
				"'AND EndDate>='",
				this.start,
				"')OR(BeginDate<='",
				this.end,
				"' AND EndDate>='",
				this.end,
				"')OR(BeginDate<='",
				this.start,
				"' AND EndDate>='",
				this.end,
				"'))"
			})).Tables[0];
			string text = string.Empty;
			string text2 = string.Empty;
			foreach (object obj in dataTable.Rows)
			{
				DataRow dataRow = (DataRow)obj;
				object obj2 = text;
				text = string.Concat(new object[]
				{
					obj2,
					"'",
					dataRow["id"],
					"',"
				});
				object obj3 = text2;
				text2 = string.Concat(new object[]
				{
					obj3,
					"'",
					dataRow["SchoolYear"],
					"',"
				});
			}
			if (!string.IsNullOrEmpty(text))
			{
				text = text.Remove(text.Length - 1);
				text2 = text2.Remove(text2.Length - 1);
				DataTable dataTable2 = GetRecordByPageOrder.GetModel("JC_Subjects LEFT JOIN Site_Dictionary ON DictTypeId=28 AND DictValue=SubjectCode LEFT JOIN JC_ClassInfos ON ClassID=JC_ClassInfos.ID", "JC_Subjects.*,DictText,ClassName", string.Concat(new object[]
				{
					"JC_Subjects.TeacherNo='",
					base.UserName,
					"'AND StatusCode='1'AND ColumnId=",
					base.modelAreaUser.ColumnID,
					" AND JC_Subjects.SchoolYear IN(",
					text2,
					")"
				}), null).Tables[0];
				DataTable dataTable3 = GetRecordByPageOrder.GetModel("JC_Timetable LEFT JOIN JC_Subjects ON JC_Subjects.SchoolYear=JC_Timetable.SchoolYear AND JC_Subjects.ClassID=JC_Timetable.ClassID", "DISTINCT JC_Timetable.*", string.Concat(new object[]
				{
					"TeacherNo='",
					base.UserName,
					"'AND StatusCode='1'AND ColumnId=",
					base.modelAreaUser.ColumnID,
					" AND JC_Timetable.TermID IN(",
					text,
					")"
				}), null).Tables[0];
				DateTime dateTime = this.start;
				while (dateTime <= this.end)
				{
					dataTable.DefaultView.RowFilter = string.Concat(new string[]
					{
						"BeginDate<='",
						dateTime.Date.ToShortDateString(),
						"' AND EndDate>='",
						dateTime.Date.ToShortDateString(),
						"'"
					});
					if (dataTable.DefaultView.Count > 0)
					{
						DataTable dataTable4 = dataTable.DefaultView.ToTable();
						switch (dateTime.DayOfWeek)
						{
						case DayOfWeek.Sunday:
							dataTable3.DefaultView.RowFilter = "Weekday='7'AND TermID='" + dataTable4.Rows[0]["id"] + "'";
							break;
						case DayOfWeek.Monday:
							dataTable3.DefaultView.RowFilter = "Weekday='1'AND TermID='" + dataTable4.Rows[0]["id"] + "'";
							break;
						case DayOfWeek.Tuesday:
							dataTable3.DefaultView.RowFilter = "Weekday='2'AND TermID='" + dataTable4.Rows[0]["id"] + "'";
							break;
						case DayOfWeek.Wednesday:
							dataTable3.DefaultView.RowFilter = "Weekday='3'AND TermID='" + dataTable4.Rows[0]["id"] + "'";
							break;
						case DayOfWeek.Thursday:
							dataTable3.DefaultView.RowFilter = "Weekday='4'AND TermID='" + dataTable4.Rows[0]["id"] + "'";
							break;
						case DayOfWeek.Friday:
							dataTable3.DefaultView.RowFilter = "Weekday='5'AND TermID='" + dataTable4.Rows[0]["id"] + "'";
							break;
						case DayOfWeek.Saturday:
							dataTable3.DefaultView.RowFilter = "Weekday='6'AND TermID='" + dataTable4.Rows[0]["id"] + "'";
							break;
						}
						foreach (object obj4 in dataTable3.DefaultView.ToTable().Rows)
						{
							DataRow dataRow2 = (DataRow)obj4;
							DataTable dtTimetableConfig = new JC_TimetableConfig().GetList(string.Concat(new object[]
							{
								"GradeId='",
								dataRow2["GradeID"],
								"'AND TermID='",
								dataRow2["TermID"],
								"'AND Weekday='",
								dataRow2["Weekday"],
								"'"
							})).Tables[0];
							dataTable2.DefaultView.RowFilter = string.Concat(new object[]
							{
								"ClassID='",
								dataRow2["ClassID"],
								"'AND SchoolYear='",
								dataTable4.Rows[0]["SchoolYear"],
								"'"
							});
							foreach (object obj5 in dataTable2.DefaultView.ToTable().Rows)
							{
								DataRow subjectitem = (DataRow)obj5;
								this.ClassHour(dataRow2, subjectitem, dtTimetableConfig, dateTime, this.modelConfig);
							}
						}
					}
					dateTime = dateTime.AddDays(1.0);
				}
			}
		}

		// Token: 0x06000004 RID: 4 RVA: 0x00002B04 File Offset: 0x00000D04
		public void ClassHour(DataRow item, DataRow _Subjectitem, DataTable dtTimetableConfig, DateTime time, DBSX.Model.DBSX_Config modelConfig)
		{
			for (int i = 1; i <= 12; i++)
			{
				if (item["Class" + i].ToString() == _Subjectitem["SubjectCode"].ToString())
				{
					dtTimetableConfig.DefaultView.RowFilter = "Number=" + i;
					if (dtTimetableConfig.DefaultView.Count > 0)
					{
						this.listDBSXInfo.Add(new DBSX_Calend_show.DBSXInfo
						{
							title = _Subjectitem["ClassName"] + " " + _Subjectitem["DictText"],
							start = time.ToString("yyyy-MM-dd") + DateTime.Parse(dtTimetableConfig.DefaultView.ToTable().Rows[0]["StartTime"].ToString()).ToString(" HH:mm"),
							end = time.ToString("yyyy-MM-dd") + DateTime.Parse(dtTimetableConfig.DefaultView.ToTable().Rows[0]["EndTime"].ToString()).ToString(" HH:mm"),
							backgroundColor = modelConfig.SysBackGroudColor,
							textColor = modelConfig.SysFontColor,
							borderColor = modelConfig.SysFontColor,
							category = "课表"
						});
					}
				}
			}
		}

		// Token: 0x06000005 RID: 5 RVA: 0x00002C8C File Offset: 0x00000E8C
		public string DBSX_Category(string Category)
		{
			CommonEnum.Category category = (CommonEnum.Category)Enum.Parse(typeof(CommonEnum.Category), Category);
			return EnumDescription.GetDescription(category);
		}

		// Token: 0x04000001 RID: 1
		private DateTime start = default(DateTime);

		// Token: 0x04000002 RID: 2
		private DateTime end = default(DateTime);

		// Token: 0x04000003 RID: 3
		private List<DBSX_Calend_show.DBSXInfo> listDBSXInfo = new List<DBSX_Calend_show.DBSXInfo>();

		// Token: 0x04000004 RID: 4
		private DBSX.Model.DBSX_Config modelConfig = new DBSX.Model.DBSX_Config();

		// Token: 0x04000005 RID: 5
		protected HtmlForm form1;

		// Token: 0x02000003 RID: 3
		public class DBSXInfo
		{
			// Token: 0x04000006 RID: 6
			public string title;

			// Token: 0x04000007 RID: 7
			public string start;

			// Token: 0x04000008 RID: 8
			public string end;

			// Token: 0x04000009 RID: 9
			public string backgroundColor;

			// Token: 0x0400000A RID: 10
			public string textColor;

			// Token: 0x0400000B RID: 11
			public string borderColor;

			// Token: 0x0400000C RID: 12
			public string category;
		}
	}
}
