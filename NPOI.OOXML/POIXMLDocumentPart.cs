using System;
using System.Collections.Generic;
using System.IO;
using System.Xml;
using NPOI.OpenXml4Net.Exceptions;
using NPOI.OpenXml4Net.OPC;
using NPOI.OpenXml4Net.OPC.Internal;
using NPOI.OpenXml4Net.Util;
using NPOI.Util;

namespace NPOI
{
	// Token: 0x02000002 RID: 2
	public class POIXMLDocumentPart
	{
		// Token: 0x06000001 RID: 1 RVA: 0x000020D0 File Offset: 0x000002D0
		private int IncrementRelationCounter()
		{
			this.relationCounter++;
			return this.relationCounter;
		}

		// Token: 0x06000002 RID: 2 RVA: 0x000020E6 File Offset: 0x000002E6
		private int DecrementRelationCounter()
		{
			this.relationCounter--;
			return this.relationCounter;
		}

		// Token: 0x06000003 RID: 3 RVA: 0x000020FC File Offset: 0x000002FC
		private int GetRelationCounter()
		{
			return this.relationCounter;
		}

		// Token: 0x06000004 RID: 4 RVA: 0x00002104 File Offset: 0x00000304
		public POIXMLDocumentPart(OPCPackage pkg)
		{
			PackageRelationship relationship = pkg.GetRelationshipsByType("http://schemas.openxmlformats.org/officeDocument/2006/relationships/officeDocument").GetRelationship(0);
			if (relationship == null)
			{
				relationship = pkg.GetRelationshipsByType("http://purl.oclc.org/ooxml/officeDocument/relationships/officeDocument").GetRelationship(0);
				if (relationship != null)
				{
					throw new POIXMLException("Strict OOXML isn't currently supported, please see bug #57699");
				}
			}
			if (relationship == null)
			{
				throw new POIXMLException("OOXML file structure broken/invalid - no core document found!");
			}
			this.packagePart = pkg.GetPart(relationship);
			this.packageRel = relationship;
		}

		// Token: 0x06000005 RID: 5 RVA: 0x00002179 File Offset: 0x00000379
		public POIXMLDocumentPart()
		{
		}

		// Token: 0x06000006 RID: 6 RVA: 0x0000218C File Offset: 0x0000038C
		public POIXMLDocumentPart(PackagePart part, PackageRelationship rel)
		{
			this.packagePart = part;
			this.packageRel = rel;
		}

		// Token: 0x06000007 RID: 7 RVA: 0x000021AD File Offset: 0x000003AD
		public POIXMLDocumentPart(POIXMLDocumentPart parent, PackagePart part, PackageRelationship rel)
		{
			this.packagePart = part;
			this.packageRel = rel;
			this.parent = parent;
		}

		// Token: 0x06000008 RID: 8 RVA: 0x000021D8 File Offset: 0x000003D8
		protected void Rebase(OPCPackage pkg)
		{
			PackageRelationshipCollection relationshipsByType = this.packagePart.GetRelationshipsByType("http://schemas.openxmlformats.org/officeDocument/2006/relationships/officeDocument");
			if (relationshipsByType.Size != 1)
			{
				throw new InvalidOperationException("Tried to rebase using http://schemas.openxmlformats.org/officeDocument/2006/relationships/officeDocument but found " + relationshipsByType.Size + " parts of the right type");
			}
			this.packageRel = relationshipsByType.GetRelationship(0);
			this.packagePart = this.packagePart.GetRelatedPart(this.packageRel);
		}

		// Token: 0x17000001 RID: 1
		// (get) Token: 0x06000009 RID: 9 RVA: 0x00002243 File Offset: 0x00000443
		public static XmlNamespaceManager NamespaceManager
		{
			get
			{
				if (POIXMLDocumentPart.nsm == null)
				{
					POIXMLDocumentPart.nsm = POIXMLDocumentPart.CreateDefaultNSM();
				}
				return POIXMLDocumentPart.nsm;
			}
		}

