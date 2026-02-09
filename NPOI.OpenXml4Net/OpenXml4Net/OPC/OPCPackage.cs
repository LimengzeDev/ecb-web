using System;
using System.Collections.Generic;
using System.IO;
using System.Text.RegularExpressions;
using NPOI.OpenXml4Net.Exceptions;
using NPOI.OpenXml4Net.OPC.Internal;
using NPOI.OpenXml4Net.OPC.Internal.Marshallers;
using NPOI.OpenXml4Net.OPC.Internal.Unmarshallers;
using NPOI.Util;

namespace NPOI.OpenXml4Net.OPC
{
	// Token: 0x0200001D RID: 29
	public abstract class OPCPackage : RelationshipSource
	{
		// Token: 0x06000113 RID: 275 RVA: 0x000053A9 File Offset: 0x000035A9
		public OPCPackage(PackageAccess access)
		{
			if (base.GetType() != typeof(ZipPackage))
			{
				throw new ArgumentException("PackageBase may not be subclassed");
			}
			this.Init();
			this.packageAccess = access;
		}

		// Token: 0x06000114 RID: 276 RVA: 0x000053E0 File Offset: 0x000035E0
		private void Init()
		{
			this.partMarshallers = new SortedList<ContentType, PartMarshaller>(5);
			this.partUnmarshallers = new SortedList<ContentType, PartUnmarshaller>(2);
			try
			{
				this.partUnmarshallers.Add(new ContentType(ContentTypes.CORE_PROPERTIES_PART), new PackagePropertiesUnmarshaller());
				this.defaultPartMarshaller = new DefaultMarshaller();
				this.partMarshallers.Add(new ContentType(ContentTypes.CORE_PROPERTIES_PART), new ZipPackagePropertiesMarshaller());
			}
			catch (InvalidFormatException)
			{
				throw new OpenXml4NetException("Package.init() : this exception should never happen, if you read this message please send a mail to the developers team.");
			}
		}

		// Token: 0x06000115 RID: 277 RVA: 0x00005464 File Offset: 0x00003664
		public static OPCPackage Open(string path)
		{
			return OPCPackage.Open(path, OPCPackage.defaultPackageAccess);
		}

		// Token: 0x06000116 RID: 278 RVA: 0x00005471 File Offset: 0x00003671
		public static OPCPackage Open(FileInfo file)
		{
			return OPCPackage.Open(file, OPCPackage.defaultPackageAccess);
		}

		// Token: 0x06000117 RID: 279 RVA: 0x00005480 File Offset: 0x00003680
		public static OPCPackage Open(string path, PackageAccess access)
		{
			if (path == null || "".Equals(path.Trim()))
			{
				throw new ArgumentException("'path' must be given");
			}
			if (new DirectoryInfo(path).Exists)
			{
				throw new ArgumentException("path must not be a directory");
			}
			OPCPackage opcpackage = new ZipPackage(path, access);
			if (opcpackage.partList == null && access != PackageAccess.WRITE)
			{
				opcpackage.GetParts();
			}
			opcpackage.originalPackagePath = new DirectoryInfo(path).FullName;
			return opcpackage;
		}

		// Token: 0x06000118 RID: 280 RVA: 0x000054F4 File Offset: 0x000036F4
		public static OPCPackage Open(FileInfo file, PackageAccess access)
		{
			if (file == null)
			{
				throw new ArgumentException("'file' must be given");
			}
			if (new DirectoryInfo(file.FullName).Exists)
			{
				throw new ArgumentException("file must not be a directory");
			}
			OPCPackage opcpackage = new ZipPackage(file, access);
			if (opcpackage.partList == null && access != PackageAccess.WRITE)
			{
				opcpackage.GetParts();
			}
			opcpackage.originalPackagePath = file.FullName;
			return opcpackage;
		}

		// Token: 0x06000119 RID: 281 RVA: 0x00005554 File Offset: 0x00003754
		public static OPCPackage Open(Stream in1)
		{
			OPCPackage opcpackage = new ZipPackage(in1, PackageAccess.READ_WRITE);
			if (opcpackage.partList == null)
			{
				opcpackage.GetParts();
			}
			return opcpackage;
		}

		// Token: 0x0600011A RID: 282 RVA: 0x0000557C File Offset: 0x0000377C
		public static OPCPackage OpenOrCreate(string path)
		{
			OPCPackage result;
			if (File.Exists(path))
			{
				result = OPCPackage.Open(path);
			}
			else
			{
				result = OPCPackage.Create(path);
			}
			return result;
		}

