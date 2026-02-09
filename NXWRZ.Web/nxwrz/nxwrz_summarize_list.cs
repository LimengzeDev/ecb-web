using System;
using System.Data;
using System.Linq;
using System.Text;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using NXWRZ.BLL;
using NXWRZ.Model;
using Wuqi.Webdiyer;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Common;
using YunEdu.Model;

namespace NXWRZ.Web.nxwrz
{
	// Token: 0x02000025 RID: 37
	public class nxwrz_summarize_list : AdminCommonJC
	{
		// Token: 0x060000EF RID: 239 RVA: 0x00014950 File Offset: 0x00012B50
		protected void Page_Load(object sender, EventArgs e)
		{
			this.modelTerm = base.ModelTermInfos(base.modelAreaUser.ColumnID.ToString());
			if (this.modelTerm != null)
			{
				if (!base.IsPostBack)
				{
					this.ddlDutys.Items.Add(new ListItem("==全部==", ""));
					if (base.modelAreaUser.ColumnDepth > 3)
					{
						this.Bind();
						this.Initcontrol();
						this.BindGride();
						return;
					}
				}
			}
			else
			{
				MessageBox.ResponseScript(this, "layer.msg('学校没有设置当前学期')");
			}
		}

		// Token: 0x060000F0 RID: 240 RVA: 0x000149D8 File Offset: 0x00012BD8
		private void BindGride()
		{
			YunEdu.BLL.JC_GradeInfos jc_GradeInfos = new YunEdu.BLL.JC_GradeInfos();
			DataSet gradeBySchoolId = jc_GradeInfos.GetGradeBySchoolId(base.modelAreaUser.ColumnID.ToString());
			this.ddlGrade.Items.Add(new ListItem("==全年级==", ""));
			if (gradeBySchoolId != null && gradeBySchoolId.Tables[0].Rows.Count > 0)
			{
				foreach (object obj in gradeBySchoolId.Tables[0].Rows)
				{
					DataRow dataRow = (DataRow)obj;
					this.ddlGrade.Items.Add(new ListItem(dataRow["GradeName"].ToString(), dataRow["GradeCode"].ToString() + "|" + dataRow["Id"].ToString()));
				}
			}
		}

		// Token: 0x060000F1 RID: 241 RVA: 0x00014AEC File Offset: 0x00012CEC
		private void Bind()
		{
			string where = this.GetWhere();
			string text = " nxwrz_summarize a left join nxwrz_dutys b on a.dutyId = b.id left join aspnet_Membership c on c.UserId = a.UserId ";
			string showField = "a.*,b.StartTime,b.EndTime,b.WeekNum,b.GradeId,c.CName ";
			string orderField = " CreateTime desc";
			this.AspNetPager1.RecordCount = GetRecordByPageOrder.GetCount(text, where, null);
			DataSet list = GetRecordByPageOrder.GetList(text, this.AspNetPager1.PageSize, this.AspNetPager1.CurrentPageIndex, showField, where, orderField, null);
			this.gvInfo.DataSource = list;
			this.gvInfo.DataBind();
		}

		// Token: 0x060000F2 RID: 242 RVA: 0x00014B60 File Offset: 0x00012D60
		private string GetWhere()
		{
			StringBuilder stringBuilder = new StringBuilder("a.ColumnId =" + base.modelAreaUser.ColumnID);
			if (this.ddlGrade.SelectedValue != "")
			{
				Guid guid = new Guid(this.ddlGrade.SelectedValue.Split(new char[]
				{
					'|'
				})[1]);
				stringBuilder.AppendFormat(" and b.GradeId='{0}' ", guid);
				if (this.ddlDutys.SelectedValue != "")
				{
					stringBuilder.AppendFormat(" and b.Id='{0}' ", this.ddlDutys.SelectedValue);
				}
			}
			if (!base.RoleLevel.Contains(4.ToString()))
			{
				stringBuilder.Append(" and a.UserId = '" + base.UserId + "'");
			}
			return stringBuilder.ToString();
		}

		// Token: 0x060000F3 RID: 243 RVA: 0x00014C44 File Offset: 0x00012E44
		private void Initcontrol()
		{
			this.btnAdd.Visible = false;
			Guid userId = new Guid(base.UserId);
			bool flag = this.bllduser.ExsitAuth(DateTime.Now, userId);
			if (flag)
			{
				this.btnAdd.Visible = true;
			}
		}

