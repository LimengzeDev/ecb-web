using System;
using System.Reflection;
using NPOI.OpenXml4Net.OPC;
using NPOI.Util;

namespace NPOI.XWPF.UserModel
{
	// Token: 0x020000BE RID: 190
	public class XWPFFactory : POIXMLFactory
	{
		// Token: 0x060009D0 RID: 2512 RVA: 0x00026000 File Offset: 0x00024200
		private XWPFFactory()
		{
		}

		// Token: 0x060009D1 RID: 2513 RVA: 0x00026008 File Offset: 0x00024208
		public static XWPFFactory GetInstance()
		{
			return XWPFFactory.inst;
		}

		// Token: 0x060009D2 RID: 2514 RVA: 0x00026010 File Offset: 0x00024210
		public override POIXMLDocumentPart CreateDocumentPart(POIXMLDocumentPart parent, PackageRelationship rel, PackagePart part)
		{
			POIXMLRelation instance = XWPFRelation.GetInstance(rel.RelationshipType);
			if (instance == null || instance.RelationClass == null)
			{
				XWPFFactory.logger.Log(1, "using default POIXMLDocumentPart for " + rel.RelationshipType);
				return new POIXMLDocumentPart(part, rel);
			}
			POIXMLDocumentPart result;
			try
			{
				Type relationClass = instance.RelationClass;
				try
				{
					ConstructorInfo constructor = relationClass.GetConstructor(new Type[]
					{
						typeof(POIXMLDocumentPart),
						typeof(PackagePart),
						typeof(PackageRelationship)
					});
					result = (constructor.Invoke(new object[]
					{
						parent,
						part,
						rel
					}) as POIXMLDocumentPart);
				}
				catch (Exception)
				{
					ConstructorInfo constructor2 = relationClass.GetConstructor(new Type[]
					{
						typeof(PackagePart),
						typeof(PackageRelationship)
					});
					result = (constructor2.Invoke(new object[]
					{
						part,
						rel
					}) as POIXMLDocumentPart);
				}
			}
			catch (Exception ex)
			{
				throw new POIXMLException(ex);
			}
			return result;
		}

		// Token: 0x060009D3 RID: 2515 RVA: 0x00026140 File Offset: 0x00024340
		public override POIXMLDocumentPart CreateDocumentPart(POIXMLRelation descriptor)
		{
			POIXMLDocumentPart result;
			try
			{
				Type relationClass = descriptor.RelationClass;
				ConstructorInfo constructor = relationClass.GetConstructor(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, Type.EmptyTypes, null);
				result = (constructor.Invoke(new object[0]) as POIXMLDocumentPart);
			}
			catch (Exception ex)
			{
				throw new POIXMLException(ex);
			}
			return result;
		}

		// Token: 0x04000389 RID: 905
		private static POILogger logger = POILogFactory.GetLogger(typeof(XWPFFactory));

		// Token: 0x0400038A RID: 906
		private static XWPFFactory inst = new XWPFFactory();
	}
}
