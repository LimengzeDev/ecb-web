using System;
using System.Collections;
using System.Data;
using System.Linq;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using NXWRZ.BLL;
using NXWRZ.Model;
using YunEdu.Authority;
using YunEdu.Model;

namespace NXWRZ.Web.nxwrz
{
	// Token: 0x02000026 RID: 38
	public class nxwrz_summarize_edit : AdminCommonJC
	{
		// Token: 0x060000FD RID: 253 RVA: 0x00015298 File Offset: 0x00013498
		protected void Page_Load(object sender, EventArgs e)
		{
			Guid userId = new Guid(base.UserId);
			if (!string.IsNullOrEmpty(base.Request.QueryString["ID"]))
			{
				Guid.TryParse(base.Request.QueryString["ID"], out this.ID);
			}
			if (base.RoleLevel.Contains(4.ToString()) && !this.duty_id.ExsitAuth(DateTime.Now, userId))
			{
				this.btnSubmit.Visible = false;
				this.text_xj.ReadOnly = true;
			}
			this.model_summarize = this.bllsummarize.GetModel(this.ID);
			if (this.model_summarize != null)
			{
				this.modelduty = this.bllduty.GetModel(this.model_summarize.DutyId);
				if (this.modelduty != null && this.modelduty.EndTime < DateTime.Now)
				{
					this.btnSubmit.Visible = false;
					this.text_xj.ReadOnly = true;
				}
			}
			if (this.ID != Guid.Empty)
			{
				this.ddlGrade.Enabled = false;
			}
			if (!base.IsPostBack)
			{
				this.BindGrade();
				this.Show();
			}
		}

		// Token: 0x060000FE RID: 254 RVA: 0x000153F0 File Offset: 0x000135F0
		public void Show()
		{
			this.model_summarize = this.bllsummarize.GetModel(this.ID);
			if (this.model_summarize != null)
			{
				this.modelduty = this.bllduty.GetModel(this.model_summarize.DutyId);
				this.ddlGrade.SelectedValue = this.modelduty.GradeId.ToString();
				this.text_xj.Text = this.model_summarize.Content;
			}
		}

		// Token: 0x060000FF RID: 255 RVA: 0x00015474 File Offset: 0x00013674
		private void BindGrade()
		{
			Guid userId = new Guid(base.UserId);
			if (!base.RoleLevel.Contains(4.ToString()))
			{
				DataSet dutyGrade = this.duty_id.GetDutyGrade(base.modelAreaUser.ColumnID, userId, DateTime.Now);
				this.ddlGrade.Items.Add(new ListItem("==全年级==", ""));
				if (dutyGrade == null || dutyGrade.Tables[0].Rows.Count <= 0)
				{
					return;
				}
				using (IEnumerator enumerator = dutyGrade.Tables[0].Rows.GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						object obj = enumerator.Current;
						DataRow dataRow = (DataRow)obj;
						this.ddlGrade.Items.Add(new ListItem(dataRow["GradeName"].ToString(), dataRow["GradeId"].ToString()));
					}
					return;
				}
			}
			this.model_summarize = this.bllsummarize.GetModel(this.ID);
			if (this.model_summarize != null)
			{
				DataSet dutyGrade2 = this.duty_id.GetDutyGrade(base.modelAreaUser.ColumnID, this.model_summarize.UserId, DateTime.Now);
				this.ddlGrade.Items.Add(new ListItem("==全年级==", ""));
				if (dutyGrade2 == null || dutyGrade2.Tables[0].Rows.Count <= 0)
				{
					return;
				}
				using (IEnumerator enumerator2 = dutyGrade2.Tables[0].Rows.GetEnumerator())
				{
					while (enumerator2.MoveNext())
					{
						object obj2 = enumerator2.Current;
						DataRow dataRow2 = (DataRow)obj2;
						this.ddlGrade.Items.Add(new ListItem(dataRow2["GradeName"].ToString(), dataRow2["GradeId"].ToString()));
					}
					return;
				}
			}
			DataSet dutyGrade3 = this.duty_id.GetDutyGrade(base.modelAreaUser.ColumnID, userId, DateTime.Now);
			this.ddlGrade.Items.Add(new ListItem("==全年级==", ""));
			if (dutyGrade3 != null && dutyGrade3.Tables[0].Rows.Count > 0)
			{
				foreach (object obj3 in dutyGrade3.Tables[0].Rows)
				{
					DataRow dataRow3 = (DataRow)obj3;
					this.ddlGrade.Items.Add(new ListItem(dataRow3["GradeName"].ToString(), dataRow3["GradeId"].ToString()));
				}
			}
		}