		// Token: 0x0600000A RID: 10 RVA: 0x0000225C File Offset: 0x0000045C
		internal static XmlNamespaceManager CreateDefaultNSM()
		{
			NameTable nameTable = new NameTable();
			XmlNamespaceManager xmlNamespaceManager = new XmlNamespaceManager(nameTable);
			xmlNamespaceManager.AddNamespace(string.Empty, "http://schemas.openxmlformats.org/spreadsheetml/2006/main");
			xmlNamespaceManager.AddNamespace("d", "http://schemas.openxmlformats.org/spreadsheetml/2006/main");
			xmlNamespaceManager.AddNamespace("a", "http://schemas.openxmlformats.org/drawingml/2006/main");
			xmlNamespaceManager.AddNamespace("xdr", "http://schemas.openxmlformats.org/drawingml/2006/spreadsheetDrawing");
			xmlNamespaceManager.AddNamespace("r", "http://schemas.openxmlformats.org/officeDocument/2006/relationships");
			xmlNamespaceManager.AddNamespace("c", "http://schemas.openxmlformats.org/drawingml/2006/chart");
			xmlNamespaceManager.AddNamespace("vt", "http://schemas.openxmlformats.org/officeDocument/2006/docPropsVTypes");
			xmlNamespaceManager.AddNamespace("w", "http://schemas.openxmlformats.org/wordprocessingml/2006/main");
			xmlNamespaceManager.AddNamespace("wp", "http://schemas.openxmlformats.org/drawingml/2006/wordprocessingDrawing");
			xmlNamespaceManager.AddNamespace("m", "http://schemas.openxmlformats.org/officeDocument/2006/math");
			xmlNamespaceManager.AddNamespace("ve", "http://schemas.openxmlformats.org/markup-compatibility/2006");
			xmlNamespaceManager.AddNamespace("o", "urn:schemas-microsoft-com:office:office");
			xmlNamespaceManager.AddNamespace("v", "urn:schemas-microsoft-com:vml");
			xmlNamespaceManager.AddNamespace("wne", "http://schemas.microsoft.com/office/word/2006/wordml");
			xmlNamespaceManager.AddNamespace("xp", "http://schemas.openxmlformats.org/officeDocument/2006/relationships/extended-properties");
			xmlNamespaceManager.AddNamespace("ctp", "http://schemas.openxmlformats.org/officeDocument/2006/relationships/custom-properties");
			xmlNamespaceManager.AddNamespace("cp", PackagePropertiesPart.NAMESPACE_CP_URI);
			xmlNamespaceManager.AddNamespace("dc", PackagePropertiesPart.NAMESPACE_DC_URI);
			xmlNamespaceManager.AddNamespace("dcterms", PackagePropertiesPart.NAMESPACE_DCTERMS_URI);
			xmlNamespaceManager.AddNamespace("dcmitype", "http://purl.org/dc/dcmitype/");
			xmlNamespaceManager.AddNamespace("xsi", PackagePropertiesPart.NAMESPACE_XSI_URI);
			xmlNamespaceManager.AddNamespace("xsd", "http://www.w3.org/2001/XMLSchema");
			return xmlNamespaceManager;
		}

		// Token: 0x0600000B RID: 11 RVA: 0x000023D7 File Offset: 0x000005D7
		public PackagePart GetPackagePart()
		{
			return this.packagePart;
		}

		// Token: 0x0600000C RID: 12 RVA: 0x000023E0 File Offset: 0x000005E0
		public static XmlDocument ConvertStreamToXml(Stream xmlStream)
		{
			XmlDocument xmlDocument = new XmlDocument();
			XmlHelper.LoadXmlSafe(xmlDocument, xmlStream);
			return xmlDocument;
		}

		// Token: 0x0600000D RID: 13 RVA: 0x000023FB File Offset: 0x000005FB
		public PackageRelationship GetPackageRelationship()
		{
			return this.packageRel;
		}

		// Token: 0x0600000E RID: 14 RVA: 0x00002403 File Offset: 0x00000603
		public List<POIXMLDocumentPart> GetRelations()
		{
			return new List<POIXMLDocumentPart>(this.relations.Values);
		}

		// Token: 0x0600000F RID: 15 RVA: 0x00002415 File Offset: 0x00000615
		public POIXMLDocumentPart GetRelationById(string id)
		{
			if (string.IsNullOrEmpty(id))
			{
				return null;
			}
			return this.relations[id];
		}

