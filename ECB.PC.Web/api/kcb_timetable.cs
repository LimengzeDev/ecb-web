using System;
using System.Collections;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Reflection;
using System.Text;
using System.Web;
using ECB.PC.BLL;
using ECB.PC.Model;
using log4net;
using Newtonsoft.Json;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Common;
using YunEdu.Model;

namespace ECB.PC.Web.api
{
	// Token: 0x020000AE RID: 174
	public class kcb_timetable : IHttpHandler
	{
		// Token: 0x060004B3 RID: 1203 RVA: 0x000691B8 File Offset: 0x000673B8
		public void ProcessRequest(HttpContext context)
		{
			string format = this.url + "/api/v1/listAllClass?code={0}&appId={1}&appSecret={2}";
			string format2 = this.url + "/api/v1/classTimetable?code={0}&appId={1}&appSecret={2}&classId={3}";
			string format3 = this.url + "/api/v1/DescribeClaStuCourses?code={0}&appId={1}&appSecret={2}";
			kcb_timetable.Resault resault = new kcb_timetable.Resault();
			resault.code = false;
			StringBuilder stringBuilder = new StringBuilder();
			try
			{
				int num;
				bool flag = int.TryParse(context.Request.QueryString["school"], out num);
				if (flag)
				{
					YunEdu.Model.JC_TermInfos curTerm = new YunEdu.BLL.JC_TermInfos().GetCurTerm(num);
					bool flag2 = curTerm != null;
					if (flag2)
					{
						DataTable dataTable = new DataTable();
						Guid guid;
						bool flag3 = Guid.TryParse(context.Request.QueryString["id"], out guid);
						if (flag3)
						{
							dataTable = new ECB.PC.BLL.JC_ClassInfos().GetList(string.Format("ClassTypeCode=1 and (ID='{1}' or GradeId='{1}')", num, guid)).Tables[0];
						}
						else
						{
							dataTable = new ECB.PC.BLL.JC_ClassInfos().GetList("ClassTypeCode=1 and SchoolId=" + num.ToString()).Tables[0];
						}
						DataTable dataTable2 = new YunEdu.BLL.Site_Dictionary().GetList("DictTypeId=28").Tables[0];
						DataTable dataTable3 = this.bllPlace.GetList("CategoryCode='01' AND ColumnId=" + curTerm.SchoolColumnId.ToString()).Tables[0];
						bool flag4 = dataTable.Rows.Count == 0;
						if (flag4)
						{
							return;
						}
						kcb_timetable.log.Error("班级数:" + dataTable.Rows.Count.ToString() + "准备开始同步课表信息");
						stringBuilder.Append("<li>班级数:" + dataTable.Rows.Count.ToString() + "准备开始同步课表信息</li>");
						string value = new RequestHelper().RequestWithGet(string.Format(format, dataTable.Rows[0]["ID"], this.appId, this.appSecret));
						kcb_timetable.log.Error("同步班级接口:" + string.Format(format, dataTable.Rows[0]["ID"], this.appId, this.appSecret));
						kcb_timetable.ReturnClassData returnClassData = JsonConvert.DeserializeObject<kcb_timetable.ReturnClassData>(value);
						ArrayList arrayList = new ArrayList();
						bool flag5 = returnClassData.retCode == "0";
						if (flag5)
						{
							kcb_timetable.log.Error("班级接口数据:" + returnClassData.dataList.Count.ToString() + "开始同步班级");
							foreach (kcb_timetable.ClassData classData in returnClassData.dataList)
							{
								ECB.PC.Model.ecb_place ecb_place = new ECB.PC.Model.ecb_place();
								DataTable dataTable4 = this.bllPlace.GetList(string.Concat(new string[]
								{
									"ColumnId=",
									num.ToString(),
									" and Name='",
									classData.roomName,
									"'"
								})).Tables[0];
								bool flag6 = dataTable4.Rows.Count == 0;
								if (flag6)
								{
									ecb_place.Id = Guid.NewGuid();
									ecb_place.ColumnId = new int?(curTerm.SchoolColumnId);
									ecb_place.ColumnPath = curTerm.SchoolColumnPath;
									ecb_place.Name = classData.roomName;
									ecb_place.CategoryCode = "01";
									this.bllPlace.Add(ecb_place);
								}
								else
								{
									ecb_place = this.bllPlace.DataRowToModel(dataTable4.Rows[0]);
								}
								Guid guid2;
								bool flag7 = (classData.classType == 1 && Guid.TryParse(classData.thirdClassKey, out guid2)) || (classData.classType == 2 && Guid.TryParse(classData.pkId, out guid2));
								if (flag7)
								{
									bool flag8;
									if (classData.classType == 2)
									{
										ECB.PC.BLL.JC_ClassInfos jc_ClassInfos = this.bllClassInfo;
										string str = "ID='";
										Guid guid3 = guid2;
										flag8 = (jc_ClassInfos.GetRecordCount(str + guid3.ToString() + "'") == 0);
									}
									else
									{
										flag8 = false;
									}
									bool flag9 = flag8;
									if (flag9)
									{
										string gradeCode = "";
										string gradeType = classData.gradeType;
										string a = gradeType;
										if (!(a == "1"))
										{
											if (!(a == "2"))
											{
												if (!(a == "3"))
												{
													if (!(a == "11"))
													{
														if (!(a == "12"))
														{
															if (a == "13")
															{
																gradeCode = "23";
															}
														}
														else
														{
															gradeCode = "22";
														}
													}
													else
													{
														gradeCode = "21";
													}
												}
												else
												{
													gradeCode = "33";
												}
											}
											else
											{
												gradeCode = "32";
											}
										}
										else
										{
											gradeCode = "31";
										}
										ECB.PC.Model.JC_ClassInfos jc_ClassInfos2 = new ECB.PC.Model.JC_ClassInfos();
										YunEdu.Model.JC_GradeInfos grade = this.bllGradeInfo.GetGrade(num, gradeCode);
										bool flag10 = grade != null;
										if (flag10)
										{
											arrayList.Add(string.Format("insert into [dbo].[JC_ClassInfos]([ID],[ClassName],[ClassTypeCode],[ClassPropertyCode],[SchoolId],[GradeId],[OrderId],[SchoolColumnPath],[SchoolYear],[PlaceId]) values ('{0}','{1}','{2}','{3}','{4}','{5}',{6},'{7}','{8}','{9}')", new object[]
											{
												guid2,
												classData.className,
												(classData.classType == 2) ? "4" : "1",
												"3",
												grade.SchoolColumnId,
												grade.ID,
												classData.sortNum,
												grade.SchoolColumnPath,
												grade.SchoolYear,
												ecb_place.Id
											}));
										}
									}
									else
									{
										arrayList.Add(string.Format("update JC_ClassInfos set PlaceId='{1}' where ID='{0}'", guid2, ecb_place.Id));
									}
								}
								else
								{
									kcb_timetable.log.Error("班级ID格式有误thirdClassKey:" + classData.thirdClassKey + " pkId:" + classData.pkId);
									stringBuilder.Append(string.Concat(new string[]
									{
										"<li>班级ID格式有误thirdClassKey:",
										classData.thirdClassKey,
										" pkId:",
										classData.pkId,
										"</li>"
									}));
								}
							}
							bool flag11 = arrayList.Count > 0;
							if (flag11)
							{
								int num2 = this.bllTimeTable.AddTranList(arrayList);
								kcb_timetable.log.Error("同步班级信息:" + num2.ToString() + "条");
								stringBuilder.Append("<li>同步班级信息:" + num2.ToString() + "条</li>");
								arrayList.Clear();
							}
							int num3 = 0;
							bool flag12 = returnClassData.retCode == "0";
							if (flag12)
							{
								dataTable3 = this.bllPlace.GetList("CategoryCode='01' AND ColumnId=" + curTerm.SchoolColumnId.ToString()).Tables[0];
								foreach (kcb_timetable.ClassData classData2 in returnClassData.dataList)
								{
									kcb_timetable.log.Error("同步场地课表:" + string.Format(format2, new object[]
									{
										dataTable.Rows[0]["ID"],
										this.appId,
										this.appSecret,
										classData2.pkId
									}));
									string value2 = new RequestHelper().RequestWithGet(string.Format(format2, new object[]
									{
										dataTable.Rows[0]["ID"],
										this.appId,
										this.appSecret,
										classData2.pkId
									}));
									kcb_timetable.ReturnClassCourse returnClassCourse = JsonConvert.DeserializeObject<kcb_timetable.ReturnClassCourse>(value2);
									bool flag13 = returnClassCourse.retCode == "0";
									if (flag13)
									{
										Guid guid4;
										bool flag14 = classData2.classType == 2 && Guid.TryParse(classData2.pkId, out guid4);
										if (flag14)
										{
											ArrayList arrayList2 = arrayList;
											string str2 = "delete from ecb_TimeTable where ClassId='";
											Guid guid3 = guid4;
											arrayList2.Add(str2 + guid3.ToString() + "'");
										}
										else
										{
											bool flag15 = classData2.classType == 1 && Guid.TryParse(classData2.thirdClassKey, out guid4);
											if (!flag15)
											{
												kcb_timetable.log.Error("班级ID格式有误thirdClassKey:" + classData2.thirdClassKey + " pkId:" + classData2.pkId);
												stringBuilder.Append(string.Concat(new string[]
												{
													"<li>班级ID格式有误thirdClassKey:",
													classData2.thirdClassKey,
													" pkId:",
													classData2.pkId,
													"</li>"
												}));
												continue;
											}
											ArrayList arrayList3 = arrayList;
											string str3 = "delete from ecb_TimeTable where ClassId='";
											Guid guid3 = guid4;
											arrayList3.Add(str3 + guid3.ToString() + "'");
										}
										ECB.PC.Model.JC_ClassInfos model = this.bllClassInfo.GetModel(guid4);
										bool flag16 = model == null;
										if (flag16)
										{
											ILog log = kcb_timetable.log;
											string str4 = "班级ID格式不存在:";
											Guid guid3 = guid4;
											log.Error(str4 + guid3.ToString());
											StringBuilder stringBuilder2 = stringBuilder;
											string str5 = "<li>班级ID格式不存在:";
											guid3 = guid4;
											stringBuilder2.Append(str5 + guid3.ToString() + "</li>");
										}
										else
										{
											foreach (kcb_timetable.ClassCourse classCourse in returnClassCourse.dataList)
											{
												DataRow[] array = dataTable2.Select("[DictText]='" + classCourse.subName + "'");
												DataRow[] array2 = dataTable3.Select("Name='" + classCourse.roomName + "'");
												bool flag17 = array.Length != 0 && array2.Length != 0;
												if (flag17)
												{
													string text = "";
													string text2 = "";
													arrayList.Add(string.Format("delete from JC_Subjects where  ClassID='{0}' and SubjectCode='{1}' and TermID='{2}'", guid4, array[0]["DictValue"].ToString(), curTerm.ID));
													Guid empty;
													bool flag18 = Guid.TryParse(classCourse.teachThirdKey, out empty);
													if (flag18)
													{
														YunEdu.Model.aspnet_Membership model2 = this.bllMembership.GetModel(empty);
														text = ((model2 == null) ? "" : model2.UserName);
														text2 = ((model2 == null) ? "" : model2.CName);
													}
													else
													{
														empty = Guid.Empty;
													}
													arrayList.Add(string.Format("INSERT INTO [dbo].[JC_Subjects]\r\n           ([ID],[TeacherNo],[ColumnId],[ColumnPath],[TermID],[GradeID],[ClassID],[SubjectCode],[StatusCode],[CreateDate],[LastEditDate],[SchoolYear],TName)\r\n VALUES ('{0}','{1}' ,{2},'{3}','{4}','{5}','{6}','{7}','{8}' ,'{9}','{10}','{11}','{12}')", new object[]
													{
														Guid.NewGuid(),
														text,
														num,
														curTerm.SchoolColumnPath,
														curTerm.ID,
														model.GradeId,
														guid4,
														array[0]["DictValue"].ToString(),
														'1',
														DateTime.Now.ToString(),
														DateTime.Now.ToString(),
														curTerm.SchoolYear,
														text2
													}));
													arrayList.Add(string.Format("INSERT INTO [dbo].[ecb_TimeTable]\r\n           ([Id],[ColumnId],[ColumnPath],[TermID] ,[GradeId],[ClassId],[SubjectCode],[TeacherId],[Weekday],[Number],PlaceId,IsCover)\r\n            VALUES ('{0}','{1}' ,'{2}','{3}','{4}','{5}','{6}','{7}',{8} ,{9},'{10}',0)", new object[]
													{
														Guid.NewGuid(),
														num,
														curTerm.SchoolColumnPath,
														curTerm.ID,
														model.GradeId,
														guid4,
														array[0]["DictValue"].ToString(),
														empty,
														classCourse.weekday,
														classCourse.section,
														array2[0]["Id"]
													}));
												}
												else
												{
													bool flag19 = array.Length == 0;
													if (flag19)
													{
														kcb_timetable.log.Error("科目:" + classCourse.subName + "不存在");
														stringBuilder.Append("<li>科目:" + classCourse.subName + "不存在</li>");
													}
													bool flag20 = array2.Length == 0;
													if (flag20)
													{
														kcb_timetable.log.Error("地点:" + classCourse.roomName + "不存在");
														stringBuilder.Append("<li>地点:" + classCourse.roomName + "不存在</li>");
													}
												}
											}
											bool flag21 = arrayList.Count > 1;
											if (flag21)
											{
												int num4 = this.bllTimeTable.AddTranList(arrayList);
												num3 += num4;
											}
											arrayList.Clear();
										}
									}
								}
								kcb_timetable.log.Error("场地课表导入:" + num3.ToString() + "条");
								stringBuilder.Append("<li>同步场地课表:" + num3.ToString() + "条</li>");
							}
							num3 = 0;
							foreach (object obj in dataTable.Rows)
							{
								DataRow dataRow = (DataRow)obj;
								string value3 = new RequestHelper().RequestWithGet(string.Format(format3, dataRow["ID"], this.appId, this.appSecret));
								kcb_timetable.ReturnStuCourse returnStuCourse = JsonConvert.DeserializeObject<kcb_timetable.ReturnStuCourse>(value3);
								bool flag22 = returnStuCourse.retCode == "0";
								if (flag22)
								{
									kcb_timetable.log.Debug("Count:" + returnStuCourse.dataList.Count.ToString());
									foreach (kcb_timetable.data data in returnStuCourse.dataList)
									{
										Guid guid5;
										bool flag23 = Guid.TryParse(data.cardNo, out guid5);
										if (flag23)
										{
											ILog log2 = kcb_timetable.log;
											string str6 = "StudentId:";
											Guid guid3 = guid5;
											log2.Debug(str6 + guid3.ToString());
											ArrayList arrayList4 = arrayList;
											string str7 = "delete from ecb_TimeTable_stu where StudentId='";
											guid3 = guid5;
											arrayList4.Add(str7 + guid3.ToString() + "'");
											foreach (kcb_timetable.StuCourse stuCourse in data.courseVoList)
											{
												Guid guid6;
												bool flag24 = Guid.TryParse(stuCourse.classId, out guid6);
												if (flag24)
												{
													DataRow[] array3 = dataTable2.Select("[DictText]='" + stuCourse.subName + "'");
													DataRow[] array4 = dataTable3.Select("Name='" + stuCourse.classRoomName + "'");
													bool flag25 = array3.Length != 0 && array4.Length != 0;
													if (flag25)
													{
														Guid empty2;
														bool flag26 = !Guid.TryParse(stuCourse.teaThirdKey, out empty2);
														if (flag26)
														{
															empty2 = Guid.Empty;
														}
														arrayList.Add(string.Format("INSERT INTO [dbo].[ecb_TimeTable_stu]\r\n           ([Id],[ColumnId],[ColumnPath],[TermID] ,[StudentId],[ClassId],[ClassTypeCode],[SubjectNo],[SubjectType],[TeacherId],[Weekday],[Number],[LastEditTime],PlaceId)\r\n            VALUES ('{0}','{1}' ,'{2}','{3}','{4}','{5}','{6}','{7}',{8} ,'{9}',{10},{11},'{12}','{13}')", new object[]
														{
															Guid.NewGuid(),
															num,
															curTerm.SchoolColumnPath,
															curTerm.ID,
															guid5,
															(stuCourse.classType == 2) ? new Guid(stuCourse.classId).ToString() : dataRow["ID"],
															(stuCourse.classType == 2) ? "4" : "1",
															array3[0]["DictValue"].ToString(),
															stuCourse.subjectType,
															empty2,
															stuCourse.weekDay,
															stuCourse.courseSection,
															returnStuCourse.lastUpdateTime,
															array4[0]["Id"]
														}));
													}
													else
													{
														bool flag27 = array3.Length == 0;
														if (flag27)
														{
															kcb_timetable.log.Error("科目:" + stuCourse.subName + "不存在");
															stringBuilder.Append("<li>科目:" + stuCourse.subName + "不存在</li>");
														}
														bool flag28 = array4.Length == 0;
														if (flag28)
														{
															kcb_timetable.log.Error("地点:" + stuCourse.classRoomName + "不存在");
															stringBuilder.Append("<li>地点:" + stuCourse.classRoomName + "不存在</li>");
														}
													}
												}
												else
												{
													kcb_timetable.log.Error("班级ID格式有误:" + stuCourse.classId);
													stringBuilder.Append("<li>班级ID格式有误:" + stuCourse.classId + "</li>");
												}
											}
											bool flag29 = arrayList.Count > 1;
											if (flag29)
											{
												int num5 = this.bllTimeTable.AddTranList(arrayList);
												num3 += num5;
											}
											arrayList.Clear();
										}
										else
										{
											kcb_timetable.log.Error("学生ID格式有误:" + data.cardNo);
											stringBuilder.Append("<li>学生ID格式有误:" + data.cardNo + "</li>");
										}
									}
								}
							}
							stringBuilder.Append("<li>同步学生课表:" + num3.ToString() + "条</li>");
							resault.code = true;
						}
						else
						{
							ILog log3 = kcb_timetable.log;
							string[] array5 = new string[5];
							array5[0] = "同步班级信息错误:";
							array5[1] = returnClassData.retMessage;
							int num6 = 2;
							object obj2 = dataTable.Rows[0]["ClassName"];
							array5[num6] = ((obj2 != null) ? obj2.ToString() : null);
							array5[3] = "code:";
							int num7 = 4;
							object obj3 = dataTable.Rows[0]["ID"];
							array5[num7] = ((obj3 != null) ? obj3.ToString() : null);
							log3.Error(string.Concat(array5));
							StringBuilder stringBuilder3 = stringBuilder;
							string[] array6 = new string[6];
							array6[0] = "<li>同步班级信息错误:";
							array6[1] = returnClassData.retMessage;
							int num8 = 2;
							object obj4 = dataTable.Rows[0]["ClassName"];
							array6[num8] = ((obj4 != null) ? obj4.ToString() : null);
							array6[3] = "code:";
							int num9 = 4;
							object obj5 = dataTable.Rows[0]["ID"];
							array6[num9] = ((obj5 != null) ? obj5.ToString() : null);
							array6[5] = "</li>";
							stringBuilder3.Append(string.Concat(array6));
						}
					}
					else
					{
						kcb_timetable.log.Error("该学校" + num.ToString() + "没有当前学期");
						stringBuilder.Append("<li>该学校没有当前学期</li>");
						resault.msg = "该学校没有当前学期";
					}
				}
				else
				{
					kcb_timetable.log.Error("必要参数错误");
					stringBuilder.Append("<li>必要参数错误</li>");
					resault.msg = "必要参数错误";
				}
				resault.data = stringBuilder.ToString();
			}
			catch (Exception ex)
			{
				resault.data = resault.data + ex.ToString() + ex.StackTrace;
				kcb_timetable.log.Error(resault.data + ex.ToString() + ex.StackTrace);
			}
			context.Response.Write(JsonConvert.SerializeObject(resault));
		}

