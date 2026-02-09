using System;
using System.Collections;

namespace System.ComponentModel
{
	// Token: 0x02000562 RID: 1378
	[TypeConverter("System.Windows.Forms.Design.DataSourceConverter, System.Design, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a")]
	[Editor("System.Windows.Forms.Design.DataSourceListEditor, System.Design, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a", "System.Drawing.Design.UITypeEditor, System.Drawing, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a")]
	[MergableProperty(false)]
	public interface IListSource
	{
		// Token: 0x17000C99 RID: 3225
		// (get) Token: 0x06003396 RID: 13206
		bool ContainsListCollection { get; }

		// Token: 0x06003397 RID: 13207
		IList GetList();
	}
}
