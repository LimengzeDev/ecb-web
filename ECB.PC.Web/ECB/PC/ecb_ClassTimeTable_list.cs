using System;
using System.Data;
using System.Text;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using ECB.PC.BLL;
using ECB.PC.Model;
using XYArea.Class;
using YunEdu.Authority;
using YunEdu.BLL;

namespace ECB.PC.Web.ECB.PC
{
	// Token: 0x02000011 RID: 17
	public class ecb_ClassTimeTable_list : AdminCommonJC
	{
		// Token: 0x0600004F RID: 79 RVA: 0x00007E5C File Offset: 0x0000605C
		protected void Page_Load(object sender, EventArgs e)
		{
			bool flag = !base.IsPostBack;
			if (flag)
			{
				this.Area_Class.DefaultColumnPath = base.modelAreaUser.ColumnPath;
				this.Area_Class.UserId = base.UserId;
				this.Area_Class.RoleLevel = base.RoleLevel;
				this.Area_Class.IsTermEnable = true;
				base.CheckIsHistory(this.Area_Class.IsHistory);
			}
		}

		// Token: 0x06000050 RID: 80 RVA: 0x00007ED4 File Offset: 0x000060D4
		public void Bind(Guid id)
		{
			this.modelClass = new ECB.PC.BLL.JC_ClassInfos().GetModel(id);
			bool flag = this.modelClass != null;
			if (flag)
			{
				int maxNumber = this.bll_TimeTable.GetMaxNumber(string.Concat(new string[]
				{
					" a.ColumnId=",
					this.modelClass.SchoolId,
					" AND a.TermId = '",
					this.Area_Class.TermId,
					"' AND StartTime IS NOT NULL"
				}));
				DataTable dtClassTimeTable = this.bll_TimeTable.GetCourseTimeTableList("ClassId='" + this.modelClass.ID.ToString() + "' AND StartTime IS NOT NULL", " a.Weekday, a.Number").Tables[0];
				this.BindTimeTable(maxNumber, dtClassTimeTable, this.modelClass.ID);
				this.lblTitle.Text = this.modelClass.ClassName + "课表";
			}
			else
			{
				this.lblTitle.Text = "班级课表";
				this.lalTimeTable.Text = this.GetTimeTable();
			}
		}