		// Token: 0x17000011 RID: 17
		// (get) Token: 0x060004B4 RID: 1204 RVA: 0x0006A644 File Offset: 0x00068844
		public bool IsReusable
		{
			get
			{
				return false;
			}
		}

		// Token: 0x04000971 RID: 2417
		private ECB.PC.BLL.ecb_TimeTable_stu bllTimeTable = new ECB.PC.BLL.ecb_TimeTable_stu();

		// Token: 0x04000972 RID: 2418
		private ECB.PC.BLL.JC_ClassInfos bllClassInfo = new ECB.PC.BLL.JC_ClassInfos();

		// Token: 0x04000973 RID: 2419
		private YunEdu.BLL.JC_GradeInfos bllGradeInfo = new YunEdu.BLL.JC_GradeInfos();

		// Token: 0x04000974 RID: 2420
		private YunEdu.BLL.aspnet_Membership bllMembership = new YunEdu.BLL.aspnet_Membership();

		// Token: 0x04000975 RID: 2421
		private ECB.PC.BLL.ecb_place bllPlace = new ECB.PC.BLL.ecb_place();

		// Token: 0x04000976 RID: 2422
		public string appId = ConfigurationManager.AppSettings["kcb_appId"].ToString();

		// Token: 0x04000977 RID: 2423
		public string appSecret = ConfigurationManager.AppSettings["kcb_appSecret"].ToString();

