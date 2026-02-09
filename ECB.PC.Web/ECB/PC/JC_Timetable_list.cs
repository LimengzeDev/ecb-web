using System;
using System.Data;
using System.IO;
using System.Linq;
using System.Text;
using System.Web;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using ECB.PC.BLL;
using ECB.PC.Model;
using NPOI.HSSF.UserModel;
using NPOI.SS.UserModel;
using NPOI.SS.Util;
using Wuqi.Webdiyer;
using XYArea.Class;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Common;
using YunEdu.Common.DEncrypt;
using YunEdu.Model;

namespace ECB.PC.Web.ECB.PC
{
	// Token: 0x02000097 RID: 151
	public class JC_Timetable_list : AdminCommonJC
	{
		// Token: 0x060003E6 RID: 998 RVA: 0x0004CB7C File Offset: 0x0004AD7C
		protected void Page_Load(object sender, EventArgs e)
		{
			this.Area_Class1.DefaultColumnPath = base.modelAreaUser.ColumnPath;
			bool flag = !base.RoleLevel.Contains(4.ToString());
			if (flag)
			{
				this.Area_Class1.RoleLevel = base.RoleLevel;
				this.Area_Class1.UserName = base.UserName;
				this.Area_Class1.UserId = base.UserId;
			}
			this.Area_Class1.IsTermEnable = true;
			bool flag2 = !base.IsPostBack;
			if (flag2)
			{
				base.PreRenderComplete += this.Page_Render;
			}
		}

		// Token: 0x060003E7 RID: 999 RVA: 0x0004CC24 File Offset: 0x0004AE24
		protected void Page_Render(object sender, EventArgs e)
		{
			int? currentLevel = this.Area_Class1.CurrentLevel;
			int num = 3;
			bool flag = currentLevel.GetValueOrDefault() > num & currentLevel != null;
			if (flag)
			{
				this.Bind();
			}
			this.OnLoadComplete(e);
		}

		// Token: 0x060003E8 RID: 1000 RVA: 0x0004CC67 File Offset: 0x0004AE67
		protected override void OnLoadComplete(EventArgs e)
		{
			base.InitControlAuthority(this);
			this.gvData.Columns[0].Visible = this.btnDel.Visible;
		}

		// Token: 0x060003E9 RID: 1001 RVA: 0x0004CC94 File Offset: 0x0004AE94
		private void Bind()
		{
			string where = this.GetWhere();
			string text = " JC_ClassInfos a LEFT JOIN BM_Areas b ON a.SchoolId=b.ColumnID  LEFT JOIN dbo.JC_GradeInfos d ON a.GradeId=d.ID left  join JC_TermInfos e on a.SchoolId=e.SchoolColumnId and IsCurrentTerm=1";
			string showField = " a.ID,a.GradeId,AreaName,ClassName,e.ID as TermID,b.ColumnId,GradeName,'['+e.SchoolYear+']'+TermName as TermName";
			string orderField = "  ColumnId,d.OrderId,a.OrderId ";
			this.AspNetPager1.RecordCount = GetRecordByPageOrder.GetCount(text, where, null);
			DataSet list = GetRecordByPageOrder.GetList(text, this.AspNetPager1.PageSize, this.AspNetPager1.CurrentPageIndex, showField, where, orderField, null);
			this.gvData.DataSource = list;
			this.gvData.DataBind();
		}

		// Token: 0x060003EA RID: 1002 RVA: 0x0004CD0C File Offset: 0x0004AF0C
		private string GetWhere()
		{
			base.CheckIsHistory(this.Area_Class1.IsHistory);
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(string.Concat(new string[]
			{
				"  a.SchoolId='",
				this.Area_Class1.CurrentColumnId.ToString(),
				"' and a.ID in  (select ClassId from ecb_TimeTable where TermID in (select  ID from JC_TermInfos where SchoolColumnId='",
				this.Area_Class1.CurrentColumnId.ToString(),
				"' and SchoolYear=e.SchoolYear) ) "
			}));
			stringBuilder.AppendFormat(" AND(CHARINDEX('{0}|',b.ColumnPath)>0 OR b.ColumnID={1}) ", this.Area_Class1.CurrentColumnPath, this.Area_Class1.CurrentColumnId);
			bool flag = !string.IsNullOrEmpty(this.Area_Class1.ClassId);
			if (flag)
			{
				stringBuilder.AppendFormat(" and a.ID='{0}'", this.Area_Class1.ClassId);
			}
			else
			{
				bool flag2 = !string.IsNullOrEmpty(this.Area_Class1.GradeId);
				if (flag2)
				{
					stringBuilder.AppendFormat(" and a.GradeID='{0}'", this.Area_Class1.GradeId);
				}
			}
			bool flag3 = base.RoleLevel.Contains(8.ToString());
			if (flag3)
			{
				stringBuilder.AppendFormat(" OR( a.ID IN(select JC_ClassInfos.id from JC_ClassInfos JOIN JC_StudentInfos ON JC_StudentInfos.ClassID=JC_ClassInfos.ID INNER JOIN JC_StudentFamily ON JC_StudentFamily.StudentId=JC_StudentInfos.ID LEFT JOIN JC_FamilyInfos ON JC_FamilyInfos.ID=JC_StudentFamily.FamilyId WHERE JC_FamilyInfos.UserId='" + base.UserId + "'))", new object[0]);
			}
			return stringBuilder.ToString();
		}

		// Token: 0x060003EB RID: 1003 RVA: 0x0004CE68 File Offset: 0x0004B068
		protected void btnSearch_Click(object sender, EventArgs e)
		{
			this.Bind();
		}

		// Token: 0x060003EC RID: 1004 RVA: 0x0004CE74 File Offset: 0x0004B074
		protected void gvData_RowCommand(object sender, GridViewCommandEventArgs e)
		{
			bool flag = e.CommandName == "Edit";
			if (flag)
			{
				base.Response.Redirect(string.Concat(new string[]
				{
					"JC_Timetable_edit.aspx?t=",
					DESEncrypt.Decrypt(base.Request.QueryString["MenuId"]),
					"&ID=",
					e.CommandArgument.ToString(),
					"&CtlId=btnEdit&MenuId=",
					base.Request.QueryString["MenuId"]
				}));
			}
			bool flag2 = e.CommandName == "Show";
			if (flag2)
			{
				base.Response.Redirect(string.Concat(new string[]
				{
					"JC_Timetable_Show.aspx?t=",
					DESEncrypt.Decrypt(base.Request.QueryString["MenuId"]),
					"&ID=",
					e.CommandArgument.ToString(),
					"&CtlId=btnShow&aspx=",
					base.Request.RawUrl
				}));
			}
		}

		// Token: 0x060003ED RID: 1005 RVA: 0x0004CF88 File Offset: 0x0004B188
		protected void btnAdd_Click(object sender, EventArgs e)
		{
			base.Response.Redirect("JC_Timetable_edit.aspx?t=" + DESEncrypt.Decrypt(base.Request.QueryString["MenuId"]) + "&CtlId=btnAdd&MenuId=" + base.Request.QueryString["MenuId"]);
		}

		// Token: 0x060003EE RID: 1006 RVA: 0x0004CFE0 File Offset: 0x0004B1E0
		protected void btnDelSelect_Click(object sender, EventArgs e)
		{
			for (int i = 0; i < this.gvData.Rows.Count; i++)
			{
				string[] array = ((HiddenField)this.gvData.Rows[i].FindControl("hfldId")).Value.Split(new char[]
				{
					'|'
				});
				CheckBox checkBox = (CheckBox)this.gvData.Rows[i].FindControl("chkItem1");
				bool @checked = checkBox.Checked;
				if (@checked)
				{
					this.bllTimetable.Delete(new Guid(array[1]), new Guid(array[0]));
				}
			}
			this.Bind();
		}

		// Token: 0x060003EF RID: 1007 RVA: 0x0004CE68 File Offset: 0x0004B068
		protected void AspNetPager1_PageChanged(object sender, EventArgs e)
		{
			this.Bind();
		}

		// Token: 0x060003F0 RID: 1008 RVA: 0x0004D0A0 File Offset: 0x0004B2A0
		protected void btnDownload_Click(object sender, EventArgs e)
		{
			base.Response.Clear();
			base.Response.ContentType = "application/x-zip-compressed";
			base.Response.AddHeader("Content-Disposition", "attachment;filename=" + HttpUtility.UrlEncode("班级课表模板.xls", Encoding.UTF8));
			string filename = base.Server.MapPath("/ECB.PC/template/班级课表模板.xls");
			base.Response.TransmitFile(filename);
		}

		// Token: 0x060003F1 RID: 1009 RVA: 0x0004D114 File Offset: 0x0004B314
		protected void btnImport_Click(object sender, EventArgs e)
		{
			StringBuilder stringBuilder = new StringBuilder();
			try
			{
				int? currentLevel = this.Area_Class1.CurrentLevel;
				int num = 4;
				bool flag = currentLevel.GetValueOrDefault() < num & currentLevel != null;
				if (flag)
				{
					MessageBox.Show(this, "请选择学校后再导入！");
				}
				else
				{
					bool flag2 = this.fupScore.FileName.Length == 0;
					if (flag2)
					{
						MessageBox.Show(this, "你没有选择导入的Excel文件！");
					}
					else
					{
						bool flag3 = Path.GetExtension(this.fupScore.FileName) != ".xls" && Path.GetExtension(this.fupScore.FileName) != ".xlsx";
						if (flag3)
						{
							MessageBox.Show(this, "请选择Excel格式“*.xls”的文件！");
						}
						else
						{
							UpLoad upLoad = new UpLoad();
							UpLoad.UploadFileInfo uploadFileInfo = upLoad.UpLoadFileTemp(this.fupScore, base.modelAreaUser.ColumnPath, base.UserName, CodeTable.FileType.files);
							DataTable excelData = DataToExcel.GetExcelData(uploadFileInfo.AbsolutePath);
							base.CheckIsHistory(false);
							string value = this.ValidImportData(excelData);
							bool flag4 = string.IsNullOrEmpty(value);
							if (flag4)
							{
								stringBuilder.Append(this.ImportData(excelData));
								this.Bind();
							}
							else
							{
								stringBuilder.Append(value);
							}
						}
					}
				}
			}
			catch (Exception ex)
			{
				stringBuilder.Append("<li>出现错误：" + ex.Message + "</li>");
			}
			this.lblMessage.Text = stringBuilder.ToString();
		}

