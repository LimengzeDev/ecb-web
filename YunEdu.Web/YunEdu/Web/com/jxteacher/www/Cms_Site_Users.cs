using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Threading;
using System.Web.Services;
using System.Web.Services.Description;
using System.Web.Services.Protocols;
using YunEdu.Web.Properties;

namespace YunEdu.Web.com.jxteacher.www
{
	// Token: 0x020002DF RID: 735
	[DebuggerStepThrough]
	[DesignerCategory("code")]
	[GeneratedCode("System.Web.Services", "4.8.3761.0")]
	[WebServiceBinding(Name = "Cms_Site_UsersSoap", Namespace = "http://tempuri.org/")]
	public class Cms_Site_Users : SoapHttpClientProtocol
	{
		// Token: 0x06001504 RID: 5380 RVA: 0x0015BAE9 File Offset: 0x00159CE9
		public Cms_Site_Users()
		{
			this.Url = Settings.Default.TIMS_Web_com_jxteacher_www_Cms_Site_Users;
			if (this.IsLocalFileSystemWebService(this.Url))
			{
				this.UseDefaultCredentials = true;
				this.useDefaultCredentialsSetExplicitly = false;
				return;
			}
			this.useDefaultCredentialsSetExplicitly = true;
		}

		// Token: 0x170001AC RID: 428
		// (get) Token: 0x06001505 RID: 5381 RVA: 0x0015BB25 File Offset: 0x00159D25
		// (set) Token: 0x06001506 RID: 5382 RVA: 0x0015BB2D File Offset: 0x00159D2D
		public new string Url
		{
			get
			{
				return base.Url;
			}
			set
			{
				if (this.IsLocalFileSystemWebService(base.Url) && !this.useDefaultCredentialsSetExplicitly && !this.IsLocalFileSystemWebService(value))
				{
					base.UseDefaultCredentials = false;
				}
				base.Url = value;
			}
		}

		// Token: 0x170001AD RID: 429
		// (get) Token: 0x06001507 RID: 5383 RVA: 0x0015BB5C File Offset: 0x00159D5C
		// (set) Token: 0x06001508 RID: 5384 RVA: 0x0015BB64 File Offset: 0x00159D64
		public new bool UseDefaultCredentials
		{
			get
			{
				return base.UseDefaultCredentials;
			}
			set
			{
				base.UseDefaultCredentials = value;
				this.useDefaultCredentialsSetExplicitly = true;
			}
		}

		// Token: 0x1400004E RID: 78
		// (add) Token: 0x06001509 RID: 5385 RVA: 0x0015BB74 File Offset: 0x00159D74
		// (remove) Token: 0x0600150A RID: 5386 RVA: 0x0015BBAC File Offset: 0x00159DAC
		public event CreateSiteUsersCompletedEventHandler CreateSiteUsersCompleted;

		// Token: 0x0600150B RID: 5387 RVA: 0x0015BBE4 File Offset: 0x00159DE4
		[SoapDocumentMethod("http://tempuri.org/CreateSiteUsers", RequestNamespace = "http://tempuri.org/", ResponseNamespace = "http://tempuri.org/", Use = SoapBindingUse.Literal, ParameterStyle = SoapParameterStyle.Wrapped)]
		public int CreateSiteUsers(string UserNo, string SiteId)
		{
			object[] array = base.Invoke("CreateSiteUsers", new object[]
			{
				UserNo,
				SiteId
			});
			return (int)array[0];
		}

		// Token: 0x0600150C RID: 5388 RVA: 0x0015BC15 File Offset: 0x00159E15
		public void CreateSiteUsersAsync(string UserNo, string SiteId)
		{
			this.CreateSiteUsersAsync(UserNo, SiteId, null);
		}

		// Token: 0x0600150D RID: 5389 RVA: 0x0015BC20 File Offset: 0x00159E20
		public void CreateSiteUsersAsync(string UserNo, string SiteId, object userState)
		{
			if (this.CreateSiteUsersOperationCompleted == null)
			{
				this.CreateSiteUsersOperationCompleted = new SendOrPostCallback(this.OnCreateSiteUsersOperationCompleted);
			}
			base.InvokeAsync("CreateSiteUsers", new object[]
			{
				UserNo,
				SiteId
			}, this.CreateSiteUsersOperationCompleted, userState);
		}

		// Token: 0x0600150E RID: 5390 RVA: 0x0015BC6C File Offset: 0x00159E6C
		private void OnCreateSiteUsersOperationCompleted(object arg)
		{
			if (this.CreateSiteUsersCompleted != null)
			{
				InvokeCompletedEventArgs invokeCompletedEventArgs = (InvokeCompletedEventArgs)arg;
				this.CreateSiteUsersCompleted(this, new CreateSiteUsersCompletedEventArgs(invokeCompletedEventArgs.Results, invokeCompletedEventArgs.Error, invokeCompletedEventArgs.Cancelled, invokeCompletedEventArgs.UserState));
			}
		}

		// Token: 0x0600150F RID: 5391 RVA: 0x0015BCB1 File Offset: 0x00159EB1
		public new void CancelAsync(object userState)
		{
			base.CancelAsync(userState);
		}

		// Token: 0x06001510 RID: 5392 RVA: 0x0015BCBC File Offset: 0x00159EBC
		private bool IsLocalFileSystemWebService(string url)
		{
			if (url == null || url == string.Empty)
			{
				return false;
			}
			Uri uri = new Uri(url);
			return uri.Port >= 1024 && string.Compare(uri.Host, "localHost", StringComparison.OrdinalIgnoreCase) == 0;
		}

		// Token: 0x04002180 RID: 8576
		private SendOrPostCallback CreateSiteUsersOperationCompleted;

		// Token: 0x04002181 RID: 8577
		private bool useDefaultCredentialsSetExplicitly;
	}
}
