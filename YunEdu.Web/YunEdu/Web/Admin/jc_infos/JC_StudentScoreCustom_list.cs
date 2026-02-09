using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Text;
using System.Web.Security;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using Newtonsoft.Json;
using Wuqi.Webdiyer;
using XYArea.Grade;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Common;
using YunEdu.Model;
using YunEdu.Web.Admin.sms;

namespace YunEdu.Web.Admin.jc_infos
{
	// Token: 0x02000067 RID: 103
	public class JC_StudentScoreCustom_list : AdminCommonJC
	{
		// Token: 0x06000272 RID: 626 RVA: 0x0002D6D0 File Offset: 0x0002B8D0
		protected void Page_Load(object sender, EventArgs e)
		{
			this.Area_Grade1.DefaultColumnPath = base.modelAreaUser.ColumnPath;
			this.Area_Grade1.UserId = base.UserId;
			this.Area_Grade1.RoleLevel = base.RoleLevel;
			this.Area_Grade1.UserName = base.UserName;
			if (!base.IsPostBack)
			{
				base.PreRenderComplete += this.Page_Render;
			}
		}

		// Token: 0x06000273 RID: 627 RVA: 0x0002D740 File Offset: 0x0002B940
		protected void Page_Render(object sender, EventArgs e)
		{
			this.OnLoadComplete(e);
		}

		// Token: 0x06000274 RID: 628 RVA: 0x0002D74C File Offset: 0x0002B94C
		protected override void OnLoadComplete(EventArgs e)
		{
			base.InitControlAuthority(this);
			this.gvTests.Columns[0].Visible = this.btnDel.Visible;
			if (base.modelAreaUser.ColumnDepth > 3)
			{
				this.gvTests.Columns[1].Visible = false;
			}
			if (this.gvTests.Rows.Count == 0)
			{
				this.btnDel.Visible = false;
			}
			this.btnFileImport.Visible = (this.btnImport.Visible = (this.fupScore.Visible = this.btnAdd.Visible));
		}

		// Token: 0x06000275 RID: 629 RVA: 0x0002D7F8 File Offset: 0x0002B9F8
		private StringBuilder GetWhere()
		{
			base.CheckIsHistory(this.Area_Grade1.IsHistory);
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.AppendFormat("(CHARINDEX('{0}|',SchoolColumnPath)>0 OR SchoolColumnID={1}) ", this.Area_Grade1.CurrentColumnPath, this.Area_Grade1.CurrentColumnId);
			if (!string.IsNullOrEmpty(this.Area_Grade1.GradeId))
			{
				stringBuilder.AppendFormat(" and GradeID='{0}'", this.Area_Grade1.GradeId);
			}
			if (!string.IsNullOrEmpty(this.txtKeywords.Text.Trim()))
			{
				stringBuilder.AppendFormat(" and TestName like'%{0}%'", DataSecurity.FilteSQLStrAll(this.txtKeywords.Text.Trim()));
			}
			if (base.modelAreaUser.ColumnDepth > 3 && !base.RoleLevel.Contains(4.ToString()))
			{
				stringBuilder.AppendFormat(" and (CreatorUserId='{0}'or LastEditByUserId='{0}')", base.UserId);
			}
			return stringBuilder;
		}

		// Token: 0x06000276 RID: 630 RVA: 0x0002D8DC File Offset: 0x0002BADC
		private void Bind()
		{
			string strWhere = this.GetWhere().ToString();
			this.AspNetPager1.RecordCount = this.bllStudentScoreCustom.GetRecordCount(strWhere);
			this.gvTests.DataSource = this.bllStudentScoreCustom.GetListByPage(strWhere, "", this.AspNetPager1.PageSize * this.AspNetPager1.CurrentPageIndex - this.AspNetPager1.PageSize + 1, this.AspNetPager1.PageSize * this.AspNetPager1.CurrentPageIndex);
			this.gvTests.DataBind();
		}

