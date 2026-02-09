using System;
using System.Data;
using System.IO;
using System.Text;
using System.Text.RegularExpressions;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using ECB.PC.BLL;
using ECB.PC.Model;
using Wuqi.Webdiyer;
using XYArea.Class;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Common;
using YunEdu.Model;

namespace ECB.PC.Web.ECB.PC
{
	// Token: 0x0200006A RID: 106
	public class ecb_Teaching_list : AdminCommonJC
	{
		// Token: 0x0600029C RID: 668 RVA: 0x00031300 File Offset: 0x0002F500
		protected void Page_Load(object sender, EventArgs e)
		{
			bool flag = !base.IsPostBack;
			if (flag)
			{
				this.Area_Class.DefaultColumnPath = base.modelAreaUser.ColumnPath;
				this.Bind();
			}
		}

		// Token: 0x0600029D RID: 669 RVA: 0x0003133C File Offset: 0x0002F53C
		public void Bind()
		{
			this.AspNetPager1.PageSize = Convert.ToInt32(this.ddlSize.SelectedValue);
			string text = " ecb_Teaching a LEFT JOIN dbo.aspnet_Membership b ON a.TeacherId=b.UserId LEFT JOIN dbo.JC_GradeInfos c ON a.GradeId=c.ID LEFT JOIN dbo.JC_ClassInfos  d ON a.ClassId=d.ID";
			string showField = " a.*,b.CName,b.UserName,b.UserId ";
			this.AspNetPager1.RecordCount = GetRecordByPageOrder.GetCount(text, this.strWhere(), null);
			this.gvInfo.DataSource = GetRecordByPageOrder.GetList(text, this.AspNetPager1.PageSize, this.AspNetPager1.CurrentPageIndex, showField, this.strWhere(), "c.OrderId,d.OrderId,a.SubjectCode", null);
			this.gvInfo.DataBind();
		}

		// Token: 0x0600029E RID: 670 RVA: 0x000313CC File Offset: 0x0002F5CC
		private string strWhere()
		{
			StringBuilder stringBuilder = new StringBuilder(" a.ColumnPath+'|'  LIKE '" + this.Area_Class.CurrentColumnPath + "|%' ");
			bool flag = !string.IsNullOrEmpty(this.hidClassId.Value);
			if (flag)
			{
				stringBuilder.Append(" AND a.ClassId='" + this.hidClassId.Value + "'");
			}
			bool flag2 = !string.IsNullOrEmpty(this.txtKeywords.Text.Trim());
			if (flag2)
			{
				stringBuilder.AppendFormat(" AND ( CHARINDEX('{0}',CName)>0  or CHARINDEX('{0}',UserName)>0 )", DataSecurity.FilteSQLStrAll(this.txtKeywords.Text.Trim()));
			}
			return stringBuilder.ToString();
		}

		// Token: 0x0600029F RID: 671 RVA: 0x00031480 File Offset: 0x0002F680
		protected void gvInfo_RowDataBound(object sender, GridViewRowEventArgs e)
		{
			bool flag = e.Row.RowType == DataControlRowType.DataRow;
			if (flag)
			{
				DataRowView dataRowView = e.Row.DataItem as DataRowView;
				this.model_Teaching = this.bll_Teaching.GetModel(new Guid(dataRowView["Id"].ToString()));
				bool flag2 = this.model_Teaching != null;
				if (flag2)
				{
					DataTable dataTable = new YunEdu.BLL.JC_ClassInfos().GetList("Id='" + this.model_Teaching.ClassId.ToString() + "'", "*", "OrderId").Tables[0];
					bool flag3 = dataTable.Rows.Count > 0;
					if (flag3)
					{
						Label label = (Label)e.Row.FindControl("lblClass");
						label.Text = dataTable.Rows[0]["ClassName"].ToString();
						YunEdu.Model.JC_GradeInfos model = new YunEdu.BLL.JC_GradeInfos().GetModel(this.model_Teaching.GradeId);
						bool flag4 = model != null;
						if (flag4)
						{
							DataTable dataTable2 = new YunEdu.BLL.JC_TermInfos().GetList(" id='" + model.TermID.ToString() + "'").Tables[0];
							bool flag5 = dataTable2.Rows.Count > 0;
							if (flag5)
							{
								Label label2 = (Label)e.Row.FindControl("lblSchoolYear");
								label2.Text = dataTable2.Rows[0]["SchoolYear"].ToString();
							}
						}
					}
					dataTable = new YunEdu.BLL.Site_Dictionary().GetList(" DictTypeId=28 AND DictValue='" + this.model_Teaching.SubjectCode + "' ").Tables[0];
					bool flag6 = dataTable.Rows.Count > 0;
					if (flag6)
					{
						Label label3 = (Label)e.Row.FindControl("lblCourse");
						label3.Text = dataTable.Rows[0]["DictText"].ToString();
					}
					dataTable = new ECB.PC.BLL.ecb_FunctionRoom().GetList("ID='" + this.model_Teaching.PlaceId.ToString() + "'").Tables[0];
					bool flag7 = dataTable.Rows.Count > 0;
					if (flag7)
					{
						Label label4 = (Label)e.Row.FindControl("lblPlace");
						label4.Text = dataTable.Rows[0]["RoomName"].ToString();
					}
				}
			}
		}

