using System;
using System.Data;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using ECB.PC.BLL;
using ECB.PC.Model;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Common;
using YunEdu.Model;

namespace ECB.PC.Web.ECB.PC
{
	// Token: 0x02000069 RID: 105
	public class ecb_Teaching_edit : AdminCommonJC
	{
		// Token: 0x06000296 RID: 662 RVA: 0x00030704 File Offset: 0x0002E904
		protected void Page_Load(object sender, EventArgs e)
		{
			bool flag = !string.IsNullOrEmpty(base.Request.QueryString["id"]);
			if (flag)
			{
				Guid.TryParse(base.Request.QueryString["id"], out this.Id);
			}
			bool flag2 = !base.IsPostBack;
			if (flag2)
			{
				this.Bind();
				this.Show();
			}
		}

		// Token: 0x06000297 RID: 663 RVA: 0x00030774 File Offset: 0x0002E974
		public void Bind()
		{
			YunEdu.Model.JC_TermInfos curTerm = new YunEdu.BLL.JC_TermInfos().GetCurTerm(base.modelAreaUser.ColumnID);
			bool flag = curTerm != null;
			if (flag)
			{
				DataTable dataSource = new YunEdu.BLL.JC_GradeInfos().GetList(string.Concat(new string[]
				{
					"SchoolColumnPath='",
					base.modelAreaUser.ColumnPath,
					"' AND SchoolYear='",
					curTerm.SchoolYear,
					"' ORDER BY OrderId"
				})).Tables[0];
				this.ddlGrade.DataSource = dataSource;
				this.ddlGrade.DataValueField = "ID";
				this.ddlGrade.DataTextField = "GradeName";
				this.ddlGrade.DataBind();
				this.ddlGrade.Items.Insert(0, new ListItem("==请选择==", "-1"));
			}
			else
			{
				this.ddlGrade.Items.Clear();
				this.ddlGrade.Items.Insert(0, new ListItem("==请选择==", "-1"));
			}
			DataTable dataSource2 = new ECB.PC.BLL.ecb_FunctionRoom().GetList("ColumnId='" + base.modelAreaUser.ColumnID.ToString() + "'").Tables[0];
			this.ddlPlace.DataSource = dataSource2;
			this.ddlPlace.DataValueField = "ID";
			this.ddlPlace.DataTextField = "RoomName";
			this.ddlPlace.DataBind();
			this.ddlPlace.Items.Insert(0, new ListItem("==请选择==", "-1"));
			this.ddlClass.Items.Clear();
			this.ddlClass.Items.Insert(0, new ListItem("==请选择==", "-1"));
			this.ddlSubject.Items.Clear();
			this.ddlSubject.Items.Insert(0, new ListItem("==请选择==", "-1"));
		}

		// Token: 0x06000298 RID: 664 RVA: 0x00030980 File Offset: 0x0002EB80
		public void Show()
		{
			this.modelTeaching = this.bllTeaching.GetModel(this.Id);
			bool flag = this.modelTeaching != null;
			if (flag)
			{
				bool flag2 = !string.IsNullOrEmpty(this.modelTeaching.GradeId.ToString());
				if (flag2)
				{
					DataTable dataSource = new YunEdu.BLL.JC_ClassInfos().GetList("GradeId='" + this.modelTeaching.GradeId.ToString() + "'", "*", "OrderId").Tables[0];
					this.ddlClass.DataSource = dataSource;
					this.ddlClass.DataValueField = "ID";
					this.ddlClass.DataTextField = "ClassName";
					this.ddlClass.DataBind();
					this.ddlClass.Items.Insert(0, new ListItem("==请选择==", "-1"));
					DataTable dataSource2 = new ECB.PC.BLL.ecb_reboot_config().GetList("DictText,DictValue", "dbo.JC_GradeSubjectConfig a LEFT JOIN dbo.Site_Dictionary b ON a.SubjectCode=b.DictValue AND DictTypeId=28 LEFT JOIN dbo.JC_GradeInfos c ON a.GradeCode=c.GradeCode AND a.ColumnId=c.SchoolColumnId", "c.ID='" + this.modelTeaching.GradeId.ToString() + "' ORDER BY SubjectCode").Tables[0];
					this.ddlSubject.DataSource = dataSource2;
					this.ddlSubject.DataValueField = "DictValue";
					this.ddlSubject.DataTextField = "DictText";
					this.ddlSubject.DataBind();
					this.ddlSubject.Items.Insert(0, new ListItem("==请选择==", "-1"));
					this.ddlGrade.SelectedValue = this.modelTeaching.GradeId.ToString();
					this.ddlClass.SelectedValue = this.modelTeaching.ClassId.ToString();
					this.ddlSubject.SelectedValue = this.modelTeaching.SubjectCode.ToString();
				}
				this.ddlPlace.SelectedValue = this.modelTeaching.PlaceId.ToString();
				this.txtWeekClass.Text = this.modelTeaching.WeekClass.ToString();
				this.txtWeekEvenClassNum.Text = this.modelTeaching.WeekEvenClassNum.ToString();
				this.txtAlwayEvenClassNum.Text = this.modelTeaching.AlwayEvenClassNum.ToString();
				TextBox textBox = this.txtWXWeekClass;
				int? wxweekClass = this.modelTeaching.WXWeekClass;
				int num = 0;
				textBox.Text = ((wxweekClass.GetValueOrDefault() == num & wxweekClass != null) ? "" : this.modelTeaching.WXWeekClass.ToString());
				this.txtMessage.Text = this.modelTeaching.Message;
				YunEdu.Model.aspnet_Membership model = new YunEdu.BLL.aspnet_Membership().GetModel(this.modelTeaching.TeacherId);
				bool flag3 = model != null;
				if (flag3)
				{
					this.txtTeacher.Text = model.CName;
					this.TeacherId.Value = model.UserId.ToString();
				}
			}
		}

