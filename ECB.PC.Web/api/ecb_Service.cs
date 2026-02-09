using System;
using System.ComponentModel;
using System.Data;
using System.Web.Security;
using System.Web.Services;
using ECB.PC.BLL;
using ECB.PC.Model;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using YunEdu.BLL;
using YunEdu.Common.DEncrypt;
using YunEdu.Model;

namespace ECB.PC.Web.api
{
	// Token: 0x020000AD RID: 173
	[WebService(Namespace = "http://tempuri.org/")]
	[WebServiceBinding(ConformsTo = WsiProfiles.BasicProfile1_1)]
	[ToolboxItem(false)]
	public class ecb_Service : WebService
	{
		// Token: 0x060004AE RID: 1198 RVA: 0x00068658 File Offset: 0x00066858
		[WebMethod]
		public string HelloWorld()
		{
			return "Hello World";
		}

		// Token: 0x060004AF RID: 1199 RVA: 0x00068670 File Offset: 0x00066870
		[WebMethod(Description = "登录")]
		public string UserLogin(string _userName, string _pwd)
		{
			ecb_Service.ActionResult actionResult = new ecb_Service.ActionResult();
			try
			{
				bool flag = !base.User.Identity.IsAuthenticated;
				if (flag)
				{
					MembershipUser user = Membership.GetUser(_userName);
					bool flag2 = user == null;
					if (flag2)
					{
						string text = new YunEdu.BLL.aspnet_Users().GetUserNameByAliasAccount(_userName);
						bool flag3 = !string.IsNullOrEmpty(text);
						if (flag3)
						{
							_userName = text;
							user = Membership.GetUser(_userName);
						}
					}
					bool flag4 = user == null;
					if (flag4)
					{
						string text = new YunEdu.BLL.aspnet_Users().GetUserNameByMobilePhone(DESEncrypt.Encrypt(_userName));
						bool flag5 = !string.IsNullOrEmpty(text);
						if (flag5)
						{
							_userName = text;
							user = Membership.GetUser(_userName);
						}
					}
					bool flag6 = user == null;
					if (flag6)
					{
						string text = new YunEdu.BLL.aspnet_Users().GetUserNameByIdCardNo(_userName);
						bool flag7 = !string.IsNullOrEmpty(text);
						if (flag7)
						{
							_userName = text;
							user = Membership.GetUser(_userName);
						}
					}
					bool flag8 = user == null;
					if (flag8)
					{
						actionResult.msg = "消息：无效的用户名！";
						actionResult.code = "err";
					}
					else
					{
						bool isLockedOut = user.IsLockedOut;
						if (isLockedOut)
						{
							actionResult.msg = "消息：此用户因为错误登录次数过多已被系统锁定！请联系管理员解锁！";
							actionResult.code = "err";
						}
						else
						{
							bool flag9 = Membership.ValidateUser(_userName, _pwd);
							if (flag9)
							{
								actionResult.msg = "消息：认证成功！";
								actionResult.code = "ok";
								string g = user.ProviderUserKey.ToString();
								Guid userId = new Guid(g);
								YunEdu.BLL.aspnet_Membership aspnet_Membership = new YunEdu.BLL.aspnet_Membership();
								YunEdu.Model.aspnet_Membership model = aspnet_Membership.GetModel(userId);
								actionResult.data = model;
							}
							else
							{
								actionResult.msg = "消息：认证验证失败，请确定用户名和密码是否正确！";
								actionResult.code = "err";
							}
						}
					}
				}
				else
				{
					actionResult.msg = "消息：认证成功！";
					actionResult.code = "ok";
				}
			}
			catch (Exception ex)
			{
				actionResult.msg = "消息：认证验证失败，原因：" + ex.Message;
				actionResult.code = "err";
			}
			return JsonConvert.SerializeObject(actionResult);
		}

		// Token: 0x060004B0 RID: 1200 RVA: 0x00068884 File Offset: 0x00066A84
		[WebMethod(Description = "获取职教计划")]
		public string GetTeachingPlan(string ColumnPath, string _userName, string _pwd)
		{
			ecb_Service.ActionResult actionResult = new ecb_Service.ActionResult();
			try
			{
				JObject jobject = (JObject)JsonConvert.DeserializeObject(this.UserLogin(_userName, _pwd));
				bool flag = jobject["code"].ToString() == "ok";
				if (flag)
				{
					DataTable dataTable = new ECB.PC.BLL.ecb_Teaching().GetListByColumnPath(ColumnPath).Tables[0];
					bool flag2 = dataTable.Rows.Count > 0;
					if (flag2)
					{
						actionResult.code = "ok";
					}
					else
					{
						actionResult.code = "err";
						actionResult.msg = "消息：获取职教计划失败，原因：暂无数据";
					}
					actionResult.data = dataTable;
				}
				else
				{
					actionResult.code = "errs";
					actionResult.msg = "消息：获取职教计划失败，原因：当前账号用户不正确,请重新登录";
				}
			}
			catch (Exception ex)
			{
				actionResult.msg = "消息：获取职教计划失败，原因：" + ex.Message;
			}
			return JsonConvert.SerializeObject(actionResult);
		}

