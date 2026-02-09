using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Text;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using Wuqi.Webdiyer;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Common;
using YunEdu.Model;

namespace ECB.PC.Web.Admin.pkc_manage
{
	// Token: 0x020000BC RID: 188
	public class pkc_subjectteacher_list : AdminCommonJC
	{
		// Token: 0x06000537 RID: 1335 RVA: 0x0007C72C File Offset: 0x0007A92C
		protected void Page_Load(object sender, EventArgs e)
		{
			bool flag = base.Request.QueryString["id"] != null;
			if (flag)
			{
				this.id = base.Request.QueryString["id"].ToString();
			}
			bool flag2 = !base.IsPostBack;
			if (flag2)
			{
				this.InitControls();
				this.BindData();
			}
		}

		// Token: 0x06000538 RID: 1336 RVA: 0x00007CA4 File Offset: 0x00005EA4
		protected override void OnLoadComplete(EventArgs e)
		{
			base.InitControlAuthority(this);
		}

		// Token: 0x06000539 RID: 1337 RVA: 0x0007C798 File Offset: 0x0007A998
		private string GetWhere()
		{
			StringBuilder stringBuilder = new StringBuilder();
			string empty = string.Empty;
			string empty2 = string.Empty;
			bool flag = base.Request.QueryString["id"] != null;
			if (flag)
			{
				stringBuilder.Append("a.TestId='" + base.Request.QueryString["id"].ToString() + "'");
				bool flag2 = !string.IsNullOrEmpty(this.dorpShowSize.SelectedValue) && !this.dorpShowSize.SelectedValue.ToString().Equals("0");
				if (flag2)
				{
					this.AspNetPager1.PageSize = int.Parse(this.dorpShowSize.SelectedValue);
				}
				bool flag3 = !string.IsNullOrEmpty(this.ddlsubject.SelectedValue) && !this.ddlsubject.SelectedValue.ToString().Equals("0");
				if (flag3)
				{
					bool flag4 = stringBuilder.Length > 0;
					if (flag4)
					{
						stringBuilder.Append(" and SubjectId='" + this.ddlsubject.SelectedValue + "'");
					}
				}
				bool flag5 = !string.IsNullOrEmpty(this.dropType.SelectedValue) && !this.dropType.SelectedValue.ToString().Equals("0");
				if (flag5)
				{
					bool flag6 = stringBuilder.Length > 0;
					if (flag6)
					{
						stringBuilder.Append(" and ");
					}
					string text = StringPlus.Filter(this.inputName.Text, "html");
					string selectedValue = this.dropType.SelectedValue;
					string a = selectedValue;
					if (a == "1")
					{
						stringBuilder.Append(" b.TName like '%" + this.inputName.Text + "%'");
					}
				}
			}
			else
			{
				stringBuilder.Append("1<>1");
			}
			return stringBuilder.ToString();
		}

		// Token: 0x0600053A RID: 1338 RVA: 0x0007C99C File Offset: 0x0007AB9C
		private void BindData()
		{
			this.strWhere = this.GetWhere();
			DataTable dataTable = new DataTable();
			this.AspNetPager1.RecordCount = GetRecordByPageOrder.GetCount("PKC_TeacherSubjects a left join UserInfos b on a.TeacherId=b.UserID", this.strWhere, null);
			this.modeltests = this.blltests.GetModel(new Guid(this.id));
			dataTable.Columns.Add("ID");
			dataTable.Columns.Add("InvigilatorNum");
			dataTable.Columns.Add("InvigilatorTeacher");
			dataTable.Columns.Add("SubjectName");
			dataTable.Columns.Add("StartTime");
			dataTable.Columns.Add("EndTime");
			dataTable.Columns.Add("RoomNum");
			dataTable.Columns.Add("RoomLocation");
			foreach (object obj in GetRecordByPageOrder.GetList("PKC_TeacherSubjects a left join UserInfos b on a.TeacherId=b.UserID", this.AspNetPager1.PageSize, this.AspNetPager1.CurrentPageIndex, "a.*,b.TName", this.strWhere, " a.CreateTime asc ", null).Tables[0].Rows)
			{
				DataRow dataRow = (DataRow)obj;
				DataRow dataRow2 = dataTable.NewRow();
				dataRow2["ID"] = dataRow["ID"];
				this.modelrooms = this.bllrooms.GetModel(new Guid(dataRow["RoomId"].ToString()));
				bool flag = this.modelrooms != null;
				if (flag)
				{
					dataRow2["RoomNum"] = this.modelrooms.RoomNum;
					dataRow2["RoomLocation"] = this.modelrooms.RoomLocation;
				}
				this.modeltests = this.blltests.GetModel(new Guid(this.id));
				bool flag2 = this.modeltests != null;
				if (flag2)
				{
					dataRow2["InvigilatorNum"] = this.modeltests.InvigilatorNum;
				}
				dataRow2["InvigilatorTeacher"] = dataRow["TName"].ToString();
				this.modelsubjects = this.bllsubjects.GetModel(new Guid(dataRow["SubjectId"].ToString()));
				bool flag3 = this.modelsubjects != null;
				if (flag3)
				{
					dataRow2["SubjectName"] = this.modelsubjects.SubjectName;
					dataRow2["StartTime"] = this.modelsubjects.StartTime;
					dataRow2["EndTime"] = this.modelsubjects.EndTime;
				}
				dataTable.Rows.Add(dataRow2);
			}
			this.gvTestTeachersList.DataSource = dataTable;
			this.gvTestTeachersList.DataBind();
		}

		// Token: 0x0600053B RID: 1339 RVA: 0x0007CCB0 File Offset: 0x0007AEB0
		protected void btnDelAll_Click(object sender, EventArgs e)
		{
			bool flag = this.bllteachersubjects.DeleteAll(new Guid(this.id));
			if (flag)
			{
				MessageBox.Show(this, "删除成功！");
			}
			else
			{
				MessageBox.Show(this, "删除失败！");
			}
			this.BindData();
		}

		// Token: 0x0600053C RID: 1340 RVA: 0x0007CD00 File Offset: 0x0007AF00
		private void InitControls()
		{
			GetRecordByPageOrder.BindColumnList("PKC_Subjects", "SubjectName,ID", "SubjectName", "ID", "TestId='" + this.id + "'", "SubjectCode asc", this.ddlsubject, "0", true, "请选择");
		}

