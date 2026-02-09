using System;
using System.Configuration;

namespace System.Net.Configuration
{
	// Token: 0x02000346 RID: 838
	public sealed class SmtpSpecifiedPickupDirectoryElement : ConfigurationElement
	{
		// Token: 0x06001E12 RID: 7698 RVA: 0x0008D27D File Offset: 0x0008B47D
		public SmtpSpecifiedPickupDirectoryElement()
		{
			this.properties.Add(this.pickupDirectoryLocation);
		}

		// Token: 0x170007C0 RID: 1984
		// (get) Token: 0x06001E13 RID: 7699 RVA: 0x0008D2BD File Offset: 0x0008B4BD
		protected override ConfigurationPropertyCollection Properties
		{
			get
			{
				return this.properties;
			}
		}

		// Token: 0x170007C1 RID: 1985
		// (get) Token: 0x06001E14 RID: 7700 RVA: 0x0008D2C5 File Offset: 0x0008B4C5
		// (set) Token: 0x06001E15 RID: 7701 RVA: 0x0008D2D8 File Offset: 0x0008B4D8
		[ConfigurationProperty("pickupDirectoryLocation")]
		public string PickupDirectoryLocation
		{
			get
			{
				return (string)base[this.pickupDirectoryLocation];
			}
			set
			{
				base[this.pickupDirectoryLocation] = value;
			}
		}

		// Token: 0x04001C92 RID: 7314
		private ConfigurationPropertyCollection properties = new ConfigurationPropertyCollection();

		// Token: 0x04001C93 RID: 7315
		private readonly ConfigurationProperty pickupDirectoryLocation = new ConfigurationProperty("pickupDirectoryLocation", typeof(string), null, ConfigurationPropertyOptions.None);
	}
}
