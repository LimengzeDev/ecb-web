using System;

namespace System.ComponentModel
{
	// Token: 0x020005AE RID: 1454
	[AttributeUsage(AttributeTargets.Class, AllowMultiple = true, Inherited = true)]
	[Serializable]
	public sealed class ToolboxItemFilterAttribute : Attribute
	{
		// Token: 0x06003623 RID: 13859 RVA: 0x000EBD27 File Offset: 0x000E9F27
		public ToolboxItemFilterAttribute(string filterString) : this(filterString, ToolboxItemFilterType.Allow)
		{
		}

		// Token: 0x06003624 RID: 13860 RVA: 0x000EBD31 File Offset: 0x000E9F31
		public ToolboxItemFilterAttribute(string filterString, ToolboxItemFilterType filterType)
		{
			if (filterString == null)
			{
				filterString = string.Empty;
			}
			this.filterString = filterString;
			this.filterType = filterType;
		}

		// Token: 0x17000D2C RID: 3372
		// (get) Token: 0x06003625 RID: 13861 RVA: 0x000EBD51 File Offset: 0x000E9F51
		public string FilterString
		{
			get
			{
				return this.filterString;
			}
		}

		// Token: 0x17000D2D RID: 3373
		// (get) Token: 0x06003626 RID: 13862 RVA: 0x000EBD59 File Offset: 0x000E9F59
		public ToolboxItemFilterType FilterType
		{
			get
			{
				return this.filterType;
			}
		}

		// Token: 0x17000D2E RID: 3374
		// (get) Token: 0x06003627 RID: 13863 RVA: 0x000EBD61 File Offset: 0x000E9F61
		public override object TypeId
		{
			get
			{
				if (this.typeId == null)
				{
					this.typeId = base.GetType().FullName + this.filterString;
				}
				return this.typeId;
			}
		}

		// Token: 0x06003628 RID: 13864 RVA: 0x000EBD90 File Offset: 0x000E9F90
		public override bool Equals(object obj)
		{
			if (obj == this)
			{
				return true;
			}
			ToolboxItemFilterAttribute toolboxItemFilterAttribute = obj as ToolboxItemFilterAttribute;
			return toolboxItemFilterAttribute != null && toolboxItemFilterAttribute.FilterType.Equals(this.FilterType) && toolboxItemFilterAttribute.FilterString.Equals(this.FilterString);
		}

		// Token: 0x06003629 RID: 13865 RVA: 0x000EBDE1 File Offset: 0x000E9FE1
		public override int GetHashCode()
		{
			return this.filterString.GetHashCode();
		}

		// Token: 0x0600362A RID: 13866 RVA: 0x000EBDF0 File Offset: 0x000E9FF0
		public override bool Match(object obj)
		{
			ToolboxItemFilterAttribute toolboxItemFilterAttribute = obj as ToolboxItemFilterAttribute;
			return toolboxItemFilterAttribute != null && toolboxItemFilterAttribute.FilterString.Equals(this.FilterString);
		}

		// Token: 0x0600362B RID: 13867 RVA: 0x000EBE1F File Offset: 0x000EA01F
		public override string ToString()
		{
			return this.filterString + "," + Enum.GetName(typeof(ToolboxItemFilterType), this.filterType);
		}

		// Token: 0x04002A79 RID: 10873
		private ToolboxItemFilterType filterType;

		// Token: 0x04002A7A RID: 10874
		private string filterString;

		// Token: 0x04002A7B RID: 10875
		private string typeId;
	}
}
