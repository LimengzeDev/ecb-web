using System;
using System.Runtime.Remoting.Messaging;
using System.Security;

namespace log4net.Util
{
	// Token: 0x020000EB RID: 235
	public sealed class LogicalThreadContextProperties : ContextPropertiesBase
	{
		// Token: 0x0600071A RID: 1818 RVA: 0x0001C546 File Offset: 0x0001B546
		internal LogicalThreadContextProperties()
		{
		}

		// Token: 0x1700017D RID: 381
		public override object this[string key]
		{
			get
			{
				PropertiesDictionary properties = this.GetProperties(false);
				object result;
				if (properties != null)
				{
					result = properties[key];
				}
				else
				{
					result = null;
				}
				return result;
			}
			set
			{
				this.GetProperties(true)[key] = value;
			}
		}

		// Token: 0x0600071D RID: 1821 RVA: 0x0001C598 File Offset: 0x0001B598
		public void Remove(string key)
		{
			PropertiesDictionary properties = this.GetProperties(false);
			if (properties != null)
			{
				properties.Remove(key);
			}
		}

		// Token: 0x0600071E RID: 1822 RVA: 0x0001C5C0 File Offset: 0x0001B5C0
		public void Clear()
		{
			PropertiesDictionary properties = this.GetProperties(false);
			if (properties != null)
			{
				properties.Clear();
			}
		}

		// Token: 0x0600071F RID: 1823 RVA: 0x0001C5E8 File Offset: 0x0001B5E8
		internal PropertiesDictionary GetProperties(bool create)
		{
			if (!this.m_disabled)
			{
				try
				{
					PropertiesDictionary propertiesDictionary = LogicalThreadContextProperties.GetCallContextData();
					if (propertiesDictionary == null && create)
					{
						propertiesDictionary = new PropertiesDictionary();
						LogicalThreadContextProperties.SetCallContextData(propertiesDictionary);
					}
					return propertiesDictionary;
				}
				catch (SecurityException exception)
				{
					this.m_disabled = true;
					LogLog.Warn(LogicalThreadContextProperties.declaringType, "SecurityException while accessing CallContext. Disabling LogicalThreadContextProperties", exception);
				}
			}
			PropertiesDictionary result;
			if (create)
			{
				result = new PropertiesDictionary();
			}
			else
			{
				result = null;
			}
			return result;
		}

		// Token: 0x06000720 RID: 1824 RVA: 0x0001C670 File Offset: 0x0001B670
		[SecuritySafeCritical]
		private static PropertiesDictionary GetCallContextData()
		{
			return CallContext.LogicalGetData("log4net.Util.LogicalThreadContextProperties") as PropertiesDictionary;
		}

		// Token: 0x06000721 RID: 1825 RVA: 0x0001C691 File Offset: 0x0001B691
		[SecuritySafeCritical]
		private static void SetCallContextData(PropertiesDictionary properties)
		{
			CallContext.LogicalSetData("log4net.Util.LogicalThreadContextProperties", properties);
		}

		// Token: 0x040002A8 RID: 680
		private const string c_SlotName = "log4net.Util.LogicalThreadContextProperties";

		// Token: 0x040002A9 RID: 681
		private bool m_disabled = false;

		// Token: 0x040002AA RID: 682
		private static readonly Type declaringType = typeof(LogicalThreadContextProperties);
	}
}
