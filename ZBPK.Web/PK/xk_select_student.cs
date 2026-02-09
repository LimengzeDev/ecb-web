using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Common;
using YunEdu.Model;
using ZBPK.BLL;
using ZBPK.Model;

namespace ZBPK.Web.PK
{
	// Token: 0x0200000E RID: 14
	public class xk_select_student : AdminCommonJC
	{
		// Token: 0x06000054 RID: 84 RVA: 0x000091EC File Offset: 0x000073EC
		protected void Page_Load(object sender, EventArgs e)
		{
			this.modelTermInfos = base.ModelTermInfos(base.modelAreaUser.ColumnID.ToString());
			if (this.modelTermInfos == null)
			{
				throw new Exception("学校未设置当前学期");
			}
			this.modelStudentInfos = new YunEdu.BLL.JC_StudentInfos().GetModel(new Guid(base.UserId));
			if (this.modelStudentInfos == null)
			{
				throw new Exception("您不是学生！无权限操作");
			}
			this.modelSelect_config = new ZBPK.BLL.xk_select_config().GetModel(this.modelTermInfos.ID, this.modelStudentInfos.GradeID);
			if (this.modelSelect_config == null || this.modelSelect_config.SelectNum == null)
			{
				MessageBox.ResponseScript(this, "layer.msg('目前暂无选课!');");
			}
			else
			{
				this._selectNum = this.modelSelect_config.SelectNum.Value;
				this.validity = (this.modelSelect_config.IsEnable && DateTime.Now <= this.modelSelect_config.EndTime && DateTime.Now >= this.modelSelect_config.BeginTime);
				if (!base.IsPostBack)
				{
					YunEdu.Model.JC_GradeInfos model = new YunEdu.BLL.JC_GradeInfos().GetModel(this.modelSelect_config.GradeId);
					if (model != null)
					{
						this.lblTitle.Text = model.GradeName + "年级学生选课";
					}
					this.InitBind();
				}
			}
		}

		// Token: 0x06000055 RID: 85 RVA: 0x000093A8 File Offset: 0x000075A8
		private bool IsSelectMax()
		{
			int? selectNum = this.modelSelect_config.SelectNum;
			return selectNum == this.bllRecord.GetRecordCount(string.Concat(new object[]
			{
				"StudentId='",
				this.modelStudentInfos.ID,
				"'AND TermId='",
				this.modelTermInfos.ID,
				"'"
			}));
		}

		// Token: 0x06000056 RID: 86 RVA: 0x00009434 File Offset: 0x00007634
		private void InitBind()
		{
			if (!base.IsPostBack && DateTime.Now <= this.modelSelect_config.EndTime.Value)
			{
				this.Notice = this.modelSelect_config.Notice;
				MessageBox.ResponseScript(this, "showNotice();");
			}
			if (DateTime.Now > this.modelSelect_config.EndTime.Value)
			{
				this.pnlNotice.Visible = false;
			}
			if (DateTime.Now < this.modelSelect_config.BeginTime.Value || !this.modelSelect_config.IsEnable)
			{
				this.gvData.Visible = false;
			}
			else
			{
				if (this.IsSelectMax())
				{
					this.btnSubmit.Visible = false;
				}
				else if (this.validity)
				{
					this.btnSubmit.Visible = true;
				}
				this.ShowCourseBind();
			}
		}

		// Token: 0x06000057 RID: 87 RVA: 0x00009548 File Offset: 0x00007748
		private void ShowCourseBind()
		{
			this.gvData.DataSource = this.bllCourse.GetList(string.Concat(new object[]
			{
				"GradeId='",
				this.modelStudentInfos.GradeID,
				"'AND TermId='",
				this.modelTermInfos.ID,
				"'"
			}));
			this.gvData.DataBind();
		}

		// Token: 0x06000058 RID: 88 RVA: 0x000095C4 File Offset: 0x000077C4
		protected void gvData_RowDataBound(object sender, GridViewRowEventArgs e)
		{
			if (e.Row.RowType == DataControlRowType.DataRow)
			{
				DataRowView dataRowView = e.Row.DataItem as DataRowView;
				int recordCount = this.bllRecord.GetRecordCount("CourseId='" + dataRowView["Id"] + "'");
				e.Row.Cells[1].Text = string.Concat(new object[]
				{
					"<span>",
					dataRowView["MaxNum"],
					"</span>/<span style=\"color:red;\">",
					recordCount,
					"</span>"
				});
				CheckBox checkBox = e.Row.FindControl("chkSelect") as CheckBox;
				Label label = e.Row.FindControl("lblStatus") as Label;
				ZBPK.Model.xk_record model = this.bllRecord.GetModel(this.modelStudentInfos.ID, new Guid(dataRowView["Id"].ToString()));
				if (model != null)
				{
					e.Row.Cells[3].Text = model.SelectTime.Value.ToString();
					label.Visible = true;
					label.ToolTip = "已选";
					label.ForeColor = Color.Green;
					label.CssClass = "glyphicon glyphicon-ok";
					if (this.validity)
					{
						if (this.IsSelectMax())
						{
							e.Row.FindControl("btnCourseCancal").Visible = true;
						}
						else
						{
							checkBox.Visible = true;
							checkBox.Checked = true;
							checkBox.Text = "✔";
							label.Visible = false;
						}
					}
				}
				else if (int.Parse(dataRowView["MaxNum"].ToString()) <= recordCount)
				{
					label.Visible = true;
					label.Text = "已满";
					label.CssClass = "disabled";
				}
				else if (this.validity && !this.IsSelectMax())
				{
					checkBox.Visible = true;
				}
			}
		}

