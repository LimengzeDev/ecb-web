using System;
using System.Data;
using System.Text;
using System.Text.RegularExpressions;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using NXWRZ.BLL;
using NXWRZ.Model;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Common;
using YunEdu.Model;

namespace NXWRZ.Web.nxwrz
{
	// Token: 0x0200000E RID: 14
	public class nxwrz_attendance_config : AdminCommonJC
	{
		// Token: 0x0600004A RID: 74 RVA: 0x0000B08E File Offset: 0x0000928E
		protected void Page_Load(object sender, EventArgs e)
		{
			if (!base.IsPostBack)
			{
				this.BindGrade();
			}
		}

		// Token: 0x0600004B RID: 75 RVA: 0x0000B0A0 File Offset: 0x000092A0
		public void BindGrade()
		{
			YunEdu.Model.JC_TermInfos jc_TermInfos = base.ModelTermInfos(base.modelAreaUser.ColumnID.ToString());
			if (jc_TermInfos != null)
			{
				string schoolYear = base.ModelTermInfos(base.modelAreaUser.ColumnID.ToString()).SchoolYear;
				if (!string.IsNullOrEmpty(schoolYear))
				{
					DataTable dt = new YunEdu.BLL.JC_GradeInfos().GetList(0, string.Concat(new object[]
					{
						" SchoolColumnId='",
						base.modelAreaUser.ColumnID,
						"' AND SchoolYear='",
						schoolYear,
						"'"
					}), "OrderId").Tables[0];
					GetRecordByPageOrder.BindDropDownList(this.ddlGrade, dt, "", "GradeName", "Id", "请选择", "");
				}
			}
		}

		// Token: 0x0600004C RID: 76 RVA: 0x0000B17C File Offset: 0x0000937C
		public void Bind()
		{
			string where = this.GetWhere();
			string table = "JC_ClassInfos C  LEFT JOIN dbo.JC_GradeInfos G ON (C.GradeId = G.ID)  ";
			string orderId = " C.OrderId";
			this.gvInfoShow.DataSource = this.bll_leftCon.GetListByClass(where, table, orderId);
			this.gvInfoShow.DataBind();
			this.gvInfo.DataSource = this.bll_leftCon.GetListByClass(where, table, orderId);
			this.gvInfo.DataBind();
		}

		// Token: 0x0600004D RID: 77 RVA: 0x0000B1E4 File Offset: 0x000093E4
		public string GetWhere()
		{
			StringBuilder stringBuilder = new StringBuilder("1=1");
			StringBuilder stringBuilder2 = new StringBuilder();
			YunEdu.Model.JC_TermInfos jc_TermInfos = base.ModelTermInfos(base.modelAreaUser.ColumnID.ToString());
			if (jc_TermInfos != null)
			{
				string schoolYear = base.ModelTermInfos(base.modelAreaUser.ColumnID.ToString()).SchoolYear;
				if (!string.IsNullOrEmpty(schoolYear))
				{
					DataTable dataTable = new YunEdu.BLL.JC_GradeInfos().GetList(0, string.Concat(new object[]
					{
						" SchoolColumnId='",
						base.modelAreaUser.ColumnID,
						"' AND SchoolYear='",
						schoolYear,
						"'"
					}), "OrderId").Tables[0];
					if (dataTable.Rows.Count > 0)
					{
						foreach (object obj in dataTable.Rows)
						{
							DataRow dataRow = (DataRow)obj;
							if (stringBuilder2.ToString() != "")
							{
								stringBuilder2.Append(",'" + dataRow["Id"].ToString() + "'");
							}
							else
							{
								stringBuilder2.Append("'" + dataRow["Id"].ToString() + "'");
							}
						}
					}
				}
			}
			if (stringBuilder2.ToString() != "")
			{
				stringBuilder.Append(" and GradeId IN (" + stringBuilder2.ToString() + ") ");
			}
			if (this.ddlGrade.SelectedValue != "")
			{
				stringBuilder.AppendFormat(" and GradeId='{0}' ", DataSecurity.FilteSQLStrAll(this.ddlGrade.SelectedValue));
			}
			return stringBuilder.ToString();
		}

