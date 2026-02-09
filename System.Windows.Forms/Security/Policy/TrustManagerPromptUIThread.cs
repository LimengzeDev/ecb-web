using System;
using System.Security.Cryptography.X509Certificates;
using System.Threading;
using System.Windows.Forms;

namespace System.Security.Policy
{
	// Token: 0x02000504 RID: 1284
	internal class TrustManagerPromptUIThread
	{
		// Token: 0x06005456 RID: 21590 RVA: 0x00160694 File Offset: 0x0015E894
		public TrustManagerPromptUIThread(string appName, string defaultBrowserExePath, string supportUrl, string deploymentUrl, string publisherName, X509Certificate2 certificate, TrustManagerPromptOptions options)
		{
			this.m_appName = appName;
			this.m_defaultBrowserExePath = defaultBrowserExePath;
			this.m_supportUrl = supportUrl;
			this.m_deploymentUrl = deploymentUrl;
			this.m_publisherName = publisherName;
			this.m_certificate = certificate;
			this.m_options = options;
		}

		// Token: 0x06005457 RID: 21591 RVA: 0x001606E4 File Offset: 0x0015E8E4
		public DialogResult ShowDialog()
		{
			Thread thread = new Thread(new ThreadStart(this.ShowDialogWork));
			thread.SetApartmentState(ApartmentState.STA);
			thread.Start();
			thread.Join();
			return this.m_ret;
		}

		// Token: 0x06005458 RID: 21592 RVA: 0x0016071C File Offset: 0x0015E91C
		private void ShowDialogWork()
		{
			try
			{
				Application.EnableVisualStyles();
				Application.SetCompatibleTextRenderingDefault(false);
				using (TrustManagerPromptUI trustManagerPromptUI = new TrustManagerPromptUI(this.m_appName, this.m_defaultBrowserExePath, this.m_supportUrl, this.m_deploymentUrl, this.m_publisherName, this.m_certificate, this.m_options))
				{
					this.m_ret = trustManagerPromptUI.ShowDialog();
				}
			}
			catch
			{
			}
			finally
			{
				Application.ExitThread();
			}
		}

		// Token: 0x04003641 RID: 13889
		private string m_appName;

		// Token: 0x04003642 RID: 13890
		private string m_defaultBrowserExePath;

		// Token: 0x04003643 RID: 13891
		private string m_supportUrl;

		// Token: 0x04003644 RID: 13892
		private string m_deploymentUrl;

		// Token: 0x04003645 RID: 13893
		private string m_publisherName;

		// Token: 0x04003646 RID: 13894
		private X509Certificate2 m_certificate;

		// Token: 0x04003647 RID: 13895
		private TrustManagerPromptOptions m_options;

		// Token: 0x04003648 RID: 13896
		private DialogResult m_ret = DialogResult.No;
	}
}