		// Token: 0x060003F2 RID: 1010 RVA: 0x0004D2AC File Offset: 0x0004B4AC
		private string ImportData(DataTable dt)
		{
			StringBuilder stringBuilder = new StringBuilder();
			DataSet list = new YunEdu.BLL.Site_Dictionary().GetList("DictTypeId = 28");
			int num = 0;
			YunEdu.Model.JC_TermInfos jc_TermInfos = base.ModelTermInfos(this.Area_Class1.CurrentColumnId.Value.ToString());
			bool flag = jc_TermInfos != null;
			if (flag)
			{
				DataTable dataTable = new YunEdu.BLL.JC_GradeInfos().GetList(0, string.Format("SchoolYear='{0}' and SchoolColumnId={1}", jc_TermInfos.SchoolYear, base.modelAreaUser.ColumnID), "OrderId").Tables[0];
				DataTable dataTable2 = new YunEdu.BLL.JC_ClassInfos().GetList(" SchoolId = '" + base.modelAreaUser.ColumnID.ToString() + "'", "*", "OrderId").Tables[0];
				DataTable dataTable3 = new ECB.PC.BLL.ecb_place().GetList(" ColumnId = '" + base.modelAreaUser.ColumnID.ToString() + "'").Tables[0];
				foreach (object obj in dt.Rows)
				{
					DataRow dataRow = (DataRow)obj;
					bool flag2 = string.IsNullOrEmpty(dataRow["年级"].ToString()) && string.IsNullOrEmpty(dataRow["班级"].ToString()) && string.IsNullOrEmpty(dataRow["节次"].ToString());
					if (!flag2)
					{
						DataRow[] array = dataTable.Select("GradeName='" + dataRow["年级"].ToString() + "'");
						bool flag3 = array.Length != 0;
						if (flag3)
						{
							DataTable dataTable4 = dataTable2;
							string[] array2 = new string[5];
							array2[0] = "ClassName='";
							int num2 = 1;
							object obj2 = dataRow["班级"];
							array2[num2] = ((obj2 != null) ? obj2.ToString() : null);
							array2[2] = "' AND GradeId='";
							int num3 = 3;
							object obj3 = array[0]["ID"];
							array2[num3] = ((obj3 != null) ? obj3.ToString() : null);
							array2[4] = "' ";
							DataRow[] array3 = dataTable4.Select(string.Concat(array2));
							bool flag4 = array3.Length != 0;
							if (flag4)
							{
								ECB.PC.BLL.ecb_TimeTable ecb_TimeTable = this.bllTimetable;
								string str = "ClassId='";
								object obj4 = array3[0]["Id"];
								DataTable dataTable5 = ecb_TimeTable.GetList(str + ((obj4 != null) ? obj4.ToString() : null) + "'").Tables[0];
								bool flag5 = dataTable5.Rows.Count > 0;
								if (flag5)
								{
									this.bllTimetable.Delete(new Guid(array3[0]["Id"].ToString()), jc_TermInfos.ID);
								}
							}
						}
					}
				}
				foreach (object obj5 in dt.Rows)
				{
					DataRow dataRow2 = (DataRow)obj5;
					bool flag6 = string.IsNullOrEmpty(dataRow2["年级"].ToString()) && string.IsNullOrEmpty(dataRow2["班级"].ToString()) && string.IsNullOrEmpty(dataRow2["节次"].ToString());
					if (!flag6)
					{
						try
						{
							bool flag7 = !string.IsNullOrEmpty(dataRow2["星期一"].ToString());
							if (flag7)
							{
								ECB.PC.Model.ecb_TimeTable ecb_TimeTable2 = new ECB.PC.Model.ecb_TimeTable();
								ecb_TimeTable2.ColumnId = this.Area_Class1.CurrentColumnId.Value;
								ecb_TimeTable2.ColumnPath = this.Area_Class1.CurrentColumnPath;
								ecb_TimeTable2.TermID = jc_TermInfos.ID;
								ecb_TimeTable2.GradeId = new Guid(dataTable.Select("GradeName='" + dataRow2["年级"].ToString() + "'")[0]["ID"].ToString());
								ecb_TimeTable2.ClassId = new Guid(dataTable2.Select(string.Concat(new string[]
								{
									"ClassName='",
									dataRow2["班级"].ToString(),
									"' AND GradeId='",
									ecb_TimeTable2.GradeId.ToString(),
									"'"
								}))[0]["ID"].ToString());
								ecb_TimeTable2.LessonTime = "";
								ecb_TimeTable2.Weekday = 1;
								ecb_TimeTable2.Number = Convert.ToInt32(dataRow2["节次"].ToString());
								string text = "";
								Guid placeId = new Guid(dataTable2.Select(string.Concat(new string[]
								{
									"ClassName='",
									dataRow2["班级"].ToString(),
									"' AND GradeId='",
									ecb_TimeTable2.GradeId.ToString(),
									"'"
								}))[0]["PlaceId"].ToString());
								bool flag8 = dataRow2["星期一"].ToString().Contains("|");
								if (flag8)
								{
									bool flag9 = dataRow2["星期一"].ToString().Split(new char[]
									{
										'|'
									})[0] == "早自习";
									if (flag9)
									{
										text = "AMStudy";
									}
									else
									{
										bool flag10 = dataRow2["星期一"].ToString().Split(new char[]
										{
											'|'
										})[0] == "班会";
										if (flag10)
										{
											text = "CM";
										}
										else
										{
											bool flag11 = dataRow2["星期一"].ToString().Split(new char[]
											{
												'|'
											})[0] == "自习";
											if (flag11)
											{
												text = "0";
											}
											else
											{
												list.Tables[0].DefaultView.RowFilter = "DictText='" + dataRow2["星期一"].ToString().Split(new char[]
												{
													'|'
												})[0] + "'";
												bool flag12 = list.Tables[0].DefaultView.Count > 0;
												if (flag12)
												{
													text = list.Tables[0].DefaultView.ToTable().Rows[0]["DictValue"].ToString();
												}
											}
										}
									}
									DataRow[] array4 = dataTable3.Select("Name='" + dataRow2["星期一"].ToString().Split(new char[]
									{
										'|'
									})[1] + "'");
									bool flag13 = array4.Length != 0;
									if (flag13)
									{
										placeId = new Guid(array4[0]["ID"].ToString());
									}
								}
								else
								{
									bool flag14 = dataRow2["星期一"].ToString() == "早自习";
									if (flag14)
									{
										text = "AMStudy";
									}
									else
									{
										bool flag15 = dataRow2["星期一"].ToString() == "班会";
										if (flag15)
										{
											text = "CM";
										}
										else
										{
											bool flag16 = dataRow2["星期一"].ToString() == "自习";
											if (flag16)
											{
												text = "0";
											}
											else
											{
												list.Tables[0].DefaultView.RowFilter = "DictText='" + dataRow2["星期一"].ToString() + "'";
												bool flag17 = list.Tables[0].DefaultView.Count > 0;
												if (flag17)
												{
													text = list.Tables[0].DefaultView.ToTable().Rows[0]["DictValue"].ToString();
												}
											}
										}
									}
								}
								ecb_TimeTable2.SubjectCode = text;
								DataTable dataTable6 = new YunEdu.BLL.aspnet_Membership().GetList(string.Concat(new string[]
								{
									"UserName=(select top 1 TeacherNo from JC_Subjects where ClassID='",
									ecb_TimeTable2.ClassId.ToString(),
									"' and SubjectCode='",
									text,
									"' and StatusCode=1) "
								})).Tables[0];
								bool flag18 = dataTable6.Rows.Count > 0;
								if (flag18)
								{
									ecb_TimeTable2.TeacherId = new Guid(dataTable6.Rows[0]["UserId"].ToString());
								}
								ecb_TimeTable2.PlaceId = placeId;
								ecb_TimeTable2.WeekType = "";
								ecb_TimeTable2.IsCover = false;
								bool flag19 = this.bllTimetable.Add(ecb_TimeTable2);
								if (flag19)
								{
									num++;
								}
							}
							bool flag20 = !string.IsNullOrEmpty(dataRow2["星期二"].ToString());
							if (flag20)
							{
								ECB.PC.Model.ecb_TimeTable ecb_TimeTable3 = new ECB.PC.Model.ecb_TimeTable();
								ecb_TimeTable3.ColumnId = this.Area_Class1.CurrentColumnId.Value;
								ecb_TimeTable3.ColumnPath = this.Area_Class1.CurrentColumnPath;
								ecb_TimeTable3.TermID = jc_TermInfos.ID;
								ecb_TimeTable3.GradeId = new Guid(dataTable.Select("GradeName='" + dataRow2["年级"].ToString() + "'")[0]["ID"].ToString());
								ecb_TimeTable3.ClassId = new Guid(dataTable2.Select(string.Concat(new string[]
								{
									"ClassName='",
									dataRow2["班级"].ToString(),
									"' AND GradeId='",
									ecb_TimeTable3.GradeId.ToString(),
									"'"
								}))[0]["ID"].ToString());
								ecb_TimeTable3.LessonTime = "";
								ecb_TimeTable3.Weekday = 2;
								ecb_TimeTable3.Number = Convert.ToInt32(dataRow2["节次"].ToString());
								string text2 = "";
								Guid placeId2 = new Guid(dataTable2.Select(string.Concat(new string[]
								{
									"ClassName='",
									dataRow2["班级"].ToString(),
									"' AND GradeId='",
									ecb_TimeTable3.GradeId.ToString(),
									"'"
								}))[0]["PlaceId"].ToString());
								bool flag21 = dataRow2["星期二"].ToString().Contains("|");
								if (flag21)
								{
									bool flag22 = dataRow2["星期二"].ToString().Split(new char[]
									{
										'|'
									})[0] == "早自习";
									if (flag22)
									{
										text2 = "AMStudy";
									}
									else
									{
										bool flag23 = dataRow2["星期二"].ToString().Split(new char[]
										{
											'|'
										})[0] == "班会";
										if (flag23)
										{
											text2 = "CM";
										}
										else
										{
											bool flag24 = dataRow2["星期二"].ToString().Split(new char[]
											{
												'|'
											})[0] == "自习";
											if (flag24)
											{
												text2 = "0";
											}
											else
											{
												list.Tables[0].DefaultView.RowFilter = "DictText='" + dataRow2["星期二"].ToString().Split(new char[]
												{
													'|'
												})[0] + "'";
												bool flag25 = list.Tables[0].DefaultView.Count > 0;
												if (flag25)
												{
													text2 = list.Tables[0].DefaultView.ToTable().Rows[0]["DictValue"].ToString();
												}
											}
										}
									}
									DataRow[] array5 = dataTable3.Select("Name='" + dataRow2["星期二"].ToString().Split(new char[]
									{
										'|'
									})[1] + "'");
									bool flag26 = array5.Length != 0;
									if (flag26)
									{
										placeId2 = new Guid(array5[0]["ID"].ToString());
									}
								}
								else
								{
									bool flag27 = dataRow2["星期二"].ToString() == "早自习";
									if (flag27)
									{
										text2 = "AMStudy";
									}
									else
									{
										bool flag28 = dataRow2["星期二"].ToString() == "班会";
										if (flag28)
										{
											text2 = "CM";
										}
										else
										{
											bool flag29 = dataRow2["星期二"].ToString() == "自习";
											if (flag29)
											{
												text2 = "0";
											}
											else
											{
												list.Tables[0].DefaultView.RowFilter = "DictText='" + dataRow2["星期二"].ToString() + "'";
												bool flag30 = list.Tables[0].DefaultView.Count > 0;
												if (flag30)
												{
													text2 = list.Tables[0].DefaultView.ToTable().Rows[0]["DictValue"].ToString();
												}
											}
										}
									}
								}
								ecb_TimeTable3.SubjectCode = text2;
								DataTable dataTable7 = new YunEdu.BLL.aspnet_Membership().GetList(string.Concat(new string[]
								{
									"UserName=(select top 1 TeacherNo from JC_Subjects where ClassID='",
									ecb_TimeTable3.ClassId.ToString(),
									"' and SubjectCode='",
									text2,
									"' and StatusCode=1) "
								})).Tables[0];
								bool flag31 = dataTable7.Rows.Count > 0;
								if (flag31)
								{
									ecb_TimeTable3.TeacherId = new Guid(dataTable7.Rows[0]["UserId"].ToString());
								}
								ecb_TimeTable3.PlaceId = placeId2;
								ecb_TimeTable3.WeekType = "";
								ecb_TimeTable3.IsCover = false;
								bool flag32 = this.bllTimetable.Add(ecb_TimeTable3);
								if (flag32)
								{
									num++;
								}
							}
							bool flag33 = !string.IsNullOrEmpty(dataRow2["星期三"].ToString());
							if (flag33)
							{
								ECB.PC.Model.ecb_TimeTable ecb_TimeTable4 = new ECB.PC.Model.ecb_TimeTable();
								ecb_TimeTable4.ColumnId = this.Area_Class1.CurrentColumnId.Value;
								ecb_TimeTable4.ColumnPath = this.Area_Class1.CurrentColumnPath;
								ecb_TimeTable4.TermID = jc_TermInfos.ID;
								ecb_TimeTable4.GradeId = new Guid(dataTable.Select("GradeName='" + dataRow2["年级"].ToString() + "'")[0]["ID"].ToString());
								ecb_TimeTable4.ClassId = new Guid(dataTable2.Select(string.Concat(new string[]
								{
									"ClassName='",
									dataRow2["班级"].ToString(),
									"' AND GradeId='",
									ecb_TimeTable4.GradeId.ToString(),
									"'"
								}))[0]["ID"].ToString());
								ecb_TimeTable4.LessonTime = "";
								ecb_TimeTable4.Weekday = 3;
								ecb_TimeTable4.Number = Convert.ToInt32(dataRow2["节次"].ToString());
								string text3 = "";
								Guid placeId3 = new Guid(dataTable2.Select(string.Concat(new string[]
								{
									"ClassName='",
									dataRow2["班级"].ToString(),
									"' AND GradeId='",
									ecb_TimeTable4.GradeId.ToString(),
									"'"
								}))[0]["PlaceId"].ToString());
								bool flag34 = dataRow2["星期三"].ToString().Contains("|");
								if (flag34)
								{
									bool flag35 = dataRow2["星期三"].ToString().Split(new char[]
									{
										'|'
									})[0] == "早自习";
									if (flag35)
									{
										text3 = "AMStudy";
									}
									else
									{
										bool flag36 = dataRow2["星期三"].ToString().Split(new char[]
										{
											'|'
										})[0] == "班会";
										if (flag36)
										{
											text3 = "CM";
										}
										else
										{
											bool flag37 = dataRow2["星期三"].ToString().Split(new char[]
											{
												'|'
											})[0] == "自习";
											if (flag37)
											{
												text3 = "0";
											}
											else
											{
												list.Tables[0].DefaultView.RowFilter = "DictText='" + dataRow2["星期三"].ToString().Split(new char[]
												{
													'|'
												})[0] + "'";
												bool flag38 = list.Tables[0].DefaultView.Count > 0;
												if (flag38)
												{
													text3 = list.Tables[0].DefaultView.ToTable().Rows[0]["DictValue"].ToString();
												}
											}
										}
									}
									DataRow[] array6 = dataTable3.Select("Name='" + dataRow2["星期三"].ToString().Split(new char[]
									{
										'|'
									})[1] + "'");
									bool flag39 = array6.Length != 0;
									if (flag39)
									{
										placeId3 = new Guid(array6[0]["ID"].ToString());
									}
								}
								else
								{
									bool flag40 = dataRow2["星期三"].ToString() == "早自习";
									if (flag40)
									{
										text3 = "AMStudy";
									}
									else
									{
										bool flag41 = dataRow2["星期三"].ToString() == "班会";
										if (flag41)
										{
											text3 = "CM";
										}
										else
										{
											bool flag42 = dataRow2["星期三"].ToString() == "自习";
											if (flag42)
											{
												text3 = "0";
											}
											else
											{
												list.Tables[0].DefaultView.RowFilter = "DictText='" + dataRow2["星期三"].ToString() + "'";
												bool flag43 = list.Tables[0].DefaultView.Count > 0;
												if (flag43)
												{
													text3 = list.Tables[0].DefaultView.ToTable().Rows[0]["DictValue"].ToString();
												}
											}
										}
									}
								}
								ecb_TimeTable4.SubjectCode = text3;
								DataTable dataTable8 = new YunEdu.BLL.aspnet_Membership().GetList(string.Concat(new string[]
								{
									"UserName=(select top 1 TeacherNo from JC_Subjects where ClassID='",
									ecb_TimeTable4.ClassId.ToString(),
									"' and SubjectCode='",
									text3,
									"' and StatusCode=1) "
								})).Tables[0];
								bool flag44 = dataTable8.Rows.Count > 0;
								if (flag44)
								{
									ecb_TimeTable4.TeacherId = new Guid(dataTable8.Rows[0]["UserId"].ToString());
								}
								ecb_TimeTable4.PlaceId = placeId3;
								ecb_TimeTable4.WeekType = "";
								ecb_TimeTable4.IsCover = false;
								bool flag45 = this.bllTimetable.Add(ecb_TimeTable4);
								if (flag45)
								{
									num++;
								}
							}
							bool flag46 = !string.IsNullOrEmpty(dataRow2["星期四"].ToString());
							if (flag46)
							{
								ECB.PC.Model.ecb_TimeTable ecb_TimeTable5 = new ECB.PC.Model.ecb_TimeTable();
								ecb_TimeTable5.ColumnId = this.Area_Class1.CurrentColumnId.Value;
								ecb_TimeTable5.ColumnPath = this.Area_Class1.CurrentColumnPath;
								ecb_TimeTable5.TermID = jc_TermInfos.ID;
								ecb_TimeTable5.GradeId = new Guid(dataTable.Select("GradeName='" + dataRow2["年级"].ToString() + "'")[0]["ID"].ToString());
								ecb_TimeTable5.ClassId = new Guid(dataTable2.Select(string.Concat(new string[]
								{
									"ClassName='",
									dataRow2["班级"].ToString(),
									"' AND GradeId='",
									ecb_TimeTable5.GradeId.ToString(),
									"'"
								}))[0]["ID"].ToString());
								ecb_TimeTable5.LessonTime = "";
								ecb_TimeTable5.Weekday = 4;
								ecb_TimeTable5.Number = Convert.ToInt32(dataRow2["节次"].ToString());
								string text4 = "";
								Guid placeId4 = new Guid(dataTable2.Select(string.Concat(new string[]
								{
									"ClassName='",
									dataRow2["班级"].ToString(),
									"' AND GradeId='",
									ecb_TimeTable5.GradeId.ToString(),
									"'"
								}))[0]["PlaceId"].ToString());
								bool flag47 = dataRow2["星期四"].ToString().Contains("|");
								if (flag47)
								{
									bool flag48 = dataRow2["星期四"].ToString().Split(new char[]
									{
										'|'
									})[0] == "早自习";
									if (flag48)
									{
										text4 = "AMStudy";
									}
									else
									{
										bool flag49 = dataRow2["星期四"].ToString().Split(new char[]
										{
											'|'
										})[0] == "班会";
										if (flag49)
										{
											text4 = "CM";
										}
										else
										{
											bool flag50 = dataRow2["星期四"].ToString().Split(new char[]
											{
												'|'
											})[0] == "自习";
											if (flag50)
											{
												text4 = "0";
											}
											else
											{
												list.Tables[0].DefaultView.RowFilter = "DictText='" + dataRow2["星期四"].ToString().Split(new char[]
												{
													'|'
												})[0] + "'";
												bool flag51 = list.Tables[0].DefaultView.Count > 0;
												if (flag51)
												{
													text4 = list.Tables[0].DefaultView.ToTable().Rows[0]["DictValue"].ToString();
												}
											}
										}
									}
									DataRow[] array7 = dataTable3.Select("Name='" + dataRow2["星期四"].ToString().Split(new char[]
									{
										'|'
									})[1] + "'");
									bool flag52 = array7.Length != 0;
									if (flag52)
									{
										placeId4 = new Guid(array7[0]["ID"].ToString());
									}
								}
								else
								{
									bool flag53 = dataRow2["星期四"].ToString() == "早自习";
									if (flag53)
									{
										text4 = "AMStudy";
									}
									else
									{
										bool flag54 = dataRow2["星期四"].ToString() == "班会";
										if (flag54)
										{
											text4 = "CM";
										}
										else
										{
											bool flag55 = dataRow2["星期四"].ToString() == "自习";
											if (flag55)
											{
												text4 = "0";
											}
											else
											{
												list.Tables[0].DefaultView.RowFilter = "DictText='" + dataRow2["星期四"].ToString() + "'";
												bool flag56 = list.Tables[0].DefaultView.Count > 0;
												if (flag56)
												{
													text4 = list.Tables[0].DefaultView.ToTable().Rows[0]["DictValue"].ToString();
												}
											}
										}
									}
								}
								ecb_TimeTable5.SubjectCode = text4;
								DataTable dataTable9 = new YunEdu.BLL.aspnet_Membership().GetList(string.Concat(new string[]
								{
									"UserName=(select top 1 TeacherNo from JC_Subjects where ClassID='",
									ecb_TimeTable5.ClassId.ToString(),
									"' and SubjectCode='",
									text4,
									"' and StatusCode=1) "
								})).Tables[0];
								bool flag57 = dataTable9.Rows.Count > 0;
								if (flag57)
								{
									ecb_TimeTable5.TeacherId = new Guid(dataTable9.Rows[0]["UserId"].ToString());
								}
								ecb_TimeTable5.PlaceId = placeId4;
								ecb_TimeTable5.WeekType = "";
								ecb_TimeTable5.IsCover = false;
								bool flag58 = this.bllTimetable.Add(ecb_TimeTable5);
								if (flag58)
								{
									num++;
								}
							}
							bool flag59 = !string.IsNullOrEmpty(dataRow2["星期五"].ToString());
							if (flag59)
							{
								ECB.PC.Model.ecb_TimeTable ecb_TimeTable6 = new ECB.PC.Model.ecb_TimeTable();
								ecb_TimeTable6.ColumnId = this.Area_Class1.CurrentColumnId.Value;
								ecb_TimeTable6.ColumnPath = this.Area_Class1.CurrentColumnPath;
								ecb_TimeTable6.TermID = jc_TermInfos.ID;
								ecb_TimeTable6.GradeId = new Guid(dataTable.Select("GradeName='" + dataRow2["年级"].ToString() + "'")[0]["ID"].ToString());
								ecb_TimeTable6.ClassId = new Guid(dataTable2.Select(string.Concat(new string[]
								{
									"ClassName='",
									dataRow2["班级"].ToString(),
									"' AND GradeId='",
									ecb_TimeTable6.GradeId.ToString(),
									"'"
								}))[0]["ID"].ToString());
								ecb_TimeTable6.LessonTime = "";
								ecb_TimeTable6.Weekday = 5;
								ecb_TimeTable6.Number = Convert.ToInt32(dataRow2["节次"].ToString());
								string text5 = "";
								Guid placeId5 = new Guid(dataTable2.Select(string.Concat(new string[]
								{
									"ClassName='",
									dataRow2["班级"].ToString(),
									"' AND GradeId='",
									ecb_TimeTable6.GradeId.ToString(),
									"'"
								}))[0]["PlaceId"].ToString());
								bool flag60 = dataRow2["星期五"].ToString().Contains("|");
								if (flag60)
								{
									bool flag61 = dataRow2["星期五"].ToString().Split(new char[]
									{
										'|'
									})[0] == "早自习";
									if (flag61)
									{
										text5 = "AMStudy";
									}
									else
									{
										bool flag62 = dataRow2["星期五"].ToString().Split(new char[]
										{
											'|'
										})[0] == "班会";
										if (flag62)
										{
											text5 = "CM";
										}
										else
										{
											bool flag63 = dataRow2["星期五"].ToString().Split(new char[]
											{
												'|'
											})[0] == "自习";
											if (flag63)
											{
												text5 = "0";
											}
											else
											{
												list.Tables[0].DefaultView.RowFilter = "DictText='" + dataRow2["星期五"].ToString().Split(new char[]
												{
													'|'
												})[0] + "'";
												bool flag64 = list.Tables[0].DefaultView.Count > 0;
												if (flag64)
												{
													text5 = list.Tables[0].DefaultView.ToTable().Rows[0]["DictValue"].ToString();
												}
											}
										}
									}
									DataRow[] array8 = dataTable3.Select("Name='" + dataRow2["星期五"].ToString().Split(new char[]
									{
										'|'
									})[1] + "'");
									bool flag65 = array8.Length != 0;
									if (flag65)
									{
										placeId5 = new Guid(array8[0]["ID"].ToString());
									}
								}
								else
								{
									bool flag66 = dataRow2["星期五"].ToString() == "早自习";
									if (flag66)
									{
										text5 = "AMStudy";
									}
									else
									{
										bool flag67 = dataRow2["星期五"].ToString() == "班会";
										if (flag67)
										{
											text5 = "CM";
										}
										else
										{
											bool flag68 = dataRow2["星期五"].ToString() == "自习";
											if (flag68)
											{
												text5 = "0";
											}
											else
											{
												list.Tables[0].DefaultView.RowFilter = "DictText='" + dataRow2["星期五"].ToString() + "'";
												bool flag69 = list.Tables[0].DefaultView.Count > 0;
												if (flag69)
												{
													text5 = list.Tables[0].DefaultView.ToTable().Rows[0]["DictValue"].ToString();
												}
											}
										}
									}
								}
								ecb_TimeTable6.SubjectCode = text5;
								DataTable dataTable10 = new YunEdu.BLL.aspnet_Membership().GetList(string.Concat(new string[]
								{
									"UserName=(select top 1 TeacherNo from JC_Subjects where ClassID='",
									ecb_TimeTable6.ClassId.ToString(),
									"' and SubjectCode='",
									text5,
									"' and StatusCode=1) "
								})).Tables[0];
								bool flag70 = dataTable10.Rows.Count > 0;
								if (flag70)
								{
									ecb_TimeTable6.TeacherId = new Guid(dataTable10.Rows[0]["UserId"].ToString());
								}
								ecb_TimeTable6.PlaceId = placeId5;
								ecb_TimeTable6.WeekType = "";
								ecb_TimeTable6.IsCover = false;
								bool flag71 = this.bllTimetable.Add(ecb_TimeTable6);
								if (flag71)
								{
									num++;
								}
							}
							bool flag72 = !string.IsNullOrEmpty(dataRow2["星期六"].ToString());
							if (flag72)
							{
								ECB.PC.Model.ecb_TimeTable ecb_TimeTable7 = new ECB.PC.Model.ecb_TimeTable();
								ecb_TimeTable7.ColumnId = this.Area_Class1.CurrentColumnId.Value;
								ecb_TimeTable7.ColumnPath = this.Area_Class1.CurrentColumnPath;
								ecb_TimeTable7.TermID = jc_TermInfos.ID;
								ecb_TimeTable7.GradeId = new Guid(dataTable.Select("GradeName='" + dataRow2["年级"].ToString() + "'")[0]["ID"].ToString());
								ecb_TimeTable7.ClassId = new Guid(dataTable2.Select(string.Concat(new string[]
								{
									"ClassName='",
									dataRow2["班级"].ToString(),
									"' AND GradeId='",
									ecb_TimeTable7.GradeId.ToString(),
									"'"
								}))[0]["ID"].ToString());
								ecb_TimeTable7.LessonTime = "";
								ecb_TimeTable7.Weekday = 6;
								ecb_TimeTable7.Number = Convert.ToInt32(dataRow2["节次"].ToString());
								string text6 = "";
								Guid placeId6 = new Guid(dataTable2.Select(string.Concat(new string[]
								{
									"ClassName='",
									dataRow2["班级"].ToString(),
									"' AND GradeId='",
									ecb_TimeTable7.GradeId.ToString(),
									"'"
								}))[0]["PlaceId"].ToString());
								bool flag73 = dataRow2["星期六"].ToString().Contains("|");
								if (flag73)
								{
									bool flag74 = dataRow2["星期六"].ToString().Split(new char[]
									{
										'|'
									})[0] == "早自习";
									if (flag74)
									{
										text6 = "AMStudy";
									}
									else
									{
										bool flag75 = dataRow2["星期六"].ToString().Split(new char[]
										{
											'|'
										})[0] == "班会";
										if (flag75)
										{
											text6 = "CM";
										}
										else
										{
											bool flag76 = dataRow2["星期六"].ToString().Split(new char[]
											{
												'|'
											})[0] == "自习";
											if (flag76)
											{
												text6 = "0";
											}
											else
											{
												list.Tables[0].DefaultView.RowFilter = "DictText='" + dataRow2["星期六"].ToString().Split(new char[]
												{
													'|'
												})[0] + "'";
												bool flag77 = list.Tables[0].DefaultView.Count > 0;
												if (flag77)
												{
													text6 = list.Tables[0].DefaultView.ToTable().Rows[0]["DictValue"].ToString();
												}
											}
										}
									}
									DataRow[] array9 = dataTable3.Select("Name='" + dataRow2["星期六"].ToString().Split(new char[]
									{
										'|'
									})[1] + "'");
									bool flag78 = array9.Length != 0;
									if (flag78)
									{
										placeId6 = new Guid(array9[0]["ID"].ToString());
									}
								}
								else
								{
									bool flag79 = dataRow2["星期六"].ToString() == "早自习";
									if (flag79)
									{
										text6 = "AMStudy";
									}
									else
									{
										bool flag80 = dataRow2["星期六"].ToString() == "班会";
										if (flag80)
										{
											text6 = "CM";
										}
										else
										{
											bool flag81 = dataRow2["星期六"].ToString() == "自习";
											if (flag81)
											{
												text6 = "0";
											}
											else
											{
												list.Tables[0].DefaultView.RowFilter = "DictText='" + dataRow2["星期六"].ToString() + "'";
												bool flag82 = list.Tables[0].DefaultView.Count > 0;
												if (flag82)
												{
													text6 = list.Tables[0].DefaultView.ToTable().Rows[0]["DictValue"].ToString();
												}
											}
										}
									}
								}
								ecb_TimeTable7.SubjectCode = text6;
								DataTable dataTable11 = new YunEdu.BLL.aspnet_Membership().GetList(string.Concat(new string[]
								{
									"UserName=(select top 1 TeacherNo from JC_Subjects where ClassID='",
									ecb_TimeTable7.ClassId.ToString(),
									"' and SubjectCode='",
									text6,
									"' and StatusCode=1) "
								})).Tables[0];
								bool flag83 = dataTable11.Rows.Count > 0;
								if (flag83)
								{
									ecb_TimeTable7.TeacherId = new Guid(dataTable11.Rows[0]["UserId"].ToString());
								}
								ecb_TimeTable7.PlaceId = placeId6;
								ecb_TimeTable7.WeekType = "";
								ecb_TimeTable7.IsCover = false;
								bool flag84 = this.bllTimetable.Add(ecb_TimeTable7);
								if (flag84)
								{
									num++;
								}
							}
							bool flag85 = !string.IsNullOrEmpty(dataRow2["星期日"].ToString());
							if (flag85)
							{
								ECB.PC.Model.ecb_TimeTable ecb_TimeTable8 = new ECB.PC.Model.ecb_TimeTable();
								ecb_TimeTable8.ColumnId = this.Area_Class1.CurrentColumnId.Value;
								ecb_TimeTable8.ColumnPath = this.Area_Class1.CurrentColumnPath;
								ecb_TimeTable8.TermID = jc_TermInfos.ID;
								ecb_TimeTable8.GradeId = new Guid(dataTable.Select("GradeName='" + dataRow2["年级"].ToString() + "'")[0]["ID"].ToString());
								ecb_TimeTable8.ClassId = new Guid(dataTable2.Select(string.Concat(new string[]
								{
									"ClassName='",
									dataRow2["班级"].ToString(),
									"' AND GradeId='",
									ecb_TimeTable8.GradeId.ToString(),
									"'"
								}))[0]["ID"].ToString());
								ecb_TimeTable8.LessonTime = "";
								ecb_TimeTable8.Weekday = 7;
								ecb_TimeTable8.Number = Convert.ToInt32(dataRow2["节次"].ToString());
								string text7 = "";
								Guid placeId7 = new Guid(dataTable2.Select(string.Concat(new string[]
								{
									"ClassName='",
									dataRow2["班级"].ToString(),
									"' AND GradeId='",
									ecb_TimeTable8.GradeId.ToString(),
									"'"
								}))[0]["PlaceId"].ToString());
								bool flag86 = dataRow2["星期日"].ToString().Contains("|");
								if (flag86)
								{
									bool flag87 = dataRow2["星期日"].ToString().Split(new char[]
									{
										'|'
									})[0] == "早自习";
									if (flag87)
									{
										text7 = "AMStudy";
									}
									else
									{
										bool flag88 = dataRow2["星期日"].ToString().Split(new char[]
										{
											'|'
										})[0] == "班会";
										if (flag88)
										{
											text7 = "CM";
										}
										else
										{
											bool flag89 = dataRow2["星期日"].ToString().Split(new char[]
											{
												'|'
											})[0] == "自习";
											if (flag89)
											{
												text7 = "0";
											}
											else
											{
												list.Tables[0].DefaultView.RowFilter = "DictText='" + dataRow2["星期日"].ToString().Split(new char[]
												{
													'|'
												})[0] + "'";
												bool flag90 = list.Tables[0].DefaultView.Count > 0;
												if (flag90)
												{
													text7 = list.Tables[0].DefaultView.ToTable().Rows[0]["DictValue"].ToString();
												}
											}
										}
									}
									DataRow[] array10 = dataTable3.Select("Name='" + dataRow2["星期日"].ToString().Split(new char[]
									{
										'|'
									})[1] + "'");
									bool flag91 = array10.Length != 0;
									if (flag91)
									{
										placeId7 = new Guid(array10[0]["ID"].ToString());
									}
								}
								else
								{
									bool flag92 = dataRow2["星期日"].ToString() == "早自习";
									if (flag92)
									{
										text7 = "AMStudy";
									}
									else
									{
										bool flag93 = dataRow2["星期日"].ToString() == "班会";
										if (flag93)
										{
											text7 = "CM";
										}
										else
										{
											bool flag94 = dataRow2["星期日"].ToString() == "自习";
											if (flag94)
											{
												text7 = "0";
											}
											else
											{
												list.Tables[0].DefaultView.RowFilter = "DictText='" + dataRow2["星期日"].ToString() + "'";
												bool flag95 = list.Tables[0].DefaultView.Count > 0;
												if (flag95)
												{
													text7 = list.Tables[0].DefaultView.ToTable().Rows[0]["DictValue"].ToString();
												}
											}
										}
									}
								}
								ecb_TimeTable8.SubjectCode = text7;
								DataTable dataTable12 = new YunEdu.BLL.aspnet_Membership().GetList(string.Concat(new string[]
								{
									"UserName=(select top 1 TeacherNo from JC_Subjects where ClassID='",
									ecb_TimeTable8.ClassId.ToString(),
									"' and SubjectCode='",
									text7,
									"' and StatusCode=1) "
								})).Tables[0];
								bool flag96 = dataTable12.Rows.Count > 0;
								if (flag96)
								{
									ecb_TimeTable8.TeacherId = new Guid(dataTable12.Rows[0]["UserId"].ToString());
								}
								ecb_TimeTable8.PlaceId = placeId7;
								ecb_TimeTable8.WeekType = "";
								ecb_TimeTable8.IsCover = false;
								bool flag97 = this.bllTimetable.Add(ecb_TimeTable8);
								if (flag97)
								{
									num++;
								}
							}
						}
						catch (Exception ex)
						{
							stringBuilder.Append("<li>发生未知错误</li>");
						}
					}
				}
			}
			else
			{
				stringBuilder.Append("<li>没有学期</li>");
			}
			bool flag98 = num > 0;
			if (flag98)
			{
				stringBuilder.Append("<li>成功导入" + num.ToString() + "数据</li>");
			}
			return stringBuilder.ToString();
		}

