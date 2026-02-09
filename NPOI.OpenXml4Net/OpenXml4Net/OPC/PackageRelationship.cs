using System;
using System.Text;

namespace NPOI.OpenXml4Net.OPC
{
	// Token: 0x02000022 RID: 34
	public class PackageRelationship
	{
		// Token: 0x06000172 RID: 370 RVA: 0x00006FC0 File Offset: 0x000051C0
		public PackageRelationship(OPCPackage pkg, PackagePart sourcePart, Uri targetUri, TargetMode targetMode, string relationshipType, string id)
		{
			if (pkg == null)
			{
				throw new ArgumentException("pkg");
			}
			if (targetUri == null)
			{
				throw new ArgumentException("targetUri");
			}
			if (relationshipType == null)
			{
				throw new ArgumentException("relationshipType");
			}
			if (id == null)
			{
				throw new ArgumentException("id");
			}
			this.container = pkg;
			this.source = sourcePart;
			this.targetUri = targetUri;
			this.targetMode = new TargetMode?(targetMode);
			this.relationshipType = relationshipType;
			this.id = id;
		}

		// Token: 0x06000173 RID: 371 RVA: 0x00007048 File Offset: 0x00005248
		public override bool Equals(object obj)
		{
			if (!(obj is PackageRelationship))
			{
				return false;
			}
			PackageRelationship packageRelationship = (PackageRelationship)obj;
			return this.id == packageRelationship.id && this.relationshipType == packageRelationship.relationshipType && (packageRelationship.source == null || packageRelationship.source.Equals(this.source)) && this.targetMode == packageRelationship.targetMode && this.targetUri.Equals(packageRelationship.targetUri);
		}

		// Token: 0x06000174 RID: 372 RVA: 0x000070F0 File Offset: 0x000052F0
		public override int GetHashCode()
		{
			return this.id.GetHashCode() + this.relationshipType.GetHashCode() + this.source.GetHashCode() + this.targetMode.GetHashCode() + this.targetUri.GetHashCode();
		}

		// Token: 0x1700001D RID: 29
		// (get) Token: 0x06000175 RID: 373 RVA: 0x0000713E File Offset: 0x0000533E
		public static Uri ContainerPartRelationship
		{
			get
			{
				return PackageRelationship.containerRelationshipPart;
			}
		}

		// Token: 0x1700001E RID: 30
		// (get) Token: 0x06000176 RID: 374 RVA: 0x00007145 File Offset: 0x00005345
		public OPCPackage Package
		{
			get
			{
				return this.container;
			}
		}

		// Token: 0x1700001F RID: 31
		// (get) Token: 0x06000177 RID: 375 RVA: 0x0000714D File Offset: 0x0000534D
		public string Id
		{
			get
			{
				return this.id;
			}
		}

		// Token: 0x17000020 RID: 32
		// (get) Token: 0x06000178 RID: 376 RVA: 0x00007155 File Offset: 0x00005355
		public string RelationshipType
		{
			get
			{
				return this.relationshipType;
			}
		}

		// Token: 0x17000021 RID: 33
		// (get) Token: 0x06000179 RID: 377 RVA: 0x0000715D File Offset: 0x0000535D
		public PackagePart Source
		{
			get
			{
				return this.source;
			}
		}

		// Token: 0x17000022 RID: 34
		// (get) Token: 0x0600017A RID: 378 RVA: 0x00007165 File Offset: 0x00005365
		public Uri SourceUri
		{
			get
			{
				if (this.source == null)
				{
					return PackagingUriHelper.PACKAGE_ROOT_URI;
				}
				return this.source.PartName.URI;
			}
		}

		// Token: 0x17000023 RID: 35
		// (get) Token: 0x0600017B RID: 379 RVA: 0x00007185 File Offset: 0x00005385
		public TargetMode? TargetMode
		{
			get
			{
				return this.targetMode;
			}
		}

		// Token: 0x17000024 RID: 36
		// (get) Token: 0x0600017C RID: 380 RVA: 0x00007190 File Offset: 0x00005390
		public Uri TargetUri
		{
			get
			{
				if (this.targetMode == NPOI.OpenXml4Net.OPC.TargetMode.External)
				{
					return this.targetUri;
				}
				if (!this.targetUri.ToString().StartsWith("/"))
				{
					return PackagingUriHelper.ResolvePartUri(this.SourceUri, this.targetUri);
				}
				return this.targetUri;
			}
		}

		// Token: 0x0600017D RID: 381 RVA: 0x000071F0 File Offset: 0x000053F0
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append((this.id == null) ? "id=null" : ("id=" + this.id));
			stringBuilder.Append((this.container == null) ? " - container=null" : (" - container=" + this.container.ToString()));
			stringBuilder.Append((this.relationshipType == null) ? " - relationshipType=null" : (" - relationshipType=" + this.relationshipType.ToString()));
			stringBuilder.Append((this.source == null) ? " - source=null" : (" - source=" + this.SourceUri.OriginalString));
			stringBuilder.Append((this.targetUri == null) ? " - target=null" : (" - target=" + this.TargetUri.OriginalString));
			stringBuilder.Append((this.targetMode == null) ? ",targetMode=null" : (",targetMode=" + this.targetMode.ToString()));
			return stringBuilder.ToString();
		}

		// Token: 0x040000AC RID: 172
		private static Uri containerRelationshipPart = PackagingUriHelper.ParseUri("/_rels/.rels", UriKind.RelativeOrAbsolute);

		// Token: 0x040000AD RID: 173
		public static string ID_ATTRIBUTE_NAME = "Id";

		// Token: 0x040000AE RID: 174
		public static string RELATIONSHIPS_TAG_NAME = "Relationships";

		// Token: 0x040000AF RID: 175
		public static string RELATIONSHIP_TAG_NAME = "Relationship";

		// Token: 0x040000B0 RID: 176
		public static string TARGET_ATTRIBUTE_NAME = "Target";

		// Token: 0x040000B1 RID: 177
		public static string TARGET_MODE_ATTRIBUTE_NAME = "TargetMode";

		// Token: 0x040000B2 RID: 178
		public static string TYPE_ATTRIBUTE_NAME = "Type";

		// Token: 0x040000B3 RID: 179
		private string id;

		// Token: 0x040000B4 RID: 180
		private OPCPackage container;

		// Token: 0x040000B5 RID: 181
		private string relationshipType;

		// Token: 0x040000B6 RID: 182
		private PackagePart source;

		// Token: 0x040000B7 RID: 183
		private TargetMode? targetMode;

		// Token: 0x040000B8 RID: 184
		private Uri targetUri;
	}
}
