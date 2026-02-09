using System;
using System.Text;
using System.Web;
using System.Windows.Forms;
using ClassBrand.BLL;
using ClassBrand.Model;
using YunEdu.BLL;

namespace ClassBrand.Web.ClassBrand.ajax
{
	// Token: 0x02000002 RID: 2
	public class ecb_news : IHttpHandler
	{
		// Token: 0x06000001 RID: 1 RVA: 0x00002050 File Offset: 0x00000250
		public void ProcessRequest(HttpContext context)
		{
			string text = context.Request.QueryString["type"];
			if (text != null)
			{
				if (!(text == "getNews"))
				{
					if (text == "Publish")
					{
						this.Publish(context);
					}
				}
				else
				{
					this.getNews(context);
				}
			}
		}

		// Token: 0x06000002 RID: 2 RVA: 0x000020AC File Offset: 0x000002AC
		private void getNews(HttpContext context)
		{
			StringBuilder stringBuilder = new StringBuilder();
			Guid empty = Guid.Empty;
			if (Guid.TryParse(context.Request.QueryString["Id"], out empty))
			{
				this.model_News = this.bll_News.GetModel(empty);
				if (this.model_News != null)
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

		// Token: 0x06000003 RID: 3 RVA: 0x000021EC File Offset: 0x000003EC
		private void Publish(HttpContext context)
		{
			StringBuilder stringBuilder = new StringBuilder();
			Guid empty = Guid.Empty;
			if (Guid.TryParse(context.Request.QueryString["Id"], out empty))
			{
				this.model_News = this.bll_News.GetModel(empty);
				if (this.model_News != null)
				{
					this.model_News.IsPublish = 1;
					if (this.bll_News.Update(this.model_News))
					{
						stringBuilder.Append("1");
					}
				}
			}
			context.Response.Write(stringBuilder.ToString());
		}

		// Token: 0x17000001 RID: 1
		// (get) Token: 0x06000004 RID: 4 RVA: 0x00002294 File Offset: 0x00000494
		public bool IsReusable
		{
			get
			{
				return false;
			}
		}

		// Token: 0x04000001 RID: 1
		private ClassBrand.Model.ecb_news model_News = new ClassBrand.Model.ecb_news();

		// Token: 0x04000002 RID: 2
		private ClassBrand.BLL.ecb_news bll_News = new ClassBrand.BLL.ecb_news();
	}
}