		// Token: 0x0600011B RID: 283 RVA: 0x000055A4 File Offset: 0x000037A4
		public static OPCPackage Create(string path)
		{
			if (new DirectoryInfo(path).Exists)
			{
				throw new ArgumentException("file");
			}
			if (File.Exists(path))
			{
				throw new InvalidOperationException("This package (or file) already exists : use the open() method or delete the file.");
			}
			OPCPackage opcpackage = new ZipPackage();
			opcpackage.originalPackagePath = new FileInfo(path).Name;
			OPCPackage.ConfigurePackage(opcpackage);
			return opcpackage;
		}

		// Token: 0x0600011C RID: 284 RVA: 0x000055FC File Offset: 0x000037FC
		public static OPCPackage Create(Stream output)
		{
			OPCPackage opcpackage = new ZipPackage();
			opcpackage.originalPackagePath = null;
			opcpackage.output = output;
			OPCPackage.ConfigurePackage(opcpackage);
			return opcpackage;
		}

		// Token: 0x0600011D RID: 285 RVA: 0x00005628 File Offset: 0x00003828
		private static void ConfigurePackage(OPCPackage pkg)
		{
			try
			{
				pkg.contentTypeManager = new ZipContentTypeManager(null, pkg);
				pkg.contentTypeManager.AddContentType(PackagingUriHelper.CreatePartName(PackagingUriHelper.PACKAGE_RELATIONSHIPS_ROOT_URI), ContentTypes.RELATIONSHIPS_PART);
				pkg.contentTypeManager.AddContentType(PackagingUriHelper.CreatePartName("/default.xml"), ContentTypes.PLAIN_OLD_XML);
				pkg.packageProperties = new PackagePropertiesPart(pkg, PackagingUriHelper.CORE_PROPERTIES_PART_NAME);
				pkg.packageProperties.SetCreatorProperty("Generated by OpenXml4Net");
				pkg.packageProperties.SetCreatedProperty(new DateTime?(DateTime.Now));
			}
			catch (InvalidFormatException)
			{
				throw;
			}
		}

		// Token: 0x0600011E RID: 286 RVA: 0x000056C4 File Offset: 0x000038C4
		public void Flush()
		{
			this.ThrowExceptionIfReadOnly();
			if (this.packageProperties != null)
			{
				this.packageProperties.Flush();
			}
			this.FlushImpl();
		}

		// Token: 0x0600011F RID: 287 RVA: 0x000056E8 File Offset: 0x000038E8
		public void Close()
		{
			if (this.packageAccess == PackageAccess.READ)
			{
				OPCPackage.logger.Log(5, "The close() method is intended to SAVE a package. This package is open in READ ONLY mode, use the revert() method instead !");
				this.Revert();
				return;
			}
			if (this.contentTypeManager == null)
			{
				OPCPackage.logger.Log(5, "Unable to call close() on a package that hasn't been fully opened yet");
				return;
			}
			if (this.originalPackagePath != null && !"".Equals(this.originalPackagePath.Trim()))
			{
				if (!File.Exists(this.originalPackagePath))
				{
					this.Save(this.originalPackagePath);
				}
				else
				{
					this.CloseImpl();
				}
			}
			else if (this.output != null)
			{
				this.Save(this.output);
			}
			this.contentTypeManager.ClearAll();
		}

		// Token: 0x06000120 RID: 288 RVA: 0x0000578E File Offset: 0x0000398E
		public void Revert()
		{
			this.RevertImpl();
		}

		// Token: 0x06000121 RID: 289 RVA: 0x00005798 File Offset: 0x00003998
		public void AddThumbnail(string path)
		{
			if ("".Equals(path))
			{
				throw new ArgumentException("path");
			}
			string text = path.Substring(path.LastIndexOf('\\') + 1);
			string contentTypeFromFileExtension = ContentTypes.GetContentTypeFromFileExtension(text);
			PackagePartName packagePartName = null;
			try
			{
				packagePartName = PackagingUriHelper.CreatePartName("/docProps/" + text);
			}
			catch (InvalidFormatException)
			{
				try
				{
					packagePartName = PackagingUriHelper.CreatePartName("/docProps/thumbnail" + path.Substring(path.LastIndexOf(".") + 1));
				}
				catch (InvalidFormatException)
				{
					throw new InvalidOperationException("Can't add a thumbnail file named '" + text + "'");
				}
			}
			if (this.GetPart(packagePartName) != null)
			{
				throw new InvalidOperationException("You already add a thumbnail named '" + text + "'");
			}
			PackagePart packagePart = this.CreatePart(packagePartName, contentTypeFromFileExtension, false);
			this.AddRelationship(packagePartName, TargetMode.Internal, "http://schemas.openxmlformats.org/package/2006/relationships/metadata/thumbnail");
			StreamHelper.CopyStream(new FileStream(path, FileMode.Open), packagePart.GetOutputStream());
		}