		// Token: 0x0600053D RID: 1341 RVA: 0x0007CD53 File Offset: 0x0007AF53
		protected void AspNetPager1_PageChanged(object sender, EventArgs e)
		{
			this.BindData();
		}

		// Token: 0x0600053E RID: 1342 RVA: 0x0007CD53 File Offset: 0x0007AF53
		protected void btnSearch_Click(object sender, EventArgs e)
		{
			this.BindData();
		}

		// Token: 0x0600053F RID: 1343 RVA: 0x000707E6 File Offset: 0x0006E9E6
		protected void btnBack_Click(object sender, EventArgs e)
		{
			base.Response.Redirect("pkc_tests_list.aspx?MenuId=" + base.Request.QueryString["MenuId"]);
		}

		// Token: 0x06000540 RID: 1344 RVA: 0x0007CD60 File Offset: 0x0007AF60
		protected void btnPTeacher_Click(object sender, EventArgs e)
		{
			bool flag = GetRecordByPageOrder.GetCount("PKC_TeacherSubjects", string.Concat(new string[]
			{
				"TestId='",
				this.id,
				"' and TeacherId='",
				Guid.Empty.ToString(),
				"'"
			}), null) == 0 && GetRecordByPageOrder.GetCount("PKC_TeacherSubjects", "TestId='" + this.id + "'", null) != 0;
			if (flag)
			{
				MessageBox.Show(this, "已排完！");
			}
			else
			{
				bool flag2 = GetRecordByPageOrder.GetCount("PKC_Subjects", "TestId='" + this.id + "' and OrderNum is not null and OrderNum<>0", null) < GetRecordByPageOrder.GetCount("PKC_Subjects", "TestId='" + this.id + "'", null);
				if (flag2)
				{
					MessageBox.Show(this, "请到科目管理为科目加上场次序号才可排监考！");
				}
				else
				{
					bool flag3 = false;
					foreach (object obj in GetRecordByPageOrder.GetListByVW("PKC_TestTeachers", 0, "*", "TestId='" + this.id + "' and Position=1 and JianKaoCount<>0", "newid()", null).Tables[0].Rows)
					{
						DataRow dataRow = (DataRow)obj;
						bool flag4 = dataRow["JianKaoCount"] != null;
						if (flag4)
						{
							bool flag5 = true;
							string text = "100";
							int num = 0;
							int num2 = 0;
							int num3 = 0;
							while (num3 < 2 && flag5)
							{
								bool flag6 = num3 == 0 && !flag3;
								if (flag6)
								{
									foreach (object obj2 in GetRecordByPageOrder.GetListByVW("PKC_Subjects", 0, "ID,OrderNum", "TestId='" + this.id + "'", "OrderNum", null).Tables[0].Rows)
									{
										DataRow dataRow2 = (DataRow)obj2;
										num = 0;
										for (int i = 0; i < text.Split(new char[]
										{
											','
										}).Length; i++)
										{
											bool flag7 = text.Split(new char[]
											{
												','
											})[i].Equals(dataRow2["OrderNum"].ToString());
											if (flag7)
											{
												num = 1;
												break;
											}
										}
										bool flag8 = num != 1;
										if (flag8)
										{
											string vwName = "PKC_TeacherSubjects";
											int top = 0;
											string fldName = "ID";
											string[] array = new string[7];
											array[0] = "TestId='";
											array[1] = this.id;
											array[2] = "' and TeacherId='";
											array[3] = Guid.Empty.ToString();
											array[4] = "' and SubjectId='";
											int num4 = 5;
											object obj3 = dataRow2["ID"];
											array[num4] = ((obj3 != null) ? obj3.ToString() : null);
											array[6] = "'";
											DataSet listByVW = GetRecordByPageOrder.GetListByVW(vwName, top, fldName, string.Concat(array), "", null);
											bool flag9 = listByVW != null && listByVW.Tables.Count != 0 && listByVW.Tables[0].Rows.Count != 0;
											if (flag9)
											{
												this.modelteachersubjects = this.bllteachersubjects.GetModel(new Guid(listByVW.Tables[0].Rows[0]["ID"].ToString()));
												this.modelteachersubjects.TeacherId = (Guid)dataRow["UserId"];
												this.bllteachersubjects.Update(this.modelteachersubjects);
												string str = text;
												string str2 = ",";
												object obj4 = dataRow2["OrderNum"];
												text = str + str2 + ((obj4 != null) ? obj4.ToString() : null);
												num2++;
												string tbName = "PKC_TeacherSubjects";
												string[] array2 = new string[5];
												array2[0] = "TestId='";
												array2[1] = this.id;
												array2[2] = "' and TeacherId='";
												int num5 = 3;
												object obj5 = dataRow["UserId"];
												array2[num5] = ((obj5 != null) ? obj5.ToString() : null);
												array2[4] = "'";
												bool flag10 = GetRecordByPageOrder.GetCount(tbName, string.Concat(array2), null) == (int)dataRow["JianKaoCount"];
												if (flag10)
												{
													flag5 = false;
													break;
												}
											}
										}
										bool flag11 = !flag5;
										if (flag11)
										{
											break;
										}
									}
									bool flag12 = num2 < (int)dataRow["JianKaoCount"];
									if (flag12)
									{
										flag3 = true;
									}
								}
								else
								{
									foreach (object obj6 in GetRecordByPageOrder.GetListByVW("PKC_TeacherSubjects left join PKC_Subjects on SubjectId=PKC_Subjects.ID", 0, "PKC_TeacherSubjects.ID,SubjectId,OrderNum", string.Concat(new string[]
									{
										"PKC_TeacherSubjects.TestId='",
										this.id,
										"' and  TeacherId='",
										Guid.Empty.ToString(),
										"'"
									}), "newid()", null).Tables[0].Rows)
									{
										DataRow dataRow3 = (DataRow)obj6;
										num = 0;
										string tbName2 = "PKC_TeacherSubjects";
										string[] array3 = new string[5];
										array3[0] = "TestId='";
										array3[1] = this.id;
										array3[2] = "' and TeacherId='";
										int num6 = 3;
										object obj7 = dataRow["UserId"];
										array3[num6] = ((obj7 != null) ? obj7.ToString() : null);
										array3[4] = "'";
										bool flag13 = GetRecordByPageOrder.GetCount(tbName2, string.Concat(array3), null) == (int)dataRow["JianKaoCount"];
										if (flag13)
										{
											break;
										}
										for (int j = 0; j < text.Split(new char[]
										{
											','
										}).Length; j++)
										{
											bool flag14 = text.Split(new char[]
											{
												','
											})[j].Equals(dataRow3["OrderNum"].ToString());
											if (flag14)
											{
												num = 2;
												break;
											}
										}
										bool flag15 = num == 2;
										if (flag15)
										{
											string vwName2 = "PKC_TestTeachers";
											int top2 = 0;
											string fldName2 = "UserId";
											string[] array4 = new string[7];
											array4[0] = "TestId='";
											array4[1] = this.id;
											array4[2] = "' and UserId not in('";
											array4[3] = Guid.Empty.ToString();
											array4[4] = "','";
											int num7 = 5;
											object obj8 = dataRow["UserId"];
											array4[num7] = ((obj8 != null) ? obj8.ToString() : null);
											array4[6] = "') and Position=1 and JianKaoCount<>0";
											DataSet listByVW2 = GetRecordByPageOrder.GetListByVW(vwName2, top2, fldName2, string.Concat(array4), "newid()", null);
											foreach (object obj9 in listByVW2.Tables[0].Rows)
											{
												DataRow dataRow4 = (DataRow)obj9;
												num = 0;
												string vwName3 = "PKC_TeacherSubjects left join PKC_Subjects on SubjectId=PKC_Subjects.ID";
												int top3 = 0;
												string fldName3 = "SubjectId,OrderNum";
												string[] array5 = new string[5];
												array5[0] = "PKC_TeacherSubjects.TestId='";
												array5[1] = this.id;
												array5[2] = "' and  TeacherId='";
												int num8 = 3;
												object obj10 = dataRow4["UserId"];
												array5[num8] = ((obj10 != null) ? obj10.ToString() : null);
												array5[4] = "'";
												foreach (object obj11 in GetRecordByPageOrder.GetListByVW(vwName3, top3, fldName3, string.Concat(array5), "", null).Tables[0].Rows)
												{
													DataRow dataRow5 = (DataRow)obj11;
													bool flag16 = dataRow3["OrderNum"].ToString().Equals(dataRow5["OrderNum"].ToString());
													if (flag16)
													{
														num = 3;
														break;
													}
												}
												bool flag17 = num != 3;
												if (flag17)
												{
													string vwName4 = "PKC_TeacherSubjects left join PKC_Subjects on SubjectId=PKC_Subjects.ID";
													int top4 = 0;
													string fldName4 = "PKC_TeacherSubjects.ID,SubjectId,OrderNum";
													string[] array6 = new string[7];
													array6[0] = "PKC_TeacherSubjects.TestId='";
													array6[1] = this.id;
													array6[2] = "' and  TeacherId='";
													int num9 = 3;
													object obj12 = dataRow4["UserId"];
													array6[num9] = ((obj12 != null) ? obj12.ToString() : null);
													array6[4] = "' and OrderNum not in(";
													array6[5] = text;
													array6[6] = ")";
													DataSet listByVW3 = GetRecordByPageOrder.GetListByVW(vwName4, top4, fldName4, string.Concat(array6), "", null);
													bool flag18 = listByVW3 != null && listByVW3.Tables.Count != 0 && listByVW3.Tables[0].Rows.Count != 0;
													if (flag18)
													{
														string g = dataRow4["UserId"].ToString();
														this.modelteachersubjects = this.bllteachersubjects.GetModel(new Guid(listByVW3.Tables[0].Rows[0]["ID"].ToString()));
														this.modelteachersubjects.TeacherId = (Guid)dataRow["UserId"];
														this.bllteachersubjects.Update(this.modelteachersubjects);
														this.modelteachersubjects = this.bllteachersubjects.GetModel(new Guid(dataRow3["ID"].ToString()));
														this.modelteachersubjects.TeacherId = new Guid(g);
														this.bllteachersubjects.Update(this.modelteachersubjects);
														string str3 = text;
														string str4 = ",";
														object obj13 = listByVW3.Tables[0].Rows[0]["OrderNum"];
														text = str3 + str4 + ((obj13 != null) ? obj13.ToString() : null);
														break;
													}
												}
											}
										}
										else
										{
											this.modelteachersubjects = this.bllteachersubjects.GetModel(new Guid(dataRow3["ID"].ToString()));
											this.modelteachersubjects.TeacherId = (Guid)dataRow["UserId"];
											this.bllteachersubjects.Update(this.modelteachersubjects);
											string str5 = text;
											string str6 = ",";
											object obj14 = dataRow3["OrderNum"];
											text = str5 + str6 + ((obj14 != null) ? obj14.ToString() : null);
										}
									}
								}
								num3++;
							}
						}
						else
						{
							MessageBox.Show(this, "请先设置每个老师的监考场次！");
						}
					}
					this.BindData();
					MessageBox.Show(this, "监考编排完成！");
				}
			}
		}

