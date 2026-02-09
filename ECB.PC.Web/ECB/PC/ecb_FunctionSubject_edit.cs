using System;
using System.Data;
using System.Linq;
using System.Text;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using ECB.PC.BLL;
using ECB.PC.Model;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Common;
using YunEdu.Model;

namespace ECB.PC.Web.ECB.PC
{
	// Token: 0x02000023 RID: 35
	public class ecb_FunctionSubject_edit : AdminCommonJC
	{
		// Token: 0x060000B6 RID: 182 RVA: 0x0000F80C File Offset: 0x0000DA0C
		protected void Page_Load(object sender, EventArgs e)
		{
			bool flag = !string.IsNullOrEmpty(base.Request.QueryString["Id"]);
			if (flag)
			{
				Guid.TryParse(base.Request.QueryString["Id"].ToString(), out this.Id);
			}
			bool flag2 = !base.IsPostBack;
			if (flag2)
			{
				this.BindDdl();
				this.Bind();
			}
		}

		// Token: 0x060000B7 RID: 183 RVA: 0x0000F880 File Offset: 0x0000DA80
		public void BindDdl()
		{
			YunEdu.Model.JC_TermInfos curTerm = new YunEdu.BLL.JC_TermInfos().GetCurTerm(base.modelAreaUser.ColumnID);
			bool flag = curTerm != null;
			if (flag)
			{
				DataTable dataTable = new DataTable();
				bool flag2 = base.RoleLevel.Contains(4.ToString());
				if (flag2)
				{
					dataTable = new YunEdu.BLL.JC_GradeInfos().GetList(0, string.Format("SchoolYear='{0}' and SchoolColumnId={1}", curTerm.SchoolYear, base.modelAreaUser.ColumnID), "OrderId").Tables[0];
				}
				bool flag3 = base.RoleLevel.Contains(6.ToString());
				if (flag3)
				{
					dataTable = new ECB.PC.BLL.JC_Subjects().GetGradeList(curTerm.SchoolYear, base.UserName).Tables[0];
					bool flag4 = dataTable.Rows.Count == 1;
					if (flag4)
					{
						DataTable dataTable2 = new ECB.PC.BLL.JC_Subjects().GetClassList(dataTable.Rows[0]["ID"].ToString(), base.UserName).Tables[0];
						this.ddlClass.DataSource = dataTable2;
						this.ddlClass.DataValueField = "ID";
						this.ddlClass.DataTextField = "ClassName";
						this.ddlClass.DataBind();
						bool flag5 = dataTable2.Rows.Count > 1 || dataTable2.Rows.Count == 0;
						if (flag5)
						{
							this.ddlClass.Items.Insert(0, new ListItem("请选择班级", "-1"));
						}
					}
				}
				else
				{
					bool flag6 = base.RoleLevel.Contains(7.ToString());
					if (flag6)
					{
						YunEdu.Model.JC_StudentInfos model = new YunEdu.BLL.JC_StudentInfos().GetModel(new Guid(base.UserId));
						bool flag7 = model != null;
						if (flag7)
						{
							dataTable = new YunEdu.BLL.JC_GradeInfos().GetList(" ID='" + model.GradeID.ToString() + "'").Tables[0];
							DataTable dataTable3 = new YunEdu.BLL.JC_ClassInfos().GetList(" ID='" + model.ClassID.ToString() + "'", "*", "OrderId").Tables[0];
							this.ddlClass.DataSource = dataTable;
							this.ddlClass.DataValueField = "ID";
							this.ddlClass.DataTextField = "ClassName";
							this.ddlClass.DataBind();
						}
					}
				}
				this.ddlGrade.DataSource = dataTable;
				this.ddlGrade.DataValueField = "ID";
				this.ddlGrade.DataTextField = "GradeName";
				this.ddlGrade.DataBind();
				bool flag8 = dataTable.Rows.Count > 1 || dataTable.Rows.Count == 0;
				if (flag8)
				{
					this.ddlGrade.Items.Insert(0, new ListItem("请选择年级", "-1"));
				}
			}
		}

