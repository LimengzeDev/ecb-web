using System;
using System.Data;
using System.Linq;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using ECB.PC.BLL;
using Wuqi.Webdiyer;
using XYArea.Class;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Common;
using YunEdu.Model;

namespace ECB.PC.Web.ECB.PC
{
	// Token: 0x0200004A RID: 74
	public class ecb_Praise_list : AdminCommonJC
	{
		// Token: 0x060001CF RID: 463 RVA: 0x00022E44 File Offset: 0x00021044
		protected void Page_Load(object sender, EventArgs e)
		{
			bool flag = !base.IsPostBack;
			if (flag)
			{
				this.Area_Class.DefaultColumnPath = base.modelAreaUser.ColumnPath;
				this.Area_Class.UserId = base.UserId;
				this.Area_Class.RoleLevel = base.RoleLevel;
				this.Area_Class.IsTermEnable = false;
				this.InitData();
				this.BindDDL(Guid.Empty);
			}
		}

		// Token: 0x060001D0 RID: 464 RVA: 0x00007CA4 File Offset: 0x00005EA4
		protected override void OnLoadComplete(EventArgs e)
		{
			base.InitControlAuthority(this);
		}

		// Token: 0x060001D1 RID: 465 RVA: 0x00022EBC File Offset: 0x000210BC
		public void BindDDL(Guid pId)
		{
			Ecb_PraiseType ecb_PraiseType = this.bllPraiseType;
			string[] array = new string[5];
			array[0] = " ColumnId=";
			array[1] = this.Area_Class.CurrentColumnId.ToString();
			array[2] = " and ParentId='";
			int num = 3;
			Guid guid = pId;
			array[num] = guid.ToString();
			array[4] = "' ORDER BY OrderId ";
			DataTable dataTable = ecb_PraiseType.GetList(string.Concat(array)).Tables[0];
			foreach (object obj in dataTable.Rows)
			{
				DataRow dataRow = (DataRow)obj;
				bool flag = new Guid(dataRow["ParentId"].ToString()) != Guid.Empty;
				if (flag)
				{
					this.ddlPraiseType.Items.Add(new ListItem("---" + dataRow["Name"].ToString(), dataRow["ID"].ToString()));
				}
				else
				{
					this.ddlPraiseType.Items.Add(new ListItem(dataRow["Name"].ToString(), dataRow["ID"].ToString()));
				}
				this.BindDDL(new Guid(dataRow["ID"].ToString()));
			}
		}

		// Token: 0x060001D2 RID: 466 RVA: 0x00023048 File Offset: 0x00021248
		private void InitData()
		{
			string where = this.GetWhere();
			base.CheckIsHistory(this.Area_Class.IsHistory);
			this.AspNetPager1.RecordCount = GetRecordByPageOrder.GetCount("ecb_Praise a LEFT JOIN dbo.JC_StudentInfos e ON a.ClassId=e.ClassID AND a.StudentId=e.ID", where, null);
			DataSet list = GetRecordByPageOrder.GetList(" ecb_Praise a LEFT join Ecb_PraiseType b on a.TypeId=b.Id left join JC_ClassInfos d on a.ClassId=d.ID LEFT JOIN dbo.JC_StudentInfos e ON a.ClassId=e.ClassID AND a.StudentId=e.ID", this.AspNetPager1.PageSize, this.AspNetPager1.CurrentPageIndex, "a.*,b.Name as TypeName,d.ClassName,e.StudentName", where, " a.CreateTime DESC ", null);
			this.gvInfo.DataSource = list;
			this.gvInfo.DataBind();
		}

		// Token: 0x060001D3 RID: 467 RVA: 0x000230CD File Offset: 0x000212CD
		protected void AspNetPager1_PageChanged(object sender, EventArgs e)
		{
			this.InitData();
		}

		// Token: 0x060001D4 RID: 468 RVA: 0x000230D8 File Offset: 0x000212D8
		public string GetCName(string strUserId)
		{
			string result = string.Empty;
			bool flag = !string.IsNullOrEmpty(strUserId);
			if (flag)
			{
				Guid userId = new Guid(strUserId);
				result = this.bllUser.GetCName(userId);
			}
			return result;
		}

		// Token: 0x060001D5 RID: 469 RVA: 0x000230CD File Offset: 0x000212CD
		protected void btnSearch_Click(object sender, EventArgs e)
		{
			this.InitData();
		}

