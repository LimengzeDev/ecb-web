using System;
using System.Collections.Generic;
using System.Data;
using System.Text;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using TCSBM.BLL;
using TCSBM.Model;
using Wuqi.Webdiyer;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Common;
using YunEdu.Model;
using YunEdu.Web.webservice;

namespace TCSBM.Web.tcsbm
{
	// Token: 0x0200000A RID: 10
	public class TCSBM_Enroll_list : AdminCommonJC
	{
		// Token: 0x0600003E RID: 62 RVA: 0x00009760 File Offset: 0x00007960
		protected void Page_Load(object sender, EventArgs e)
		{
			if (!base.IsPostBack)
			{
				this.Bind();
			}
		}

		// Token: 0x0600003F RID: 63 RVA: 0x00009784 File Offset: 0x00007984
		private void Bind()
		{
			this.AspNetPager1.RecordCount = new TCSBM.BLL.TCSBM_Records().GetRecordCount(this._getWhere());
			this.gvInfo.DataSource = new TCSBM.BLL.TCSBM_Records().GetListByPage(this._getWhere(), "CreateTime desc", this.AspNetPager1.StartRecordIndex, this.AspNetPager1.EndRecordIndex);
			this.gvInfo.DataBind();
		}

		// Token: 0x06000040 RID: 64 RVA: 0x000097F4 File Offset: 0x000079F4
		private string _getWhere()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.AppendFormat("ColumnId={0} ", base.modelAreaUser.ColumnID);
			if (!string.IsNullOrEmpty(this.txtKeywords.Text.Trim()))
			{
				stringBuilder.AppendFormat("AND CHARINDEX('{0}',Name)>0", DataSecurity.FilteSQLStrAll(this.txtKeywords.Text.Trim()));
			}
			return stringBuilder.ToString();
		}

		// Token: 0x06000041 RID: 65 RVA: 0x0000986A File Offset: 0x00007A6A
		protected void btnSearch_Click(object sender, EventArgs e)
		{
			this.Bind();
		}

		// Token: 0x06000042 RID: 66 RVA: 0x00009874 File Offset: 0x00007A74
		protected void AspNetPager1_PageChanged(object sender, EventArgs e)
		{
			this.Bind();
		}

		// Token: 0x06000043 RID: 67 RVA: 0x0000987E File Offset: 0x00007A7E
		protected override void OnLoadComplete(EventArgs e)
		{
			base.InitControlAuthority(this);
		}

		// Token: 0x06000044 RID: 68 RVA: 0x0000988C File Offset: 0x00007A8C
		protected void gvInfo_RowDataBound(object sender, GridViewRowEventArgs e)
		{
			if (e.Row.RowType == DataControlRowType.DataRow)
			{
				((LinkButton)e.Row.FindControl("btnSetDesc")).Visible = (e.Row.FindControl("btnEdit") as LinkButton).Visible;
			}
		}

		// Token: 0x06000045 RID: 69 RVA: 0x000098E8 File Offset: 0x00007AE8
		protected void btnDel_Click(object sender, EventArgs e)
		{
			foreach (object obj in this.gvInfo.Rows)
			{
				GridViewRow gridViewRow = (GridViewRow)obj;
				CheckBox checkBox = gridViewRow.FindControl("chkItem") as CheckBox;
				if (checkBox != null && checkBox.Checked)
				{
					Guid guid = Guid.Parse(this.gvInfo.DataKeys[gridViewRow.RowIndex]["Id"].ToString());
					if (new TCSBM.BLL.TCSBM_StudentInfo().GetRecordCount("RecordId='" + guid + "'") == 0)
					{
						new TCSBM.BLL.TCSBM_Records().Delete(guid);
						this.Bind();
					}
					else
					{
						MessageBox.Show(this, "删除失败!报名活动存在学生");
					}
				}
			}
		}

