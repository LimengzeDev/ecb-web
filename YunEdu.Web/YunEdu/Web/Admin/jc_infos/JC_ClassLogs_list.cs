using System;
using System.Linq;
using System.Text;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using Wuqi.Webdiyer;
using XYArea.Class;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Common;
using YunEdu.Common.DEncrypt;

namespace YunEdu.Web.Admin.jc_infos
{
	// Token: 0x0200013C RID: 316
	public class JC_ClassLogs_list : AdminCommonJC
	{
		// Token: 0x060008B6 RID: 2230 RVA: 0x000BF3C0 File Offset: 0x000BD5C0
		protected void Page_Load(object sender, EventArgs e)
		{
			this.Area_Class1.DefaultColumnPath = base.modelAreaUser.ColumnPath;
			this.Area_Class1.RoleLevel = base.RoleLevel;
			this.Area_Class1.UserName = base.UserName;
			this.Area_Class1.UserId = base.UserId;
			this.Area_Class1.IsTermEnable = true;
			if (base.Request.QueryString["StudentID"] != null && base.Request.QueryString["PreUrl"] != null)
			{
				this._preUrl = base.Request.QueryString["PreUrl"];
				this.StudentID = base.Request.QueryString["StudentID"].ToString();
				this.lbtnReturn.Visible = true;
			}
			if (!base.IsPostBack)
			{
				this.DropBind();
				base.PreRenderComplete += this.Page_Render;
			}
		}

		// Token: 0x060008B7 RID: 2231 RVA: 0x000BF4B8 File Offset: 0x000BD6B8
		protected void Page_Render(object sender, EventArgs e)
		{
			if (this.Area_Class1.CurrentLevel > 3)
			{
				this.Bind();
			}
			this.OnLoadComplete(e);
		}

		// Token: 0x060008B8 RID: 2232 RVA: 0x000BF4F4 File Offset: 0x000BD6F4
		protected override void OnLoadComplete(EventArgs e)
		{
			base.InitControlAuthority(this);
			this.gvClassLogs.Columns[0].Visible = this.btnDel.Visible;
			if (base.modelAreaUser.ColumnDepth >= 4)
			{
				this.gvClassLogs.Columns[1].Visible = false;
			}
		}

		// Token: 0x060008B9 RID: 2233 RVA: 0x000BF550 File Offset: 0x000BD750
		private void Bind()
		{
			string strWhere = this.GetWhere().ToString();
			this.AspNetPager1.RecordCount = GetRecordByPageOrder.GetCount("JC_ClassLogs", strWhere, null);
			this.gvClassLogs.DataSource = GetRecordByPageOrder.GetList("JC_ClassLogs left join BM_Areas on BM_Areas.ColumnID=JC_ClassLogs.SchoolColumnID left join JC_GradeInfos on JC_GradeInfos.ID=JC_ClassLogs.GradeId left join JC_ClassInfos on JC_ClassInfos.ID=JC_ClassLogs.ClassId left join JC_TermInfos on JC_TermInfos.ID=JC_ClassLogs.TermId left join JC_StudentInfos on JC_StudentInfos.ID=JC_ClassLogs.StudentId left join Site_Dictionary on DictTypeId=68 and DictValue=JC_ClassLogs.TypeCode", this.AspNetPager1.PageSize, this.AspNetPager1.CurrentPageIndex, "JC_ClassLogs.*,AreaName,GradeName,ClassName,'[' + JC_TermInfos.SchoolYear + ']' + TermName TermName,StudentName,DictText", strWhere, "LogTime desc", null);
			this.gvClassLogs.DataBind();
		}

