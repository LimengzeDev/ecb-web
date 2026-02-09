using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel.Design;

namespace System.Web.UI
{
	// Token: 0x02000281 RID: 641
	public sealed class DesignTimeParseData
	{
		// Token: 0x06001E54 RID: 7764 RVA: 0x00061744 File Offset: 0x0005F944
		public DesignTimeParseData(IDesignerHost designerHost, string parseText) : this(designerHost, parseText, string.Empty)
		{
		}

		// Token: 0x06001E55 RID: 7765 RVA: 0x00061753 File Offset: 0x0005F953
		public DesignTimeParseData(IDesignerHost designerHost, string parseText, string filter)
		{
			if (string.IsNullOrEmpty(parseText))
			{
				throw new ArgumentNullException("parseText");
			}
			this._designerHost = designerHost;
			this._parseText = parseText;
			this._filter = filter;
		}

		// Token: 0x1700087B RID: 2171
		// (get) Token: 0x06001E56 RID: 7766 RVA: 0x00061783 File Offset: 0x0005F983
		// (set) Token: 0x06001E57 RID: 7767 RVA: 0x0006178B File Offset: 0x0005F98B
		public bool ShouldApplyTheme
		{
			get
			{
				return this._shouldApplyTheme;
			}
			set
			{
				this._shouldApplyTheme = value;
			}
		}

		// Token: 0x1700087C RID: 2172
		// (get) Token: 0x06001E58 RID: 7768 RVA: 0x00061794 File Offset: 0x0005F994
		// (set) Token: 0x06001E59 RID: 7769 RVA: 0x0006179C File Offset: 0x0005F99C
		public EventHandler DataBindingHandler
		{
			get
			{
				return this._dataBindingHandler;
			}
			set
			{
				this._dataBindingHandler = value;
			}
		}

		// Token: 0x1700087D RID: 2173
		// (get) Token: 0x06001E5A RID: 7770 RVA: 0x000617A5 File Offset: 0x0005F9A5
		public IDesignerHost DesignerHost
		{
			get
			{
				return this._designerHost;
			}
		}

		// Token: 0x1700087E RID: 2174
		// (get) Token: 0x06001E5B RID: 7771 RVA: 0x000617AD File Offset: 0x0005F9AD
		// (set) Token: 0x06001E5C RID: 7772 RVA: 0x000617C3 File Offset: 0x0005F9C3
		public string DocumentUrl
		{
			get
			{
				if (this._documentUrl == null)
				{
					return string.Empty;
				}
				return this._documentUrl;
			}
			set
			{
				this._documentUrl = value;
			}
		}

		// Token: 0x1700087F RID: 2175
		// (get) Token: 0x06001E5D RID: 7773 RVA: 0x000617CC File Offset: 0x0005F9CC
		public string Filter
		{
			get
			{
				if (this._filter == null)
				{
					return string.Empty;
				}
				return this._filter;
			}
		}

		// Token: 0x17000880 RID: 2176
		// (get) Token: 0x06001E5E RID: 7774 RVA: 0x000617E2 File Offset: 0x0005F9E2
		public string ParseText
		{
			get
			{
				return this._parseText;
			}
		}

		// Token: 0x17000881 RID: 2177
		// (get) Token: 0x06001E5F RID: 7775 RVA: 0x000617EA File Offset: 0x0005F9EA
		public ICollection UserControlRegisterEntries
		{
			get
			{
				return this._userControlRegisterEntries;
			}
		}

		// Token: 0x06001E60 RID: 7776 RVA: 0x000617F4 File Offset: 0x0005F9F4
		internal void SetUserControlRegisterEntries(ICollection userControlRegisterEntries, List<TagNamespaceRegisterEntry> tagRegisterEntries)
		{
			if (userControlRegisterEntries == null && tagRegisterEntries == null)
			{
				return;
			}
			List<Triplet> list = new List<Triplet>();
			if (userControlRegisterEntries != null)
			{
				foreach (object obj in userControlRegisterEntries)
				{
					UserControlRegisterEntry userControlRegisterEntry = (UserControlRegisterEntry)obj;
					list.Add(new Triplet(userControlRegisterEntry.TagPrefix, new Pair(userControlRegisterEntry.TagName, userControlRegisterEntry.UserControlSource.ToString()), null));
				}
			}
			if (tagRegisterEntries != null)
			{
				foreach (TagNamespaceRegisterEntry tagNamespaceRegisterEntry in tagRegisterEntries)
				{
					list.Add(new Triplet(tagNamespaceRegisterEntry.TagPrefix, null, new Pair(tagNamespaceRegisterEntry.Namespace, tagNamespaceRegisterEntry.AssemblyName)));
				}
			}
			this._userControlRegisterEntries = list;
		}

		// Token: 0x0400198A RID: 6538
		private IDesignerHost _designerHost;

		// Token: 0x0400198B RID: 6539
		private string _documentUrl;

		// Token: 0x0400198C RID: 6540
		private EventHandler _dataBindingHandler;

		// Token: 0x0400198D RID: 6541
		private string _parseText;

		// Token: 0x0400198E RID: 6542
		private string _filter;

		// Token: 0x0400198F RID: 6543
		private bool _shouldApplyTheme;

		// Token: 0x04001990 RID: 6544
		private ICollection _userControlRegisterEntries;
	}
}
