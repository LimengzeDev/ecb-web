using System;

namespace System.Web.UI
{
	// Token: 0x02000246 RID: 582
	internal abstract class TemplateControlDependencyParser : DependencyParser
	{
		// Token: 0x06001B02 RID: 6914 RVA: 0x00054D6B File Offset: 0x00052F6B
		internal override void ProcessMainDirectiveAttribute(string deviceName, string name, string value)
		{
			if (name == "masterpagefile")
			{
				value = value.Trim();
				if (value.Length > 0)
				{
					base.AddDependency(VirtualPath.Create(value));
					return;
				}
			}
			else
			{
				base.ProcessMainDirectiveAttribute(deviceName, name, value);
			}
		}
	}
}
