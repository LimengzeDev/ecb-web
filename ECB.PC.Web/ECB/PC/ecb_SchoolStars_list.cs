using System;
using System.Data;
using System.IO;
using System.Linq;
using System.Text;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using ECB.PC.BLL;
using ECB.PC.Model;
using Wuqi.Webdiyer;
using XYArea.Class;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Common;

namespace ECB.PC.Web.ECB.PC
{
	// Token: 0x0200005C RID: 92
	public class ecb_SchoolStars_list : AdminCommonJC
	{
		// Token: 0x06000258 RID: 600 RVA: 0x0002CCF8 File Offset: 0x0002AEF8
		protected void Page_Load(object sender, EventArgs e)
		{
			bool flag = !base.IsPostBack;
			if (flag)
			{
				this.Area_Class.DefaultColumnPath = base.modelAreaUser.ColumnPath;
				this.Area_Class.UserId = base.UserId;
				this.Area_Class.RoleLevel = base.RoleLevel;
				this.Area_Class.IsTermEnable = false;
				this.InitData();
				this.BindDDL(Guid.Empty);
			}
		}

		// Token: 0x06000259 RID: 601 RVA: 0x00007CA4 File Offset: 0x00005EA4
		protected override void OnLoadComplete(EventArgs e)
		{
			base.InitControlAuthority(this);
		}

		// Token: 0x0600025A RID: 602 RVA: 0x0002CD70 File Offset: 0x0002AF70
		public void BindDDL(Guid pId)
		{
			DataTable dt = this.bllSchoolStarsType.GetList(" ColumnId=" + this.Area_Class.CurrentColumnId.ToString() + " ORDER BY OrderId ").Tables[0];
			GetRecordByPageOrder.BindDropDownList(this.ddlStarsType, dt, "", "Name", "ID", "请选择校园之星类型", "");
		}

		// Token: 0x0600025B RID: 603 RVA: 0x0002CDE4 File Offset: 0x0002AFE4
		private void InitData()
		{
			bool flag = !base.RoleLevel.Contains(4.ToString());
			if (flag)
			{
				this.btnAdd.Visible = (this.pnlImportStudent.Visible = (this.btnDel.Visible = false));
			}
			this.GetWhere();
			base.CheckIsHistory(this.Area_Class.IsHistory);
			this.AspNetPager1.RecordCount = GetRecordByPageOrder.GetCount("ecb_SchoolStars a left JOIN dbo.JC_StudentInfos e ON a.ClassId=e.ClassID AND a.StudentId=e.ID", this._strWhere, null);
			DataSet list = GetRecordByPageOrder.GetList(" ecb_SchoolStars a left join ecb_SchoolStarsType b on a.TypeId=b.Id left join JC_ClassInfos d on a.ClassId=d.ID left JOIN dbo.JC_StudentInfos e ON a.ClassId=e.ClassID AND a.StudentId=e.ID", this.AspNetPager1.PageSize, this.AspNetPager1.CurrentPageIndex, "a.*,b.Name as TypeName,d.ClassName,e.StudentName", this._strWhere, " a.CreateTime DESC ", null);
			this.gvInfo.DataSource = list;
			this.gvInfo.DataBind();
		}

		// Token: 0x0600025C RID: 604 RVA: 0x0002CEBD File Offset: 0x0002B0BD
		protected void AspNetPager1_PageChanged(object sender, EventArgs e)
		{
			this.InitData();
		}

		// Token: 0x0600025D RID: 605 RVA: 0x0002CEC8 File Offset: 0x0002B0C8
		public string GetCName(string strUserId)
		{
			string result = string.Empty;
			bool flag = !string.IsNullOrEmpty(strUserId);
			if (flag)
			{
				Guid userId = new Guid(strUserId);
				result = this.bllUser.GetCName(userId);
			}
			return result;
		}

		// Token: 0x0600025E RID: 606 RVA: 0x0002CEBD File Offset: 0x0002B0BD
		protected void btnSearch_Click(object sender, EventArgs e)
		{
			this.InitData();
		}

