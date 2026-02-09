using System;
using System.Collections;
using System.Collections.Generic;
using System.Xml;
using System.Xml.XPath;
using NPOI.OpenXml4Net.Exceptions;
using NPOI.Util;

namespace NPOI.OpenXml4Net.OPC
{
	// Token: 0x02000023 RID: 35
	public class PackageRelationshipCollection : IEnumerator<PackageRelationship>, IDisposable, IEnumerator
	{
		// Token: 0x0600017F RID: 383 RVA: 0x00007371 File Offset: 0x00005571
		public PackageRelationshipCollection()
		{
			this.relationshipsByID = new SortedList<string, PackageRelationship>();
			this.relationshipsByType = new SortedList<string, PackageRelationship>(new PackageRelationshipCollection.DuplicateComparer());
		}

		// Token: 0x06000180 RID: 384 RVA: 0x0000739C File Offset: 0x0000559C
		public PackageRelationshipCollection(PackageRelationshipCollection coll, string filter) : this()
		{
			foreach (PackageRelationship packageRelationship in coll.relationshipsByID.Values)
			{
				if (filter == null || packageRelationship.RelationshipType.Equals(filter))
				{
					this.AddRelationship(packageRelationship);
				}
			}
		}

		// Token: 0x06000181 RID: 385 RVA: 0x00007408 File Offset: 0x00005608
		public PackageRelationshipCollection(OPCPackage container) : this(container, null)
		{
		}

		// Token: 0x06000182 RID: 386 RVA: 0x00007412 File Offset: 0x00005612
		public PackageRelationshipCollection(PackagePart part) : this(part._container, part)
		{
		}

		// Token: 0x06000183 RID: 387 RVA: 0x00007424 File Offset: 0x00005624
		public PackageRelationshipCollection(OPCPackage container, PackagePart part) : this()
		{
			if (container == null)
			{
				throw new ArgumentException("container");
			}
			if (part != null && part.IsRelationshipPart)
			{
				throw new ArgumentException("part");
			}
			this.container = container;
			this.sourcePart = part;
			this.partName = PackageRelationshipCollection.GetRelationshipPartName(part);
			if (container.GetPackageAccess() != PackageAccess.WRITE && container.ContainPart(this.partName))
			{
				this.relationshipPart = container.GetPart(this.partName);
				this.ParseRelationshipsPart(this.relationshipPart);
			}
		}

		// Token: 0x06000184 RID: 388 RVA: 0x000074AC File Offset: 0x000056AC
		private static PackagePartName GetRelationshipPartName(PackagePart part)
		{
			PackagePartName package_ROOT_PART_NAME;
			if (part == null)
			{
				package_ROOT_PART_NAME = PackagingUriHelper.PACKAGE_ROOT_PART_NAME;
			}
			else
			{
				package_ROOT_PART_NAME = part.PartName;
			}
			return PackagingUriHelper.GetRelationshipPartName(package_ROOT_PART_NAME);
		}

		// Token: 0x06000185 RID: 389 RVA: 0x000074D1 File Offset: 0x000056D1
		public void AddRelationship(PackageRelationship relPart)
		{
			this.relationshipsByID.Add(relPart.Id, relPart);
			this.relationshipsByType.Add(relPart.RelationshipType, relPart);
		}

		// Token: 0x06000186 RID: 390 RVA: 0x000074F8 File Offset: 0x000056F8
		public PackageRelationship AddRelationship(Uri targetUri, TargetMode targetMode, string relationshipType, string id)
		{
			if (id == null)
			{
				if (this.nextRelationshipId == -1)
				{
					this.nextRelationshipId = this.Size + 1;
				}
				do
				{
					id = "rId" + this.nextRelationshipId++;
				}
				while (this.relationshipsByID.ContainsKey(id));
			}
			PackageRelationship packageRelationship = new PackageRelationship(this.container, this.sourcePart, targetUri, targetMode, relationshipType, id);
			this.relationshipsByID.Add(packageRelationship.Id, packageRelationship);
			this.relationshipsByType.Add(packageRelationship.RelationshipType, packageRelationship);
			return packageRelationship;
		}

		// Token: 0x06000187 RID: 391 RVA: 0x00007590 File Offset: 0x00005790
		public void RemoveRelationship(string id)
		{
			if (this.relationshipsByID != null && this.relationshipsByType != null)
			{
				PackageRelationship packageRelationship = this.relationshipsByID[id];
				if (packageRelationship != null)
				{
					this.relationshipsByID.Remove(packageRelationship.Id);
					for (int i = 0; i < this.relationshipsByType.Count; i++)
					{
						if (this.relationshipsByType.Values[i] == packageRelationship)
						{
							this.relationshipsByType.RemoveAt(i);
						}
					}
				}
			}
		}

