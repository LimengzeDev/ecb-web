using System;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using OA.BLL;
using OA.Common;
using OA.Model;
using YunEdu.Authority;

namespace OA.Web.oa.Admin.Office
{
	// Token: 0x02000092 RID: 146
	public class Office_Topic_cu : AdminCommonJC
	{
		// Token: 0x0600031C RID: 796 RVA: 0x0003E54C File Offset: 0x0003C74C
		protected void Page_Load(object sender, EventArgs e)
		{
			string text = base.Request.QueryString["id"];
			if (!base.IsPostBack)
			{
				this.DefaultDataBound();
				if (text != null && text != "")
				{
					int topicID = Convert.ToInt32(base.Request.QueryString["id"]);
					this.ShowInfo(topicID);
				}
			}
		}

		// Token: 0x0600031D RID: 797 RVA: 0x0003E5B0 File Offset: 0x0003C7B0
		private void DefaultDataBound()
		{
			string autoNumber = GetRecordByPageOrder.GetAutoNumber("kt", "OA_Topic", "TopicNo");
			this.txtTopicNo.Value = autoNumber;
		}

		// Token: 0x0600031E RID: 798 RVA: 0x0003E5E0 File Offset: 0x0003C7E0
		private void ShowInfo(int TopicID)
		{
			this.modelTopic = this.bllTopic.GetModel(TopicID);
			this.txtTopicName.Value = this.modelTopic.TopicName;
			this.txtTopicNo.Value = this.modelTopic.TopicNo;
			this.txtAuthor.Value = this.modelTopic.Author;
			this.txtdirection.Value = this.modelTopic.direction;
			this.txtsituation.Value = this.modelTopic.situation;
			this.myEditor.Value = this.modelTopic.TopicContent;
			this.txtmethods.Value = this.modelTopic.methods;
			this.txtclassification.Value = this.modelTopic.classification.ToString();
			this.txtResponsible.Value = this.modelTopic.Responsible;
			this.txtResponsibleunit.Value = this.modelTopic.Responsibleunit;
			this.txtType.Value = this.modelTopic.Type;
			this.txtresults.Value = this.modelTopic.results;
			this.txtstudy.Value = this.modelTopic.study;
			this.txttarget.Value = this.modelTopic.target;
			this.txtprocess.Value = this.modelTopic.process;
			this.chkIsDelete.Checked = this.modelTopic.IsDelete;
			this.chkIsTop.Checked = this.modelTopic.IsTop;
			this.chkIsPublished.Checked = this.modelTopic.IsPublished;
			this.chkIsPrivate.Checked = this.modelTopic.IsPrivate;
		}

