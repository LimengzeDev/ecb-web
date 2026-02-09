using System;
using System.Data;
using System.Text;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using Wuqi.Webdiyer;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Common;
using YunEdu.Model;

namespace YunEdu.Web.Admin.jc_infos
{
	// Token: 0x020000D3 RID: 211
	public class JC_ChangeClass_list : AdminCommonJC
	{
		// Token: 0x060005CA RID: 1482 RVA: 0x0008042F File Offset: 0x0007E62F
		protected void Page_Load(object sender, EventArgs e)
		{
			if (!base.IsPostBack)
			{
				this.bllTerm.BindTermList(this.ddlTerm, base.modelAreaUser.ColumnID);
				this.BindData();
			}
		}

		// Token: 0x060005CB RID: 1483 RVA: 0x0008045C File Offset: 0x0007E65C
		public string GetWhere()
		{
			StringBuilder stringBuilder = new StringBuilder("1=1");
			if (!string.IsNullOrEmpty(this.txtStudentName.Text.Trim()))
			{
				stringBuilder.AppendFormat(" and b.StudentName like '{0}%'", DataSecurity.FilteSQLStrAll(this.txtStudentName.Text.Trim()));
			}
			if (!string.IsNullOrEmpty(this.txtStudentCode.Text.Trim()))
			{
				stringBuilder.AppendFormat(" and b.StudentCode like '{0}%'", DataSecurity.FilteSQLStrAll(this.txtStudentCode.Text.Trim()));
			}
			if (!string.IsNullOrEmpty(this.txtDate.Text.Trim()))
			{
				stringBuilder.AppendFormat(" and CONVERT(date,a.CreateDate)=CONVERT(date,'{0}')", DataSecurity.FilteSQLStrAll(this.txtDate.Text.Trim()));
			}
			if (!string.IsNullOrEmpty(this._termId))
			{
				stringBuilder.Append(" and a.TermId='" + this._termId + "'");
			}
			else
			{
				YunEdu.Model.JC_TermInfos jc_TermInfos = base.ModelTermInfos(base.modelAreaUser.ColumnID.ToString());
				Guid id = jc_TermInfos.ID;
				stringBuilder.Append(" and a.TermId='" + jc_TermInfos.ID + "'");
			}
			return stringBuilder.ToString();
		}

		// Token: 0x060005CC RID: 1484 RVA: 0x00080590 File Offset: 0x0007E790
		public void BindData()
		{
			base.CheckIsHistory(false);
			string where = this.GetWhere();
			this.AspNetPager1.RecordCount = GetRecordByPageOrder.GetCount("JC_ChangeClass a left join JC_StudentInfos b on a.UserId=b.ID", where, null);
			DataSet list = GetRecordByPageOrder.GetList("JC_ChangeClass a left join JC_StudentInfos b on a.UserId=b.ID", this.AspNetPager1.PageSize, this.AspNetPager1.CurrentPageIndex, "a.*,b.StudentName,b.StudentCode,b.UserName", where, "a.CreateDate desc", null);
			if (list != null && list.Tables.Count > 0)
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

		// Token: 0x060005CD RID: 1485 RVA: 0x000806A8 File Offset: 0x0007E8A8
		private string TranslateCode(string typeId, string code)
		{
			DataRow[] array = this._dict.Select(string.Format("DictTypeId={0} and DictValue='{1}'", typeId, code));
			string result = string.Empty;
			if (array.Length > 0)
			{
				result = array[0]["DictText"].ToString();
			}
			return result;
		}

		// Token: 0x060005CE RID: 1486 RVA: 0x000806ED File Offset: 0x0007E8ED
		protected void AspNetPager1_PageChanged(object sender, EventArgs e)
		{
			this.BindData();
		}

		// Token: 0x060005CF RID: 1487 RVA: 0x000806F8 File Offset: 0x0007E8F8
		protected void gvChangeClass_RowDataBound(object sender, GridViewRowEventArgs e)
		{
			if (e.Row.RowType == DataControlRowType.DataRow)
			{
				DataRowView dataRowView = (DataRowView)e.Row.DataItem;
				Guid id = new Guid(dataRowView["UserId"].ToString());
				Guid id2 = new Guid(dataRowView["FromClassId"].ToString());
				Guid id3 = new Guid(dataRowView["ToClassId"].ToString());
				Guid userId = new Guid(dataRowView["CreateUserId"].ToString());
				YunEdu.Model.JC_StudentInfos model = this.bllStudent.GetModel(id);
				YunEdu.Model.JC_ClassInfos model2 = this.bllClass.GetModel(id2);
				YunEdu.Model.JC_ClassInfos model3 = this.bllClass.GetModel(id3);
				Label label = e.Row.FindControl("lblSex") as Label;
				Label label2 = e.Row.FindControl("lblFromClass") as Label;
				Label label3 = e.Row.FindControl("lblToClass") as Label;
				Label label4 = e.Row.FindControl("lblCreateUser") as Label;
				if (model != null)
				{
					label.Text = this.TranslateCode("27", model.Sex);
				}
				if (model2 != null)
				{
					label2.Text = model2.ClassName;
				}
				if (model3 != null)
				{
					label3.Text = model3.ClassName;
				}
				label4.Text = this.bllUser.GetCName(userId);
			}
		}

		// Token: 0x060005D0 RID: 1488 RVA: 0x0008085E File Offset: 0x0007EA5E
		protected void btnSearch_Click(object sender, EventArgs e)
		{
			this.BindData();
		}

		// Token: 0x04000B95 RID: 2965
		private YunEdu.BLL.JC_TermInfos bllTerm = new YunEdu.BLL.JC_TermInfos();

		// Token: 0x04000B96 RID: 2966
		private YunEdu.BLL.JC_StudentInfos bllStudent = new YunEdu.BLL.JC_StudentInfos();

		// Token: 0x04000B97 RID: 2967
		private YunEdu.BLL.Site_Dictionary bllDict = new YunEdu.BLL.Site_Dictionary();

		// Token: 0x04000B98 RID: 2968
		private YunEdu.BLL.JC_ClassInfos bllClass = new YunEdu.BLL.JC_ClassInfos();

		// Token: 0x04000B99 RID: 2969
		private YunEdu.BLL.aspnet_Users bllUser = new YunEdu.BLL.aspnet_Users();

		// Token: 0x04000B9A RID: 2970
		private string _termId = string.Empty;

		// Token: 0x04000B9B RID: 2971
		private DataTable _dict = new DataTable();

		// Token: 0x04000B9C RID: 2972
		protected HtmlForm form1;

		// Token: 0x04000B9D RID: 2973
		protected GridView gvChangeClass;

		// Token: 0x04000B9E RID: 2974
		protected Panel pnlPage;

		// Token: 0x04000B9F RID: 2975
		protected AspNetPager AspNetPager1;

		// Token: 0x04000BA0 RID: 2976
		protected DropDownList ddlTerm;

		// Token: 0x04000BA1 RID: 2977
		protected TextBox txtDate;

		// Token: 0x04000BA2 RID: 2978
		protected TextBox txtStudentName;

		// Token: 0x04000BA3 RID: 2979
		protected TextBox txtStudentCode;

		// Token: 0x04000BA4 RID: 2980
		protected Button btnSearch;
	}
}