		// Token: 0x0600004E RID: 78 RVA: 0x0000B3D8 File Offset: 0x000095D8
		protected void ddlGrade_SelectedIndexChanged(object sender, EventArgs e)
		{
			if (this.ddlGrade.SelectedValue != "")
			{
				YunEdu.Model.JC_TermInfos jc_TermInfos = base.ModelTermInfos(base.modelAreaUser.ColumnID.ToString());
				if (jc_TermInfos != null)
				{
					Guid id = base.ModelTermInfos(base.modelAreaUser.ColumnID.ToString()).ID;
					if (!string.IsNullOrEmpty(id.ToString()))
					{
						DataTable dataTable = this.bll_dutys.GetList(string.Concat(new object[]
						{
							" TermId='",
							id,
							"' AND GradeId='",
							this.ddlGrade.SelectedValue,
							"' ORDER BY WeekNum"
						})).Tables[0];
						if (dataTable.Rows.Count > 0 && dataTable != null)
						{
							foreach (object obj in dataTable.Rows)
							{
								DataRow dataRow = (DataRow)obj;
								string text = string.Format("{0:yyyy-MM-dd}", Convert.ToDateTime(dataRow["StartTime"].ToString()));
								text = text.Substring(2, 8);
								string text2 = string.Format("{0:yyyy-MM-dd}", Convert.ToDateTime(dataRow["EndTime"].ToString()));
								text2 = text2.Substring(2, 8);
								this.ddlDuty.Items.Add(new ListItem(text + "至" + text2, string.Concat(dataRow["Id"])));
								this.ddlDutys.Items.Add(new ListItem(text + "至" + text2, string.Concat(dataRow["Id"])));
							}
						}
					}
				}
			}
		}

		// Token: 0x0600004F RID: 79 RVA: 0x0000B5E4 File Offset: 0x000097E4
		protected void gvInfoShow_RowDataBound(object sender, GridViewRowEventArgs e)
		{
			if (e.Row.RowType == DataControlRowType.DataRow)
			{
				DataRowView dataRowView = e.Row.DataItem as DataRowView;
				Label label = (Label)e.Row.FindControl("lblCounts");
				if (this.ddlDuty.Value != "" && this.bll_attendanceCon.Exists(new Guid(this.ddlDuty.Value), new Guid(dataRowView["Id"].ToString())))
				{
					this.model_attendanceCon = this.bll_attendanceCon.GetModel(new Guid(this.ddlDuty.Value), new Guid(dataRowView["Id"].ToString()));
					if (this.model_attendanceCon != null)
					{
						label.Text = this.model_attendanceCon.Counts.ToString();
					}
				}
			}
		}

		// Token: 0x06000050 RID: 80 RVA: 0x0000B6D4 File Offset: 0x000098D4
		protected void gvInfo_RowDataBound(object sender, GridViewRowEventArgs e)
		{
			if (e.Row.RowType == DataControlRowType.DataRow)
			{
				DataRowView dataRowView = e.Row.DataItem as DataRowView;
				TextBox textBox = (TextBox)e.Row.FindControl("txtCounts");
				if (this.ddlDuty.Value != "" && this.bll_attendanceCon.Exists(new Guid(this.ddlDuty.Value), new Guid(dataRowView["Id"].ToString())))
				{
					this.model_attendanceCon = this.bll_attendanceCon.GetModel(new Guid(this.ddlDuty.Value), new Guid(dataRowView["Id"].ToString()));
					if (this.model_attendanceCon != null)
					{
						textBox.Text = this.model_attendanceCon.Counts.ToString();
					}
				}
			}
		}

		// Token: 0x06000051 RID: 81 RVA: 0x0000B7C4 File Offset: 0x000099C4
		protected void btnSubmit_Click(object sender, EventArgs e)
		{
			if (this.ddlDuty.Value != "")
			{
				for (int i = 0; i < this.gvInfo.Rows.Count; i++)
				{
					TextBox textBox = (TextBox)this.gvInfo.Rows[i].Cells[1].FindControl("txtCounts");
					string g = this.gvInfo.DataKeys[this.gvInfo.Rows[i].RowIndex].Value.ToString();
					if (textBox != null && textBox.Text.Trim() != "")
					{
						if (Regex.IsMatch(textBox.Text.Trim(), "^[0-9]\\d*$"))
						{
							this.model_attendanceCon = this.bll_attendanceCon.GetModel(new Guid(this.ddlDuty.Value), new Guid(g));
							this.model_CLass = this.bll_Class.GetModel(new Guid(g));
							if (this.model_attendanceCon != null && this.model_CLass != null)
							{
								this.model_attendanceCon.Counts = new int?(Convert.ToInt32(textBox.Text.Trim()));
								this.bll_attendanceCon.Update(this.model_attendanceCon);
							}
							else
							{
								this.model_attendanceCon = new NXWRZ.Model.nxwrz_attendance_config();
								this.model_attendanceCon.Counts = new int?(Convert.ToInt32(textBox.Text.Trim()));
								this.model_attendanceCon.DutyId = new Guid(this.ddlDuty.Value);
								this.model_attendanceCon.GradeId = this.model_CLass.GradeId;
								this.model_attendanceCon.ClassId = new Guid(g);
								this.model_attendanceCon.CreateTime = new DateTime?(DateTime.Now);
								this.model_attendanceCon.CreateUserId = new Guid(base.UserId);
								this.bll_attendanceCon.Add(this.model_attendanceCon);
							}
						}
						else
						{
							MessageBox.Show(this, "'" + textBox.Text.Trim() + "'  不是数字，输入有误");
						}
					}
				}
				this.Bind();
			}
		}

