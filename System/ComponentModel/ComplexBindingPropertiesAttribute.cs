using System;

namespace System.ComponentModel
{
	// Token: 0x02000527 RID: 1319
	[AttributeUsage(AttributeTargets.Class)]
	public sealed class ComplexBindingPropertiesAttribute : Attribute
	{
		// Token: 0x060031F0 RID: 12784 RVA: 0x000DFD59 File Offset: 0x000DDF59
		public ComplexBindingPropertiesAttribute()
		{
			this.dataSource = null;
			this.dataMember = null;
		}

		// Token: 0x060031F1 RID: 12785 RVA: 0x000DFD6F File Offset: 0x000DDF6F
		public ComplexBindingPropertiesAttribute(string dataSource)
		{
			this.dataSource = dataSource;
			this.dataMember = null;
		}

		// Token: 0x060031F2 RID: 12786 RVA: 0x000DFD85 File Offset: 0x000DDF85
		public ComplexBindingPropertiesAttribute(string dataSource, string dataMember)
		{
			this.dataSource = dataSource;
			this.dataMember = dataMember;
		}

		// Token: 0x17000C3C RID: 3132
		// (get) Token: 0x060031F3 RID: 12787 RVA: 0x000DFD9B File Offset: 0x000DDF9B
		public string DataSource
		{
			get
			{
				return this.dataSource;
			}
		}

		// Token: 0x17000C3D RID: 3133
		// (get) Token: 0x060031F4 RID: 12788 RVA: 0x000DFDA3 File Offset: 0x000DDFA3
		public string DataMember
		{
			get
			{
				return this.dataMember;
			}
		}

		// Token: 0x060031F5 RID: 12789 RVA: 0x000DFDAC File Offset: 0x000DDFAC
		public override bool Equals(object obj)
		{
			ComplexBindingPropertiesAttribute complexBindingPropertiesAttribute = obj as ComplexBindingPropertiesAttribute;
			return complexBindingPropertiesAttribute != null && complexBindingPropertiesAttribute.DataSource == this.dataSource && complexBindingPropertiesAttribute.DataMember == this.dataMember;
		}

		// Token: 0x060031F6 RID: 12790 RVA: 0x000DFDE9 File Offset: 0x000DDFE9
		public override int GetHashCode()
		{
			return base.GetHashCode();
		}

		// Token: 0x04002938 RID: 10552
		private readonly string dataSource;

		// Token: 0x04002939 RID: 10553
		private readonly string dataMember;

		// Token: 0x0400293A RID: 10554
		public static readonly ComplexBindingPropertiesAttribute Default = new ComplexBindingPropertiesAttribute();
	}
}
