using System;
using System.Collections;
using System.Collections.Specialized;
using System.Globalization;
using System.Web.Security.Cryptography;
using System.Web.UI.WebControls;

namespace System.Web.UI.Adapters
{
	// Token: 0x02000337 RID: 823
	public abstract class PageAdapter : ControlAdapter
	{
		// Token: 0x17000A92 RID: 2706
		// (get) Token: 0x0600261E RID: 9758 RVA: 0x00002AA3 File Offset: 0x00000CA3
		public virtual StringCollection CacheVaryByHeaders
		{
			get
			{
				return null;
			}
		}

		// Token: 0x17000A93 RID: 2707
		// (get) Token: 0x0600261F RID: 9759 RVA: 0x00002AA3 File Offset: 0x00000CA3
		public virtual StringCollection CacheVaryByParams
		{
			get
			{
				return null;
			}
		}

		// Token: 0x17000A94 RID: 2708
		// (get) Token: 0x06002620 RID: 9760 RVA: 0x0007D813 File Offset: 0x0007BA13
		protected string ClientState
		{
			get
			{
				if (base.Page != null)
				{
					return base.Page.ClientState;
				}
				return null;
			}
		}

		// Token: 0x17000A95 RID: 2709
		// (get) Token: 0x06002621 RID: 9761 RVA: 0x0007D82A File Offset: 0x0007BA2A
		internal virtual char IdSeparator
		{
			get
			{
				return '$';
			}
		}

		// Token: 0x17000A96 RID: 2710
		// (get) Token: 0x06002622 RID: 9762 RVA: 0x0007D830 File Offset: 0x0007BA30
		internal string QueryString
		{
			get
			{
				string text = base.Page.ClientQueryString;
				if (base.Page.Request.Browser.RequiresUniqueFilePathSuffix)
				{
					if (!string.IsNullOrEmpty(text))
					{
						text += "&";
					}
					text += base.Page.UniqueFilePathSuffix;
				}
				return text;
			}
		}

		// Token: 0x06002623 RID: 9763 RVA: 0x0007D887 File Offset: 0x0007BA87
		public virtual NameValueCollection DeterminePostBackMode()
		{
			if (base.Control != null)
			{
				return base.Control.Page.DeterminePostBackMode();
			}
			return null;
		}

		// Token: 0x06002624 RID: 9764 RVA: 0x0007D8A3 File Offset: 0x0007BAA3
		public virtual NameValueCollection DeterminePostBackModeUnvalidated()
		{
			if (base.Control != null)
			{
				return base.Control.Page.DeterminePostBackModeUnvalidated();
			}
			return null;
		}

		// Token: 0x06002625 RID: 9765 RVA: 0x0007D8BF File Offset: 0x0007BABF
		public virtual ICollection GetRadioButtonsByGroup(string groupName)
		{
			if (this._radioButtonGroups == null)
			{
				return null;
			}
			return (ICollection)this._radioButtonGroups[groupName];
		}

		// Token: 0x06002626 RID: 9766 RVA: 0x0007D8DC File Offset: 0x0007BADC
		protected internal virtual string GetPostBackFormReference(string formId)
		{
			return "document.forms['" + formId + "']";
		}

		// Token: 0x06002627 RID: 9767 RVA: 0x0007D8EE File Offset: 0x0007BAEE
		public virtual PageStatePersister GetStatePersister()
		{
			return new HiddenFieldPageStatePersister(base.Page);
		}

		// Token: 0x06002628 RID: 9768 RVA: 0x0007D8FC File Offset: 0x0007BAFC
		public virtual void RegisterRadioButton(RadioButton radioButton)
		{
			string groupName = radioButton.GroupName;
			if (string.IsNullOrEmpty(groupName))
			{
				return;
			}
			if (this._radioButtonGroups == null)
			{
				this._radioButtonGroups = new ListDictionary();
			}
			ArrayList arrayList;
			if (this._radioButtonGroups.Contains(groupName))
			{
				arrayList = (ArrayList)this._radioButtonGroups[groupName];
			}
			else
			{
				arrayList = new ArrayList();
				this._radioButtonGroups[groupName] = arrayList;
			}
			arrayList.Add(radioButton);
		}

		// Token: 0x06002629 RID: 9769 RVA: 0x0007D96B File Offset: 0x0007BB6B
		public virtual void RenderBeginHyperlink(HtmlTextWriter writer, string targetUrl, bool encodeUrl, string softkeyLabel)
		{
			this.RenderBeginHyperlink(writer, targetUrl, encodeUrl, softkeyLabel, null);
		}