		// Token: 0x06000277 RID: 631 RVA: 0x0002D970 File Offset: 0x0002BB70
		protected void btnSearch_Click(object sender, EventArgs e)
		{
			if (this.Area_Grade1.CurrentLevel < 4)
			{
				MessageBox.Show(this, "请选择学校！");
				return;
			}
			this.Bind();
		}

		// Token: 0x06000278 RID: 632 RVA: 0x0002D9B4 File Offset: 0x0002BBB4
		protected void AspNetPager1_PageChanged(object sender, EventArgs e)
		{
			if (this.Area_Grade1.CurrentLevel < 4)
			{
				MessageBox.Show(this, "请选择学校！");
				return;
			}
			this.Bind();
		}

		// Token: 0x06000279 RID: 633 RVA: 0x0002D9F8 File Offset: 0x0002BBF8
		public string GetSchoolName(string ColumnID)
		{
			string result = string.Empty;
			int columnID = 0;
			if (!string.IsNullOrEmpty(ColumnID) && int.TryParse(ColumnID, out columnID))
			{
				YunEdu.Model.BM_Areas model = new YunEdu.BLL.BM_Areas().GetModel(columnID);
				if (model != null)
				{
					result = model.AreaName;
				}
			}
			return result;
		}

		// Token: 0x0600027A RID: 634 RVA: 0x0002DA38 File Offset: 0x0002BC38
		public string GetGradeName(string GradeID)
		{
			string result = string.Empty;
			Guid id = default(Guid);
			if (!string.IsNullOrEmpty(GradeID) && Guid.TryParse(GradeID, out id))
			{
				YunEdu.Model.JC_GradeInfos model = new YunEdu.BLL.JC_GradeInfos().GetModel(id);
				if (model != null)
				{
					result = model.GradeName;
				}
			}
			return result;
		}

		// Token: 0x0600027B RID: 635 RVA: 0x0002DA7C File Offset: 0x0002BC7C
		public string GetRoleUserName(string userId)
		{
			string text = string.Empty;
			if (!string.IsNullOrEmpty(userId))
			{
				text = new YunEdu.BLL.aspnet_Users().GetCName(new Guid(userId));
				MembershipUser user = Membership.GetUser(new Guid(userId));
				if (user != null)
				{
					text += string.Format("【{0}】", new YunEdu.BLL.aspnet_Roles().GetRoleDesciption(AdminCommonJC.ApplicationId, new Guid(userId)));
				}
			}
			return text;
		}

		// Token: 0x0600027C RID: 636 RVA: 0x0002DAE4 File Offset: 0x0002BCE4
		protected void btnDel_Click(object sender, EventArgs e)
		{
			int num = 0;
			foreach (object obj in this.gvTests.Rows)
			{
				GridViewRow gridViewRow = (GridViewRow)obj;
				CheckBox checkBox = (CheckBox)gridViewRow.FindControl("chkItem1");
				if (checkBox != null && checkBox.Checked)
				{
					this.modelStudentScoreCustom = this.bllStudentScoreCustom.GetModel(new Guid(this.gvTests.DataKeys[gridViewRow.RowIndex][0].ToString()));
					if (this.modelStudentScoreCustom != null && new YunEdu.BLL.JC_StudentScoreCustom().Delete(this.modelStudentScoreCustom.ID))
					{
						num++;
					}
				}
			}
			this.Bind();
			this.lblMessage.Text = "<li>成功删除" + num + "条考试</li>";
		}

