using System;
using System.Web.Util;

namespace System.Web.UI
{
	// Token: 0x02000332 RID: 818
	[AttributeUsage(AttributeTargets.Assembly, AllowMultiple = true)]
	public sealed class WebResourceAttribute : Attribute
	{
		// Token: 0x060025EB RID: 9707 RVA: 0x0007CAFC File Offset: 0x0007ACFC
		public WebResourceAttribute(string webResource, string contentType)
		{
			if (string.IsNullOrEmpty(webResource))
			{
				throw ExceptionUtil.ParameterNullOrEmpty("webResource");
			}
			if (string.IsNullOrEmpty(contentType))
			{
				throw ExceptionUtil.ParameterNullOrEmpty("contentType");
			}
			this._contentType = contentType;
			this._webResource = webResource;
			this._performSubstitution = false;
		}

		// Token: 0x17000A83 RID: 2691
		// (get) Token: 0x060025EC RID: 9708 RVA: 0x0007CB4A File Offset: 0x0007AD4A
		// (set) Token: 0x060025ED RID: 9709 RVA: 0x0007CB5B File Offset: 0x0007AD5B
		public string CdnPath
		{
			get
			{
				return this._cdnPath ?? string.Empty;
			}
			set
			{
				this._cdnPath = value;
			}
		}

		// Token: 0x17000A84 RID: 2692
		// (get) Token: 0x060025EE RID: 9710 RVA: 0x0007CB64 File Offset: 0x0007AD64
		// (set) Token: 0x060025EF RID: 9711 RVA: 0x0007CB6C File Offset: 0x0007AD6C
		public string LoadSuccessExpression { get; set; }

		// Token: 0x17000A85 RID: 2693
		// (get) Token: 0x060025F0 RID: 9712 RVA: 0x0007CB78 File Offset: 0x0007AD78
		internal string CdnPathSecureConnection
		{
			get
			{
				if (this._cdnPathSecureConnection == null)
				{
					string text = this.CdnPath;
					if (string.IsNullOrEmpty(text) || !this.CdnSupportsSecureConnection || !text.StartsWith("http://", StringComparison.OrdinalIgnoreCase))
					{
						text = string.Empty;
					}
					else
					{
						text = "https" + text.Substring(4);
					}
					this._cdnPathSecureConnection = text;
				}
				return this._cdnPathSecureConnection;
			}
		}

		// Token: 0x17000A86 RID: 2694
		// (get) Token: 0x060025F1 RID: 9713 RVA: 0x0007CBD9 File Offset: 0x0007ADD9
		// (set) Token: 0x060025F2 RID: 9714 RVA: 0x0007CBE1 File Offset: 0x0007ADE1
		public bool CdnSupportsSecureConnection
		{
			get
			{
				return this._cdnSupportsSecureConnection;
			}
			set
			{
				this._cdnSupportsSecureConnection = value;
			}
		}

		// Token: 0x17000A87 RID: 2695
		// (get) Token: 0x060025F3 RID: 9715 RVA: 0x0007CBEA File Offset: 0x0007ADEA
		public string ContentType
		{
			get
			{
				return this._contentType;
			}
		}

		// Token: 0x17000A88 RID: 2696
		// (get) Token: 0x060025F4 RID: 9716 RVA: 0x0007CBF2 File Offset: 0x0007ADF2
		// (set) Token: 0x060025F5 RID: 9717 RVA: 0x0007CBFA File Offset: 0x0007ADFA
		public bool PerformSubstitution
		{
			get
			{
				return this._performSubstitution;
			}
			set
			{
				this._performSubstitution = value;
			}
		}

		// Token: 0x17000A89 RID: 2697
		// (get) Token: 0x060025F6 RID: 9718 RVA: 0x0007CC03 File Offset: 0x0007AE03
		public string WebResource
		{
			get
			{
				return this._webResource;
			}
		}

		// Token: 0x04001DA1 RID: 7585
		private string _contentType;

		// Token: 0x04001DA2 RID: 7586
		private bool _performSubstitution;

		// Token: 0x04001DA3 RID: 7587
		private string _webResource;

		// Token: 0x04001DA4 RID: 7588
		private string _cdnPath;

		// Token: 0x04001DA5 RID: 7589
		private string _cdnPathSecureConnection;

		// Token: 0x04001DA6 RID: 7590
		private bool _cdnSupportsSecureConnection;

		// Token: 0x04001DA7 RID: 7591
		internal const string _microsoftCdnBasePath = "http://ajax.aspnetcdn.com/ajax/4.6/1/";
	}
}
