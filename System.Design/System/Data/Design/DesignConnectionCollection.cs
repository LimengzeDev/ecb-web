using System;
using System.Collections;

namespace System.Data.Design
{
	// Token: 0x02000239 RID: 569
	internal class DesignConnectionCollection : DataSourceCollectionBase, IDesignConnectionCollection, INamedObjectCollection, ICollection, IEnumerable
	{
		// Token: 0x06001569 RID: 5481 RVA: 0x00077CAF File Offset: 0x00075EAF
		internal DesignConnectionCollection(DataSourceComponent collectionHost) : base(collectionHost)
		{
		}

		// Token: 0x170004C2 RID: 1218
		// (get) Token: 0x0600156A RID: 5482 RVA: 0x00078A1C File Offset: 0x00076C1C
		protected override Type ItemType
		{
			get
			{
				return typeof(IDesignConnection);
			}
		}

		// Token: 0x170004C3 RID: 1219
		// (get) Token: 0x0600156B RID: 5483 RVA: 0x00077CB8 File Offset: 0x00075EB8
		protected override INameService NameService
		{
			get
			{
				return SimpleNameService.DefaultInstance;
			}
		}

		// Token: 0x0600156C RID: 5484 RVA: 0x00078A28 File Offset: 0x00076C28
		public IDesignConnection Get(string name)
		{
			return (IDesignConnection)NamedObjectUtil.Find(this, name);
		}

		// Token: 0x0600156D RID: 5485 RVA: 0x00078A38 File Offset: 0x00076C38
		protected override void OnSet(int index, object oldValue, object newValue)
		{
			base.OnSet(index, oldValue, newValue);
			base.ValidateType(newValue);
			IDesignConnection designConnection = (IDesignConnection)oldValue;
			IDesignConnection designConnection2 = (IDesignConnection)newValue;
			if (!StringUtil.EqualValue(designConnection.Name, designConnection2.Name))
			{
				this.ValidateUniqueName(designConnection2, designConnection2.Name);
			}
		}

		// Token: 0x0600156E RID: 5486 RVA: 0x00078A84 File Offset: 0x00076C84
		public void Set(IDesignConnection connection)
		{
			INamedObject namedObject = NamedObjectUtil.Find(this, connection.Name);
			if (namedObject != null)
			{
				base.List.Remove(namedObject);
			}
			base.List.Add(connection);
		}

		// Token: 0x0600156F RID: 5487 RVA: 0x00057A25 File Offset: 0x00055C25
		public bool Contains(IDesignConnection connection)
		{
			return base.List.Contains(connection);
		}

		// Token: 0x06001570 RID: 5488 RVA: 0x00057989 File Offset: 0x00055B89
		public int Add(IDesignConnection connection)
		{
			return base.List.Add(connection);
		}

		// Token: 0x06001571 RID: 5489 RVA: 0x00057A33 File Offset: 0x00055C33
		public void Remove(IDesignConnection connection)
		{
			base.List.Remove(connection);
		}
	}
}
