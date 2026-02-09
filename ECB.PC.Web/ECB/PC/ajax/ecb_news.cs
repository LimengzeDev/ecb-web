using System;
using System.Text;
using System.Web;
using System.Windows.Forms;
using ECB.PC.BLL;
using ECB.PC.Model;
using YunEdu.BLL;

namespace ECB.PC.Web.ECB.PC.ajax
{
	// Token: 0x020000A4 RID: 164
	public class ecb_news : IHttpHandler
	{
		// Token: 0x06000459 RID: 1113 RVA: 0x0005F240 File Offset: 0x0005D440
		public void ProcessRequest(HttpContext context)
		{
			string text = context.Request.QueryString["type"];
			string a = text;
			if (!(a == "getNews"))
			{
				if (!(a == "Publish"))
				{
					if (a == "getToDayInHistory")
					{
						this.getToDayInHistory(context);
					}
				}
				else
				{
					this.Publish(context);
				}
			}
			else
			{
				this.getNews(context);
			}
		}

		// Token: 0x0600045A RID: 1114 RVA: 0x0005F2B0 File Offset: 0x0005D4B0
		private void getNews(HttpContext context)
		{
			StringBuilder stringBuilder = new StringBuilder();
			Guid empty = Guid.Empty;
			bool flag = Guid.TryParse(context.Request.QueryString["Id"], out empty);
			if (flag)
			{
				this.model_News = this.bll_News.GetModel(empty);
				bool flag2 = this.model_News != null;
				if (flag2)
				{
					int height = Screen.PrimaryScreen.Bounds.Height;
					stringBuilder.Append(" <div class='con_title'>" + this.model_News.Title + "</div>");
					stringBuilder.Append(string.Concat(new string[]
					{
						" <div class='con_detail'><span> 作者：",
						new aspnet_Membership().GetModel(this.model_News.Author).CName,
						"</span><span>时间：",
						this.model_News.AddTime.ToString("yyyy-MM-dd"),
						"</span></div>"
					}));
					stringBuilder.Append(" <div class='con_content'>" + this.model_News.Content + "</div>");
				}
			}
			context.Response.Write(stringBuilder.ToString());
		}

		// Token: 0x0600045B RID: 1115 RVA: 0x0005F3E0 File Offset: 0x0005D5E0
		private void Publish(HttpContext context)
		{
			StringBuilder stringBuilder = new StringBuilder();
			Guid empty = Guid.Empty;
			bool flag = Guid.TryParse(context.Request.QueryString["Id"], out empty);
			if (flag)
			{
				this.model_News = this.bll_News.GetModel(empty);
				bool flag2 = this.model_News != null;
				if (flag2)
				{
					this.model_News.IsPublish = 1;
					bool flag3 = this.bll_News.Update(this.model_News);
					if (flag3)
					{
						stringBuilder.Append("1");
					}
				}
			}
			context.Response.Write(stringBuilder.ToString());
		}

		// Token: 0x0600045C RID: 1116 RVA: 0x0005F484 File Offset: 0x0005D684
		private void getToDayInHistory(HttpContext context)
		{
			StringBuilder stringBuilder = new StringBuilder();
			Guid empty = Guid.Empty;
			bool flag = Guid.TryParse(context.Request.QueryString["Id"], out empty);
			if (flag)
			{
				this.modelToDayInHistory = this.bllToDayInHistory.GetModel(empty);
				bool flag2 = this.modelToDayInHistory != null;
				if (flag2)
				{
					int height = Screen.PrimaryScreen.Bounds.Height;
					stringBuilder.Append(" <div class='con_title'>" + this.modelToDayInHistory.Title + "</div>");
					stringBuilder.Append(string.Concat(new string[]
					{
						" <div class='con_detail'><span> 作者：",
						new aspnet_Membership().GetModel(this.modelToDayInHistory.RecordUserId).CName,
						"</span><span>时间：",
						this.modelToDayInHistory.RecordDate.ToString("yyyy-MM-dd HH:mm:ss"),
						"</span></div>"
					}));
					stringBuilder.Append(" <div class='con_content'>" + this.modelToDayInHistory.Content + "</div>");
				}
			}
			context.Response.Write(stringBuilder.ToString());
		}

		// Token: 0x17000008 RID: 8
		// (get) Token: 0x0600045D RID: 1117 RVA: 0x0005F5B4 File Offset: 0x0005D7B4
		public bool IsReusable
		{
			get
			{
				return false;
			}
		}

		// Token: 0x04000950 RID: 2384
		private ECB.PC.Model.ecb_news model_News = new ECB.PC.Model.ecb_news();

		// Token: 0x04000951 RID: 2385
		private ECB.PC.BLL.ecb_news bll_News = new ECB.PC.BLL.ecb_news();

		// Token: 0x04000952 RID: 2386
		private ECB.PC.Model.ecb_ToDayInHistory modelToDayInHistory = new ECB.PC.Model.ecb_ToDayInHistory();

		// Token: 0x04000953 RID: 2387
		private ECB.PC.BLL.ecb_ToDayInHistory bllToDayInHistory = new ECB.PC.BLL.ecb_ToDayInHistory();
	}
}