		// Token: 0x06000046 RID: 70 RVA: 0x000099FC File Offset: 0x00007BFC
		protected void btnSync_Command(object sender, CommandEventArgs e)
		{
			if (!string.IsNullOrEmpty(e.CommandArgument.ToString()))
			{
				YunEdu.Model.JC_StudentInfos jc_StudentInfos = new YunEdu.Model.JC_StudentInfos();
				YunEdu.BLL.JC_ClassInfos jc_ClassInfos = new YunEdu.BLL.JC_ClassInfos();
				List<YunEdu.Model.JC_FamilyInfos> familys = new List<YunEdu.Model.JC_FamilyInfos>();
				SyncData syncData = new SyncData();
				DataTable dataTable = new TCSBM.BLL.TCSBM_StudentInfo().GetList("RecordId='" + e.CommandArgument + "' and IsMatriculate=1 and IsExistInSystem=0").Tables[0];
				int num = 0;
				this.lblMessage.Text = string.Empty;
				foreach (object obj in dataTable.Rows)
				{
					DataRow dataRow = (DataRow)obj;
					jc_StudentInfos.ID = new Guid(dataRow["Id"].ToString());
					jc_StudentInfos.ColumnId = new int?(int.Parse(dataRow["ColumnId"].ToString()));
					jc_StudentInfos.ColumnPath = dataRow["ColumnPath"].ToString();
					jc_StudentInfos.StudentName = dataRow["StudentName"].ToString();
					jc_StudentInfos.Sex = dataRow["Sex"].ToString();
					DateTime value;
					if (DateTime.TryParse(dataRow["BirthDay"].ToString(), out value))
					{
						jc_StudentInfos.BirthDay = new DateTime?(value);
					}
					else
					{
						jc_StudentInfos.BirthDay = null;
					}
					jc_StudentInfos.IdCardNo = dataRow["IdCardNo"].ToString();
					if (dataRow["ClassName"].ToString() != "")
					{
						YunEdu.Model.JC_ClassInfos model = jc_ClassInfos.GetModel(dataRow["ClassName"].ToString().Trim().Replace('(', '（').Replace(')', '）'), dataRow["ColumnId"].ToString());
						if (model != null)
						{
							jc_StudentInfos.ClassID = model.ID;
							jc_StudentInfos.GradeID = model.GradeId;
							jc_StudentInfos.SchoolYear = model.SchoolYear;
							string text = dataRow["IdCardNo"].ToString();
							if (!string.IsNullOrEmpty(text))
							{
								jc_StudentInfos.StudentCode = "G" + text;
							}
							jc_StudentInfos.Photo = dataRow["Photo"].ToString();
							jc_StudentInfos.HomeAddress = dataRow["HomeAddress"].ToString();
							jc_StudentInfos.TelPhone = dataRow["TelPhone"].ToString();
							Guid createUserId = new Guid(base.UserId);
							Guid.TryParse(dataRow["MatriculateUserId"].ToString(), out createUserId);
							jc_StudentInfos.CreateUserId = createUserId;
							DateTime now = DateTime.Now;
							DateTime.TryParse(dataRow["MatriculateTime"].ToString(), out now);
							jc_StudentInfos.CreateDate = new DateTime?(now);
							jc_StudentInfos.MyPhoto = dataRow["Photo"].ToString();
							jc_StudentInfos.StuInSchoolNo = dataRow["SchoolNo"].ToString();
							jc_StudentInfos.StuInClassNo = dataRow["ClassNo"].ToString();
							string text2 = syncData.SyncStudent(jc_StudentInfos, familys);
							string text3 = text2;
							switch (text3)
							{
							case "-2":
							{
								Label label = this.lblMessage;
								label.Text += "<li>出现错误!姓名，身份证号、地区id、年级Id、班级id 为空";
								break;
							}
							case "-3":
							{
								Label label2 = this.lblMessage;
								string text4 = label2.Text;
								label2.Text = string.Concat(new string[]
								{
									text4,
									"<li>同步失败!学生用户已经存在。",
									jc_StudentInfos.StudentName,
									",",
									jc_StudentInfos.StudentCode,
									"</li>"
								});
								break;
							}
							case "-4":
							{
								Label label3 = this.lblMessage;
								string text4 = label3.Text;
								label3.Text = string.Concat(new string[]
								{
									text4,
									"<li>出现错误!学生用户地区不存在。",
									jc_StudentInfos.StudentName,
									",",
									jc_StudentInfos.StudentCode,
									"</li>"
								});
								break;
							}
							case "-5":
							{
								Label label4 = this.lblMessage;
								string text4 = label4.Text;
								label4.Text = string.Concat(new string[]
								{
									text4,
									"<li>出现错误!学生用户年级数据不正确。",
									jc_StudentInfos.StudentName,
									",",
									jc_StudentInfos.StudentCode,
									"</li>"
								});
								break;
							}
							case "-6":
							{
								Label label5 = this.lblMessage;
								string text4 = label5.Text;
								label5.Text = string.Concat(new string[]
								{
									text4,
									"<li>出现错误!学生用户班级数据不正确。",
									jc_StudentInfos.StudentName,
									",",
									jc_StudentInfos.StudentCode,
									"</li>"
								});
								break;
							}
							case "-7":
							{
								Label label6 = this.lblMessage;
								label6.Text += "同步失败!学生角色不存在";
								return;
							}
							case "-8":
							{
								Label label7 = this.lblMessage;
								string text4 = label7.Text;
								label7.Text = string.Concat(new string[]
								{
									text4,
									"<li>同步失败!创建学生用户出错。",
									jc_StudentInfos.StudentName,
									",",
									jc_StudentInfos.StudentCode,
									"</li>"
								});
								break;
							}
							case "-9":
							{
								Label label8 = this.lblMessage;
								string text4 = label8.Text;
								label8.Text = string.Concat(new string[]
								{
									text4,
									"<li>同步失败!添加学生信息出错。",
									jc_StudentInfos.StudentName,
									",",
									jc_StudentInfos.StudentCode,
									"</li>"
								});
								break;
							}
							case "0":
							{
								num++;
								TCSBM.Model.TCSBM_StudentInfo tcsbm_StudentInfo = new TCSBM.BLL.TCSBM_StudentInfo().DataRowToModel(dataRow);
								tcsbm_StudentInfo.IsExistInSystem = true;
								new TCSBM.BLL.TCSBM_StudentInfo().Update(tcsbm_StudentInfo);
								break;
							}
							}
						}
						else
						{
							Label label9 = this.lblMessage;
							string text4 = label9.Text;
							label9.Text = string.Concat(new string[]
							{
								text4,
								"<li>同步失败!无此班级名。",
								jc_StudentInfos.StudentName,
								",",
								jc_StudentInfos.IdCardNo,
								",班级名:",
								dataRow["ClassName"].ToString(),
								"</li>"
							});
						}
					}
					else
					{
						Label label10 = this.lblMessage;
						string text4 = label10.Text;
						label10.Text = string.Concat(new string[]
						{
							text4,
							"<li>同步失败!无班级信息。",
							jc_StudentInfos.StudentName,
							",",
							jc_StudentInfos.IdCardNo,
							"</li>"
						});
					}
				}
				if (dataTable.Rows.Count == 0)
				{
					this.lblMessage.Text = "同步失败!未找到可同步的学生";
				}
				else
				{
					Label label11 = this.lblMessage;
					object text5 = label11.Text;
					label11.Text = string.Concat(new object[]
					{
						text5,
						"成功同步",
						num,
						"个学生"
					});
				}
			}
		}

