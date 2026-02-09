using System;
using System.Data;
using System.Linq;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using Wuqi.Webdiyer;
using XYArea.Class;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Common;
using YunEdu.Common.DEncrypt;
using YunEdu.Model;

namespace YunEdu.Web.Admin.jc_infos
{
	// Token: 0x02000186 RID: 390
	public class JC_StudentGrowRecord_list : AdminCommonJC
	{
		// Token: 0x06000B07 RID: 2823 RVA: 0x000EDF58 File Offset: 0x000EC158
		protected void Page_Load(object sender, EventArgs e)
		{
			try
			{
				this._studentId = base.Request.QueryString["studentId"];
				this._preUrl = base.Request.QueryString["preUrl"];
				new YunEdu.BLL.JC_TermInfos();
				if (!string.IsNullOrEmpty(this._preUrl))
				{
					this.btnBack.Visible = true;
				}
				if (!base.IsPostBack)
				{
					this.Area_Class1.DefaultColumnPath = base.modelAreaUser.ColumnPath;
					this.Area_Class1.UserId = base.UserId;
					this.Area_Class1.RoleLevel = base.RoleLevel;
					this.Area_Class1.UserName = base.UserName;
					this.Area_Class1.IsTermEnable = true;
					this.BindTypeCode();
				}
				if (!base.IsPostBack)
				{
					this.BindData();
				}
			}
			catch (Exception)
			{
				throw;
			}
		}

		// Token: 0x06000B08 RID: 2824 RVA: 0x000EE040 File Offset: 0x000EC240
		protected override void OnLoadComplete(EventArgs e)
		{
			base.InitControlAuthority(this);
		}

		// Token: 0x06000B09 RID: 2825 RVA: 0x000EE04C File Offset: 0x000EC24C
		private void BindData()
		{
			base.CheckIsHistory(this.Area_Class1.IsHistory);
			string strWhere = this.GetStrWhere();
			this.AspNetPager1.RecordCount = GetRecordByPageOrder.GetCount("JC_StudentGrowRecord a\r\n            inner join JC_StudentInfos b on a.StudentId=b.ID\r\n            inner join JC_ClassInfos d on a.ClassId=d.ID\r\n            inner join Site_Dictionary e on a.TypeCode=e.DictValue and e.DictTypeId=67\r\n            inner join Site_Dictionary f on a.ContentCode=f.DictValue and f.DictTypeId=67", strWhere, null);
			DataSet list = GetRecordByPageOrder.GetList("JC_StudentGrowRecord a\r\n            inner join JC_StudentInfos b on a.StudentId=b.ID\r\n            inner join JC_ClassInfos d on a.ClassId=d.ID\r\n            inner join Site_Dictionary e on a.TypeCode=e.DictValue and e.DictTypeId=67\r\n            inner join Site_Dictionary f on a.ContentCode=f.DictValue and f.DictTypeId=67", this.AspNetPager1.PageSize, this.AspNetPager1.CurrentPageIndex, "a.*,b.StudentName,'' as Name,d.ClassName,e.DictText as TypeName,f.DictText as ContentName", strWhere, " RecordTime desc", null);
			if (list != null && list.Tables.Count > 0 && list.Tables[0].Rows.Count > 0)
			{
				foreach (object obj in list.Tables[0].Rows)
				{
					DataRow dataRow = (DataRow)obj;
					dataRow["Name"] = this.bllUser.GetCName(new Guid(dataRow["TeacherId"].ToString()));
				}
			}
			this.gvStuGrowReccord.DataSource = list;
			this.gvStuGrowReccord.DataBind();
		}

