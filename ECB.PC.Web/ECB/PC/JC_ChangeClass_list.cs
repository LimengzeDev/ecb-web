using System;
using System.Data;
using System.Text;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using ECB.PC.BLL;
using ECB.PC.Model;
using Wuqi.Webdiyer;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Common;
using YunEdu.Model;

namespace ECB.PC.Web.ECB.PC
{
	// Token: 0x0200007B RID: 123
	public class JC_ChangeClass_list : AdminCommonJC
	{
		// Token: 0x06000308 RID: 776 RVA: 0x00039594 File Offset: 0x00037794
		protected void Page_Load(object sender, EventArgs e)
		{
			bool flag = !base.IsPostBack;
			if (flag)
			{
				this.bllTerm.BindTermList(this.ddlTerm, base.modelAreaUser.ColumnID);
				this.BindData();
			}
		}

		// Token: 0x06000309 RID: 777 RVA: 0x000395D8 File Offset: 0x000377D8
		public string GetWhere()
		{
			StringBuilder stringBuilder = new StringBuilder("1=1");
			bool flag = !string.IsNullOrEmpty(this.txtStudentName.Text.Trim());
			if (flag)
			{
				stringBuilder.AppendFormat(" and b.StudentName like '{0}%'", DataSecurity.FilteSQLStrAll(this.txtStudentName.Text.Trim()));
			}
			bool flag2 = !string.IsNullOrEmpty(this.txtStudentCode.Text.Trim());
			if (flag2)
			{
				stringBuilder.AppendFormat(" and b.StudentCode like '{0}%'", DataSecurity.FilteSQLStrAll(this.txtStudentCode.Text.Trim()));
			}
			bool flag3 = !string.IsNullOrEmpty(this.txtDate.Text.Trim());
			if (flag3)
			{
				stringBuilder.AppendFormat(" and CONVERT(date,a.CreateDate)=CONVERT(date,'{0}')", DataSecurity.FilteSQLStrAll(this.txtDate.Text.Trim()));
			}
			bool flag4 = !string.IsNullOrEmpty(this._termId);
			if (flag4)
			{
				stringBuilder.Append(" and a.TermId='" + this._termId + "'");
			}
			else
			{
				YunEdu.Model.JC_TermInfos jc_TermInfos = base.ModelTermInfos(base.modelAreaUser.ColumnID.ToString());
				Guid id = jc_TermInfos.ID;
				bool flag5 = true;
				if (!flag5)
				{
					return " and 1=2";
				}
				stringBuilder.Append(" and a.TermId='" + jc_TermInfos.ID.ToString() + "'");
			}
			return stringBuilder.ToString();
		}

		// Token: 0x0600030A RID: 778 RVA: 0x00039758 File Offset: 0x00037958
		public void BindData()
		{
			base.CheckIsHistory(false);
			string where = this.GetWhere();
			this.AspNetPager1.RecordCount = GetRecordByPageOrder.GetCount("JC_ChangeClass a left join JC_StudentInfos b on a.UserId=b.ID", where, null);
			DataSet list = GetRecordByPageOrder.GetList("JC_ChangeClass a left join JC_StudentInfos b on a.UserId=b.ID", this.AspNetPager1.PageSize, this.AspNetPager1.CurrentPageIndex, "a.*,b.StudentName,b.StudentCode,b.UserName", where, "a.CreateDate desc", null);
			bool flag = list != null && list.Tables.Count > 0;
			if (flag)
			{
				list.Tables[0].Columns.Add("Sex");
				list.Tables[0].Columns.Add("FromClass");
				list.Tables[0].Columns.Add("ToClass");
				list.Tables[0].Columns.Add("CreateUser");
			}
			this._dict = this.bllDict.GetList("DictTypeId=27").Tables[0];
			this.gvChangeClass.DataSource = list;
			this.gvChangeClass.DataBind();
		}

		// Token: 0x0600030B RID: 779 RVA: 0x00039880 File Offset: 0x00037A80
		private string TranslateCode(string typeId, string code)
		{
			DataRow[] array = this._dict.Select(string.Format("DictTypeId={0} and DictValue='{1}'", typeId, code));
			string result = string.Empty;
			bool flag = array.Length != 0;
			if (flag)
			{
				result = array[0]["DictText"].ToString();
			}
			return result;
		}