		// Token: 0x04000978 RID: 2424
		private static ILog log = LogManager.GetLogger(MethodBase.GetCurrentMethod().DeclaringType);

		// Token: 0x04000979 RID: 2425
		private AdminCommonJC _ac = new AdminCommonJC();

		// Token: 0x0400097A RID: 2426
		public string url = ConfigurationManager.AppSettings["kcb_url"].ToString();

		// Token: 0x020000C6 RID: 198
		public class Resault
		{
			// Token: 0x1700001F RID: 31
			// (get) Token: 0x060005C3 RID: 1475 RVA: 0x00090128 File Offset: 0x0008E328
			// (set) Token: 0x060005C4 RID: 1476 RVA: 0x00090130 File Offset: 0x0008E330
			public bool code { get; set; }

			// Token: 0x17000020 RID: 32
			// (get) Token: 0x060005C5 RID: 1477 RVA: 0x00090139 File Offset: 0x0008E339
			// (set) Token: 0x060005C6 RID: 1478 RVA: 0x00090141 File Offset: 0x0008E341
			public string msg { get; set; }

			// Token: 0x17000021 RID: 33
			// (get) Token: 0x060005C7 RID: 1479 RVA: 0x0009014A File Offset: 0x0008E34A
			// (set) Token: 0x060005C8 RID: 1480 RVA: 0x00090152 File Offset: 0x0008E352
			public string data { get; set; }
		}

