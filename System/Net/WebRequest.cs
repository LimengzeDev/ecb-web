using System;
using System.Collections;
using System.ComponentModel;
using System.Diagnostics.Tracing;
using System.IO;
using System.Net.Cache;
using System.Net.Configuration;
using System.Net.Security;
using System.Reflection;
using System.Runtime.Serialization;
using System.Security;
using System.Security.Permissions;
using System.Security.Principal;
using System.Threading;
using System.Threading.Tasks;

namespace System.Net
{
	// Token: 0x0200018A RID: 394
	[__DynamicallyInvokable]
	[Serializable]
	public abstract class WebRequest : MarshalByRefObject, ISerializable
	{
		// Token: 0x1700033E RID: 830
		// (get) Token: 0x06000EC3 RID: 3779 RVA: 0x0004D9CF File Offset: 0x0004BBCF
		[Obsolete("This API supports the .NET Framework infrastructure and is not intended to be used directly from your code.", true)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		public virtual IWebRequestCreate CreatorInstance
		{
			get
			{
				return WebRequest.webRequestCreate;
			}
		}

		// Token: 0x06000EC4 RID: 3780 RVA: 0x0004D9D6 File Offset: 0x0004BBD6
		[Obsolete("This API supports the .NET Framework infrastructure and is not intended to be used directly from your code.", true)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		public static void RegisterPortableWebRequestCreator(IWebRequestCreate creator)
		{
		}

		// Token: 0x1700033F RID: 831
		// (get) Token: 0x06000EC5 RID: 3781 RVA: 0x0004D9D8 File Offset: 0x0004BBD8
		private static object InternalSyncObject
		{
			get
			{
				if (WebRequest.s_InternalSyncObject == null)
				{
					object value = new object();
					Interlocked.CompareExchange(ref WebRequest.s_InternalSyncObject, value, null);
				}
				return WebRequest.s_InternalSyncObject;
			}
		}

		// Token: 0x17000340 RID: 832
		// (get) Token: 0x06000EC6 RID: 3782 RVA: 0x0004DA04 File Offset: 0x0004BC04
		internal static TimerThread.Queue DefaultTimerQueue
		{
			get
			{
				return WebRequest.s_DefaultTimerQueue;
			}
		}

		// Token: 0x06000EC7 RID: 3783 RVA: 0x0004DA0C File Offset: 0x0004BC0C
		private static WebRequest Create(Uri requestUri, bool useUriBase)
		{
			if (Logging.On)
			{
				Logging.Enter(Logging.Web, "WebRequest", "Create", requestUri.ToString());
			}
			WebRequestPrefixElement webRequestPrefixElement = null;
			bool flag = false;
			string text;
			if (!useUriBase)
			{
				text = requestUri.AbsoluteUri;
			}
			else
			{
				text = requestUri.Scheme + ":";
			}
			int length = text.Length;
			ArrayList prefixList = WebRequest.PrefixList;
			for (int i = 0; i < prefixList.Count; i++)
			{
				webRequestPrefixElement = (WebRequestPrefixElement)prefixList[i];
				if (length >= webRequestPrefixElement.Prefix.Length && string.Compare(webRequestPrefixElement.Prefix, 0, text, 0, webRequestPrefixElement.Prefix.Length, StringComparison.OrdinalIgnoreCase) == 0)
				{
					flag = true;
					break;
				}
			}
			if (flag)
			{
				WebRequest webRequest = webRequestPrefixElement.Creator.Create(requestUri);
				if (Logging.On)
				{
					Logging.Exit(Logging.Web, "WebRequest", "Create", webRequest);
				}
				return webRequest;
			}
			if (Logging.On)
			{
				Logging.Exit(Logging.Web, "WebRequest", "Create", null);
			}
			throw new NotSupportedException(SR.GetString("net_unknown_prefix"));
		}

		// Token: 0x06000EC8 RID: 3784 RVA: 0x0004DB1B File Offset: 0x0004BD1B
		[__DynamicallyInvokable]
		public static WebRequest Create(string requestUriString)
		{
			if (requestUriString == null)
			{
				throw new ArgumentNullException("requestUriString");
			}
			return WebRequest.Create(new Uri(requestUriString), false);
		}

		// Token: 0x06000EC9 RID: 3785 RVA: 0x0004DB37 File Offset: 0x0004BD37
		[__DynamicallyInvokable]
		public static WebRequest Create(Uri requestUri)
		{
			if (requestUri == null)
			{
				throw new ArgumentNullException("requestUri");
			}
			return WebRequest.Create(requestUri, false);
		}

		// Token: 0x06000ECA RID: 3786 RVA: 0x0004DB54 File Offset: 0x0004BD54
		public static WebRequest CreateDefault(Uri requestUri)
		{
			if (requestUri == null)
			{
				throw new ArgumentNullException("requestUri");
			}
			return WebRequest.Create(requestUri, true);
		}

		// Token: 0x06000ECB RID: 3787 RVA: 0x0004DB71 File Offset: 0x0004BD71
		[__DynamicallyInvokable]
		public static HttpWebRequest CreateHttp(string requestUriString)
		{
			if (requestUriString == null)
			{
				throw new ArgumentNullException("requestUriString");
			}
			return WebRequest.CreateHttp(new Uri(requestUriString));
		}

		// Token: 0x06000ECC RID: 3788 RVA: 0x0004DB8C File Offset: 0x0004BD8C
		[__DynamicallyInvokable]
		public static HttpWebRequest CreateHttp(Uri requestUri)
		{
			if (requestUri == null)
			{
				throw new ArgumentNullException("requestUri");
			}
			if (requestUri.Scheme != Uri.UriSchemeHttp && requestUri.Scheme != Uri.UriSchemeHttps)
			{
				throw new NotSupportedException(SR.GetString("net_unknown_prefix"));
			}
			return (HttpWebRequest)WebRequest.CreateDefault(requestUri);
		}

		// Token: 0x06000ECD RID: 3789 RVA: 0x0004DBEC File Offset: 0x0004BDEC
		[__DynamicallyInvokable]
		public static bool RegisterPrefix(string prefix, IWebRequestCreate creator)
		{
			bool flag = false;
			if (prefix == null)
			{
				throw new ArgumentNullException("prefix");
			}
			if (creator == null)
			{
				throw new ArgumentNullException("creator");
			}
			ExceptionHelper.WebPermissionUnrestricted.Demand();
			object internalSyncObject = WebRequest.InternalSyncObject;
			lock (internalSyncObject)
			{
				ArrayList arrayList = (ArrayList)WebRequest.PrefixList.Clone();
				Uri uri;
				if (Uri.TryCreate(prefix, UriKind.Absolute, out uri))
				{
					string text = uri.AbsoluteUri;
					if (!prefix.EndsWith("/", StringComparison.Ordinal) && uri.GetComponents(UriComponents.Path | UriComponents.Query | UriComponents.Fragment, UriFormat.UriEscaped).Equals("/"))
					{
						text = text.Substring(0, text.Length - 1);
					}
					prefix = text;
				}
				int i;
				for (i = 0; i < arrayList.Count; i++)
				{
					WebRequestPrefixElement webRequestPrefixElement = (WebRequestPrefixElement)arrayList[i];
					if (prefix.Length > webRequestPrefixElement.Prefix.Length)
					{
						break;
					}
					if (prefix.Length == webRequestPrefixElement.Prefix.Length && string.Compare(webRequestPrefixElement.Prefix, prefix, StringComparison.OrdinalIgnoreCase) == 0)
					{
						flag = true;
						break;
					}
				}
				if (!flag)
				{
					arrayList.Insert(i, new WebRequestPrefixElement(prefix, creator));
					WebRequest.PrefixList = arrayList;
				}
			}
			return !flag;
		}

		// Token: 0x17000341 RID: 833
		// (get) Token: 0x06000ECE RID: 3790 RVA: 0x0004DD28 File Offset: 0x0004BF28
		// (set) Token: 0x06000ECF RID: 3791 RVA: 0x0004DD8C File Offset: 0x0004BF8C
		internal static ArrayList PrefixList
		{
			get
			{
				if (WebRequest.s_PrefixList == null)
				{
					object internalSyncObject = WebRequest.InternalSyncObject;
					lock (internalSyncObject)
					{
						if (WebRequest.s_PrefixList == null)
						{
							WebRequest.s_PrefixList = WebRequestModulesSectionInternal.GetSection().WebRequestModules;
						}
					}
				}
				return WebRequest.s_PrefixList;
			}
			set
			{
				WebRequest.s_PrefixList = value;
			}
		}

		// Token: 0x06000ED0 RID: 3792 RVA: 0x0004DD96 File Offset: 0x0004BF96
		[__DynamicallyInvokable]
		protected WebRequest()
		{
			this.m_ImpersonationLevel = TokenImpersonationLevel.Delegation;
			this.m_AuthenticationLevel = AuthenticationLevel.MutualAuthRequested;
		}

		// Token: 0x06000ED1 RID: 3793 RVA: 0x0004DDAC File Offset: 0x0004BFAC
		protected WebRequest(SerializationInfo serializationInfo, StreamingContext streamingContext)
		{
		}

		// Token: 0x06000ED2 RID: 3794 RVA: 0x0004DDB4 File Offset: 0x0004BFB4
		[SecurityPermission(SecurityAction.LinkDemand, Flags = SecurityPermissionFlag.SerializationFormatter, SerializationFormatter = true)]
		void ISerializable.GetObjectData(SerializationInfo serializationInfo, StreamingContext streamingContext)
		{
			this.GetObjectData(serializationInfo, streamingContext);
		}

		// Token: 0x06000ED3 RID: 3795 RVA: 0x0004DDBE File Offset: 0x0004BFBE
		[SecurityPermission(SecurityAction.Demand, SerializationFormatter = true)]
		protected virtual void GetObjectData(SerializationInfo serializationInfo, StreamingContext streamingContext)
		{
		}

		// Token: 0x17000342 RID: 834
		// (get) Token: 0x06000ED4 RID: 3796 RVA: 0x0004DDC0 File Offset: 0x0004BFC0
		// (set) Token: 0x06000ED5 RID: 3797 RVA: 0x0004DDD4 File Offset: 0x0004BFD4
		public static RequestCachePolicy DefaultCachePolicy
		{
			get
			{
				return RequestCacheManager.GetBinding(string.Empty).Policy;
			}
			set
			{
				ExceptionHelper.WebPermissionUnrestricted.Demand();
				RequestCacheBinding binding = RequestCacheManager.GetBinding(string.Empty);
				RequestCacheManager.SetBinding(string.Empty, new RequestCacheBinding(binding.Cache, binding.Validator, value));
			}
		}

		// Token: 0x17000343 RID: 835
		// (get) Token: 0x06000ED6 RID: 3798 RVA: 0x0004DE12 File Offset: 0x0004C012
		// (set) Token: 0x06000ED7 RID: 3799 RVA: 0x0004DE1A File Offset: 0x0004C01A
		public virtual RequestCachePolicy CachePolicy
		{
			get
			{
				return this.m_CachePolicy;
			}
			set
			{
				this.InternalSetCachePolicy(value);
			}
		}

		// Token: 0x06000ED8 RID: 3800 RVA: 0x0004DE24 File Offset: 0x0004C024
		private void InternalSetCachePolicy(RequestCachePolicy policy)
		{
			if (this.m_CacheBinding != null && this.m_CacheBinding.Cache != null && this.m_CacheBinding.Validator != null && this.CacheProtocol == null && policy != null && policy.Level != RequestCacheLevel.BypassCache)
			{
				this.CacheProtocol = new RequestCacheProtocol(this.m_CacheBinding.Cache, this.m_CacheBinding.Validator.CreateValidator());
			}
			this.m_CachePolicy = policy;
		}

		// Token: 0x17000344 RID: 836
		// (get) Token: 0x06000ED9 RID: 3801 RVA: 0x0004DE94 File Offset: 0x0004C094
		// (set) Token: 0x06000EDA RID: 3802 RVA: 0x0004DE9B File Offset: 0x0004C09B
		[__DynamicallyInvokable]
		public virtual string Method
		{
			[__DynamicallyInvokable]
			get
			{
				throw ExceptionHelper.PropertyNotImplementedException;
			}
			[__DynamicallyInvokable]
			set
			{
				throw ExceptionHelper.PropertyNotImplementedException;
			}
		}

		// Token: 0x17000345 RID: 837
		// (get) Token: 0x06000EDB RID: 3803 RVA: 0x0004DEA2 File Offset: 0x0004C0A2
		[__DynamicallyInvokable]
		public virtual Uri RequestUri
		{
			[__DynamicallyInvokable]
			get
			{
				throw ExceptionHelper.PropertyNotImplementedException;
			}
		}

		// Token: 0x17000346 RID: 838
		// (get) Token: 0x06000EDC RID: 3804 RVA: 0x0004DEA9 File Offset: 0x0004C0A9
		// (set) Token: 0x06000EDD RID: 3805 RVA: 0x0004DEB0 File Offset: 0x0004C0B0
		public virtual string ConnectionGroupName
		{
			get
			{
				throw ExceptionHelper.PropertyNotImplementedException;
			}
			set
			{
				throw ExceptionHelper.PropertyNotImplementedException;
			}
		}

		// Token: 0x17000347 RID: 839
		// (get) Token: 0x06000EDE RID: 3806 RVA: 0x0004DEB7 File Offset: 0x0004C0B7
		// (set) Token: 0x06000EDF RID: 3807 RVA: 0x0004DEBE File Offset: 0x0004C0BE
		[__DynamicallyInvokable]
		public virtual WebHeaderCollection Headers
		{
			[__DynamicallyInvokable]
			get
			{
				throw ExceptionHelper.PropertyNotImplementedException;
			}
			[__DynamicallyInvokable]
			set
			{
				throw ExceptionHelper.PropertyNotImplementedException;
			}
		}

		// Token: 0x17000348 RID: 840
		// (get) Token: 0x06000EE0 RID: 3808 RVA: 0x0004DEC5 File Offset: 0x0004C0C5
		// (set) Token: 0x06000EE1 RID: 3809 RVA: 0x0004DECC File Offset: 0x0004C0CC
		public virtual long ContentLength
		{
			get
			{
				throw ExceptionHelper.PropertyNotImplementedException;
			}
			set
			{
				throw ExceptionHelper.PropertyNotImplementedException;
			}
		}

		// Token: 0x17000349 RID: 841
		// (get) Token: 0x06000EE2 RID: 3810 RVA: 0x0004DED3 File Offset: 0x0004C0D3
		// (set) Token: 0x06000EE3 RID: 3811 RVA: 0x0004DEDA File Offset: 0x0004C0DA
		[__DynamicallyInvokable]
		public virtual string ContentType
		{
			[__DynamicallyInvokable]
			get
			{
				throw ExceptionHelper.PropertyNotImplementedException;
			}
			[__DynamicallyInvokable]
			set
			{
				throw ExceptionHelper.PropertyNotImplementedException;
			}
		}

		// Token: 0x1700034A RID: 842
		// (get) Token: 0x06000EE4 RID: 3812 RVA: 0x0004DEE1 File Offset: 0x0004C0E1
		// (set) Token: 0x06000EE5 RID: 3813 RVA: 0x0004DEE8 File Offset: 0x0004C0E8
		[__DynamicallyInvokable]
		public virtual ICredentials Credentials
		{
			[__DynamicallyInvokable]
			get
			{
				throw ExceptionHelper.PropertyNotImplementedException;
			}
			[__DynamicallyInvokable]
			set
			{
				throw ExceptionHelper.PropertyNotImplementedException;
			}
		}

		// Token: 0x1700034B RID: 843
		// (get) Token: 0x06000EE6 RID: 3814 RVA: 0x0004DEEF File Offset: 0x0004C0EF
		// (set) Token: 0x06000EE7 RID: 3815 RVA: 0x0004DEF6 File Offset: 0x0004C0F6
		[__DynamicallyInvokable]
		public virtual bool UseDefaultCredentials
		{
			[__DynamicallyInvokable]
			get
			{
				throw ExceptionHelper.PropertyNotImplementedException;
			}
			[__DynamicallyInvokable]
			set
			{
				throw ExceptionHelper.PropertyNotImplementedException;
			}
		}

		// Token: 0x1700034C RID: 844
		// (get) Token: 0x06000EE8 RID: 3816 RVA: 0x0004DEFD File Offset: 0x0004C0FD
		// (set) Token: 0x06000EE9 RID: 3817 RVA: 0x0004DF04 File Offset: 0x0004C104
		[__DynamicallyInvokable]
		public virtual IWebProxy Proxy
		{
			[__DynamicallyInvokable]
			get
			{
				throw ExceptionHelper.PropertyNotImplementedException;
			}
			[__DynamicallyInvokable]
			set
			{
				throw ExceptionHelper.PropertyNotImplementedException;
			}
		}

		// Token: 0x1700034D RID: 845
		// (get) Token: 0x06000EEA RID: 3818 RVA: 0x0004DF0B File Offset: 0x0004C10B
		// (set) Token: 0x06000EEB RID: 3819 RVA: 0x0004DF12 File Offset: 0x0004C112
		public virtual bool PreAuthenticate
		{
			get
			{
				throw ExceptionHelper.PropertyNotImplementedException;
			}
			set
			{
				throw ExceptionHelper.PropertyNotImplementedException;
			}
		}

		// Token: 0x1700034E RID: 846
		// (get) Token: 0x06000EEC RID: 3820 RVA: 0x0004DF19 File Offset: 0x0004C119
		// (set) Token: 0x06000EED RID: 3821 RVA: 0x0004DF20 File Offset: 0x0004C120
		public virtual int Timeout
		{
			get
			{
				throw ExceptionHelper.PropertyNotImplementedException;
			}
			set
			{
				throw ExceptionHelper.PropertyNotImplementedException;
			}
		}

		// Token: 0x06000EEE RID: 3822 RVA: 0x0004DF27 File Offset: 0x0004C127
		public virtual Stream GetRequestStream()
		{
			throw ExceptionHelper.MethodNotImplementedException;
		}

		// Token: 0x06000EEF RID: 3823 RVA: 0x0004DF2E File Offset: 0x0004C12E
		public virtual WebResponse GetResponse()
		{
			throw ExceptionHelper.MethodNotImplementedException;
		}

		// Token: 0x06000EF0 RID: 3824 RVA: 0x0004DF35 File Offset: 0x0004C135
		[__DynamicallyInvokable]
		[HostProtection(SecurityAction.LinkDemand, ExternalThreading = true)]
		public virtual IAsyncResult BeginGetResponse(AsyncCallback callback, object state)
		{
			throw ExceptionHelper.MethodNotImplementedException;
		}

		// Token: 0x06000EF1 RID: 3825 RVA: 0x0004DF3C File Offset: 0x0004C13C
		[__DynamicallyInvokable]
		public virtual WebResponse EndGetResponse(IAsyncResult asyncResult)
		{
			throw ExceptionHelper.MethodNotImplementedException;
		}

		// Token: 0x06000EF2 RID: 3826 RVA: 0x0004DF43 File Offset: 0x0004C143
		[__DynamicallyInvokable]
		[HostProtection(SecurityAction.LinkDemand, ExternalThreading = true)]
		public virtual IAsyncResult BeginGetRequestStream(AsyncCallback callback, object state)
		{
			throw ExceptionHelper.MethodNotImplementedException;
		}

		// Token: 0x06000EF3 RID: 3827 RVA: 0x0004DF4A File Offset: 0x0004C14A
		[__DynamicallyInvokable]
		public virtual Stream EndGetRequestStream(IAsyncResult asyncResult)
		{
			throw ExceptionHelper.MethodNotImplementedException;
		}

		// Token: 0x06000EF4 RID: 3828 RVA: 0x0004DF54 File Offset: 0x0004C154
		[__DynamicallyInvokable]
		[HostProtection(SecurityAction.LinkDemand, ExternalThreading = true)]
		public virtual Task<Stream> GetRequestStreamAsync()
		{
			IWebProxy webProxy = null;
			try
			{
				webProxy = this.Proxy;
			}
			catch (NotImplementedException)
			{
			}
			if (ExecutionContext.IsFlowSuppressed() && (this.UseDefaultCredentials || this.Credentials != null || (webProxy != null && webProxy.Credentials != null)))
			{
				WindowsIdentity currentUser = this.SafeCaptureIdenity();
				return Task.Run<Stream>(delegate()
				{
					Task<Stream> result;
					using (WindowsIdentity currentUser = currentUser)
					{
						using (currentUser.Impersonate())
						{
							result = Task<Stream>.Factory.FromAsync(new Func<AsyncCallback, object, IAsyncResult>(this.BeginGetRequestStream), new Func<IAsyncResult, Stream>(this.EndGetRequestStream), null);
						}
					}
					return result;
				});
			}
			return Task.Run<Stream>(() => Task<Stream>.Factory.FromAsync(new Func<AsyncCallback, object, IAsyncResult>(this.BeginGetRequestStream), new Func<IAsyncResult, Stream>(this.EndGetRequestStream), null));
		}

		// Token: 0x06000EF5 RID: 3829 RVA: 0x0004DFE0 File Offset: 0x0004C1E0
		[__DynamicallyInvokable]
		[HostProtection(SecurityAction.LinkDemand, ExternalThreading = true)]
		public virtual Task<WebResponse> GetResponseAsync()
		{
			IWebProxy webProxy = null;
			try
			{
				webProxy = this.Proxy;
			}
			catch (NotImplementedException)
			{
			}
			if (ExecutionContext.IsFlowSuppressed() && (this.UseDefaultCredentials || this.Credentials != null || (webProxy != null && webProxy.Credentials != null)))
			{
				WindowsIdentity currentUser = this.SafeCaptureIdenity();
				return Task.Run<WebResponse>(delegate()
				{
					Task<WebResponse> result;
					using (WindowsIdentity currentUser = currentUser)
					{
						using (currentUser.Impersonate())
						{
							result = Task<WebResponse>.Factory.FromAsync(new Func<AsyncCallback, object, IAsyncResult>(this.BeginGetResponse), new Func<IAsyncResult, WebResponse>(this.EndGetResponse), null);
						}
					}
					return result;
				});
			}
			return Task.Run<WebResponse>(() => Task<WebResponse>.Factory.FromAsync(new Func<AsyncCallback, object, IAsyncResult>(this.BeginGetResponse), new Func<IAsyncResult, WebResponse>(this.EndGetResponse), null));
		}

		// Token: 0x06000EF6 RID: 3830 RVA: 0x0004E06C File Offset: 0x0004C26C
		[SecuritySafeCritical]
		[SecurityPermission(SecurityAction.Assert, Flags = SecurityPermissionFlag.ControlPrincipal)]
		private WindowsIdentity SafeCaptureIdenity()
		{
			return WindowsIdentity.GetCurrent();
		}

		// Token: 0x06000EF7 RID: 3831 RVA: 0x0004E073 File Offset: 0x0004C273
		[__DynamicallyInvokable]
		public virtual void Abort()
		{
			throw ExceptionHelper.MethodNotImplementedException;
		}

		// Token: 0x1700034F RID: 847
		// (get) Token: 0x06000EF8 RID: 3832 RVA: 0x0004E07A File Offset: 0x0004C27A
		// (set) Token: 0x06000EF9 RID: 3833 RVA: 0x0004E082 File Offset: 0x0004C282
		internal RequestCacheProtocol CacheProtocol
		{
			get
			{
				return this.m_CacheProtocol;
			}
			set
			{
				this.m_CacheProtocol = value;
			}
		}

		// Token: 0x17000350 RID: 848
		// (get) Token: 0x06000EFA RID: 3834 RVA: 0x0004E08B File Offset: 0x0004C28B
		// (set) Token: 0x06000EFB RID: 3835 RVA: 0x0004E093 File Offset: 0x0004C293
		public AuthenticationLevel AuthenticationLevel
		{
			get
			{
				return this.m_AuthenticationLevel;
			}
			set
			{
				this.m_AuthenticationLevel = value;
			}
		}

		// Token: 0x06000EFC RID: 3836 RVA: 0x0004E09C File Offset: 0x0004C29C
		internal virtual ContextAwareResult GetConnectingContext()
		{
			throw ExceptionHelper.MethodNotImplementedException;
		}

		// Token: 0x06000EFD RID: 3837 RVA: 0x0004E0A3 File Offset: 0x0004C2A3
		internal virtual ContextAwareResult GetWritingContext()
		{
			throw ExceptionHelper.MethodNotImplementedException;
		}

		// Token: 0x06000EFE RID: 3838 RVA: 0x0004E0AA File Offset: 0x0004C2AA
		internal virtual ContextAwareResult GetReadingContext()
		{
			throw ExceptionHelper.MethodNotImplementedException;
		}

		// Token: 0x17000351 RID: 849
		// (get) Token: 0x06000EFF RID: 3839 RVA: 0x0004E0B1 File Offset: 0x0004C2B1
		// (set) Token: 0x06000F00 RID: 3840 RVA: 0x0004E0B9 File Offset: 0x0004C2B9
		public TokenImpersonationLevel ImpersonationLevel
		{
			get
			{
				return this.m_ImpersonationLevel;
			}
			set
			{
				this.m_ImpersonationLevel = value;
			}
		}

		// Token: 0x06000F01 RID: 3841 RVA: 0x0004E0C2 File Offset: 0x0004C2C2
		internal virtual void RequestCallback(object obj)
		{
			throw ExceptionHelper.MethodNotImplementedException;
		}

		// Token: 0x17000352 RID: 850
		// (get) Token: 0x06000F02 RID: 3842 RVA: 0x0004E0CC File Offset: 0x0004C2CC
		// (set) Token: 0x06000F03 RID: 3843 RVA: 0x0004E13C File Offset: 0x0004C33C
		internal static IWebProxy InternalDefaultWebProxy
		{
			get
			{
				if (!WebRequest.s_DefaultWebProxyInitialized)
				{
					object internalSyncObject = WebRequest.InternalSyncObject;
					lock (internalSyncObject)
					{
						if (!WebRequest.s_DefaultWebProxyInitialized)
						{
							DefaultProxySectionInternal section = DefaultProxySectionInternal.GetSection();
							if (section != null)
							{
								WebRequest.s_DefaultWebProxy = section.WebProxy;
							}
							WebRequest.s_DefaultWebProxyInitialized = true;
						}
					}
				}
				return WebRequest.s_DefaultWebProxy;
			}
			set
			{
				if (!WebRequest.s_DefaultWebProxyInitialized)
				{
					object internalSyncObject = WebRequest.InternalSyncObject;
					lock (internalSyncObject)
					{
						WebRequest.s_DefaultWebProxy = value;
						WebRequest.s_DefaultWebProxyInitialized = true;
						return;
					}
				}
				WebRequest.s_DefaultWebProxy = value;
			}
		}

		// Token: 0x17000353 RID: 851
		// (get) Token: 0x06000F04 RID: 3844 RVA: 0x0004E198 File Offset: 0x0004C398
		// (set) Token: 0x06000F05 RID: 3845 RVA: 0x0004E1A9 File Offset: 0x0004C3A9
		[__DynamicallyInvokable]
		public static IWebProxy DefaultWebProxy
		{
			[__DynamicallyInvokable]
			get
			{
				ExceptionHelper.WebPermissionUnrestricted.Demand();
				return WebRequest.InternalDefaultWebProxy;
			}
			[__DynamicallyInvokable]
			set
			{
				ExceptionHelper.WebPermissionUnrestricted.Demand();
				WebRequest.InternalDefaultWebProxy = value;
			}
		}

		// Token: 0x06000F06 RID: 3846 RVA: 0x0004E1BB File Offset: 0x0004C3BB
		public static IWebProxy GetSystemWebProxy()
		{
			ExceptionHelper.WebPermissionUnrestricted.Demand();
			return WebRequest.InternalGetSystemWebProxy();
		}

		// Token: 0x06000F07 RID: 3847 RVA: 0x0004E1CC File Offset: 0x0004C3CC
		internal static IWebProxy InternalGetSystemWebProxy()
		{
			return new WebRequest.WebProxyWrapperOpaque(new WebProxy(true));
		}

		// Token: 0x06000F08 RID: 3848 RVA: 0x0004E1D9 File Offset: 0x0004C3D9
		internal void SetupCacheProtocol(Uri uri)
		{
			this.m_CacheBinding = RequestCacheManager.GetBinding(uri.Scheme);
			this.InternalSetCachePolicy(this.m_CacheBinding.Policy);
			if (this.m_CachePolicy == null)
			{
				this.InternalSetCachePolicy(WebRequest.DefaultCachePolicy);
			}
		}

		// Token: 0x06000F09 RID: 3849 RVA: 0x0004E210 File Offset: 0x0004C410
		private static void InitEtwMethods()
		{
			Type typeFromHandle = typeof(FrameworkEventSource);
			Type[] types = new Type[]
			{
				typeof(object),
				typeof(string),
				typeof(bool),
				typeof(bool)
			};
			BindingFlags bindingAttr = BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic;
			MethodInfo method = typeFromHandle.GetMethod("BeginGetResponse", bindingAttr, null, types, null);
			MethodInfo method2 = typeFromHandle.GetMethod("EndGetResponse", bindingAttr, null, new Type[]
			{
				typeof(object),
				typeof(bool),
				typeof(bool),
				typeof(int)
			}, null);
			MethodInfo method3 = typeFromHandle.GetMethod("BeginGetRequestStream", bindingAttr, null, types, null);
			MethodInfo method4 = typeFromHandle.GetMethod("EndGetRequestStream", bindingAttr, null, new Type[]
			{
				typeof(object),
				typeof(bool),
				typeof(bool)
			}, null);
			if (method != null && method2 != null && method3 != null && method4 != null)
			{
				WebRequest.s_EtwFireBeginGetResponse = (WebRequest.DelEtwFireBeginWRGet)method.CreateDelegate(typeof(WebRequest.DelEtwFireBeginWRGet), FrameworkEventSource.Log);
				WebRequest.s_EtwFireEndGetResponse = (WebRequest.DelEtwFireEndWRespGet)method2.CreateDelegate(typeof(WebRequest.DelEtwFireEndWRespGet), FrameworkEventSource.Log);
				WebRequest.s_EtwFireBeginGetRequestStream = (WebRequest.DelEtwFireBeginWRGet)method3.CreateDelegate(typeof(WebRequest.DelEtwFireBeginWRGet), FrameworkEventSource.Log);
				WebRequest.s_EtwFireEndGetRequestStream = (WebRequest.DelEtwFireEndWRGet)method4.CreateDelegate(typeof(WebRequest.DelEtwFireEndWRGet), FrameworkEventSource.Log);
			}
			WebRequest.s_TriedGetEtwDelegates = true;
		}

		// Token: 0x06000F0A RID: 3850 RVA: 0x0004E3C8 File Offset: 0x0004C5C8
		internal void LogBeginGetResponse(bool success, bool synchronous)
		{
			string originalString = this.RequestUri.OriginalString;
			if (!WebRequest.s_TriedGetEtwDelegates)
			{
				WebRequest.InitEtwMethods();
			}
			if (WebRequest.s_EtwFireBeginGetResponse != null)
			{
				WebRequest.s_EtwFireBeginGetResponse(this, originalString, success, synchronous);
			}
		}

		// Token: 0x06000F0B RID: 3851 RVA: 0x0004E404 File Offset: 0x0004C604
		internal void LogEndGetResponse(bool success, bool synchronous, int statusCode)
		{
			if (!WebRequest.s_TriedGetEtwDelegates)
			{
				WebRequest.InitEtwMethods();
			}
			if (WebRequest.s_EtwFireEndGetResponse != null)
			{
				WebRequest.s_EtwFireEndGetResponse(this, success, synchronous, statusCode);
			}
		}

		// Token: 0x06000F0C RID: 3852 RVA: 0x0004E42C File Offset: 0x0004C62C
		internal void LogBeginGetRequestStream(bool success, bool synchronous)
		{
			string originalString = this.RequestUri.OriginalString;
			if (!WebRequest.s_TriedGetEtwDelegates)
			{
				WebRequest.InitEtwMethods();
			}
			if (WebRequest.s_EtwFireBeginGetRequestStream != null)
			{
				WebRequest.s_EtwFireBeginGetRequestStream(this, originalString, success, synchronous);
			}
		}

		// Token: 0x06000F0D RID: 3853 RVA: 0x0004E468 File Offset: 0x0004C668
		internal void LogEndGetRequestStream(bool success, bool synchronous)
		{
			if (!WebRequest.s_TriedGetEtwDelegates)
			{
				WebRequest.InitEtwMethods();
			}
			if (WebRequest.s_EtwFireEndGetRequestStream != null)
			{
				WebRequest.s_EtwFireEndGetRequestStream(this, success, synchronous);
			}
		}

		// Token: 0x04001275 RID: 4725
		internal const int DefaultTimeout = 100000;

		// Token: 0x04001276 RID: 4726
		private static volatile ArrayList s_PrefixList;

		// Token: 0x04001277 RID: 4727
		private static object s_InternalSyncObject;

		// Token: 0x04001278 RID: 4728
		private static TimerThread.Queue s_DefaultTimerQueue = TimerThread.CreateQueue(100000);

		// Token: 0x04001279 RID: 4729
		private AuthenticationLevel m_AuthenticationLevel;

		// Token: 0x0400127A RID: 4730
		private TokenImpersonationLevel m_ImpersonationLevel;

		// Token: 0x0400127B RID: 4731
		private RequestCachePolicy m_CachePolicy;

		// Token: 0x0400127C RID: 4732
		private RequestCacheProtocol m_CacheProtocol;

		// Token: 0x0400127D RID: 4733
		private RequestCacheBinding m_CacheBinding;

		// Token: 0x0400127E RID: 4734
		private static WebRequest.DesignerWebRequestCreate webRequestCreate = new WebRequest.DesignerWebRequestCreate();

		// Token: 0x0400127F RID: 4735
		private static volatile IWebProxy s_DefaultWebProxy;

		// Token: 0x04001280 RID: 4736
		private static volatile bool s_DefaultWebProxyInitialized;

		// Token: 0x04001281 RID: 4737
		private static WebRequest.DelEtwFireBeginWRGet s_EtwFireBeginGetResponse;

		// Token: 0x04001282 RID: 4738
		private static WebRequest.DelEtwFireEndWRespGet s_EtwFireEndGetResponse;

		// Token: 0x04001283 RID: 4739
		private static WebRequest.DelEtwFireBeginWRGet s_EtwFireBeginGetRequestStream;

		// Token: 0x04001284 RID: 4740
		private static WebRequest.DelEtwFireEndWRGet s_EtwFireEndGetRequestStream;

		// Token: 0x04001285 RID: 4741
		private static volatile bool s_TriedGetEtwDelegates;

		// Token: 0x02000733 RID: 1843
		internal class DesignerWebRequestCreate : IWebRequestCreate
		{
			// Token: 0x06004189 RID: 16777 RVA: 0x0010FFC8 File Offset: 0x0010E1C8
			public WebRequest Create(Uri uri)
			{
				return WebRequest.Create(uri);
			}
		}

		// Token: 0x02000734 RID: 1844
		internal class WebProxyWrapperOpaque : IAutoWebProxy, IWebProxy
		{
			// Token: 0x0600418B RID: 16779 RVA: 0x0010FFD8 File Offset: 0x0010E1D8
			internal WebProxyWrapperOpaque(WebProxy webProxy)
			{
				this.webProxy = webProxy;
			}

			// Token: 0x0600418C RID: 16780 RVA: 0x0010FFE7 File Offset: 0x0010E1E7
			public Uri GetProxy(Uri destination)
			{
				return this.webProxy.GetProxy(destination);
			}

			// Token: 0x0600418D RID: 16781 RVA: 0x0010FFF5 File Offset: 0x0010E1F5
			public bool IsBypassed(Uri host)
			{
				return this.webProxy.IsBypassed(host);
			}

			// Token: 0x17000EFB RID: 3835
			// (get) Token: 0x0600418E RID: 16782 RVA: 0x00110003 File Offset: 0x0010E203
			// (set) Token: 0x0600418F RID: 16783 RVA: 0x00110010 File Offset: 0x0010E210
			public ICredentials Credentials
			{
				get
				{
					return this.webProxy.Credentials;
				}
				set
				{
					this.webProxy.Credentials = value;
				}
			}

			// Token: 0x06004190 RID: 16784 RVA: 0x0011001E File Offset: 0x0010E21E
			public ProxyChain GetProxies(Uri destination)
			{
				return ((IAutoWebProxy)this.webProxy).GetProxies(destination);
			}

			// Token: 0x0400318C RID: 12684
			protected readonly WebProxy webProxy;
		}

		// Token: 0x02000735 RID: 1845
		internal class WebProxyWrapper : WebRequest.WebProxyWrapperOpaque
		{
			// Token: 0x06004191 RID: 16785 RVA: 0x0011002C File Offset: 0x0010E22C
			internal WebProxyWrapper(WebProxy webProxy) : base(webProxy)
			{
			}

			// Token: 0x17000EFC RID: 3836
			// (get) Token: 0x06004192 RID: 16786 RVA: 0x00110035 File Offset: 0x0010E235
			internal WebProxy WebProxy
			{
				get
				{
					return this.webProxy;
				}
			}
		}

		// Token: 0x02000736 RID: 1846
		// (Invoke) Token: 0x06004194 RID: 16788
		private delegate void DelEtwFireBeginWRGet(object id, string uri, bool success, bool synchronous);

		// Token: 0x02000737 RID: 1847
		// (Invoke) Token: 0x06004198 RID: 16792
		private delegate void DelEtwFireEndWRGet(object id, bool success, bool synchronous);

		// Token: 0x02000738 RID: 1848
		// (Invoke) Token: 0x0600419C RID: 16796
		private delegate void DelEtwFireEndWRespGet(object id, bool success, bool synchronous, int statusCode);
	}
}
