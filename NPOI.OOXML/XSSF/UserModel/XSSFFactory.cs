using System;
using System.Reflection;
using NPOI.OpenXml4Net.OPC;
using NPOI.Util;

namespace NPOI.XSSF.UserModel
{
	// Token: 0x02000061 RID: 97
	public class XSSFFactory : POIXMLFactory
	{
		// Token: 0x06000602 RID: 1538 RVA: 0x0001784A File Offset: 0x00015A4A
		private XSSFFactory()
		{
		}

		// Token: 0x06000603 RID: 1539 RVA: 0x00017852 File Offset: 0x00015A52
		public static XSSFFactory GetInstance()
		{
			return XSSFFactory.inst;
		}

		// Token: 0x06000604 RID: 1540 RVA: 0x0001785C File Offset: 0x00015A5C
		public override POIXMLDocumentPart CreateDocumentPart(POIXMLDocumentPart parent, PackageRelationship rel, PackagePart part)
		{
			POIXMLRelation instance = XSSFRelation.GetInstance(rel.RelationshipType);
			if (instance == null || instance.RelationClass == null)
			{
				XSSFFactory.logger.Log(1, "using default POIXMLDocumentPart for " + rel.RelationshipType);
				return new POIXMLDocumentPart(part, rel);
			}
			POIXMLDocumentPart result;
			try
			{
				Type relationClass = instance.RelationClass;
				ConstructorInfo constructor = relationClass.GetConstructor(BindingFlags.Instance | BindingFlags.NonPublic, null, new Type[]
				{
					typeof(PackagePart),
					typeof(PackageRelationship)
				}, null);
				result = (POIXMLDocumentPart)constructor.Invoke(new object[]
				{
					part,
					rel
				});
			}
			catch (Exception ex)
			{
				throw new POIXMLException(ex);
			}
			return result;
		}

		// Token: 0x06000605 RID: 1541 RVA: 0x00017920 File Offset: 0x00015B20
		public override POIXMLDocumentPart CreateDocumentPart(POIXMLRelation descriptor)
		{
			POIXMLDocumentPart result;
			try
			{
				Type relationClass = descriptor.RelationClass;
				ConstructorInfo constructor = relationClass.GetConstructor(new Type[0]);
				result = (POIXMLDocumentPart)constructor.Invoke(new object[0]);
			}
			catch (Exception ex)
			{
				throw new POIXMLException(ex);
			}
			return result;
		}

		// Token: 0x0400015A RID: 346
		private static POILogger logger = POILogFactory.GetLogger(typeof(XSSFFactory));

		// Token: 0x0400015B RID: 347
		private static XSSFFactory inst = new XSSFFactory();
	}
}
