using System;
using System.Data;
using System.Linq;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Model;

namespace YunEdu.Web.Admin.jc_infos
{
	// Token: 0x020001B6 RID: 438
	public class JC_UserTimeTable_Show : AdminCommonJC
	{
		// Token: 0x06000CB4 RID: 3252 RVA: 0x001174E4 File Offset: 0x001156E4
		protected void Page_Load(object sender, EventArgs e)
		{
			if (base.Request.QueryString["ID"] != null)
			{
				this.id = base.Request.QueryString["ID"].ToString();
			}
			if (!base.IsPostBack)
			{
				this.Show();
			}
		}

		// Token: 0x06000CB5 RID: 3253 RVA: 0x00117538 File Offset: 0x00115738
		private void Show()
		{
			YunEdu.Model.JC_UserTimeTable jc_UserTimeTable = null;
			if (this.id == string.Empty)
			{
				if (base.RoleLevel.Contains(7.ToString()))
				{
					YunEdu.Model.JC_StudentInfos model = new YunEdu.BLL.JC_StudentInfos().GetModel(new Guid(base.UserId));
					if (model != null)
					{
						DataSet list = new YunEdu.BLL.JC_TermInfos().GetList("IsCurrentTerm='True' and SchoolColumnId=" + model.ColumnId);
						if (list.Tables[0].Rows.Count > 0)
						{
							jc_UserTimeTable = new YunEdu.Model.JC_UserTimeTable();
							jc_UserTimeTable.ClassID = model.ClassID;
							jc_UserTimeTable.TermID = new Guid(list.Tables[0].Rows[0]["ID"].ToString());
							jc_UserTimeTable.SchoolColumnID = model.ColumnId;
							jc_UserTimeTable.SchoolColumnPath = model.ColumnPath;
						}
					}
				}
			}
			else
			{
				jc_UserTimeTable = new YunEdu.BLL.JC_UserTimeTable().GetModel(new Guid(this.id));
			}
			if (jc_UserTimeTable != null)
			{
				YunEdu.Model.JC_TermInfos model2 = new YunEdu.BLL.JC_TermInfos().GetModel(jc_UserTimeTable.TermID);
				this.lblTitle.Text = string.Concat(new string[]
				{
					new YunEdu.BLL.BM_Areas().GetModel(int.Parse(jc_UserTimeTable.SchoolColumnID.ToString())).AreaName,
					" [",
					model2.SchoolYear,
					"]",
					model2.TermName,
					" ",
					new YunEdu.BLL.JC_ClassInfos().GetModel(jc_UserTimeTable.ClassID).ClassName,
					"课程表"
				});
				DataTable dataTable = new YunEdu.BLL.JC_UserTimeTable().GetList("UserID='" + jc_UserTimeTable.UserID + "'").Tables[0];
				for (int i = 0; i < dataTable.Rows.Count; i++)
				{
					if (dataTable.Rows[i]["Weekday"].ToString() == "1")
					{
						this.ViewState["Subject11"] = this.GetSubjectName(dataTable.Rows[i]["Class1"].ToString());
						this.ViewState["Subject12"] = this.GetSubjectName(dataTable.Rows[i]["Class2"].ToString());
						this.ViewState["Subject13"] = this.GetSubjectName(dataTable.Rows[i]["Class3"].ToString());
						this.ViewState["Subject14"] = this.GetSubjectName(dataTable.Rows[i]["Class4"].ToString());
						this.ViewState["Subject15"] = this.GetSubjectName(dataTable.Rows[i]["Class5"].ToString());
						this.ViewState["Subject16"] = this.GetSubjectName(dataTable.Rows[i]["Class6"].ToString());
						this.ViewState["Subject17"] = this.GetSubjectName(dataTable.Rows[i]["Class7"].ToString());
						this.ViewState["Subject18"] = this.GetSubjectName(dataTable.Rows[i]["Class8"].ToString());
						this.ViewState["Subject19"] = this.GetSubjectName(dataTable.Rows[i]["Class9"].ToString());
						this.ViewState["Subject110"] = this.GetSubjectName(dataTable.Rows[i]["Class10"].ToString());
						this.ViewState["Subject111"] = this.GetSubjectName(dataTable.Rows[i]["Class11"].ToString());
						this.ViewState["Subject112"] = this.GetSubjectName(dataTable.Rows[i]["Class12"].ToString());
					}
					if (dataTable.Rows[i]["Weekday"].ToString() == "2")
					{
						this.ViewState["Subject21"] = this.GetSubjectName(dataTable.Rows[i]["Class1"].ToString());
						this.ViewState["Subject22"] = this.GetSubjectName(dataTable.Rows[i]["Class2"].ToString());
						this.ViewState["Subject23"] = this.GetSubjectName(dataTable.Rows[i]["Class3"].ToString());
						this.ViewState["Subject24"] = this.GetSubjectName(dataTable.Rows[i]["Class4"].ToString());
						this.ViewState["Subject25"] = this.GetSubjectName(dataTable.Rows[i]["Class5"].ToString());
						this.ViewState["Subject26"] = this.GetSubjectName(dataTable.Rows[i]["Class6"].ToString());
						this.ViewState["Subject27"] = this.GetSubjectName(dataTable.Rows[i]["Class7"].ToString());
						this.ViewState["Subject28"] = this.GetSubjectName(dataTable.Rows[i]["Class8"].ToString());
						this.ViewState["Subject29"] = this.GetSubjectName(dataTable.Rows[i]["Class9"].ToString());
						this.ViewState["Subject210"] = this.GetSubjectName(dataTable.Rows[i]["Class10"].ToString());
						this.ViewState["Subject211"] = this.GetSubjectName(dataTable.Rows[i]["Class11"].ToString());
						this.ViewState["Subject212"] = this.GetSubjectName(dataTable.Rows[i]["Class12"].ToString());
					}
					if (dataTable.Rows[i]["Weekday"].ToString() == "3")
					{
						this.ViewState["Subject31"] = this.GetSubjectName(dataTable.Rows[i]["Class1"].ToString());
						this.ViewState["Subject32"] = this.GetSubjectName(dataTable.Rows[i]["Class2"].ToString());
						this.ViewState["Subject33"] = this.GetSubjectName(dataTable.Rows[i]["Class3"].ToString());
						this.ViewState["Subject34"] = this.GetSubjectName(dataTable.Rows[i]["Class4"].ToString());
						this.ViewState["Subject35"] = this.GetSubjectName(dataTable.Rows[i]["Class5"].ToString());
						this.ViewState["Subject36"] = this.GetSubjectName(dataTable.Rows[i]["Class6"].ToString());
						this.ViewState["Subject37"] = this.GetSubjectName(dataTable.Rows[i]["Class7"].ToString());
						this.ViewState["Subject38"] = this.GetSubjectName(dataTable.Rows[i]["Class8"].ToString());
						this.ViewState["Subject39"] = this.GetSubjectName(dataTable.Rows[i]["Class9"].ToString());
						this.ViewState["Subject310"] = this.GetSubjectName(dataTable.Rows[i]["Class10"].ToString());
						this.ViewState["Subject311"] = this.GetSubjectName(dataTable.Rows[i]["Class11"].ToString());
						this.ViewState["Subject312"] = this.GetSubjectName(dataTable.Rows[i]["Class12"].ToString());
					}
					if (dataTable.Rows[i]["Weekday"].ToString() == "4")
					{
						this.ViewState["Subject41"] = this.GetSubjectName(dataTable.Rows[i]["Class1"].ToString());
						this.ViewState["Subject42"] = this.GetSubjectName(dataTable.Rows[i]["Class2"].ToString());
						this.ViewState["Subject43"] = this.GetSubjectName(dataTable.Rows[i]["Class3"].ToString());
						this.ViewState["Subject44"] = this.GetSubjectName(dataTable.Rows[i]["Class4"].ToString());
						this.ViewState["Subject45"] = this.GetSubjectName(dataTable.Rows[i]["Class5"].ToString());
						this.ViewState["Subject46"] = this.GetSubjectName(dataTable.Rows[i]["Class6"].ToString());
						this.ViewState["Subject47"] = this.GetSubjectName(dataTable.Rows[i]["Class7"].ToString());
						this.ViewState["Subject48"] = this.GetSubjectName(dataTable.Rows[i]["Class8"].ToString());
						this.ViewState["Subject49"] = this.GetSubjectName(dataTable.Rows[i]["Class9"].ToString());
						this.ViewState["Subject410"] = this.GetSubjectName(dataTable.Rows[i]["Class10"].ToString());
						this.ViewState["Subject411"] = this.GetSubjectName(dataTable.Rows[i]["Class11"].ToString());
						this.ViewState["Subject412"] = this.GetSubjectName(dataTable.Rows[i]["Class12"].ToString());
					}
					if (dataTable.Rows[i]["Weekday"].ToString() == "5")
					{
						this.ViewState["Subject51"] = this.GetSubjectName(dataTable.Rows[i]["Class1"].ToString());
						this.ViewState["Subject52"] = this.GetSubjectName(dataTable.Rows[i]["Class2"].ToString());
						this.ViewState["Subject53"] = this.GetSubjectName(dataTable.Rows[i]["Class3"].ToString());
						this.ViewState["Subject54"] = this.GetSubjectName(dataTable.Rows[i]["Class4"].ToString());
						this.ViewState["Subject55"] = this.GetSubjectName(dataTable.Rows[i]["Class5"].ToString());
						this.ViewState["Subject56"] = this.GetSubjectName(dataTable.Rows[i]["Class6"].ToString());
						this.ViewState["Subject57"] = this.GetSubjectName(dataTable.Rows[i]["Class7"].ToString());
						this.ViewState["Subject58"] = this.GetSubjectName(dataTable.Rows[i]["Class8"].ToString());
						this.ViewState["Subject59"] = this.GetSubjectName(dataTable.Rows[i]["Class9"].ToString());
						this.ViewState["Subject510"] = this.GetSubjectName(dataTable.Rows[i]["Class10"].ToString());
						this.ViewState["Subject511"] = this.GetSubjectName(dataTable.Rows[i]["Class11"].ToString());
						this.ViewState["Subject512"] = this.GetSubjectName(dataTable.Rows[i]["Class12"].ToString());
					}
					if (dataTable.Rows[i]["Weekday"].ToString() == "6")
					{
						this.ViewState["Subject61"] = this.GetSubjectName(dataTable.Rows[i]["Class1"].ToString());
						this.ViewState["Subject62"] = this.GetSubjectName(dataTable.Rows[i]["Class2"].ToString());
						this.ViewState["Subject63"] = this.GetSubjectName(dataTable.Rows[i]["Class3"].ToString());
						this.ViewState["Subject64"] = this.GetSubjectName(dataTable.Rows[i]["Class4"].ToString());
						this.ViewState["Subject65"] = this.GetSubjectName(dataTable.Rows[i]["Class5"].ToString());
						this.ViewState["Subject66"] = this.GetSubjectName(dataTable.Rows[i]["Class6"].ToString());
						this.ViewState["Subject67"] = this.GetSubjectName(dataTable.Rows[i]["Class7"].ToString());
						this.ViewState["Subject68"] = this.GetSubjectName(dataTable.Rows[i]["Class8"].ToString());
						this.ViewState["Subject69"] = this.GetSubjectName(dataTable.Rows[i]["Class9"].ToString());
						this.ViewState["Subject610"] = this.GetSubjectName(dataTable.Rows[i]["Class10"].ToString());
						this.ViewState["Subject611"] = this.GetSubjectName(dataTable.Rows[i]["Class11"].ToString());
						this.ViewState["Subject612"] = this.GetSubjectName(dataTable.Rows[i]["Class12"].ToString());
					}
					if (dataTable.Rows[i]["Weekday"].ToString() == "7")
					{
						this.ViewState["Subject71"] = this.GetSubjectName(dataTable.Rows[i]["Class1"].ToString());
						this.ViewState["Subject72"] = this.GetSubjectName(dataTable.Rows[i]["Class2"].ToString());
						this.ViewState["Subject73"] = this.GetSubjectName(dataTable.Rows[i]["Class3"].ToString());
						this.ViewState["Subject74"] = this.GetSubjectName(dataTable.Rows[i]["Class4"].ToString());
						this.ViewState["Subject75"] = this.GetSubjectName(dataTable.Rows[i]["Class5"].ToString());
						this.ViewState["Subject76"] = this.GetSubjectName(dataTable.Rows[i]["Class6"].ToString());
						this.ViewState["Subject77"] = this.GetSubjectName(dataTable.Rows[i]["Class7"].ToString());
						this.ViewState["Subject78"] = this.GetSubjectName(dataTable.Rows[i]["Class8"].ToString());
						this.ViewState["Subject79"] = this.GetSubjectName(dataTable.Rows[i]["Class9"].ToString());
						this.ViewState["Subject710"] = this.GetSubjectName(dataTable.Rows[i]["Class10"].ToString());
						this.ViewState["Subject711"] = this.GetSubjectName(dataTable.Rows[i]["Class11"].ToString());
						this.ViewState["Subject712"] = this.GetSubjectName(dataTable.Rows[i]["Class12"].ToString());
					}
				}
				return;
			}
			this.infoTable.Visible = false;
			base.ClientScript.RegisterStartupScript(base.GetType(), "list", "<script>$(function(){$(\"#list\").text(\"暂无数据！\");})</script>");
		}

		// Token: 0x06000CB6 RID: 3254 RVA: 0x00118957 File Offset: 0x00116B57
		private string GetSubjectName(string obj)
		{
			if (obj.Equals("00000000-0000-0000-0000-000000000000"))
			{
				return "";
			}
			return new YunEdu.BLL.JC_ElectiveCourses().GetModel(new Guid(obj)).CourseName;
		}

		// Token: 0x04001B7F RID: 7039
		public string id = string.Empty;

		// Token: 0x04001B80 RID: 7040
		protected HtmlForm form1;

		// Token: 0x04001B81 RID: 7041
		protected Label lblTitle;

		// Token: 0x04001B82 RID: 7042
		protected HtmlTable infoTable;

		// Token: 0x04001B83 RID: 7043
		protected HtmlTableRow tr9;

		// Token: 0x04001B84 RID: 7044
		protected HtmlTableRow tr10;

		// Token: 0x04001B85 RID: 7045
		protected HtmlTableRow tr11;

		// Token: 0x04001B86 RID: 7046
		protected HtmlTableRow tr12;
	}
}