		// Token: 0x0600025F RID: 607 RVA: 0x0002CF08 File Offset: 0x0002B108
		private void GetWhere()
		{
			this._strWhere += string.Format(" and  a.ColumnId={0}", this.Area_Class.CurrentColumnId);
			this._strWhere += string.Format(" and  a.TermId='{0}'", new JC_TermInfos().GetCurTerm(this.Area_Class.CurrentColumnId.Value).ID);
			bool flag = !string.IsNullOrEmpty(this.Area_Class.GradeId);
			if (flag)
			{
				this._strWhere += string.Format(" and  a.GradeId='{0}'", this.Area_Class.GradeId);
			}
			bool flag2 = !string.IsNullOrEmpty(this.Area_Class.ClassId);
			if (flag2)
			{
				this._strWhere += string.Format(" and  a.ClassId='{0}'", this.Area_Class.ClassId);
			}
			bool flag3 = !string.IsNullOrEmpty(this.ddlStarsType.SelectedValue);
			if (flag3)
			{
				this._strWhere += string.Format(" AND TypeId='{0}'", this.ddlStarsType.SelectedValue);
			}
			bool flag4 = !string.IsNullOrEmpty(this.txtKeywords.Text.Trim());
			if (flag4)
			{
				this._strWhere += string.Format(" and charindex('" + DataSecurity.FilteSQLStrAll(this.txtKeywords.Text.Trim()) + "',e.StudentName)>0", new object[0]);
			}
		}

		// Token: 0x06000260 RID: 608 RVA: 0x0002D0A0 File Offset: 0x0002B2A0
		protected void btnDel_Click(object sender, EventArgs e)
		{
			int num = 0;
			foreach (object obj in this.gvInfo.Rows)
			{
				GridViewRow gridViewRow = (GridViewRow)obj;
				CheckBox checkBox = (CheckBox)gridViewRow.FindControl("chkItem1");
				bool flag = checkBox != null;
				if (flag)
				{
					bool @checked = checkBox.Checked;
					if (@checked)
					{
						num++;
						bool flag2 = this.bllSchoolStars.GetRecordCount("ID='" + this.gvInfo.DataKeys[gridViewRow.RowIndex][0].ToString() + "'") != 0;
						if (flag2)
						{
							this.bllSchoolStars.Delete(new Guid(this.gvInfo.DataKeys[gridViewRow.RowIndex][0].ToString()));
						}
					}
				}
			}
			this.InitData();
		}

		// Token: 0x06000261 RID: 609 RVA: 0x0002D1B8 File Offset: 0x0002B3B8
		protected void gvInfo_RowDataBound(object sender, GridViewRowEventArgs e)
		{
			bool flag = e.Row.RowType == DataControlRowType.DataRow;
			if (flag)
			{
				DataRowView dataRowView = (DataRowView)e.Row.DataItem;
				HyperLink hyperLink = (HyperLink)e.Row.FindControl("btnEdit");
				string text = dataRowView["CreateUserId"].ToString();
				bool flag2 = dataRowView["CreateUserId"].ToString() != base.UserId;
				if (flag2)
				{
					hyperLink.Style.Add("display", "none");
				}
			}
		}

