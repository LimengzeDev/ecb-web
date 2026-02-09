using System;
using System.Collections;

namespace System.Diagnostics
{
	// Token: 0x020004FB RID: 1275
	public class ProcessModuleCollection : ReadOnlyCollectionBase
	{
		// Token: 0x06003054 RID: 12372 RVA: 0x000DAEE1 File Offset: 0x000D90E1
		protected ProcessModuleCollection()
		{
		}

		// Token: 0x06003055 RID: 12373 RVA: 0x000DAEE9 File Offset: 0x000D90E9
		public ProcessModuleCollection(ProcessModule[] processModules)
		{
			base.InnerList.AddRange(processModules);
		}

		// Token: 0x17000BC9 RID: 3017
		public ProcessModule this[int index]
		{
			get
			{
				return (ProcessModule)base.InnerList[index];
			}
		}

		// Token: 0x06003057 RID: 12375 RVA: 0x000DAF10 File Offset: 0x000D9110
		public int IndexOf(ProcessModule module)
		{
			return base.InnerList.IndexOf(module);
		}

		// Token: 0x06003058 RID: 12376 RVA: 0x000DAF1E File Offset: 0x000D911E
		public bool Contains(ProcessModule module)
		{
			return base.InnerList.Contains(module);
		}

		// Token: 0x06003059 RID: 12377 RVA: 0x000DAF2C File Offset: 0x000D912C
		public void CopyTo(ProcessModule[] array, int index)
		{
			base.InnerList.CopyTo(array, index);
		}
	}
}