		// Token: 0x06000122 RID: 290 RVA: 0x00005890 File Offset: 0x00003A90
		internal void ThrowExceptionIfReadOnly()
		{
			if (this.packageAccess == PackageAccess.READ)
			{
				throw new InvalidOperationException("Operation not allowed, document open in read only mode!");
			}
		}

		// Token: 0x06000123 RID: 291 RVA: 0x000058A5 File Offset: 0x00003AA5
		internal void ThrowExceptionIfWriteOnly()
		{
			if (this.packageAccess == PackageAccess.WRITE)
			{
				throw new InvalidOperationException("Operation not allowed, document open in write only mode!");
			}
		}

		// Token: 0x06000124 RID: 292 RVA: 0x000058BB File Offset: 0x00003ABB
		public PackageProperties GetPackageProperties()
		{
			this.ThrowExceptionIfWriteOnly();
			if (this.packageProperties == null)
			{
				this.packageProperties = new PackagePropertiesPart(this, PackagingUriHelper.CORE_PROPERTIES_PART_NAME);
			}
			return this.packageProperties;
		}

		// Token: 0x06000125 RID: 293 RVA: 0x000058E4 File Offset: 0x00003AE4
		public bool PartExists(Uri uri)
		{
			if (uri.IsAbsoluteUri)
			{
				return false;
			}
			PackagePart partImpl = this.GetPartImpl(new PackagePartName(uri.OriginalString, true));
			return partImpl != null;
		}

		// Token: 0x06000126 RID: 294 RVA: 0x00005918 File Offset: 0x00003B18
		public PackagePart GetPart(Uri uri)
		{
			this.ThrowExceptionIfWriteOnly();
			PackagePartName packagePartName = new PackagePartName(uri.ToString(), true);
			if (packagePartName == null)
			{
				throw new ArgumentException("PartName");
			}
			if (this.partList == null)
			{
				try
				{
					this.GetParts();
				}
				catch (InvalidFormatException)
				{
					return null;
				}
			}
			return this.GetPartImpl(packagePartName);
		}

		// Token: 0x06000127 RID: 295 RVA: 0x00005978 File Offset: 0x00003B78
		public PackagePart GetPart(PackagePartName partName)
		{
			this.ThrowExceptionIfWriteOnly();
			if (partName == null)
			{
				throw new ArgumentException("PartName");
			}
			if (this.partList == null)
			{
				try
				{
					this.GetParts();
				}
				catch (InvalidFormatException)
				{
					return null;
				}
			}
			return this.GetPartImpl(partName);
		}

		// Token: 0x06000128 RID: 296 RVA: 0x000059C8 File Offset: 0x00003BC8
		public List<PackagePart> GetPartsByContentType(string contentType)
		{
			List<PackagePart> list = new List<PackagePart>();
			foreach (PackagePart packagePart in this.partList.Values)
			{
				if (packagePart.ContentType.Equals(contentType))
				{
					list.Add(packagePart);
				}
			}
			list.Sort();
			return list;
		}

		// Token: 0x06000129 RID: 297 RVA: 0x00005A38 File Offset: 0x00003C38
		public List<PackagePart> GetPartsByRelationshipType(string relationshipType)
		{
			if (relationshipType == null)
			{
				throw new ArgumentException("relationshipType");
			}
			List<PackagePart> list = new List<PackagePart>();
			foreach (PackageRelationship partRel in this.GetRelationshipsByType(relationshipType))
			{
				PackagePart part = this.GetPart(partRel);
				if (part != null)
				{
					list.Add(part);
				}
			}
			list.Sort();
			return list;
		}

		// Token: 0x0600012A RID: 298 RVA: 0x00005AAC File Offset: 0x00003CAC
		public List<PackagePart> GetPartsByName(Regex namePattern)
		{
			if (namePattern == null)
			{
				throw new ArgumentException("name pattern must not be null");
			}
			List<PackagePart> list = new List<PackagePart>();
			foreach (PackagePart packagePart in this.partList.Values)
			{
				PackagePartName partName = packagePart.PartName;
				string name = partName.Name;
				if (namePattern.IsMatch(name))
				{
					list.Add(packagePart);
				}
			}
			list.Sort();
			return list;
		}