		// Token: 0x060008BA RID: 2234 RVA: 0x000BF5C4 File Offset: 0x000BD7C4
		private StringBuilder GetWhere()
		{
			base.CheckIsHistory(this.Area_Class1.IsHistory);
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.AppendFormat("(CHARINDEX('{0}|',JC_ClassLogs.SchoolColumnPath)>0 OR JC_ClassLogs.SchoolColumnID={1}) ", this.Area_Class1.CurrentColumnPath, this.Area_Class1.CurrentColumnId);
			if (!string.IsNullOrEmpty(this.txtKeywords.Text.Trim()))
			{
				stringBuilder.AppendFormat("and(Contents like'%{0}%')", DataSecurity.FilteSQLStrAll(this.txtKeywords.Text.Trim()));
			}
			if (!string.IsNullOrEmpty(this.ddlType.SelectedValue))
			{
				stringBuilder.Append(" and JC_ClassLogs.TypeCode='" + this.ddlType.SelectedValue + "'");
			}
			if (!string.IsNullOrEmpty(this.StudentID))
			{
				stringBuilder.AppendFormat(" and JC_ClassLogs.StudentId='{0}'", this.StudentID);
			}
			if (!string.IsNullOrEmpty(this.Area_Class1.TermId))
			{
				stringBuilder.AppendFormat(" and JC_ClassLogs.TermId='{0}' ", this.Area_Class1.TermId);
			}
			if (!string.IsNullOrEmpty(this.Area_Class1.ClassId))
			{
				stringBuilder.AppendFormat(" and JC_ClassLogs.ClassId='{0}'", this.Area_Class1.ClassId);
			}
			else if (!string.IsNullOrEmpty(this.Area_Class1.GradeId))
			{
				stringBuilder.AppendFormat(" and JC_ClassLogs.GradeId='{0}'", this.Area_Class1.GradeId);
			}
			if (base.RoleLevel.Contains(6.ToString()) && !base.RoleLevel.Contains(4.ToString()))
			{
				stringBuilder.AppendFormat(" and(JC_ClassLogs.ClassID IN(SELECT ID FROM JC_ClassInfos WHERE TeacherNo='{0}')OR JC_ClassLogs.ClassID IN(SELECT ClassID FROM JC_Subjects WHERE JC_Subjects.TeacherNo='{0}'AND JC_Subjects.TermID=JC_ClassLogs.TermID))", base.UserName);
			}
			else if (base.RoleLevel.Contains(7.ToString()))
			{
				stringBuilder.AppendFormat(" and JC_ClassLogs.StudentId='{0}'", base.UserId);
			}
			else if (base.RoleLevel.Contains(8.ToString()))
			{
				stringBuilder.AppendFormat(" and JC_ClassLogs.StudentId='" + base.StudentId.ToString() + "'", new object[0]);
			}
			return stringBuilder;
		}

		// Token: 0x060008BB RID: 2235 RVA: 0x000BF7C9 File Offset: 0x000BD9C9
		private void DropBind()
		{
			GetRecordByPageOrder.BindDropDownList(this.ddlType, new Site_Dictionary().GetList("DictTypeId=68").Tables[0], string.Empty, "DictText", "DictValue", "类别", "");
		}

		// Token: 0x060008BC RID: 2236 RVA: 0x000BF80C File Offset: 0x000BDA0C
		public string GetPJRName(object id)
		{
			string text = string.Empty;
			if (id != null && !string.IsNullOrEmpty(id.ToString()))
			{
				text = new aspnet_Users().GetCName((Guid)id);
				MembershipUser user = Membership.GetUser((Guid)id);
				if (user != null)
				{
					text += string.Format("【{0}】", new aspnet_Roles().GetRoleDesciption(AdminCommonJC.ApplicationId, (Guid)id));
				}
			}
			return text;
		}

		// Token: 0x060008BD RID: 2237 RVA: 0x000BF87B File Offset: 0x000BDA7B
		protected void AspNetPager1_PageChanged(object sender, EventArgs e)
		{
			this.Bind();
		}

