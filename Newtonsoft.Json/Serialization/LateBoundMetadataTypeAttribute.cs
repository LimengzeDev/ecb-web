using System;
using System.Reflection;
using Newtonsoft.Json.Utilities;

namespace Newtonsoft.Json.Serialization
{
	// Token: 0x020000AB RID: 171
	internal class LateBoundMetadataTypeAttribute : IMetadataTypeAttribute
	{
		// Token: 0x060008B2 RID: 2226 RVA: 0x0001FE1F File Offset: 0x0001E01F
		public LateBoundMetadataTypeAttribute(object attribute)
		{
			this._attribute = attribute;
		}

		// Token: 0x170001D2 RID: 466
		// (get) Token: 0x060008B3 RID: 2227 RVA: 0x0001FE2E File Offset: 0x0001E02E
		public Type MetadataClassType
		{
			get
			{
				if (LateBoundMetadataTypeAttribute._metadataClassTypeProperty == null)
				{
					LateBoundMetadataTypeAttribute._metadataClassTypeProperty = this._attribute.GetType().GetProperty("MetadataClassType");
				}
				return (Type)ReflectionUtils.GetMemberValue(LateBoundMetadataTypeAttribute._metadataClassTypeProperty, this._attribute);
			}
		}

		// Token: 0x040002CD RID: 717
		private static PropertyInfo _metadataClassTypeProperty;

		// Token: 0x040002CE RID: 718
		private readonly object _attribute;
	}
}