		// Token: 0x06000047 RID: 71 RVA: 0x0000A294 File Offset: 0x00008494
		protected void btnEnable_Click(object sender, EventArgs e)
		{
			foreach (object obj in this.gvInfo.Rows)
			{
				GridViewRow gridViewRow = (GridViewRow)obj;
				CheckBox checkBox = gridViewRow.FindControl("chkItem") as CheckBox;
				if (checkBox.Checked)
				{
					TCSBM.Model.TCSBM_Records model = new TCSBM.BLL.TCSBM_Records().GetModel(new Guid(this.gvInfo.DataKeys[gridViewRow.RowIndex][0].ToString()));
					if (model != null && !model.IsEnable)
					{
						new TCSBM.BLL.TCSBM_Records().UpdateEnable(model.ColumnId.Value);
						model.IsEnable = true;
					}
					else if (model != null)
					{
						model.IsEnable = false;
					}
					new TCSBM.BLL.TCSBM_Records().Update(model);
					this.Bind();
					break;
				}
			}
		}

		// Token: 0x04000085 RID: 133
		protected HtmlForm form1;

		// Token: 0x04000086 RID: 134
		protected Panel pnlTop;

		// Token: 0x04000087 RID: 135
		protected TextBox txtKeywords;

		// Token: 0x04000088 RID: 136
		protected Button btnSearch;

		// Token: 0x04000089 RID: 137
		protected Button btnDel;

		// Token: 0x0400008A RID: 138
		protected Button btnAdd;

		// Token: 0x0400008B RID: 139
		protected Button btnEnable;

		// Token: 0x0400008C RID: 140
		protected Label lblMessage;

		// Token: 0x0400008D RID: 141
		protected GridView gvInfo;

		// Token: 0x0400008E RID: 142
		protected Panel pnlPage;

		// Token: 0x0400008F RID: 143
		protected AspNetPager AspNetPager1;
	}
}
