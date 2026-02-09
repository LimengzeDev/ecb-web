using System;
using System.IO;
using NPOI.OpenXml4Net.Exceptions;
using NPOI.OpenXml4Net.OPC.Internal;

namespace NPOI.OpenXml4Net.OPC
{
	// Token: 0x02000013 RID: 19
	public abstract class PackagePart : RelationshipSource, IComparable<PackagePart>
	{
		// Token: 0x06000054 RID: 84 RVA: 0x00003C96 File Offset: 0x00001E96
		protected PackagePart(OPCPackage pack, PackagePartName partName, ContentType contentType) : this(pack, partName, contentType, true)
		{
		}

		// Token: 0x06000055 RID: 85 RVA: 0x00003CA2 File Offset: 0x00001EA2
		protected PackagePart(OPCPackage pack, PackagePartName partName, ContentType contentType, bool loadRelationships)
		{
			this._partName = partName;
			this._contentType = contentType;
			this._container = (ZipPackage)pack;
			this._isRelationshipPart = this._partName.IsRelationshipPartURI();
			if (loadRelationships)
			{
				this.LoadRelationships();
			}
		}

		// Token: 0x06000056 RID: 86 RVA: 0x00003CDF File Offset: 0x00001EDF
		public PackagePart(OPCPackage pack, PackagePartName partName, string contentType) : this(pack, partName, new ContentType(contentType))
		{
		}

		// Token: 0x06000057 RID: 87 RVA: 0x00003CEF File Offset: 0x00001EEF
		public PackageRelationship AddExternalRelationship(string target, string relationshipType)
		{
			return this.AddExternalRelationship(target, relationshipType, null);
		}

		// Token: 0x06000058 RID: 88 RVA: 0x00003CFC File Offset: 0x00001EFC
		public PackageRelationship AddExternalRelationship(string target, string relationshipType, string id)
		{
			if (target == null)
			{
				throw new ArgumentException("target");
			}
			if (relationshipType == null)
			{
				throw new ArgumentException("relationshipType");
			}
			if (this._relationships == null)
			{
				this._relationships = new PackageRelationshipCollection();
			}
			Uri targetUri;
			try
			{
				targetUri = PackagingUriHelper.ParseUri(target, UriKind.RelativeOrAbsolute);
			}
			catch (UriFormatException arg)
			{
				throw new ArgumentException("Invalid target - " + arg);
			}
			return this._relationships.AddRelationship(targetUri, TargetMode.External, relationshipType, id);
		}

		// Token: 0x06000059 RID: 89 RVA: 0x00003D74 File Offset: 0x00001F74
		public PackageRelationship AddRelationship(PackagePartName targetPartName, TargetMode targetMode, string relationshipType)
		{
			return this.AddRelationship(targetPartName, targetMode, relationshipType, null);
		}

		// Token: 0x0600005A RID: 90 RVA: 0x00003D80 File Offset: 0x00001F80
		public PackageRelationship AddRelationship(PackagePartName targetPartName, TargetMode targetMode, string relationshipType, string id)
		{
			this._container.ThrowExceptionIfReadOnly();
			if (targetPartName == null)
			{
				throw new ArgumentException("targetPartName");
			}
			if (relationshipType == null)
			{
				throw new ArgumentException("relationshipType");
			}
			if (this.IsRelationshipPart || targetPartName.IsRelationshipPartURI())
			{
				throw new InvalidOperationException("Rule M1.25: The Relationships part shall not have relationships to any other part.");
			}
			if (this._relationships == null)
			{
				this._relationships = new PackageRelationshipCollection();
			}
			return this._relationships.AddRelationship(targetPartName.URI, targetMode, relationshipType, id);
		}

		// Token: 0x0600005B RID: 91 RVA: 0x00003DF7 File Offset: 0x00001FF7
		public PackageRelationship AddRelationship(Uri targetURI, TargetMode targetMode, string relationshipType)
		{
			return this.AddRelationship(targetURI, targetMode, relationshipType, null);
		}

		// Token: 0x0600005C RID: 92 RVA: 0x00003E04 File Offset: 0x00002004
		public PackageRelationship AddRelationship(Uri targetURI, TargetMode targetMode, string relationshipType, string id)
		{
			this._container.ThrowExceptionIfReadOnly();
			if (targetURI == null)
			{
				throw new ArgumentException("targetPartName");
			}
			if (relationshipType == null)
			{
				throw new ArgumentException("relationshipType");
			}
			if (this.IsRelationshipPart || PackagingUriHelper.IsRelationshipPartURI(targetURI))
			{
				throw new InvalidOperationException("Rule M1.25: The Relationships part shall not have relationships to any other part.");
			}
			if (this._relationships == null)
			{
				this._relationships = new PackageRelationshipCollection();
			}
			return this._relationships.AddRelationship(targetURI, targetMode, relationshipType, id);
		}

