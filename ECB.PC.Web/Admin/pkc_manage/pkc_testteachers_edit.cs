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
	// Token: 0x020000BF RID: 191
	public class pkc_testteachers_edit : AdminCommonJC
	{
		// Token: 0x06000564 RID: 1380 RVA: 0x0008495C File Offset: 0x00082B5C
		protected void Page_Load(object sender, EventArgs e)
		{
			bool flag = base.Request.QueryString["id"] != null;
			if (flag)
			{
				this.id = base.Request.QueryString["id"].ToString();
			}
			bool flag2 = base.Request.QueryString["testid"] != null;
			if (flag2)
			{
				this._testid = base.Request.QueryString["testid"].ToString();
			}
			bool flag3 = !this.Page.IsPostBack;
			if (flag3)
			{
				bool flag4 = !base.IsPostBack;
				if (flag4)
				{
					this.InitControls();
					this.DefaultDataBound();
				}
			}
		}

		// Token: 0x06000565 RID: 1381 RVA: 0x00007CA4 File Offset: 0x00005EA4
		protected override void OnLoadComplete(EventArgs e)
		{
			base.InitControlAuthority(this);
		}

		// Token: 0x06000566 RID: 1382 RVA: 0x00084A18 File Offset: 0x00082C18
		private void DefaultDataBound()
		{
			bool flag = this.id != "";
			if (flag)
			{
				this.pnlxuanze.Visible = false;
				this.modeltestteachers = this.blltestteachers.GetModel(new Guid(this.id));
				this.txtTeachers.Text = GetRecordByPageOrder.GetModelField("UserInfos", "TName", "UserId='" + this.modeltestteachers.UserId.ToString() + "'");
				this.ddlPosition.SelectedValue = this.modeltestteachers.Position.ToString();
			}
		}

		// Token: 0x06000567 RID: 1383 RVA: 0x00084AD0 File Offset: 0x00082CD0
		private void InitControls()
		{
			DataTable dt = this.bllDictionary.GetList("DictTypeId=78").Tables[0];
			GetRecordByPageOrder.BindDropDownList(this.ddlPosition, dt, 78, "请选择", "");
		}

		// Token: 0x06000568 RID: 1384 RVA: 0x00084B18 File Offset: 0x00082D18
		protected void btnAddTeacher_Click(object sender, EventArgs e)
		{
			bool flag = GetRecordByPageOrder.GetCount("PKC_TestTeachers", "TestId='" + this._testid + "' and Position=1 and JianKaoCount is not null", null) != 0;
			if (flag)
			{
				MessageBox.Show(this, "由于已经为每位老师安排了监考场数，无法修改！");
			}
			else
			{
				YunEdu.BLL.PKC_Tests pkc_Tests = new YunEdu.BLL.PKC_Tests();
				YunEdu.Model.PKC_Tests pkc_Tests2 = new YunEdu.Model.PKC_Tests();
				pkc_Tests2 = pkc_Tests.GetModel(new Guid(this._testid));
				Guid testTeacherId = Guid.Empty;
				string a = "add";
				int count = GetRecordByPageOrder.GetCount("PKC_TestUsers", "TestId='" + this._testid + "'and PropertyCode=" + 1.ToString(), null);
				int count2 = GetRecordByPageOrder.GetCount("PKC_TestUsers", "TestId='" + this._testid + "' and PropertyCode=" + 2.ToString(), null);
				bool flag2 = this.id != "" && this.id != null;
				if (flag2)
				{
					a = "edit";
					this.modeltestteachers = this.blltestteachers.GetModel(new Guid(this.id));
				}
				else
				{
					testTeacherId = Guid.NewGuid();
					this.modeltestteachers = this.blltestteachers.GetModel(testTeacherId);
				}
				string selectedValue = this.ddlPosition.SelectedValue;
				this.modeltestteachers.Position = new int?(int.Parse(selectedValue));
				bool flag3 = a == "add";
				if (flag3)
				{
					bool flag4 = GetRecordByPageOrder.GetCount("PKC_TestTeachers", "TestId='" + this._testid + "' and Position=1 and JianKaoCount is not null", null) != 0;
					if (flag4)
					{
						MessageBox.Show(this, "由于已经为每位老师安排了监考场数，无法增加");
					}
					else
					{
						this.modeltestteachers.CreateTime = new DateTime?(DateTime.Now);
						this.modeltestteachers.ColumnId = new int?(base.modelAreaUser.ColumnID);
						this.modeltestteachers.ColumnPath = base.modelAreaUser.ColumnPath;
						this.modeltestteachers.TestId = new Guid(this._testid);
						string modelField = GetRecordByPageOrder.GetModelField("UserInfos", "UserID", "UserNo='" + this.hfldTeacher.Value + "'");
						this.modeltestteachers.UserId = new Guid(modelField);
						this.modeltestteachers.SchoolYear = pkc_Tests2.SchoolYear;
						bool flag5 = this.blltestteachers.Add(this.modeltestteachers);
						if (flag5)
						{
							MessageBox.Show(this, "添加成功!");
							this.Page.ClientScript.RegisterClientScriptBlock(base.GetType(), "msg1", "<script>Reload();</script>");
						}
					}
				}
				else
				{
					bool flag6 = this.blltestteachers.Update(this.modeltestteachers);
					if (flag6)
					{
						MessageBox.Show(this, "编辑成功!");
						this.Page.ClientScript.RegisterClientScriptBlock(base.GetType(), "msg", "<script>Reload();</script>");
					}
				}
			}
		}

		// Token: 0x04000B1E RID: 2846
		private YunEdu.BLL.PKC_TestTeachers blltestteachers = new YunEdu.BLL.PKC_TestTeachers();

		// Token: 0x04000B1F RID: 2847
		private YunEdu.Model.PKC_TestTeachers modeltestteachers = new YunEdu.Model.PKC_TestTeachers();

		// Token: 0x04000B20 RID: 2848
		private YunEdu.BLL.UserInfos blluserinfos = new YunEdu.BLL.UserInfos();

		// Token: 0x04000B21 RID: 2849
		private YunEdu.Model.UserInfos modeluserinfos = new YunEdu.Model.UserInfos();

		// Token: 0x04000B22 RID: 2850
		private YunEdu.BLL.Site_Dictionary bllDictionary = new YunEdu.BLL.Site_Dictionary();

		// Token: 0x04000B23 RID: 2851
		private YunEdu.BLL.BM_Areas bllArea = new YunEdu.BLL.BM_Areas();

		// Token: 0x04000B24 RID: 2852
		private YunEdu.Model.BM_Areas modelArea = new YunEdu.Model.BM_Areas();

		// Token: 0x04000B25 RID: 2853
		private string id = "";

		// Token: 0x04000B26 RID: 2854
		private string _testid = "";

		// Token: 0x04000B27 RID: 2855
		protected HtmlForm form1;

		// Token: 0x04000B28 RID: 2856
		protected HiddenField hfldTeacher;

		// Token: 0x04000B29 RID: 2857
		protected TextBox txtTeachers;

		// Token: 0x04000B2A RID: 2858
		protected Panel pnlxuanze;

		// Token: 0x04000B2B RID: 2859
		protected HtmlAnchor aBtn;

		// Token: 0x04000B2C RID: 2860
		protected DropDownList ddlPosition;

		// Token: 0x04000B2D RID: 2861
		protected Button btnAdd;
	}
}