		// Token: 0x060008BE RID: 2238 RVA: 0x000BF884 File Offset: 0x000BDA84
		protected void btnDel_Click(object sender, EventArgs e)
		{
			foreach (object obj in this.gvClassLogs.Rows)
			{
				GridViewRow gridViewRow = (GridViewRow)obj;
				CheckBox checkBox = (CheckBox)gridViewRow.FindControl("chkItem1");
				if (checkBox != null && checkBox.Checked)
				{
					Guid id = new Guid(this.gvClassLogs.DataKeys[gridViewRow.RowIndex][0].ToString());
					new JC_ClassLogs().Delete(id);
					new JC_Message().DeleteMessage(CodeTable.MessageType.banwu_rizhi, this.gvClassLogs.DataKeys[gridViewRow.RowIndex][0].ToString(), new Guid(this.gvClassLogs.DataKeys[gridViewRow.RowIndex]["StudentId"].ToString()));
				}
			}
			this.Bind();
		}

		// Token: 0x060008BF RID: 2239 RVA: 0x000BF998 File Offset: 0x000BDB98
		protected void btnAdd_Click(object sender, EventArgs e)
		{
			base.Response.Redirect(string.Concat(new string[]
			{
				"JC_ClassLogs_edit.ASPX?t=",
				DESEncrypt.Decrypt(base.Request.QueryString["MenuId"]),
				"&CtlId=",
				this.btnAdd.ClientID,
				"&MenuId=",
				base.Request.QueryString["MenuId"],
				"&preCtlId=",
				base.Request.QueryString["CtlId"]
			}));
		}

		// Token: 0x060008C0 RID: 2240 RVA: 0x000BFA38 File Offset: 0x000BDC38
		protected void btnQuery_Click(object sender, EventArgs e)
		{
			this.Bind();
		}

		// Token: 0x060008C1 RID: 2241 RVA: 0x000BFA40 File Offset: 0x000BDC40
		protected void gvClassLogs_RowDataBound(object sender, GridViewRowEventArgs e)
		{
			if (e.Row.RowType == DataControlRowType.DataRow)
			{
				Button button = (Button)e.Row.FindControl("btnEdit");
				button.Attributes.Add("onclick", string.Concat(new object[]
				{
					"javascript:Edit('",
					button.ClientID,
					"','",
					DataBinder.Eval(e.Row.DataItem, "ID"),
					"')"
				}));
				if (base.RoleLevel.Contains(7.ToString()))
				{
					new JC_MessageRead().ReadMessage(CodeTable.MessageType.banwu_rizhi, DataBinder.Eval(e.Row.DataItem, "ID").ToString(), new Guid(base.UserId));
				}
			}
		}

		// Token: 0x060008C2 RID: 2242 RVA: 0x000BFB14 File Offset: 0x000BDD14
		protected void lbtnReturn_Click(object sender, EventArgs e)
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

		// Token: 0x04001064 RID: 4196
		private string StudentID = string.Empty;

		// Token: 0x04001065 RID: 4197
		private string _preUrl = string.Empty;

		// Token: 0x04001066 RID: 4198
		protected HtmlForm form1;

		// Token: 0x04001067 RID: 4199
		protected Panel pnlButtons;

		// Token: 0x04001068 RID: 4200
		protected Button btnOpen;

		// Token: 0x04001069 RID: 4201
		protected Button btnDel;

		// Token: 0x0400106A RID: 4202
		protected Button btnAdd;

		// Token: 0x0400106B RID: 4203
		protected LinkButton lbtnReturn;

		// Token: 0x0400106C RID: 4204
		protected Panel pnlSearch;

		// Token: 0x0400106D RID: 4205
		protected Area_Class Area_Class1;

		// Token: 0x0400106E RID: 4206
		protected DropDownList ddlType;

		// Token: 0x0400106F RID: 4207
		protected TextBox txtKeywords;

		// Token: 0x04001070 RID: 4208
		protected Button btnQuery;

		// Token: 0x04001071 RID: 4209
		protected GridView gvClassLogs;

		// Token: 0x04001072 RID: 4210
		protected Panel pnlAdmin;

		// Token: 0x04001073 RID: 4211
		protected AspNetPager AspNetPager1;
	}
}
