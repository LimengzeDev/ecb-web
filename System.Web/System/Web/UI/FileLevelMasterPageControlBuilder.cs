using System;

namespace System.Web.UI
{
	// Token: 0x020002C3 RID: 707
	public class FileLevelMasterPageControlBuilder : FileLevelPageControlBuilder
	{
		// Token: 0x06001FF6 RID: 8182 RVA: 0x00065910 File Offset: 0x00063B10
		internal override void AddContentTemplate(object obj, string templateName, ITemplate template)
		{
			MasterPage masterPage = (MasterPage)obj;
			masterPage.AddContentTemplate(templateName, template);
		}
	}
}
