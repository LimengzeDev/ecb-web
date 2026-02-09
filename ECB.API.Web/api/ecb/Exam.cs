using System;
using System.Collections.Generic;
using System.Data;
using System.Web;
using ECB.API.BLL;
using ECB.API.Common;
using ECB.API.Model;
using Newtonsoft.Json;

namespace ECB.API.Web.api.ecb
{
	// Token: 0x0200006A RID: 106
	public class Exam
	{
		// Token: 0x06000471 RID: 1137 RVA: 0x00065DC8 File Offset: 0x00063FC8
		public void ProcessRequest(HttpContext context)
		{
			string text = context.Request.QueryString["action"];
			string text2 = text;
			if (text2 != null)
			{
				if (text2 == "getPckTest")
				{
					this.getPckTest(context);
				}
			}
		}

		// Token: 0x06000472 RID: 1138 RVA: 0x00065E0C File Offset: 0x0006400C
		private void getPckTest(HttpContext context)
		{
			int num = 0;
			int value = 0;
			ActionResult actionResult = new ActionResult();
			actionResult.code = false;
			string text = context.Request.QueryString["id"];
			Guid id;
			if (!string.IsNullOrEmpty(text) && Guid.TryParse(text, out id))
			{
				this.model_ClassInfos = this.bll_ClassInfos.GetModel(id);
				if (this.model_ClassInfos != null)
				{
					actionResult.obj1 = this.model_ClassInfos.ClassName;
					ECB.API.Model.JC_TermInfos curTerm = new ECB.API.BLL.JC_TermInfos().GetCurTerm(Convert.ToInt32(this.model_ClassInfos.SchoolId));
					if (curTerm != null)
					{
						string schoolYear = curTerm.SchoolYear;
						Tests tests = new Tests();
						DataTable dataTable = this.bllInterface.GetList(1, "*", "PKC_Tests", string.Concat(new object[]
						{
							"IsEnabled=1 and GradeId='",
							this.model_ClassInfos.GradeId,
							"' AND  TestStartDate<='",
							DateTime.Now,
							"' AND '",
							DateTime.Now.AddDays(-1.0),
							"' <=TestEndDate"
						}), "TestStartDate").Tables[0];
						if (dataTable.Rows.Count > 0)
						{
							Guid guid = new Guid(dataTable.Rows[0]["TestId"].ToString());
							Guid empty = Guid.Empty;
							string text2 = "-1";
							Guid empty2 = Guid.Empty;
							ECB.API.Model.PKC_Tests model = new ECB.API.BLL.PKC_Tests().GetModel(guid);
							if (model != null)
							{
								actionResult.obj = model.TestInstruction;
								tests.TestTitle = model.TestTitle;
								DataTable dataTable2 = new ECB.API.BLL.PKC_Rooms().GetList(string.Concat(new object[]
								{
									"TestId='",
									model.TestId,
									"' AND ClassId='",
									this.model_ClassInfos.ID,
									"'"
								})).Tables[0];
								if (dataTable2.Rows.Count > 0)
								{
									tests.RoomTitle = dataTable2.Rows[0]["RoomTitle"].ToString();
									tests.RoomLayout = dataTable2.Rows[0]["RoomLayout"].ToString();
									empty2 = new Guid(dataTable2.Rows[0]["RoomId"].ToString());
									DataTable testStudent = new ECB.API.BLL.PKC_TestUsers().getTestStudent(string.Concat(new object[]
									{
										"TestId='",
										model.TestId,
										"' AND RoomId='",
										empty2,
										"'"
									}));
									num = testStudent.Rows.Count;
									tests.TestStudent = testStudent;
								}
								DataTable dataTable3 = new ECB.API.BLL.PKC_Subjects().GetList("TestId='" + model.TestId + "' ORDER BY StartTime, OrderNum").Tables[0];
								List<Exam.ExamPlan> list = new List<Exam.ExamPlan>();
								foreach (object obj in dataTable3.Rows)
								{
									DataRow dataRow = (DataRow)obj;
									DataTable dataTable4 = new ECB.API.BLL.Site_Dictionary().GetList("DictTypeId=28 AND DictValue=" + dataRow["SubjectCode"].ToString()).Tables[0];
									if (dataTable4.Rows.Count > 0)
									{
										Exam.ExamPlan examPlan = new Exam.ExamPlan();
										if (!string.IsNullOrEmpty(dataRow["StartTime"].ToString()) && !string.IsNullOrEmpty(dataRow["StartTime"].ToString()))
										{
											examPlan.Date = Convert.ToDateTime(dataRow["StartTime"].ToString()).ToString("M月d日");
											examPlan.Time = Convert.ToDateTime(dataRow["StartTime"].ToString()).ToString("HH:mm") + "-" + Convert.ToDateTime(dataRow["EndTime"].ToString()).ToString("HH:mm");
										}
										examPlan.Subject = dataTable4.Rows[0]["DictText"].ToString();
										list.Add(examPlan);
									}
								}
								tests.TestSubjectTime = list;
								DataTable dataTable5 = new DataTable();
								dataTable5 = this.bllInterface.GetList(1, "*", "PKC_Subjects", string.Concat(new object[]
								{
									" TestId ='",
									guid,
									"' AND  ((StartTime<='",
									DateTime.Now,
									"' AND '",
									DateTime.Now,
									"' <=EndTime) OR (StartTime<='",
									DateTime.Now.AddMinutes(30.0),
									"' AND '",
									DateTime.Now,
									"' <=EndTime)) AND SchoolYear='",
									schoolYear,
									"'"
								}), "StartTime").Tables[0];
								if (dataTable5.Rows.Count <= 0)
								{
									dataTable5 = this.bllInterface.GetList(1, "*", "PKC_Subjects", string.Concat(new object[]
									{
										" TestId ='",
										guid,
										"' AND  StartTime<='",
										DateTime.Now,
										"'  AND SchoolYear='",
										schoolYear,
										"'"
									}), "StartTime").Tables[0];
									if (dataTable5.Rows.Count <= 0)
									{
										dataTable5 = this.bllInterface.GetList(1, "*", "PKC_Subjects", string.Concat(new object[]
										{
											" TestId ='",
											guid,
											"' AND  StartTime>='",
											DateTime.Now,
											"' AND SchoolYear='",
											schoolYear,
											"'"
										}), "StartTime desc").Tables[0];
									}
								}
								else
								{
									tests.SubjectName = dataTable5.Rows[0]["SubjectName"].ToString();
									empty = new Guid(dataTable5.Rows[0]["ID"].ToString());
									text2 = dataTable5.Rows[0]["SubjectCode"].ToString();
									if (!string.IsNullOrEmpty(dataTable5.Rows[0]["StartTime"].ToString()) && !string.IsNullOrEmpty(dataTable5.Rows[0]["StartTime"].ToString()))
									{
										Dictionary<string, int> dictionary = new Dictionary<string, int>();
										DataTable kqStudent = new ECB.API.BLL.ecb_kq_exam().getKqStudent(string.Concat(new object[]
										{
											"TestId='",
											model.TestId,
											"' AND  PlaceId='",
											empty2,
											"' AND SubjectCode='",
											text2,
											"' and SignInTime>'",
											dataTable5.Rows[0]["StartTime"].ToString(),
											"'"
										}));
										value = kqStudent.Rows.Count;
										List<string> list2 = new List<string>();
										foreach (object obj2 in kqStudent.Rows)
										{
											DataRow dataRow = (DataRow)obj2;
											list2.Add(dataRow["StudentName"].ToString());
										}
										actionResult.obj2 = list2;
										DataTable lackStudent = new ECB.API.BLL.ecb_kq_exam().getLackStudent(model.TestId, empty2, text2);
										List<string> list3 = new List<string>();
										foreach (object obj3 in lackStudent.Rows)
										{
											DataRow dataRow = (DataRow)obj3;
											list3.Add(dataRow["StudentName"].ToString());
										}
										actionResult.obj3 = list3;
										int count = lackStudent.Rows.Count;
										int value2 = num - count;
										dictionary.Add("应到", num);
										dictionary.Add("实到", value2);
										dictionary.Add("未到", count);
										dictionary.Add("迟到", value);
										tests.TestRerocds = dictionary;
										tests.TestTime = Convert.ToDateTime(dataTable5.Rows[0]["StartTime"].ToString()).ToString("HH:mm") + "-" + Convert.ToDateTime(dataTable5.Rows[0]["EndTime"].ToString()).ToString("HH:mm");
									}
								}
								DataTable dataTable6 = new Interface().GetList("UserId", "PKC_TestTeachers", "TestId='" + model.TestId + "' and Position=2  ").Tables[0];
								List<string> list4 = new List<string>();
								foreach (object obj4 in dataTable6.Rows)
								{
									DataRow dataRow = (DataRow)obj4;
									this.model_Membership = this.bll_Membership.GetModel(new Guid(dataRow["UserId"].ToString()));
									if (this.model_Membership != null)
									{
										list4.Add(this.model_Membership.CName);
									}
								}
								tests.TestXunKao = list4;
								DataTable dataTable7 = new ECB.API.BLL.PKC_TeacherSubjects().GetList(string.Concat(new object[]
								{
									"TestId='",
									model.TestId,
									"' AND RoomId='",
									empty2,
									"' AND SubjectId='",
									empty,
									"'"
								})).Tables[0];
								List<string> list5 = new List<string>();
								foreach (object obj5 in dataTable7.Rows)
								{
									DataRow dataRow = (DataRow)obj5;
									this.model_Membership = this.bll_Membership.GetModel(new Guid(dataRow["TeacherId"].ToString()));
									if (this.model_Membership != null)
									{
										list5.Add(this.model_Membership.CName);
									}
								}
								tests.TestTeachers = list5;
							}
						}
						if (tests != null)
						{
							actionResult.code = true;
							actionResult.data = tests;
						}
					}
				}
			}
			context.Response.Write(JsonConvert.SerializeObject(actionResult));
		}

