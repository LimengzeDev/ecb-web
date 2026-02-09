using System;
using System.IO;

namespace log4net.Util.PatternStringConverters
{
	// Token: 0x02000101 RID: 257
	internal sealed class PropertyPatternConverter : PatternConverter
	{
		// Token: 0x060007A9 RID: 1961 RVA: 0x0001E6FC File Offset: 0x0001D6FC
		protected override void Convert(TextWriter writer, object state)
		{
			CompositeProperties compositeProperties = new CompositeProperties();
			PropertiesDictionary properties = LogicalThreadContext.Properties.GetProperties(false);
			if (properties != null)
			{
				compositeProperties.Add(properties);
			}
			PropertiesDictionary properties2 = ThreadContext.Properties.GetProperties(false);
			if (properties2 != null)
			{
				compositeProperties.Add(properties2);
			}
			compositeProperties.Add(GlobalContext.Properties.GetReadOnlyProperties());
			if (this.Option != null)
			{
				PatternConverter.WriteObject(writer, null, compositeProperties[this.Option]);
			}
			else
			{
				PatternConverter.WriteDictionary(writer, null, compositeProperties.Flatten());
			}
		}
	}
}