		// Token: 0x060003F3 RID: 1011 RVA: 0x0004FEA8 File Offset: 0x0004E0A8
		protected void btnExport_Click(object sender, EventArgs e)
		{
			bool flag = !string.IsNullOrEmpty(this.Area_Class1.ClassId);
			if (flag)
			{
				string text = "";
				HSSFWorkbook hssfworkbook = new HSSFWorkbook();
				IDataFormat dataFormat = hssfworkbook.CreateDataFormat();
				YunEdu.Model.JC_TermInfos model = new YunEdu.BLL.JC_TermInfos().GetModel(new Guid(this.Area_Class1.TermId));
				bool flag2 = model != null;
				if (flag2)
				{
					ECB.PC.Model.JC_ClassInfos model2 = new ECB.PC.BLL.JC_ClassInfos().GetModel(new Guid(this.Area_Class1.ClassId));
					text = model.SchoolYear + model.TermName + model2.ClassName + "课表";
					bool flag3 = model2 != null;
					if (flag3)
					{
						DataTable dataTable = this.bllTimetable.GetList(string.Concat(new string[]
						{
							"ClassID='",
							model2.ID.ToString(),
							"'AND TermID='",
							model.ID.ToString(),
							"'"
						})).Tables[0];
						bool flag4 = dataTable.Rows.Count == 0;
						if (flag4)
						{
							MessageBox.Show(this, "导出失败!未找到该班级的课表");
							return;
						}
						int num = 0;
						int num2 = 0;
						int num3 = 0;
						int num4 = 0;
						DataTable dataTable2 = new ECB.PC.BLL.JC_TimetableConfig().GetLessonType((new YunEdu.BLL.JC_TermInfos().GetCurTerm(base.modelAreaUser.ColumnID) != null) ? new YunEdu.BLL.JC_TermInfos().GetCurTerm(base.modelAreaUser.ColumnID).ID : Guid.Empty, base.modelAreaUser.ColumnID, new Guid(this.Area_Class1.ClassId)).Tables[0];
						foreach (object obj in dataTable2.Rows)
						{
							DataRow dataRow = (DataRow)obj;
							int num5 = int.Parse(dataRow["Count"].ToString());
							string text2 = dataRow["LessonType"].ToString();
							string a = text2;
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
						int num6 = 9;
						HSSFCellStyle hssfcellStyle = (HSSFCellStyle)hssfworkbook.CreateCellStyle();
						hssfcellStyle.BorderBottom = NPOI.SS.UserModel.BorderStyle.THIN;
						hssfcellStyle.BorderLeft = NPOI.SS.UserModel.BorderStyle.THIN;
						hssfcellStyle.BorderRight = NPOI.SS.UserModel.BorderStyle.THIN;
						hssfcellStyle.BorderTop = NPOI.SS.UserModel.BorderStyle.THIN;
						hssfcellStyle.VerticalAlignment = VerticalAlignment.CENTER;
						hssfcellStyle.Alignment = HorizontalAlignment.CENTER;
						hssfcellStyle.WrapText = true;
						hssfcellStyle.DataFormat = dataFormat.GetFormat("@");
						HSSFFont hssffont = (HSSFFont)hssfworkbook.CreateFont();
						hssffont.FontHeight = 200.0;
						hssfcellStyle.SetFont(hssffont);
						HSSFSheet hssfsheet = (HSSFSheet)hssfworkbook.CreateSheet("Sheet1");
						hssfsheet.SetColumnWidth(0, 2560);
						hssfsheet.SetColumnWidth(1, 1280);
						for (int i = 2; i < num6; i++)
						{
							hssfsheet.SetColumnWidth(i, 6400);
						}
						HSSFRow hssfrow = (HSSFRow)hssfsheet.CreateRow(0);
						for (int j = 0; j < num6; j++)
						{
							HSSFCell hssfcell = (HSSFCell)hssfrow.CreateCell(j);
						}
						hssfrow.GetCell(0).SetCellValue(text);
						hssfrow.Height = 700;
						hssfsheet.AddMergedRegion(new CellRangeAddress(0, 0, 0, num6 - 1));
						HSSFCellStyle hssfcellStyle2 = (HSSFCellStyle)hssfworkbook.CreateCellStyle();
						hssfcellStyle2.VerticalAlignment = VerticalAlignment.CENTER;
						hssfcellStyle2.Alignment = HorizontalAlignment.CENTER;
						HSSFFont hssffont2 = (HSSFFont)hssfworkbook.CreateFont();
						hssffont2.FontHeight = 400.0;
						hssfcellStyle2.SetFont(hssffont2);
						hssfrow.GetCell(0).CellStyle = hssfcellStyle2;
						HSSFRow hssfrow2 = (HSSFRow)hssfsheet.CreateRow(1);
						hssfrow2.Height = 700;
						string[] array = new string[]
						{
							"",
							"",
							"星期一",
							"星期二",
							"星期三",
							"星期四",
							"星期五",
							"星期六",
							"星期日"
						};
						for (int k = 0; k < num6; k++)
						{
							HSSFCell hssfcell2 = (HSSFCell)hssfrow2.CreateCell(k);
							hssfcell2.SetCellValue(array[k]);
							hssfcell2.CellStyle = hssfcellStyle;
						}
						hssfsheet.AddMergedRegion(new CellRangeAddress(1, 1, 0, 1));
						int num7 = new ECB.PC.BLL.ecb_TimeTable().GetMaxNumber(string.Concat(new string[]
						{
							" ColumnId=",
							model2.SchoolId,
							" AND a.TermId = '",
							((new YunEdu.BLL.JC_TermInfos().GetCurTerm(Convert.ToInt32(model2.SchoolId)) != null) ? new YunEdu.BLL.JC_TermInfos().GetCurTerm(Convert.ToInt32(model2.SchoolId)).ID : Guid.Empty).ToString(),
							"'"
						}));
						bool flag5 = num7 < 8;
						if (flag5)
						{
							num7 = 8;
						}
						bool flag6 = num7 > 0;
						if (flag6)
						{
							for (int l = 1; l <= num7; l++)
							{
								HSSFRow hssfrow3 = (HSSFRow)hssfsheet.CreateRow(l + 1);
								hssfrow3.Height = 400;
								JC_Timetable_list.CreateCellCustom(hssfrow3, hssfcellStyle, num6);
								bool flag7 = num > 0;
								if (flag7)
								{
									bool flag8 = l == 1;
									if (flag8)
									{
										hssfrow3.GetCell(0).SetCellValue("早读");
										hssfsheet.AddMergedRegion(new CellRangeAddress(l + 1, l + num, 0, 0));
									}
								}
								bool flag9 = num2 > 0;
								if (flag9)
								{
									bool flag10 = l == num + 1;
									if (flag10)
									{
										hssfrow3.GetCell(0).SetCellValue("上午");
										hssfsheet.AddMergedRegion(new CellRangeAddress(l + 1, l + num2, 0, 0));
									}
								}
								bool flag11 = num3 > 0;
								if (flag11)
								{
									bool flag12 = l == num + num2 + 1;
									if (flag12)
									{
										hssfrow3.GetCell(0).SetCellValue("下午");
										hssfsheet.AddMergedRegion(new CellRangeAddress(l + 1, l + num3, 0, 0));
									}
								}
								bool flag13 = num4 > 0;
								if (flag13)
								{
									bool flag14 = l == num + num2 + num3 + 1;
									if (flag14)
									{
										hssfrow3.GetCell(0).SetCellValue("晚自习");
										hssfsheet.AddMergedRegion(new CellRangeAddress(l + 1, l + num4, 0, 0));
									}
								}
								for (int m = 1; m <= 7; m++)
								{
									hssfrow3.GetCell(1).SetCellValue((double)l);
									DataRow[] array2 = dataTable.Select(string.Concat(new string[]
									{
										"Weekday='",
										m.ToString(),
										"' AND Number='",
										l.ToString(),
										"'"
									}));
									bool flag15 = array2.Length != 0;
									if (flag15)
									{
										hssfrow3.GetCell(m + 1).SetCellValue(this.GetSubjectName(array2[0]["SubjectCode"].ToString()));
									}
									else
									{
										hssfrow3.GetCell(m + 1).SetCellValue("");
									}
								}
							}
						}
					}
				}
				MemoryStream memoryStream = new MemoryStream();
				hssfworkbook.Write(memoryStream);
				base.Response.AddHeader("Content-Disposition", "attachment;filename=" + base.Server.UrlEncode(text + ".xls"));
				base.Response.BinaryWrite(memoryStream.ToArray());
			}
		}

		// Token: 0x060003F4 RID: 1012 RVA: 0x000506D0 File Offset: 0x0004E8D0
		private static void CreateCellCustom(HSSFRow dr, HSSFCellStyle cellStyle, int num)
		{
			for (int i = 0; i < num; i++)
			{
				HSSFCell hssfcell = (HSSFCell)dr.CreateCell(i);
				hssfcell.SetCellType(CellType.STRING);
				hssfcell.CellStyle = cellStyle;
			}
		}

		// Token: 0x060003F5 RID: 1013 RVA: 0x00050710 File Offset: 0x0004E910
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
				bool flag2 = SubjectCode == "0";
				if (flag2)
				{
					result = "自习";
				}
				else
				{
					bool flag3 = SubjectCode == "AMStudy";
					if (flag3)
					{
						result = "早自习";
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
				}
			}
			return result;
		}

