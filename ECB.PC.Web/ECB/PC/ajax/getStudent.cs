using System;
using System.Collections.Generic;
using System.Data;
using System.Text;
using System.Web;
using ECB.PC.BLL;
using Newtonsoft.Json;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Model;

namespace ECB.PC.Web.ECB.PC.ajax
{
	// Token: 0x020000A7 RID: 167
	public class getStudent : IHttpHandler
	{
		// Token: 0x0600047B RID: 1147 RVA: 0x00063F38 File Offset: 0x00062138
		public void ProcessRequest(HttpContext context)
		{
			string text = context.Request.Form["type"];
			string text2 = text;
			uint num = <PrivateImplementationDetails>.ComputeStringHash(text2);
			if (num <= 1093955763U)
			{
				if (num != 3223840U)
				{
					if (num != 260097304U)
					{
						if (num == 1093955763U)
						{
							if (text2 == "GetClassSubject")
							{
								this.GetClassSubject(context);
							}
						}
					}
					else if (text2 == "showDuty_Student")
					{
						this.showDuty_Student(context);
					}
				}
				else if (text2 == "student")
				{
					this.student(context);
				}
			}
			else if (num <= 1644290004U)
			{
				if (num != 1358527903U)
				{
					if (num == 1644290004U)
					{
						if (text2 == "Grade")
						{
							this.Grade(context);
						}
					}
				}
				else if (text2 == "Class")
				{
					this.Class(context);
				}
			}
			else if (num != 2201746625U)
			{
				if (num == 4110824825U)
				{
					if (text2 == "GetClass")
					{
						this.GetClass(context);
					}
				}
			}
			else if (text2 == "GetChart")
			{
				this.GetChart(context);
			}
		}

		// Token: 0x0600047C RID: 1148 RVA: 0x00064084 File Offset: 0x00062284
		private void student(HttpContext context)
		{
			try
			{
				Guid empty = Guid.Empty;
				Guid.TryParse(context.Request.Form["classId"], out empty);
				YunEdu.BLL.JC_StudentInfos jc_StudentInfos = new YunEdu.BLL.JC_StudentInfos();
				int top = 0;
				string str = "ClassId='";
				Guid guid = empty;
				DataSet list = jc_StudentInfos.GetList(top, str + guid.ToString() + "'", "StudentCode");
				DataTable value = list.Tables[0];
				context.Response.Write(JsonConvert.SerializeObject(value));
			}
			catch (Exception ex)
			{
				context.Response.Write(ex.Message);
			}
			context.Response.End();
		}

		// Token: 0x0600047D RID: 1149 RVA: 0x0006413C File Offset: 0x0006233C
		private void Grade(HttpContext context)
		{
			try
			{
				DataTable value = null;
				DataTable dataTable = this.bllTermInfos.GetCurrentTerm(this._ac.modelAreaUser.ColumnID.ToString()).Tables[0];
				foreach (object obj in dataTable.Rows)
				{
					DataRow dataRow = (DataRow)obj;
					value = this.bllSubject.GetGradeList(dataRow["SchoolYear"].ToString(), this._ac.UserName).Tables[0];
				}
				context.Response.Write(JsonConvert.SerializeObject(value));
			}
			catch (Exception ex)
			{
				context.Response.Write(ex.Message);
			}
			context.Response.End();
		}

		// Token: 0x0600047E RID: 1150 RVA: 0x00064244 File Offset: 0x00062444
		private void Class(HttpContext context)
		{
			try
			{
				string gradeId = context.Request.Form["gradeId"];
				DataTable value = null;
				DataTable dataTable = this.bllTermInfos.GetCurrentTerm(this._ac.modelAreaUser.ColumnID.ToString()).Tables[0];
				foreach (object obj in dataTable.Rows)
				{
					DataRow dataRow = (DataRow)obj;
					value = this.bllSubject.GetClassList(gradeId, this._ac.UserName).Tables[0];
				}
				context.Response.Write(JsonConvert.SerializeObject(value));
			}
			catch (Exception ex)
			{
				context.Response.Write(ex.Message);
			}
			context.Response.End();
		}

		// Token: 0x0600047F RID: 1151 RVA: 0x00064354 File Offset: 0x00062554
		private void GetClass(HttpContext context)
		{
			try
			{
				string str = context.Request.Form["gradeId"];
				DataTable value = new YunEdu.BLL.JC_ClassInfos().GetList("GradeId='" + str + "'", "*", "OrderId").Tables[0];
				context.Response.Write(JsonConvert.SerializeObject(value));
			}
			catch (Exception ex)
			{
				context.Response.Write(ex.Message);
			}
			context.Response.End();
		}

		// Token: 0x06000480 RID: 1152 RVA: 0x000643F4 File Offset: 0x000625F4
		private void GetClassSubject(HttpContext context)
		{
			try
			{
				string str = context.Request.Form["classId"];
				DataTable value = new ECB.PC.BLL.JC_Subjects().GetSubject(" ClassID='" + str + "'").Tables[0];
				context.Response.Write(JsonConvert.SerializeObject(value));
			}
			catch (Exception ex)
			{
				context.Response.Write(ex.Message);
			}
			context.Response.End();
		}

