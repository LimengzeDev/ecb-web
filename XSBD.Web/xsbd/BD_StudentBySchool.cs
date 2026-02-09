using System;
using System.Text;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using Wuqi.Webdiyer;
using YunEdu.Authority;
using YunEdu.Common;

namespace XSBD.Web.xsbd
{
	// Token: 0x02000009 RID: 9
	public class BD_StudentBySchool : AdminCommonJC
	{
		// Token: 0x0600003A RID: 58 RVA: 0x0000479C File Offset: 0x0000299C
		protected void Page_Load(object sender, EventArgs e)
		{
			if (!base.IsPostBack)
			{
				this.Bind();
			}
		}

		// Token: 0x0600003B RID: 59 RVA: 0x000047C0 File Offset: 0x000029C0
		private void Bind()
		{
			base.CheckIsHistory(false);
			string where = this.GetWhere();
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(" BD_StudentInfo a left join Site_Dictionary b on a.Sex=b.DictValue and b.DictTypeId=27 ");
			string showField = " AdmissionTicket, StudentName,CastResult,EnrollWay,TelPhone,IdCardNo,b.DictText as Sex,IsRegistered ";
			this.AspNetPager1.RecordCount = GetRecordByPageOrder.GetCount(stringBuilder.ToString(), where, null);
			this.gvInfo.DataSource = GetRecordByPageOrder.GetList(stringBuilder.ToString(), this.AspNetPager1.PageSize, this.AspNetPager1.CurrentPageIndex, showField, where, "a.AdmissionTicket", null);
			this.gvInfo.DataBind();
		}

		// Token: 0x0600003C RID: 60 RVA: 0x00004850 File Offset: 0x00002A50
		private string GetWhere()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(" 1=1 ");
			if (!string.IsNullOrEmpty(base.Request.QueryString["AreaName"]) && !string.IsNullOrEmpty(base.Request.QueryString["RegistrationId"]))
			{
				string str = base.Request.QueryString["AreaName"];
				Guid guid = new Guid(base.Request.QueryString["RegistrationId"]);
				stringBuilder.Append(" and GraduateSchool='" + str + "' ");
				stringBuilder.Append(" and RegistrationId='" + guid + "' ");
			}
			if (this.txtSchool.Text.Trim() != "")
			{
				string text = this.txtSchool.Text;
				stringBuilder.Append(string.Concat(new string[]
				{
					" and ( AdmissionTicket like '%",
					text,
					"%' or StudentName like '%",
					text,
					"%' "
				}));
				stringBuilder.Append(string.Concat(new string[]
				{
					" or CastResult like '%",
					text,
					"%' or EnrollWay like '%",
					text,
					"%' or TelPhone like '%",
					text,
					"%' "
				}));
				stringBuilder.Append(string.Concat(new string[]
				{
					" or IdCardNo like '%",
					text,
					"%' or b.DictText like '%",
					text,
					"%' ) "
				}));
			}
			if (this.ddlIsRegistered.SelectedValue != "-1")
			{
				stringBuilder.Append(" and  IsRegistered=" + Convert.ToInt32(this.ddlIsRegistered.SelectedValue));
			}
			return stringBuilder.ToString();
		}

		// Token: 0x0600003D RID: 61 RVA: 0x00004A5D File Offset: 0x00002C5D
		protected void AspNetPager1_PageChanged(object sender, EventArgs e)
		{
			this.Bind();
		}

		// Token: 0x0600003E RID: 62 RVA: 0x00004A67 File Offset: 0x00002C67
		protected void btnselect_Click(object sender, EventArgs e)
		{
			this.Bind();
		}

		// Token: 0x0400002E RID: 46
		protected HtmlForm form1;

		// Token: 0x0400002F RID: 47
		protected Panel PnlJSearch;

		// Token: 0x04000030 RID: 48
		protected DropDownList ddlIsRegistered;

		// Token: 0x04000031 RID: 49
		protected TextBox txtSchool;

		// Token: 0x04000032 RID: 50
		protected Button btnselect;

		// Token: 0x04000033 RID: 51
		protected GridView gvInfo;

		// Token: 0x04000034 RID: 52
		protected AspNetPager AspNetPager1;
	}
}
