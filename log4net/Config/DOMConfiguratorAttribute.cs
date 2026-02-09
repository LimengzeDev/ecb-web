using System;

namespace log4net.Config
{
	// Token: 0x0200004F RID: 79
	[AttributeUsage(AttributeTargets.Assembly)]
	[Obsolete("Use XmlConfiguratorAttribute instead of DOMConfiguratorAttribute")]
	[Serializable]
	public sealed class DOMConfiguratorAttribute : XmlConfiguratorAttribute
	{
	}
}