		// Token: 0x0600005D RID: 93 RVA: 0x00003E7C File Offset: 0x0000207C
		public void ClearRelationships()
		{
			if (this._relationships != null)
			{
				this._relationships.Clear();
			}
		}

		// Token: 0x0600005E RID: 94 RVA: 0x00003E91 File Offset: 0x00002091
		public void RemoveRelationship(string id)
		{
			this._container.ThrowExceptionIfReadOnly();
			if (this._relationships != null)
			{
				this._relationships.RemoveRelationship(id);
			}
		}

		// Token: 0x17000006 RID: 6
		// (get) Token: 0x0600005F RID: 95 RVA: 0x00003EB2 File Offset: 0x000020B2
		public PackageRelationshipCollection Relationships
		{
			get
			{
				return this.GetRelationshipsCore(null);
			}
		}

		// Token: 0x06000060 RID: 96 RVA: 0x00003EBB File Offset: 0x000020BB
		public PackageRelationship GetRelationship(string id)
		{
			return this._relationships.GetRelationshipByID(id);
		}

		// Token: 0x06000061 RID: 97 RVA: 0x00003EC9 File Offset: 0x000020C9
		public PackageRelationshipCollection GetRelationshipsByType(string relationshipType)
		{
			this._container.ThrowExceptionIfWriteOnly();
			return this.GetRelationshipsCore(relationshipType);
		}

		// Token: 0x06000062 RID: 98 RVA: 0x00003EDD File Offset: 0x000020DD
		private PackageRelationshipCollection GetRelationshipsCore(string filter)
		{
			this._container.ThrowExceptionIfWriteOnly();
			if (this._relationships == null)
			{
				this.ThrowExceptionIfRelationship();
				this._relationships = new PackageRelationshipCollection(this);
			}
			return new PackageRelationshipCollection(this._relationships, filter);
		}

		// Token: 0x17000007 RID: 7
		// (get) Token: 0x06000063 RID: 99 RVA: 0x00003F10 File Offset: 0x00002110
		public bool HasRelationships
		{
			get
			{
				return !this.IsRelationshipPart && this._relationships != null && this._relationships.Size > 0;
			}
		}

		// Token: 0x06000064 RID: 100 RVA: 0x00003F34 File Offset: 0x00002134
		public bool IsRelationshipExists(PackageRelationship rel)
		{
			try
			{
				foreach (PackageRelationship packageRelationship in this.Relationships)
				{
					if (packageRelationship == rel)
					{
						return true;
					}
				}
			}
			catch (InvalidFormatException)
			{
			}
			return false;
		}

		// Token: 0x06000065 RID: 101 RVA: 0x00003F98 File Offset: 0x00002198
		public PackagePart GetRelatedPart(PackageRelationship rel)
		{
			if (!this.IsRelationshipExists(rel))
			{
				throw new ArgumentException(string.Concat(new object[]
				{
					"Relationship ",
					rel,
					" doesn't start with this part ",
					this._partName
				}));
			}
			Uri uri = rel.TargetUri;
			if (uri.OriginalString.IndexOf('#') >= 0)
			{
				string text = uri.ToString();
				try
				{
					uri = PackagingUriHelper.ParseUri(text.Substring(0, text.IndexOf('#')), UriKind.Absolute);
				}
				catch (UriFormatException)
				{
					throw new InvalidFormatException("Invalid target URI: " + text);
				}
			}
			PackagePartName partName = PackagingUriHelper.CreatePartName(uri);
			PackagePart part = this._container.GetPart(partName);
			if (part == null)
			{
				throw new ArgumentException("No part found for relationship " + rel);
			}
			return part;
		}

		// Token: 0x06000066 RID: 102 RVA: 0x00004068 File Offset: 0x00002268
		public Stream GetStream(FileMode mode)
		{
			return this.GetStream(mode, FileAccess.Write);
		}

		// Token: 0x06000067 RID: 103 RVA: 0x00004072 File Offset: 0x00002272
		public Stream GetStream(FileMode mode, FileAccess access)
		{
			if (mode == FileMode.Create && access == FileAccess.Write)
			{
				return this.GetOutputStream();
			}
			return this.GetInputStream();
		}

		// Token: 0x06000068 RID: 104 RVA: 0x0000408C File Offset: 0x0000228C
		public Stream GetInputStream()
		{
			Stream inputStreamImpl = this.GetInputStreamImpl();
			if (inputStreamImpl == null)
			{
				throw new IOException("Can't obtain the input stream from " + this._partName.Name);
			}
			return inputStreamImpl;
		}

		// Token: 0x06000069 RID: 105 RVA: 0x000040C0 File Offset: 0x000022C0
		public Stream GetOutputStream()
		{
			Stream outputStreamImpl;
			if (this is ZipPackagePart)
			{
				this._container.RemovePart(this._partName);
				PackagePart packagePart = this._container.CreatePart(this._partName, this._contentType.ToString(), false);
				if (packagePart == null)
				{
					throw new InvalidOperationException("Can't create a temporary part !");
				}
				packagePart._relationships = this._relationships;
				outputStreamImpl = packagePart.GetOutputStreamImpl();
			}
			else
			{
				outputStreamImpl = this.GetOutputStreamImpl();
			}
			return outputStreamImpl;
		}

