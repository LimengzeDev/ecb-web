using System;
using System.Data;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using Wuqi.Webdiyer;
using XYArea.Basic;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Common;
using YunEdu.Common.DEncrypt;
using YunEdu.Model;

namespace YunEdu.Web.Admin.jc_infos
{
	// Token: 0x02000151 RID: 337
	public class JC_GradeInfos_list : AdminCommonJC
	{
		// Token: 0x06000964 RID: 2404 RVA: 0x000CA2E4 File Offset: 0x000C84E4
		protected void Page_Load(object sender, EventArgs e)
		{
			if (!string.IsNullOrEmpty(base.Request.QueryString["MenuId"]))
			{
				this.strMenuId = base.Request.QueryString["MenuId"];
			}
			if (!base.IsPostBack)
			{
				this.Area_Basic.DefaultColumnPath = base.modelAreaUser.ColumnPath;
				this.InitData();
			}
		}

		// Token: 0x06000965 RID: 2405 RVA: 0x000CA34C File Offset: 0x000C854C
		private void InitData()
		{
			try
			{
				base.CheckIsHistory(false);
				string where = this.GetWhere();
				this.AspNetPager1.RecordCount = GetRecordByPageOrder.GetCount("JC_GradeInfos a", where, null);
				DataSet list = GetRecordByPageOrder.GetList("JC_GradeInfos a left join Site_Dictionary b on a.EduStageCode=b.DictValue and b.DictTypeId=39 left join\r\n                Site_Dictionary c on a.GradeCode=c.DictValue and c.DictTypeId=40 left join\r\n                BM_Areas e on a.SchoolColumnId=e.ColumnID ", this.AspNetPager1.PageSize, this.AspNetPager1.CurrentPageIndex, "a.*,b.DictText as EduStage,c.DictText as Grade,e.AreaName as SchoolName", where, " a.OrderId ", null);
				this.gvData.DataSource = list;
				this.gvData.DataBind();
			}
			catch (Exception ex)
			{
				MessageBox.Show(this, ex.Message);
			}
		}

		// Token: 0x06000966 RID: 2406 RVA: 0x000CA3E4 File Offset: 0x000C85E4
		protected void AspNetPager1_PageChanged(object sender, EventArgs e)
		{
			this.InitData();
		}

		// Token: 0x06000967 RID: 2407 RVA: 0x000CA3EC File Offset: 0x000C85EC
		protected void btnDel_Click(object sender, EventArgs e)
		{
			bool flag = false;
			foreach (object obj in this.gvData.Rows)
			{
				GridViewRow gridViewRow = (GridViewRow)obj;
				CheckBox checkBox = (CheckBox)gridViewRow.FindControl("chkItem1");
				if (checkBox != null && checkBox.Checked)
				{
					if (this.bllClassInfos.GetRecordCount(string.Format("GradeId='{0}'", this.gvData.DataKeys[gridViewRow.RowIndex][0].ToString())) != 0)
					{
						flag = true;
					}
					else if (this.bllGradeInfos.GetRecordCount("ID='" + this.gvData.DataKeys[gridViewRow.RowIndex][0].ToString() + "'") != 0)
					{
						this.bllGradeInfos.Delete(new Guid(this.gvData.DataKeys[gridViewRow.RowIndex][0].ToString()));
					}
				}
			}
			if (flag)
			{
				MessageBox.Show(this, "当前年级存在班级信息!");
			}
			this.InitData();
		}

		// Token: 0x06000968 RID: 2408 RVA: 0x000CA530 File Offset: 0x000C8730
		protected void btnSearch_Click(object sender, EventArgs e)
		{
			this.InitData();
		}

		// Token: 0x06000969 RID: 2409 RVA: 0x000CA538 File Offset: 0x000C8738
		private string GetWhere()
		{
			string result = "1=2 ";
			if (this.Area_Basic.CurrentLevel > 3)
			{
				string schoolYear = base.ModelTermInfos(this.Area_Basic.CurrentColumnId.Value.ToString()).SchoolYear;
				if (!string.IsNullOrEmpty(schoolYear))
				{
					result = string.Format("a.SchoolColumnId = {0} and a.SchoolYear='{1}'", this.Area_Basic.CurrentColumnId, schoolYear);
				}
				else
				{
					result = "1=2 ";
				}
			}
			return result;
		}