		// Token: 0x0600030C RID: 780 RVA: 0x000398CF File Offset: 0x00037ACF
		protected void AspNetPager1_PageChanged(object sender, EventArgs e)
		{
			this.BindData();
		}

		// Token: 0x0600030D RID: 781 RVA: 0x000398DC File Offset: 0x00037ADC
		protected void gvChangeClass_RowDataBound(object sender, GridViewRowEventArgs e)
		{
			bool flag = e.Row.RowType == DataControlRowType.DataRow;
			if (flag)
			{
				DataRowView dataRowView = (DataRowView)e.Row.DataItem;
				Guid id = new Guid(dataRowView["UserId"].ToString());
				Guid id2 = new Guid(dataRowView["FromClassId"].ToString());
				Guid id3 = new Guid(dataRowView["ToClassId"].ToString());
				Guid userId = new Guid(dataRowView["CreateUserId"].ToString());
				YunEdu.Model.JC_StudentInfos model = this.bllStudent.GetModel(id);
				ECB.PC.Model.JC_ClassInfos model2 = this.bllClass.GetModel(id2);
				ECB.PC.Model.JC_ClassInfos model3 = this.bllClass.GetModel(id3);
				Label label = e.Row.FindControl("lblSex") as Label;
				Label label2 = e.Row.FindControl("lblFromClass") as Label;
				Label label3 = e.Row.FindControl("lblToClass") as Label;
				Label label4 = e.Row.FindControl("lblCreateUser") as Label;
				bool flag2 = model != null;
				if (flag2)
				{
					label.Text = this.TranslateCode("27", model.Sex);
				}
				bool flag3 = model2 != null;
				if (flag3)
				{
					label2.Text = model2.ClassName;
				}
				bool flag4 = model3 != null;
				if (flag4)
				{
					label3.Text = model3.ClassName;
				}
				label4.Text = this.bllUser.GetCName(userId);
			}
		}

		// Token: 0x0600030E RID: 782 RVA: 0x000398CF File Offset: 0x00037ACF
		protected void btnSearch_Click(object sender, EventArgs e)
		{
			this.BindData();
		}

		// Token: 0x0400065F RID: 1631
		private YunEdu.BLL.JC_TermInfos bllTerm = new YunEdu.BLL.JC_TermInfos();

		// Token: 0x04000660 RID: 1632
		private YunEdu.BLL.JC_StudentInfos bllStudent = new YunEdu.BLL.JC_StudentInfos();

		// Token: 0x04000661 RID: 1633
		private YunEdu.BLL.Site_Dictionary bllDict = new YunEdu.BLL.Site_Dictionary();

		// Token: 0x04000662 RID: 1634
		private ECB.PC.BLL.JC_ClassInfos bllClass = new ECB.PC.BLL.JC_ClassInfos();

		// Token: 0x04000663 RID: 1635
		private YunEdu.BLL.aspnet_Users bllUser = new YunEdu.BLL.aspnet_Users();

		// Token: 0x04000664 RID: 1636
		private string _termId = string.Empty;

		// Token: 0x04000665 RID: 1637
		private DataTable _dict = new DataTable();

		// Token: 0x04000666 RID: 1638
		protected HtmlForm form1;

		// Token: 0x04000667 RID: 1639
		protected GridView gvChangeClass;

		// Token: 0x04000668 RID: 1640
		protected Panel pnlPage;

		// Token: 0x04000669 RID: 1641
		protected AspNetPager AspNetPager1;

		// Token: 0x0400066A RID: 1642
		protected DropDownList ddlTerm;

		// Token: 0x0400066B RID: 1643
		protected TextBox txtDate;

		// Token: 0x0400066C RID: 1644
		protected TextBox txtStudentName;

		// Token: 0x0400066D RID: 1645
		protected TextBox txtStudentCode;

		// Token: 0x0400066E RID: 1646
		protected Button btnSearch;
	}
}