		// Token: 0x0600027D RID: 637 RVA: 0x0002DBE4 File Offset: 0x0002BDE4
		protected void btnImport_Click(object sender, EventArgs e)
		{
			try
			{
				if (this.fupScore.PostedFile != null && this.fupScore.PostedFile.FileName.Length > 0)
				{
					if (base.Request.Cookies["UserName"] == null)
					{
						MessageBox.Show(this, "登录超时请重新！");
					}
					else if (this.Area_Grade1.CurrentLevel < 4)
					{
						MessageBox.Show(this, "请选择学校！");
					}
					else if (!this.fupScore.HasFile)
					{
						MessageBox.Show(this, "你没有选择导入的Excel文件！");
					}
					else if (Path.GetExtension(this.fupScore.PostedFile.FileName) != ".xls")
					{
						MessageBox.Show(this, "请选择Excel文件!");
					}
					else
					{
						UpLoad upLoad = new UpLoad();
						UpLoad.UploadFileInfo uploadFileInfo = upLoad.UpLoadFileTemp(this.fupScore, base.modelAreaUser.ColumnPath, base.UserName, CodeTable.FileType.files);
						DataTable excelData = DataToExcel.GetExcelData(base.Server.MapPath(uploadFileInfo.RelativePath));
						this.ImportStudentScoreCustom(excelData);
					}
				}
				else
				{
					MessageBox.Show(this, "请选择Excel文件!");
				}
			}
			catch (Exception)
			{
				this.lblMessage.Text = "<li>文件内容格式不正确！或者请检查导入的Excel是否2003版本</li>";
			}
		}

		// Token: 0x0600027E RID: 638 RVA: 0x0002DD44 File Offset: 0x0002BF44
		private void ImportStudentScoreCustom(DataTable dt)
		{
			YunEdu.BLL.JC_ClassInfos jc_ClassInfos = new YunEdu.BLL.JC_ClassInfos();
			StringBuilder stringBuilder = new StringBuilder();
			if (dt.Columns.Contains("班级") && dt.Columns.Contains("姓名"))
			{
				string text = string.Empty;
				foreach (object obj in this.gvTests.Rows)
				{
					GridViewRow gridViewRow = (GridViewRow)obj;
					CheckBox checkBox = (CheckBox)gridViewRow.FindControl("chkItem1");
					if (checkBox != null && checkBox.Checked)
					{
						this.modelStudentScoreCustom = this.bllStudentScoreCustom.GetModel(new Guid(this.gvTests.DataKeys[gridViewRow.RowIndex][0].ToString()));
						break;
					}
				}
				if (this.modelStudentScoreCustom != null)
				{
					text = this.GetGradeName(this.modelStudentScoreCustom.GradeID.ToString());
					Dictionary<string, string> dictionary = new Dictionary<string, string>();
					DataTable dataTable = dt.DefaultView.ToTable(true, new string[]
					{
						"班级"
					});
					for (int i = 0; i < dataTable.Rows.Count; i++)
					{
						DataTable dataTable2 = jc_ClassInfos.GetList(string.Concat(new object[]
						{
							"ClassName='",
							dataTable.Rows[i]["班级"],
							"' and GradeId='",
							this.modelStudentScoreCustom.GradeID,
							"'"
						}), "*", "OrderId").Tables[0];
						if (dataTable2.Rows.Count > 0)
						{
							dictionary.Add(dataTable2.Rows[0]["ClassName"].ToString(), dataTable2.Rows[0]["ID"].ToString());
						}
						else
						{
							stringBuilder.AppendLine(string.Concat(new object[]
							{
								"<li>",
								text,
								"考试[",
								this.modelStudentScoreCustom.TestName,
								"]不存在班级[",
								dataTable.Rows[i]["班级"],
								"]！</li>"
							}));
						}
					}
					StringBuilder stringBuilder2 = new StringBuilder();
					dt.Columns.Add("ClassID", typeof(string));
					dt.Columns.Add("UserID", typeof(string));
					dt.Columns.Add("rowid", typeof(string));
					dt.Columns.Add("content", typeof(string));
					this.dtStudentScoreCustom = dt.Clone();
					for (int j = 0; j < dt.Rows.Count; j++)
					{
						if (dictionary.ContainsKey(dt.Rows[j]["班级"].ToString()))
						{
							dt.Rows[j]["ClassID"] = dictionary[dt.Rows[j]["班级"].ToString()];
							DataTable dataTable3 = new YunEdu.BLL.JC_StudentInfos().GetList(string.Concat(new object[]
							{
								"StudentName='",
								dt.Rows[j]["姓名"],
								"'and ClassID='",
								dictionary[dt.Rows[j]["班级"].ToString()],
								"'and ColumnId=",
								this.modelStudentScoreCustom.SchoolColumnID
							})).Tables[0];
							if (dataTable3.Rows.Count == 1)
							{
								dt.Rows[j]["UserID"] = dataTable3.Rows[0]["ID"];
								dt.Rows[j]["rowid"] = this.dtStudentScoreCustom.Rows.Count + 1;
								this.dtStudentScoreCustom.Rows.Add(dt.Rows[j].ItemArray);
							}
							else if (dataTable3.Rows.Count > 1)
							{
								StringBuilder stringBuilder3 = new StringBuilder();
								foreach (object obj2 in dt.Columns)
								{
									DataColumn dataColumn = (DataColumn)obj2;
									if (dataColumn.ColumnName != "UserID" && dataColumn.ColumnName != "ClassID" && dataColumn.ColumnName != "rowid" && dataColumn.ColumnName != "content" && dataColumn.ColumnName != "班级" && dataColumn.ColumnName != "姓名")
									{
										stringBuilder3.Append(string.Concat(new object[]
										{
											dataColumn.ColumnName,
											":",
											dt.Rows[j][dataColumn.ColumnName],
											";"
										}));
									}
								}
								dt.Rows[j]["content"] = stringBuilder3.ToString();
								dt.Rows[j]["rowid"] = this.dtStudentScoreCustom.Rows.Count + 1;
								this.dtStudentScoreCustom.Rows.Add(dt.Rows[j].ItemArray);
							}
							else
							{
								stringBuilder2.AppendLine(string.Concat(new object[]
								{
									"<li>Excel第",
									j + 2,
									"行【",
									dt.Rows[j]["班级"],
									"】[",
									dt.Rows[j]["姓名"],
									"]、</li>"
								}));
							}
						}
					}
					this.ImportSaveDate();
					if (!string.IsNullOrEmpty(stringBuilder2.ToString()))
					{
						stringBuilder.AppendLine("<br/><li>未找到学生：</li>");
						stringBuilder.AppendLine(stringBuilder2.ToString());
					}
				}
				else
				{
					stringBuilder.AppendLine("你所选中的考试已不存在，请重新查询选择导入！");
				}
			}
			else
			{
				stringBuilder.AppendLine("请确保列名存在[班级]、[姓名]");
			}
			this.lblMessage.Text = stringBuilder.ToString();
		}