		// Token: 0x0600012B RID: 299 RVA: 0x00005B38 File Offset: 0x00003D38
		public PackagePart GetPart(PackageRelationship partRel)
		{
			PackagePart result = null;
			this.EnsureRelationships();
			foreach (PackageRelationship packageRelationship in this.relationships)
			{
				if (packageRelationship.RelationshipType.Equals(partRel.RelationshipType))
				{
					try
					{
						result = this.GetPart(PackagingUriHelper.CreatePartName(packageRelationship.TargetUri));
						break;
					}
					catch (InvalidFormatException)
					{
					}
				}
			}
			return result;
		}

		// Token: 0x0600012C RID: 300 RVA: 0x00005BC0 File Offset: 0x00003DC0
		public List<PackagePart> GetParts()
		{
			this.ThrowExceptionIfWriteOnly();
			if (this.partList == null)
			{
				bool flag = false;
				bool flag2 = true;
				PackagePart[] partsImpl = this.GetPartsImpl();
				this.partList = new PackagePartCollection();
				PackagePart[] array = partsImpl;
				int i = 0;
				while (i < array.Length)
				{
					PackagePart packagePart = array[i];
					bool flag3 = false;
					foreach (PackagePartName packagePartName in this.partList.Keys)
					{
						if (packagePart.PartName.Name.StartsWith(packagePartName.Name))
						{
							flag3 = true;
							break;
						}
					}
					if (flag3)
					{
						throw new InvalidFormatException("A part with the name '" + packagePart.PartName + "' already exist : Packages shall not contain equivalent part names and package implementers shall neither create nor recognize packages with equivalent part names. [M1.12]");
					}
					if (packagePart.ContentType.Equals(ContentTypes.CORE_PROPERTIES_PART))
					{
						if (!flag)
						{
							flag = true;
						}
						else
						{
							Console.WriteLine("OPC Compliance error [M4.1]: there is more than one core properties relationship in the package ! POI will use only the first, but other software may reject this file.");
						}
					}
					if (this.partUnmarshallers.ContainsKey(packagePart._contentType))
					{
						PartUnmarshaller partUnmarshaller = this.partUnmarshallers[packagePart._contentType];
						UnmarshallContext context = new UnmarshallContext(this, packagePart.PartName);
						try
						{
							PackagePart packagePart2 = partUnmarshaller.Unmarshall(context, packagePart.GetInputStream());
							this.partList[packagePart2.PartName] = packagePart2;
							if (packagePart2 is PackagePropertiesPart && flag && flag2)
							{
								this.packageProperties = (PackagePropertiesPart)packagePart2;
								flag2 = false;
							}
							goto IL_19B;
						}
						catch (IOException)
						{
							OPCPackage.logger.Log(5, "Unmarshall operation : IOException for " + packagePart.PartName);
							goto IL_19B;
						}
						catch (InvalidOperationException ex)
						{
							throw new InvalidFormatException(ex.Message);
						}
						goto Block_8;
					}
					goto IL_178;
					IL_19B:
					i++;
					continue;
					Block_8:
					try
					{
						IL_178:
						this.partList[packagePart.PartName] = packagePart;
					}
					catch (InvalidOperationException ex2)
					{
						throw new InvalidFormatException(ex2.Message);
					}
					goto IL_19B;
				}
			}
			return new List<PackagePart>(this.partList.Values);
		}

		// Token: 0x0600012D RID: 301 RVA: 0x00005DC0 File Offset: 0x00003FC0
		public PackagePart CreatePart(Uri partName, string contentType)
		{
			return this.CreatePart(new PackagePartName(partName.OriginalString, true), contentType, true);
		}

		// Token: 0x0600012E RID: 302 RVA: 0x00005DD6 File Offset: 0x00003FD6
		public PackagePart CreatePart(PackagePartName partName, string contentType)
		{
			return this.CreatePart(partName, contentType, true);
		}

