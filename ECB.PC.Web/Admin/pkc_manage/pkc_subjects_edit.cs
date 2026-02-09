using System;
using System.Data;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Common;
using YunEdu.Model;

namespace ECB.PC.Web.Admin.pkc_manage
{
	// Token: 0x020000BA RID: 186
	public class pkc_subjects_edit : AdminCommonJC
	{
		// Token: 0x06000526 RID: 1318 RVA: 0x0007B25C File Offset: 0x0007945C
		protected void Page_Load(object sender, EventArgs e)
		{
			bool flag = base.Request.QueryString["id"] != null;
			if (flag)
			{
				this.id = base.Request.QueryString["id"].ToString();
			}
			bool flag2 = base.Request.QueryString["testid"] != "";
			if (flag2)
			{
				this.testid = base.Request.QueryString["testid"].ToString();
			}
			bool flag3 = !base.IsPostBack;
			if (flag3)
			{
				this.BindData();
				this.DefaultDataBound();
			}
		}

		// Token: 0x06000527 RID: 1319 RVA: 0x00007CA4 File Offset: 0x00005EA4
		protected override void OnLoadComplete(EventArgs e)
		{
			base.InitControlAuthority(this);
		}

		// Token: 0x06000528 RID: 1320 RVA: 0x0007B30C File Offset: 0x0007950C
		private void DefaultDataBound()
		{
			bool flag = this.id != "" && this.id != null;
			if (flag)
			{
				this.modelsubjects = this.bllsubjects.GetModel(new Guid(this.id));
				bool flag2 = this.modelsubjects != null;
				if (flag2)
				{
					this.ddlPropertyCode.Enabled = false;
					this.txtSubjectName.Enabled = false;
					this.ddlPropertyCode.SelectedValue = this.modelsubjects.PropertyCode;
					this.modelsubjects.SubjectName = this.modelsubjects.SubjectName;
					this.txtSubjectName.Text = this.modelsubjects.SubjectName;
					this.txtOrderNum.Text = this.modelsubjects.OrderNum.ToString();
					this.txtBeginDate.Text = this.modelsubjects.StartTime.ToString();
					this.txtEndDate.Text = this.modelsubjects.EndTime.ToString();
				}
			}
		}

		// Token: 0x06000529 RID: 1321 RVA: 0x0007B440 File Offset: 0x00079640
		private void BindData()
		{
			DataTable dt = this.bllDictionary.GetList("DictTypeId=48 or DictTypeId=73").Tables[0];
			GetRecordByPageOrder.BindDropDownList(this.ddlPropertyCode, dt, 48, "请选择", "");
		}

		// Token: 0x0600052A RID: 1322 RVA: 0x0007B488 File Offset: 0x00079688
		protected void btnSubmit_Click(object sender, EventArgs e)
		{
			this.modeltests = this.blltests.GetModel(new Guid(this.testid));
			string text = "add";
			bool flag = this.id != "" && this.id != null;
			if (flag)
			{
				text = "edit";
				this.modelsubjects = this.bllsubjects.GetModel(new Guid(this.id));
			}
			else
			{
				this.modelsubjects = new YunEdu.Model.PKC_Subjects();
			}
			this.modelsubjects.OrderNum = new int?(int.Parse(this.txtOrderNum.Text));
			this.modelsubjects.StartTime = new DateTime?(DateTime.Parse(this.txtBeginDate.Text));
			this.modelsubjects.EndTime = new DateTime?(DateTime.Parse(this.txtEndDate.Text));
			this.modelsubjects.SchoolYear = this.modeltests.SchoolYear;
			DateTime value = this.modeltests.TestEndDate.Value;
			bool flag2 = this.modeltests.TestStartDate <= this.modelsubjects.StartTime && this.modelsubjects.StartTime <= value.AddDays(1.0) && this.modeltests.TestStartDate <= this.modelsubjects.EndTime && this.modelsubjects.EndTime <= value.AddDays(1.0);
			if (flag2)
			{
				bool flag3 = text.Equals("add");
				if (flag3)
				{
					this.modelsubjects.SubjectName = StringHelper.FilterIllegalWords(this.txtSubjectName.Text);
					this.modelsubjects.PropertyCode = this.ddlPropertyCode.SelectedValue;
					this.modelsubjects.TestId = new Guid(this.testid);
					bool flag4 = this.bllsubjects.Add(this.modelsubjects);
					if (flag4)
					{
						MessageBox.Show(this, "添加成功!");
						this.Page.ClientScript.RegisterClientScriptBlock(base.GetType(), "msg", "<script>Reload();</script>");
					}
				}
				else
				{
					bool flag5 = this.bllsubjects.Update(this.modelsubjects);
					if (flag5)
					{
						MessageBox.Show(this, "设置成功!所有科目设置完成后请进入第3步：考生管理");
						this.Page.ClientScript.RegisterClientScriptBlock(base.GetType(), "msg", "<script>Reload();</script>");
					}
				}
			}
			else
			{
				MessageBox.Show(this, "各科考试时间必须在本次考试时间段内");
			}
		}

		// Token: 0x04000A69 RID: 2665
		private string id = "";

		// Token: 0x04000A6A RID: 2666
		private string testid = "";

		// Token: 0x04000A6B RID: 2667
		private YunEdu.BLL.PKC_Subjects bllsubjects = new YunEdu.BLL.PKC_Subjects();

		// Token: 0x04000A6C RID: 2668
		private YunEdu.Model.PKC_Subjects modelsubjects = new YunEdu.Model.PKC_Subjects();

		// Token: 0x04000A6D RID: 2669
		private YunEdu.BLL.PKC_Tests blltests = new YunEdu.BLL.PKC_Tests();

		// Token: 0x04000A6E RID: 2670
		private YunEdu.Model.PKC_Tests modeltests = new YunEdu.Model.PKC_Tests();

		// Token: 0x04000A6F RID: 2671
		private YunEdu.BLL.Site_Dictionary bllDictionary = new YunEdu.BLL.Site_Dictionary();

		// Token: 0x04000A70 RID: 2672
		protected HtmlForm form1;

		// Token: 0x04000A71 RID: 2673
		protected TextBox txtSubjectName;

		// Token: 0x04000A72 RID: 2674
		protected RequiredFieldValidator RequiredFieldValidator1;

		// Token: 0x04000A73 RID: 2675
		protected DropDownList ddlPropertyCode;

		// Token: 0x04000A74 RID: 2676
		protected RequiredFieldValidator RequiredFieldValidator2;

		// Token: 0x04000A75 RID: 2677
		protected TextBox txtOrderNum;

		// Token: 0x04000A76 RID: 2678
		protected RequiredFieldValidator RequiredFieldValidator3;

		// Token: 0x04000A77 RID: 2679
		protected RegularExpressionValidator RegularExpressionValidator1;

		// Token: 0x04000A78 RID: 2680
		protected TextBox txtBeginDate;

		// Token: 0x04000A79 RID: 2681
		protected RequiredFieldValidator RequiredFieldValidator4;

		// Token: 0x04000A7A RID: 2682
		protected TextBox txtEndDate;

		// Token: 0x04000A7B RID: 2683
		protected RequiredFieldValidator RequiredFieldValidator5;

		// Token: 0x04000A7C RID: 2684
		protected Button btnSubmit;
	}
}
