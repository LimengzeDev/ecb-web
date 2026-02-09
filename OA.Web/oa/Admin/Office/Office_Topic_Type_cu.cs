using System;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using OA.BLL;
using OA.Common;
using OA.Model;
using YunEdu.Authority;

namespace OA.Web.oa.Admin.Office
{
	// Token: 0x02000098 RID: 152
	public class Office_Topic_Type_cu : AdminCommonJC
	{
		// Token: 0x06000332 RID: 818 RVA: 0x0003FB74 File Offset: 0x0003DD74
		protected void Page_Load(object sender, EventArgs e)
		{
			string text = base.Request.QueryString["id"];
			if (!base.IsPostBack && text != null && text != "")
			{
				int topicID = Convert.ToInt32(base.Request.QueryString["id"]);
				this.ShowInfo(topicID);
			}
		}

		// Token: 0x06000333 RID: 819 RVA: 0x0003FBD1 File Offset: 0x0003DDD1
		private void ShowInfo(int TopicID)
		{
			this.txtTopicName.Value = this.bllTopic_Type.GetModel(TopicID).Name;
		}

		// Token: 0x06000334 RID: 820 RVA: 0x0003FBF0 File Offset: 0x0003DDF0
		protected void btnSubmit_Click(object sender, EventArgs e)
		{
			string text = base.Request.QueryString["id"];
			if (!string.IsNullOrWhiteSpace(text))
			{
				OA.Model.OA_Topic_Type model = this.bllTopic_Type.GetModel(int.Parse(text));
				model.Name = this.txtTopicName.Value;
				this.bllTopic_Type.Update(model);
				MessageBox.ShowAndRedirect(this, "修改成功", "Office_Topic_Type.aspx?MenuId=" + base.Request.QueryString["MenuId"]);
				return;
			}
			if (string.IsNullOrWhiteSpace(this.txtTopicName.Value))
			{
				MessageBox.Show(this, "课题分类名称不能为空");
				return;
			}
			if (!this.bllUserinfo.Exists(this.modelUserinfo.UserID))
			{
				this.bllTopic_Type.Add(new OA.Model.OA_Topic_Type
				{
					Name = this.txtTopicName.Value,
					AreaId = new int?(base.modelAreaUser.ColumnID),
					AreaPath = base.modelAreaUser.ColumnPath
				});
				MessageBox.ShowAndRedirect(this, "添加成功", "Office_Topic_Type.aspx?MenuId=" + base.Request.QueryString["MenuId"]);
				return;
			}
			MessageBox.Show(this, "该用户已存在");
		}

		// Token: 0x0400079F RID: 1951
		private OA.BLL.OA_Topic_Type bllTopic_Type = new OA.BLL.OA_Topic_Type();

		// Token: 0x040007A0 RID: 1952
		private OA.Model.OA_Topic_Type modelTopic_Type = new OA.Model.OA_Topic_Type();

		// Token: 0x040007A1 RID: 1953
		private OA.BLL.OA_UserInfo bllUserinfo = new OA.BLL.OA_UserInfo();

		// Token: 0x040007A2 RID: 1954
		private OA.Model.OA_UserInfo modelUserinfo = new OA.Model.OA_UserInfo();

		// Token: 0x040007A3 RID: 1955
		protected HtmlForm form1;

		// Token: 0x040007A4 RID: 1956
		protected HtmlInputText txtTopicName;

		// Token: 0x040007A5 RID: 1957
		protected Button btnSubmit;
	}
}
