using System;
using System.IO;
using System.Xml;
using NPOI.OpenXml4Net.OPC;
using NPOI.OpenXmlFormats.Wordprocessing;

namespace NPOI.XWPF.UserModel
{
	// Token: 0x020000D3 RID: 211
	public class XWPFSettings : POIXMLDocumentPart
	{
		// Token: 0x06000B15 RID: 2837 RVA: 0x0002B810 File Offset: 0x00029A10
		public XWPFSettings(PackagePart part, PackageRelationship rel) : base(part, rel)
		{
		}

		// Token: 0x06000B16 RID: 2838 RVA: 0x0002B81A File Offset: 0x00029A1A
		public XWPFSettings()
		{
			this.ctSettings = new CT_Settings();
		}

		// Token: 0x06000B17 RID: 2839 RVA: 0x0002B82D File Offset: 0x00029A2D
		internal override void OnDocumentRead()
		{
			base.OnDocumentRead();
			this.ReadFrom(base.GetPackagePart().GetInputStream());
		}

		// Token: 0x06000B18 RID: 2840 RVA: 0x0002B848 File Offset: 0x00029A48
		public long GetZoomPercent()
		{
			CT_Zoom ct_Zoom = this.ctSettings.zoom;
			if (!this.ctSettings.IsSetZoom())
			{
				ct_Zoom = this.ctSettings.AddNewZoom();
			}
			else
			{
				ct_Zoom = this.ctSettings.zoom;
			}
			return long.Parse(ct_Zoom.percent);
		}

		// Token: 0x06000B19 RID: 2841 RVA: 0x0002B894 File Offset: 0x00029A94
		public void SetZoomPercent(long zoomPercent)
		{
			if (!this.ctSettings.IsSetZoom())
			{
				this.ctSettings.AddNewZoom();
			}
			CT_Zoom zoom = this.ctSettings.zoom;
			zoom.percent = zoomPercent.ToString();
		}

		// Token: 0x06000B1A RID: 2842 RVA: 0x0002B8D4 File Offset: 0x00029AD4
		public bool IsEnforcedWith(ST_DocProtect editValue)
		{
			CT_DocProtect documentProtection = this.ctSettings.documentProtection;
			return documentProtection != null && documentProtection.enforcement.Equals(ST_OnOff.on) && documentProtection.edit.Equals(editValue);
		}

		// Token: 0x06000B1B RID: 2843 RVA: 0x0002B922 File Offset: 0x00029B22
		public void SetEnforcementEditValue(ST_DocProtect editValue)
		{
			this.SafeGetDocumentProtection().enforcement = ST_OnOff.on;
			this.SafeGetDocumentProtection().edit = editValue;
		}

		// Token: 0x06000B1C RID: 2844 RVA: 0x0002B93C File Offset: 0x00029B3C
		public void RemoveEnforcement()
		{
			this.SafeGetDocumentProtection().enforcement = ST_OnOff.off;
		}

		// Token: 0x06000B1D RID: 2845 RVA: 0x0002B94C File Offset: 0x00029B4C
		public void SetUpdateFields()
		{
			CT_OnOff ct_OnOff = new CT_OnOff();
			ct_OnOff.val = true;
			this.ctSettings.updateFields = ct_OnOff;
		}

		// Token: 0x06000B1E RID: 2846 RVA: 0x0002B972 File Offset: 0x00029B72
		public bool IsUpdateFields()
		{
			return this.ctSettings.IsSetUpdateFields() && this.ctSettings.updateFields.val;
		}

		// Token: 0x170002A7 RID: 679
		// (get) Token: 0x06000B1F RID: 2847 RVA: 0x0002B993 File Offset: 0x00029B93
		// (set) Token: 0x06000B20 RID: 2848 RVA: 0x0002B9A0 File Offset: 0x00029BA0
		public bool IsTrackRevisions
		{
			get
			{
				return this.ctSettings.IsSetTrackRevisions();
			}
			set
			{
				if (value)
				{
					if (!this.ctSettings.IsSetTrackRevisions())
					{
						this.ctSettings.AddNewTrackRevisions();
						return;
					}
				}
				else if (this.ctSettings.IsSetTrackRevisions())
				{
					this.ctSettings.UnsetTrackRevisions();
				}
			}
		}

		// Token: 0x06000B21 RID: 2849 RVA: 0x0002B9D8 File Offset: 0x00029BD8
		protected internal override void Commit()
		{
			if (this.ctSettings == null)
			{
				throw new InvalidOperationException("Unable to write out settings that were never read in!");
			}
			PackagePart packagePart = base.GetPackagePart();
			using (Stream outputStream = packagePart.GetOutputStream())
			{
				SettingsDocument settingsDocument = new SettingsDocument(this.ctSettings);
				settingsDocument.Save(outputStream);
			}
		}

		// Token: 0x06000B22 RID: 2850 RVA: 0x0002BA38 File Offset: 0x00029C38
		private CT_DocProtect SafeGetDocumentProtection()
		{
			if (this.ctSettings.documentProtection == null)
			{
				CT_DocProtect documentProtection = new CT_DocProtect();
				this.ctSettings.documentProtection = documentProtection;
			}
			return this.ctSettings.documentProtection;
		}

		// Token: 0x06000B23 RID: 2851 RVA: 0x0002BA74 File Offset: 0x00029C74
		private void ReadFrom(Stream inputStream)
		{
			try
			{
				XmlDocument doc = POIXMLDocumentPart.ConvertStreamToXml(inputStream);
				this.ctSettings = SettingsDocument.Parse(doc, POIXMLDocumentPart.NamespaceManager).Settings;
			}
			catch (Exception innerException)
			{
				throw new Exception("SettingsDocument parse failed", innerException);
			}
		}

		// Token: 0x040003E1 RID: 993
		private CT_Settings ctSettings;
	}
}