		// Token: 0x06000481 RID: 1153 RVA: 0x00064488 File Offset: 0x00062688
		private void GetChart(HttpContext context)
		{
			try
			{
				Guid empty = Guid.Empty;
				string text = context.Request.Form["classId"];
				string value = context.Request.Form["beginDate"];
				string value2 = context.Request.Form["endDate"];
				bool flag = !string.IsNullOrEmpty(text);
				if (flag)
				{
					Guid.TryParse(text, out empty);
				}
				getStudent.ActionResult actionResult = new getStudent.ActionResult();
				List<int> list = new List<int>();
				List<int> list2 = new List<int>();
				List<string> list3 = new List<string>();
				YunEdu.BLL.JC_StudentInfos jc_StudentInfos = new YunEdu.BLL.JC_StudentInfos();
				string str = " ClassId='";
				Guid guid = empty;
				int recordCount = jc_StudentInfos.GetRecordCount(str + guid.ToString() + "'");
				string text2 = " c.DictTypeId=28 and  d.StatusCode=1 ";
				this.modelClass = this.bllClass.GetModel(empty);
				bool flag2 = this.modelClass != null;
				if (flag2)
				{
					text2 = text2 + " and a.ClassID='" + this.modelClass.ID.ToString() + "'";
					bool flag3 = this.modelClass.TeacherNo == this._ac.UserName;
					if (flag3)
					{
						text2 = text2 + " and d.TeacherNo='" + this._ac.UserName + "'";
					}
				}
				bool flag4 = !string.IsNullOrEmpty(value);
				if (flag4)
				{
					text2 = text2 + " and a.CreateTime>='" + Convert.ToDateTime(value).ToString("yyyy-MM-dd 00:00") + "'";
				}
				bool flag5 = !string.IsNullOrEmpty(value2);
				if (flag5)
				{
					text2 = text2 + " and a.CreateTime<='" + Convert.ToDateTime(value2).ToString("yyyy-MM-dd 23:59") + "'";
				}
				DataTable dataTable = this.bllHomeWorkNoPost.GetSubjectPostNum("d.SubjectCode,c.DictText,COUNT(1) NotpostNum", text2, " d.SubjectCode,c.DictText ORDER BY  CONVERT(INT, d.SubjectCode)").Tables[0];
				bool flag6 = dataTable.Rows.Count > 0;
				if (flag6)
				{
					foreach (object obj in dataTable.Rows)
					{
						DataRow dataRow = (DataRow)obj;
						int num = int.Parse(dataRow["NotpostNum"].ToString());
						list3.Add(dataRow["DictText"].ToString());
						bool flag7 = num > recordCount;
						if (flag7)
						{
							num = recordCount;
						}
						list2.Add(num);
						list.Add(recordCount - num);
					}
				}
				actionResult.SubjectName = list3;
				actionResult.NotPostNum = list2;
				actionResult.PostNum = list;
				context.Response.Write(JsonConvert.SerializeObject(actionResult));
			}
			catch (Exception ex)
			{
				context.Response.Write(ex.Message);
			}
			context.Response.End();
		}

