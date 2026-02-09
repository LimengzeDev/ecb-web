using System;
using System.Configuration;
using System.Net.Sockets;

namespace System.Net.Configuration
{
	// Token: 0x02000348 RID: 840
	public sealed class SocketElement : ConfigurationElement
	{
		// Token: 0x06001E18 RID: 7704 RVA: 0x0008D304 File Offset: 0x0008B504
		public SocketElement()
		{
			this.properties.Add(this.alwaysUseCompletionPortsForAccept);
			this.properties.Add(this.alwaysUseCompletionPortsForConnect);
			this.properties.Add(this.ipProtectionLevel);
		}

		// Token: 0x06001E19 RID: 7705 RVA: 0x0008D3B8 File Offset: 0x0008B5B8
		protected override void PostDeserialize()
		{
			if (base.EvaluationContext.IsMachineLevel)
			{
				return;
			}
			try
			{
				ExceptionHelper.UnrestrictedSocketPermission.Demand();
			}
			catch (Exception inner)
			{
				throw new ConfigurationErrorsException(SR.GetString("net_config_element_permission", new object[]
				{
					"socket"
				}), inner);
			}
		}

		// Token: 0x170007C3 RID: 1987
		// (get) Token: 0x06001E1A RID: 7706 RVA: 0x0008D410 File Offset: 0x0008B610
		// (set) Token: 0x06001E1B RID: 7707 RVA: 0x0008D423 File Offset: 0x0008B623
		[ConfigurationProperty("alwaysUseCompletionPortsForAccept", DefaultValue = false)]
		public bool AlwaysUseCompletionPortsForAccept
		{
			get
			{
				return (bool)base[this.alwaysUseCompletionPortsForAccept];
			}
			set
			{
				base[this.alwaysUseCompletionPortsForAccept] = value;
			}
		}

		// Token: 0x170007C4 RID: 1988
		// (get) Token: 0x06001E1C RID: 7708 RVA: 0x0008D437 File Offset: 0x0008B637
		// (set) Token: 0x06001E1D RID: 7709 RVA: 0x0008D44A File Offset: 0x0008B64A
		[ConfigurationProperty("alwaysUseCompletionPortsForConnect", DefaultValue = false)]
		public bool AlwaysUseCompletionPortsForConnect
		{
			get
			{
				return (bool)base[this.alwaysUseCompletionPortsForConnect];
			}
			set
			{
				base[this.alwaysUseCompletionPortsForConnect] = value;
			}
		}

		// Token: 0x170007C5 RID: 1989
		// (get) Token: 0x06001E1E RID: 7710 RVA: 0x0008D45E File Offset: 0x0008B65E
		// (set) Token: 0x06001E1F RID: 7711 RVA: 0x0008D471 File Offset: 0x0008B671
		[ConfigurationProperty("ipProtectionLevel", DefaultValue = IPProtectionLevel.Unspecified)]
		public IPProtectionLevel IPProtectionLevel
		{
			get
			{
				return (IPProtectionLevel)base[this.ipProtectionLevel];
			}
			set
			{
				base[this.ipProtectionLevel] = value;
			}
		}

		// Token: 0x170007C6 RID: 1990
		// (get) Token: 0x06001E20 RID: 7712 RVA: 0x0008D485 File Offset: 0x0008B685
		protected override ConfigurationPropertyCollection Properties
		{
			get
			{
				return this.properties;
			}
		}

		// Token: 0x04001C95 RID: 7317
		private ConfigurationPropertyCollection properties = new ConfigurationPropertyCollection();

		// Token: 0x04001C96 RID: 7318
		private readonly ConfigurationProperty alwaysUseCompletionPortsForConnect = new ConfigurationProperty("alwaysUseCompletionPortsForConnect", typeof(bool), false, ConfigurationPropertyOptions.None);

		// Token: 0x04001C97 RID: 7319
		private readonly ConfigurationProperty alwaysUseCompletionPortsForAccept = new ConfigurationProperty("alwaysUseCompletionPortsForAccept", typeof(bool), false, ConfigurationPropertyOptions.None);

		// Token: 0x04001C98 RID: 7320
		private readonly ConfigurationProperty ipProtectionLevel = new ConfigurationProperty("ipProtectionLevel", typeof(IPProtectionLevel), IPProtectionLevel.Unspecified, ConfigurationPropertyOptions.None);
	}
}