		// Token: 0x060000B8 RID: 184 RVA: 0x0000FBB4 File Offset: 0x0000DDB4
		public void Bind()
		{
			bool flag = this.ddlClass.SelectedValue != "-1" && !string.IsNullOrEmpty(this.ddlClass.SelectedValue);
			if (flag)
			{
				int maxNumber = this.bll_TimeTable.GetMaxNumber(string.Concat(new string[]
				{
					"a.ClassId='",
					this.ddlClass.SelectedValue,
					"'  AND a.TermId = '",
					((new YunEdu.BLL.JC_TermInfos().GetCurTerm(Convert.ToInt32(base.modelAreaUser.ColumnID)) != null) ? new YunEdu.BLL.JC_TermInfos().GetCurTerm(Convert.ToInt32(base.modelAreaUser.ColumnID)).ID : Guid.Empty).ToString(),
					"' AND StartTime IS NOT NULL"
				}));
				DataTable dtClassTimeTable = this.bll_TimeTable.GetCourseTimeTableList("ClassId='" + this.ddlClass.SelectedValue + "'  AND StartTime IS NOT NULL", " a.Weekday, a.Number").Tables[0];
				this.BindTimeTable(maxNumber, dtClassTimeTable);
			}
			else
			{
				this.Items.InnerHtml = this.GetTimeTable();
			}
		}

		// Token: 0x060000B9 RID: 185 RVA: 0x0000FCE0 File Offset: 0x0000DEE0
		public string GetSubjectName(string SubjectCode)
		{
			string result = string.Empty;
			bool flag = SubjectCode == "CM";
			if (flag)
			{
				result = "班会";
			}
			else
			{
				DataTable dataTable = new YunEdu.BLL.Site_Dictionary().GetList(" DictTypeId=28 AND DictValue=" + SubjectCode).Tables[0];
				foreach (object obj in dataTable.Rows)
				{
					DataRow dataRow = (DataRow)obj;
					result = dataRow["DictText"].ToString();
				}
			}
			return result;
		}

		// Token: 0x060000BA RID: 186 RVA: 0x0000FD98 File Offset: 0x0000DF98
		public void BindTimeTable(int _maxNum, DataTable dtClassTimeTable)
		{
			bool flag = _maxNum < 8;
			if (flag)
			{
				_maxNum = 8;
			}
			StringBuilder stringBuilder = new StringBuilder();
			bool flag2 = dtClassTimeTable.Rows.Count > 0 && _maxNum > 0;
			if (flag2)
			{
				stringBuilder.Append("<tr><th></th><th>星期一</th><th>星期二</th><th>星期三</th><th>星期四</th><th>星期五</th><th>星期六</th><th>星期日</th></tr>");
				for (int i = 1; i <= _maxNum; i++)
				{
					stringBuilder.Append("<tr><td class='xuhao'>" + i.ToString() + "</td>");
					for (int j = 1; j <= 7; j++)
					{
						DataRow[] array = dtClassTimeTable.Select(string.Concat(new string[]
						{
							"Weekday='",
							j.ToString(),
							"' AND Number='",
							i.ToString(),
							"'"
						}));
						bool flag3 = array.Length != 0;
						if (flag3)
						{
							string text = string.Concat(new string[]
							{
								"    subjectcode='",
								array[0]["SubjectCode"].ToString(),
								"'   weekday='",
								j.ToString(),
								"'      classid='",
								array[0]["ClassId"].ToString(),
								"' sectionnum='",
								i.ToString(),
								"' "
							});
							DataTable dataTable = new ECB.PC.BLL.JC_TimetableConfig().GetList(string.Concat(new string[]
							{
								"TermID='",
								array[0]["TermID"].ToString(),
								"' AND SchoolColumnID='",
								array[0]["ColumnId"].ToString(),
								"' AND Weekday=",
								j.ToString(),
								" AND  Number=",
								i.ToString()
							})).Tables[0];
							bool flag4 = dataTable.Rows.Count > 0 && this.GetNumberTime(Convert.ToDateTime(dataTable.Rows[0]["StartTime"].ToString()), j) < DateTime.Now;
							if (flag4)
							{
								stringBuilder.Append("<td>" + this.GetSubjectName(array[0]["SubjectCode"].ToString()) + "</td>");
							}
							else
							{
								stringBuilder.Append(string.Concat(new string[]
								{
									"<td onclick='cursor(this)' style='cursor:pointer' ",
									text,
									">",
									this.GetSubjectName(array[0]["SubjectCode"].ToString()),
									"</td>"
								}));
							}
						}
						else
						{
							stringBuilder.Append("<td></td>");
						}
					}
					stringBuilder.Append("</tr>");
					bool flag5 = i == 4;
					if (flag5)
					{
						stringBuilder.Append("<tr><td colspan='8' style'height: 50px;'>==午休==</td></tr>");
					}
				}
			}
			else
			{
				stringBuilder.Append(this.GetTimeTable());
			}
			this.Items.InnerHtml = stringBuilder.ToString();
		}