		// Token: 0x06000B0A RID: 2826 RVA: 0x000EE17C File Offset: 0x000EC37C
		private string GetStrWhere()
		{
			StringBuilder stringBuilder = new StringBuilder("1=1");
			if (!string.IsNullOrEmpty(this._studentId))
			{
				this.modelStudent = this.bllStudent.GetModel(new Guid(this._studentId));
				if (this.modelStudent != null)
				{
					stringBuilder.Append(string.Concat(new string[]
					{
						"and a.SchoolColumnID=",
						this.modelStudent.ColumnId.ToString(),
						" and StudentId='",
						this.modelStudent.ID.ToString(),
						"'"
					}));
				}
				else
				{
					stringBuilder.Append("and 1=2");
				}
			}
			if (base.RoleLevel.Contains(7.ToString()))
			{
				this.modelStudent = this.bllStudent.GetModelByUserName(base.UserName);
				if (this.modelStudent != null)
				{
					stringBuilder.Append(string.Concat(new string[]
					{
						"and a.SchoolColumnID=",
						this.modelStudent.ColumnId.ToString(),
						" and StudentId='",
						this.modelStudent.ID.ToString(),
						"'"
					}));
				}
				else
				{
					stringBuilder.Append("and 1=2");
				}
			}
			else if (base.RoleLevel.Contains(8.ToString()))
			{
				stringBuilder.Append(" and StudentId='" + base.StudentId.ToString() + "'");
			}
			else
			{
				if (this.Area_Class1.CurrentColumnId != null)
				{
					stringBuilder.Append("and a.SchoolColumnID=" + this.Area_Class1.CurrentColumnId.Value);
				}
				if (!string.IsNullOrEmpty(this.Area_Class1.GradeId))
				{
					stringBuilder.Append(" and a.GradeId='" + this.Area_Class1.GradeId + "'");
				}
				if (!string.IsNullOrEmpty(this.Area_Class1.ClassId))
				{
					stringBuilder.Append(" and a.ClassId='" + this.Area_Class1.ClassId + "'");
				}
				if (!string.IsNullOrEmpty(this.Area_Class1.TermId))
				{
					stringBuilder.Append(" and a.TermId='" + this.Area_Class1.TermId + "'");
				}
			}
			if (!string.IsNullOrEmpty(this.ddlTypeCode.SelectedValue))
			{
				stringBuilder.Append(" and  a.TypeCode='" + this.ddlTypeCode.SelectedValue + "'");
			}
			if (!string.IsNullOrEmpty(this.hidContentCode.Value))
			{
				stringBuilder.Append(" and a.ContentCode='" + this.hidContentCode.Value + "'");
			}
			return stringBuilder.ToString();
		}

		// Token: 0x06000B0B RID: 2827 RVA: 0x000EE484 File Offset: 0x000EC684
		private void BindTypeCode()
		{
			YunEdu.BLL.Site_Dictionary site_Dictionary = new YunEdu.BLL.Site_Dictionary();
			DataSet list = site_Dictionary.GetList("DictTypeId=67");
			GetRecordByPageOrder.BindDropDownList(this.ddlContentCode, null, 67, "请选择", "");
			if (list != null && list.Tables.Count > 0)
			{
				if (!base.IsPostBack)
				{
					GetRecordByPageOrder.BindDropDownList(this.ddlTypeCode, list.Tables[0], "DictParentValue IS NULL", "DictText", "DictValue", "请选择", "");
					return;
				}
				if (!string.IsNullOrEmpty(this.ddlTypeCode.SelectedValue))
				{
					GetRecordByPageOrder.BindDropDownList(this.ddlContentCode, list.Tables[0], "DictParentValue=" + this.ddlTypeCode.SelectedValue, "DictText", "DictValue", "请选择", "");
					if (!string.IsNullOrEmpty(this.hidContentCode.Value))
					{
						this.ddlContentCode.SelectedValue = this.hidContentCode.Value;
					}
				}
			}
		}

		// Token: 0x06000B0C RID: 2828 RVA: 0x000EE585 File Offset: 0x000EC785
		protected void AspNetPager1_PageChanged(object sender, EventArgs e)
		{
			this.BindData();
		}