		// Token: 0x0600012F RID: 303 RVA: 0x00005DE4 File Offset: 0x00003FE4
		public PackagePart CreatePart(PackagePartName partName, string contentType, bool loadRelationships)
		{
			this.ThrowExceptionIfReadOnly();
			if (partName == null)
			{
				throw new ArgumentException("PartName");
			}
			if (contentType == null || contentType == "")
			{
				throw new ArgumentException("contentType");
			}
			bool flag = false;
			bool flag2 = false;
			foreach (PackagePartName packagePartName in this.partList.Keys)
			{
				if (partName.Name.StartsWith(packagePartName.Name))
				{
					flag = true;
					if (this.partList[packagePartName].IsDeleted)
					{
						flag2 = true;
						break;
					}
					break;
				}
			}
			if (flag && !flag2)
			{
				throw new PartAlreadyExistsException("A part with the name '" + partName.Name + "' already exists : Packages shall not contain equivalent part names and package implementers shall neither create nor recognize packages with equivalent part names. [M1.12]");
			}
			if (contentType == ContentTypes.CORE_PROPERTIES_PART && this.packageProperties != null)
			{
				throw new InvalidOperationException("OPC Compliance error [M4.1]: you try to add more than one core properties relationship in the package !");
			}
			PackagePart packagePart = this.CreatePartImpl(partName, contentType, loadRelationships);
			this.contentTypeManager.AddContentType(partName, contentType);
			this.partList[partName] = packagePart;
			this.isDirty = true;
			return packagePart;
		}

		// Token: 0x06000130 RID: 304 RVA: 0x00005F00 File Offset: 0x00004100
		public PackagePart CreatePart(PackagePartName partName, string contentType, MemoryStream content)
		{
			PackagePart packagePart = this.CreatePart(partName, contentType);
			if (packagePart == null)
			{
				return null;
			}
			if (content != null)
			{
				try
				{
					Stream outputStream = packagePart.GetOutputStream();
					if (outputStream == null)
					{
						return null;
					}
					outputStream.Write(content.ToArray(), 0, (int)content.Length);
					outputStream.Close();
					return packagePart;
				}
				catch (IOException)
				{
					return null;
				}
			}
			return null;
		}

		// Token: 0x06000131 RID: 305 RVA: 0x00005F64 File Offset: 0x00004164
		protected PackagePart AddPackagePart(PackagePart part)
		{
			this.ThrowExceptionIfReadOnly();
			if (part == null)
			{
				throw new ArgumentException("part");
			}
			if (this.partList.ContainsKey(part.PartName))
			{
				if (!this.partList[part.PartName].IsDeleted)
				{
					throw new InvalidOperationException("A part with the name '" + part.PartName.Name + "' already exists : Packages shall not contain equivalent part names and package implementers shall neither Create nor recognize packages with equivalent part names. [M1.12]");
				}
				part.IsDeleted = false;
				this.partList.Remove(part.PartName);
			}
			this.partList[part.PartName] = part;
			this.isDirty = true;
			return part;
		}

		// Token: 0x06000132 RID: 306 RVA: 0x00006002 File Offset: 0x00004202
		public void RemovePart(PackagePart part)
		{
			if (part != null)
			{
				this.RemovePart(part.PartName);
			}
		}

		// Token: 0x06000133 RID: 307 RVA: 0x00006014 File Offset: 0x00004214
		public void RemovePart(PackagePartName PartName)
		{
			this.ThrowExceptionIfReadOnly();
			if (PartName == null || !this.ContainPart(PartName))
			{
				throw new ArgumentException("PartName");
			}
			if (this.partList.ContainsKey(PartName))
			{
				this.partList[PartName].IsDeleted = true;
				this.RemovePartImpl(PartName);
				this.partList.Remove(PartName);
			}
			else
			{
				this.RemovePartImpl(PartName);
			}
			this.contentTypeManager.RemoveContentType(PartName);
			if (PartName.IsRelationshipPartURI())
			{
				Uri sourcePartUriFromRelationshipPartUri = PackagingUriHelper.GetSourcePartUriFromRelationshipPartUri(PartName.URI);
				PackagePartName packagePartName;
				try
				{
					packagePartName = PackagingUriHelper.CreatePartName(sourcePartUriFromRelationshipPartUri);
				}
				catch (InvalidFormatException)
				{
					OPCPackage.logger.Log(7, "Part name URI '" + sourcePartUriFromRelationshipPartUri + "' is not valid ! This message is not intended to be displayed !");
					return;
				}
				if (packagePartName.URI.Equals(PackagingUriHelper.PACKAGE_ROOT_URI))
				{
					this.ClearRelationships();
				}
				else if (this.ContainPart(packagePartName))
				{
					PackagePart part = this.GetPart(packagePartName);
					if (part != null)
					{
						part.ClearRelationships();
					}
				}
			}
			this.isDirty = true;
		}

