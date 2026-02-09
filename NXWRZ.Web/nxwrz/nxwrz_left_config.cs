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
	// Token: 0x02000016 RID: 22
	public class nxwrz_left_config : AdminCommonJC
	{
		// Token: 0x06000083 RID: 131 RVA: 0x0000E637 File Offset: 0x0000C837
		protected void Page_Load(object sender, EventArgs e)
		{
			this.lblmsg.Text = "";
			if (!base.IsPostBack)
			{
				this.BindDuty();
				this.BindGrade();
				this.Bind();
			}
		}

		// Token: 0x06000084 RID: 132 RVA: 0x0000E664 File Offset: 0x0000C864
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

		// Token: 0x06000085 RID: 133 RVA: 0x0000E6CC File Offset: 0x0000C8CC
		public string GetWhere()
		{
			StringBuilder stringBuilder = new StringBuilder("1=1");
			YunEdu.Model.JC_TermInfos jc_TermInfos = base.ModelTermInfos(base.modelAreaUser.ColumnID.ToString());
			if (jc_TermInfos != null)
			{
				string schoolYear = base.ModelTermInfos(base.modelAreaUser.ColumnID.ToString()).SchoolYear;
				if (!string.IsNullOrEmpty(schoolYear))
				{
					stringBuilder.Append(string.Concat(new object[]
					{
						" and GradeId IN (SELECT  ID FROM  dbo.JC_GradeInfos WHERE SchoolColumnId='",
						base.modelAreaUser.ColumnID,
						"' AND SchoolYear='",
						schoolYear,
						"') "
					}));
				}
			}
			if (this.ddlGrade.SelectedValue != "")
			{
				stringBuilder.AppendFormat(" and GradeId='{0}' ", DataSecurity.FilteSQLStrAll(this.ddlGrade.SelectedValue));
			}
			return stringBuilder.ToString();
		}

		// Token: 0x06000086 RID: 134 RVA: 0x0000E7AC File Offset: 0x0000C9AC
		public void BindDuty()
		{
			DataTable dataTable = this.bll_months.GetList("  ColumnId='" + base.modelAreaUser.ColumnID + "' ORDER BY StartTime").Tables[0];
			if (dataTable.Rows.Count > 0 && dataTable != null)
			{
				foreach (object obj in dataTable.Rows)
				{
					DataRow dataRow = (DataRow)obj;
					string text = string.Format("{0:yyyy-MM-dd}", Convert.ToDateTime(dataRow["StartTime"].ToString()));
					text = text.Substring(2, 8);
					string text2 = string.Format("{0:yyyy-MM-dd}", Convert.ToDateTime(dataRow["EndTime"].ToString()));
					text2 = text2.Substring(2, 8);
					this.ddlDutyMonth.Items.Add(new ListItem(text + "至" + text2, string.Concat(dataRow["Id"])));
					this.ddlDutyMonths.Items.Add(new ListItem(text + "至" + text2, string.Concat(dataRow["Id"])));
				}
			}
		}

		// Token: 0x06000087 RID: 135 RVA: 0x0000E918 File Offset: 0x0000CB18
		public void BindGrade()
		{
			YunEdu.Model.JC_TermInfos jc_TermInfos = base.ModelTermInfos(base.modelAreaUser.ColumnID.ToString());
			if (jc_TermInfos != null)
			{
				string schoolYear = base.ModelTermInfos(base.modelAreaUser.ColumnID.ToString()).SchoolYear;
				if (!string.IsNullOrEmpty(schoolYear))
				{
					DataTable dataSource = new YunEdu.BLL.JC_GradeInfos().GetList(0, string.Concat(new object[]
					{
						" SchoolColumnId='",
						base.modelAreaUser.ColumnID,
						"' AND SchoolYear='",
						schoolYear,
						"'"
					}), "OrderId").Tables[0];
					this.ddlGrade.DataSource = dataSource;
					this.ddlGrade.DataValueField = "Id";
					this.ddlGrade.DataTextField = "GradeName";
					this.ddlGrade.DataBind();
				}
			}
		}

		// Token: 0x06000088 RID: 136 RVA: 0x0000EA08 File Offset: 0x0000CC08
		protected void gvInfoShow_RowDataBound(object sender, GridViewRowEventArgs e)
		{
			if (e.Row.RowType == DataControlRowType.DataRow)
			{
				DataRowView dataRowView = e.Row.DataItem as DataRowView;
				Label label = (Label)e.Row.FindControl("lblStuUnion");
				Label label2 = (Label)e.Row.FindControl("lblStuRadio");
				Label label3 = (Label)e.Row.FindControl("lblLeader");
				Label label4 = (Label)e.Row.FindControl("lblOther");
				Image image = e.Row.FindControl("imgEnable") as Image;
				if (!string.IsNullOrEmpty(this.ddlDutyMonth.Value))
				{
					if (this.bll_leftCon.ExistsByClass(new Guid(this.ddlDutyMonth.Value), new Guid(dataRowView["Id"].ToString())))
					{
						this.model_leftCon = this.bll_leftCon.GetModel(new Guid(this.ddlDutyMonth.Value), new Guid(dataRowView["Id"].ToString()));
						if (this.model_leftCon != null)
						{
							label.Text = this.model_leftCon.StuUnion.ToString();
							label2.Text = this.model_leftCon.StuRadio.ToString();
							label3.Text = this.model_leftCon.Leader.ToString();
							label4.Text = this.model_leftCon.Other.ToString();
							if (!string.IsNullOrEmpty(this.model_leftCon.IsEnable.ToString()) && this.model_leftCon.IsEnable.Value)
							{
								image.ImageUrl = "/admin/images/true.gif";
								return;
							}
							image.ImageUrl = "/admin/images/false.gif";
							return;
						}
					}
					else
					{
						image.ImageUrl = "/admin/images/true.gif";
					}
				}
			}
		}

		// Token: 0x06000089 RID: 137 RVA: 0x0000EC0C File Offset: 0x0000CE0C
		protected void gvInfo_RowDataBound(object sender, GridViewRowEventArgs e)
		{
			if (e.Row.RowType == DataControlRowType.DataRow)
			{
				DataRowView dataRowView = e.Row.DataItem as DataRowView;
				TextBox textBox = (TextBox)e.Row.FindControl("txtStuUnion");
				TextBox textBox2 = (TextBox)e.Row.FindControl("txtStuRadio");
				TextBox textBox3 = (TextBox)e.Row.FindControl("txtLeader");
				TextBox textBox4 = (TextBox)e.Row.FindControl("txtOther");
				CheckBox checkBox = e.Row.FindControl("cboxEnbale") as CheckBox;
				if (!string.IsNullOrEmpty(this.ddlDutyMonth.Value))
				{
					if (this.bll_leftCon.ExistsByClass(new Guid(this.ddlDutyMonth.Value), new Guid(dataRowView["Id"].ToString())))
					{
						this.model_leftCon = this.bll_leftCon.GetModel(new Guid(this.ddlDutyMonth.Value), new Guid(dataRowView["Id"].ToString()));
						if (this.model_leftCon != null)
						{
							textBox.Text = this.model_leftCon.StuUnion.ToString();
							textBox2.Text = this.model_leftCon.StuRadio.ToString();
							textBox3.Text = this.model_leftCon.Leader.ToString();
							textBox4.Text = this.model_leftCon.Other.ToString();
							if (!string.IsNullOrEmpty(this.model_leftCon.IsEnable.ToString()) && this.model_leftCon.IsEnable.Value)
							{
								checkBox.Checked = true;
								return;
							}
							checkBox.Checked = false;
							return;
						}
					}
					else
					{
						checkBox.Checked = true;
					}
				}
			}
		}

		// Token: 0x0600008A RID: 138 RVA: 0x0000EE04 File Offset: 0x0000D004
		protected void btnSubmit_Click(object sender, EventArgs e)
		{
			for (int i = 0; i < this.gvInfo.Rows.Count; i++)
			{
				TextBox textBox = (TextBox)this.gvInfo.Rows[i].Cells[1].FindControl("txtStuUnion");
				TextBox textBox2 = (TextBox)this.gvInfo.Rows[i].Cells[1].FindControl("txtStuRadio");
				TextBox textBox3 = (TextBox)this.gvInfo.Rows[i].Cells[1].FindControl("txtLeader");
				TextBox textBox4 = (TextBox)this.gvInfo.Rows[i].Cells[1].FindControl("txtOther");
				CheckBox checkBox = (CheckBox)this.gvInfo.Rows[i].Cells[1].FindControl("cboxEnbale");
				string g = this.gvInfo.DataKeys[this.gvInfo.Rows[i].RowIndex].Value.ToString();
				this.model_leftCon = this.bll_leftCon.GetModel(new Guid(this.ddlDutyMonth.Value), new Guid(g));
				this.model_CLass = this.bll_Class.GetModel(new Guid(g));
				if (this.model_leftCon != null && this.model_CLass != null)
				{
					if (textBox != null && textBox.Text.Trim() != "")
					{
						if (!Regex.IsMatch(textBox.Text.Trim(), "^[0-9]\\d*$"))
						{
							MessageBox.Show(this, "学生会人数输入有误,请重试");
							return;
						}
						this.model_leftCon.StuUnion = new int?(Convert.ToInt32(textBox.Text.Trim()));
					}
					if (textBox2 != null && textBox2.Text.Trim() != "")
					{
						if (!Regex.IsMatch(textBox2.Text.Trim(), "^[0-9]\\d*$"))
						{
							MessageBox.Show(this, "广播人数输入有误,请重试");
							return;
						}
						this.model_leftCon.StuRadio = new int?(Convert.ToInt32(textBox2.Text.Trim()));
					}
					if (textBox3 != null && textBox3.Text.Trim() != "")
					{
						if (!Regex.IsMatch(textBox3.Text.Trim(), "^[0-9]\\d*$"))
						{
							MessageBox.Show(this, "领操人输入有误,请重试");
							return;
						}
						this.model_leftCon.Leader = new int?(Convert.ToInt32(textBox3.Text.Trim()));
					}
					if (textBox4 != null && textBox4.Text.Trim() != "")
					{
						if (!Regex.IsMatch(textBox4.Text.Trim(), "^[0-9]\\d*$"))
						{
							MessageBox.Show(this, "其他人输入有误,请重试");
							return;
						}
						this.model_leftCon.Other = new int?(Convert.ToInt32(textBox4.Text.Trim()));
					}
					if (checkBox.Checked)
					{
						this.model_leftCon.IsEnable = new bool?(true);
					}
					else
					{
						this.model_leftCon.IsEnable = new bool?(false);
					}
					this.model_leftCon.CreateTime = new DateTime?(DateTime.Now);
					this.model_leftCon.CreateUserId = new Guid(base.UserId);
					this.bll_leftCon.Update(this.model_leftCon);
				}
				else
				{
					this.model_leftCon = new NXWRZ.Model.nxwrz_left_config();
					if (textBox != null && textBox.Text.Trim() != "")
					{
						if (!Regex.IsMatch(textBox.Text.Trim(), "^[0-9]\\d*$"))
						{
							MessageBox.Show(this, "学生会人数输入有误,请重试");
							return;
						}
						this.model_leftCon.StuUnion = new int?(Convert.ToInt32(textBox.Text.Trim()));
					}
					if (textBox2 != null && textBox2.Text.Trim() != "")
					{
						if (!Regex.IsMatch(textBox2.Text.Trim(), "^[0-9]\\d*$"))
						{
							MessageBox.Show(this, "广播人数输入有误,请重试");
							return;
						}
						this.model_leftCon.StuRadio = new int?(Convert.ToInt32(textBox2.Text.Trim()));
					}
					if (textBox3 != null && textBox3.Text.Trim() != "")
					{
						if (!Regex.IsMatch(textBox3.Text.Trim(), "^[0-9]\\d*$"))
						{
							MessageBox.Show(this, "领操人输入有误,请重试");
							return;
						}
						this.model_leftCon.Leader = new int?(Convert.ToInt32(textBox3.Text.Trim()));
					}
					if (textBox4 != null && textBox4.Text.Trim() != "")
					{
						if (!Regex.IsMatch(textBox4.Text.Trim(), "^[0-9]\\d*$"))
						{
							MessageBox.Show(this, "其他人输入有误,请重试");
							return;
						}
						this.model_leftCon.Other = new int?(Convert.ToInt32(textBox4.Text.Trim()));
					}
					this.model_leftCon.ColumnId = new int?(base.modelAreaUser.ColumnID);
					this.model_leftCon.ColumnPath = base.modelAreaUser.ColumnPath;
					this.model_leftCon.DutyMonthId = new Guid(this.ddlDutyMonth.Value);
					if (checkBox.Checked)
					{
						this.model_leftCon.IsEnable = new bool?(true);
					}
					else
					{
						this.model_leftCon.IsEnable = new bool?(false);
					}
					this.model_leftCon.GradeId = this.model_CLass.GradeId;
					this.model_leftCon.ClassId = new Guid(g);
					this.model_leftCon.CreateTime = new DateTime?(DateTime.Now);
					this.model_leftCon.CreateUserId = new Guid(base.UserId);
					this.bll_leftCon.Add(this.model_leftCon);
				}
			}
			this.Bind();
		}

		// Token: 0x0600008B RID: 139 RVA: 0x0000F3F6 File Offset: 0x0000D5F6
		protected void btnOpen_Click(object sender, EventArgs e)
		{
			this.Bind();
		}

		// Token: 0x0600008C RID: 140 RVA: 0x0000F400 File Offset: 0x0000D600
		protected void btnDel_Click(object sender, EventArgs e)
		{
			foreach (object obj in this.gvInfoShow.Rows)
			{
				GridViewRow gridViewRow = (GridViewRow)obj;
				CheckBox checkBox = (CheckBox)gridViewRow.FindControl("chkItem1");
				if (checkBox != null && checkBox.Checked)
				{
					Guid classId = new Guid(this.gvInfo.DataKeys[gridViewRow.RowIndex][0].ToString());
					this.bll_leftCon.Delete(new Guid(this.ddlDutyMonth.Value), classId);
				}
			}
			foreach (object obj2 in this.gvInfo.Rows)
			{
				GridViewRow gridViewRow2 = (GridViewRow)obj2;
				CheckBox checkBox2 = (CheckBox)gridViewRow2.FindControl("chkItem2");
				if (checkBox2 != null && checkBox2.Checked)
				{
					Guid classId2 = new Guid(this.gvInfo.DataKeys[gridViewRow2.RowIndex][0].ToString());
					this.bll_leftCon.Delete(new Guid(this.ddlDutyMonth.Value), classId2);
				}
			}
			this.Bind();
		}

		// Token: 0x0600008D RID: 141 RVA: 0x0000F578 File Offset: 0x0000D778
		protected void btnCopy_Click(object sender, EventArgs e)
		{
			if (this.ddlGrade.SelectedValue != "")
			{
				try
				{
					DataTable dataTable = this.bll_Class.GetList("GradeId ='" + this.ddlGrade.SelectedValue + "'", "*", "OrderId").Tables[0];
					foreach (object obj in dataTable.Rows)
					{
						DataRow dataRow = (DataRow)obj;
						this.bll_leftCon.Delete(new Guid(this.ddlDutyMonths.Value), new Guid(dataRow["ID"].ToString()));
						this.model_leftCon = this.bll_leftCon.GetModel(new Guid(this.ddlDutyMonth.Value), new Guid(dataRow["ID"].ToString()));
						this.model_leftCon.DutyMonthId = new Guid(this.ddlDutyMonths.Value);
						this.model_leftCon.CreateTime = new DateTime?(DateTime.Now);
						this.model_leftCon.CreateUserId = new Guid(base.UserId);
						this.bll_leftCon.Add(this.model_leftCon);
					}
					this.lblmsg.Text = "复用完成";
				}
				catch (Exception)
				{
					this.lblmsg.Text = "复用失败";
				}
			}
		}

		// Token: 0x040000E5 RID: 229
		private NXWRZ.Model.nxwrz_left_config model_leftCon = new NXWRZ.Model.nxwrz_left_config();

		// Token: 0x040000E6 RID: 230
		private NXWRZ.BLL.nxwrz_left_config bll_leftCon = new NXWRZ.BLL.nxwrz_left_config();

		// Token: 0x040000E7 RID: 231
		private YunEdu.BLL.JC_ClassInfos bll_Class = new YunEdu.BLL.JC_ClassInfos();

		// Token: 0x040000E8 RID: 232
		private YunEdu.Model.JC_ClassInfos model_CLass = new YunEdu.Model.JC_ClassInfos();

		// Token: 0x040000E9 RID: 233
		private NXWRZ.BLL.nxwrz_months bll_months = new NXWRZ.BLL.nxwrz_months();

		// Token: 0x040000EA RID: 234
		protected HtmlForm form1;

		// Token: 0x040000EB RID: 235
		protected Panel Panel1;

		// Token: 0x040000EC RID: 236
		protected HtmlSelect ddlDutyMonth;

		// Token: 0x040000ED RID: 237
		protected DropDownList ddlGrade;

		// Token: 0x040000EE RID: 238
		protected Button Search;

		// Token: 0x040000EF RID: 239
		protected Button btnSubmit;

		// Token: 0x040000F0 RID: 240
		protected Button btnDel;

		// Token: 0x040000F1 RID: 241
		protected HtmlSelect ddlDutyMonths;

		// Token: 0x040000F2 RID: 242
		protected Button btnCopy;

		// Token: 0x040000F3 RID: 243
		protected Label lblmsg;

		// Token: 0x040000F4 RID: 244
		protected GridView gvInfoShow;

		// Token: 0x040000F5 RID: 245
		protected GridView gvInfo;
	}
}
