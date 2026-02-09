using System;
using System.ComponentModel;
using System.Configuration.Install;
using System.ServiceProcess;

namespace ECB.API.Service
{
	// Token: 0x0200000C RID: 12
	[RunInstaller(true)]
	public class ProjectInstaller : Installer
	{
		// Token: 0x0600005C RID: 92 RVA: 0x000060E8 File Offset: 0x000042E8
		public ProjectInstaller()
		{
			this.InitializeComponent();
		}

		// Token: 0x0600005D RID: 93 RVA: 0x00002AB9 File Offset: 0x00000CB9
		private void serviceProcessInstaller1_AfterInstall(object sender, InstallEventArgs e)
		{
		}

		// Token: 0x0600005E RID: 94 RVA: 0x00006100 File Offset: 0x00004300
		protected override void Dispose(bool disposing)
		{
			bool flag = disposing && this.components != null;
			if (flag)
			{
				this.components.Dispose();
			}
			base.Dispose(disposing);
		}

		// Token: 0x0600005F RID: 95 RVA: 0x00006138 File Offset: 0x00004338
		private void InitializeComponent()
		{
			this.serviceProcessInstaller1 = new ServiceProcessInstaller();
			this.serviceInstaller1 = new ServiceInstaller();
			this.serviceProcessInstaller1.Account = ServiceAccount.LocalSystem;
			this.serviceProcessInstaller1.Password = null;
			this.serviceProcessInstaller1.Username = null;
			this.serviceProcessInstaller1.AfterInstall += this.serviceProcessInstaller1_AfterInstall;
			this.serviceInstaller1.DelayedAutoStart = true;
			this.serviceInstaller1.Description = "学云班牌职教消息推送服务";
			this.serviceInstaller1.ServiceName = "XueYunEcbMsgService_HighSchool";
			this.serviceInstaller1.StartType = ServiceStartMode.Automatic;
			base.Installers.AddRange(new Installer[]
			{
				this.serviceProcessInstaller1,
				this.serviceInstaller1
			});
		}

		// Token: 0x04000035 RID: 53
		private IContainer components = null;

		// Token: 0x04000036 RID: 54
		private ServiceProcessInstaller serviceProcessInstaller1;

		// Token: 0x04000037 RID: 55
		private ServiceInstaller serviceInstaller1;
	}
}