		// Token: 0x06000473 RID: 1139 RVA: 0x00066B14 File Offset: 0x00064D14
		private DataTable ShowRoomLayout(Guid id, ECB.API.Model.PKC_Rooms modelroom)
		{
			ECB.API.Model.PKC_Tests model = new ECB.API.BLL.PKC_Tests().GetModel(id);
			int value = modelroom.RoomType.Value;
			string roomLayout = modelroom.RoomLayout;
			string[] array = roomLayout.Split(new char[]
			{
				'|'
			});
			int[] array2 = new int[array.Length];
			int num = 0;
			for (int i = 0; i < array.Length; i++)
			{
				array2[i] = int.Parse(array[i]);
			}
			for (int i = 0; i < array.Length; i++)
			{
				if (num < array2[i])
				{
					num = array2[i];
				}
			}
			DataSet listByVW = GetRecordByPageOrder.GetListByVW("PKC_TestUsers", 0, "TestUserId", string.Concat(new object[]
			{
				"TestId='",
				id,
				"' and RoomId='",
				modelroom.RoomId,
				"'"
			}), "SeatNumber", null);
			DataTable dataTable = new DataTable();
			if (listByVW != null && listByVW.Tables.Count != 0 && listByVW.Tables[0].Rows.Count != 0)
			{
				string testTitle = model.TestTitle;
				for (int i = 1; i < array.Length + 1; i++)
				{
					dataTable.Columns.Add("第" + i + "列");
				}
				if (value == 1)
				{
					for (int i = 0; i < num; i++)
					{
						int num2 = i * array.Length;
						int num3 = (i + 1) * array.Length - 1;
						DataRow dataRow = dataTable.NewRow();
						for (int j = 0; j < array.Length; j++)
						{
							if (i % 2 == 0)
							{
								if (num2 < listByVW.Tables[0].Rows.Count)
								{
									this.modelStudent = this.bllStudent.GetModel(new Guid(listByVW.Tables[0].Rows[num2]["UserId"].ToString()));
									dataRow[j] = listByVW.Tables[0].Rows[num2]["SeatNumber"].ToString() + "|" + this.modelStudent.StudentName;
								}
								else
								{
									dataRow[j] = " ";
								}
								num2++;
							}
							else
							{
								if (num3 < listByVW.Tables[0].Rows.Count)
								{
									this.modelStudent = this.bllStudent.GetModel(new Guid(listByVW.Tables[0].Rows[num2]["UserId"].ToString()));
									dataRow[j] = listByVW.Tables[0].Rows[num2]["SeatNumber"].ToString() + "|" + this.modelStudent.StudentName;
								}
								else
								{
									dataRow[j] = " ";
								}
								num3--;
							}
						}
						dataTable.Rows.Add(dataRow);
					}
				}
				if (value == 2)
				{
					for (int i = 0; i < num; i++)
					{
						int num2 = i;
						DataRow dataRow = dataTable.NewRow();
						for (int j = 0; j < array.Length; j++)
						{
							if (j % 2 == 0)
							{
								if (i < array2[j])
								{
									if (num2 < listByVW.Tables[0].Rows.Count)
									{
										this.modelStudent = this.bllStudent.GetModel(new Guid(listByVW.Tables[0].Rows[num2]["UserId"].ToString()));
										if (this.modelStudent != null)
										{
											dataRow[j] = listByVW.Tables[0].Rows[num2]["SeatNumber"].ToString() + "|" + this.modelStudent.StudentName;
										}
									}
									else
									{
										dataRow[j] = " ";
									}
								}
								else
								{
									dataRow[j] = " ";
								}
								if (j + 1 < array2.Length)
								{
									num2 = num2 + array2[j] + array2[j + 1] - 1 - 2 * i;
								}
							}
							else
							{
								if (i < array2[j])
								{
									if (num2 < listByVW.Tables[0].Rows.Count)
									{
										this.modelStudent = this.bllStudent.GetModel(new Guid(listByVW.Tables[0].Rows[num2]["UserId"].ToString()));
										dataRow[j] = listByVW.Tables[0].Rows[num2]["SeatNumber"].ToString() + "|" + this.modelStudent.StudentName;
									}
									else
									{
										dataRow[j] = " ";
									}
								}
								else
								{
									dataRow[j] = " ";
								}
								num2 = num2 + 1 + 2 * i;
							}
						}
						dataTable.Rows.Add(dataRow);
					}
				}
			}
			return dataTable;
		}

