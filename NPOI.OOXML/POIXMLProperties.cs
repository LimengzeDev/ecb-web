using System;
using System.IO;
using NPOI.OpenXml4Net.Exceptions;
using NPOI.OpenXml4Net.OPC;
using NPOI.OpenXml4Net.OPC.Internal;
using NPOI.OpenXmlFormats;

namespace NPOI
{
	// Token: 0x02000009 RID: 9
	public class POIXMLProperties
	{
		// Token: 0x06000073 RID: 115 RVA: 0x000031E4 File Offset: 0x000013E4
		static POIXMLProperties()
		{
			POIXMLProperties.NEW_EXT_INSTANCE.AddNewProperties();
			POIXMLProperties.NEW_CUST_INSTANCE = new CustomPropertiesDocument();
			POIXMLProperties.NEW_CUST_INSTANCE.AddNewProperties();
		}

		// Token: 0x06000074 RID: 116 RVA: 0x00003210 File Offset: 0x00001410
		public POIXMLProperties(OPCPackage docPackage)
		{
			this.pkg = docPackage;
			this.core = new CoreProperties((PackagePropertiesPart)this.pkg.GetPackageProperties());
			PackageRelationshipCollection relationshipsByType = this.pkg.GetRelationshipsByType("http://schemas.openxmlformats.org/officeDocument/2006/relationships/extended-properties");
			if (relationshipsByType.Size == 1)
			{
				this.extPart = this.pkg.GetPart(relationshipsByType.GetRelationship(0));
				ExtendedPropertiesDocument props = ExtendedPropertiesDocument.Parse(this.extPart.GetInputStream());
				this.ext = new ExtendedProperties(props);
			}
			else
			{
				this.extPart = null;
				this.ext = new ExtendedProperties(POIXMLProperties.NEW_EXT_INSTANCE.Copy());
			}
			PackageRelationshipCollection relationshipsByType2 = this.pkg.GetRelationshipsByType("http://schemas.openxmlformats.org/officeDocument/2006/relationships/custom-properties");
			if (relationshipsByType2.Size == 1)
			{
				this.custPart = this.pkg.GetPart(relationshipsByType2.GetRelationship(0));
				CustomPropertiesDocument props2 = CustomPropertiesDocument.Parse(this.custPart.GetInputStream());
				this.cust = new CustomProperties(props2);
				return;
			}
			this.custPart = null;
			this.cust = new CustomProperties(POIXMLProperties.NEW_CUST_INSTANCE.Copy());
		}

		// Token: 0x17000023 RID: 35
		// (get) Token: 0x06000075 RID: 117 RVA: 0x0000331E File Offset: 0x0000151E
		public CoreProperties CoreProperties
		{
			get
			{
				return this.core;
			}
		}

		// Token: 0x17000024 RID: 36
		// (get) Token: 0x06000076 RID: 118 RVA: 0x00003326 File Offset: 0x00001526
		public ExtendedProperties ExtendedProperties
		{
			get
			{
				return this.ext;
			}
		}

		// Token: 0x17000025 RID: 37
		// (get) Token: 0x06000077 RID: 119 RVA: 0x0000332E File Offset: 0x0000152E
		public CustomProperties CustomProperties
		{
			get
			{
				return this.cust;
			}
		}

		// Token: 0x06000078 RID: 120 RVA: 0x00003338 File Offset: 0x00001538
		public virtual void Commit()
		{
			if (this.extPart == null && !POIXMLProperties.NEW_EXT_INSTANCE.ToString().Equals(this.ext.props.ToString()))
			{
				try
				{
					PackagePartName packagePartName = PackagingUriHelper.CreatePartName("/docProps/app.xml");
					this.pkg.AddRelationship(packagePartName, TargetMode.Internal, "http://schemas.openxmlformats.org/officeDocument/2006/relationships/extended-properties");
					this.extPart = this.pkg.CreatePart(packagePartName, "application/vnd.openxmlformats-officedocument.extended-properties+xml");
				}
				catch (InvalidFormatException ex)
				{
					throw new POIXMLException(ex);
				}
			}
			if (this.custPart == null && !POIXMLProperties.NEW_CUST_INSTANCE.ToString().Equals(this.cust.props.ToString()))
			{
				try
				{
					PackagePartName packagePartName2 = PackagingUriHelper.CreatePartName("/docProps/custom.xml");
					this.pkg.AddRelationship(packagePartName2, TargetMode.Internal, "http://schemas.openxmlformats.org/officeDocument/2006/relationships/custom-properties");
					this.custPart = this.pkg.CreatePart(packagePartName2, "application/vnd.openxmlformats-officedocument.custom-properties+xml");
				}
				catch (InvalidFormatException ex2)
				{
					throw new POIXMLException(ex2);
				}
			}
			if (this.extPart != null)
			{
				Stream outputStream = this.extPart.GetOutputStream();
				if (this.extPart.Size > 0L)
				{
					this.extPart.Clear();
				}
				this.ext.props.Save(outputStream);
				outputStream.Close();
			}
			if (this.custPart != null)
			{
				Stream outputStream2 = this.custPart.GetOutputStream();
				this.cust.props.Save(outputStream2);
				outputStream2.Close();
			}
		}

		// Token: 0x04000011 RID: 17
		private OPCPackage pkg;

		// Token: 0x04000012 RID: 18
		private CoreProperties core;

		// Token: 0x04000013 RID: 19
		private ExtendedProperties ext;

		// Token: 0x04000014 RID: 20
		private CustomProperties cust;

		// Token: 0x04000015 RID: 21
		private PackagePart extPart;

		// Token: 0x04000016 RID: 22
		private PackagePart custPart;

		// Token: 0x04000017 RID: 23
		private static ExtendedPropertiesDocument NEW_EXT_INSTANCE = new ExtendedPropertiesDocument();

		// Token: 0x04000018 RID: 24
		private static CustomPropertiesDocument NEW_CUST_INSTANCE;
	}
}