		// Token: 0x060001D6 RID: 470 RVA: 0x00023118 File Offset: 0x00021318
		private string GetWhere()
		{
			string text = string.Format(" (a.ColumnId={0}  or a.CreateUserId='" + base.UserId + "')", this.Area_Class.CurrentColumnId);
			string teachClassIds = this.bll_subjects.GetTeachClassIds(base.modelAreaUser.ColumnID, base.UserName, "");
			bool flag = !string.IsNullOrEmpty(teachClassIds);
			if (flag)
			{
				text = text + " and a.ClassId in (" + teachClassIds + ")";
			}
			bool flag2 = !string.IsNullOrEmpty(this.Area_Class.GradeId);
			if (flag2)
			{
				text += string.Format(" and  a.GradeId='{0}'", this.Area_Class.GradeId);
			}
			bool flag3 = !string.IsNullOrEmpty(this.Area_Class.ClassId);
			if (flag3)
			{
				text += string.Format("and  a.ClassId='{0}'", this.Area_Class.ClassId);
			}
			bool flag4 = !string.IsNullOrEmpty(this.ddlPraiseType.SelectedValue);
			if (flag4)
			{
				text += string.Format(" AND (charindex('{0}',TypeId)>0)", this.ddlPraiseType.SelectedValue);
			}
			bool flag5 = base.RoleLevel.Contains(7.ToString());
			if (flag5)
			{
				YunEdu.Model.JC_StudentInfos model = new YunEdu.BLL.JC_StudentInfos().GetModel(base.UserId);
				bool flag6 = model != null;
				if (flag6)
				{
					text = text + " and a.ClassId='" + model.ClassID.ToString() + "'";
				}
				this.btnAdd.Visible = false;
			}
			else
			{
				bool flag7 = base.RoleLevel.Contains(8.ToString());
				if (flag7)
				{
					text = text + " and a.StudentId='" + base.StudentId.ToString() + "'";
					this.btnAdd.Visible = false;
				}
			}
			bool flag8 = !string.IsNullOrEmpty(this.txtKeywords.Text.Trim());
			if (flag8)
			{
				text += string.Format(" and charindex('" + DataSecurity.FilteSQLStrAll(this.txtKeywords.Text.Trim()) + "',e.StudentName)>0", new object[0]);
			}
			return text;
		}

		// Token: 0x060001D7 RID: 471 RVA: 0x00023354 File Offset: 0x00021554
		protected void btnDel_Click(object sender, EventArgs e)
		{
			int num = 0;
			foreach (object obj in this.gvInfo.Rows)
			{
				GridViewRow gridViewRow = (GridViewRow)obj;
				CheckBox checkBox = (CheckBox)gridViewRow.FindControl("chkItem1");
				bool flag = checkBox != null;
				if (flag)
				{
					bool @checked = checkBox.Checked;
					if (@checked)
					{
						num++;
						bool flag2 = this.bllPraise.GetRecordCount("ID='" + this.gvInfo.DataKeys[gridViewRow.RowIndex][0].ToString() + "'") != 0;
						if (flag2)
						{
							this.bllPraise.Delete(new Guid(this.gvInfo.DataKeys[gridViewRow.RowIndex][0].ToString()));
						}
					}
				}
			}
			this.InitData();
		}

		// Token: 0x060001D8 RID: 472 RVA: 0x0002346C File Offset: 0x0002166C
		protected void gvInfo_RowDataBound(object sender, GridViewRowEventArgs e)
		{
			bool flag = e.Row.RowType == DataControlRowType.DataRow;
			if (flag)
			{
				DataRowView dataRowView = (DataRowView)e.Row.DataItem;
				HyperLink hyperLink = (HyperLink)e.Row.FindControl("lnkEdit");
				string text = dataRowView["CreateUserId"].ToString();
				bool flag2 = dataRowView["CreateUserId"].ToString() != base.UserId;
				if (flag2)
				{
					hyperLink.Style.Add("display", "none");
				}
			}
		}

		// Token: 0x0400040D RID: 1037
		private YunEdu.BLL.JC_Subjects bll_subjects = new YunEdu.BLL.JC_Subjects();

		// Token: 0x0400040E RID: 1038
		private Ecb_PraiseType bllPraiseType = new Ecb_PraiseType();

		// Token: 0x0400040F RID: 1039
		private ecb_Praise bllPraise = new ecb_Praise();

		// Token: 0x04000410 RID: 1040
		private YunEdu.BLL.aspnet_Users bllUser = new YunEdu.BLL.aspnet_Users();

		// Token: 0x04000411 RID: 1041
		protected HtmlForm form1;

		// Token: 0x04000412 RID: 1042
		protected Panel pnlButtons;

		// Token: 0x04000413 RID: 1043
		protected Area_Class Area_Class;

		// Token: 0x04000414 RID: 1044
		protected HiddenField hidClassId;

		// Token: 0x04000415 RID: 1045
		protected DropDownList ddlPraiseType;

		// Token: 0x04000416 RID: 1046
		protected TextBox txtKeywords;

		// Token: 0x04000417 RID: 1047
		protected Button btnSearch;

		// Token: 0x04000418 RID: 1048
		protected HiddenField hidSubjectId;

		// Token: 0x04000419 RID: 1049
		protected Button btnDel;

		// Token: 0x0400041A RID: 1050
		protected Button btnAdd;

		// Token: 0x0400041B RID: 1051
		protected GridView gvInfo;

		// Token: 0x0400041C RID: 1052
		protected Panel pnlPage;

		// Token: 0x0400041D RID: 1053
		protected AspNetPager AspNetPager1;
	}
}
