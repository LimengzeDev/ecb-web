using System;
using System.Text;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using XYArea.Basic;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Common;
using YunEdu.Model;

namespace YunEdu.Web.Admin.jc_infos
{
	// Token: 0x02000197 RID: 407
	public class JC_TeacherBirthDay : AdminCommonJC
	{
		// Token: 0x06000BA5 RID: 2981 RVA: 0x000FE68C File Offset: 0x000FC88C
		protected void Page_Load(object sender, EventArgs e)
		{
			GetRecordByPageOrder.BindDropDownList(this.ddlDepts, null, "", "DeptName", "ID", "请选择", "");
			this.DataBindMonth();
			if (!base.IsPostBack)
			{
				this.Area_Basic1.DefaultColumnPath = base.modelAreaUser.ColumnPath;
				if (DateTime.Now.Month.ToString().Length == 1)
				{
					this.ddlMonth.SelectedValue = "0" + DateTime.Now.Month.ToString();
				}
				else
				{
					this.ddlMonth.SelectedValue = DateTime.Now.Month.ToString();
				}
				this.hidMonth.Value = this.ddlMonth.SelectedValue;
			}
		}

		// Token: 0x06000BA6 RID: 2982 RVA: 0x000FE768 File Offset: 0x000FC968
		private string GetDeptWhere()
		{
			StringBuilder stringBuilder = new StringBuilder();
			if (!string.IsNullOrEmpty(this.hidDepts.Value))
			{
				stringBuilder.Append(" and ID=" + this.hidDepts.Value);
			}
			return stringBuilder.ToString();
		}

		// Token: 0x06000BA7 RID: 2983 RVA: 0x000FE7B0 File Offset: 0x000FC9B0
		private void DataBindMonth()
		{
			this.ddlMonth.Items.Clear();
			this.ddlMonth.Items.Add(new ListItem("全部", ""));
			this.ddlMonth.Items.Add(new ListItem("一月", "01"));
			this.ddlMonth.Items.Add(new ListItem("二月", "02"));
			this.ddlMonth.Items.Add(new ListItem("三月", "03"));
			this.ddlMonth.Items.Add(new ListItem("四月", "04"));
			this.ddlMonth.Items.Add(new ListItem("五月", "05"));
			this.ddlMonth.Items.Add(new ListItem("六月", "06"));
			this.ddlMonth.Items.Add(new ListItem("七月", "07"));
			this.ddlMonth.Items.Add(new ListItem("八月", "08"));
			this.ddlMonth.Items.Add(new ListItem("九月", "09"));
			this.ddlMonth.Items.Add(new ListItem("十月", "10"));
			this.ddlMonth.Items.Add(new ListItem("十一月", "11"));
			this.ddlMonth.Items.Add(new ListItem("十二月", "12"));
			if (!string.IsNullOrEmpty(this.hidMonth.Value))
			{
				this.ddlMonth.SelectedValue = this.hidMonth.Value;
			}
		}

		// Token: 0x06000BA8 RID: 2984 RVA: 0x000FE988 File Offset: 0x000FCB88
		public string BirthDayFormat(string strBirthDay)
		{
			if (!string.IsNullOrEmpty(strBirthDay))
			{
				DateTime dateTime = default(DateTime);
				if (DateTime.TryParse(strBirthDay, out dateTime))
				{
					return dateTime.Month.ToString() + "月" + dateTime.Day.ToString() + "日";
				}
			}
			return "";
		}

		// Token: 0x06000BA9 RID: 2985 RVA: 0x000FE9E2 File Offset: 0x000FCBE2
		protected override void OnLoadComplete(EventArgs e)
		{
			base.InitControlAuthority(this);
		}

		// Token: 0x0400189D RID: 6301
		private YunEdu.BLL.BM_Areas bllArea = new YunEdu.BLL.BM_Areas();

		// Token: 0x0400189E RID: 6302
		private YunEdu.Model.BM_Areas modelArea = new YunEdu.Model.BM_Areas();

		// Token: 0x0400189F RID: 6303
		private YunEdu.BLL.JC_TeacherDept bllTeacherDept = new YunEdu.BLL.JC_TeacherDept();

		// Token: 0x040018A0 RID: 6304
		protected HtmlForm form1;

		// Token: 0x040018A1 RID: 6305
		protected Panel pnlAdminTop;

		// Token: 0x040018A2 RID: 6306
		protected Area_Basic Area_Basic1;

		// Token: 0x040018A3 RID: 6307
		protected TextBox txtAreaName;

		// Token: 0x040018A4 RID: 6308
		protected DropDownList ddlDepts;

		// Token: 0x040018A5 RID: 6309
		protected DropDownList ddlMonth;

		// Token: 0x040018A6 RID: 6310
		protected TextBox txtName;

		// Token: 0x040018A7 RID: 6311
		protected HiddenField hidDepts;

		// Token: 0x040018A8 RID: 6312
		protected HiddenField hidMonth;
	}
}
