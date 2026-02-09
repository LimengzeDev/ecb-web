using System;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using NPOI.OpenXml4Net;
using NPOI.OpenXml4Net.Exceptions;
using NPOI.OpenXml4Net.OPC;
using NPOI.POIFS.Common;
using NPOI.Util;

namespace NPOI
{
	// Token: 0x02000003 RID: 3
	public abstract class POIXMLDocument : POIXMLDocumentPart
	{
		// Token: 0x06000022 RID: 34 RVA: 0x00002878 File Offset: 0x00000A78
		protected POIXMLDocument(OPCPackage pkg) : base(pkg)
		{
			this.pkg = pkg;
		}

		// Token: 0x06000023 RID: 35 RVA: 0x00002888 File Offset: 0x00000A88
		public static OPCPackage OpenPackage(string path)
		{
			OPCPackage result;
			try
			{
				result = OPCPackage.Open(path);
			}
			catch (InvalidFormatException ex)
			{
				throw new IOException(ex.ToString());
			}
			return result;
		}

		// Token: 0x17000002 RID: 2
		// (get) Token: 0x06000024 RID: 36 RVA: 0x000028BC File Offset: 0x00000ABC
		public OPCPackage Package
		{
			get
			{
				return this.pkg;
			}
		}

		// Token: 0x17000003 RID: 3
		// (get) Token: 0x06000025 RID: 37 RVA: 0x000028C4 File Offset: 0x00000AC4
		protected PackagePart CorePart
		{
			get
			{
				return base.GetPackagePart();
			}
		}

		// Token: 0x06000026 RID: 38 RVA: 0x000028CC File Offset: 0x00000ACC
		protected PackagePart[] GetRelatedByType(string contentType)
		{
			PackageRelationshipCollection relationshipsByType = base.GetPackagePart().GetRelationshipsByType(contentType);
			PackagePart[] array = new PackagePart[relationshipsByType.Size];
			int num = 0;
			foreach (PackageRelationship rel in relationshipsByType)
			{
				array[num] = base.GetPackagePart().GetRelatedPart(rel);
				num++;
			}
			return array;
		}

		// Token: 0x06000027 RID: 39 RVA: 0x00002944 File Offset: 0x00000B44
		public static bool HasOOXMLHeader(Stream inp)
		{
			byte[] array = new byte[4];
			IOUtils.ReadFully(inp, array);
			if (inp is PushbackStream)
			{
				PushbackStream pushbackStream = (PushbackStream)inp;
				pushbackStream.Position -= 4L;
			}
			else
			{
				inp.Position = 0L;
			}
			return array[0] == POIFSConstants.OOXML_FILE_HEADER[0] && array[1] == POIFSConstants.OOXML_FILE_HEADER[1] && array[2] == POIFSConstants.OOXML_FILE_HEADER[2] && array[3] == POIFSConstants.OOXML_FILE_HEADER[3];
		}

		// Token: 0x06000028 RID: 40 RVA: 0x000029BC File Offset: 0x00000BBC
		public POIXMLProperties GetProperties()
		{
			if (this.properties == null)
			{
				try
				{
					this.properties = new POIXMLProperties(this.pkg);
				}
				catch (Exception ex)
				{
					throw new POIXMLException(ex);
				}
			}
			return this.properties;
		}

		// Token: 0x06000029 RID: 41
		public abstract List<PackagePart> GetAllEmbedds();

		// Token: 0x0600002A RID: 42 RVA: 0x00002A04 File Offset: 0x00000C04
		protected void Load(POIXMLFactory factory)
		{
			Dictionary<PackagePart, POIXMLDocumentPart> dictionary = new Dictionary<PackagePart, POIXMLDocumentPart>();
			try
			{
				base.Read(factory, dictionary);
			}
			catch (OpenXml4NetException ex)
			{
				throw new POIXMLException(ex);
			}
			this.OnDocumentRead();
			dictionary.Clear();
		}

		// Token: 0x0600002B RID: 43 RVA: 0x00002A48 File Offset: 0x00000C48
		public void Close()
		{
			if (this.pkg != null)
			{
				if (this.pkg.GetPackageAccess() == PackageAccess.READ)
				{
					this.pkg.Revert();
				}
				else
				{
					this.pkg.Close();
				}
				this.pkg = null;
			}
		}

		// Token: 0x0600002C RID: 44 RVA: 0x00002A80 File Offset: 0x00000C80
		public void Write(Stream stream)
		{
			if (!this.GetProperties().CustomProperties.Contains("Generator"))
			{
				this.GetProperties().CustomProperties.AddProperty("Generator", "NPOI");
			}
			if (!this.GetProperties().CustomProperties.Contains("Generator Version"))
			{
				this.GetProperties().CustomProperties.AddProperty("Generator Version", Assembly.GetExecutingAssembly().GetName().Version.ToString(3));
			}
			List<PackagePart> list = new List<PackagePart>();
			base.OnSave(list);
			list.Clear();
			this.GetProperties().Commit();
			this.Package.Save(stream);
		}

		// Token: 0x04000008 RID: 8
		public static string DOCUMENT_CREATOR = "NPOI";

		// Token: 0x04000009 RID: 9
		public static string OLE_OBJECT_REL_TYPE = "http://schemas.openxmlformats.org/officeDocument/2006/relationships/oleObject";

		// Token: 0x0400000A RID: 10
		public static string PACK_OBJECT_REL_TYPE = "http://schemas.openxmlformats.org/officeDocument/2006/relationships/package";

		// Token: 0x0400000B RID: 11
		private OPCPackage pkg;

		// Token: 0x0400000C RID: 12
		private POIXMLProperties properties;
	}
}
