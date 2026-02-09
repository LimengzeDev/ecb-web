using System;
using System.Collections;

namespace FredCK.FCKeditorV2.FileBrowser
{
	// Token: 0x02000003 RID: 3
	public class TypeConfigList
	{
		// Token: 0x06000008 RID: 8 RVA: 0x000028ED File Offset: 0x000018ED
		public TypeConfigList(FileWorkerBase fileWorker)
		{
			this._FileWorker = fileWorker;
			this._Types = new Hashtable(4);
		}

		// Token: 0x17000002 RID: 2
		public TypeConfig this[string typeName]
		{
			get
			{
				if (!this._Types.Contains(typeName))
				{
					this._Types[typeName] = new TypeConfig(this._FileWorker);
				}
				return (TypeConfig)this._Types[typeName];
			}
		}

		// Token: 0x0400000A RID: 10
		private FileWorkerBase _FileWorker;

		// Token: 0x0400000B RID: 11
		private Hashtable _Types;
	}
}
