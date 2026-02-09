using System;
using System.Collections;

namespace System.Web.UI
{
	// Token: 0x02000304 RID: 772
	internal interface ITagNameToTypeMapper
	{
		// Token: 0x060023BD RID: 9149
		Type GetControlType(string tagName, IDictionary attribs);
	}
}