		// Token: 0x06000188 RID: 392 RVA: 0x00007605 File Offset: 0x00005805
		public void RemoveRelationship(PackageRelationship rel)
		{
			if (rel == null)
			{
				throw new ArgumentException("rel");
			}
			this.relationshipsByID.Values.Remove(rel);
			this.relationshipsByType.Values.Remove(rel);
		}

		// Token: 0x06000189 RID: 393 RVA: 0x0000763C File Offset: 0x0000583C
		public PackageRelationship GetRelationship(int index)
		{
			if (index < 0 || index > this.relationshipsByID.Values.Count)
			{
				throw new ArgumentException("index");
			}
			PackageRelationship result = null;
			int num = 0;
			foreach (PackageRelationship result2 in this.relationshipsByID.Values)
			{
				if (index == num++)
				{
					return result2;
				}
			}
			return result;
		}

		// Token: 0x0600018A RID: 394 RVA: 0x000076C4 File Offset: 0x000058C4
		public PackageRelationship GetRelationshipByID(string id)
		{
			if (!this.relationshipsByID.ContainsKey(id))
			{
				return null;
			}
			return this.relationshipsByID[id];
		}

		// Token: 0x17000025 RID: 37
		// (get) Token: 0x0600018B RID: 395 RVA: 0x000076E2 File Offset: 0x000058E2
		public int Size
		{
			get
			{
				return this.relationshipsByID.Values.Count;
			}
		}

		// Token: 0x0600018C RID: 396 RVA: 0x000076F4 File Offset: 0x000058F4
		private void ParseRelationshipsPart(PackagePart relPart)
		{
			try
			{
				PackageRelationshipCollection.logger.Log(1, "Parsing relationship: " + relPart.PartName);
				XPathDocument xpathDocument = DocumentHelper.ReadDocument(relPart.GetInputStream());
				bool flag = false;
				XPathNavigator xpathNavigator = xpathDocument.CreateNavigator();
				XmlNamespaceManager xmlNamespaceManager = new XmlNamespaceManager(xpathNavigator.NameTable);
				xmlNamespaceManager.AddNamespace("x", "http://schemas.openxmlformats.org/package/2006/relationships");
				XPathNodeIterator xpathNodeIterator = xpathNavigator.Select("//x:" + PackageRelationship.RELATIONSHIP_TAG_NAME, xmlNamespaceManager);
				while (xpathNodeIterator.MoveNext())
				{
					XPathNavigator xpathNavigator2 = xpathNodeIterator.Current;
					string attribute = xpathNavigator2.GetAttribute(PackageRelationship.ID_ATTRIBUTE_NAME, xpathNavigator.NamespaceURI);
					string attribute2 = xpathNodeIterator.Current.GetAttribute(PackageRelationship.TYPE_ATTRIBUTE_NAME, xpathNavigator.NamespaceURI);
					if (attribute2.Equals("http://schemas.openxmlformats.org/package/2006/relationships/metadata/core-properties"))
					{
						if (flag)
						{
							throw new InvalidFormatException("OPC Compliance error [M4.1]: there is more than one core properties relationship in the package !");
						}
						flag = true;
					}
					string attribute3 = xpathNodeIterator.Current.GetAttribute(PackageRelationship.TARGET_MODE_ATTRIBUTE_NAME, xpathNavigator.NamespaceURI);
					TargetMode targetMode = TargetMode.Internal;
					if (attribute3 != string.Empty)
					{
						targetMode = (attribute3.ToLower().Equals("internal") ? TargetMode.Internal : TargetMode.External);
					}
					Uri targetUri = PackagingUriHelper.ToUri("http://invalid.uri");
					string attribute4 = xpathNodeIterator.Current.GetAttribute(PackageRelationship.TARGET_ATTRIBUTE_NAME, xpathNavigator.NamespaceURI);
					try
					{
						targetUri = PackagingUriHelper.ToUri(attribute4);
					}
					catch (UriFormatException exception)
					{
						PackageRelationshipCollection.logger.Log(7, "Cannot convert " + attribute4 + " in a valid relationship URI-> dummy-URI used", exception);
					}
					this.AddRelationship(targetUri, targetMode, attribute2, attribute);
				}
			}
			catch (Exception ex)
			{
				PackageRelationshipCollection.logger.Log(7, ex);
				throw new InvalidFormatException(ex.Message);
			}
		}

