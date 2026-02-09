using System;
using System.Configuration;
using System.Net.Mail;
using System.Threading;

namespace System.Net.Configuration
{
	// Token: 0x02000343 RID: 835
	internal sealed class SmtpSectionInternal
	{
		// Token: 0x06001DF0 RID: 7664 RVA: 0x0008CD64 File Offset: 0x0008AF64
		internal SmtpSectionInternal(SmtpSection section)
		{
			this.deliveryMethod = section.DeliveryMethod;
			this.deliveryFormat = section.DeliveryFormat;
			this.from = section.From;
			this.network = new SmtpNetworkElementInternal(section.Network);
			this.specifiedPickupDirectory = new SmtpSpecifiedPickupDirectoryElementInternal(section.SpecifiedPickupDirectory);
		}

		// Token: 0x170007AB RID: 1963
		// (get) Token: 0x06001DF1 RID: 7665 RVA: 0x0008CDBD File Offset: 0x0008AFBD
		internal SmtpDeliveryMethod DeliveryMethod
		{
			get
			{
				return this.deliveryMethod;
			}
		}

		// Token: 0x170007AC RID: 1964
		// (get) Token: 0x06001DF2 RID: 7666 RVA: 0x0008CDC5 File Offset: 0x0008AFC5
		internal SmtpDeliveryFormat DeliveryFormat
		{
			get
			{
				return this.deliveryFormat;
			}
		}

		// Token: 0x170007AD RID: 1965
		// (get) Token: 0x06001DF3 RID: 7667 RVA: 0x0008CDCD File Offset: 0x0008AFCD
		internal SmtpNetworkElementInternal Network
		{
			get
			{
				return this.network;
			}
		}

		// Token: 0x170007AE RID: 1966
		// (get) Token: 0x06001DF4 RID: 7668 RVA: 0x0008CDD5 File Offset: 0x0008AFD5
		internal string From
		{
			get
			{
				return this.from;
			}
		}

		// Token: 0x170007AF RID: 1967
		// (get) Token: 0x06001DF5 RID: 7669 RVA: 0x0008CDDD File Offset: 0x0008AFDD
		internal SmtpSpecifiedPickupDirectoryElementInternal SpecifiedPickupDirectory
		{
			get
			{
				return this.specifiedPickupDirectory;
			}
		}

		// Token: 0x170007B0 RID: 1968
		// (get) Token: 0x06001DF6 RID: 7670 RVA: 0x0008CDE5 File Offset: 0x0008AFE5
		internal static object ClassSyncObject
		{
			get
			{
				if (SmtpSectionInternal.classSyncObject == null)
				{
					Interlocked.CompareExchange(ref SmtpSectionInternal.classSyncObject, new object(), null);
				}
				return SmtpSectionInternal.classSyncObject;
			}
		}

		// Token: 0x06001DF7 RID: 7671 RVA: 0x0008CE04 File Offset: 0x0008B004
		internal static SmtpSectionInternal GetSection()
		{
			object obj = SmtpSectionInternal.ClassSyncObject;
			SmtpSectionInternal result;
			lock (obj)
			{
				SmtpSection smtpSection = PrivilegedConfigurationManager.GetSection(ConfigurationStrings.SmtpSectionPath) as SmtpSection;
				if (smtpSection == null)
				{
					result = null;
				}
				else
				{
					result = new SmtpSectionInternal(smtpSection);
				}
			}
			return result;
		}

		// Token: 0x04001C7D RID: 7293
		private SmtpDeliveryMethod deliveryMethod;

		// Token: 0x04001C7E RID: 7294
		private SmtpDeliveryFormat deliveryFormat;

		// Token: 0x04001C7F RID: 7295
		private string from;

		// Token: 0x04001C80 RID: 7296
		private SmtpNetworkElementInternal network;

		// Token: 0x04001C81 RID: 7297
		private SmtpSpecifiedPickupDirectoryElementInternal specifiedPickupDirectory;

		// Token: 0x04001C82 RID: 7298
		private static object classSyncObject;
	}
}