		// Token: 0x06000010 RID: 16 RVA: 0x00002430 File Offset: 0x00000630
		public string GetRelationId(POIXMLDocumentPart part)
		{
			foreach (KeyValuePair<string, POIXMLDocumentPart> keyValuePair in this.relations)
			{
				if (keyValuePair.Value == part)
				{
					return keyValuePair.Key;
				}
			}
			return null;
		}

		// Token: 0x06000011 RID: 17 RVA: 0x00002494 File Offset: 0x00000694
		public void AddRelation(string id, POIXMLDocumentPart part)
		{
			this.relations[id] = part;
			part.IncrementRelationCounter();
		}

		// Token: 0x06000012 RID: 18 RVA: 0x000024AA File Offset: 0x000006AA
		protected internal void RemoveRelation(POIXMLDocumentPart part)
		{
			this.RemoveRelation(part, true);
		}

		// Token: 0x06000013 RID: 19 RVA: 0x000024B8 File Offset: 0x000006B8
		protected internal bool RemoveRelation(POIXMLDocumentPart part, bool RemoveUnusedParts)
		{
			string relationId = this.GetRelationId(part);
			if (relationId == null)
			{
				return false;
			}
			part.DecrementRelationCounter();
			this.GetPackagePart().RemoveRelationship(relationId);
			this.relations.Remove(relationId);
			if (RemoveUnusedParts && part.GetRelationCounter() == 0)
			{
				try
				{
					part.onDocumentRemove();
				}
				catch (IOException ex)
				{
					throw new POIXMLException(ex);
				}
				this.GetPackagePart().Package.RemovePart(part.GetPackagePart());
			}
			return true;
		}

		// Token: 0x06000014 RID: 20 RVA: 0x00002534 File Offset: 0x00000734
		public POIXMLDocumentPart GetParent()
		{
			return this.parent;
		}

		// Token: 0x06000015 RID: 21 RVA: 0x0000253C File Offset: 0x0000073C
		public override string ToString()
		{
			if (this.packagePart != null)
			{
				return this.packagePart.ToString();
			}
			return string.Empty;
		}

		// Token: 0x06000016 RID: 22 RVA: 0x00002557 File Offset: 0x00000757
		protected internal virtual void Commit()
		{
		}

		// Token: 0x06000017 RID: 23 RVA: 0x0000255C File Offset: 0x0000075C
		protected internal void OnSave(List<PackagePart> alreadySaved)
		{
			this.PrepareForCommit();
			this.Commit();
			alreadySaved.Add(this.GetPackagePart());
			foreach (POIXMLDocumentPart poixmldocumentPart in this.relations.Values)
			{
				if (!alreadySaved.Contains(poixmldocumentPart.GetPackagePart()))
				{
					poixmldocumentPart.OnSave(alreadySaved);
				}
			}
		}

		// Token: 0x06000018 RID: 24 RVA: 0x000025DC File Offset: 0x000007DC
		protected internal virtual void PrepareForCommit()
		{
			PackagePart packagePart = this.GetPackagePart();
			if (packagePart != null)
			{
				packagePart.Clear();
			}
		}

		// Token: 0x06000019 RID: 25 RVA: 0x000025F9 File Offset: 0x000007F9
		public POIXMLDocumentPart CreateRelationship(POIXMLRelation descriptor, POIXMLFactory factory)
		{
			return this.CreateRelationship(descriptor, factory, -1, false);
		}

		// Token: 0x0600001A RID: 26 RVA: 0x00002605 File Offset: 0x00000805
		public POIXMLDocumentPart CreateRelationship(POIXMLRelation descriptor, POIXMLFactory factory, int idx)
		{
			return this.CreateRelationship(descriptor, factory, idx, false);
		}