		// Token: 0x060004B1 RID: 1201 RVA: 0x00068984 File Offset: 0x00066B84
		[WebMethod(Description = "获取课表并且上传")]
		public string UpTimeTable(string dtTimeTable, string _userName, string _pwd)
		{
			ecb_Service.ActionResult actionResult = new ecb_Service.ActionResult();
			try
			{
				JObject jobject = (JObject)JsonConvert.DeserializeObject(this.UserLogin(_userName, _pwd));
				bool flag = jobject["code"].ToString() == "ok";
				if (flag)
				{
					JObject jobject2 = JObject.Parse(jobject["data"].ToString());
					bool flag2 = jobject2 != null;
					if (flag2)
					{
						new ECB.PC.BLL.ecb_TimeTable().DeleteByWhere(" ColumnPath+'|' LIKE '" + jobject2["ColumnPath"].ToString() + "|%'");
					}
					DataTable dataTable = JsonConvert.DeserializeObject<DataTable>(dtTimeTable);
					bool flag3 = dataTable.Rows.Count > 0;
					if (flag3)
					{
						foreach (object obj in dataTable.Rows)
						{
							DataRow dataRow = (DataRow)obj;
							try
							{
								YunEdu.BLL.BM_Areas bm_Areas = new YunEdu.BLL.BM_Areas();
								string str = "ColumnPath='";
								object obj2 = dataRow["本校名称"];
								DataTable dataTable2 = bm_Areas.GetList(str + ((obj2 != null) ? obj2.ToString() : null) + "'").Tables[0];
								bool flag4 = dataTable2.Rows.Count > 0;
								if (flag4)
								{
									YunEdu.Model.JC_TermInfos curTerm = new YunEdu.BLL.JC_TermInfos().GetCurTerm(Convert.ToInt32(dataTable2.Rows[0]["ColumnID"].ToString()));
									bool flag5 = curTerm != null;
									if (flag5)
									{
										ECB.PC.Model.ecb_TimeTable ecb_TimeTable = new ECB.PC.Model.ecb_TimeTable();
										ecb_TimeTable.ColumnId = Convert.ToInt32(dataTable2.Rows[0]["ColumnID"].ToString());
										ecb_TimeTable.ColumnPath = dataTable2.Rows[0]["ColumnPath"].ToString();
										ecb_TimeTable.TermID = curTerm.ID;
										YunEdu.BLL.JC_GradeInfos jc_GradeInfos = new YunEdu.BLL.JC_GradeInfos();
										int top = 0;
										string str2 = "SchoolYear='{0}' and SchoolColumnId={1} AND GradeName='";
										object obj3 = dataRow["年级"];
										DataTable dataTable3 = jc_GradeInfos.GetList(top, string.Format(str2 + ((obj3 != null) ? obj3.ToString() : null) + "'", curTerm.SchoolYear, curTerm.SchoolColumnId), "OrderId").Tables[0];
										bool flag6 = dataTable3.Rows.Count > 0;
										if (flag6)
										{
											ecb_TimeTable.GradeId = new Guid(dataTable3.Rows[0]["ID"].ToString());
											YunEdu.BLL.JC_ClassInfos jc_ClassInfos = new YunEdu.BLL.JC_ClassInfos();
											string[] array = new string[5];
											array[0] = "ClassName='";
											int num = 1;
											object obj4 = dataRow["班级"];
											array[num] = ((obj4 != null) ? obj4.ToString() : null);
											array[2] = "' AND GradeId='";
											array[3] = ecb_TimeTable.GradeId.ToString();
											array[4] = "' ";
											DataTable dataTable4 = jc_ClassInfos.GetList(string.Concat(array), "*", "OrderId").Tables[0];
											bool flag7 = dataTable4.Rows.Count > 0;
											if (flag7)
											{
												ecb_TimeTable.ClassId = new Guid(dataTable4.Rows[0]["ID"].ToString());
												ecb_TimeTable.LessonTime = "";
												string text = dataRow["星期"].ToString();
												string text2 = text;
												uint num2 = <PrivateImplementationDetails>.ComputeStringHash(text2);
												if (num2 <= 2486970984U)
												{
													if (num2 <= 1397251093U)
													{
														if (num2 != 1263030141U)
														{
															if (num2 == 1397251093U)
															{
																if (text2 == "星期五")
																{
																	ecb_TimeTable.Weekday = 5;
																}
															}
														}
														else if (text2 == "星期二")
														{
															ecb_TimeTable.Weekday = 2;
														}
													}
													else if (num2 != 1653351602U)
													{
														if (num2 == 2486970984U)
														{
															if (text2 == "星期四")
															{
																ecb_TimeTable.Weekday = 4;
															}
														}
													}
													else if (text2 == "星期日")
													{
														ecb_TimeTable.Weekday = 7;
													}
												}
												else if (num2 <= 3209130777U)
												{
													if (num2 != 2787936446U)
													{
														if (num2 == 3209130777U)
														{
															if (text2 == "星期一")
															{
																ecb_TimeTable.Weekday = 1;
															}
														}
													}
													else if (text2 == "星期天")
													{
														ecb_TimeTable.Weekday = 7;
													}
												}
												else if (num2 != 3326574110U)
												{
													if (num2 == 3929639882U)
													{
														if (text2 == "星期六")
														{
															ecb_TimeTable.Weekday = 6;
														}
													}
												}
												else if (text2 == "星期三")
												{
													ecb_TimeTable.Weekday = 3;
												}
												ecb_TimeTable.Number = Convert.ToInt32(dataRow["节次"].ToString());
												YunEdu.BLL.Site_Dictionary site_Dictionary = new YunEdu.BLL.Site_Dictionary();
												string str3 = "DictTypeId='28' AND DictText='";
												object obj5 = dataRow["课程"];
												DataTable dataTable5 = site_Dictionary.GetList(str3 + ((obj5 != null) ? obj5.ToString() : null) + "'").Tables[0];
												bool flag8 = dataTable5.Rows.Count > 0;
												if (flag8)
												{
													ecb_TimeTable.SubjectCode = dataTable5.Rows[0]["DictValue"].ToString();
													YunEdu.BLL.aspnet_Membership aspnet_Membership = new YunEdu.BLL.aspnet_Membership();
													string[] array2 = new string[5];
													array2[0] = "UserName='";
													int num3 = 1;
													object obj6 = dataRow["教师编号"];
													array2[num3] = ((obj6 != null) ? obj6.ToString() : null);
													array2[2] = "' AND  ColumnId ='";
													array2[3] = dataTable2.Rows[0]["ColumnID"].ToString();
													array2[4] = "'";
													DataTable dataTable6 = aspnet_Membership.GetList(string.Concat(array2)).Tables[0];
													bool flag9 = dataTable6.Rows.Count > 0;
													if (flag9)
													{
														ecb_TimeTable.TeacherId = new Guid(dataTable6.Rows[0]["UserId"].ToString());
														DataTable dataTable7 = new ECB.PC.BLL.ecb_place().GetList(string.Concat(new string[]
														{
															" Name='",
															dataRow["场地"].ToString(),
															"' AND  ColumnId ='",
															dataTable2.Rows[0]["ColumnID"].ToString(),
															"'"
														})).Tables[0];
														bool flag10 = dataTable7.Rows.Count > 0;
														if (flag10)
														{
															ecb_TimeTable.PlaceId = new Guid(dataTable7.Rows[0]["Id"].ToString());
														}
														else
														{
															ecb_TimeTable.PlaceId = Guid.Empty;
														}
														ecb_TimeTable.WeekType = dataRow["单双周课"].ToString();
														ecb_TimeTable.IsCover = false;
														new ECB.PC.BLL.ecb_TimeTable().Add(ecb_TimeTable);
													}
												}
											}
										}
									}
								}
							}
							catch (Exception ex)
							{
							}
						}
						actionResult.code = "ok";
					}
					else
					{
						actionResult.code = "err";
						actionResult.msg = "消息：上传课表失败，原因：课表数据为空";
					}
				}
				else
				{
					actionResult.code = "errs";
					actionResult.msg = "消息：上传课表失败，原因：当前账号用户不正确,请重新登录";
				}
			}
			catch (Exception ex2)
			{
				actionResult.code = "err";
				actionResult.msg = "消息：上传课表失败，原因：" + ex2.Message;
			}
			return JsonConvert.SerializeObject(actionResult);
		}

		// Token: 0x020000C5 RID: 197
		public class ActionResult
		{
			// Token: 0x1700001C RID: 28
			// (get) Token: 0x060005BC RID: 1468 RVA: 0x000900F5 File Offset: 0x0008E2F5
			// (set) Token: 0x060005BD RID: 1469 RVA: 0x000900FD File Offset: 0x0008E2FD
			public string code { get; set; }

			// Token: 0x1700001D RID: 29
			// (get) Token: 0x060005BE RID: 1470 RVA: 0x00090106 File Offset: 0x0008E306
			// (set) Token: 0x060005BF RID: 1471 RVA: 0x0009010E File Offset: 0x0008E30E
			public string msg { get; set; }

			// Token: 0x1700001E RID: 30
			// (get) Token: 0x060005C0 RID: 1472 RVA: 0x00090117 File Offset: 0x0008E317
			// (set) Token: 0x060005C1 RID: 1473 RVA: 0x0009011F File Offset: 0x0008E31F
			public object data { get; set; }
		}
	}
}