		// Token: 0x06000541 RID: 1345 RVA: 0x0007D838 File Offset: 0x0007BA38
		protected void btnPTeacher2_Click(object sender, EventArgs e)
		{
			bool flag = GetRecordByPageOrder.GetCount("PKC_TeacherSubjects", string.Concat(new string[]
			{
				"TestId='",
				this.id,
				"' and TeacherId='",
				Guid.Empty.ToString(),
				"'"
			}), null) == 0 && GetRecordByPageOrder.GetCount("PKC_TeacherSubjects", "TestId='" + this.id + "'", null) != 0;
			if (flag)
			{
				MessageBox.Show(this, "已排完！");
			}
			else
			{
				bool flag2 = GetRecordByPageOrder.GetCount("PKC_Subjects", "TestId='" + this.id + "' and OrderNum is not null and OrderNum<>0", null) < GetRecordByPageOrder.GetCount("PKC_Subjects", "TestId='" + this.id + "'", null);
				if (flag2)
				{
					MessageBox.Show(this, "请到科目管理为科目加上场次序号才可排监考！");
				}
				else
				{
					int count = GetRecordByPageOrder.GetCount("PKC_TestUsers", "TestId='" + this.id + "' and PropertyCode=" + 1.ToString(), null);
					int count2 = GetRecordByPageOrder.GetCount("PKC_TestUsers", "TestId='" + this.id + "' and PropertyCode=" + 2.ToString(), null);
					this.modeltests = this.blltests.GetModel(new Guid(this.id));
					DataSet listByVW = GetRecordByPageOrder.GetListByVW("PKC_TestTeachers", 0, "UserId,JianKaoCount", "TestId='" + this.id + "' and Position=1", "JianKaoCount", null);
					bool flag3 = listByVW.Tables[0].Rows[0]["JianKaoCount"] == null;
					if (flag3)
					{
						MessageBox.Show(this, "请先确定每个老师监考场次!");
					}
					else
					{
						bool flag4 = false;
						DataTable dataTable = GetRecordByPageOrder.GetListByVW("PKC_TestTeachers", 0, "UserId,JianKaoCount", "TestId='" + this.id + "' and Position=1 and JianKaoCount<>0", "JianKaoCount", null).Tables[0];
						bool flag5 = dataTable.Rows.Count <= 0;
						if (flag5)
						{
							MessageBox.Show(this, "不存在监考老师!");
						}
						else
						{
							foreach (object obj in dataTable.Rows)
							{
								DataRow dataRow = (DataRow)obj;
								bool flag6 = true;
								string empty = string.Empty;
								int num = 0;
								while (num < 2 && flag6)
								{
									bool flag7 = num == 0 && !flag4;
									if (flag7)
									{
										DataTable dataTable2 = GetRecordByPageOrder.GetListByVW("PKC_Rooms", 0, "RoomId", "TestId='" + this.id + "' and IsUsing=1", "newid()", null).Tables[0];
										bool flag8 = dataTable2.Rows.Count <= 0;
										if (flag8)
										{
											MessageBox.Show(this, "不存在考场信息!");
											return;
										}
										foreach (object obj2 in dataTable2.Rows)
										{
											DataRow dataRow2 = (DataRow)obj2;
											int num2 = 1;
											for (;;)
											{
												int num3 = num2;
												int? invigilatorNum = this.modeltests.InvigilatorNum;
												if (!(num3 <= invigilatorNum.GetValueOrDefault() & invigilatorNum != null) || !flag6)
												{
													break;
												}
												string tbName = "PKC_TeacherSubjects";
												string[] array = new string[8];
												array[0] = "TestId='";
												array[1] = this.id;
												array[2] = "' and TeacherId='";
												array[3] = Guid.Empty.ToString();
												array[4] = "' and RoomId='";
												int num4 = 5;
												object obj3 = dataRow2["RoomId"];
												array[num4] = ((obj3 != null) ? obj3.ToString() : null);
												array[6] = "' and SameNum=";
												array[7] = num2.ToString();
												bool flag9 = GetRecordByPageOrder.GetCount(tbName, string.Concat(array), null) >= (int)dataRow["JianKaoCount"];
												if (flag9)
												{
													string vwName = "PKC_TeacherSubjects";
													int top = 0;
													string fldName = "distinct SubjectId";
													string[] array2 = new string[7];
													array2[0] = "TestId='";
													array2[1] = this.id;
													array2[2] = "' and TeacherId='";
													array2[3] = Guid.Empty.ToString();
													array2[4] = "' and RoomId='";
													int num5 = 5;
													object obj4 = dataRow2["RoomId"];
													array2[num5] = ((obj4 != null) ? obj4.ToString() : null);
													array2[6] = "'";
													foreach (object obj5 in GetRecordByPageOrder.GetListByVW(vwName, top, fldName, string.Concat(array2), "", null).Tables[0].Rows)
													{
														DataRow dataRow3 = (DataRow)obj5;
														string vwName2 = "PKC_TeacherSubjects";
														int top2 = 0;
														string fldName2 = "ID";
														string[] array3 = new string[10];
														array3[0] = "TestId='";
														array3[1] = this.id;
														array3[2] = "' and TeacherId='";
														array3[3] = Guid.Empty.ToString();
														array3[4] = "' and RoomId='";
														int num6 = 5;
														object obj6 = dataRow2["RoomId"];
														array3[num6] = ((obj6 != null) ? obj6.ToString() : null);
														array3[6] = "' and SubjectId='";
														int num7 = 7;
														object obj7 = dataRow3["SubjectId"];
														array3[num7] = ((obj7 != null) ? obj7.ToString() : null);
														array3[8] = "' and SameNum=";
														array3[9] = num2.ToString();
														DataSet listByVW2 = GetRecordByPageOrder.GetListByVW(vwName2, top2, fldName2, string.Concat(array3), "", null);
														this.modelteachersubjects = this.bllteachersubjects.GetModel(new Guid(listByVW2.Tables[0].Rows[0]["ID"].ToString()));
														this.modelteachersubjects.TeacherId = (Guid)dataRow["UserId"];
														this.bllteachersubjects.Update(this.modelteachersubjects);
														string tbName2 = "PKC_TeacherSubjects";
														string[] array4 = new string[5];
														array4[0] = "TestId='";
														array4[1] = this.id;
														array4[2] = "' and TeacherId='";
														int num8 = 3;
														object obj8 = dataRow["UserId"];
														array4[num8] = ((obj8 != null) ? obj8.ToString() : null);
														array4[4] = "'";
														bool flag10 = GetRecordByPageOrder.GetCount(tbName2, string.Concat(array4), null) == (int)dataRow["JianKaoCount"];
														if (flag10)
														{
															flag6 = false;
															break;
														}
													}
												}
												bool flag11 = !flag6;
												if (flag11)
												{
													break;
												}
												num2++;
											}
											IL_637:
											bool flag12 = !flag6;
											if (flag12)
											{
												break;
											}
											continue;
											goto IL_637;
										}
										bool flag13 = flag6;
										if (flag13)
										{
											flag4 = true;
										}
									}
									else
									{
										string text = "100";
										DataTable dataTable3 = GetRecordByPageOrder.GetListByVW("PKC_Rooms", 0, "RoomId", "TestId='" + this.id + "' and IsUsing=1", "newid()", null).Tables[0];
										bool flag14 = dataTable3.Rows.Count <= 0;
										if (flag14)
										{
											MessageBox.Show(this, "不存在考场信息!");
											return;
										}
										foreach (object obj9 in dataTable3.Rows)
										{
											DataRow dataRow4 = (DataRow)obj9;
											string vwName3 = "PKC_TeacherSubjects";
											int top3 = 0;
											string fldName3 = "distinct SubjectId";
											string[] array5 = new string[7];
											array5[0] = "TestId='";
											array5[1] = this.id;
											array5[2] = "' and TeacherId='";
											array5[3] = Guid.Empty.ToString();
											array5[4] = "' and RoomId='";
											int num9 = 5;
											object obj10 = dataRow4["RoomId"];
											array5[num9] = ((obj10 != null) ? obj10.ToString() : null);
											array5[6] = "'";
											DataTable dataTable4 = GetRecordByPageOrder.GetListByVW(vwName3, top3, fldName3, string.Concat(array5), "", null).Tables[0];
											foreach (object obj11 in dataTable4.Rows)
											{
												DataRow dataRow5 = (DataRow)obj11;
												bool flag15 = false;
												YunEdu.BLL.PKC_Subjects pkc_Subjects = this.bllsubjects;
												string[] array6 = new string[5];
												array6[0] = "TestId='";
												array6[1] = this.id;
												array6[2] = "' and ID='";
												int num10 = 3;
												object obj12 = dataRow5["SubjectId"];
												array6[num10] = ((obj12 != null) ? obj12.ToString() : null);
												array6[4] = "'";
												string value = pkc_Subjects.GetList(string.Concat(array6)).Tables[0].Rows[0]["Ordernum"].ToString();
												for (int i = 0; i < text.Split(new char[]
												{
													','
												}).Length; i++)
												{
													bool flag16 = text.Split(new char[]
													{
														','
													})[i].Equals(value);
													if (flag16)
													{
														flag15 = true;
														break;
													}
												}
												bool flag17 = flag15;
												if (flag17)
												{
													bool flag18 = false;
													string vwName4 = "PKC_TeacherSubjects";
													int top4 = 0;
													string fldName4 = "distinct TeacherId";
													string[] array7 = new string[9];
													array7[0] = "TestId='";
													array7[1] = this.id;
													array7[2] = "' and RoomId='";
													int num11 = 3;
													object obj13 = dataRow4["RoomId"];
													array7[num11] = ((obj13 != null) ? obj13.ToString() : null);
													array7[4] = "' and TeacherId not in('";
													array7[5] = Guid.Empty.ToString();
													array7[6] = "','";
													int num12 = 7;
													object obj14 = dataRow["UserId"];
													array7[num12] = ((obj14 != null) ? obj14.ToString() : null);
													array7[8] = "')";
													DataSet listByVW3 = GetRecordByPageOrder.GetListByVW(vwName4, top4, fldName4, string.Concat(array7), "", null);
													foreach (object obj15 in listByVW3.Tables[0].Rows)
													{
														DataRow dataRow6 = (DataRow)obj15;
														YunEdu.BLL.PKC_TeacherSubjects pkc_TeacherSubjects = this.bllteachersubjects;
														string[] array8 = new string[7];
														array8[0] = "TestId='";
														array8[1] = this.id;
														array8[2] = "' and TeacherId='";
														int num13 = 3;
														object obj16 = dataRow6["TeacherId"];
														array8[num13] = ((obj16 != null) ? obj16.ToString() : null);
														array8[4] = "' and RoomId='";
														int num14 = 5;
														object obj17 = dataRow4["RoomId"];
														array8[num14] = ((obj17 != null) ? obj17.ToString() : null);
														array8[6] = "'";
														DataSet list = pkc_TeacherSubjects.GetList(string.Concat(array8));
														foreach (object obj18 in list.Tables[0].Rows)
														{
															DataRow dataRow7 = (DataRow)obj18;
															YunEdu.BLL.PKC_Subjects pkc_Subjects2 = this.bllsubjects;
															string[] array9 = new string[5];
															array9[0] = "TestId='";
															array9[1] = this.id;
															array9[2] = "' and ID='";
															int num15 = 3;
															object obj19 = dataRow7["SubjectId"];
															array9[num15] = ((obj19 != null) ? obj19.ToString() : null);
															array9[4] = "'";
															string text2 = pkc_Subjects2.GetList(string.Concat(array9)).Tables[0].Rows[0]["OrderNum"].ToString();
															bool flag19 = text2.Equals(value);
															if (flag19)
															{
																flag18 = true;
															}
														}
														bool flag20 = !flag18;
														if (flag20)
														{
															DataSet list2 = this.bllsubjects.GetList(string.Concat(new string[]
															{
																"TestId='",
																this.id,
																"' and OrderNum not in(",
																text,
																")"
															}));
															foreach (object obj20 in list2.Tables[0].Rows)
															{
																DataRow dataRow8 = (DataRow)obj20;
																YunEdu.BLL.PKC_TeacherSubjects pkc_TeacherSubjects2 = this.bllteachersubjects;
																string[] array10 = new string[9];
																array10[0] = "TestId='";
																array10[1] = this.id;
																array10[2] = "' and RoomId='";
																int num16 = 3;
																object obj21 = dataRow4["RoomId"];
																array10[num16] = ((obj21 != null) ? obj21.ToString() : null);
																array10[4] = "' and SubjectId='";
																int num17 = 5;
																object obj22 = dataRow8["ID"];
																array10[num17] = ((obj22 != null) ? obj22.ToString() : null);
																array10[6] = "' and TeacherId='";
																int num18 = 7;
																object obj23 = dataRow6["TeacherId"];
																array10[num18] = ((obj23 != null) ? obj23.ToString() : null);
																array10[8] = "'";
																DataSet list3 = pkc_TeacherSubjects2.GetList(string.Concat(array10));
																bool flag21 = list3 != null && list3.Tables.Count != 0 && list3.Tables[0].Rows.Count != 0;
																if (flag21)
																{
																	string g = dataRow6["TeacherId"].ToString();
																	this.modelteachersubjects = this.bllteachersubjects.GetModel(new Guid(list3.Tables[0].Rows[0]["ID"].ToString()));
																	this.modelteachersubjects.TeacherId = (Guid)dataRow["UserId"];
																	this.bllteachersubjects.Update(this.modelteachersubjects);
																	string vwName5 = "PKC_TeacherSubjects";
																	int top5 = 0;
																	string fldName5 = "ID";
																	string[] array11 = new string[9];
																	array11[0] = "TestId='";
																	array11[1] = this.id;
																	array11[2] = "' and RoomId='";
																	int num19 = 3;
																	object obj24 = dataRow4["RoomId"];
																	array11[num19] = ((obj24 != null) ? obj24.ToString() : null);
																	array11[4] = "' and SubjectId='";
																	int num20 = 5;
																	object obj25 = dataRow5["SubjectId"];
																	array11[num20] = ((obj25 != null) ? obj25.ToString() : null);
																	array11[6] = "' and TeacherId='";
																	array11[7] = Guid.Empty.ToString();
																	array11[8] = "'";
																	DataSet listByVW4 = GetRecordByPageOrder.GetListByVW(vwName5, top5, fldName5, string.Concat(array11), "", null);
																	this.modelteachersubjects = this.bllteachersubjects.GetModel(new Guid(listByVW4.Tables[0].Rows[0]["ID"].ToString()));
																	this.modelteachersubjects.TeacherId = new Guid(g);
																	this.bllteachersubjects.Update(this.modelteachersubjects);
																	string str = text;
																	string str2 = ",";
																	YunEdu.BLL.PKC_Subjects pkc_Subjects3 = this.bllsubjects;
																	string[] array12 = new string[5];
																	array12[0] = "TestId='";
																	array12[1] = this.id;
																	array12[2] = "' and ID='";
																	int num21 = 3;
																	object obj26 = list3.Tables[0].Rows[0]["SubjectId"];
																	array12[num21] = ((obj26 != null) ? obj26.ToString() : null);
																	array12[4] = "'";
																	object obj27 = pkc_Subjects3.GetList(string.Concat(array12)).Tables[0].Rows[0]["OrderNum"];
																	text = str + str2 + ((obj27 != null) ? obj27.ToString() : null);
																	break;
																}
															}
															break;
														}
													}
												}
												else
												{
													string vwName6 = "PKC_TeacherSubjects";
													int top6 = 0;
													string fldName6 = "ID,SubjectId";
													string[] array13 = new string[9];
													array13[0] = "TestId='";
													array13[1] = this.id;
													array13[2] = "' and RoomId='";
													int num22 = 3;
													object obj28 = dataRow4["RoomId"];
													array13[num22] = ((obj28 != null) ? obj28.ToString() : null);
													array13[4] = "' and SubjectId='";
													int num23 = 5;
													object obj29 = dataRow5["SubjectId"];
													array13[num23] = ((obj29 != null) ? obj29.ToString() : null);
													array13[6] = "' and TeacherId='";
													array13[7] = Guid.Empty.ToString();
													array13[8] = "'";
													DataSet listByVW5 = GetRecordByPageOrder.GetListByVW(vwName6, top6, fldName6, string.Concat(array13), "", null);
													this.modelteachersubjects = this.bllteachersubjects.GetModel(new Guid(listByVW5.Tables[0].Rows[0]["ID"].ToString()));
													this.modelteachersubjects.TeacherId = (Guid)dataRow["UserId"];
													this.bllteachersubjects.Update(this.modelteachersubjects);
													string str3 = text;
													string str4 = ",";
													YunEdu.BLL.PKC_Subjects pkc_Subjects4 = this.bllsubjects;
													string[] array14 = new string[5];
													array14[0] = "TestId='";
													array14[1] = this.id;
													array14[2] = "' and ID='";
													int num24 = 3;
													object obj30 = listByVW5.Tables[0].Rows[0]["SubjectId"];
													array14[num24] = ((obj30 != null) ? obj30.ToString() : null);
													array14[4] = "'";
													object obj31 = pkc_Subjects4.GetList(string.Concat(array14)).Tables[0].Rows[0]["OrderNum"];
													text = str3 + str4 + ((obj31 != null) ? obj31.ToString() : null);
												}
												string tbName3 = "PKC_TeacherSubjects";
												string[] array15 = new string[5];
												array15[0] = "TestId='";
												array15[1] = this.id;
												array15[2] = "' and TeacherId='";
												int num25 = 3;
												object obj32 = dataRow["UserId"];
												array15[num25] = ((obj32 != null) ? obj32.ToString() : null);
												array15[4] = "'";
												bool flag22 = GetRecordByPageOrder.GetCount(tbName3, string.Concat(array15), null) == (int)dataRow["JianKaoCount"];
												if (flag22)
												{
													flag6 = false;
													break;
												}
											}
											bool flag23 = !flag6;
											if (flag23)
											{
												break;
											}
										}
									}
									num++;
								}
							}
							this.BindData();
							MessageBox.Show(this, "监考编排完成！");
						}
					}
				}
			}
		}