		// Token: 0x0600001B RID: 27 RVA: 0x00002614 File Offset: 0x00000814
		protected POIXMLDocumentPart CreateRelationship(POIXMLRelation descriptor, POIXMLFactory factory, int idx, bool noRelation)
		{
			POIXMLDocumentPart result;
			try
			{
				PackagePartName packagePartName = PackagingUriHelper.CreatePartName(descriptor.GetFileName(idx));
				PackageRelationship packageRelationship = null;
				PackagePart packagePart = this.packagePart.Package.CreatePart(packagePartName, descriptor.ContentType);
				if (!noRelation)
				{
					packageRelationship = this.packagePart.AddRelationship(packagePartName, TargetMode.Internal, descriptor.Relation);
				}
				POIXMLDocumentPart poixmldocumentPart = factory.CreateDocumentPart(descriptor);
				poixmldocumentPart.packageRel = packageRelationship;
				poixmldocumentPart.packagePart = packagePart;
				poixmldocumentPart.parent = this;
				if (!noRelation)
				{
					this.AddRelation(packageRelationship.Id, poixmldocumentPart);
				}
				result = poixmldocumentPart;
			}
			catch (PartAlreadyExistsException ex)
			{
				throw ex;
			}
			catch (Exception ex2)
			{
				throw new POIXMLException(ex2);
			}
			return result;
		}

		// Token: 0x0600001C RID: 28 RVA: 0x000026C0 File Offset: 0x000008C0
		protected void Read(POIXMLFactory factory, Dictionary<PackagePart, POIXMLDocumentPart> context)
		{
			try
			{
				PackageRelationshipCollection relationships = this.packagePart.Relationships;
				foreach (PackageRelationship packageRelationship in relationships)
				{
					if (packageRelationship.TargetMode == TargetMode.Internal)
					{
						Uri targetUri = packageRelationship.TargetUri;
						PackagePart packagePart;
						if (targetUri.OriginalString.IndexOf('#') >= 0)
						{
							packagePart = null;
						}
						else
						{
							PackagePartName partName = PackagingUriHelper.CreatePartName(targetUri);
							packagePart = this.packagePart.Package.GetPart(partName);
							if (packagePart == null)
							{
								POIXMLDocumentPart.logger.Log(7, "Skipped invalid entry " + packageRelationship.TargetUri);
								continue;
							}
						}
						if (packagePart == null || !context.ContainsKey(packagePart))
						{
							POIXMLDocumentPart poixmldocumentPart = factory.CreateDocumentPart(this, packageRelationship, packagePart);
							poixmldocumentPart.parent = this;
							this.AddRelation(packageRelationship.Id, poixmldocumentPart);
							if (packagePart != null)
							{
								context[packagePart] = poixmldocumentPart;
								if (packagePart.HasRelationships)
								{
									poixmldocumentPart.Read(factory, context);
								}
							}
						}
						else
						{
							this.AddRelation(packageRelationship.Id, context[packagePart]);
						}
					}
				}
			}
			catch (Exception ex)
			{
				if (ex.InnerException != null && ex.InnerException.InnerException != null)
				{
					POIXMLDocumentPart.logger.Log(1, ex.InnerException.InnerException);
				}
				throw;
			}
		}

		// Token: 0x0600001D RID: 29 RVA: 0x00002848 File Offset: 0x00000A48
		protected PackagePart GetTargetPart(PackageRelationship rel)
		{
			return this.GetPackagePart().GetRelatedPart(rel);
		}

		// Token: 0x0600001E RID: 30 RVA: 0x00002856 File Offset: 0x00000A56
		internal virtual void OnDocumentCreate()
		{
		}

		// Token: 0x0600001F RID: 31 RVA: 0x00002858 File Offset: 0x00000A58
		internal virtual void OnDocumentRead()
		{
		}

		// Token: 0x06000020 RID: 32 RVA: 0x0000285A File Offset: 0x00000A5A
		protected virtual void onDocumentRemove()
		{
		}

		// Token: 0x04000001 RID: 1
		private static POILogger logger = POILogFactory.GetLogger(typeof(POIXMLDocumentPart));

		// Token: 0x04000002 RID: 2
		private PackagePart packagePart;

		// Token: 0x04000003 RID: 3
		private PackageRelationship packageRel;

		// Token: 0x04000004 RID: 4
		private POIXMLDocumentPart parent;

		// Token: 0x04000005 RID: 5
		private Dictionary<string, POIXMLDocumentPart> relations = new Dictionary<string, POIXMLDocumentPart>();

		// Token: 0x04000006 RID: 6
		private int relationCounter;

		// Token: 0x04000007 RID: 7
		private static XmlNamespaceManager nsm = null;
	}
}