		// Token: 0x06000134 RID: 308 RVA: 0x0000610C File Offset: 0x0000430C
		public void RemovePartRecursive(PackagePartName PartName)
		{
			PackagePart packagePart = this.partList[PackagingUriHelper.GetRelationshipPartName(PartName)];
			PackagePart packagePart2 = this.partList[PartName];
			if (packagePart != null)
			{
				PackageRelationshipCollection packageRelationshipCollection = new PackageRelationshipCollection(packagePart2);
				foreach (PackageRelationship packageRelationship in packageRelationshipCollection)
				{
					PackagePartName partName = PackagingUriHelper.CreatePartName(PackagingUriHelper.ResolvePartUri(packageRelationship.SourceUri, packageRelationship.TargetUri));
					this.RemovePart(partName);
				}
				this.RemovePart(packagePart.PartName);
			}
			this.RemovePart(packagePart2.PartName);
		}

		// Token: 0x06000135 RID: 309 RVA: 0x000061B4 File Offset: 0x000043B4
		public void DeletePart(Uri uri)
		{
			PackagePartName packagePartName = new PackagePartName(uri.ToString(), true);
			if (packagePartName == null)
			{
				throw new ArgumentException("PartName");
			}
			this.RemovePart(packagePartName);
			this.RemovePart(PackagingUriHelper.GetRelationshipPartName(packagePartName));
		}

		// Token: 0x06000136 RID: 310 RVA: 0x000061EF File Offset: 0x000043EF
		public void DeletePart(PackagePartName partName)
		{
			if (partName == null)
			{
				throw new ArgumentException("PartName");
			}
			this.RemovePart(partName);
			this.RemovePart(PackagingUriHelper.GetRelationshipPartName(partName));
		}

		// Token: 0x06000137 RID: 311 RVA: 0x00006214 File Offset: 0x00004414
		public void DeletePartRecursive(PackagePartName partName)
		{
			if (partName == null || !this.ContainPart(partName))
			{
				throw new ArgumentException("PartName");
			}
			PackagePart part = this.GetPart(partName);
			this.RemovePart(partName);
			try
			{
				foreach (PackageRelationship packageRelationship in part.Relationships)
				{
					PackagePartName partName2 = PackagingUriHelper.CreatePartName(PackagingUriHelper.ResolvePartUri(partName.URI, packageRelationship.TargetUri));
					this.DeletePartRecursive(partName2);
				}
			}
			catch (InvalidFormatException ex)
			{
				OPCPackage.logger.Log(5, "An exception occurs while deleting part '" + partName.Name + "'. Some parts may remain in the package. - " + ex.Message);
				return;
			}
			PackagePartName relationshipPartName = PackagingUriHelper.GetRelationshipPartName(partName);
			if (relationshipPartName != null && this.ContainPart(relationshipPartName))
			{
				this.RemovePart(relationshipPartName);
			}
		}

		// Token: 0x06000138 RID: 312 RVA: 0x000062F8 File Offset: 0x000044F8
		public bool ContainPart(PackagePartName partName)
		{
			return this.GetPart(partName) != null;
		}

		// Token: 0x06000139 RID: 313 RVA: 0x00006308 File Offset: 0x00004508
		public PackageRelationship AddRelationship(PackagePartName targetPartName, TargetMode targetMode, string relationshipType, string relID)
		{
			if (relationshipType.Equals("http://schemas.openxmlformats.org/package/2006/relationships/metadata/core-properties") && this.packageProperties != null)
			{
				throw new InvalidOperationException("OPC Compliance error [M4.1]: can't add another core properties part ! Use the built-in package method instead.");
			}
			if (targetPartName.IsRelationshipPartURI())
			{
				throw new InvalidOperationException("Rule M1.25: The Relationships part shall not have relationships to any other part.");
			}
			this.EnsureRelationships();
			PackageRelationship result = this.relationships.AddRelationship(targetPartName.URI, targetMode, relationshipType, relID);
			this.isDirty = true;
			return result;
		}

		// Token: 0x0600013A RID: 314 RVA: 0x0000636C File Offset: 0x0000456C
		public PackageRelationship AddRelationship(PackagePartName targetPartName, TargetMode targetMode, string relationshipType)
		{
			return this.AddRelationship(targetPartName, targetMode, relationshipType, null);
		}