		// Token: 0x0600006A RID: 106 RVA: 0x0000412F File Offset: 0x0000232F
		private void ThrowExceptionIfRelationship()
		{
			if (this.IsRelationshipPart)
			{
				throw new InvalidOperationException("Can do this operation on a relationship part !");
			}
		}

		// Token: 0x0600006B RID: 107 RVA: 0x00004144 File Offset: 0x00002344
		private void LoadRelationships()
		{
			if (this._relationships == null && !this.IsRelationshipPart)
			{
				this.ThrowExceptionIfRelationship();
				this._relationships = new PackageRelationshipCollection(this);
			}
		}

		// Token: 0x17000008 RID: 8
		// (get) Token: 0x0600006C RID: 108 RVA: 0x00004168 File Offset: 0x00002368
		public PackagePartName PartName
		{
			get
			{
				return this._partName;
			}
		}

		// Token: 0x17000009 RID: 9
		// (get) Token: 0x0600006D RID: 109 RVA: 0x00004170 File Offset: 0x00002370
		// (set) Token: 0x0600006E RID: 110 RVA: 0x0000417D File Offset: 0x0000237D
		public string ContentType
		{
			get
			{
				return this._contentType.ToString();
			}
			set
			{
				if (this._container == null)
				{
					this._contentType = new ContentType(value);
					return;
				}
				throw new InvalidOperationException("You can't change the content type of a part.");
			}
		}

		// Token: 0x1700000A RID: 10
		// (get) Token: 0x0600006F RID: 111 RVA: 0x0000419E File Offset: 0x0000239E
		public ContentType ContentTypeDetails
		{
			get
			{
				return this._contentType;
			}
		}

		// Token: 0x1700000B RID: 11
		// (get) Token: 0x06000070 RID: 112 RVA: 0x000041A6 File Offset: 0x000023A6
		public OPCPackage Package
		{
			get
			{
				return this._container;
			}
		}

		// Token: 0x1700000C RID: 12
		// (get) Token: 0x06000071 RID: 113 RVA: 0x000041AE File Offset: 0x000023AE
		public bool IsRelationshipPart
		{
			get
			{
				return this._isRelationshipPart;
			}
		}

		// Token: 0x1700000D RID: 13
		// (get) Token: 0x06000072 RID: 114 RVA: 0x000041B6 File Offset: 0x000023B6
		// (set) Token: 0x06000073 RID: 115 RVA: 0x000041BE File Offset: 0x000023BE
		public bool IsDeleted
		{
			get
			{
				return this._isDeleted;
			}
			set
			{
				this._isDeleted = value;
			}
		}

		// Token: 0x1700000E RID: 14
		// (get) Token: 0x06000074 RID: 116 RVA: 0x000041C7 File Offset: 0x000023C7
		public virtual long Size
		{
			get
			{
				return -1L;
			}
		}

		// Token: 0x06000075 RID: 117 RVA: 0x000041CC File Offset: 0x000023CC
		public override string ToString()
		{
			return string.Concat(new object[]
			{
				"Name: ",
				this._partName,
				" - Content Type: ",
				this._contentType.ToString()
			});
		}

		// Token: 0x06000076 RID: 118 RVA: 0x0000420D File Offset: 0x0000240D
		public int CompareTo(PackagePart other)
		{
			if (other == null)
			{
				return -1;
			}
			return PackagePartName.Compare(this._partName, other._partName);
		}

		// Token: 0x06000077 RID: 119
		protected abstract Stream GetInputStreamImpl();

		// Token: 0x06000078 RID: 120
		protected abstract Stream GetOutputStreamImpl();

		// Token: 0x06000079 RID: 121
		public abstract bool Save(Stream zos);

		// Token: 0x0600007A RID: 122
		public abstract bool Load(Stream ios);

		// Token: 0x0600007B RID: 123
		public abstract void Close();

		// Token: 0x0600007C RID: 124
		public abstract void Flush();

		// Token: 0x0600007D RID: 125 RVA: 0x00004225 File Offset: 0x00002425
		public virtual void Clear()
		{
		}

		// Token: 0x0400004E RID: 78
		internal OPCPackage _container;

		// Token: 0x0400004F RID: 79
		protected PackagePartName _partName;

		// Token: 0x04000050 RID: 80
		internal ContentType _contentType;

		// Token: 0x04000051 RID: 81
		private bool _isRelationshipPart;

		// Token: 0x04000052 RID: 82
		private bool _isDeleted;

		// Token: 0x04000053 RID: 83
		private PackageRelationshipCollection _relationships;
	}
}