		// Token: 0x020000C7 RID: 199
		public class ReturnData
		{
			// Token: 0x17000022 RID: 34
			// (get) Token: 0x060005CA RID: 1482 RVA: 0x0009015B File Offset: 0x0008E35B
			// (set) Token: 0x060005CB RID: 1483 RVA: 0x00090163 File Offset: 0x0008E363
			public string retCode { get; set; }

			// Token: 0x17000023 RID: 35
			// (get) Token: 0x060005CC RID: 1484 RVA: 0x0009016C File Offset: 0x0008E36C
			// (set) Token: 0x060005CD RID: 1485 RVA: 0x00090174 File Offset: 0x0008E374
			public string retMessage { get; set; }

			// Token: 0x17000024 RID: 36
			// (get) Token: 0x060005CE RID: 1486 RVA: 0x0009017D File Offset: 0x0008E37D
			// (set) Token: 0x060005CF RID: 1487 RVA: 0x00090185 File Offset: 0x0008E385
			public DateTime lastUpdateTime { get; set; }
		}

		// Token: 0x020000C8 RID: 200
		public class ReturnClassData : kcb_timetable.ReturnData
		{
			// Token: 0x17000025 RID: 37
			// (get) Token: 0x060005D1 RID: 1489 RVA: 0x0009018E File Offset: 0x0008E38E
			// (set) Token: 0x060005D2 RID: 1490 RVA: 0x00090196 File Offset: 0x0008E396
			public List<kcb_timetable.ClassData> dataList { get; set; }
		}

