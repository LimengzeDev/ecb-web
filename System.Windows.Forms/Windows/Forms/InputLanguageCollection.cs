using System;
using System.Collections;

namespace System.Windows.Forms
{
	// Token: 0x0200028F RID: 655
	public class InputLanguageCollection : ReadOnlyCollectionBase
	{
		// Token: 0x060026D5 RID: 9941 RVA: 0x000B7889 File Offset: 0x000B5A89
		internal InputLanguageCollection(InputLanguage[] value)
		{
			base.InnerList.AddRange(value);
		}

		// Token: 0x17000967 RID: 2407
		public InputLanguage this[int index]
		{
			get
			{
				return (InputLanguage)base.InnerList[index];
			}
		}

		// Token: 0x060026D7 RID: 9943 RVA: 0x000B78B0 File Offset: 0x000B5AB0
		public bool Contains(InputLanguage value)
		{
			return base.InnerList.Contains(value);
		}

		// Token: 0x060026D8 RID: 9944 RVA: 0x000B78BE File Offset: 0x000B5ABE
		public void CopyTo(InputLanguage[] array, int index)
		{
			base.InnerList.CopyTo(array, index);
		}

		// Token: 0x060026D9 RID: 9945 RVA: 0x000B78CD File Offset: 0x000B5ACD
		public int IndexOf(InputLanguage value)
		{
			return base.InnerList.IndexOf(value);
		}
	}
}