		// Token: 0x06000B0D RID: 2829 RVA: 0x000EE590 File Offset: 0x000EC790
		protected void gvStuGrowReccord_RowCreated(object sender, GridViewRowEventArgs e)
		{
			if (e.Row.RowType == DataControlRowType.DataRow)
			{
				LinkButton linkButton = e.Row.FindControl("lbDownload") as LinkButton;
				linkButton.CommandArgument = e.Row.RowIndex.ToString();
			}
		}

		// Token: 0x06000B0E RID: 2830 RVA: 0x000EE5DC File Offset: 0x000EC7DC
		protected void gvStuGrowReccord_RowCommand(object sender, GridViewCommandEventArgs e)
		{
			int index = Convert.ToInt32(e.CommandArgument);
			string g = this.gvStuGrowReccord.DataKeys[index]["ID"].ToString();
			if (e.CommandName == "download")
			{
				this.modelStuGrowRecord = this.bllStuGrowRecord.GetModel(new Guid(g));
				if (this.modelStuGrowRecord != null)
				{
					YunEdu.BLL.JC_StudentInfos jc_StudentInfos = new YunEdu.BLL.JC_StudentInfos();
					YunEdu.Model.JC_StudentInfos model = jc_StudentInfos.GetModel(this.modelStuGrowRecord.StudentId);
					base.Response.Clear();
					base.Response.ContentType = "application/x-zip-compressed";
					string str = this.modelStuGrowRecord.Attachment.Substring(this.modelStuGrowRecord.Attachment.LastIndexOf("."));
					base.Response.AddHeader("Content-Disposition", "attachment;filename=" + HttpUtility.UrlEncode(model.StudentName + "成长记录" + this.modelStuGrowRecord.RecordTime.Value.ToShortDateString() + str, Encoding.UTF8));
					string filename = base.Server.MapPath(this.modelStuGrowRecord.Attachment);
					base.Response.TransmitFile(filename);
				}
			}
		}

		// Token: 0x06000B0F RID: 2831 RVA: 0x000EE71F File Offset: 0x000EC91F
		protected void btnSearch_Click(object sender, EventArgs e)
		{
			this.BindData();
		}

		// Token: 0x06000B10 RID: 2832 RVA: 0x000EE728 File Offset: 0x000EC928
		protected void btnDelete_Click(object sender, EventArgs e)
		{
			int num = 0;
			int num2 = 0;
			foreach (object obj in this.gvStuGrowReccord.Rows)
			{
				GridViewRow gridViewRow = (GridViewRow)obj;
				CheckBox checkBox = (CheckBox)gridViewRow.FindControl("chkItem1");
				if (checkBox != null && checkBox.Checked)
				{
					num2++;
					if (!this.bllStuGrowRecord.Delete(new Guid(this.gvStuGrowReccord.DataKeys[gridViewRow.RowIndex][0].ToString())))
					{
						num++;
					}
					else
					{
						new YunEdu.BLL.JC_Message().DeleteMessage(CodeTable.MessageType.xuesheng_chengzhang, this.gvStuGrowReccord.DataKeys[gridViewRow.RowIndex][0].ToString(), new Guid(this.gvStuGrowReccord.DataKeys[gridViewRow.RowIndex]["StudentId"].ToString()));
					}
				}
			}
			if (num2 == 0)
			{
				MessageBox.Show(this, "请选择要删除的记录！");
				return;
			}
			if (num == 0)
			{
				MessageBox.Show(this, "删除成功！");
			}
			else
			{
				MessageBox.Show(this, "删除失败！");
			}
			this.BindData();
		}