		// Token: 0x06000542 RID: 1346 RVA: 0x0007EA54 File Offset: 0x0007CC54
		private void ExportTeacherInfoToWordByXmls(string docPath)
		{
			string xmlPath = base.Server.MapPath("~/Admin/pkc_manage/userfiles/teacherinfo.xml");
			WordMLHelper wordMLHelper = new WordMLHelper();
			wordMLHelper.CreateXmlDom(xmlPath);
			ArrayList arrayList = new ArrayList();
			Dictionary<string, string> dictionary = new Dictionary<string, string>();
			Dictionary<string, WordMLHelper.WordTable> dictionary2 = new Dictionary<string, WordMLHelper.WordTable>();
			WordMLHelper wordMLHelper2 = new WordMLHelper();
			wordMLHelper2.CreateXmlDom(xmlPath);
			this.modeltests = this.blltests.GetModel(new Guid(this.id));
			DataSet listByVW = GetRecordByPageOrder.GetListByVW("PKC_TeacherSubjects left join PKC_Subjects on PKC_TeacherSubjects.SubjectId=PKC_Subjects.ID", 0, "TeacherId,SubjectId,RoomId", "PKC_TeacherSubjects.TestId='" + this.id + "'", "TeacherId,OrderNum", null);
			int count = GetRecordByPageOrder.GetCount("PKC_TestTeachers", "TestId='" + this.id + "'", null);
			dictionary.Clear();
			dictionary.Add("TestTitle", this.modeltests.TestTitle);
			dictionary.Add("TeacherCount", count.ToString());
			dictionary.Add("PerCount", this.modeltests.InvigilatorNum.ToString());
			dictionary.Add("StartDate", this.modeltests.TestStartDate.ToString());
			dictionary.Add("EndDate", this.modeltests.TestEndDate.ToString());
			wordMLHelper2.ReplaceNodeText(dictionary);
			dictionary2.Clear();
			DataTable dataTable = new DataTable("tbTeachers");
			DataColumn dataColumn = new DataColumn();
			dataColumn.DataType = Type.GetType("System.String");
			dataColumn.ColumnName = "教师";
			dataTable.Columns.Add(dataColumn);
			DataColumn dataColumn2 = new DataColumn();
			dataColumn2.DataType = Type.GetType("System.String");
			dataColumn2.ColumnName = "教师编号";
			dataTable.Columns.Add(dataColumn2);
			DataColumn dataColumn3 = new DataColumn();
			dataColumn3.DataType = Type.GetType("System.String");
			dataColumn3.ColumnName = "职位";
			dataTable.Columns.Add(dataColumn3);
			DataColumn dataColumn4 = new DataColumn();
			dataColumn4.DataType = Type.GetType("System.String");
			dataColumn4.ColumnName = "科目";
			dataTable.Columns.Add(dataColumn4);
			DataColumn dataColumn5 = new DataColumn();
			dataColumn5.DataType = Type.GetType("System.String");
			dataColumn5.ColumnName = "开始时间";
			dataTable.Columns.Add(dataColumn5);
			DataColumn dataColumn6 = new DataColumn();
			dataColumn6.DataType = Type.GetType("System.String");
			dataColumn6.ColumnName = "结束时间";
			dataTable.Columns.Add(dataColumn6);
			DataColumn dataColumn7 = new DataColumn();
			dataColumn7.DataType = Type.GetType("System.String");
			dataColumn7.ColumnName = "考场号";
			dataTable.Columns.Add(dataColumn7);
			DataColumn dataColumn8 = new DataColumn();
			dataColumn8.DataType = Type.GetType("System.String");
			dataColumn8.ColumnName = "考场所在位置";
			dataTable.Columns.Add(dataColumn8);
			foreach (object obj in GetRecordByPageOrder.GetListByVW("PKC_TestTeachers", 0, "UserId", "TestId='" + this.id + "' and Position=2", "", null).Tables[0].Rows)
			{
				DataRow dataRow = (DataRow)obj;
				DataRow dataRow2 = dataTable.NewRow();
				YunEdu.BLL.aspnet_Users aspnet_Users = new YunEdu.BLL.aspnet_Users();
				dataRow2[0] = aspnet_Users.GetCName(new Guid(dataRow["UserId"].ToString()));
				DataRow dataRow3 = dataRow2;
				int columnIndex = 1;
				string vwName = "UserInfos";
				int top = 0;
				string fldName = "UserNo";
				string str = "UserID='";
				object obj2 = dataRow["UserId"];
				dataRow3[columnIndex] = GetRecordByPageOrder.GetListByVW(vwName, top, fldName, str + ((obj2 != null) ? obj2.ToString() : null) + "'", "", null).Tables[0].Rows[0]["UserNo"];
				dataRow2[2] = "巡考员";
				dataRow2[3] = "";
				dataRow2[4] = "";
				dataRow2[5] = "";
				dataRow2[6] = "";
				dataRow2[7] = "";
				dataTable.Rows.Add(dataRow2);
			}
			foreach (object obj3 in listByVW.Tables[0].Rows)
			{
				DataRow dataRow4 = (DataRow)obj3;
				DataRow dataRow5 = dataTable.NewRow();
				YunEdu.BLL.aspnet_Users aspnet_Users2 = new YunEdu.BLL.aspnet_Users();
				dataRow5[0] = aspnet_Users2.GetCName(new Guid(dataRow4["TeacherId"].ToString()));
				DataRow dataRow6 = dataRow5;
				int columnIndex2 = 1;
				string vwName2 = "UserInfos";
				int top2 = 0;
				string fldName2 = "UserNo";
				string str2 = "UserID='";
				object obj4 = dataRow4["TeacherId"];
				dataRow6[columnIndex2] = GetRecordByPageOrder.GetListByVW(vwName2, top2, fldName2, str2 + ((obj4 != null) ? obj4.ToString() : null) + "'", "", null).Tables[0].Rows[0]["UserNo"];
				dataRow5[2] = "监考员";
				this.modelsubjects = this.bllsubjects.GetModel(new Guid(dataRow4["SubjectId"].ToString()));
				dataRow5[3] = this.modelsubjects.SubjectName;
				bool flag = this.modelsubjects.StartTime != null;
				if (flag)
				{
					dataRow5[4] = this.modelsubjects.StartTime.Value.ToString("MM/dd hh:mm");
				}
				else
				{
					dataRow5[4] = "";
				}
				bool flag2 = this.modelsubjects.StartTime != null;
				if (flag2)
				{
					dataRow5[5] = this.modelsubjects.EndTime.Value.ToString("MM/dd hh:mm");
				}
				else
				{
					dataRow5[5] = "";
				}
				this.modelrooms = this.bllrooms.GetModel((Guid)dataRow4["RoomId"]);
				dataRow5[6] = this.modelrooms.RoomNum;
				dataRow5[7] = this.modelrooms.RoomLocation;
				dataTable.Rows.Add(dataRow5);
			}
			Dictionary<string, string> dictionary3 = new Dictionary<string, string>();
			foreach (object obj5 in dataTable.Columns)
			{
				DataColumn dataColumn9 = (DataColumn)obj5;
				dictionary3.Add(dataColumn9.ColumnName, dataColumn9.ColumnName);
			}
			wordMLHelper2.ReplaceNodeTable(dataTable, dictionary3);
			arrayList.Add(wordMLHelper2.GetDocSection());
			wordMLHelper.MerginDoc(arrayList);
			wordMLHelper.Save(docPath);
		}

