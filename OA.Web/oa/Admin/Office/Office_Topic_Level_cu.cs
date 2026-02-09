using System;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using OA.BLL;
using OA.Common;
using OA.Model;
using YunEdu.Authority;

namespace OA.Web.oa.Admin.Office
{
	// Token: 0x02000094 RID: 148
	public class Office_Topic_Level_cu : AdminCommonJC
	{
		// Token: 0x06000323 RID: 803 RVA: 0x0003EAF4 File Offset: 0x0003CCF4
		protected void Page_Load(object sender, EventArgs e)
		{
			string text = base.Request.QueryString["id"];
			if (!base.IsPostBack && text != null && text != "")
			{
				int topicID = Convert.ToInt32(base.Request.QueryString["id"]);
				this.ShowInfo(topicID);
			}
		}

		// Token: 0x06000324 RID: 804 RVA: 0x0003EB51 File Offset: 0x0003CD51
		private void ShowInfo(int TopicID)
		{
			this.txtTopicName.Value = this.bllTopic_Type.GetModel(TopicID).Name;
		}

		// Token: 0x06000325 RID: 805 RVA: 0x0003EB70 File Offset: 0x0003CD70
		protected void btnSubmit_Click(object sender, EventArgs e)
		{
			string text = base.Request.QueryString["id"];
			if (!string.IsNullOrWhiteSpace(text))
			{
				OA.Model.OA_Topic_Level model = this.bllTopic_Type.GetModel(int.Parse(text));
				model.Name = this.txtTopicName.Value;
				this.bllTopic_Type.Update(model);
				MessageBox.ShowAndRedirect(this, "修改成功", "Office_Topic_Level.aspx?MenuId=" + base.Request.QueryString["MenuId"]);
				return;
			}
			if (string.IsNullOrWhiteSpace(this.txtTopicName.Value))
			{
				MessageBox.Show(this, "课题分类名称不能为空");
				return;
			}
			if (!this.bllUserinfo.Exists(this.modelUserinfo.UserID))
			{
				this.bllTopic_Type.Add(new OA.Model.OA_Topic_Level
				{
					Name = this.txtTopicName.Value,
					AreaId = new int?(base.modelAreaUser.ColumnID),
					AreaPath = base.modelAreaUser.ColumnPath
				});
				MessageBox.ShowAndRedirect(this, "添加成功", "Office_Topic_Level.aspx?MenuId=" + base.Request.QueryString["MenuId"]);
				return;
			}
			MessageBox.Show(this, "该用户已存在");
		}

		// Token: 0x04000769 RID: 1897
		private OA.BLL.OA_Topic_Level bllTopic_Type = new OA.BLL.OA_Topic_Level();

		// Token: 0x0400076A RID: 1898
		private OA.Model.OA_Topic_Level modelTopic_Type = new OA.Model.OA_Topic_Level();

		// Token: 0x0400076B RID: 1899
		private OA.BLL.OA_UserInfo bllUserinfo = new OA.BLL.OA_UserInfo();

		// Token: 0x0400076C RID: 1900
		private OA.Model.OA_UserInfo modelUserinfo = new OA.Model.OA_UserInfo();

		// Token: 0x0400076D RID: 1901
		protected HtmlForm form1;

		// Token: 0x0400076E RID: 1902
		protected HtmlInputText txtTopicName;

		// Token: 0x0400076F RID: 1903
		protected Button btnSubmit;
	}
}