		// Token: 0x06000100 RID: 256 RVA: 0x0001579C File Offset: 0x0001399C
		protected void btnSubmit_Click(object sender, EventArgs e)
		{
			Guid userId = new Guid(base.UserId);
			if (this.ID != Guid.Empty)
			{
				this.model_summarize = this.bllsummarize.GetModel(this.ID);
				this.model_summarize.ColumnId = new int?(base.modelAreaUser.ColumnID);
				this.model_summarize.ColumnPath = base.modelAreaUser.ColumnPath;
				if (!(this.ddlGrade.SelectedValue != ""))
				{
					base.ClientScript.RegisterClientScriptBlock(base.GetType(), "close", "<script>alert('当前年级值周人员已改变！');ColseWindow();</script>");
					return;
				}
				if (!(this.model_summarize.DutyId == this.duty_id.GetGradeDutyId(DateTime.Now, new Guid(this.ddlGrade.SelectedValue), userId).DutyId))
				{
					base.ClientScript.RegisterClientScriptBlock(base.GetType(), "close", "<script>alert('只能修改自己的值周小结！');ColseWindow();</script>");
					return;
				}
				this.model_summarize.DutyId = this.duty_id.GetGradeDutyId(DateTime.Now, new Guid(this.ddlGrade.SelectedValue), userId).DutyId;
				this.model_summarize.UserId = userId;
				this.model_summarize.CreateTime = new DateTime?(DateTime.Now);
				this.model_summarize.Content = this.text_xj.Text;
				if (this.bllsummarize.Update(this.model_summarize))
				{
					base.ClientScript.RegisterClientScriptBlock(base.GetType(), "close", "<script>alert('修改成功！');ColseWindow();</script>");
					return;
				}
			}
			else
			{
				this.model_summarize = new NXWRZ.Model.nxwrz_summarize();
				this.model_summarize.ColumnId = new int?(base.modelAreaUser.ColumnID);
				this.model_summarize.ColumnPath = base.modelAreaUser.ColumnPath;
				this.model_summarize.UserId = userId;
				this.model_summarize.CreateTime = new DateTime?(DateTime.Now);
				this.model_summarize.Content = this.text_xj.Text;
				if (this.ddlGrade.SelectedValue != "")
				{
					this.model_summarize.DutyId = this.duty_id.GetGradeDutyId(DateTime.Now, new Guid(this.ddlGrade.SelectedValue), userId).DutyId;
					if (this.bllsummarize.ExitDutyId(this.model_summarize.DutyId))
					{
						base.ClientScript.RegisterClientScriptBlock(base.GetType(), "close", "<script>alert('已添加值周！');ColseWindow();</script>");
						return;
					}
					if (this.bllsummarize.Add(this.model_summarize))
					{
						base.ClientScript.RegisterClientScriptBlock(base.GetType(), "close", "<script>alert('添加成功！');ColseWindow();</script>");
						return;
					}
				}
				else
				{
					DataSet dutyGrade = this.duty_id.GetDutyGrade(base.modelAreaUser.ColumnID, userId, DateTime.Now);
					if (dutyGrade != null && dutyGrade.Tables[0].Rows.Count > 0)
					{
						foreach (object obj in dutyGrade.Tables[0].Rows)
						{
							DataRow dataRow = (DataRow)obj;
							this.model_summarize.DutyId = this.duty_id.GetGradeDutyId(DateTime.Now, new Guid(dataRow["GradeId"].ToString()), userId).DutyId;
							if (this.bllsummarize.ExitDutyId(this.model_summarize.DutyId))
							{
								base.ClientScript.RegisterClientScriptBlock(base.GetType(), "close", "<script>alert('已添加值周！');ColseWindow();</script>");
							}
							else if (this.bllsummarize.Add(this.model_summarize))
							{
								base.ClientScript.RegisterClientScriptBlock(base.GetType(), "close", "<script>alert('添加成功！');ColseWindow();</script>");
							}
						}
					}
				}
			}
		}

		// Token: 0x06000101 RID: 257 RVA: 0x00015B90 File Offset: 0x00013D90
		protected void ddlGrade_SelectedIndexChanged(object sender, EventArgs e)
		{
			this.Show();
		}

		// Token: 0x040001B3 RID: 435
		private NXWRZ.BLL.nxwrz_summarize bllsummarize = new NXWRZ.BLL.nxwrz_summarize();

		// Token: 0x040001B4 RID: 436
		private NXWRZ.Model.nxwrz_summarize model_summarize = new NXWRZ.Model.nxwrz_summarize();

		// Token: 0x040001B5 RID: 437
		private JC_TermInfos modelTerm = new JC_TermInfos();

		// Token: 0x040001B6 RID: 438
		private NXWRZ.BLL.nxwrz_duty_users duty_id = new NXWRZ.BLL.nxwrz_duty_users();

		// Token: 0x040001B7 RID: 439
		public new Guid ID = Guid.Empty;

		// Token: 0x040001B8 RID: 440
		private NXWRZ.Model.nxwrz_dutys modelduty = new NXWRZ.Model.nxwrz_dutys();

		// Token: 0x040001B9 RID: 441
		private NXWRZ.BLL.nxwrz_dutys bllduty = new NXWRZ.BLL.nxwrz_dutys();

		// Token: 0x040001BA RID: 442
		protected HtmlForm form1;

		// Token: 0x040001BB RID: 443
		protected Panel pnlSearch;

		// Token: 0x040001BC RID: 444
		protected DropDownList ddlGrade;

		// Token: 0x040001BD RID: 445
		protected TextBox text_xj;

		// Token: 0x040001BE RID: 446
		protected Button btnSubmit;

		// Token: 0x040001BF RID: 447
		protected HiddenField hidId;
	}
}