		// Token: 0x060000BB RID: 187 RVA: 0x000100A8 File Offset: 0x0000E2A8
		private string GetTimeTable()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("<tr><th></th><th>星期一</th><th>星期二</th><th>星期三</th><th>星期四</th><th>星期五</th><th>星期六</th><th>星期日</th></tr>");
			for (int i = 1; i <= 8; i++)
			{
				stringBuilder.Append("<tr><td class='xuhao'>" + i.ToString() + "</td>");
				for (int j = 1; j <= 7; j++)
				{
					stringBuilder.Append("<td></td>");
				}
				stringBuilder.Append("</tr>");
				bool flag = i == 4;
				if (flag)
				{
					stringBuilder.Append("<tr><td colspan='8' style'height: 50px;'>==午休==</td></tr>");
				}
			}
			return stringBuilder.ToString();
		}

		// Token: 0x060000BC RID: 188 RVA: 0x00010150 File Offset: 0x0000E350
		private DateTime GetNumberTime(DateTime _time, int _weekday)
		{
			DateTime dateTime = DateTime.Now;
			int dayOfWeek = (int)DateTime.Now.DayOfWeek;
			bool flag = _weekday > dayOfWeek;
			if (flag)
			{
				dateTime = dateTime.AddDays((double)(_weekday - dayOfWeek));
			}
			int hour = _time.Hour;
			int minute = _time.Minute;
			return Convert.ToDateTime(dateTime.ToString("yyyy-MM-dd " + hour.ToString() + ":" + minute.ToString()));
		}

		// Token: 0x060000BD RID: 189 RVA: 0x000101CC File Offset: 0x0000E3CC
		protected void btnSubmit_Click(object sender, EventArgs e)
		{
			bool flag = this.hidClassId.Value == "-1" || this.hidSubjectCode.Value == "-1" || this.hidWeekday.Value == "-1" || this.hidNumber.Value == "-1";
			if (flag)
			{
				MessageBox.ResponseScript(this, "showMessage('false','请选择正确的课程！',0)");
			}
			else
			{
				YunEdu.Model.JC_TermInfos curTerm = new YunEdu.BLL.JC_TermInfos().GetCurTerm(base.modelAreaUser.ColumnID);
				bool flag2 = curTerm != null;
				if (flag2)
				{
					ECB.PC.Model.ecb_FunctionSubject ecb_FunctionSubject = new ECB.PC.Model.ecb_FunctionSubject();
					ecb_FunctionSubject.ColumnId = base.modelAreaUser.ColumnID;
					ecb_FunctionSubject.ColumnPath = base.modelAreaUser.ColumnPath;
					ecb_FunctionSubject.ClassId = new Guid(this.hidClassId.Value);
					ecb_FunctionSubject.RoomId = this.Id;
					ecb_FunctionSubject.SubjectCode = this.hidSubjectCode.Value;
					ecb_FunctionSubject.WeekDay = Convert.ToInt32(this.hidWeekday.Value);
					ecb_FunctionSubject.Number = Convert.ToInt32(this.hidNumber.Value);
					ecb_FunctionSubject.CreateTime = DateTime.Now;
					ecb_FunctionSubject.CreateUserId = new Guid(base.UserId);
					YunEdu.Model.JC_ClassInfos model = new YunEdu.BLL.JC_ClassInfos().GetModel(new Guid(this.hidClassId.Value));
					bool flag3 = model != null;
					if (flag3)
					{
						DataTable dataTable = new ECB.PC.BLL.JC_TimetableConfig().GetList(string.Concat(new string[]
						{
							"TermID='",
							curTerm.ID.ToString(),
							"' AND SchoolColumnID='",
							model.SchoolId,
							"' AND Weekday=",
							this.hidWeekday.Value,
							" AND  Number=",
							this.hidNumber.Value
						})).Tables[0];
						bool flag4 = dataTable.Rows.Count > 0;
						if (flag4)
						{
							int num = Convert.ToInt32(this.hidWeekday.Value);
							bool flag5 = DateTime.Now.AddDays(7.0) < Convert.ToDateTime(this.hidEndTime.Value);
							if (flag5)
							{
								num += 7;
							}
							ecb_FunctionSubject.StaTime = this.GetNumberTime(Convert.ToDateTime(dataTable.Rows[0]["StartTime"].ToString()), num);
							ecb_FunctionSubject.EndTime = this.GetNumberTime(Convert.ToDateTime(dataTable.Rows[0]["EndTime"].ToString()), num);
							bool flag6 = new ECB.PC.BLL.ecb_FunctionSubject().Add(ecb_FunctionSubject);
							if (flag6)
							{
								MessageBox.ResponseScript(this, "showMessage('true','操作成功！',1)");
							}
							else
							{
								MessageBox.ResponseScript(this, "showMessage('false','操作失败！',0)");
							}
						}
						else
						{
							MessageBox.ResponseScript(this, "showMessage('false','这节课不存在课表配置！请重新选择课程',0)");
						}
					}
				}
			}
		}