		// Token: 0x0600027F RID: 639 RVA: 0x0002E488 File Offset: 0x0002C688
		private void ImportSaveDate()
		{
			if (this.dtStudentScoreCustom.Rows.Count > 0)
			{
				this.dtStudentScoreCustom.PrimaryKey = new DataColumn[]
				{
					this.dtStudentScoreCustom.Columns["rowid"]
				};
				this.dtStudentScoreCustom.DefaultView.RowFilter = "UserID is null";
				if (this.dtStudentScoreCustom.DefaultView.Count > 0)
				{
					this.Session["_dataContent"] = this.dtStudentScoreCustom;
					this.Session["_modelStudentScoreCustom"] = this.modelStudentScoreCustom;
					this.gvRepeat.DataSource = this.dtStudentScoreCustom.DefaultView.ToTable();
					this.gvRepeat.DataKeyNames = new string[]
					{
						"rowid",
						"ClassID",
						"姓名"
					};
					this.gvRepeat.DataBind();
					this.pnlButtons.Visible = (this.pnlAdminTop.Visible = (this.gvTests.Visible = (this.lblMessage.Visible = false)));
					this.tname_repeat.Visible = true;
					return;
				}
				this.dtStudentScoreCustom.PrimaryKey = null;
				this.dtStudentScoreCustom.Columns.Remove("rowid");
				this.dtStudentScoreCustom.Columns.Remove("班级");
				this.dtStudentScoreCustom.Columns.Remove("姓名");
				this.dtStudentScoreCustom.Columns.Remove("ClassID");
				this.dtStudentScoreCustom.Columns.Remove("content");
				this.modelStudentScoreCustom.LastEditByUserId = new Guid(base.UserId);
				this.modelStudentScoreCustom.LastEditDate = new DateTime?(DateTime.Now);
				this.modelStudentScoreCustom.TestScore = JsonConvert.SerializeObject(this.dtStudentScoreCustom);
				if (this.bllStudentScoreCustom.Update(this.modelStudentScoreCustom))
				{
					MessageBox.Show(this, "成功导入 " + this.dtStudentScoreCustom.Rows.Count + "条");
					base.ClientScript.RegisterClientScriptBlock(base.GetType(), "loading", "<script>$('#divLoading').hide();</script>");
				}
			}
		}

