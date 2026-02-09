using System;
using System.Linq;
using System.Text;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using OA.BLL;
using OA.Model;
using YunEdu.Authority;

namespace OA.Web.oa.Admin.KYKT
{
	// Token: 0x02000070 RID: 112
	public class KYKT_Project_detail : AdminCommonJC
	{
		// Token: 0x0600028B RID: 651 RVA: 0x000336B8 File Offset: 0x000318B8
		protected void Page_Load(object sender, EventArgs e)
		{
			Guid.TryParse(base.Request.QueryString["id"], out this.ProjectID);
			if (!base.IsPostBack && !string.IsNullOrEmpty(base.Request.QueryString["id"]))
			{
				this.str_id = base.Request.QueryString["id"].ToString();
				if (this.CheckLevel())
				{
					this.str_show = "true";
				}
				if (this.CheckScience())
				{
					this.str_level = "true";
					this.str_show = "true";
				}
			}
		}

		// Token: 0x0600028C RID: 652 RVA: 0x0003375C File Offset: 0x0003195C
		private bool CheckLevel()
		{
			bool result = false;
			int count = this.bll_project.GetList(string.Concat(new string[]
			{
				"Id = '",
				this.str_id,
				"' AND ( MasterUser = '",
				base.UserId,
				"' OR Creator = '",
				base.UserId,
				"')"
			})).Tables[0].Rows.Count;
			if (count > 0)
			{
				result = true;
			}
			else if (this.CheckAdmin())
			{
				result = true;
			}
			return result;
		}

		// Token: 0x0600028D RID: 653 RVA: 0x000337E8 File Offset: 0x000319E8
		private bool CheckAdmin()
		{
			bool result = false;
			this.model_project = this.bll_project.GetModel(new Guid(this.str_id));
			string[] array = this.model_project.ColumnPath.Split("|".ToCharArray());
			if (array.Length == 4 && base.RoleLevel.Contains(4.ToString()) && !base.RoleLevel.Contains(3.ToString()))
			{
				result = true;
			}
			if (array.Length == 3 && base.RoleLevel.Contains(3.ToString()) && !base.RoleLevel.Contains(2.ToString()))
			{
				result = true;
			}
			return result;
		}

		// Token: 0x0600028E RID: 654 RVA: 0x0003389C File Offset: 0x00031A9C
		private bool CheckScience()
		{
			bool result = false;
			int count = this.bll_project.GetList(string.Concat(new string[]
			{
				"Id = '",
				this.str_id,
				"' AND ( ScienceMaster = '",
				base.UserId,
				"')"
			})).Tables[0].Rows.Count;
			if (count > 0)
			{
				result = true;
			}
			return result;
		}

		// Token: 0x0600028F RID: 655 RVA: 0x0003390C File Offset: 0x00031B0C
		protected void btnExport_Click(object sender, EventArgs e)
		{
			base.Response.ContentType = "application/vnd.ms-excel";
			base.Response.Charset = "utf-8";
			base.Response.ContentEncoding = Encoding.UTF8;
			this.EnableViewState = false;
			base.Response.AppendHeader("Content-Disposition", "attachment;filename=科研课题报表.xls");
			base.Response.Write(this.hidHTML.Value);
			base.Response.End();
		}

		// Token: 0x0400057D RID: 1405
		private OA.Model.OA_KYXM_Project model_project = new OA.Model.OA_KYXM_Project();

		// Token: 0x0400057E RID: 1406
		private OA.BLL.OA_KYXM_Project bll_project = new OA.BLL.OA_KYXM_Project();

		// Token: 0x0400057F RID: 1407
		private OA.Model.OA_KYXM_Money model_money = new OA.Model.OA_KYXM_Money();

		// Token: 0x04000580 RID: 1408
		private OA.BLL.OA_KYXM_Money bll_money = new OA.BLL.OA_KYXM_Money();

		// Token: 0x04000581 RID: 1409
		private OA.Model.OA_KYXM_ProjectHeng model_heng = new OA.Model.OA_KYXM_ProjectHeng();

		// Token: 0x04000582 RID: 1410
		private OA.Model.OA_KYXM_ProjectZong model_zong = new OA.Model.OA_KYXM_ProjectZong();

		// Token: 0x04000583 RID: 1411
		private OA.Model.OA_KYXM_Member model_member = new OA.Model.OA_KYXM_Member();

		// Token: 0x04000584 RID: 1412
		private OA.BLL.OA_KYXM_Member bll_member = new OA.BLL.OA_KYXM_Member();

		// Token: 0x04000585 RID: 1413
		private OA.BLL.BM_Areas bll_area = new OA.BLL.BM_Areas();

		// Token: 0x04000586 RID: 1414
		private OA.Model.BM_Areas model_area = new OA.Model.BM_Areas();

		// Token: 0x04000587 RID: 1415
		private OA.BLL.OA_KYXM_Attachment bllAttach = new OA.BLL.OA_KYXM_Attachment();

		// Token: 0x04000588 RID: 1416
		private OA.Model.OA_KYXM_Attachment modelAttach = new OA.Model.OA_KYXM_Attachment();

		// Token: 0x04000589 RID: 1417
		private Guid ProjectID = Guid.Empty;

		// Token: 0x0400058A RID: 1418
		public string str_type = string.Empty;

		// Token: 0x0400058B RID: 1419
		public string str_id = string.Empty;

		// Token: 0x0400058C RID: 1420
		public string str_level = string.Empty;

		// Token: 0x0400058D RID: 1421
		public string str_show = string.Empty;

		// Token: 0x0400058E RID: 1422
		protected HtmlForm form1;

		// Token: 0x0400058F RID: 1423
		protected Button btnExport;

		// Token: 0x04000590 RID: 1424
		protected HtmlGenericControl div_table;

		// Token: 0x04000591 RID: 1425
		protected HiddenField hidHTML;
	}
}