		// Token: 0x0600262A RID: 9770 RVA: 0x0007D97C File Offset: 0x0007BB7C
		public virtual void RenderBeginHyperlink(HtmlTextWriter writer, string targetUrl, bool encodeUrl, string softkeyLabel, string accessKey)
		{
			if (accessKey != null && accessKey.Length > 1)
			{
				throw new ArgumentOutOfRangeException("accessKey");
			}
			string value;
			if (encodeUrl)
			{
				value = HttpUtility.HtmlAttributeEncode(targetUrl);
			}
			else
			{
				value = targetUrl;
			}
			writer.AddAttribute("href", value);
			if (!string.IsNullOrEmpty(accessKey))
			{
				writer.AddAttribute("accessKey", accessKey);
			}
			writer.RenderBeginTag("a");
		}

		// Token: 0x0600262B RID: 9771 RVA: 0x0007D9DD File Offset: 0x0007BBDD
		public virtual void RenderEndHyperlink(HtmlTextWriter writer)
		{
			writer.WriteEndTag("a");
		}

		// Token: 0x0600262C RID: 9772 RVA: 0x0007D9EA File Offset: 0x0007BBEA
		public virtual void RenderPostBackEvent(HtmlTextWriter writer, string target, string argument, string softkeyLabel, string text)
		{
			this.RenderPostBackEvent(writer, target, argument, softkeyLabel, text, null, null);
		}

		// Token: 0x0600262D RID: 9773 RVA: 0x0007D9FC File Offset: 0x0007BBFC
		public virtual void RenderPostBackEvent(HtmlTextWriter writer, string target, string argument, string softkeyLabel, string text, string postUrl, string accessKey)
		{
			this.RenderPostBackEvent(writer, target, argument, softkeyLabel, text, postUrl, accessKey, false);
		}

		// Token: 0x0600262E RID: 9774 RVA: 0x0007DA1C File Offset: 0x0007BC1C
		protected void RenderPostBackEvent(HtmlTextWriter writer, string target, string argument, string softkeyLabel, string text, string postUrl, string accessKey, bool encode)
		{
			string text2 = encode ? "&amp;" : "&";
			bool flag = !string.IsNullOrEmpty(postUrl);
			writer.WriteBeginTag("a");
			writer.Write(" href=\"");
			string url;
			if (!flag)
			{
				if (base.Browser["requiresAbsolutePostbackUrl"] == "true")
				{
					url = base.Page.Response.ApplyAppPathModifier(base.Page.Request.CurrentExecutionFilePath);
				}
				else
				{
					url = base.Page.RelativeFilePath;
				}
			}
			else
			{
				url = postUrl;
				base.Page.ContainsCrossPagePost = true;
			}
			writer.WriteEncodedUrl(url);
			writer.Write("?");
			string clientState = this.ClientState;
			if (clientState != null)
			{
				ICollection collection = base.Page.DecomposeViewStateIntoChunks();
				if (collection.Count > 1)
				{
					writer.Write("__VIEWSTATEFIELDCOUNT=" + collection.Count + text2);
				}
				int num = 0;
				foreach (object obj in collection)
				{
					string str = (string)obj;
					writer.Write("__VIEWSTATE");
					if (num > 0)
					{
						writer.Write(num.ToString(CultureInfo.CurrentCulture));
					}
					writer.Write("=" + HttpUtility.UrlEncode(str));
					writer.Write(text2);
					num++;
				}
			}
			if (flag)
			{
				writer.Write("__PREVIOUSPAGE");
				writer.Write("=" + Page.EncryptString(base.Page.Request.CurrentExecutionFilePath, Purpose.WebForms_Page_PreviousPageID));
				writer.Write(text2);
			}
			writer.Write("__EVENTTARGET=" + HttpUtility.UrlEncode(target));
			writer.Write(text2);
			writer.Write("__EVENTARGUMENT=" + HttpUtility.UrlEncode(argument));
			string queryString = this.QueryString;
			if (!string.IsNullOrEmpty(queryString))
			{
				writer.Write(text2);
				writer.Write(queryString);
			}
			writer.Write("\"");
			if (!string.IsNullOrEmpty(accessKey))
			{
				writer.WriteAttribute("accessKey", accessKey);
			}
			writer.Write(">");
			writer.Write(text);
			writer.WriteEndTag("a");
		}

		// Token: 0x0600262F RID: 9775 RVA: 0x00036520 File Offset: 0x00034720
		public virtual string TransformText(string text)
		{
			return text;
		}

		// Token: 0x04001DB3 RID: 7603
		private IDictionary _radioButtonGroups;
	}
}