		// Token: 0x06000280 RID: 640 RVA: 0x0002E6D4 File Offset: 0x0002C8D4
		protected void btnConfirm_Click(object sender, EventArgs e)
		{
			bool flag = true;
			int num = 0;
			foreach (object obj in this.gvRepeat.Rows)
			{
				GridViewRow gridViewRow = (GridViewRow)obj;
				num++;
				DropDownList dropDownList = gridViewRow.FindControl("ddlRepeatStudent") as DropDownList;
				if (string.IsNullOrEmpty(dropDownList.SelectedValue))
				{
					flag = false;
					MessageBox.Show(this, "提交失败！第" + num + "行 请选择学生学号。");
					break;
				}
				this.modelStudentScoreCustom = (this.Session["_modelStudentScoreCustom"] as YunEdu.Model.JC_StudentScoreCustom);
				this.dtStudentScoreCustom = (this.Session["_dataContent"] as DataTable);
				DataRow dataRow = this.dtStudentScoreCustom.Rows.Find(this.gvRepeat.DataKeys[gridViewRow.RowIndex]["rowid"]);
				dataRow.BeginEdit();
				dataRow["UserID"] = dropDownList.SelectedValue;
				dataRow.EndEdit();
			}
			if (flag)
			{
				this.dtStudentScoreCustom.PrimaryKey = null;
				this.dtStudentScoreCustom.Columns.Remove("rowid");
				this.dtStudentScoreCustom.Columns.Remove("班级");
				this.dtStudentScoreCustom.Columns.Remove("姓名");
				this.dtStudentScoreCustom.Columns.Remove("ClassID");
				this.dtStudentScoreCustom.Columns.Remove("content");
				this.modelStudentScoreCustom.LastEditByUserId = new Guid(base.UserId);
				this.modelStudentScoreCustom.LastEditDate = new DateTime?(DateTime.Now);
				this.modelStudentScoreCustom.TestScore = JsonConvert.SerializeObject(this.dtStudentScoreCustom);
				if (this.bllStudentScoreCustom.Update(this.modelStudentScoreCustom))
				{
					this.Session["_modelStudentScoreCustom"] = (this.Session["_dataContent"] = null);
					this.tname_repeat.Visible = false;
					this.pnlButtons.Visible = (this.pnlAdminTop.Visible = (this.gvTests.Visible = (this.lblMessage.Visible = true)));
					MessageBox.Show(this, "成功导入 " + this.dtStudentScoreCustom.Rows.Count + "条");
					base.ClientScript.RegisterClientScriptBlock(base.GetType(), "loading", "<script>$('#divLoading').hide();</script>");
					return;
				}
				MessageBox.Show(this, "提交出现异常！");
			}
		}

		// Token: 0x06000281 RID: 641 RVA: 0x0002E99C File Offset: 0x0002CB9C
		protected void gvRepeat_RowDataBound(object sender, GridViewRowEventArgs e)
		{
			if (e.Row.RowType == DataControlRowType.DataRow)
			{
				DropDownList dropDownList = e.Row.FindControl("ddlRepeatStudent") as DropDownList;
				if (dropDownList != null)
				{
					dropDownList.Items.Insert(0, new ListItem("===请选择===", ""));
					DataRowView dataRowView = (DataRowView)e.Row.DataItem;
					DataSet list = new YunEdu.BLL.JC_StudentInfos().GetList(string.Concat(new object[]
					{
						"ClassID='",
						dataRowView["ClassID"],
						"'and StudentName='",
						dataRowView["姓名"],
						"'"
					}));
					for (int i = 0; i < list.Tables[0].Rows.Count; i++)
					{
						string arg = string.Empty;
						DataSet list2 = new YunEdu.BLL.Site_Dictionary().GetList("DictTypeId=27 and DictValue='" + list.Tables[0].Rows[i]["Sex"] + "'");
						if (list2.Tables[0].Rows.Count > 0)
						{
							arg = list2.Tables[0].Rows[0]["DictText"].ToString();
						}
						dropDownList.Items.Add(new ListItem(list.Tables[0].Rows[i]["UserName"] + "|" + arg, list.Tables[0].Rows[i]["ID"].ToString()));
					}
				}
			}
		}