		// Token: 0x0600013B RID: 315 RVA: 0x00006378 File Offset: 0x00004578
		public PackageRelationship AddExternalRelationship(string target, string relationshipType)
		{
			return this.AddExternalRelationship(target, relationshipType, null);
		}

		// Token: 0x0600013C RID: 316 RVA: 0x00006384 File Offset: 0x00004584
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
			Uri targetUri;
			try
			{
				targetUri = PackagingUriHelper.ParseUri(target, UriKind.Absolute);
			}
			catch (UriFormatException arg)
			{
				throw new ArgumentException("Invalid target - " + arg);
			}
			this.EnsureRelationships();
			PackageRelationship result = this.relationships.AddRelationship(targetUri, TargetMode.External, relationshipType, id);
			this.isDirty = true;
			return result;
		}

		// Token: 0x0600013D RID: 317 RVA: 0x000063F8 File Offset: 0x000045F8
		public void RemoveRelationship(string id)
		{
			if (this.relationships != null)
			{
				this.relationships.RemoveRelationship(id);
				this.isDirty = true;
			}
		}

		// Token: 0x17000018 RID: 24
		// (get) Token: 0x0600013E RID: 318 RVA: 0x00006415 File Offset: 0x00004615
		public PackageRelationshipCollection Relationships
		{
			get
			{
				return this.GetRelationshipsHelper(null);
			}
		}

		// Token: 0x0600013F RID: 319 RVA: 0x0000641E File Offset: 0x0000461E
		public PackageRelationshipCollection GetRelationshipsByType(string relationshipType)
		{
			this.ThrowExceptionIfWriteOnly();
			if (relationshipType == null)
			{
				throw new ArgumentException("relationshipType");
			}
			return this.GetRelationshipsHelper(relationshipType);
		}

		// Token: 0x06000140 RID: 320 RVA: 0x0000643B File Offset: 0x0000463B
		private PackageRelationshipCollection GetRelationshipsHelper(string id)
		{
			this.ThrowExceptionIfWriteOnly();
			this.EnsureRelationships();
			return this.relationships.GetRelationships(id);
		}

		// Token: 0x06000141 RID: 321 RVA: 0x00006455 File Offset: 0x00004655
		public void ClearRelationships()
		{
			if (this.relationships != null)
			{
				this.relationships.Clear();
				this.isDirty = true;
			}
		}

		// Token: 0x06000142 RID: 322 RVA: 0x00006474 File Offset: 0x00004674
		public void EnsureRelationships()
		{
			if (this.relationships == null)
			{
				try
				{
					this.relationships = new PackageRelationshipCollection(this);
				}
				catch (InvalidFormatException)
				{
					this.relationships = new PackageRelationshipCollection();
				}
			}
		}

		// Token: 0x06000143 RID: 323 RVA: 0x000064B8 File Offset: 0x000046B8
		public PackageRelationship GetRelationship(string id)
		{
			return this.relationships.GetRelationshipByID(id);
		}

		// Token: 0x17000019 RID: 25
		// (get) Token: 0x06000144 RID: 324 RVA: 0x000064C6 File Offset: 0x000046C6
		public bool HasRelationships
		{
			get
			{
				return this.relationships.Size > 0;
			}
		}

