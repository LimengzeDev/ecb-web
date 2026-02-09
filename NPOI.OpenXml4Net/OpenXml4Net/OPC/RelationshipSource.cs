using System;

namespace NPOI.OpenXml4Net.OPC
{
	// Token: 0x02000012 RID: 18
	internal interface RelationshipSource
	{
		// Token: 0x06000049 RID: 73
		PackageRelationship AddRelationship(PackagePartName targetPartName, TargetMode targetMode, string relationshipType);

		// Token: 0x0600004A RID: 74
		PackageRelationship AddRelationship(PackagePartName targetPartName, TargetMode targetMode, string relationshipType, string id);

		// Token: 0x0600004B RID: 75
		PackageRelationship AddExternalRelationship(string target, string relationshipType);

		// Token: 0x0600004C RID: 76
		PackageRelationship AddExternalRelationship(string target, string relationshipType, string id);

		// Token: 0x0600004D RID: 77
		void ClearRelationships();

		// Token: 0x0600004E RID: 78
		void RemoveRelationship(string id);

		// Token: 0x17000004 RID: 4
		// (get) Token: 0x0600004F RID: 79
		PackageRelationshipCollection Relationships { get; }

		// Token: 0x06000050 RID: 80
		PackageRelationship GetRelationship(string id);

		// Token: 0x06000051 RID: 81
		PackageRelationshipCollection GetRelationshipsByType(string relationshipType);

		// Token: 0x17000005 RID: 5
		// (get) Token: 0x06000052 RID: 82
		bool HasRelationships { get; }

		// Token: 0x06000053 RID: 83
		bool IsRelationshipExists(PackageRelationship rel);
	}
}