		// Token: 0x06000052 RID: 82 RVA: 0x0000B9FA File Offset: 0x00009BFA
		protected void btnOpen_Click(object sender, EventArgs e)
		{
			this.Bind();
		}

		// Token: 0x06000053 RID: 83 RVA: 0x0000BA04 File Offset: 0x00009C04
		protected void btnDel_Click(object sender, EventArgs e)
		{
			foreach (object obj in this.gvInfoShow.Rows)
			{
				GridViewRow gridViewRow = (GridViewRow)obj;
				CheckBox checkBox = (CheckBox)gridViewRow.FindControl("chkItem1");
				if (checkBox != null && checkBox.Checked)
				{
					Guid classId = new Guid(this.gvInfo.DataKeys[gridViewRow.RowIndex][0].ToString());
					this.bll_attendanceCon.Delete(new Guid(this.ddlDuty.Value), classId);
				}
			}
			foreach (object obj2 in this.gvInfo.Rows)
			{
				GridViewRow gridViewRow2 = (GridViewRow)obj2;
				CheckBox checkBox2 = (CheckBox)gridViewRow2.FindControl("chkItem2");
				if (checkBox2 != null && checkBox2.Checked)
				{
					Guid classId2 = new Guid(this.gvInfo.DataKeys[gridViewRow2.RowIndex][0].ToString());
					this.bll_attendanceCon.Delete(new Guid(this.ddlDuty.Value), classId2);
				}
			}
			this.Bind();
		}

		// Token: 0x06000054 RID: 84 RVA: 0x0000BB7C File Offset: 0x00009D7C
		protected void btnCopy_Click(object sender, EventArgs e)
		{
			if (this.ddlDuty.Value != "" && this.ddlDutys.Value != "")
			{
				DataTable dataTable = this.bll_Class.GetList(0, "GradeId='" + this.ddlGrade.SelectedValue + "'", "OrderId").Tables[0];
				if (dataTable.Rows.Count > 0)
				{
					foreach (object obj in dataTable.Rows)
					{
						DataRow dataRow = (DataRow)obj;
						this.bll_attendanceCon.Delete(new Guid(this.ddlDutys.Value), new Guid(dataRow["Id"].ToString()));
						int counts = this.bll_attendanceCon.GetCounts(new Guid(this.ddlDuty.Value.ToString()), new Guid(dataRow["Id"].ToString()));
						if (counts >= 0)
						{
							this.model_attendanceCon = this.bll_attendanceCon.GetModel(new Guid(this.ddlDuty.Value.ToString()), new Guid(dataRow["Id"].ToString()));
							this.model_attendanceCon.DutyId = new Guid(this.ddlDutys.Value.ToString());
							this.model_attendanceCon.CreateTime = new DateTime?(DateTime.Now);
							this.model_attendanceCon.CreateUserId = new Guid(base.UserId);
							this.bll_attendanceCon.Add(this.model_attendanceCon);
						}
					}
				}
			}
		}

		// Token: 0x0400006E RID: 110
		private NXWRZ.Model.nxwrz_attendance_config model_attendanceCon = new NXWRZ.Model.nxwrz_attendance_config();

		// Token: 0x0400006F RID: 111
		private NXWRZ.BLL.nxwrz_attendance_config bll_attendanceCon = new NXWRZ.BLL.nxwrz_attendance_config();

		// Token: 0x04000070 RID: 112
		private NXWRZ.BLL.nxwrz_left_config bll_leftCon = new NXWRZ.BLL.nxwrz_left_config();

		// Token: 0x04000071 RID: 113
		private YunEdu.BLL.JC_ClassInfos bll_Class = new YunEdu.BLL.JC_ClassInfos();

		// Token: 0x04000072 RID: 114
		private YunEdu.Model.JC_ClassInfos model_CLass = new YunEdu.Model.JC_ClassInfos();

		// Token: 0x04000073 RID: 115
		private NXWRZ.BLL.nxwrz_dutys bll_dutys = new NXWRZ.BLL.nxwrz_dutys();

		// Token: 0x04000074 RID: 116
		protected HtmlForm form1;

		// Token: 0x04000075 RID: 117
		protected Panel pnSearch;

		// Token: 0x04000076 RID: 118
		protected DropDownList ddlGrade;

		// Token: 0x04000077 RID: 119
		protected HtmlSelect ddlDuty;

		// Token: 0x04000078 RID: 120
		protected Button Search;

		// Token: 0x04000079 RID: 121
		protected Button btnSubmit;

		// Token: 0x0400007A RID: 122
		protected Button btnDel;

		// Token: 0x0400007B RID: 123
		protected Label lblSmg;

		// Token: 0x0400007C RID: 124
		protected HtmlSelect ddlDutys;

		// Token: 0x0400007D RID: 125
		protected Button btnCopy;

		// Token: 0x0400007E RID: 126
		protected Label lblSmgs;

		// Token: 0x0400007F RID: 127
		protected GridView gvInfoShow;

		// Token: 0x04000080 RID: 128
		protected GridView gvInfo;
	}
}