		// Token: 0x020000C9 RID: 201
		public class ClassData
		{
			// Token: 0x17000026 RID: 38
			// (get) Token: 0x060005D4 RID: 1492 RVA: 0x000901A8 File Offset: 0x0008E3A8
			// (set) Token: 0x060005D5 RID: 1493 RVA: 0x000901B0 File Offset: 0x0008E3B0
			public string pkId { get; set; }

			// Token: 0x17000027 RID: 39
			// (get) Token: 0x060005D6 RID: 1494 RVA: 0x000901B9 File Offset: 0x0008E3B9
			// (set) Token: 0x060005D7 RID: 1495 RVA: 0x000901C1 File Offset: 0x0008E3C1
			public string className { get; set; }

			// Token: 0x17000028 RID: 40
			// (get) Token: 0x060005D8 RID: 1496 RVA: 0x000901CA File Offset: 0x0008E3CA
			// (set) Token: 0x060005D9 RID: 1497 RVA: 0x000901D2 File Offset: 0x0008E3D2
			public int sortNum { get; set; }

			// Token: 0x17000029 RID: 41
			// (get) Token: 0x060005DA RID: 1498 RVA: 0x000901DB File Offset: 0x0008E3DB
			// (set) Token: 0x060005DB RID: 1499 RVA: 0x000901E3 File Offset: 0x0008E3E3
			public string roomName { get; set; }

