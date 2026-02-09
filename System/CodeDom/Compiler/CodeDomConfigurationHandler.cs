using System;
using System.Configuration;
using System.Xml;

namespace System.CodeDom.Compiler
{
	// Token: 0x0200066C RID: 1644
	internal class CodeDomConfigurationHandler : IConfigurationSectionHandler
	{
		// Token: 0x06003B90 RID: 15248 RVA: 0x000F5F48 File Offset: 0x000F4148
		internal CodeDomConfigurationHandler()
		{
		}

		// Token: 0x06003B91 RID: 15249 RVA: 0x000F5F50 File Offset: 0x000F4150
		public virtual object Create(object inheritedObject, object configContextObj, XmlNode node)
		{
			return CodeDomCompilationConfiguration.SectionHandler.CreateStatic(inheritedObject, node);
		}
	}
}