		// Token: 0x0600018D RID: 397 RVA: 0x000078C0 File Offset: 0x00005AC0
		public PackageRelationshipCollection GetRelationships(string typeFilter)
		{
			return new PackageRelationshipCollection(this, typeFilter);
		}

		// Token: 0x0600018E RID: 398 RVA: 0x000078D6 File Offset: 0x00005AD6
		public IEnumerator<PackageRelationship> GetEnumerator()
		{
			return this.relationshipsByID.Values.GetEnumerator();
		}

		// Token: 0x0600018F RID: 399 RVA: 0x000078E8 File Offset: 0x00005AE8
		public IEnumerator<PackageRelationship> Iterator(string typeFilter)
		{
			List<PackageRelationship> list = new List<PackageRelationship>();
			foreach (PackageRelationship packageRelationship in this.relationshipsByID.Values)
			{
				if (packageRelationship.RelationshipType.Equals(typeFilter))
				{
					list.Add(packageRelationship);
				}
			}
			return list.GetEnumerator();
		}

		// Token: 0x06000190 RID: 400 RVA: 0x0000795C File Offset: 0x00005B5C
		public void Clear()
		{
			this.relationshipsByID.Clear();
			this.relationshipsByType.Clear();
		}

		// Token: 0x06000191 RID: 401 RVA: 0x00007974 File Offset: 0x00005B74
		public override string ToString()
		{
			string text;
			if (this.relationshipsByID == null)
			{
				text = "relationshipsByID=null";
			}
			else
			{
				text = this.relationshipsByID.Count + " relationship(s) = [";
			}
			if (this.relationshipPart != null && this.relationshipPart.PartName != null)
			{
				text = text + "," + this.relationshipPart.PartName;
			}
			else
			{
				text += ",relationshipPart=null";
			}
			if (this.sourcePart != null && this.sourcePart.PartName != null)
			{
				text = text + "," + this.sourcePart.PartName;
			}
			else
			{
				text += ",sourcePart=null";
			}
			if (this.partName != null)
			{
				text = text + "," + this.partName;
			}
			else
			{
				text += ",uri=null)";
			}
			return text + "]";
		}

		// Token: 0x17000026 RID: 38
		// (get) Token: 0x06000192 RID: 402 RVA: 0x00007A53 File Offset: 0x00005C53
		PackageRelationship IEnumerator<PackageRelationship>.Current
		{
			get
			{
				throw new NotImplementedException();
			}
		}

		// Token: 0x06000193 RID: 403 RVA: 0x00007A5A File Offset: 0x00005C5A
		void IDisposable.Dispose()
		{
		}

		// Token: 0x17000027 RID: 39
		// (get) Token: 0x06000194 RID: 404 RVA: 0x00007A5C File Offset: 0x00005C5C
		object IEnumerator.Current
		{
			get
			{
				throw new NotImplementedException();
			}
		}

		// Token: 0x06000195 RID: 405 RVA: 0x00007A63 File Offset: 0x00005C63
		bool IEnumerator.MoveNext()
		{
			throw new NotImplementedException();
		}

		// Token: 0x06000196 RID: 406 RVA: 0x00007A6A File Offset: 0x00005C6A
		void IEnumerator.Reset()
		{
			this.Clear();
		}

		// Token: 0x040000B9 RID: 185
		private static POILogger logger = POILogFactory.GetLogger(typeof(PackageRelationshipCollection));

		// Token: 0x040000BA RID: 186
		private SortedList<string, PackageRelationship> relationshipsByID;

		// Token: 0x040000BB RID: 187
		private SortedList<string, PackageRelationship> relationshipsByType;

		// Token: 0x040000BC RID: 188
		private PackagePart relationshipPart;

		// Token: 0x040000BD RID: 189
		private PackagePart sourcePart;

		// Token: 0x040000BE RID: 190
		private PackagePartName partName;

		// Token: 0x040000BF RID: 191
		private OPCPackage container;

		// Token: 0x040000C0 RID: 192
		private int nextRelationshipId = -1;

		// Token: 0x02000024 RID: 36
		private class DuplicateComparer : IComparer<string>
		{
			// Token: 0x06000198 RID: 408 RVA: 0x00007A88 File Offset: 0x00005C88
			public int Compare(string x, string y)
			{
				if (x.CompareTo(y) < 0)
				{
					return -1;
				}
				return 1;
			}
		}
	}
}