			// Token: 0x1700002A RID: 42
			// (get) Token: 0x060005DC RID: 1500 RVA: 0x000901EC File Offset: 0x0008E3EC
			// (set) Token: 0x060005DD RID: 1501 RVA: 0x000901F4 File Offset: 0x0008E3F4
			public string gradeType { get; set; }

			// Token: 0x1700002B RID: 43
			// (get) Token: 0x060005DE RID: 1502 RVA: 0x000901FD File Offset: 0x0008E3FD
			// (set) Token: 0x060005DF RID: 1503 RVA: 0x00090205 File Offset: 0x0008E405
			public int classType { get; set; }

			// Token: 0x1700002C RID: 44
			// (get) Token: 0x060005E0 RID: 1504 RVA: 0x0009020E File Offset: 0x0008E40E
			// (set) Token: 0x060005E1 RID: 1505 RVA: 0x00090216 File Offset: 0x0008E416
			public string thirdClassKey { get; set; }
		}

		// Token: 0x020000CA RID: 202
		public class ReturnStuCourse : kcb_timetable.ReturnData
		{
			// Token: 0x1700002D RID: 45
			// (get) Token: 0x060005E3 RID: 1507 RVA: 0x0009021F File Offset: 0x0008E41F
			// (set) Token: 0x060005E4 RID: 1508 RVA: 0x00090227 File Offset: 0x0008E427
			public List<kcb_timetable.data> dataList { get; set; }
		}