		// Token: 0x06000059 RID: 89 RVA: 0x00009814 File Offset: 0x00007A14
		protected void btnCancal_Command(object sender, CommandEventArgs e)
		{
			if (this.validity)
			{
				ZBPK.Model.xk_record model = this.bllRecord.GetModel(this.modelStudentInfos.ID, new Guid(e.CommandArgument.ToString()));
				if (model != null)
				{
					this.bllRecord.Delete(model.Id);
				}
				MessageBox.ResponseScript(this, "layer.msg('取消课程“" + e.CommandName + "”成功!请重新选择其它课程.');");
			}
			else
			{
				MessageBox.ResponseScript(this, "layer.msg('操作无效!');");
			}
			this.InitBind();
		}

		// Token: 0x0600005A RID: 90 RVA: 0x000098A8 File Offset: 0x00007AA8
		protected void btnSubmit_Click(object sender, EventArgs e)
		{
			if (!this.validity)
			{
				this.InitBind();
				MessageBox.ResponseScript(this, "layer.msg('操作无效!');");
			}
			else
			{
				DataTable dataTable = this.bllRecord.GetList(string.Concat(new object[]
				{
					"StudentId='",
					this.modelStudentInfos.ID,
					"' AND TermId='",
					this.modelTermInfos.ID,
					"'"
				})).Tables[0];
				dataTable.PrimaryKey = new DataColumn[]
				{
					dataTable.Columns["CourseId"]
				};
				Dictionary<Guid, int> dictionary = new Dictionary<Guid, int>();
				foreach (object obj in this.gvData.Rows)
				{
					GridViewRow gridViewRow = (GridViewRow)obj;
					CheckBox checkBox = this.gvData.Rows[gridViewRow.RowIndex].FindControl("chkSelect") as CheckBox;
					if (checkBox.Checked)
					{
						dictionary.Add(new Guid(this.gvData.DataKeys[gridViewRow.RowIndex][0].ToString()), int.Parse(this.gvData.DataKeys[gridViewRow.RowIndex][1].ToString()));
					}
				}
				if (dictionary.Count != this._selectNum)
				{
					this.InitBind();
					MessageBox.ResponseScript(this, "layer.msg('请自选" + this.modelSelect_config.SelectNum + "门课程!');");
				}
				else
				{
					ZBPK.Model.xk_record xk_record = new ZBPK.Model.xk_record();
					xk_record.ColumnId = this.modelStudentInfos.ColumnId;
					xk_record.ColumnPath = this.modelStudentInfos.ColumnPath;
					xk_record.TermId = this.modelTermInfos.ID;
					xk_record.StudentId = this.modelStudentInfos.ID;
					xk_record.SelectTime = new DateTime?(DateTime.Now);
					Dictionary<Guid, int> dictionary2 = new Dictionary<Guid, int>();
					foreach (Guid guid in dictionary.Keys)
					{
						DataRow dataRow = dataTable.Rows.Find(guid);
						if (dataRow != null)
						{
							dataTable.Rows.Remove(dataRow);
						}
						else
						{
							if (this.bllRecord.GetRecordCount("CourseId='" + guid + "'") >= dictionary[guid])
							{
								this.InitBind();
								MessageBox.ResponseScript(this, "layer.msg('提交失败：有门课程人数已满!');");
								return;
							}
							dictionary2.Add(guid, dictionary[guid]);
						}
					}
					try
					{
						this.bllRecord.Add(xk_record, dictionary2);
					}
					catch (Exception ex)
					{
						this.InitBind();
						MessageBox.ResponseScript(this, "layer.msg('提交失败：" + ex.Message + "');");
						return;
					}
					foreach (object obj2 in dataTable.Rows)
					{
						DataRow dataRow2 = (DataRow)obj2;
						if (!dictionary.Keys.Contains(new Guid(dataRow2["CourseId"].ToString())))
						{
							this.bllRecord.Delete(new Guid(dataRow2["Id"].ToString()));
						}
					}
					this.InitBind();
					MessageBox.ResponseScript(this, "layer.msg('选课成功!');");
				}
			}
		}

		// Token: 0x040000C1 RID: 193
		private ZBPK.BLL.xk_course bllCourse = new ZBPK.BLL.xk_course();

		// Token: 0x040000C2 RID: 194
		private ZBPK.BLL.xk_record bllRecord = new ZBPK.BLL.xk_record();

		// Token: 0x040000C3 RID: 195
		private ZBPK.Model.xk_select_config modelSelect_config = new ZBPK.Model.xk_select_config();

		// Token: 0x040000C4 RID: 196
		private YunEdu.Model.JC_TermInfos modelTermInfos = new YunEdu.Model.JC_TermInfos();

		// Token: 0x040000C5 RID: 197
		private YunEdu.Model.JC_StudentInfos modelStudentInfos = new YunEdu.Model.JC_StudentInfos();

		// Token: 0x040000C6 RID: 198
		public int _selectNum = 0;

		// Token: 0x040000C7 RID: 199
		public string Notice;

		// Token: 0x040000C8 RID: 200
		private bool validity;

		// Token: 0x040000C9 RID: 201
		protected HtmlForm form1;

		// Token: 0x040000CA RID: 202
		protected Label lblTitle;

		// Token: 0x040000CB RID: 203
		protected Panel pnlCourse;

		// Token: 0x040000CC RID: 204
		protected Panel pnlNotice;

		// Token: 0x040000CD RID: 205
		protected GridView gvData;

		// Token: 0x040000CE RID: 206
		protected Button btnSubmit;
	}
}