		// Token: 0x06000262 RID: 610 RVA: 0x0002D24C File Offset: 0x0002B44C
		protected void btnImport_Click(object sender, EventArgs e)
		{
			StringBuilder stringBuilder = new StringBuilder();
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
						MessageBox.ResponseScript(this, "showMessage('false','请选择Execl文件！',0)");
						return;
					}
					UpLoad upLoad = new UpLoad();
					UpLoad.UploadFileInfo uploadFileInfo = upLoad.UpLoadFileTemp(this.fuProfessor, base.modelAreaUser.ColumnPath, base.modelAreaUser.UserName, CodeTable.FileType.files);
					DataTable excelData = DataToExcel.GetExcelData(uploadFileInfo.AbsolutePath);
					stringBuilder.Append(this.ImportData(excelData));
					this.InitData();
				}
				else
				{
					MessageBox.ResponseScript(this, "showMessage('false','请选择Execl文件！',0)");
				}
			}
			catch (Exception ex)
			{
				stringBuilder.Append("<li>" + ex.ToString() + ex.StackTrace + "</li>");
			}
			this.lblMsg.Text = stringBuilder.ToString();
		}

		// Token: 0x06000263 RID: 611 RVA: 0x0002D398 File Offset: 0x0002B598
		public string ImportData(DataTable dt)
		{
			int num = 0;
			StringBuilder stringBuilder = new StringBuilder();
			Guid termId = new Guid(new JC_TermInfos().GetList("SchoolColumnId=" + base.modelAreaUser.ColumnID.ToString() + " and IsCurrentTerm=1").Tables[0].Rows[0]["ID"].ToString());
			try
			{
				for (int i = 0; i < dt.Rows.Count; i++)
				{
					int num2 = i + 2;
					Guid empty = Guid.Empty;
					Guid empty2 = Guid.Empty;
					Guid empty3 = Guid.Empty;
					Guid empty4 = Guid.Empty;
					string text = dt.Rows[i]["年级"].ToString();
					string text2 = dt.Rows[i]["班级"].ToString();
					string text3 = dt.Rows[i]["学籍号"].ToString();
					string text4 = dt.Rows[i]["学生姓名"].ToString();
					string text5 = dt.Rows[i]["表扬类型"].ToString();
					string text6 = dt.Rows[i]["详细介绍"].ToString();
					bool flag = string.IsNullOrEmpty(text3);
					if (flag)
					{
						stringBuilder.Append("<li>excel:第" + num2.ToString() + "行,学生编号不能为空！</li>");
					}
					else
					{
						bool flag2 = string.IsNullOrEmpty(text3);
						if (flag2)
						{
							stringBuilder.Append("<li>excel:第" + num2.ToString() + "行,学生姓名不能为空！</li>");
						}
						else
						{
							string text7 = string.Concat(new string[]
							{
								" StudentCode='",
								text3,
								"' and StudentName='",
								text4,
								"' and ColumnId=",
								base.modelAreaUser.ColumnID.ToString()
							});
							bool flag3 = !string.IsNullOrEmpty(text);
							if (flag3)
							{
								DataTable dataTable = new JC_GradeInfos().GetList(0, string.Format("SchoolYear='{0}' and SchoolColumnId={1}", new JC_TermInfos().GetList("SchoolColumnId=" + base.modelAreaUser.ColumnID.ToString() + " and IsCurrentTerm=1").Tables[0].Rows[0]["SchoolYear"].ToString(), base.modelAreaUser.ColumnID), "OrderId").Tables[0];
								bool flag4 = dataTable.Rows.Count > 0;
								if (flag4)
								{
									string str = text7;
									string str2 = " and GradeId='";
									object obj = dataTable.Rows[0]["Id"];
									text7 = str + str2 + ((obj != null) ? obj.ToString() : null) + "'";
								}
								bool flag5 = !string.IsNullOrEmpty(text2);
								if (flag5)
								{
									YunEdu.BLL.JC_ClassInfos jc_ClassInfos = new YunEdu.BLL.JC_ClassInfos();
									string[] array = new string[7];
									array[0] = "SchoolId=";
									array[1] = base.modelAreaUser.ColumnID.ToString();
									array[2] = " and ClassName='";
									array[3] = text2;
									array[4] = "' and GradeId='";
									int num3 = 5;
									object obj2 = dataTable.Rows[0]["Id"];
									array[num3] = ((obj2 != null) ? obj2.ToString() : null);
									array[6] = "' ";
									DataTable dataTable2 = jc_ClassInfos.GetList(string.Concat(array), "*", "OrderId").Tables[0];
									bool flag6 = dataTable2.Rows.Count > 0;
									if (flag6)
									{
										string str3 = text7;
										string str4 = " and ClassId='";
										object obj3 = dataTable2.Rows[0]["Id"];
										text7 = str3 + str4 + ((obj3 != null) ? obj3.ToString() : null) + "'";
									}
								}
							}
							DataTable dataTable3 = new JC_StudentInfos().GetList(text7).Tables[0];
							bool flag7 = dataTable3.Rows.Count > 0;
							if (flag7)
							{
								empty2 = new Guid(dataTable3.Rows[0]["ID"].ToString());
								empty3 = new Guid(dataTable3.Rows[0]["GradeId"].ToString());
								empty4 = new Guid(dataTable3.Rows[0]["ClassId"].ToString());
								bool flag8 = string.IsNullOrEmpty(text5);
								if (flag8)
								{
									stringBuilder.Append("<li>excel:第" + num2.ToString() + "行,表扬类型不能为空！</li>");
								}
								else
								{
									bool flag9 = this.bllSchoolStarsType.ExistsbyBname(base.modelAreaUser.ColumnID, text5, Guid.Empty);
									if (flag9)
									{
										DataTable dataTable4 = this.bllSchoolStarsType.GetList(string.Concat(new string[]
										{
											"ColumnId=",
											base.modelAreaUser.ColumnID.ToString(),
											" and Name='",
											text5,
											"'"
										})).Tables[0];
										bool flag10 = this.bllSchoolStars.ExistsbyType(base.modelAreaUser.ColumnID, termId, new Guid(dataTable4.Rows[0]["Id"].ToString()), Guid.Empty);
										if (flag10)
										{
											stringBuilder.Append(string.Concat(new string[]
											{
												"<li>excel:第",
												num2.ToString(),
												"行,",
												text5,
												"已指定人员，请重新指定！</li>"
											}));
										}
										else
										{
											empty = new Guid(dataTable4.Rows[0]["Id"].ToString());
											bool flag11 = string.IsNullOrEmpty(text6);
											if (flag11)
											{
												stringBuilder.Append("<li>excel:第" + num2.ToString() + "行,详细介绍不能为空！</li>");
											}
											else
											{
												ECB.PC.Model.ecb_SchoolStars ecb_SchoolStars = new ECB.PC.Model.ecb_SchoolStars();
												ecb_SchoolStars.ColumnId = base.modelAreaUser.ColumnID;
												ecb_SchoolStars.ColumnPath = base.modelAreaUser.ColumnPath;
												ecb_SchoolStars.GradeId = empty3;
												ecb_SchoolStars.ClassId = empty4;
												ecb_SchoolStars.StudentId = empty2;
												ecb_SchoolStars.TypeId = empty;
												ecb_SchoolStars.PraiseDesc = text6;
												ecb_SchoolStars.CreateUserId = new Guid(base.UserId);
												ecb_SchoolStars.CreateTime = DateTime.Now;
												ecb_SchoolStars.TermId = new Guid(new JC_TermInfos().GetList("SchoolColumnId=" + base.modelAreaUser.ColumnID.ToString() + " and IsCurrentTerm=1").Tables[0].Rows[0]["ID"].ToString());
												bool flag12 = this.bllSchoolStars.Add(ecb_SchoolStars);
												if (flag12)
												{
													num++;
												}
											}
										}
									}
									else
									{
										stringBuilder.Append("<li>excel:第" + num2.ToString() + "行,表扬类型不存在！</li>");
									}
								}
							}
							else
							{
								stringBuilder.Append(string.Concat(new string[]
								{
									"<li>excel:第",
									num2.ToString(),
									"行,",
									text,
									text2,
									"学生-",
									text4,
									"不存在！</li>"
								}));
							}
						}
					}
				}
			}
			catch (Exception ex)
			{
				stringBuilder.Append(ex.Message + ex.StackTrace);
			}
			stringBuilder.Append("<li>成功导入校园之星" + num.ToString() + "条</li>");
			return stringBuilder.ToString();
		}

		// Token: 0x04000501 RID: 1281
		private string _strWhere = "1=1 ";

		// Token: 0x04000502 RID: 1282
		private ECB.PC.BLL.ecb_SchoolStarsType bllSchoolStarsType = new ECB.PC.BLL.ecb_SchoolStarsType();

		// Token: 0x04000503 RID: 1283
		private ECB.PC.BLL.ecb_SchoolStars bllSchoolStars = new ECB.PC.BLL.ecb_SchoolStars();

		// Token: 0x04000504 RID: 1284
		private aspnet_Users bllUser = new aspnet_Users();

		// Token: 0x04000505 RID: 1285
		protected HtmlForm form1;

		// Token: 0x04000506 RID: 1286
		protected Panel pnlButtons;

		// Token: 0x04000507 RID: 1287
		protected Area_Class Area_Class;

		// Token: 0x04000508 RID: 1288
		protected HiddenField hidClassId;

		// Token: 0x04000509 RID: 1289
		protected DropDownList ddlStarsType;

		// Token: 0x0400050A RID: 1290
		protected TextBox txtKeywords;

		// Token: 0x0400050B RID: 1291
		protected Button btnSearch;

		// Token: 0x0400050C RID: 1292
		protected HiddenField hidSubjectId;

		// Token: 0x0400050D RID: 1293
		protected Button btnDel;

		// Token: 0x0400050E RID: 1294
		protected Button btnAdd;

		// Token: 0x0400050F RID: 1295
		protected Panel pnlImportStudent;

		// Token: 0x04000510 RID: 1296
		protected FileUpload fuProfessor;

		// Token: 0x04000511 RID: 1297
		protected Button btnImport;

		// Token: 0x04000512 RID: 1298
		protected GridView gvInfo;

		// Token: 0x04000513 RID: 1299
		protected Panel pnlPage;

		// Token: 0x04000514 RID: 1300
		protected AspNetPager AspNetPager1;

		// Token: 0x04000515 RID: 1301
		protected Label lblMsg;
	}
}