		// Token: 0x020000CB RID: 203
		public class data
		{
			// Token: 0x1700002E RID: 46
			// (get) Token: 0x060005E6 RID: 1510 RVA: 0x00090230 File Offset: 0x0008E430
			// (set) Token: 0x060005E7 RID: 1511 RVA: 0x00090238 File Offset: 0x0008E438
			public string studentNo { get; set; }

			// Token: 0x1700002F RID: 47
			// (get) Token: 0x060005E8 RID: 1512 RVA: 0x00090241 File Offset: 0x0008E441
			// (set) Token: 0x060005E9 RID: 1513 RVA: 0x00090249 File Offset: 0x0008E449
			public string cardNo { get; set; }

			// Token: 0x17000030 RID: 48
			// (get) Token: 0x060005EA RID: 1514 RVA: 0x00090252 File Offset: 0x0008E452
			// (set) Token: 0x060005EB RID: 1515 RVA: 0x0009025A File Offset: 0x0008E45A
			public List<kcb_timetable.StuCourse> courseVoList { get; set; }
		}

		// Token: 0x020000CC RID: 204
		public class StuCourse
		{
			// Token: 0x17000031 RID: 49
			// (get) Token: 0x060005ED RID: 1517 RVA: 0x00090263 File Offset: 0x0008E463
			// (set) Token: 0x060005EE RID: 1518 RVA: 0x0009026B File Offset: 0x0008E46B
			public string pkId { get; set; }

			// Token: 0x17000032 RID: 50
			// (get) Token: 0x060005EF RID: 1519 RVA: 0x00090274 File Offset: 0x0008E474
			// (set) Token: 0x060005F0 RID: 1520 RVA: 0x0009027C File Offset: 0x0008E47C
			public string classId { get; set; }

			// Token: 0x17000033 RID: 51
			// (get) Token: 0x060005F1 RID: 1521 RVA: 0x00090285 File Offset: 0x0008E485
			// (set) Token: 0x060005F2 RID: 1522 RVA: 0x0009028D File Offset: 0x0008E48D
			public int classType { get; set; }

			// Token: 0x17000034 RID: 52
			// (get) Token: 0x060005F3 RID: 1523 RVA: 0x00090296 File Offset: 0x0008E496
			// (set) Token: 0x060005F4 RID: 1524 RVA: 0x0009029E File Offset: 0x0008E49E
			public string subName { get; set; }

			// Token: 0x17000035 RID: 53
			// (get) Token: 0x060005F5 RID: 1525 RVA: 0x000902A7 File Offset: 0x0008E4A7
			// (set) Token: 0x060005F6 RID: 1526 RVA: 0x000902AF File Offset: 0x0008E4AF
			public int subjectType { get; set; }

			// Token: 0x17000036 RID: 54
			// (get) Token: 0x060005F7 RID: 1527 RVA: 0x000902B8 File Offset: 0x0008E4B8
			// (set) Token: 0x060005F8 RID: 1528 RVA: 0x000902C0 File Offset: 0x0008E4C0
			public string teaThirdKey { get; set; }

			// Token: 0x17000037 RID: 55
			// (get) Token: 0x060005F9 RID: 1529 RVA: 0x000902C9 File Offset: 0x0008E4C9
			// (set) Token: 0x060005FA RID: 1530 RVA: 0x000902D1 File Offset: 0x0008E4D1
			public int courseSection { get; set; }

			// Token: 0x17000038 RID: 56
			// (get) Token: 0x060005FB RID: 1531 RVA: 0x000902DA File Offset: 0x0008E4DA
			// (set) Token: 0x060005FC RID: 1532 RVA: 0x000902E2 File Offset: 0x0008E4E2
			public int weekDay { get; set; }

