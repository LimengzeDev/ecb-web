using System;
using System.Collections.Generic;
using System.Data;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using YunEdu.BLL;
using YunEdu.Model;

namespace YunEdu.Web.Admin.jc_infos
{
	// Token: 0x020001B7 RID: 439
	public class StuRegReCard : Page
	{
		// Token: 0x06000CB8 RID: 3256 RVA: 0x00118994 File Offset: 0x00116B94
		protected void Page_Load(object sender, EventArgs e)
		{
			this.stuId = base.Request.QueryString["studentID"];
			if (!base.IsPostBack && !string.IsNullOrEmpty(this.stuId))
			{
				this.InitData();
			}
		}

		// Token: 0x06000CB9 RID: 3257 RVA: 0x001189CC File Offset: 0x00116BCC
		private void InitData()
		{
			try
			{
				YunEdu.Model.JC_StudentInfos model = new YunEdu.BLL.JC_StudentInfos().GetModel(new Guid(this.stuId));
				if (model != null)
				{
					string value = string.Empty;
					DataTable dataTable = new YunEdu.BLL.Site_Dictionary().GetList("DictTypeID=29 and DictValue='" + model.NationCode + "'").Tables[0];
					if (dataTable.Rows.Count > 0)
					{
						value = dataTable.Rows[0]["DictText"].ToString();
					}
					this.dictionarylist.Add("School", new YunEdu.BLL.BM_Areas().GetModel(model.ColumnId.Value).AreaName);
					this.dictionarylist.Add("StudentCode", model.StudentCode);
					this.dictionarylist.Add("StuInClassNo", model.StuInClassNo);
					this.dictionarylist.Add("StudentName", model.StudentName);
					this.dictionarylist.Add("Sex", (model.Sex.ToString() == "1") ? "男" : "女");
					this.dictionarylist.Add("BirthDay", (model.BirthDay != null) ? model.BirthDay.Value.ToString("yyyy年MM月dd日") : string.Empty);
					this.dictionarylist.Add("NationCode", value);
					this.dictionarylist.Add("IdCardNo", model.IdCardNo);
					this.dictionarylist.Add("RegisteredPlace", model.RegisteredPlace);
					this.dictionarylist.Add("HomeAddress", model.HomeAddress);
					this.dictionarylist.Add("Photo", model.Photo);
					this.rptFamily.DataSource = new YunEdu.BLL.JC_FamilyInfos().GetList("StudentId='" + model.ID + "' order by IsGuardian desc,b.RelationCode");
					this.rptFamily.DataBind();
					if (this.rptFamily.Items.Count > 2)
					{
						this.tdFamily.RowSpan = this.rptFamily.Items.Count + 1;
					}
					else
					{
						this.tdFamily.RowSpan = 3;
					}
				}
			}
			catch (Exception ex)
			{
				throw ex;
			}
		}

		// Token: 0x04001B87 RID: 7047
		private string stuId = string.Empty;

		// Token: 0x04001B88 RID: 7048
		public Dictionary<string, string> dictionarylist = new Dictionary<string, string>();

		// Token: 0x04001B89 RID: 7049
		public DataTable dtblSubject = new DataTable();

		// Token: 0x04001B8A RID: 7050
		protected HtmlForm form1;

		// Token: 0x04001B8B RID: 7051
		protected HtmlTableCell tdFamily;

		// Token: 0x04001B8C RID: 7052
		protected Repeater rptFamily;

		// Token: 0x04001B8D RID: 7053
		protected HtmlTableCell tdRequiredCourse;

		// Token: 0x04001B8E RID: 7054
		protected HtmlTableCell tdTermUP1;

		// Token: 0x04001B8F RID: 7055
		protected HtmlTableCell tdTermDown1;

		// Token: 0x04001B90 RID: 7056
		protected HtmlTableCell tdTermUP2;

		// Token: 0x04001B91 RID: 7057
		protected HtmlTableCell tdTermDown2;

		// Token: 0x04001B92 RID: 7058
		protected HtmlTableCell tdTermUP3;

		// Token: 0x04001B93 RID: 7059
		protected HtmlTableCell tdTermDown3;

		// Token: 0x04001B94 RID: 7060
		protected Repeater rptSubject;

		// Token: 0x04001B95 RID: 7061
		protected Label lblPy1;

		// Token: 0x04001B96 RID: 7062
		protected Label lblBzr1;

		// Token: 0x04001B97 RID: 7063
		protected Label lblPy2;

		// Token: 0x04001B98 RID: 7064
		protected Label lblBzr2;

		// Token: 0x04001B99 RID: 7065
		protected Label lblPy3;

		// Token: 0x04001B9A RID: 7066
		protected Label lblBzr3;

		// Token: 0x04001B9B RID: 7067
		protected Label lblPy4;

		// Token: 0x04001B9C RID: 7068
		protected Label lblBzr4;

		// Token: 0x04001B9D RID: 7069
		protected Label lblPy5;

		// Token: 0x04001B9E RID: 7070
		protected Label lblBzr5;

		// Token: 0x04001B9F RID: 7071
		protected Label lblPy6;

		// Token: 0x04001BA0 RID: 7072
		protected Label lblBzr6;

		// Token: 0x04001BA1 RID: 7073
		protected HtmlTableCell tdUPCx1;

		// Token: 0x04001BA2 RID: 7074
		protected HtmlTableCell tdUPCx2;

		// Token: 0x04001BA3 RID: 7075
		protected HtmlTableCell tdUPCx3;

		// Token: 0x04001BA4 RID: 7076
		protected HtmlTableCell tdDownCx1;

		// Token: 0x04001BA5 RID: 7077
		protected HtmlTableCell tdDownCx2;

		// Token: 0x04001BA6 RID: 7078
		protected HtmlTableCell tdDownCx3;

		// Token: 0x04001BA7 RID: 7079
		protected Literal ltzxXuanxiu;

		// Token: 0x04001BA8 RID: 7080
		protected Literal ltbxXuanxiu;

		// Token: 0x04001BA9 RID: 7081
		protected Literal ltShehuifuwu;
	}
}