		// Token: 0x06000543 RID: 1347 RVA: 0x0007F210 File Offset: 0x0007D410
		protected void btnExport_Click(object sender, EventArgs e)
		{
			bool flag = GetRecordByPageOrder.GetCount("PKC_TeacherSubjects", string.Concat(new string[]
			{
				"TestId='",
				this.id,
				"' and TeacherId<>'",
				Guid.Empty.ToString(),
				"'"
			}), null) <= 0;
			if (flag)
			{
				MessageBox.Show(this, "请先添加老师，设置每个考场的监考人数，排完监考后才可导出word文档！");
			}
			else
			{
				this.modeltests = this.blltests.GetModel(new Guid(this.id));
				DataSet model = GetRecordByPageOrder.GetModel("PKC_TestUsers", "UserId", "TestId='" + this.modeltests.TestId.ToString() + "'", null);
				this.modelstudentinfo = this.bllstudentinfo.GetModel(new Guid(model.Tables[0].Rows[0]["UserId"].ToString()));
				string str = base.Server.MapPath(CodeTable.GetDirectoryTemp(this.modelstudentinfo.ColumnPath, base.UserName, CodeTable.FileType.files));
				string text = str + this.modeltests.TestTitle;
				bool flag2 = !Directory.Exists(text);
				if (flag2)
				{
					Directory.CreateDirectory(text);
				}
				string text2 = text + "\\" + this.modeltests.TestTitle + "监考安排表.doc";
				this.ExportTeacherInfoToWordByXmls(text2);
				this.DownLoadFile("监考安排表.doc", text2, "application/octet-stream");
			}
		}