		// Token: 0x060002A0 RID: 672 RVA: 0x0003174E File Offset: 0x0002F94E
		protected void btnSearch_Click(object sender, EventArgs e)
		{
			this.Bind();
		}

		// Token: 0x060002A1 RID: 673 RVA: 0x0003174E File Offset: 0x0002F94E
		protected void AspNetPager1_PageChanged(object sender, EventArgs e)
		{
			this.Bind();
		}

		// Token: 0x060002A2 RID: 674 RVA: 0x00031758 File Offset: 0x0002F958
		protected void brnDel_Click(object sender, EventArgs e)
		{
			int num = 0;
			int num2 = 0;
			bool flag = this.gvInfo.Rows.Count > 0;
			if (flag)
			{
				foreach (object obj in this.gvInfo.Rows)
				{
					GridViewRow gridViewRow = (GridViewRow)obj;
					CheckBox checkBox = (CheckBox)gridViewRow.FindControl("chkItem1");
					bool flag2 = checkBox != null && checkBox.Checked;
					if (flag2)
					{
						num++;
						bool flag3 = this.bll_Teaching.Delete(new Guid(this.gvInfo.DataKeys[gridViewRow.RowIndex][0].ToString()));
						if (flag3)
						{
							num2++;
						}
					}
				}
				bool flag4 = num2 == num;
				if (flag4)
				{
					MessageBox.ResponseScript(this, "showMessage('true','删除成功！',1)");
					this.Bind();
				}
				else
				{
					MessageBox.ResponseScript(this, "showMessage('false','删除失败！',0)");
				}
			}
		}

		// Token: 0x060002A3 RID: 675 RVA: 0x00031878 File Offset: 0x0002FA78
		protected void btnImport_Click(object sender, EventArgs e)
		{
			StringBuilder stringBuilder = new StringBuilder();
			YunEdu.Model.BM_Areas model = new YunEdu.BLL.BM_Areas().GetModel(this.Area_Class.CurrentColumnId.Value);
			try
			{
				bool flag = this.fuProfessor.PostedFile != null && this.fuProfessor.PostedFile.FileName.Length > 0;
				if (flag)
				{
					bool flag2 = string.IsNullOrEmpty(base.UserName);
					if (flag2)
					{
						MessageBox.Show(this, "登录超时请重新登录！");
						return;
					}
					bool flag3 = Path.GetExtension(this.fuProfessor.PostedFile.FileName) != ".xls";
					if (flag3)
					{
						MessageBox.Show(this, "请选择Execl文件！");
						return;
					}
					UpLoad upLoad = new UpLoad();
					UpLoad.UploadFileInfo uploadFileInfo = upLoad.UpLoadFileTemp(this.fuProfessor, model.ColumnPath, model.UserName, CodeTable.FileType.files);
					DataTable excelData = DataToExcel.GetExcelData(uploadFileInfo.AbsolutePath);
					stringBuilder.Append(this.ImportData(excelData));
					this.Bind();
				}
				else
				{
					MessageBox.Show(this, "请选择Excel文件!");
				}
			}
			catch (Exception ex)
			{
				stringBuilder.Append("<li>" + ex.ToString() + ex.StackTrace + "</li>");
			}
			this.lblMessage.Text = stringBuilder.ToString();
		}