		// Token: 0x0600096A RID: 2410 RVA: 0x000CA5C4 File Offset: 0x000C87C4
		protected void btnAdd_Click1(object sender, EventArgs e)
		{
			base.Response.Redirect(string.Concat(new object[]
			{
				"JC_GradeInfos_edit.aspx?t=",
				DESEncrypt.Decrypt(base.Request.QueryString["MenuId"]),
				"&CtlId=btnAdd&MenuId=",
				this.strMenuId,
				"&act=",
				CodeTable.ActionType.Add
			}));
		}

		// Token: 0x0600096B RID: 2411 RVA: 0x000CA630 File Offset: 0x000C8830
		protected void btnSort_Click(object sender, EventArgs e)
		{
			if (this.gvData.Rows.Count < 1)
			{
				return;
			}
			bool flag = false;
			foreach (object obj in this.gvData.Rows)
			{
				GridViewRow gridViewRow = (GridViewRow)obj;
				string str = this.gvData.DataKeys[gridViewRow.RowIndex][0].ToString();
				int num;
				if (((TextBox)gridViewRow.FindControl("txtSort")).Text.Trim() == string.Empty)
				{
					num = 0;
				}
				else if (!int.TryParse(((TextBox)gridViewRow.FindControl("txtSort")).Text.Trim(), out num))
				{
					num = 99;
				}
				flag = this.bllGradeInfos.Update("OrderId=" + num, "Id='" + str + "'");
			}
			if (flag)
			{
				MessageBox.Show(this, "保存排序成功！");
				this.InitData();
				return;
			}
			MessageBox.Show(this, "保存排序失败！");
			base.Response.Redirect("JC_CLASSINFOS_LIST.ASPX?MenuId=" + this.strMenuId);
		}

		// Token: 0x0600096C RID: 2412 RVA: 0x000CA784 File Offset: 0x000C8984
		protected override void OnLoadComplete(EventArgs e)
		{
			base.InitControlAuthority(this);
		}

		// Token: 0x040011EC RID: 4588
		private YunEdu.BLL.JC_GradeInfos bllGradeInfos = new YunEdu.BLL.JC_GradeInfos();

		// Token: 0x040011ED RID: 4589
		private YunEdu.Model.JC_GradeInfos modGradeInfos = new YunEdu.Model.JC_GradeInfos();

		// Token: 0x040011EE RID: 4590
		private YunEdu.BLL.BM_Areas bllArea = new YunEdu.BLL.BM_Areas();

		// Token: 0x040011EF RID: 4591
		private YunEdu.Model.BM_Areas modelArea = new YunEdu.Model.BM_Areas();

		// Token: 0x040011F0 RID: 4592
		private YunEdu.BLL.JC_SchoolInfos bllschoolInfos = new YunEdu.BLL.JC_SchoolInfos();

		// Token: 0x040011F1 RID: 4593
		private YunEdu.BLL.Site_Dictionary bllDictionary = new YunEdu.BLL.Site_Dictionary();

		// Token: 0x040011F2 RID: 4594
		private YunEdu.BLL.Site_DictType bllDictType = new YunEdu.BLL.Site_DictType();

		// Token: 0x040011F3 RID: 4595
		private YunEdu.BLL.JC_ClassInfos bllClassInfos = new YunEdu.BLL.JC_ClassInfos();

		// Token: 0x040011F4 RID: 4596
		private AdminCommon ac = new AdminCommon();

		// Token: 0x040011F5 RID: 4597
		private string strMenuId;

		// Token: 0x040011F6 RID: 4598
		protected HtmlForm form1;

		// Token: 0x040011F7 RID: 4599
		protected Panel pnlAdminTop;

		// Token: 0x040011F8 RID: 4600
		protected Panel pnlSchool;

		// Token: 0x040011F9 RID: 4601
		protected Area_Basic Area_Basic;

		// Token: 0x040011FA RID: 4602
		protected TextBox txtAreaName;

		// Token: 0x040011FB RID: 4603
		protected Button btnSearch;

		// Token: 0x040011FC RID: 4604
		protected GridView gvData;

		// Token: 0x040011FD RID: 4605
		protected Panel pnlPage;

		// Token: 0x040011FE RID: 4606
		protected AspNetPager AspNetPager1;

		// Token: 0x040011FF RID: 4607
		protected Panel pnlButtons;

		// Token: 0x04001200 RID: 4608
		protected Button btnDel;

		// Token: 0x04001201 RID: 4609
		protected Button btnSort;

		// Token: 0x04001202 RID: 4610
		protected Button btnAdd;
	}
}