		// Token: 0x06000B11 RID: 2833 RVA: 0x000EE878 File Offset: 0x000ECA78
		protected void gvStuGrowReccord_RowDataBound(object sender, GridViewRowEventArgs e)
		{
			if (e.Row.RowType == DataControlRowType.DataRow)
			{
				DataRowView dataRowView = e.Row.DataItem as DataRowView;
				LinkButton linkButton = e.Row.FindControl("lbDownload") as LinkButton;
				if (dataRowView != null && dataRowView["Attachment"] != null && !string.IsNullOrEmpty(dataRowView["Attachment"].ToString()))
				{
					linkButton.Visible = true;
				}
				else
				{
					linkButton.Visible = false;
				}
				if (base.RoleLevel.Contains(7.ToString()))
				{
					new YunEdu.BLL.JC_MessageRead().ReadMessage(CodeTable.MessageType.xuesheng_chengzhang, DataBinder.Eval(e.Row.DataItem, "ID").ToString(), new Guid(base.UserId));
				}
			}
		}

		// Token: 0x06000B12 RID: 2834 RVA: 0x000EE93C File Offset: 0x000ECB3C
		protected void btnBack_Click(object sender, EventArgs e)
		{
			if (!string.IsNullOrEmpty(this._preUrl))
			{
				base.Response.Redirect(string.Concat(new string[]
				{
					DESEncrypt.Decrypt(this._preUrl),
					"?t=",
					DESEncrypt.Decrypt(base.Request.QueryString["MenuId"]),
					"&MenuId=",
					base.Request.QueryString["MenuId"],
					"&ctlId=",
					base.Request.QueryString["pctlId"],
					"&id=",
					base.Request.QueryString["studentId"]
				}));
			}
		}

		// Token: 0x040016D1 RID: 5841
		private YunEdu.BLL.BM_Areas bllArea = new YunEdu.BLL.BM_Areas();

		// Token: 0x040016D2 RID: 5842
		private YunEdu.Model.BM_Areas modelArea = new YunEdu.Model.BM_Areas();

		// Token: 0x040016D3 RID: 5843
		private YunEdu.BLL.JC_StudentInfos bllStudent = new YunEdu.BLL.JC_StudentInfos();

		// Token: 0x040016D4 RID: 5844
		private YunEdu.Model.JC_StudentInfos modelStudent = new YunEdu.Model.JC_StudentInfos();

		// Token: 0x040016D5 RID: 5845
		private YunEdu.BLL.aspnet_Users bllUser = new YunEdu.BLL.aspnet_Users();

		// Token: 0x040016D6 RID: 5846
		private YunEdu.BLL.JC_StudentGrowRecord bllStuGrowRecord = new YunEdu.BLL.JC_StudentGrowRecord();

		// Token: 0x040016D7 RID: 5847
		private YunEdu.Model.JC_StudentGrowRecord modelStuGrowRecord = new YunEdu.Model.JC_StudentGrowRecord();

		// Token: 0x040016D8 RID: 5848
		private string _studentId = string.Empty;

		// Token: 0x040016D9 RID: 5849
		private string _preUrl = string.Empty;

		// Token: 0x040016DA RID: 5850
		private string _termId = string.Empty;

		// Token: 0x040016DB RID: 5851
		protected HtmlForm form1;

		// Token: 0x040016DC RID: 5852
		protected Panel pnlButtons;

		// Token: 0x040016DD RID: 5853
		protected Area_Class Area_Class1;

		// Token: 0x040016DE RID: 5854
		protected DropDownList ddlTypeCode;

		// Token: 0x040016DF RID: 5855
		protected DropDownList ddlContentCode;

		// Token: 0x040016E0 RID: 5856
		protected Button btnSearch;

		// Token: 0x040016E1 RID: 5857
		protected Button btnAdd;

		// Token: 0x040016E2 RID: 5858
		protected Button btnDelete;

		// Token: 0x040016E3 RID: 5859
		protected Button btnBack;

		// Token: 0x040016E4 RID: 5860
		protected GridView gvStuGrowReccord;

		// Token: 0x040016E5 RID: 5861
		protected AspNetPager AspNetPager1;

		// Token: 0x040016E6 RID: 5862
		protected HiddenField hidContentCode;
	}
}