			// Token: 0x17000039 RID: 57
			// (get) Token: 0x060005FD RID: 1533 RVA: 0x000902EB File Offset: 0x0008E4EB
			// (set) Token: 0x060005FE RID: 1534 RVA: 0x000902F3 File Offset: 0x0008E4F3
			public string classRoomName { get; set; }

			// Token: 0x1700003A RID: 58
			// (get) Token: 0x060005FF RID: 1535 RVA: 0x000902FC File Offset: 0x0008E4FC
			// (set) Token: 0x06000600 RID: 1536 RVA: 0x00090304 File Offset: 0x0008E504
			public string thirdClassKey { get; set; }
		}

		// Token: 0x020000CD RID: 205
		public class ReturnClassCourse : kcb_timetable.ReturnData
		{
			// Token: 0x1700003B RID: 59
			// (get) Token: 0x06000602 RID: 1538 RVA: 0x0009030D File Offset: 0x0008E50D
			// (set) Token: 0x06000603 RID: 1539 RVA: 0x00090315 File Offset: 0x0008E515
			public List<kcb_timetable.ClassCourse> dataList { get; set; }
		}

		// Token: 0x020000CE RID: 206
		public class ClassCourse
		{
			// Token: 0x1700003C RID: 60
			// (get) Token: 0x06000605 RID: 1541 RVA: 0x0009031E File Offset: 0x0008E51E
			// (set) Token: 0x06000606 RID: 1542 RVA: 0x00090326 File Offset: 0x0008E526
			public string pkId { get; set; }

			// Token: 0x1700003D RID: 61
			// (get) Token: 0x06000607 RID: 1543 RVA: 0x0009032F File Offset: 0x0008E52F
			// (set) Token: 0x06000608 RID: 1544 RVA: 0x00090337 File Offset: 0x0008E537
			public string classId { get; set; }

			// Token: 0x1700003E RID: 62
			// (get) Token: 0x06000609 RID: 1545 RVA: 0x00090340 File Offset: 0x0008E540
			// (set) Token: 0x0600060A RID: 1546 RVA: 0x00090348 File Offset: 0x0008E548
			public int classType { get; set; }

			// Token: 0x1700003F RID: 63
			// (get) Token: 0x0600060B RID: 1547 RVA: 0x00090351 File Offset: 0x0008E551
			// (set) Token: 0x0600060C RID: 1548 RVA: 0x00090359 File Offset: 0x0008E559
			public string subName { get; set; }

			// Token: 0x17000040 RID: 64
			// (get) Token: 0x0600060D RID: 1549 RVA: 0x00090362 File Offset: 0x0008E562
			// (set) Token: 0x0600060E RID: 1550 RVA: 0x0009036A File Offset: 0x0008E56A
			public int subType { get; set; }

			// Token: 0x17000041 RID: 65
			// (get) Token: 0x0600060F RID: 1551 RVA: 0x00090373 File Offset: 0x0008E573
			// (set) Token: 0x06000610 RID: 1552 RVA: 0x0009037B File Offset: 0x0008E57B
			public string teachThirdKey { get; set; }

			// Token: 0x17000042 RID: 66
			// (get) Token: 0x06000611 RID: 1553 RVA: 0x00090384 File Offset: 0x0008E584
			// (set) Token: 0x06000612 RID: 1554 RVA: 0x0009038C File Offset: 0x0008E58C
			public int section { get; set; }

			// Token: 0x17000043 RID: 67
			// (get) Token: 0x06000613 RID: 1555 RVA: 0x00090395 File Offset: 0x0008E595
			// (set) Token: 0x06000614 RID: 1556 RVA: 0x0009039D File Offset: 0x0008E59D
			public int weekday { get; set; }

			// Token: 0x17000044 RID: 68
			// (get) Token: 0x06000615 RID: 1557 RVA: 0x000903A6 File Offset: 0x0008E5A6
			// (set) Token: 0x06000616 RID: 1558 RVA: 0x000903AE File Offset: 0x0008E5AE
			public string roomName { get; set; }

			// Token: 0x17000045 RID: 69
			// (get) Token: 0x06000617 RID: 1559 RVA: 0x000903B7 File Offset: 0x0008E5B7
			// (set) Token: 0x06000618 RID: 1560 RVA: 0x000903BF File Offset: 0x0008E5BF
			public string thirdClassKey { get; set; }
		}
	}
}