		// Token: 0x06000299 RID: 665 RVA: 0x00030CE8 File Offset: 0x0002EEE8
		protected void btnSubmit_Click(object sender, EventArgs e)
		{
			this.modelTeaching = this.bllTeaching.GetModel(this.Id);
			YunEdu.Model.aspnet_Membership model = new YunEdu.BLL.aspnet_Membership().GetModel(new Guid(this.TeacherId.Value));
			bool flag = model != null;
			if (flag)
			{
				bool flag2 = this.modelTeaching != null;
				if (flag2)
				{
					this.modelTeaching.GradeId = new Guid(this.ddlGrade.SelectedValue);
					this.modelTeaching.ClassId = new Guid(this.ddlClass.SelectedValue);
					this.modelTeaching.SubjectCode = this.ddlSubject.SelectedValue;
					this.modelTeaching.TeacherId = new Guid(this.TeacherId.Value);
					bool flag3 = this.ddlPlace.SelectedValue != "-1";
					if (flag3)
					{
						this.modelTeaching.PlaceId = new Guid(this.ddlPlace.SelectedValue);
					}
					this.modelTeaching.WeekClass = new int?(int.Parse(this.txtWeekClass.Text));
					this.modelTeaching.WeekEvenClassNum = new int?(int.Parse(this.txtWeekEvenClassNum.Text));
					this.modelTeaching.AlwayEvenClassNum = new int?(int.Parse(this.txtAlwayEvenClassNum.Text));
					this.modelTeaching.WXWeekClass = new int?(int.Parse((this.txtWXWeekClass.Text == "") ? "0" : this.txtWXWeekClass.Text));
					this.modelTeaching.Message = StringHelper.FilterIllegalWords(this.txtMessage.Text);
					this.modelTeaching.ColumnId = base.modelAreaUser.ColumnID;
					this.modelTeaching.ColumnPath = base.modelAreaUser.ColumnPath;
					bool flag4 = this.bllTeaching.Update(this.modelTeaching);
					if (flag4)
					{
						MessageBox.ResponseScript(this, "showMessage('true','修改成功！',1)");
					}
					else
					{
						MessageBox.ResponseScript(this, "showMessage('true','修改失败！',0)");
					}
				}
				else
				{
					this.modelTeaching = new ECB.PC.Model.ecb_Teaching();
					this.modelTeaching.GradeId = new Guid(this.ddlGrade.SelectedValue);
					this.modelTeaching.ClassId = new Guid(this.ddlClass.SelectedValue);
					this.modelTeaching.SubjectCode = this.ddlSubject.SelectedValue;
					this.modelTeaching.TeacherId = new Guid(this.TeacherId.Value);
					bool flag5 = this.ddlPlace.SelectedValue != "-1";
					if (flag5)
					{
						this.modelTeaching.PlaceId = new Guid(this.ddlPlace.SelectedValue);
					}
					this.modelTeaching.WeekClass = new int?(int.Parse(this.txtWeekClass.Text));
					this.modelTeaching.WeekEvenClassNum = new int?(int.Parse(this.txtWeekEvenClassNum.Text));
					this.modelTeaching.AlwayEvenClassNum = new int?(int.Parse(this.txtAlwayEvenClassNum.Text));
					this.modelTeaching.WXWeekClass = new int?(int.Parse((this.txtWXWeekClass.Text == "") ? "0" : this.txtWXWeekClass.Text));
					this.modelTeaching.Message = StringHelper.FilterIllegalWords(this.txtMessage.Text);
					this.modelTeaching.ColumnId = base.modelAreaUser.ColumnID;
					this.modelTeaching.ColumnPath = base.modelAreaUser.ColumnPath;
					bool flag6 = this.bllTeaching.Add(this.modelTeaching);
					if (flag6)
					{
						MessageBox.ResponseScript(this, "showMessage('true','新增成功！',1)");
					}
					else
					{
						MessageBox.ResponseScript(this, "showMessage('true','新增失败！',0)");
					}
				}
			}
			else
			{
				MessageBox.ResponseScript(this, "showMessage('true','教师【" + this.txtTeacher.Text.Trim() + "】已被删除！',0)");
			}
		}