		// Token: 0x060000F4 RID: 244 RVA: 0x00014C8B File Offset: 0x00012E8B
		protected void AspNetPager1_PageChanged(object sender, EventArgs e)
		{
			this.Bind();
		}

		// Token: 0x060000F5 RID: 245 RVA: 0x00014C93 File Offset: 0x00012E93
		protected void btnAdd_Click(object sender, EventArgs e)
		{
		}

		// Token: 0x060000F6 RID: 246 RVA: 0x00014C98 File Offset: 0x00012E98
		protected void btnDel_Click(object sender, EventArgs e)
		{
			foreach (object obj in this.gvInfo.Rows)
			{
				GridViewRow gridViewRow = (GridViewRow)obj;
				CheckBox checkBox = (CheckBox)gridViewRow.FindControl("chkItem1");
				if (checkBox != null && checkBox.Checked)
				{
					Guid id = new Guid(this.gvInfo.DataKeys[gridViewRow.RowIndex][0].ToString());
					string b = this.bllsummarize.GetModel(id).UserId.ToString();
					if (base.RoleLevel.Contains(4.ToString()) || base.UserId == b)
					{
						this.bllsummarize.Delete(id);
					}
					else
					{
						MessageBox.Show(this, "删除失败，只能删除自己的小结!");
					}
				}
			}
			this.Bind();
		}

		// Token: 0x060000F7 RID: 247 RVA: 0x00014DAC File Offset: 0x00012FAC
		private void BindDutys(Guid gradeId)
		{
			this.ddlDutys.Items.Clear();
			this.ddlDutys.Items.Add(new ListItem("==全部==", ""));
			DateTime now = DateTime.Now;
			if (gradeId != Guid.Empty)
			{
				NXWRZ.BLL.nxwrz_dutys nxwrz_dutys = new NXWRZ.BLL.nxwrz_dutys();
				DataSet list = nxwrz_dutys.GetList(base.modelAreaUser.ColumnID, base.ModelTermInfos(base.modelAreaUser.ColumnID.ToString()).ID, gradeId);
				if (list != null && list.Tables[0].Rows.Count > 0)
				{
					foreach (object obj in list.Tables[0].Rows)
					{
						DataRow dataRow = (DataRow)obj;
						ListItem listItem = new ListItem();
						DateTime t = DateTime.Parse(dataRow["StartTime"].ToString());
						DateTime t2 = DateTime.Parse(dataRow["EndTime"].ToString());
						listItem.Text = string.Concat(new string[]
						{
							"第",
							dataRow["WeekNum"].ToString(),
							"周[",
							t.ToString("yyyy-MM-dd"),
							"-",
							t2.ToString("yyyy-MM-dd"),
							"]"
						});
						listItem.Value = dataRow["Id"].ToString();
						listItem.Selected = (now >= t && now < t2);
						this.ddlDutys.Items.Add(listItem);
					}
				}
			}
		}

		// Token: 0x060000F8 RID: 248 RVA: 0x00014FAC File Offset: 0x000131AC
		protected void ddlGrade_SelectedIndexChanged(object sender, EventArgs e)
		{
			if (this.ddlGrade.SelectedValue != "")
			{
				Guid gradeId = new Guid(this.ddlGrade.SelectedValue.Split(new char[]
				{
					'|'
				})[1]);
				this.BindDutys(gradeId);
			}
			this.Bind();
		}

		// Token: 0x060000F9 RID: 249 RVA: 0x00015003 File Offset: 0x00013203
		protected void ddlDutys_SelectedIndexChanged(object sender, EventArgs e)
		{
			this.Bind();
		}

		// Token: 0x060000FA RID: 250 RVA: 0x0001500B File Offset: 0x0001320B
		protected void btnSearch_Click(object sender, EventArgs e)
		{
			this.Bind();
		}