		// Token: 0x06000544 RID: 1348 RVA: 0x0007F3A0 File Offset: 0x0007D5A0
		private void DownLoadFile(string customerFileName, string filePath, string fileType)
		{
			FileInfo fileInfo = new FileInfo(filePath);
			base.Response.Clear();
			base.Response.ClearContent();
			base.Response.ClearHeaders();
			base.Response.AddHeader("Content-Disposition", "attachment;filename=" + customerFileName);
			base.Response.AddHeader("Content-Length", fileInfo.Length.ToString());
			base.Response.AddHeader("Content-Transfer-Encoding", "binary");
			base.Response.ContentType = "application/octet-stream";
			base.Response.ContentEncoding = Encoding.GetEncoding("gb2312");
			base.Response.WriteFile(fileInfo.FullName);
			base.Response.Flush();
			base.Response.End();
		}

		// Token: 0x04000A97 RID: 2711
		private string id;

		// Token: 0x04000A98 RID: 2712
		private string strWhere;

		// Token: 0x04000A99 RID: 2713
		private YunEdu.BLL.PKC_Tests blltests = new YunEdu.BLL.PKC_Tests();

		// Token: 0x04000A9A RID: 2714
		private YunEdu.Model.PKC_Tests modeltests = new YunEdu.Model.PKC_Tests();