		// Token: 0x060003F6 RID: 1014 RVA: 0x00050804 File Offset: 0x0004EA04
		private string ValidImportData(DataTable data)
		{
			StringBuilder stringBuilder = new StringBuilder();
			YunEdu.Model.JC_TermInfos curTerm = new YunEdu.BLL.JC_TermInfos().GetCurTerm(base.modelAreaUser.ColumnID);
			DataTable dataTable = new YunEdu.BLL.Site_Dictionary().GetList("DictTypeId=28").Tables[0];
			bool flag = curTerm == null;
			if (flag)
			{
				stringBuilder.Append("<li>该学校当前不存在学期：请设置</li>");
			}
			else
			{
				bool flag2 = new YunEdu.BLL.JC_TimetableConfig().GetRecordCount(string.Concat(new string[]
				{
					"SchoolColumnID='",
					base.modelAreaUser.ColumnID.ToString(),
					"' AND TermID='",
					curTerm.ID.ToString(),
					"'"
				})) <= 0;
				if (flag2)
				{
					stringBuilder.Append("<li>该学校没有课表时间配置：请前往配置</li>");
				}
				else
				{
					DataTable dataTable2 = new YunEdu.BLL.JC_GradeInfos().GetList(0, string.Format("SchoolYear='{0}' and SchoolColumnId={1}", curTerm.SchoolYear, base.modelAreaUser.ColumnID), "OrderId").Tables[0];
					DataTable dataTable3 = new YunEdu.BLL.JC_ClassInfos().GetList(" SchoolId = '" + base.modelAreaUser.ColumnID.ToString() + "'", "*", "OrderId").Tables[0];
					DataTable dataTable4 = new ECB.PC.BLL.ecb_place().GetList(" ColumnId = '" + base.modelAreaUser.ColumnID.ToString() + "'").Tables[0];
					bool flag3 = data == null || data.Rows.Count <= 0;
					if (flag3)
					{
						stringBuilder.Append("<li>导入数据格式错误：导入数据为空！</li>");
					}
					else
					{
						bool flag4 = !data.Columns.Contains("年级");
						if (flag4)
						{
							stringBuilder.Append("<li>导入数据格式错误：未包含【年级】列</li>");
						}
						bool flag5 = !data.Columns.Contains("班级");
						if (flag5)
						{
							stringBuilder.Append("<li>导入数据格式错误：未包含【年级】列</li>");
						}
						bool flag6 = !data.Columns.Contains("星期一");
						if (flag6)
						{
							stringBuilder.Append("<li>导入数据格式错误：未包含【星期一】列</li>");
						}
						bool flag7 = !data.Columns.Contains("星期二");
						if (flag7)
						{
							stringBuilder.Append("<li>导入数据格式错误：未包含【星期二】列</li>");
						}
						bool flag8 = !data.Columns.Contains("星期三");
						if (flag8)
						{
							stringBuilder.Append("<li>导入数据格式错误：未包含【星期三】列</li>");
						}
						bool flag9 = !data.Columns.Contains("星期四");
						if (flag9)
						{
							stringBuilder.Append("<li>导入数据格式错误：未包含【星期四】列</li>");
						}
						bool flag10 = !data.Columns.Contains("星期五");
						if (flag10)
						{
							stringBuilder.Append("<li>导入数据格式错误：未包含【星期五】列</li>");
						}
						bool flag11 = !data.Columns.Contains("星期六");
						if (flag11)
						{
							stringBuilder.Append("<li>导入数据格式错误：未包含【星期六】列</li>");
						}
						bool flag12 = !data.Columns.Contains("星期日");
						if (flag12)
						{
							stringBuilder.Append("<li>导入数据格式错误：未包含【星期日】列</li>");
						}
						bool flag13 = !data.Columns.Contains("节次");
						if (flag13)
						{
							stringBuilder.Append("<li>导入数据格式错误：未包含【节次】列</li>");
						}
						else
						{
							int num = 2;
							foreach (object obj in data.Rows)
							{
								DataRow dataRow = (DataRow)obj;
								bool flag14 = string.IsNullOrEmpty(dataRow["年级"].ToString()) && string.IsNullOrEmpty(dataRow["班级"].ToString()) && string.IsNullOrEmpty(dataRow["节次"].ToString());
								if (!flag14)
								{
									int num2 = 0;
									Guid empty = Guid.Empty;
									DataRow[] array = dataTable2.Select("GradeName='" + dataRow["年级"].ToString() + "'");
									bool flag15 = dataRow["年级"] == null || dataRow["年级"].ToString() == "";
									if (flag15)
									{
										stringBuilder.Append("<li>导入数据格式错误：第" + num.ToString() + "行，列【年级】数据不正确！</li>");
									}
									else
									{
										bool flag16 = array.Length == 0;
										if (flag16)
										{
											stringBuilder.Append(string.Concat(new string[]
											{
												"<li>导入数据格式错误：第",
												num.ToString(),
												"行，列【年级】",
												dataRow["年级"].ToString(),
												"不存在！</li>"
											}));
										}
										else
										{
											bool flag17 = array.Length != 0;
											if (flag17)
											{
												empty = new Guid(array[0]["ID"].ToString());
											}
										}
									}
									Guid empty2 = Guid.Empty;
									DataTable dataTable5 = dataTable3;
									string[] array2 = new string[5];
									array2[0] = "ClassName='";
									array2[1] = dataRow["班级"].ToString();
									array2[2] = "' AND GradeId='";
									int num3 = 3;
									Guid guid = empty;
									array2[num3] = guid.ToString();
									array2[4] = "'";
									DataRow[] array3 = dataTable5.Select(string.Concat(array2));
									bool flag18 = dataRow["班级"] == null || dataRow["班级"].ToString() == "";
									if (flag18)
									{
										stringBuilder.Append("<li>导入数据格式错误：第" + num.ToString() + "行，列【班级】数据不正确！</li>");
									}
									else
									{
										bool flag19 = array3.Length == 0;
										if (flag19)
										{
											stringBuilder.Append(string.Concat(new string[]
											{
												"<li>导入数据格式错误：第",
												num.ToString(),
												"行，列【班级】",
												dataRow["班级"].ToString(),
												"不存在！</li>"
											}));
										}
										else
										{
											bool flag20 = array3.Length != 0;
											if (flag20)
											{
												empty2 = new Guid(array3[0]["ID"].ToString());
											}
										}
									}
									bool flag21 = dataRow["节次"] == null || dataRow["节次"].ToString() == "" || !int.TryParse(dataRow["节次"].ToString(), out num2);
									if (flag21)
									{
										stringBuilder.Append("<li>导入数据格式错误：第" + num.ToString() + "行，列【节次】数据不正确！</li>");
									}
									bool flag22 = dataRow["星期一"].ToString().Contains("|");
									if (flag22)
									{
										bool flag23 = !string.IsNullOrEmpty(dataRow["星期一"].ToString().Split(new char[]
										{
											'|'
										})[0]) && dataTable.Select("DictText='" + dataRow["星期一"].ToString().Split(new char[]
										{
											'|'
										})[0] + "'").Length == 0;
										if (flag23)
										{
											stringBuilder.Append(string.Concat(new string[]
											{
												"<li>导入数据格式错误：第",
												num.ToString(),
												"行，不存在科目【",
												dataRow["星期一"].ToString().Split(new char[]
												{
													'|'
												})[0],
												"】！</li>"
											}));
										}
										bool flag24 = !string.IsNullOrEmpty(dataRow["星期一"].ToString().Split(new char[]
										{
											'|'
										})[1]) && dataTable4.Select("Name='" + dataRow["星期一"].ToString().Split(new char[]
										{
											'|'
										})[1] + "'").Length == 0;
										if (flag24)
										{
											stringBuilder.Append(string.Concat(new string[]
											{
												"<li>导入数据格式错误：第",
												num.ToString(),
												"行，不存在场地【",
												dataRow["星期一"].ToString().Split(new char[]
												{
													'|'
												})[1],
												"】！</li>"
											}));
										}
									}
									else
									{
										bool flag25 = !string.IsNullOrEmpty(dataRow["星期一"].ToString()) && dataTable.Select("DictText='" + dataRow["星期一"].ToString() + "'").Length == 0;
										if (flag25)
										{
											stringBuilder.Append(string.Concat(new string[]
											{
												"<li>导入数据格式错误：第",
												num.ToString(),
												"行，不存在科目【",
												dataRow["星期一"].ToString(),
												"】！</li>"
											}));
										}
									}
									bool flag26 = dataRow["星期二"].ToString().Contains("|");
									if (flag26)
									{
										bool flag27 = !string.IsNullOrEmpty(dataRow["星期二"].ToString().Split(new char[]
										{
											'|'
										})[0]) && dataTable.Select("DictText='" + dataRow["星期二"].ToString().Split(new char[]
										{
											'|'
										})[0] + "'").Length == 0;
										if (flag27)
										{
											stringBuilder.Append(string.Concat(new string[]
											{
												"<li>导入数据格式错误：第",
												num.ToString(),
												"行，不存在科目【",
												dataRow["星期二"].ToString().Split(new char[]
												{
													'|'
												})[0],
												"】！</li>"
											}));
										}
										bool flag28 = !string.IsNullOrEmpty(dataRow["星期二"].ToString().Split(new char[]
										{
											'|'
										})[1]) && dataTable4.Select("Name='" + dataRow["星期二"].ToString().Split(new char[]
										{
											'|'
										})[1] + "'").Length == 0;
										if (flag28)
										{
											stringBuilder.Append(string.Concat(new string[]
											{
												"<li>导入数据格式错误：第",
												num.ToString(),
												"行，不存在场地【",
												dataRow["星期二"].ToString().Split(new char[]
												{
													'|'
												})[1],
												"】！</li>"
											}));
										}
									}
									else
									{
										bool flag29 = !string.IsNullOrEmpty(dataRow["星期二"].ToString()) && dataTable.Select("DictText='" + dataRow["星期二"].ToString() + "'").Length == 0;
										if (flag29)
										{
											stringBuilder.Append(string.Concat(new string[]
											{
												"<li>导入数据格式错误：第",
												num.ToString(),
												"行，不存在科目【",
												dataRow["星期二"].ToString(),
												"】！</li>"
											}));
										}
									}
									bool flag30 = dataRow["星期三"].ToString().Contains("|");
									if (flag30)
									{
										bool flag31 = !string.IsNullOrEmpty(dataRow["星期三"].ToString().Split(new char[]
										{
											'|'
										})[0]) && dataTable.Select("DictText='" + dataRow["星期三"].ToString().Split(new char[]
										{
											'|'
										})[0] + "'").Length == 0;
										if (flag31)
										{
											stringBuilder.Append(string.Concat(new string[]
											{
												"<li>导入数据格式错误：第",
												num.ToString(),
												"行，不存在科目【",
												dataRow["星期三"].ToString().Split(new char[]
												{
													'|'
												})[0],
												"】！</li>"
											}));
										}
										bool flag32 = !string.IsNullOrEmpty(dataRow["星期三"].ToString().Split(new char[]
										{
											'|'
										})[1]) && dataTable4.Select("Name='" + dataRow["星期三"].ToString().Split(new char[]
										{
											'|'
										})[1] + "'").Length == 0;
										if (flag32)
										{
											stringBuilder.Append(string.Concat(new string[]
											{
												"<li>导入数据格式错误：第",
												num.ToString(),
												"行，不存在场地【",
												dataRow["星期三"].ToString().Split(new char[]
												{
													'|'
												})[1],
												"】！</li>"
											}));
										}
									}
									else
									{
										bool flag33 = !string.IsNullOrEmpty(dataRow["星期三"].ToString()) && dataTable.Select("DictText='" + dataRow["星期三"].ToString() + "'").Length == 0;
										if (flag33)
										{
											stringBuilder.Append(string.Concat(new string[]
											{
												"<li>导入数据格式错误：第",
												num.ToString(),
												"行，不存在科目【",
												dataRow["星期三"].ToString(),
												"】！</li>"
											}));
										}
									}
									bool flag34 = dataRow["星期四"].ToString().Contains("|");
									if (flag34)
									{
										bool flag35 = !string.IsNullOrEmpty(dataRow["星期四"].ToString().Split(new char[]
										{
											'|'
										})[0]) && dataTable.Select("DictText='" + dataRow["星期四"].ToString().Split(new char[]
										{
											'|'
										})[0] + "'").Length == 0;
										if (flag35)
										{
											stringBuilder.Append(string.Concat(new string[]
											{
												"<li>导入数据格式错误：第",
												num.ToString(),
												"行，不存在科目【",
												dataRow["星期四"].ToString().Split(new char[]
												{
													'|'
												})[0],
												"】！</li>"
											}));
										}
										bool flag36 = !string.IsNullOrEmpty(dataRow["星期四"].ToString().Split(new char[]
										{
											'|'
										})[1]) && dataTable4.Select("Name='" + dataRow["星期四"].ToString().Split(new char[]
										{
											'|'
										})[1] + "'").Length == 0;
										if (flag36)
										{
											stringBuilder.Append(string.Concat(new string[]
											{
												"<li>导入数据格式错误：第",
												num.ToString(),
												"行，不存在场地【",
												dataRow["星期四"].ToString().Split(new char[]
												{
													'|'
												})[1],
												"】！</li>"
											}));
										}
									}
									else
									{
										bool flag37 = !string.IsNullOrEmpty(dataRow["星期四"].ToString()) && dataTable.Select("DictText='" + dataRow["星期四"].ToString() + "'").Length == 0;
										if (flag37)
										{
											stringBuilder.Append(string.Concat(new string[]
											{
												"<li>导入数据格式错误：第",
												num.ToString(),
												"行，不存在科目【",
												dataRow["星期四"].ToString(),
												"】！</li>"
											}));
										}
									}
									bool flag38 = dataRow["星期五"].ToString().Contains("|");
									if (flag38)
									{
										bool flag39 = !string.IsNullOrEmpty(dataRow["星期五"].ToString().Split(new char[]
										{
											'|'
										})[0]) && dataTable.Select("DictText='" + dataRow["星期五"].ToString().Split(new char[]
										{
											'|'
										})[0] + "'").Length == 0;
										if (flag39)
										{
											stringBuilder.Append(string.Concat(new string[]
											{
												"<li>导入数据格式错误：第",
												num.ToString(),
												"行，不存在科目【",
												dataRow["星期五"].ToString().Split(new char[]
												{
													'|'
												})[0],
												"】！</li>"
											}));
										}
										bool flag40 = !string.IsNullOrEmpty(dataRow["星期五"].ToString().Split(new char[]
										{
											'|'
										})[1]) && dataTable4.Select("Name='" + dataRow["星期五"].ToString().Split(new char[]
										{
											'|'
										})[1] + "'").Length == 0;
										if (flag40)
										{
											stringBuilder.Append(string.Concat(new string[]
											{
												"<li>导入数据格式错误：第",
												num.ToString(),
												"行，不存在场地【",
												dataRow["星期五"].ToString().Split(new char[]
												{
													'|'
												})[1],
												"】！</li>"
											}));
										}
									}
									else
									{
										bool flag41 = !string.IsNullOrEmpty(dataRow["星期五"].ToString()) && dataTable.Select("DictText='" + dataRow["星期五"].ToString() + "'").Length == 0;
										if (flag41)
										{
											stringBuilder.Append(string.Concat(new string[]
											{
												"<li>导入数据格式错误：第",
												num.ToString(),
												"行，不存在科目【",
												dataRow["星期五"].ToString(),
												"】！</li>"
											}));
										}
									}
									bool flag42 = dataRow["星期六"].ToString().Contains("|");
									if (flag42)
									{
										bool flag43 = !string.IsNullOrEmpty(dataRow["星期六"].ToString().Split(new char[]
										{
											'|'
										})[0]) && dataTable.Select("DictText='" + dataRow["星期六"].ToString().Split(new char[]
										{
											'|'
										})[0] + "'").Length == 0;
										if (flag43)
										{
											stringBuilder.Append(string.Concat(new string[]
											{
												"<li>导入数据格式错误：第",
												num.ToString(),
												"行，不存在科目【",
												dataRow["星期六"].ToString().Split(new char[]
												{
													'|'
												})[0],
												"】！</li>"
											}));
										}
										bool flag44 = !string.IsNullOrEmpty(dataRow["星期六"].ToString().Split(new char[]
										{
											'|'
										})[1]) && dataTable4.Select("Name='" + dataRow["星期六"].ToString().Split(new char[]
										{
											'|'
										})[1] + "'").Length == 0;
										if (flag44)
										{
											stringBuilder.Append(string.Concat(new string[]
											{
												"<li>导入数据格式错误：第",
												num.ToString(),
												"行，不存在场地【",
												dataRow["星期六"].ToString().Split(new char[]
												{
													'|'
												})[1],
												"】！</li>"
											}));
										}
									}
									else
									{
										bool flag45 = !string.IsNullOrEmpty(dataRow["星期六"].ToString()) && dataTable.Select("DictText='" + dataRow["星期六"].ToString() + "'").Length == 0;
										if (flag45)
										{
											stringBuilder.Append(string.Concat(new string[]
											{
												"<li>导入数据格式错误：第",
												num.ToString(),
												"行，不存在科目【",
												dataRow["星期六"].ToString(),
												"】！</li>"
											}));
										}
									}
									bool flag46 = dataRow["星期日"].ToString().Contains("|");
									if (flag46)
									{
										bool flag47 = !string.IsNullOrEmpty(dataRow["星期日"].ToString().Split(new char[]
										{
											'|'
										})[0]) && dataTable.Select("DictText='" + dataRow["星期日"].ToString().Split(new char[]
										{
											'|'
										})[0] + "'").Length == 0;
										if (flag47)
										{
											stringBuilder.Append(string.Concat(new string[]
											{
												"<li>导入数据格式错误：第",
												num.ToString(),
												"行，不存在科目【",
												dataRow["星期日"].ToString().Split(new char[]
												{
													'|'
												})[0],
												"】！</li>"
											}));
										}
										bool flag48 = !string.IsNullOrEmpty(dataRow["星期日"].ToString().Split(new char[]
										{
											'|'
										})[1]) && dataTable4.Select("Name='" + dataRow["星期日"].ToString().Split(new char[]
										{
											'|'
										})[1] + "'").Length == 0;
										if (flag48)
										{
											stringBuilder.Append(string.Concat(new string[]
											{
												"<li>导入数据格式错误：第",
												num.ToString(),
												"行，不存在场地【",
												dataRow["星期日"].ToString().Split(new char[]
												{
													'|'
												})[1],
												"】！</li>"
											}));
										}
									}
									else
									{
										bool flag49 = !string.IsNullOrEmpty(dataRow["星期日"].ToString()) && dataTable.Select("DictText='" + dataRow["星期日"].ToString() + "'").Length == 0;
										if (flag49)
										{
											stringBuilder.Append(string.Concat(new string[]
											{
												"<li>导入数据格式错误：第",
												num.ToString(),
												"行，不存在科目【",
												dataRow["星期日"].ToString(),
												"】！</li>"
											}));
										}
									}
									num++;
								}
							}
						}
					}
				}
			}
			return stringBuilder.ToString();
		}