		// Token: 0x060002A4 RID: 676 RVA: 0x000319DC File Offset: 0x0002FBDC
		protected string ImportData(DataTable dt)
		{
			int num = 0;
			string pattern = "^\\d*$";
			StringBuilder stringBuilder = new StringBuilder();
			DataTable dataTable = new YunEdu.BLL.Site_Dictionary().GetList(" DictTypeId='28'").Tables[0];
			YunEdu.Model.BM_Areas model = new YunEdu.BLL.BM_Areas().GetModel(this.Area_Class.CurrentColumnId.Value);
			YunEdu.Model.JC_TermInfos curTerm = new YunEdu.BLL.JC_TermInfos().GetCurTerm(this.Area_Class.CurrentColumnId.Value);
			bool flag = curTerm != null;
			if (flag)
			{
				try
				{
					for (int i = 6; i < dt.Rows.Count; i++)
					{
						this.model_Teaching = new ECB.PC.Model.ecb_Teaching();
						int num2 = i + 1;
						string text = dt.Rows[i]["年级"].ToString();
						bool flag2 = string.IsNullOrEmpty(text);
						if (flag2)
						{
							stringBuilder.Append("<li>excel:第" + num2.ToString() + "行,年级不能为空！</li>");
						}
						else
						{
							string text2 = text;
							DataTable dataTable2 = new YunEdu.BLL.JC_GradeInfos().GetList(string.Concat(new string[]
							{
								"SchoolYear='",
								curTerm.SchoolYear,
								"' AND  SchoolColumnId='",
								model.ColumnID.ToString(),
								"' and GradeName='",
								text2,
								"'"
							})).Tables[0];
							bool flag3 = dataTable2.Rows.Count > 0;
							if (flag3)
							{
								this.model_Teaching.GradeId = new Guid(dataTable2.Rows[0]["ID"].ToString());
								string text3 = dt.Rows[i]["班级"].ToString();
								bool flag4 = string.IsNullOrEmpty(text3);
								if (flag4)
								{
									stringBuilder.Append("<li>excel:第" + num2.ToString() + "行,班级不能为空！</li>");
								}
								else
								{
									DataTable dataTable3 = new YunEdu.BLL.JC_ClassInfos().GetList(string.Concat(new string[]
									{
										" SchoolId='",
										model.ColumnID.ToString(),
										"' and GradeId='",
										this.model_Teaching.GradeId.ToString(),
										"' and ClassName='",
										text3,
										"' "
									}), "*", "OrderId").Tables[0];
									bool flag5 = dataTable3.Rows.Count > 0;
									if (flag5)
									{
										this.model_Teaching.ClassId = new Guid(dataTable3.Rows[0]["ID"].ToString());
										string text4 = dt.Rows[i]["课程"].ToString();
										bool flag6 = string.IsNullOrEmpty(text4);
										if (flag6)
										{
											stringBuilder.Append("<li>excel:第" + num2.ToString() + "行,课程不能为空！</li>");
										}
										else
										{
											DataRow[] array = dataTable.Select("DictText='" + text4 + "'");
											bool flag7 = array.Length != 0;
											if (flag7)
											{
												this.model_Teaching.SubjectCode = array[0]["DictValue"].ToString();
												string text5 = dt.Rows[i]["教师编号"].ToString();
												string text6 = dt.Rows[i]["教师"].ToString();
												bool flag8 = string.IsNullOrEmpty(text5) && string.IsNullOrEmpty(text6);
												if (flag8)
												{
													stringBuilder.Append("<li>excel:第" + num2.ToString() + "行,教师编号和姓名不能为空！</li>");
												}
												else
												{
													DataTable dataTable4 = new YunEdu.BLL.aspnet_Membership().GetList(string.Concat(new string[]
													{
														" ColumnId='",
														model.ColumnID.ToString(),
														"' and CName='",
														text6,
														"' and UserName='",
														text5,
														"'"
													})).Tables[0];
													bool flag9 = dataTable4.Rows.Count > 0;
													if (flag9)
													{
														this.model_Teaching.TeacherId = new Guid(dataTable4.Rows[0]["UserId"].ToString());
														string text7 = dt.Rows[i]["场地"].ToString();
														bool flag10 = !string.IsNullOrEmpty(text7);
														if (flag10)
														{
															DataTable dataTable5 = new ECB.PC.BLL.ecb_FunctionRoom().GetList(string.Concat(new string[]
															{
																" ColumnId='",
																model.ColumnID.ToString(),
																"' and RoomName='",
																text7,
																"'"
															})).Tables[0];
															bool flag11 = dataTable5.Rows.Count > 0;
															if (!flag11)
															{
																stringBuilder.Append(string.Concat(new string[]
																{
																	"<li>excel:第",
																	num2.ToString(),
																	"行,场地表里没有",
																	text7,
																	"该场地！</li>"
																}));
																goto IL_A21;
															}
															this.model_Teaching.PlaceId = new Guid(dataTable5.Rows[0]["ID"].ToString());
														}
														else
														{
															this.model_Teaching.PlaceId = Guid.Empty;
														}
														string text8 = dt.Rows[i]["周课时"].ToString();
														bool flag12 = string.IsNullOrEmpty(text8);
														if (flag12)
														{
															stringBuilder.Append("<li>excel:第" + num2.ToString() + "行,周课时不能为空！</li>");
														}
														else
														{
															bool flag13 = Regex.IsMatch(text8, pattern);
															if (flag13)
															{
																this.model_Teaching.WeekClass = new int?(int.Parse(text8));
																string text9 = dt.Rows[i]["每周连课次数"].ToString();
																bool flag14 = string.IsNullOrEmpty(text9);
																if (flag14)
																{
																	stringBuilder.Append("<li>excel:第" + num2.ToString() + "行,每周连课次数不能为空！</li>");
																}
																else
																{
																	bool flag15 = Regex.IsMatch(text9, pattern);
																	if (flag15)
																	{
																		this.model_Teaching.WeekEvenClassNum = new int?(int.Parse(text9));
																		string text10 = dt.Rows[i]["每次连课节数"].ToString();
																		bool flag16 = string.IsNullOrEmpty(text10);
																		if (flag16)
																		{
																			stringBuilder.Append("<li>excel:第" + num2.ToString() + "行,每次连课节数不能为空！</li>");
																		}
																		else
																		{
																			bool flag17 = Regex.IsMatch(text10, pattern);
																			if (flag17)
																			{
																				this.model_Teaching.AlwayEvenClassNum = new int?(int.Parse(text10));
																				string text11 = dt.Rows[i]["晚修周课时"].ToString();
																				bool flag18 = text11 == "";
																				if (flag18)
																				{
																					this.model_Teaching.WXWeekClass = new int?(0);
																				}
																				else
																				{
																					bool flag19 = Regex.IsMatch(text11, pattern);
																					if (!flag19)
																					{
																						stringBuilder.Append("<li>excel:第" + num2.ToString() + "行,晚修周课时不是正整数！</li>");
																						goto IL_A21;
																					}
																					this.model_Teaching.WXWeekClass = new int?(int.Parse(text11));
																				}
																				string message = dt.Rows[i]["备注"].ToString();
																				this.model_Teaching.Message = message;
																				this.model_Teaching.ColumnId = model.ColumnID;
																				this.model_Teaching.ColumnPath = model.ColumnPath;
																				string strWhere = string.Format("ColumnId='{0}' and GradeId='{1}' and ClassId='{2}' and SubjectCode='{3}' and TeacherId='{4}' and PlaceId='{5}'", new object[]
																				{
																					this.model_Teaching.ColumnId,
																					this.model_Teaching.GradeId,
																					this.model_Teaching.ClassId,
																					this.model_Teaching.SubjectCode,
																					this.model_Teaching.TeacherId,
																					this.model_Teaching.PlaceId
																				});
																				bool flag20 = this.bll_Teaching.GetList(strWhere).Tables[0].Rows.Count > 0;
																				if (flag20)
																				{
																					stringBuilder.Append("<li>excel:第" + num2.ToString() + "行,数据重复！</li>");
																				}
																				else
																				{
																					bool flag21 = this.bll_Teaching.Add(this.model_Teaching);
																					if (flag21)
																					{
																						num++;
																					}
																				}
																			}
																			else
																			{
																				stringBuilder.Append("<li>excel:第" + num2.ToString() + "行,每次连课节数不是正整数！</li>");
																			}
																		}
																	}
																	else
																	{
																		stringBuilder.Append("<li>excel:第" + num2.ToString() + "行,每周连课次数不是正整数！</li>");
																	}
																}
															}
															else
															{
																stringBuilder.Append("<li>excel:第" + num2.ToString() + "行,周课时不是正整数！</li>");
															}
														}
													}
													else
													{
														stringBuilder.Append(string.Concat(new string[]
														{
															"<li>excel:第",
															num2.ToString(),
															"行,教师表里没有",
															text6,
															"该教师！</li>"
														}));
													}
												}
											}
											else
											{
												stringBuilder.Append(string.Concat(new string[]
												{
													"<li>excel:第",
													num2.ToString(),
													"行,字典表里没有",
													text4,
													"该课程！</li>"
												}));
											}
										}
									}
									else
									{
										stringBuilder.Append(string.Concat(new string[]
										{
											"<li>excel:第",
											num2.ToString(),
											"行,班级表里没有",
											text3,
											"该班级！</li>"
										}));
									}
								}
							}
							else
							{
								stringBuilder.Append(string.Concat(new string[]
								{
									"<li>excel:第",
									num2.ToString(),
									"行,年级表里没有",
									text,
									"该年级！</li>"
								}));
							}
						}
						IL_A21:;
					}
				}
				catch (Exception ex)
				{
					stringBuilder.Append("发生未知错误");
				}
				stringBuilder.Append("<li>导入职教数据成功" + num.ToString() + "条</li>");
			}
			else
			{
				stringBuilder.Append("<li>该学校没有设置学期，请先设置学期!</li>");
			}
			return stringBuilder.ToString();
		}