		// Token: 0x040001EE RID: 494
		private Interface bllInterface = new Interface();

		// Token: 0x040001EF RID: 495
		private ECB.API.BLL.JC_ClassInfos bll_ClassInfos = new ECB.API.BLL.JC_ClassInfos();

		// Token: 0x040001F0 RID: 496
		private ECB.API.Model.JC_ClassInfos model_ClassInfos = new ECB.API.Model.JC_ClassInfos();

		// Token: 0x040001F1 RID: 497
		private ECB.API.BLL.JC_StudentInfos bllStudent = new ECB.API.BLL.JC_StudentInfos();

		// Token: 0x040001F2 RID: 498
		private ECB.API.Model.JC_StudentInfos modelStudent = new ECB.API.Model.JC_StudentInfos();

		// Token: 0x040001F3 RID: 499
		private ECB.API.BLL.aspnet_Membership bll_Membership = new ECB.API.BLL.aspnet_Membership();

		// Token: 0x040001F4 RID: 500
		private ECB.API.Model.aspnet_Membership model_Membership = new ECB.API.Model.aspnet_Membership();

		// Token: 0x0200006B RID: 107
		private class ExamPlan
		{
			// Token: 0x040001F5 RID: 501
			public string Date;

			// Token: 0x040001F6 RID: 502
			public string Time;

			// Token: 0x040001F7 RID: 503
			public string Subject;
		}
	}
}