		// Token: 0x06000145 RID: 325 RVA: 0x000064D8 File Offset: 0x000046D8
		public bool IsRelationshipExists(PackageRelationship rel)
		{
			foreach (PackageRelationship packageRelationship in this.Relationships)
			{
				if (packageRelationship == rel)
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x06000146 RID: 326 RVA: 0x0000652C File Offset: 0x0000472C
		public void AddMarshaller(string contentType, PartMarshaller marshaller)
		{
			try
			{
				this.partMarshallers[new ContentType(contentType)] = marshaller;
			}
			catch (InvalidFormatException ex)
			{
				OPCPackage.logger.Log(5, "The specified content type is not valid: '" + ex.Message + "'. The marshaller will not be Added !");
			}
		}

		// Token: 0x06000147 RID: 327 RVA: 0x00006580 File Offset: 0x00004780
		public void AddUnmarshaller(string contentType, PartUnmarshaller unmarshaller)
		{
			try
			{
				this.partUnmarshallers[new ContentType(contentType)] = unmarshaller;
			}
			catch (InvalidFormatException ex)
			{
				OPCPackage.logger.Log(5, "The specified content type is not valid: '" + ex.Message + "'. The unmarshaller will not be Added !");
			}
		}

		// Token: 0x06000148 RID: 328 RVA: 0x000065D4 File Offset: 0x000047D4
		public void RemoveMarshaller(string contentType)
		{
			this.partMarshallers.Remove(new ContentType(contentType));
		}

		// Token: 0x06000149 RID: 329 RVA: 0x000065E8 File Offset: 0x000047E8
		public void RemoveUnmarshaller(string contentType)
		{
			this.partUnmarshallers.Remove(new ContentType(contentType));
		}

		// Token: 0x0600014A RID: 330 RVA: 0x000065FC File Offset: 0x000047FC
		public PackageAccess GetPackageAccess()
		{
			return this.packageAccess;
		}

		// Token: 0x0600014B RID: 331 RVA: 0x00006604 File Offset: 0x00004804
		public bool ValidatePackage(OPCPackage pkg)
		{
			throw new InvalidOperationException("Not implemented yet !!!");
		}

		// Token: 0x0600014C RID: 332 RVA: 0x00006610 File Offset: 0x00004810
		public void Save(string path)
		{
			if (path == null)
			{
				throw new ArgumentException("targetFile");
			}
			this.ThrowExceptionIfReadOnly();
			FileStream fileStream = null;
			try
			{
				fileStream = new FileStream(path, FileMode.OpenOrCreate);
			}
			catch (IOException ex)
			{
				throw new IOException(ex.Message, ex);
			}
			try
			{
				this.Save(fileStream);
			}
			finally
			{
				fileStream.Close();
			}
		}

		// Token: 0x0600014D RID: 333 RVA: 0x00006678 File Offset: 0x00004878
		public void Save(Stream outputStream)
		{
			this.ThrowExceptionIfReadOnly();
			this.SaveImpl(outputStream);
		}

		// Token: 0x0600014E RID: 334
		protected abstract PackagePart CreatePartImpl(PackagePartName PartName, string contentType, bool loadRelationships);

		// Token: 0x0600014F RID: 335
		protected abstract void RemovePartImpl(PackagePartName PartName);

		// Token: 0x06000150 RID: 336
		protected abstract void FlushImpl();

		// Token: 0x06000151 RID: 337
		protected abstract void CloseImpl();

		// Token: 0x06000152 RID: 338
		protected abstract void RevertImpl();

		// Token: 0x06000153 RID: 339
		protected abstract void SaveImpl(Stream outputStream);

		// Token: 0x06000154 RID: 340
		protected abstract PackagePart GetPartImpl(PackagePartName PartName);

		// Token: 0x06000155 RID: 341
		protected abstract PackagePart[] GetPartsImpl();

		// Token: 0x06000156 RID: 342 RVA: 0x00006688 File Offset: 0x00004888
		public bool ReplaceContentType(string oldContentType, string newContentType)
		{
			bool result = false;
			List<PackagePart> partsByContentType = this.GetPartsByContentType(oldContentType);
			foreach (PackagePart packagePart in partsByContentType)
			{
				if (packagePart.ContentType.Equals(oldContentType))
				{
					PackagePartName partName = packagePart.PartName;
					this.contentTypeManager.AddContentType(partName, newContentType);
					result = true;
				}
			}
			return result;
		}

		// Token: 0x04000088 RID: 136
		private static POILogger logger = POILogFactory.GetLogger(typeof(OPCPackage));

		// Token: 0x04000089 RID: 137
		protected static PackageAccess defaultPackageAccess = PackageAccess.READ_WRITE;

		// Token: 0x0400008A RID: 138
		private PackageAccess packageAccess;

		// Token: 0x0400008B RID: 139
		protected PackagePartCollection partList;

		// Token: 0x0400008C RID: 140
		protected PackageRelationshipCollection relationships;

		// Token: 0x0400008D RID: 141
		protected SortedList<ContentType, PartMarshaller> partMarshallers;

		// Token: 0x0400008E RID: 142
		protected PartMarshaller defaultPartMarshaller;

		// Token: 0x0400008F RID: 143
		protected SortedList<ContentType, PartUnmarshaller> partUnmarshallers;

		// Token: 0x04000090 RID: 144
		protected PackagePropertiesPart packageProperties;

		// Token: 0x04000091 RID: 145
		protected ContentTypeManager contentTypeManager;

		// Token: 0x04000092 RID: 146
		protected bool isDirty;

		// Token: 0x04000093 RID: 147
		protected string originalPackagePath;

		// Token: 0x04000094 RID: 148
		protected Stream output;
	}
}
