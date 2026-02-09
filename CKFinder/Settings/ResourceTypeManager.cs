using System;
using System.Collections;

namespace CKFinder.Settings
{
	// Token: 0x02000025 RID: 37
	public class ResourceTypeManager
	{
		// Token: 0x060000B6 RID: 182 RVA: 0x00007780 File Offset: 0x00006780
		public ResourceTypeManager()
		{
			this._ResourceTypesList = new ArrayList();
			this._ResourceTypes = new Hashtable();
		}

		// Token: 0x060000B7 RID: 183 RVA: 0x000077A4 File Offset: 0x000067A4
		public ResourceType Add(string name)
		{
			ResourceType resourceType = new ResourceType(name);
			this._ResourceTypesList.Add(resourceType);
			this._ResourceTypes.Add(name, resourceType);
			return resourceType;
		}

		// Token: 0x060000B8 RID: 184 RVA: 0x000077DC File Offset: 0x000067DC
		public ResourceType GetByName(string name)
		{
			return (ResourceType)this._ResourceTypes[name];
		}

		// Token: 0x060000B9 RID: 185 RVA: 0x00007800 File Offset: 0x00006800
		public ResourceType GetByIndex(int index)
		{
			return (ResourceType)this._ResourceTypesList[index];
		}

		// Token: 0x17000024 RID: 36
		// (get) Token: 0x060000BA RID: 186 RVA: 0x00007824 File Offset: 0x00006824
		public int Count
		{
			get
			{
				return this._ResourceTypesList.Count;
			}
		}

		// Token: 0x04000075 RID: 117
		private ArrayList _ResourceTypesList;

		// Token: 0x04000076 RID: 118
		private Hashtable _ResourceTypes;
	}
}
