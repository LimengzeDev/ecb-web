using System;
using System.Collections;
using System.Collections.Specialized;
using System.Runtime.InteropServices;

namespace System.CodeDom
{
	// Token: 0x02000646 RID: 1606
	[ClassInterface(ClassInterfaceType.AutoDispatch)]
	[ComVisible(true)]
	[Serializable]
	public class CodeObject
	{
		// Token: 0x17000E09 RID: 3593
		// (get) Token: 0x06003A6F RID: 14959 RVA: 0x000F3636 File Offset: 0x000F1836
		public IDictionary UserData
		{
			get
			{
				if (this.userData == null)
				{
					this.userData = new ListDictionary();
				}
				return this.userData;
			}
		}

		// Token: 0x04002BE5 RID: 11237
		private IDictionary userData;
	}
}
