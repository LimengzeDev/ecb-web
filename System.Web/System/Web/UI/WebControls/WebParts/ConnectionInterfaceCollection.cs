using System;
using System.Collections;

namespace System.Web.UI.WebControls.WebParts
{
	// Token: 0x02000530 RID: 1328
	public sealed class ConnectionInterfaceCollection : ReadOnlyCollectionBase
	{
		// Token: 0x0600436B RID: 17259 RVA: 0x000DCD7E File Offset: 0x000DAF7E
		public ConnectionInterfaceCollection()
		{
		}

		// Token: 0x0600436C RID: 17260 RVA: 0x000DE037 File Offset: 0x000DC237
		public ConnectionInterfaceCollection(ICollection connectionInterfaces)
		{
			this.Initialize(null, connectionInterfaces);
		}

		// Token: 0x0600436D RID: 17261 RVA: 0x000DE047 File Offset: 0x000DC247
		public ConnectionInterfaceCollection(ConnectionInterfaceCollection existingConnectionInterfaces, ICollection connectionInterfaces)
		{
			this.Initialize(existingConnectionInterfaces, connectionInterfaces);
		}

		// Token: 0x0600436E RID: 17262 RVA: 0x000DE058 File Offset: 0x000DC258
		private void Initialize(ConnectionInterfaceCollection existingConnectionInterfaces, ICollection connectionInterfaces)
		{
			if (existingConnectionInterfaces != null)
			{
				foreach (object obj in existingConnectionInterfaces)
				{
					Type value = (Type)obj;
					base.InnerList.Add(value);
				}
			}
			if (connectionInterfaces != null)
			{
				foreach (object obj2 in connectionInterfaces)
				{
					if (obj2 == null)
					{
						throw new ArgumentException(SR.GetString("Collection_CantAddNull"), "connectionInterfaces");
					}
					if (!(obj2 is Type))
					{
						throw new ArgumentException(SR.GetString("Collection_InvalidType", new object[]
						{
							"Type"
						}), "connectionInterfaces");
					}
					base.InnerList.Add(obj2);
				}
			}
		}

		// Token: 0x0600436F RID: 17263 RVA: 0x00043BD8 File Offset: 0x00041DD8
		public bool Contains(Type value)
		{
			return base.InnerList.Contains(value);
		}

		// Token: 0x06004370 RID: 17264 RVA: 0x00043BCA File Offset: 0x00041DCA
		public int IndexOf(Type value)
		{
			return base.InnerList.IndexOf(value);
		}

		// Token: 0x170013C1 RID: 5057
		public Type this[int index]
		{
			get
			{
				return (Type)base.InnerList[index];
			}
		}

		// Token: 0x06004372 RID: 17266 RVA: 0x000DCE32 File Offset: 0x000DB032
		public void CopyTo(Type[] array, int index)
		{
			base.InnerList.CopyTo(array, index);
		}

		// Token: 0x040025DB RID: 9691
		public static readonly ConnectionInterfaceCollection Empty = new ConnectionInterfaceCollection();
	}
}
