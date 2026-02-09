using System;
using System.Collections.Generic;
using System.Web.Script.Serialization;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using OA.BLL;
using OA.Common;
using OA.Model;
using OA.Modules.Page;
using YunEdu.Authority;

namespace OA.Web.oa.Admin.Goods
{
	// Token: 0x02000056 RID: 86
	public class Goods_Collect_cu : AdminCommonJC
	{
		// Token: 0x0600021F RID: 543 RVA: 0x0002BDC4 File Offset: 0x00029FC4
		protected void Page_Load(object sender, EventArgs e)
		{
			string text = base.Request.QueryString["id"];
			if (!base.IsPostBack)
			{
				if (text != null && text != "")
				{
					int collectId = Convert.ToInt32(base.Request.QueryString["id"]);
					this.ShowInfo(collectId);
					return;
				}
				string cname = new OA.BLL.aspnet_Users().GetCName(new Guid(base.UserId));
				this.txtCollectName.Value = cname;
				this.hdCollectUserId.Value = base.UserId;
				List<OA.Model.JC_Department> modelByUserId = this.bllDept.GetModelByUserId(new Guid(base.UserId));
				if (modelByUserId != null && modelByUserId.Count > 0)
				{
					this.txtDeptName.Value = modelByUserId[0].DeptName;
				}
				string autoNumber = GetRecordByPageOrder.GetAutoNumber("LY", "OA_Goods_Collect", "CollectNo");
				this.txtCollectNo.Value = autoNumber;
				this.txtTime.Value = (this.txtJiHua.Value = DateTime.Now.ToShortDateString());
			}
		}

		// Token: 0x06000220 RID: 544 RVA: 0x0002BEE0 File Offset: 0x0002A0E0
		private void ShowInfo(int collectId)
		{
			this.modelcollect = this.bllcollect.GetModel(collectId);
			this.txtCollectNo.Value = this.modelcollect.CollectNo;
			this.txtName.Value = this.modelcollect.CollectName;
			this.txtTime.Value = this.modelcollect.CreateTime.Value.ToShortDateString();
			this.txtDeptName.Value = this.modelcollect.DeptName;
			this.txtCollectName.Value = this.modelcollect.UserName;
			this.txtJiHua.Value = this.modelcollect.PlanTime.Value.ToShortDateString();
			this.Text4.Value = this.modelcollect.CollectMarks.ToString();
			OA.Model.UserInfos modelByUserId = this.bllUserinfo.GetModelByUserId(this.modelcollect.CheckUser);
			if (modelByUserId != null)
			{
				this.txtCheckName.Value = modelByUserId.TName;
				AdminHomePage.Receive receive = new AdminHomePage.Receive();
				receive.UserId = modelByUserId.UserID.ToString();
				receive.ColumnId = modelByUserId.ColumnId.ToString();
				receive.ColumnPath = modelByUserId.ColumnPath;
				this.txtCheckID.Value = new JavaScriptSerializer().Serialize(receive);
			}
		}

		// Token: 0x040003FF RID: 1023
		private OA.BLL.OA_Goods_Collect bllcollect = new OA.BLL.OA_Goods_Collect();

		// Token: 0x04000400 RID: 1024
		private OA.Model.OA_Goods_Collect modelcollect = new OA.Model.OA_Goods_Collect();

		// Token: 0x04000401 RID: 1025
		private OA.BLL.UserInfos bllUserinfo = new OA.BLL.UserInfos();

		// Token: 0x04000402 RID: 1026
		private OA.Model.UserInfos modelUserinfo = new OA.Model.UserInfos();

		// Token: 0x04000403 RID: 1027
		private OA.BLL.JC_Department bllDept = new OA.BLL.JC_Department();

		// Token: 0x04000404 RID: 1028
		protected HtmlForm form1;

		// Token: 0x04000405 RID: 1029
		protected HtmlInputText txtCollectNo;

		// Token: 0x04000406 RID: 1030
		protected HtmlInputText txtName;

		// Token: 0x04000407 RID: 1031
		protected HtmlInputText txtTime;

		// Token: 0x04000408 RID: 1032
		protected HtmlInputText txtCollectName;

		// Token: 0x04000409 RID: 1033
		protected HtmlInputHidden hdCollectUserId;

		// Token: 0x0400040A RID: 1034
		protected HtmlInputText txtDeptName;

		// Token: 0x0400040B RID: 1035
		protected HtmlInputText txtJiHua;

		// Token: 0x0400040C RID: 1036
		protected HtmlInputText Text4;

		// Token: 0x0400040D RID: 1037
		protected HtmlInputText txtCheckName;

		// Token: 0x0400040E RID: 1038
		protected HiddenField txtCheckID;

		// Token: 0x0400040F RID: 1039
		protected HiddenField hidPhones;
	}
}
