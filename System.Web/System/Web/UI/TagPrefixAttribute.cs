using System;
using System.Web.Util;

namespace System.Web.UI
{
	// Token: 0x02000308 RID: 776
	[AttributeUsage(AttributeTargets.Assembly, AllowMultiple = true)]
	public sealed class TagPrefixAttribute : Attribute
	{
		// Token: 0x060023D1 RID: 9169 RVA: 0x00074F77 File Offset: 0x00073177
		public TagPrefixAttribute(string namespaceName, string tagPrefix)
		{
			if (string.IsNullOrEmpty(namespaceName))
			{
				throw ExceptionUtil.ParameterNullOrEmpty("namespaceName");
			}
			if (string.IsNullOrEmpty(tagPrefix))
			{
				throw ExceptionUtil.ParameterNullOrEmpty("tagPrefix");
			}
			this.namespaceName = namespaceName;
			this.tagPrefix = tagPrefix;
		}

		// Token: 0x170009FE RID: 2558
		// (get) Token: 0x060023D2 RID: 9170 RVA: 0x00074FB3 File Offset: 0x000731B3
		public string NamespaceName
		{
			get
			{
				return this.namespaceName;
			}
		}

		// Token: 0x170009FF RID: 2559
		// (get) Token: 0x060023D3 RID: 9171 RVA: 0x00074FBB File Offset: 0x000731BB
		public string TagPrefix
		{
			get
			{
				return this.tagPrefix;
			}
		}

		// Token: 0x04001CD3 RID: 7379
		private string namespaceName;

		// Token: 0x04001CD4 RID: 7380
		private string tagPrefix;
	}
}
