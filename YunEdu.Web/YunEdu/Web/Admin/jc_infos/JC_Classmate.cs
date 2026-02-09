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
	// Token: 0x0200013D RID: 317
	public class JC_Classmate : AdminCommonJC
	{
		// Token: 0x060008C4 RID: 2244 RVA: 0x000BFBEC File Offset: 0x000BDDEC
		protected void Page_Load(object sender, EventArgs e)
		{
			if (!base.RoleLevel.Contains(8.ToString()) && !base.RoleLevel.Contains(7.ToString()))
			{
				throw new Exception("当前用户没有信息！");
			}
			if (!base.IsPostBack)
			{
				this.BindData();
			}
		}

		// Token: 0x060008C5 RID: 2245 RVA: 0x000BFC3E File Offset: 0x000BDE3E
		protected override void OnLoadComplete(EventArgs e)
		{
			base.InitControlAuthority(this);
		}

		// Token: 0x060008C6 RID: 2246 RVA: 0x000BFC48 File Offset: 0x000BDE48
		private void BindData()
		{
			YunEdu.BLL.JC_StudentInfos jc_StudentInfos = new YunEdu.BLL.JC_StudentInfos();
			YunEdu.Model.JC_StudentInfos jc_StudentInfos2 = new YunEdu.Model.JC_StudentInfos();
			if (base.RoleLevel.Contains(7.ToString()))
			{
				jc_StudentInfos2 = jc_StudentInfos.GetModelByUserName(base.UserName);
			}
			else if (base.RoleLevel.Contains(8.ToString()))
			{
				jc_StudentInfos2 = jc_StudentInfos.GetModel(base.StudentId);
			}
			if (jc_StudentInfos2 == null)
			{
				base.Response.Write("没有同学信息！");
				return;
			}
			DataSet list = jc_StudentInfos.GetList("ClassID='" + jc_StudentInfos2.ClassID + "'");
			if (list != null && list.Tables.Count > 0 && list.Tables[0].Rows.Count > 0)
			{
				this.rptStudents.DataSource = list;
				this.rptStudents.DataBind();
				return;
			}
			throw new Exception("没有找到信息,请查看当前用户是否在班级中！");
		}

		// Token: 0x04001074 RID: 4212
		protected HtmlForm form1;

		// Token: 0x04001075 RID: 4213
		protected Repeater rptStudents;
	}
}
