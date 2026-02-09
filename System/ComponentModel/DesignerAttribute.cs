using System;
using System.ComponentModel.Design;
using System.Globalization;

namespace System.ComponentModel
{
	// Token: 0x0200053F RID: 1343
	[AttributeUsage(AttributeTargets.Class | AttributeTargets.Interface, AllowMultiple = true, Inherited = true)]
	public sealed class DesignerAttribute : Attribute
	{
		// Token: 0x0600329E RID: 12958 RVA: 0x000E1C08 File Offset: 0x000DFE08
		public DesignerAttribute(string designerTypeName)
		{
			string text = designerTypeName.ToUpper(CultureInfo.InvariantCulture);
			this.designerTypeName = designerTypeName;
			this.designerBaseTypeName = typeof(IDesigner).FullName;
		}

		// Token: 0x0600329F RID: 12959 RVA: 0x000E1C43 File Offset: 0x000DFE43
		public DesignerAttribute(Type designerType)
		{
			this.designerTypeName = designerType.AssemblyQualifiedName;
			this.designerBaseTypeName = typeof(IDesigner).FullName;
		}

		// Token: 0x060032A0 RID: 12960 RVA: 0x000E1C6C File Offset: 0x000DFE6C
		public DesignerAttribute(string designerTypeName, string designerBaseTypeName)
		{
			string text = designerTypeName.ToUpper(CultureInfo.InvariantCulture);
			this.designerTypeName = designerTypeName;
			this.designerBaseTypeName = designerBaseTypeName;
		}

		// Token: 0x060032A1 RID: 12961 RVA: 0x000E1C9C File Offset: 0x000DFE9C
		public DesignerAttribute(string designerTypeName, Type designerBaseType)
		{
			string text = designerTypeName.ToUpper(CultureInfo.InvariantCulture);
			this.designerTypeName = designerTypeName;
			this.designerBaseTypeName = designerBaseType.AssemblyQualifiedName;
		}

		// Token: 0x060032A2 RID: 12962 RVA: 0x000E1CCE File Offset: 0x000DFECE
		public DesignerAttribute(Type designerType, Type designerBaseType)
		{
			this.designerTypeName = designerType.AssemblyQualifiedName;
			this.designerBaseTypeName = designerBaseType.AssemblyQualifiedName;
		}

		// Token: 0x17000C5C RID: 3164
		// (get) Token: 0x060032A3 RID: 12963 RVA: 0x000E1CEE File Offset: 0x000DFEEE
		public string DesignerBaseTypeName
		{
			get
			{
				return this.designerBaseTypeName;
			}
		}

		// Token: 0x17000C5D RID: 3165
		// (get) Token: 0x060032A4 RID: 12964 RVA: 0x000E1CF6 File Offset: 0x000DFEF6
		public string DesignerTypeName
		{
			get
			{
				return this.designerTypeName;
			}
		}

		// Token: 0x17000C5E RID: 3166
		// (get) Token: 0x060032A5 RID: 12965 RVA: 0x000E1D00 File Offset: 0x000DFF00
		public override object TypeId
		{
			get
			{
				if (this.typeId == null)
				{
					string text = this.designerBaseTypeName;
					int num = text.IndexOf(',');
					if (num != -1)
					{
						text = text.Substring(0, num);
					}
					this.typeId = base.GetType().FullName + text;
				}
				return this.typeId;
			}
		}

		// Token: 0x060032A6 RID: 12966 RVA: 0x000E1D50 File Offset: 0x000DFF50
		public override bool Equals(object obj)
		{
			if (obj == this)
			{
				return true;
			}
			DesignerAttribute designerAttribute = obj as DesignerAttribute;
			return designerAttribute != null && designerAttribute.designerBaseTypeName == this.designerBaseTypeName && designerAttribute.designerTypeName == this.designerTypeName;
		}

		// Token: 0x060032A7 RID: 12967 RVA: 0x000E1D93 File Offset: 0x000DFF93
		public override int GetHashCode()
		{
			return this.designerTypeName.GetHashCode() ^ this.designerBaseTypeName.GetHashCode();
		}

		// Token: 0x04002965 RID: 10597
		private readonly string designerTypeName;

		// Token: 0x04002966 RID: 10598
		private readonly string designerBaseTypeName;

		// Token: 0x04002967 RID: 10599
		private string typeId;
	}
}