		// Token: 0x0600029A RID: 666 RVA: 0x00031114 File Offset: 0x0002F314
		protected void ddlGrade_SelectedIndexChanged(object sender, EventArgs e)
		{
			bool flag = this.ddlGrade.SelectedValue == "-1";
			if (flag)
			{
				this.ddlClass.Items.Clear();
				this.ddlClass.Items.Insert(0, new ListItem("==请选择==", "-1"));
				this.ddlSubject.Items.Clear();
				this.ddlSubject.Items.Insert(0, new ListItem("==请选择==", "-1"));
			}
			else
			{
				DataTable dataSource = new YunEdu.BLL.JC_ClassInfos().GetList("GradeId='" + this.ddlGrade.SelectedValue + "'", "*", "OrderId").Tables[0];
				this.ddlClass.DataSource = dataSource;
				this.ddlClass.DataValueField = "ID";
				this.ddlClass.DataTextField = "ClassName";
				this.ddlClass.DataBind();
				this.ddlClass.Items.Insert(0, new ListItem("==请选择==", "-1"));
				DataTable dataSource2 = new ECB.PC.BLL.ecb_reboot_config().GetList("DictText,DictValue", "dbo.JC_GradeSubjectConfig a LEFT JOIN dbo.Site_Dictionary b ON a.SubjectCode=b.DictValue AND DictTypeId=28 LEFT JOIN dbo.JC_GradeInfos c ON a.GradeCode=c.GradeCode AND a.ColumnId=c.SchoolColumnId", "c.ID='" + this.ddlGrade.SelectedValue + "' ORDER BY SubjectCode").Tables[0];
				this.ddlSubject.DataSource = dataSource2;
				this.ddlSubject.DataValueField = "DictValue";
				this.ddlSubject.DataTextField = "DictText";
				this.ddlSubject.DataBind();
				this.ddlSubject.Items.Insert(0, new ListItem("==请选择==", "-1"));
			}
		}

		// Token: 0x0400056C RID: 1388
		private Guid Id = Guid.Empty;

		// Token: 0x0400056D RID: 1389
		private ECB.PC.Model.ecb_Teaching modelTeaching = new ECB.PC.Model.ecb_Teaching();

		// Token: 0x0400056E RID: 1390
		private ECB.PC.BLL.ecb_Teaching bllTeaching = new ECB.PC.BLL.ecb_Teaching();

		// Token: 0x0400056F RID: 1391
		protected HtmlForm form1;

		// Token: 0x04000570 RID: 1392
		protected DropDownList ddlGrade;

		// Token: 0x04000571 RID: 1393
		protected DropDownList ddlClass;

		// Token: 0x04000572 RID: 1394
		protected DropDownList ddlSubject;

		// Token: 0x04000573 RID: 1395
		protected DropDownList ddlPlace;

		// Token: 0x04000574 RID: 1396
		protected TextBox txtTeacher;

		// Token: 0x04000575 RID: 1397
		protected HiddenField TeacherId;

		// Token: 0x04000576 RID: 1398
		protected HtmlInputButton btnClassSearch;

		// Token: 0x04000577 RID: 1399
		protected TextBox txtWeekClass;

		// Token: 0x04000578 RID: 1400
		protected TextBox txtWeekEvenClassNum;

		// Token: 0x04000579 RID: 1401
		protected TextBox txtAlwayEvenClassNum;

		// Token: 0x0400057A RID: 1402
		protected TextBox txtWXWeekClass;

		// Token: 0x0400057B RID: 1403
		protected TextBox txtMessage;

		// Token: 0x0400057C RID: 1404
		protected Button btnSubmit;
	}
}