		// Token: 0x060000BE RID: 190 RVA: 0x000104D0 File Offset: 0x0000E6D0
		protected void ddlGrade_SelectedIndexChanged(object sender, EventArgs e)
		{
			bool flag = this.ddlGrade.SelectedValue != "-1";
			if (flag)
			{
				DataTable dataTable = new YunEdu.BLL.JC_ClassInfos().GetList(" GradeId='" + this.ddlGrade.SelectedValue + "'", "*", "OrderId").Tables[0];
				this.ddlClass.DataSource = dataTable;
				this.ddlClass.DataValueField = "ID";
				this.ddlClass.DataTextField = "ClassName";
				this.ddlClass.DataBind();
				bool flag2 = dataTable.Rows.Count > 1 || dataTable.Rows.Count == 0;
				if (flag2)
				{
					this.ddlClass.Items.Insert(0, new ListItem("请选择班级", "-1"));
				}
				else
				{
					this.Bind();
				}
			}
		}

		// Token: 0x060000BF RID: 191 RVA: 0x000105C2 File Offset: 0x0000E7C2
		protected void ddlClass_SelectedIndexChanged(object sender, EventArgs e)
		{
			this.Bind();
		}

		// Token: 0x040001D7 RID: 471
		private ECB.PC.BLL.JC_TimetableConfig bll_TimeTableConfig = new ECB.PC.BLL.JC_TimetableConfig();

		// Token: 0x040001D8 RID: 472
		private ECB.PC.BLL.ecb_TimeTable bll_TimeTable = new ECB.PC.BLL.ecb_TimeTable();

		// Token: 0x040001D9 RID: 473
		public Guid Id = Guid.Empty;

		// Token: 0x040001DA RID: 474
		protected HtmlForm form1;

		// Token: 0x040001DB RID: 475
		protected DropDownList ddlGrade;

		// Token: 0x040001DC RID: 476
		protected DropDownList ddlClass;

		// Token: 0x040001DD RID: 477
		protected new HtmlGenericControl Items;

		// Token: 0x040001DE RID: 478
		protected HiddenField hidClassId;

		// Token: 0x040001DF RID: 479
		protected HiddenField hidSubjectCode;

		// Token: 0x040001E0 RID: 480
		protected HiddenField hidWeekday;

		// Token: 0x040001E1 RID: 481
		protected HiddenField hidNumber;

		// Token: 0x040001E2 RID: 482
		protected HiddenField hidStaTime;

		// Token: 0x040001E3 RID: 483
		protected HiddenField hidEndTime;

		// Token: 0x040001E4 RID: 484
		protected Button btnSubmit;
	}
}