		// Token: 0x06000282 RID: 642 RVA: 0x0002EB68 File Offset: 0x0002CD68
		protected void btnDxPush_Click(object sender, EventArgs e)
		{
			foreach (object obj in this.gvTests.Rows)
			{
				GridViewRow gridViewRow = (GridViewRow)obj;
				CheckBox checkBox = (CheckBox)gridViewRow.FindControl("chkItem1");
				if (checkBox != null && checkBox.Checked)
				{
					this.modelStudentScoreCustom = this.bllStudentScoreCustom.GetModel(new Guid(this.gvTests.DataKeys[gridViewRow.RowIndex][0].ToString()));
					break;
				}
			}
			if (this.modelStudentScoreCustom != null)
			{
				DataTable dataTable = JsonConvert.DeserializeObject<DataTable>(this.modelStudentScoreCustom.TestScore);
				if (dataTable.Rows.Count > 0)
				{
					DataTable dataTable2 = new DataTable();
					dataTable2.Columns.Add("Name", typeof(string));
					dataTable2.Columns.Add("UserId", typeof(string));
					dataTable2.Columns.Add("Phone", typeof(string));
					dataTable2.Columns.Add("Content", typeof(string));
					for (int i = 0; i < dataTable.Rows.Count; i++)
					{
						StringBuilder stringBuilder = new StringBuilder();
						foreach (object obj2 in dataTable.Columns)
						{
							DataColumn dataColumn = (DataColumn)obj2;
							if (dataColumn.ColumnName != "UserID")
							{
								stringBuilder.Append(string.Concat(new object[]
								{
									dataColumn.ColumnName,
									":",
									dataTable.Rows[i][dataColumn.ColumnName],
									";"
								}));
							}
						}
						YunEdu.Model.JC_StudentInfos model = new YunEdu.BLL.JC_StudentInfos().GetModel(new Guid(dataTable.Rows[i]["UserID"].ToString()));
						if (model != null && !string.IsNullOrEmpty(model.TelPhone))
						{
							DataRow dataRow = dataTable2.NewRow();
							dataRow["Name"] = model.StudentName;
							dataRow["UserId"] = model.ID.ToString();
							dataRow["Phone"] = model.TelPhone;
							dataRow["Content"] = string.Concat(new string[]
							{
								"尊敬的",
								model.StudentName,
								"，您在",
								this.modelStudentScoreCustom.TestName,
								"中成绩如下：",
								stringBuilder.ToString()
							});
							dataTable2.Rows.Add(dataRow);
						}
						DataSet list = new YunEdu.BLL.JC_FamilyInfos().GetList(" UserId IS NOT NULL AND UserName !='' AND StudentId='" + dataTable.Rows[i]["UserID"] + "'");
						new YunEdu.BLL.JC_StudentInfos().GetModel(new Guid(dataTable.Rows[i]["UserID"].ToString()));
						if (list.Tables[0].Rows.Count > 0)
						{
							DataRow dataRow2 = dataTable2.NewRow();
							dataRow2["Name"] = list.Tables[0].Rows[0]["Name"].ToString();
							dataRow2["UserId"] = list.Tables[0].Rows[0]["UserId"].ToString();
							dataRow2["Phone"] = list.Tables[0].Rows[0]["TelPhone"].ToString();
							dataRow2["Content"] = string.Concat(new object[]
							{
								"尊敬的",
								list.Tables[0].Rows[0]["Name"],
								"，您的孩子",
								model.StudentName,
								"在",
								this.modelStudentScoreCustom.TestName,
								"中成绩如下：",
								stringBuilder.ToString()
							});
							dataTable2.Rows.Add(dataRow2);
						}
					}
					string text = sms_send.PrepareSend(CodeTable.PaymentModule.Score, "考试成绩", base.modelAreaUser, base.UserId, dataTable2, false, false);
					base.ClientScript.RegisterClientScriptBlock(base.GetType(), "loading", string.Concat(new string[]
					{
						"<script>viewSmsSend('",
						base.Request.QueryString["MenuId"],
						"','",
						text,
						"');</script>"
					}));
					return;
				}
				MessageBox.Show(this, "推送成败！无成绩内容");
			}
		}