		// Token: 0x0600031F RID: 799 RVA: 0x0003E7B0 File Offset: 0x0003C9B0
		protected void btnSubmit_Click(object sender, EventArgs e)
		{
			string value = this.txtTopicName.Value;
			string value2 = this.txtTopicNo.Value;
			string value3 = this.txtAuthor.Value;
			string value4 = this.txtdirection.Value;
			string value5 = this.txtsituation.Value;
			string value6 = this.myEditor.Value;
			string value7 = this.txtmethods.Value;
			int value8 = int.Parse(this.txtclassification.Value);
			string value9 = this.txtResponsible.Value;
			string value10 = this.txtResponsibleunit.Value;
			string value11 = this.txtType.Value;
			string value12 = this.txtresults.Value;
			string value13 = this.txtstudy.Value;
			string value14 = this.txttarget.Value;
			string value15 = this.txtprocess.Value;
			bool @checked = this.chkIsDelete.Checked;
			bool checked2 = this.chkIsTop.Checked;
			bool checked3 = this.chkIsPublished.Checked;
			bool checked4 = this.chkIsPrivate.Checked;
			string text = base.Request.QueryString["id"];
			if (text != "" && text != null)
			{
				this.modelTopic = this.bllTopic.GetModel(int.Parse(text));
			}
			else
			{
				this.modelTopic = new OA.Model.OA_Topic();
			}
			this.modelTopic.TopicName = value;
			this.modelTopic.TopicNo = value2;
			this.modelTopic.Author = value3;
			this.modelTopic.direction = value4;
			this.modelTopic.situation = value5;
			this.modelTopic.TopicContent = value6;
			this.modelTopic.methods = value7;
			this.modelTopic.classification = new int?(value8);
			this.modelTopic.Responsible = value9;
			this.modelTopic.Responsibleunit = value10;
			this.modelTopic.Type = value11;
			this.modelTopic.results = value12;
			this.modelTopic.study = value13;
			this.modelTopic.target = value14;
			this.modelTopic.process = value15;
			this.modelTopic.CreateTime = new DateTime?(DateTime.Now);
			this.modelTopic.IsDelete = @checked;
			this.modelTopic.IsTop = checked2;
			this.modelTopic.IsPublished = checked3;
			this.modelTopic.IsPrivate = checked4;
			if (text != "" && text != null)
			{
				if (!string.IsNullOrWhiteSpace(value))
				{
					this.bllTopic.Update(this.modelTopic);
					MessageBox.ShowAndRedirect(this, "修改成功", "Office_Topic.aspx");
					return;
				}
				MessageBox.Show(this, "用户名不能为空");
				return;
			}
			else
			{
				if (string.IsNullOrWhiteSpace(value))
				{
					MessageBox.Show(this, "用户名不能为空");
					return;
				}
				if (!this.bllUserinfo.Exists(this.modelUserinfo.UserID))
				{
					this.bllTopic.Add(this.modelTopic);
					MessageBox.ShowAndRedirect(this, "添加成功", "Office_Topic.aspx");
					return;
				}
				MessageBox.Show(this, "该用户已存在");
				return;
			}
		}

		// Token: 0x0400074B RID: 1867
		private OA.BLL.OA_Topic bllTopic = new OA.BLL.OA_Topic();

		// Token: 0x0400074C RID: 1868
		private OA.Model.OA_Topic modelTopic = new OA.Model.OA_Topic();

		// Token: 0x0400074D RID: 1869
		private OA.BLL.OA_UserInfo bllUserinfo = new OA.BLL.OA_UserInfo();

		// Token: 0x0400074E RID: 1870
		private OA.Model.OA_UserInfo modelUserinfo = new OA.Model.OA_UserInfo();

		// Token: 0x0400074F RID: 1871
		protected HtmlForm form1;

		// Token: 0x04000750 RID: 1872
		protected HtmlInputText txtTopicName;

		// Token: 0x04000751 RID: 1873
		protected HtmlInputText txtTopicNo;

		// Token: 0x04000752 RID: 1874
		protected HtmlInputText txtAuthor;

		// Token: 0x04000753 RID: 1875
		protected HtmlInputText txtdirection;

		// Token: 0x04000754 RID: 1876
		protected HtmlTextArea txtsituation;

		// Token: 0x04000755 RID: 1877
		protected HtmlTextArea myEditor;

		// Token: 0x04000756 RID: 1878
		protected HtmlTextArea txtmethods;

		// Token: 0x04000757 RID: 1879
		protected HtmlInputText txtclassification;

		// Token: 0x04000758 RID: 1880
		protected HtmlInputText txtResponsible;

		// Token: 0x04000759 RID: 1881
		protected HtmlInputText txtResponsibleunit;

		// Token: 0x0400075A RID: 1882
		protected HtmlInputText txtType;

		// Token: 0x0400075B RID: 1883
		protected HtmlTextArea txtresults;

		// Token: 0x0400075C RID: 1884
		protected HtmlInputText txtstudy;

		// Token: 0x0400075D RID: 1885
		protected HtmlTextArea txttarget;

		// Token: 0x0400075E RID: 1886
		protected HtmlTextArea txtprocess;

		// Token: 0x0400075F RID: 1887
		protected CheckBox chkIsDelete;

		// Token: 0x04000760 RID: 1888
		protected CheckBox chkIsTop;

		// Token: 0x04000761 RID: 1889
		protected CheckBox chkIsPublished;

		// Token: 0x04000762 RID: 1890
		protected CheckBox chkIsPrivate;

		// Token: 0x04000763 RID: 1891
		protected Button btnSubmit;
	}
}