		// Token: 0x060002A5 RID: 677 RVA: 0x0003174E File Offset: 0x0002F94E
		protected void ddlSize_SelectedIndexChanged(object sender, EventArgs e)
		{
			this.Bind();
		}

		// Token: 0x0400057D RID: 1405
		private ECB.PC.Model.ecb_Teaching model_Teaching = new ECB.PC.Model.ecb_Teaching();

		// Token: 0x0400057E RID: 1406
		private ECB.PC.BLL.ecb_Teaching bll_Teaching = new ECB.PC.BLL.ecb_Teaching();

		// Token: 0x0400057F RID: 1407
		protected HtmlForm form1;

		// Token: 0x04000580 RID: 1408
		protected Panel pnlSearch;

		// Token: 0x04000581 RID: 1409
		protected Area_Class Area_Class;

		// Token: 0x04000582 RID: 1410
		protected HiddenField hidClassId;

		// Token: 0x04000583 RID: 1411
		protected DropDownList ddlSize;

		// Token: 0x04000584 RID: 1412
		protected TextBox txtKeywords;

		// Token: 0x04000585 RID: 1413
		protected Button btnSearch;

		// Token: 0x04000586 RID: 1414
		protected HtmlInputButton btnAdd;

		// Token: 0x04000587 RID: 1415
		protected Button brnDel;

		// Token: 0x04000588 RID: 1416
		protected FileUpload fuProfessor;

		// Token: 0x04000589 RID: 1417
		protected Button btnImport;

		// Token: 0x0400058A RID: 1418
		protected HiddenField hidId;

		// Token: 0x0400058B RID: 1419
		protected GridView gvInfo;

		// Token: 0x0400058C RID: 1420
		protected AspNetPager AspNetPager1;

		// Token: 0x0400058D RID: 1421
		protected Label lblMessage;
	}
}