		// Token: 0x060000FB RID: 251 RVA: 0x00015014 File Offset: 0x00013214
		protected void gvInfo_RowCommand(object sender, GridViewRowEventArgs e)
		{
			if (e.Row.RowType == DataControlRowType.DataRow)
			{
				Label label = (Label)e.Row.FindControl("lblGradeName");
				Label label2 = (Label)e.Row.FindControl("lblDutyTime");
				HyperLink hyperLink = (HyperLink)e.Row.FindControl("btnEdit");
				DataRowView dataRowView = e.Row.DataItem as DataRowView;
				this.model_summarize = this.bllsummarize.GetModel(new Guid(dataRowView["Id"].ToString()));
				if (this.model_summarize != null)
				{
					if (base.RoleLevel.Contains(4.ToString()))
					{
						Guid userId = new Guid(base.UserId);
						if (!this.bllduser.ExsitAuth(DateTime.Now, userId))
						{
							hyperLink.Text = "查看";
						}
					}
					this.model_duty = this.bllduty.GetModel(this.model_summarize.DutyId);
					if (this.model_duty != null)
					{
						if (this.model_duty.EndTime < DateTime.Now)
						{
							hyperLink.Text = "查看";
						}
						this.model_Grade = this.bll_Grade.GetModel(this.model_duty.GradeId);
						if (this.model_Grade != null)
						{
							label.Text = this.model_Grade.GradeName;
						}
						label2.Text = string.Concat(new object[]
						{
							"第",
							this.model_duty.WeekNum,
							"周[",
							this.model_duty.StartTime,
							"-",
							this.model_duty.EndTime,
							"]"
						});
					}
				}
			}
		}

		// Token: 0x0400019D RID: 413
		private Guid GradeId;

		// Token: 0x0400019E RID: 414
		private NXWRZ.BLL.nxwrz_duty_users bllduser = new NXWRZ.BLL.nxwrz_duty_users();

		// Token: 0x0400019F RID: 415
		private NXWRZ.BLL.nxwrz_summarize getlist = new NXWRZ.BLL.nxwrz_summarize();

		// Token: 0x040001A0 RID: 416
		private YunEdu.Model.aspnet_Membership model_bm = new YunEdu.Model.aspnet_Membership();

		// Token: 0x040001A1 RID: 417
		private YunEdu.BLL.aspnet_Membership bll_bm = new YunEdu.BLL.aspnet_Membership();

		// Token: 0x040001A2 RID: 418
		private NXWRZ.BLL.nxwrz_summarize bllsummarize = new NXWRZ.BLL.nxwrz_summarize();

		// Token: 0x040001A3 RID: 419
		private NXWRZ.Model.nxwrz_summarize model_summarize = new NXWRZ.Model.nxwrz_summarize();

		// Token: 0x040001A4 RID: 420
		private YunEdu.Model.JC_TermInfos modelTerm = new YunEdu.Model.JC_TermInfos();

		// Token: 0x040001A5 RID: 421
		private NXWRZ.BLL.nxwrz_dutys bllduty = new NXWRZ.BLL.nxwrz_dutys();

		// Token: 0x040001A6 RID: 422
		private YunEdu.Model.JC_GradeInfos model_Grade = new YunEdu.Model.JC_GradeInfos();

		// Token: 0x040001A7 RID: 423
		private YunEdu.BLL.JC_GradeInfos bll_Grade = new YunEdu.BLL.JC_GradeInfos();

		// Token: 0x040001A8 RID: 424
		private NXWRZ.Model.nxwrz_dutys model_duty = new NXWRZ.Model.nxwrz_dutys();

		// Token: 0x040001A9 RID: 425
		protected HtmlForm form1;

		// Token: 0x040001AA RID: 426
		protected Panel pnlSearch;

		// Token: 0x040001AB RID: 427
		protected DropDownList ddlGrade;

		// Token: 0x040001AC RID: 428
		protected DropDownList ddlDutys;

		// Token: 0x040001AD RID: 429
		protected Button btnSearch;

		// Token: 0x040001AE RID: 430
		protected Button btnAdd;

		// Token: 0x040001AF RID: 431
		protected Button btnDel;

		// Token: 0x040001B0 RID: 432
		protected GridView gvInfo;

		// Token: 0x040001B1 RID: 433
		protected Panel pnlPage;

		// Token: 0x040001B2 RID: 434
		protected AspNetPager AspNetPager1;
	}
}