		// Token: 0x06000283 RID: 643 RVA: 0x0002F0C8 File Offset: 0x0002D2C8
		protected void btnDxResault_Click(object sender, EventArgs e)
		{
			if (this.hidDxPush.Value == "true")
			{
				foreach (object obj in this.gvTests.Rows)
				{
					GridViewRow gridViewRow = (GridViewRow)obj;
					CheckBox checkBox = (CheckBox)gridViewRow.FindControl("chkItem1");
					if (checkBox != null && checkBox.Checked)
					{
						this.modelStudentScoreCustom = this.bllStudentScoreCustom.GetModel(new Guid(this.gvTests.DataKeys[gridViewRow.RowIndex][0].ToString()));
						break;
					}
				}
				this.modelStudentScoreCustom.IsPush = true;
				if (this.bllStudentScoreCustom.Update(this.modelStudentScoreCustom))
				{
					MessageBox.Show(this, this.modelStudentScoreCustom.TestName + "推送成功！");
				}
			}
		}

		// Token: 0x04000504 RID: 1284
		private YunEdu.Model.JC_StudentScoreCustom modelStudentScoreCustom = new YunEdu.Model.JC_StudentScoreCustom();

		// Token: 0x04000505 RID: 1285
		private YunEdu.BLL.JC_StudentScoreCustom bllStudentScoreCustom = new YunEdu.BLL.JC_StudentScoreCustom();

		// Token: 0x04000506 RID: 1286
		private DataTable dtStudentScoreCustom = new DataTable();

		// Token: 0x04000507 RID: 1287
		protected HtmlForm form1;

		// Token: 0x04000508 RID: 1288
		protected Panel pnlAdminTop;

		// Token: 0x04000509 RID: 1289
		protected Area_Grade Area_Grade1;

		// Token: 0x0400050A RID: 1290
		protected TextBox txtKeywords;

		// Token: 0x0400050B RID: 1291
		protected Button btnSearch;

		// Token: 0x0400050C RID: 1292
		protected Button btnDel;

		// Token: 0x0400050D RID: 1293
		protected Button btnAdd;

		// Token: 0x0400050E RID: 1294
		protected HtmlInputButton btnFileImport;

		// Token: 0x0400050F RID: 1295
		protected FileUpload fupScore;

		// Token: 0x04000510 RID: 1296
		protected Button btnImport;

		// Token: 0x04000511 RID: 1297
		protected Button btnDxPush;

		// Token: 0x04000512 RID: 1298
		protected HiddenField hidDxPush;

		// Token: 0x04000513 RID: 1299
		protected Button btnDxResault;

		// Token: 0x04000514 RID: 1300
		protected GridView gvTests;

		// Token: 0x04000515 RID: 1301
		protected Panel pnlButtons;

		// Token: 0x04000516 RID: 1302
		protected AspNetPager AspNetPager1;

		// Token: 0x04000517 RID: 1303
		protected Label lblMessage;

		// Token: 0x04000518 RID: 1304
		protected HtmlGenericControl tname_repeat;

		// Token: 0x04000519 RID: 1305
		protected GridView gvRepeat;

		// Token: 0x0400051A RID: 1306
		protected Button btnConfirm;
	}
}