		// Token: 0x04000A9B RID: 2715
		private YunEdu.BLL.PKC_Rooms bllrooms = new YunEdu.BLL.PKC_Rooms();

		// Token: 0x04000A9C RID: 2716
		private YunEdu.Model.PKC_Rooms modelrooms = new YunEdu.Model.PKC_Rooms();

		// Token: 0x04000A9D RID: 2717
		private YunEdu.BLL.PKC_TestTeachers blltestteachers = new YunEdu.BLL.PKC_TestTeachers();

		// Token: 0x04000A9E RID: 2718
		private YunEdu.Model.PKC_TestTeachers modeltestteachers = new YunEdu.Model.PKC_TestTeachers();

		// Token: 0x04000A9F RID: 2719
		private YunEdu.BLL.UserInfos blluserinfos = new YunEdu.BLL.UserInfos();

		// Token: 0x04000AA0 RID: 2720
		private YunEdu.Model.UserInfos modeluserinfos = new YunEdu.Model.UserInfos();

		// Token: 0x04000AA1 RID: 2721
		private YunEdu.BLL.PKC_TeacherSubjects bllteachersubjects = new YunEdu.BLL.PKC_TeacherSubjects();

		// Token: 0x04000AA2 RID: 2722
		private YunEdu.Model.PKC_TeacherSubjects modelteachersubjects = new YunEdu.Model.PKC_TeacherSubjects();