		// Token: 0x06000482 RID: 1154 RVA: 0x000647B0 File Offset: 0x000629B0
		private void showDuty_Student(HttpContext context)
		{
			try
			{
				StringBuilder stringBuilder = new StringBuilder();
				Guid empty = Guid.Empty;
				Guid.TryParse(context.Request.Form["classId"], out empty);
				this.modelClass = this.bllClass.GetModel(empty);
				bool flag = this.modelClass != null;
				if (flag)
				{
					ecb_Duty ecb_Duty = new ecb_Duty();
					string fieName = "a.StudentName,a.ID,b.Status,ISNULL(b.Mark,'') Mark";
					string tabName = "JC_StudentInfos a left join ecb_Duty b on a.ID=b.StudentId and  b.Status ='2'";
					string str = "a.ClassID='";
					Guid guid = empty;
					DataTable dataTable = ecb_Duty.GetList(fieName, tabName, str + guid.ToString() + "' AND b.Id is not null", "StudentName").Tables[0];
					bool flag2 = dataTable.Rows.Count > 0;
					if (flag2)
					{
						stringBuilder.Append("<div>值日管理员：");
						foreach (object obj in dataTable.Rows)
						{
							DataRow dataRow = (DataRow)obj;
							bool flag3 = !string.IsNullOrEmpty(dataRow["Mark"].ToString());
							if (flag3)
							{
								StringBuilder stringBuilder2 = stringBuilder;
								string[] array = new string[5];
								array[0] = "<span style='padding-left:15px;'>";
								int num = 1;
								object obj2 = dataRow["StudentName"];
								array[num] = ((obj2 != null) ? obj2.ToString() : null);
								array[2] = " (";
								array[3] = dataRow["Mark"].ToString();
								array[4] = ")</span>";
								stringBuilder2.Append(string.Concat(array));
							}
							else
							{
								StringBuilder stringBuilder3 = stringBuilder;
								string str2 = "<span style='padding-left:15px;'>";
								object obj3 = dataRow["StudentName"];
								stringBuilder3.Append(str2 + ((obj3 != null) ? obj3.ToString() : null) + "</span>");
							}
						}
						stringBuilder.Append("</div>");
					}
					ecb_Duty ecb_Duty2 = new ecb_Duty();
					string fieName2 = "a.StudentName,a.ID,b.Status,ISNULL(b.Mark,'') Mark";
					string tabName2 = "JC_StudentInfos a left join ecb_Duty b on a.ID=b.StudentId and  b.Status ='0'";
					string str3 = "a.ClassID='";
					guid = empty;
					DataTable dataTable2 = ecb_Duty2.GetList(fieName2, tabName2, str3 + guid.ToString() + "' AND b.Id is not null", "StudentName").Tables[0];
					bool flag4 = dataTable2.Rows.Count > 0;
					if (flag4)
					{
						stringBuilder.Append("<div>不安排值日生：");
						foreach (object obj4 in dataTable2.Rows)
						{
							DataRow dataRow2 = (DataRow)obj4;
							bool flag5 = !string.IsNullOrEmpty(dataRow2["Mark"].ToString());
							if (flag5)
							{
								StringBuilder stringBuilder4 = stringBuilder;
								string[] array2 = new string[5];
								array2[0] = "<span style='padding-left:15px;'>";
								int num2 = 1;
								object obj5 = dataRow2["StudentName"];
								array2[num2] = ((obj5 != null) ? obj5.ToString() : null);
								array2[2] = " (";
								array2[3] = dataRow2["Mark"].ToString();
								array2[4] = ")</span>";
								stringBuilder4.Append(string.Concat(array2));
							}
							else
							{
								StringBuilder stringBuilder5 = stringBuilder;
								string str4 = "<span style='padding-left:15px;'>";
								object obj6 = dataRow2["StudentName"];
								stringBuilder5.Append(str4 + ((obj6 != null) ? obj6.ToString() : null) + "</span>");
							}
						}
						stringBuilder.Append("</div>");
					}
				}
				context.Response.Write(stringBuilder.ToString());
			}
			catch (Exception ex)
			{
				context.Response.Write(ex.Message);
			}
			context.Response.End();
		}

		// Token: 0x1700000B RID: 11
		// (get) Token: 0x06000483 RID: 1155 RVA: 0x00064B68 File Offset: 0x00062D68
		public bool IsReusable
		{
			get
			{
				return false;
			}
		}

		// Token: 0x0400095E RID: 2398
		private AdminCommonJC _ac = new AdminCommonJC();

		// Token: 0x0400095F RID: 2399
		private ECB.PC.BLL.JC_ClassInfos bllClassInfos = new ECB.PC.BLL.JC_ClassInfos();

		// Token: 0x04000960 RID: 2400
		private ECB.PC.BLL.JC_Subjects bllSubject = new ECB.PC.BLL.JC_Subjects();

		// Token: 0x04000961 RID: 2401
		private YunEdu.BLL.JC_TermInfos bllTermInfos = new YunEdu.BLL.JC_TermInfos();

		// Token: 0x04000962 RID: 2402
		private JC_Homework_NoPost bllHomeWorkNoPost = new JC_Homework_NoPost();

		// Token: 0x04000963 RID: 2403
		private YunEdu.Model.JC_ClassInfos modelClass = new YunEdu.Model.JC_ClassInfos();

		// Token: 0x04000964 RID: 2404
		private YunEdu.BLL.JC_ClassInfos bllClass = new YunEdu.BLL.JC_ClassInfos();

		// Token: 0x020000C4 RID: 196
		public class ActionResult
		{
			// Token: 0x17000019 RID: 25
			// (get) Token: 0x060005B5 RID: 1461 RVA: 0x000900C2 File Offset: 0x0008E2C2
			// (set) Token: 0x060005B6 RID: 1462 RVA: 0x000900CA File Offset: 0x0008E2CA
			public object SubjectName { get; set; }

			// Token: 0x1700001A RID: 26
			// (get) Token: 0x060005B7 RID: 1463 RVA: 0x000900D3 File Offset: 0x0008E2D3
			// (set) Token: 0x060005B8 RID: 1464 RVA: 0x000900DB File Offset: 0x0008E2DB
			public object NotPostNum { get; set; }

			// Token: 0x1700001B RID: 27
			// (get) Token: 0x060005B9 RID: 1465 RVA: 0x000900E4 File Offset: 0x0008E2E4
			// (set) Token: 0x060005BA RID: 1466 RVA: 0x000900EC File Offset: 0x0008E2EC
			public object PostNum { get; set; }
		}
	}
}
