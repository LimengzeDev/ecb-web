using System;
using System.Web.Util;

namespace System.Web.UI
{
	// Token: 0x02000233 RID: 563
	internal static class ControlRenderingHelper
	{
		// Token: 0x06001A9F RID: 6815 RVA: 0x00053A5C File Offset: 0x00051C5C
		internal static void WriteSkipLinkStart(HtmlTextWriter writer, Version renderingCompatibility, bool designMode, string skipLinkText, string spacerImageUrl, string clientID)
		{
			if (skipLinkText.Length != 0 && !designMode)
			{
				if (renderingCompatibility >= VersionUtil.Framework45)
				{
					writer.AddAttribute(HtmlTextWriterAttribute.Href, "#" + clientID + ControlRenderingHelper.SkipLinkContentMark);
					writer.AddStyleAttribute(HtmlTextWriterStyle.Position, "absolute");
					writer.AddStyleAttribute(HtmlTextWriterStyle.Left, "-10000px");
					writer.AddStyleAttribute(HtmlTextWriterStyle.Top, "auto");
					writer.AddStyleAttribute(HtmlTextWriterStyle.Width, "1px");
					writer.AddStyleAttribute(HtmlTextWriterStyle.Height, "1px");
					writer.AddStyleAttribute(HtmlTextWriterStyle.Overflow, "hidden");
					writer.RenderBeginTag(HtmlTextWriterTag.A);
					writer.Write(skipLinkText);
					writer.RenderEndTag();
					return;
				}
				writer.AddAttribute(HtmlTextWriterAttribute.Href, "#" + clientID + ControlRenderingHelper.SkipLinkContentMark);
				writer.RenderBeginTag(HtmlTextWriterTag.A);
				writer.AddAttribute(HtmlTextWriterAttribute.Alt, skipLinkText);
				writer.AddAttribute(HtmlTextWriterAttribute.Src, spacerImageUrl);
				writer.AddStyleAttribute(HtmlTextWriterStyle.BorderWidth, "0px");
				writer.AddAttribute(HtmlTextWriterAttribute.Width, "0");
				writer.AddAttribute(HtmlTextWriterAttribute.Height, "0");
				writer.RenderBeginTag(HtmlTextWriterTag.Img);
				writer.RenderEndTag();
				writer.RenderEndTag();
			}
		}

		// Token: 0x06001AA0 RID: 6816 RVA: 0x00053B6F File Offset: 0x00051D6F
		internal static void WriteSkipLinkEnd(HtmlTextWriter writer, bool designMode, string skipLinkText, string clientID)
		{
			if (skipLinkText.Length != 0 && !designMode)
			{
				writer.AddAttribute(HtmlTextWriterAttribute.Id, clientID + ControlRenderingHelper.SkipLinkContentMark);
				writer.RenderBeginTag(HtmlTextWriterTag.A);
				writer.RenderEndTag();
			}
		}

		// Token: 0x04001849 RID: 6217
		private static readonly string SkipLinkContentMark = "_SkipLink";
	}
}