		// Token: 0x06000051 RID: 81 RVA: 0x00007FF0 File Offset: 0x000061F0
		public void BindTimeTable(int _maxNum, DataTable dtClassTimeTable, Guid classId)
		{
			bool flag = _maxNum < 8;
			if (flag)
			{
				_maxNum = 8;
			}
			DataTable dataTable = new Site_Dictionary().GetList(" DictTypeId=28").Tables[0];
			ECB.PC.BLL.JC_Subjects jc_Subjects = new ECB.PC.BLL.JC_Subjects();
			string str = "ClassID='";
			Guid guid = this.id;
			DataTable dataTable2 = jc_Subjects.GetClassTeacher(str + guid.ToString() + "'").Tables[0];
			StringBuilder stringBuilder = new StringBuilder();
			bool flag2 = dtClassTimeTable.Rows.Count > 0 && _maxNum > 0;
			if (flag2)
			{
				stringBuilder.Append("<tr><th colspan='2'></th><th>星期一</th><th>星期二</th><th>星期三</th><th>星期四</th><th>星期五</th><th>星期六</th><th>星期日</th></tr>");
				int num = 0;
				int num2 = 0;
				int num3 = 0;
				int num4 = 0;
				DataTable dataTable3 = this.bllTimetableConfig.GetLessonType(new Guid(this.Area_Class.TermId), Convert.ToInt32(this.Area_Class.CurrentColumnId), classId).Tables[0];
				foreach (object obj in dataTable3.Rows)
				{
					DataRow dataRow = (DataRow)obj;
					int num5 = int.Parse(dataRow["Count"].ToString());
					string text = dataRow["LessonType"].ToString();
					string a = text;
					if (!(a == "0"))
					{
						if (!(a == "1"))
						{
							if (!(a == "2"))
							{
								if (a == "3")
								{
									num4 = num5;
								}
							}
							else
							{
								num3 = num5;
							}
						}
						else
						{
							num2 = num5;
						}
					}
					else
					{
						num = num5;
					}
				}
				for (int i = 1; i <= _maxNum; i++)
				{
					bool flag3 = i == num + num2 + 1;
					if (flag3)
					{
						stringBuilder.Append("<tr><td colspan='9' style'height: 50px;'>==午休==</td></tr>");
					}
					stringBuilder.Append("<tr>");
					bool flag4 = num > 0;
					if (flag4)
					{
						bool flag5 = i == 1;
						if (flag5)
						{
							stringBuilder.Append("<td class='type' rowspan='" + num.ToString() + "'>早读</td>");
						}
					}
					bool flag6 = num2 > 0;
					if (flag6)
					{
						bool flag7 = i == num + 1;
						if (flag7)
						{
							stringBuilder.Append("<td class='type' rowspan='" + num2.ToString() + "'>上午</td>");
						}
					}
					bool flag8 = num3 > 0;
					if (flag8)
					{
						bool flag9 = i == num + num2 + 1;
						if (flag9)
						{
							stringBuilder.Append("<td class='type' rowspan='" + num3.ToString() + "'>下午</td>");
						}
					}
					bool flag10 = num4 > 0;
					if (flag10)
					{
						bool flag11 = i == num + num2 + num3 + 1;
						if (flag11)
						{
							stringBuilder.Append("<td class='type' rowspan='" + num4.ToString() + "'>晚自习</td>");
						}
					}
					stringBuilder.Append("<td class='xuhao'>" + i.ToString() + "</td>");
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
						bool flag12 = array.Length != 0;
						if (flag12)
						{
							StringBuilder stringBuilder2 = stringBuilder;
							string[] array2 = new string[7];
							array2[0] = "<td class='classid'><div>";
							array2[1] = array[0]["DictText"].ToString();
							array2[2] = "<div>";
							int num6 = 3;
							object obj2 = array[0]["ClassName"];
							array2[num6] = ((obj2 != null) ? obj2.ToString() : null);
							array2[4] = "</div>";
							array2[5] = array[0]["TName"].ToString();
							array2[6] = "</div></td>";
							stringBuilder2.Append(string.Concat(array2));
						}
						else
						{
							stringBuilder.Append("<td></td>");
						}
					}
					stringBuilder.Append("</tr>");
				}
			}
			else
			{
				stringBuilder.Append(this.GetTimeTable());
			}
			this.lalTimeTable.Text = stringBuilder.ToString();
		}

		// Token: 0x06000052 RID: 82 RVA: 0x00008434 File Offset: 0x00006634
		private string GetTimeTable()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("<tr><th></th><th>星期一</th><th>星期二</th><th>星期三</th><th>星期四</th><th>星期五</th><th>星期六</th><th>星期日</th></tr>");
			for (int i = 1; i <= 8; i++)
			{
				stringBuilder.Append("<tr>");
				stringBuilder.Append("<td class='xuhao'>" + i.ToString() + "</td>");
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

		// Token: 0x06000053 RID: 83 RVA: 0x000084E8 File Offset: 0x000066E8
		protected void btnSearch_Click(object sender, EventArgs e)
		{
			bool flag = this.hidClassId.Value != "";
			if (flag)
			{
				this.id = new Guid(this.hidClassId.Value);
				this.Bind(this.id);
			}
		}

		// Token: 0x040000DA RID: 218
		private Guid id = Guid.Empty;

		// Token: 0x040000DB RID: 219
		private ECB.PC.BLL.ecb_TimeTable bll_TimeTable = new ECB.PC.BLL.ecb_TimeTable();

		// Token: 0x040000DC RID: 220
		private ECB.PC.Model.JC_ClassInfos modelClass = new ECB.PC.Model.JC_ClassInfos();

		// Token: 0x040000DD RID: 221
		private ECB.PC.BLL.JC_TimetableConfig bllTimetableConfig = new ECB.PC.BLL.JC_TimetableConfig();

		// Token: 0x040000DE RID: 222
		protected HtmlForm form1;

		// Token: 0x040000DF RID: 223
		protected Panel pnlSearch;

		// Token: 0x040000E0 RID: 224
		protected Area_Class Area_Class;

		// Token: 0x040000E1 RID: 225
		protected HiddenField hidClassId;

		// Token: 0x040000E2 RID: 226
		protected Button btnSearch;

		// Token: 0x040000E3 RID: 227
		protected Panel pnlTeacherTimeTable;

		// Token: 0x040000E4 RID: 228
		protected Label lblTitle;

		// Token: 0x040000E5 RID: 229
		protected Literal lalTimeTable;
	}
}
