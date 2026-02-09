using System;
using System.Collections;
using System.Collections.Specialized;

namespace System.Configuration
{
	// Token: 0x02000097 RID: 151
	internal class ReadOnlyNameValueCollection : NameValueCollection
	{
		// Token: 0x0600058F RID: 1423 RVA: 0x00022962 File Offset: 0x00020B62
		internal ReadOnlyNameValueCollection(IEqualityComparer equalityComparer) : base(equalityComparer)
		{
		}

		// Token: 0x06000590 RID: 1424 RVA: 0x0002296B File Offset: 0x00020B6B
		internal ReadOnlyNameValueCollection(ReadOnlyNameValueCollection value) : base(value)
		{
		}

		// Token: 0x06000591 RID: 1425 RVA: 0x00022974 File Offset: 0x00020B74
		internal void SetReadOnly()
		{
			base.IsReadOnly = true;
		}
	}
}
