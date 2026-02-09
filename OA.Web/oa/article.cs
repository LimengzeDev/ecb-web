using System;
using System.Text;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using OA.BLL;
using OA.Model;

namespace OA.Web.oa
{
	// Token: 0x020000E6 RID: 230
	public class article : Page
	{
		// Token: 0x0600055B RID: 1371 RVA: 0x0006A52C File Offset: 0x0006872C
		protected void Page_Load(object sender, EventArgs e)
		{
			if (base.Request.QueryString["id"] != null)
			{
				this._id = base.Request.QueryString["id"].ToString();
			}
			if (!this.Page.IsPostBack)
			{
				OA.BLL.OA_Topic oa_Topic = new OA.BLL.OA_Topic();
				OA.Model.OA_Topic oa_Topic2 = new OA.Model.OA_Topic();
				oa_Topic2 = oa_Topic.GetModel(int.Parse(this._id));
				if (oa_Topic2 != null)
				{
					this.ltlTitle.Text = oa_Topic2.TopicName;
					this.Page.Title = oa_Topic2.TopicName;
					this.ltlContent.Text = oa_Topic2.TopicContent;
					this.LilAuthor.Text = "作者：" + oa_Topic2.Author;
					this.LilCreateTime.Text = "创建时间:" + oa_Topic2.CreateTime.ToString();
					oa_Topic.Update(oa_Topic2);
				}
			}
		}

		// Token: 0x04000A72 RID: 2674
		private StringBuilder strTopicList = new StringBuilder();

		// Token: 0x04000A73 RID: 2675
		private string _id = "";

		// Token: 0x04000A74 RID: 2676
		protected HtmlForm form1;

		// Token: 0x04000A75 RID: 2677
		protected Literal ltlTitle;

		// Token: 0x04000A76 RID: 2678
		protected Literal LilAuthor;

		// Token: 0x04000A77 RID: 2679
		protected Literal LilCreateTime;

		// Token: 0x04000A78 RID: 2680
		protected Literal ltlContent;
	}
}
