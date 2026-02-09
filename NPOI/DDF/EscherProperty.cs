using System;
using System.Text;

namespace NPOI.DDF
{
	// Token: 0x0200011C RID: 284
	public abstract class EscherProperty
	{
		// Token: 0x0600074E RID: 1870 RVA: 0x00019D95 File Offset: 0x00017F95
		public EscherProperty(short id)
		{
			this.id = id;
		}

		// Token: 0x0600074F RID: 1871 RVA: 0x00019DA4 File Offset: 0x00017FA4
		public EscherProperty(short propertyNumber, bool isComplex, bool isBlipId)
		{
			this.id = propertyNumber + (isComplex ? short.MinValue : 0) + (isBlipId ? 16384 : 0);
		}

		// Token: 0x1700020E RID: 526
		// (get) Token: 0x06000750 RID: 1872 RVA: 0x00019DCC File Offset: 0x00017FCC
		public virtual short Id
		{
			get
			{
				return this.id;
			}
		}

		// Token: 0x1700020F RID: 527
		// (get) Token: 0x06000751 RID: 1873 RVA: 0x00019DD4 File Offset: 0x00017FD4
		public virtual short PropertyNumber
		{
			get
			{
				return this.id & 16383;
			}
		}

		// Token: 0x17000210 RID: 528
		// (get) Token: 0x06000752 RID: 1874 RVA: 0x00019DE3 File Offset: 0x00017FE3
		public virtual bool IsComplex
		{
			get
			{
				return (this.id & short.MinValue) != 0;
			}
		}

		// Token: 0x17000211 RID: 529
		// (get) Token: 0x06000753 RID: 1875 RVA: 0x00019DF7 File Offset: 0x00017FF7
		public virtual bool IsBlipId
		{
			get
			{
				return (this.id & 16384) != 0;
			}
		}

		// Token: 0x17000212 RID: 530
		// (get) Token: 0x06000754 RID: 1876 RVA: 0x00019E0B File Offset: 0x0001800B
		public virtual string Name
		{
			get
			{
				return EscherProperties.GetPropertyName(this.PropertyNumber);
			}
		}

		// Token: 0x17000213 RID: 531
		// (get) Token: 0x06000755 RID: 1877 RVA: 0x00019E18 File Offset: 0x00018018
		public virtual int PropertySize
		{
			get
			{
				return 6;
			}
		}

		// Token: 0x06000756 RID: 1878 RVA: 0x00019E1C File Offset: 0x0001801C
		public virtual string ToXml(string tab)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(tab).Append("<").Append(base.GetType().Name).Append(" id=\"").Append(this.Id).Append("\" name=\"").Append(this.Name).Append("\" blipId=\"").Append(this.IsBlipId).Append("\"/>\n");
			return stringBuilder.ToString();
		}

		// Token: 0x06000757 RID: 1879
		public abstract int SerializeSimplePart(byte[] data, int pos);

		// Token: 0x06000758 RID: 1880
		public abstract int SerializeComplexPart(byte[] data, int pos);

		// Token: 0x040004C8 RID: 1224
		protected short id;
	}
}