		// Token: 0x04000AA3 RID: 2723
		private YunEdu.BLL.PKC_Subjects bllsubjects = new YunEdu.BLL.PKC_Subjects();

		// Token: 0x04000AA4 RID: 2724
		private YunEdu.Model.PKC_Subjects modelsubjects = new YunEdu.Model.PKC_Subjects();

		// Token: 0x04000AA5 RID: 2725
		private YunEdu.BLL.aspnet_Users bllusers = new YunEdu.BLL.aspnet_Users();

		// Token: 0x04000AA6 RID: 2726
		private YunEdu.Model.aspnet_Users modelusers = new YunEdu.Model.aspnet_Users();

		// Token: 0x04000AA7 RID: 2727
		private YunEdu.BLL.JC_Message bllmessage = new YunEdu.BLL.JC_Message();

		// Token: 0x04000AA8 RID: 2728
		private YunEdu.BLL.JC_MessageRead bllmessageread = new YunEdu.BLL.JC_MessageRead();

		// Token: 0x04000AA9 RID: 2729
		private YunEdu.BLL.JC_StudentInfos bllstudentinfo = new YunEdu.BLL.JC_StudentInfos();

		// Token: 0x04000AAA RID: 2730
		private YunEdu.Model.JC_StudentInfos modelstudentinfo = new YunEdu.Model.JC_StudentInfos();

		// Token: 0x04000AAB RID: 2731
		private YunEdu.BLL.BM_Areas bllArea = new YunEdu.BLL.BM_Areas();

		// Token: 0x04000AAC RID: 2732
		private YunEdu.Model.BM_Areas modelArea = new YunEdu.Model.BM_Areas();

		// Token: 0x04000AAD RID: 2733
		protected HtmlForm form1;

		// Token: 0x04000AAE RID: 2734
		protected Panel pnlButtons;

		// Token: 0x04000AAF RID: 2735
		protected Button btnOpen;

		// Token: 0x04000AB0 RID: 2736
		protected Button btnPTeacher;

		// Token: 0x04000AB1 RID: 2737
		protected Button btnPTeacher2;

		// Token: 0x04000AB2 RID: 2738
		protected Button btnExport;

		// Token: 0x04000AB3 RID: 2739
		protected Button btnDelAll;

		// Token: 0x04000AB4 RID: 2740
		protected Button btnBack;

		// Token: 0x04000AB5 RID: 2741
		protected Panel pnlSearch;

		// Token: 0x04000AB6 RID: 2742
		protected DropDownList dorpShowSize;

		// Token: 0x04000AB7 RID: 2743
		protected DropDownList ddlsubject;

		// Token: 0x04000AB8 RID: 2744
		protected DropDownList dropType;

		// Token: 0x04000AB9 RID: 2745
		protected TextBox inputName;

		// Token: 0x04000ABA RID: 2746
		protected Button btnSearch;

		// Token: 0x04000ABB RID: 2747
		protected GridView gvTestTeachersList;

		// Token: 0x04000ABC RID: 2748
		protected AspNetPager AspNetPager1;
	}
}
