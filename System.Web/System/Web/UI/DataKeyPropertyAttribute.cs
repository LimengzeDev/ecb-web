using System;

namespace System.Web.UI
{
	// Token: 0x02000274 RID: 628
	[AttributeUsage(AttributeTargets.Class)]
	public sealed class DataKeyPropertyAttribute : Attribute
	{
		// Token: 0x06001DDA RID: 7642 RVA: 0x00060A81 File Offset: 0x0005EC81
		public DataKeyPropertyAttribute(string name)
		{
			this._name = name;
		}

		// Token: 0x1700085F RID: 2143
		// (get) Token: 0x06001DDB RID: 7643 RVA: 0x00060A90 File Offset: 0x0005EC90
		public string Name
		{
			get
			{
				return this._name;
			}
		}

		// Token: 0x06001DDC RID: 7644 RVA: 0x00060A98 File Offset: 0x0005EC98
		public override bool Equals(object obj)
		{
			DataKeyPropertyAttribute dataKeyPropertyAttribute = obj as DataKeyPropertyAttribute;
			return dataKeyPropertyAttribute != null && string.Equals(this._name, dataKeyPropertyAttribute.Name, StringComparison.Ordinal);
		}

		// Token: 0x06001DDD RID: 7645 RVA: 0x00060AC3 File Offset: 0x0005ECC3
		public override int GetHashCode()
		{
			if (this.Name == null)
			{
				return 0;
			}
			return this.Name.GetHashCode();
		}

		// Token: 0x0400196B RID: 6507
		private readonly string _name;
	}
}