		// Token: 0x040008B8 RID: 2232
		private ECB.PC.BLL.ecb_TimeTable bllTimetable = new ECB.PC.BLL.ecb_TimeTable();

		// Token: 0x040008B9 RID: 2233
		protected HtmlForm form1;

		// Token: 0x040008BA RID: 2234
		protected Panel pnlButtons;

		// Token: 0x040008BB RID: 2235
		protected Area_Class Area_Class1;

		// Token: 0x040008BC RID: 2236
		protected TextBox txtAreaName;

		// Token: 0x040008BD RID: 2237
		protected Button btnSearch;

		// Token: 0x040008BE RID: 2238
		protected Button btnDel;

		// Token: 0x040008BF RID: 2239
		protected Button btnAdd;

		// Token: 0x040008C0 RID: 2240
		protected Button btnExport;

		// Token: 0x040008C1 RID: 2241
		protected Panel pnlMb;

		// Token: 0x040008C2 RID: 2242
		protected Button btnDownload;

		// Token: 0x040008C3 RID: 2243
		protected FileUpload fupScore;

		// Token: 0x040008C4 RID: 2244
		protected Button btnImport;

		// Token: 0x040008C5 RID: 2245
		protected GridView gvData;

		// Token: 0x040008C6 RID: 2246
		protected AspNetPager AspNetPager1;

		// Token: 0x040008C7 RID: 2247
		protected Label lblMessage;
	}
}
